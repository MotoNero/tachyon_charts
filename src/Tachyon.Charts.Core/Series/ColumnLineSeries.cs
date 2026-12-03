using System.Numerics;
using Tachyon.Charts.Core.Axes;
using Tachyon.Charts.Core.Data;
using Tachyon.Charts.Core.Numerics;
using Tachyon.Charts.Core.Pipeline;
using Tachyon.Charts.Core.Resampling;
using Tachyon.Charts.Rendering;

namespace Tachyon.Charts.Core.Series;

/// <summary>
/// A line over a large column, such as a file of billions of values: each pixel column draws the lowest and the highest
/// value of its range from the pyramid of the column, so no outlier is lost and a frame reads only a few blocks. Narrow
/// ranges draw the values themselves.
/// </summary>
/// <typeparam name="T">The value type.</typeparam>
/// <remarks>Until the pyramid is complete, wide ranges stay empty and narrow ones read the column.</remarks>
public sealed class ColumnLineSeries<T> : ChartSeries, IDisposable, Overlays.IRefiningSeries
    where T : unmanaged, INumber<T>, IMinMaxValue<T>
{
    // Without the pyramid a frame reads at most this many values.
    private const long DirectLimit = 1 << 22;

    // Views up to this size read ahead beside them.
    private const long PrefetchBytes = 256L << 20;

    // From this many values a pixel column is drawn from whole blocks of the pyramid.
    private const long WholeBlocks = 16L * ColumnPyramid<double>.BlockSize;

    private readonly IColumnSource<T> _source;
    private readonly IColumnPyramid<T> _pyramid;
    private readonly ColumnPrefetcher<T> _prefetcher;
    private Vector2[] _vertices = new Vector2[4096];
    private IGpuBuffer? _buffer;
    private int _count;
    private int _runLength;
    private long _appearanceVersion;
    private long _builtVersion = -1;
    private SeriesFrame _builtFrame;
    private Rgba8 _color = new(80, 170, 240, 255);
    private double _thickness = 1.5;

    /// <summary>Initializes a new instance of the <see cref="ColumnLineSeries{T}"/> class.</summary>
    /// <param name="source">The column.</param>
    /// <param name="pyramid">Its extremes: a pyramid, see <see cref="ColumnPyramid{T}.Build(IColumnSource{T}, string?, CancellationToken)"/>, or a <see cref="ColumnRecorder{T}"/> that is also the source.</param>
    /// <param name="xAxis">The X axis.</param>
    /// <param name="yAxis">The Y axis.</param>
    public ColumnLineSeries(IColumnSource<T> source, IColumnPyramid<T> pyramid, AxisBase xAxis, AxisBase yAxis)
        : base(xAxis, yAxis)
    {
        _source = source ?? throw new ArgumentNullException(nameof(source));
        _pyramid = pyramid ?? throw new ArgumentNullException(nameof(pyramid));
        _prefetcher = new ColumnPrefetcher<T>(source);
    }

    /// <summary>Gets how far the pyramid is built, from 0 to 1; until 1 wide views show a coarse picture and the range of the values grows.</summary>
    public double Progress => _pyramid.IsComplete ? 1 : Math.Min(_pyramid.Progress, 0.99);

    /// <summary>Gets or sets the color.</summary>
    public Rgba8 Color
    {
        get => _color;
        set
        {
            _color = value;
            Interlocked.Increment(ref _appearanceVersion);
        }
    }

    /// <summary>Gets or sets the width in device-independent units.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The value is not positive and finite.</exception>
    public double Thickness
    {
        get => _thickness;
        set
        {
            if (!double.IsFinite(value) || value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value, "The thickness must be positive and finite.");
            }

            _thickness = value;
            Interlocked.Increment(ref _appearanceVersion);
        }
    }

    /// <inheritdoc />
    public override Rgba8 AccentColor => _color;

    /// <inheritdoc />
    // While the pyramid grows, each piece read gives a finer picture, so it counts as a change.
    protected internal override long Version => _source.Version + Volatile.Read(ref _appearanceVersion) + (_pyramid.IsComplete ? 1L << 40 : _pyramid.BuiltPieces);

    /// <inheritdoc />
    protected internal override int DrawnPointCount => _count;

    /// <inheritdoc />
    protected internal override long SourcePointCount => _source.Count;

    /// <inheritdoc />
    public void Dispose()
    {
        _buffer?.Dispose();
        _buffer = null;
    }

    /// <inheritdoc />
    protected internal override void ReleaseResources()
    {
        Dispose();
        _builtVersion = -1;
    }

    /// <inheritdoc />
    protected internal override bool TryGetDataRange(out DoubleRange x, out DoubleRange y)
    {
        var origin = Origin();
        x = _source.Count == 0 ? DoubleRange.Empty : new DoubleRange(_source.XStart - origin, _source.XStart + ((_source.Count - 1) * _source.XStep) - origin);
        // While the pyramid grows, the extremes of what is read so far; the range widens with each piece.
        var total = _pyramid.IsComplete ? _pyramid.Total : _pyramid.QueryAvailable(0, _source.Count);
        y = total.Min > total.Max ? DoubleRange.Empty : new DoubleRange(double.CreateTruncating(total.Min), double.CreateTruncating(total.Max));
        return _source.Count > 0;
    }

    /// <inheritdoc />
    /// <remarks>
    /// Near the pointer each pixel column offers its lowest and highest value, from the pyramid when it covers many
    /// values; the nearest of them is then looked up in its column. So an outlier is found where it is drawn.
    /// </remarks>
    protected internal override bool TryFindPoint(in SeriesFrame frame, System.Numerics.Vector2 pixel, double maximumDistance, HitTesting.HitTestMode mode, out long index, out double x, out double y)
    {
        (index, x, y) = (-1, 0, 0);
        var count = _source.Count;
        if (count == 0 || !(_source.XStep > 0) || !(maximumDistance >= 0))
        {
            return false;
        }

        var origin = Origin();
        var (left, right) = (frame.X.ToData(pixel.X - maximumDistance) + origin, frame.X.ToData(pixel.X + maximumDistance) + origin);
        if (left > right)
        {
            (left, right) = (right, left);
        }

        var first = (long)Math.Clamp(Math.Ceiling((left - _source.XStart) / _source.XStep), 0, count);
        var last = (long)Math.Clamp(Math.Floor((right - _source.XStart) / _source.XStep), -1, count - 1);
        if (first > last)
        {
            return false;
        }

        if (mode == HitTesting.HitTestMode.NearestX)
        {
            var nearest = Math.Clamp((long)Math.Round((frame.X.ToData(pixel.X) + origin - _source.XStart) / _source.XStep), first, last);
            return TryTake(nearest, out index, out x, out y);
        }

        var columns = (int)Math.Ceiling(2 * maximumDistance) + 1;
        var perColumn = Math.Max(1, (last - first + columns) / columns);
        var best = new Candidate { Squared = maximumDistance * maximumDistance, Start = -1, End = -1, Value = double.NaN };
        for (var start = first; start <= last; start += perColumn)
        {
            var end = Math.Min(start + perColumn, last + 1);
            if (end - start <= 64)
            {
                // Few values: each one counts.
                NearestValue(frame, pixel, start, end, ref best);
            }
            else
            {
                NearestExtreme(frame, pixel, start, end, origin, ref best);
            }
        }

        return best.Start >= 0 && TryTake(Find(best.Start, best.End, best.Value), out index, out x, out y);
    }

    private void NearestValue(in SeriesFrame frame, System.Numerics.Vector2 pixel, long start, long end, ref Candidate best)
    {
        for (var i = start; i < end; i++)
        {
            if (TryTake(i, out _, out var valueX, out var valueY))
            {
                best.Take(Distance(frame, pixel, valueX, valueY), i, i + 1, valueY);
            }
        }
    }

    // A range of many values: its lowest and its highest in the middle of the range.
    private void NearestExtreme(in SeriesFrame frame, System.Numerics.Vector2 pixel, long start, long end, double origin, ref Candidate best)
    {
        var extremes = _pyramid.IsComplete ? _pyramid.Query(start, end) : _pyramid.QueryAvailable(start, end);
        if (extremes.Min > extremes.Max)
        {
            return;
        }

        var middle = _source.XStart + ((start + ((end - start) / 2)) * _source.XStep) - origin;
        var (low, high) = (double.CreateTruncating(extremes.Min), double.CreateTruncating(extremes.Max));
        best.Take(Distance(frame, pixel, middle, low), start, end, low);
        best.Take(Distance(frame, pixel, middle, high), start, end, high);
    }

    // The nearest so far: its squared distance, the range it stands for and its value.
    private struct Candidate
    {
        public double Squared;
        public long Start;
        public long End;
        public double Value;

        public void Take(double distance, long start, long end, double value)
        {
            if (distance < Squared)
            {
                (Squared, Start, End, Value) = (distance, start, end, value);
            }
        }
    }

    private static double Distance(in SeriesFrame frame, System.Numerics.Vector2 pixel, double valueX, double valueY)
    {
        var (dx, dy) = (frame.X.ToPixel(valueX) - pixel.X, frame.Y.ToPixel(valueY) - pixel.Y);
        var distance = (dx * dx) + (dy * dy);
        return double.IsFinite(distance) ? distance : double.PositiveInfinity;
    }

    // The first index of a range that holds a value, read in the pieces the column gives.
    private long Find(long start, long end, double value)
    {
        for (var at = start; at < end;)
        {
            var values = _source.Read(at, (int)Math.Min(end - at, 1 << 20));
            if (values.IsEmpty)
            {
                break;
            }

            for (var i = 0; i < values.Length; i++)
            {
                if (double.CreateTruncating(values[i]) == value)
                {
                    return at + i;
                }
            }

            at += values.Length;
        }

        return start;
    }

    private bool TryTake(long at, out long index, out double x, out double y)
    {
        index = at;
        return TryReadPoint(at, out x, out y) && double.IsFinite(y);
    }

    /// <inheritdoc />
    protected internal override bool TryReadPoint(long index, out double x, out double y)
    {
        var values = _source.Read(index, 1);
        x = _source.XStart + (index * _source.XStep) - Origin();
        y = values.IsEmpty ? double.NaN : double.CreateTruncating(values[0]);
        return !values.IsEmpty;
    }

    /// <inheritdoc />
    protected internal override void Prepare(IRenderDevice device, in SeriesFrame frame)
    {
        var version = Version;
        if (version == _builtVersion && frame == _builtFrame)
        {
            return;
        }

        (_builtVersion, _builtFrame, _count, _runLength) = (version, frame, 0, 0);
        var count = _source.Count;
        if (count > 0 && _source.XStep > 0)
        {
            // The indices in view, one more on each side so that the line leaves the plot area.
            var origin = Origin();
            var visible = XAxis.VisibleRange;
            var first = Math.Clamp((long)Math.Floor((visible.Min + origin - _source.XStart) / _source.XStep) - 1, 0, count - 1);
            var last = Math.Clamp((long)Math.Ceiling((visible.Max + origin - _source.XStart) / _source.XStep) + 2, first + 1, count);
            var columns = Math.Max((int)MathF.Ceiling(frame.Bounds.Width), 1);
            if (last - first <= columns * 2L)
            {
                AddValues(frame, first, last, origin);
            }
            else
            {
                // Wide and the pyramid still growing: the coarse picture of what is read so far.
                AddColumns(frame, first, last, columns, coarse: !_pyramid.IsComplete && last - first > DirectLimit);
            }

            // Where values are read from the column, the parts beside the view come next: their pages are read ahead.
            var width = last - first;
            if (width < WholeBlocks * columns && width * System.Runtime.CompilerServices.Unsafe.SizeOf<T>() <= PrefetchBytes)
            {
                _prefetcher.Request(first - width, last + width);
            }
        }

        EndRun();
        if (_count > 0)
        {
            if (_buffer is null || _buffer.SizeInBytes < _count * 8L)
            {
                _buffer?.Dispose();
                _buffer = device.CreateBuffer(new BufferDesc(Math.Max(_count * 8L, 4096), BufferUsage.Vertex));
            }

            _buffer.Write<Vector2>(0, _vertices.AsSpan(0, _count));
        }
    }

    /// <inheritdoc />
    protected internal override void Draw(ICommandList commands, in SeriesFrame frame)
    {
        if (_count >= 2 && _buffer is not null)
        {
            var thickness = IsHighlighted ? _thickness + 1.5 : _thickness;
            commands.DrawPolyline(_buffer, 0, _count, new PolylineStyle((float)(thickness * frame.DpiScale), _color) { Clip = frame.Bounds });
        }
    }

    private double Origin() => XAxis is DateTimeAxis time ? time.OriginTicks : 0;

    private void AddValues(in SeriesFrame frame, long first, long last, double origin)
    {
        for (var at = first; at < last;)
        {
            var values = _source.Read(at, (int)(last - at));
            for (var i = 0; i < values.Length; i++)
            {
                var value = double.CreateTruncating(values[i]);
                var y = frame.Y.ToPixel(value);
                if (!double.IsFinite(value) || !double.IsFinite(y))
                {
                    AddGap();
                    continue;
                }

                AddVertex(new Vector2((float)frame.X.ToPixel(_source.XStart + ((at + i) * _source.XStep) - origin), (float)y));
            }

            at += values.Length;
        }
    }

    // Each pixel column holds its lowest and highest value, the one nearer to where the line comes from first.
    private void AddColumns(in SeriesFrame frame, long first, long last, int columns, bool coarse)
    {
        var span = last - first;
        var previous = float.NaN;
        var origin = Origin();
        for (var column = 0; column < columns; column++)
        {
            var start = first + (span * column / columns);
            var end = first + (span * (column + 1) / columns);
            // A column of many blocks takes whole blocks: no value of the file is read, which keeps panning smooth when
            // the file is far larger than the cache; the outer blocks shift an extreme by less than a pixel.
            var extremes = ExtremesOf(start, end, coarse);
            if (extremes.Min > extremes.Max)
            {
                AddGap();
                previous = float.NaN;
                continue;
            }

            var low = (float)frame.Y.ToPixel(double.CreateTruncating(extremes.Min));
            var high = (float)frame.Y.ToPixel(double.CreateTruncating(extremes.Max));
            // The middle of the range on the axis, so that inverted and turned axes place it too; the pair spreads over the column.
            var x = (float)frame.X.ToPixel(_source.XStart + ((start + end) * 0.5 * _source.XStep) - origin);
            var (near, far) = float.IsNaN(previous) || Math.Abs(previous - low) <= Math.Abs(previous - high) ? (low, high) : (high, low);
            AddVertex(new Vector2(x - 0.25f, near));
            AddVertex(new Vector2(x + 0.25f, far));
            previous = far;
        }
    }

    private void AddVertex(Vector2 vertex)
    {
        if (_count == _vertices.Length)
        {
            Array.Resize(ref _vertices, _count * 2);
        }

        _vertices[_count++] = vertex;
        _runLength++;
    }

    private void AddGap()
    {
        if (_runLength > 0)
        {
            EndRun();
            AddVertex(new Vector2(PolylineStyle.Gap, 0));
            _runLength = 0;
        }
    }

    // A point between two gaps has no segment. A segment of no length shows it as a dot.
    private void EndRun()
    {
        if (_runLength == 1)
        {
            AddVertex(_vertices[_count - 1]);
        }
    }

    // What the pyramid has so far while it grows; whole blocks for a column of many; otherwise exact.
    private MinMax<T> ExtremesOf(long start, long end, bool coarse)
    {
        if (coarse)
        {
            return _pyramid.QueryAvailable(start, end);
        }

        return end - start >= WholeBlocks ? _pyramid.QueryBlocks(start, end) : _pyramid.Query(start, end);
    }

    /// <summary>
    /// The visible values as x and y, read from the file: every value, not the extremes drawn per pixel. More than
    /// <see cref="CsvExportTable.MaximumRows"/> ask to zoom in.
    /// </summary>
    /// <returns>The table.</returns>
    public override CsvExportTable? ToCsvTable()
    {
        var source = _source;
        var range = XAxis.VisibleRange;
        var origin = CsvExportTable.Origin(XAxis);
        var count = source.Count;
        long first = 0;
        long end = 0;
        if (XAxis.IsAutoRange)
        {
            // An axis with an automatic range shows every row.
            end = count;
        }
        else if (count > 0 && source.XStep > 0)
        {
            first = (long)Math.Clamp(Math.Ceiling((Math.Min(range.Min, range.Max) + origin - source.XStart) / source.XStep), 0, count);
            end = (long)Math.Clamp(Math.Floor((Math.Max(range.Min, range.Max) + origin - source.XStart) / source.XStep) + 1, first, count);
        }

        var x = CsvExportTable.AxisCell(XAxis);
        return new CsvExportTable(["x", "y"], row =>
        {
            if (end - first > CsvExportTable.MaximumRows)
            {
                throw new InvalidOperationException(string.Create(
                    System.Globalization.CultureInfo.InvariantCulture,
                    $"The chart shows more than {CsvExportTable.MaximumRows:N0} rows; zoom in to export fewer at once."));
            }

            for (var at = first; at < end;)
            {
                var values = source.Read(at, (int)Math.Min(end - at, 1 << 20)).ToArray();
                if (values.Length == 0)
                {
                    break;
                }

                for (var i = 0; i < values.Length; i++)
                {
                    row([x(source.XStart + ((at + i) * source.XStep)), double.CreateTruncating(values[i])]);
                }

                at += values.Length;
            }
        });
    }
}
