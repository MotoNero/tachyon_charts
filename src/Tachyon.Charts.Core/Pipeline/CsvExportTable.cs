using System.Globalization;
using System.Text;
using Tachyon.Charts.Core.Axes;
using Tachyon.Charts.Core.Data;

namespace Tachyon.Charts.Core.Pipeline;

/// <summary>
/// The data of a series as a table for a CSV file: the columns besides the name of the series, and the rows. The export
/// of a chart joins the tables of all series into one file with a header over all of them; series with the same column
/// names share their columns.
/// </summary>
/// <param name="columns">The names of the columns, such as x and y.</param>
/// <param name="writeRows">Hands each row to the given action: numbers as <see cref="double"/>, texts as
/// <see cref="string"/>, in the order of the columns; <see langword="null"/> or NaN leaves a cell empty.</param>
public sealed class CsvExportTable(IReadOnlyList<string> columns, Action<Action<object?[]>> writeRows)
{
    /// <summary>The most rows of a file: more would not fit a table program, nor a string in memory.</summary>
    public const int MaximumRows = 5_000_000;

    private readonly Action<Action<object?[]>> _writeRows = writeRows ?? throw new ArgumentNullException(nameof(writeRows));

    /// <summary>Gets the names of the columns besides the name of the series.</summary>
    public IReadOnlyList<string> Columns { get; } = columns ?? throw new ArgumentNullException(nameof(columns));

    /// <summary>Hands each row to <paramref name="row"/>.</summary>
    /// <param name="row">Receives the values of a row in the order of the columns.</param>
    public void WriteRows(Action<object?[]> row)
    {
        ArgumentNullException.ThrowIfNull(row);
        _writeRows(row);
    }

    /// <summary>
    /// Writes the tables of the series of a chart as one CSV file: a column for the series, then the columns of all
    /// tables in the order they first appear, the cells of other columns empty. Numbers use a dot.
    /// </summary>
    /// <param name="tables">The tables with the names of their series.</param>
    /// <returns>The text of the file.</returns>
    /// <exception cref="InvalidOperationException">The tables hold more than <see cref="MaximumRows"/> rows.</exception>
    public static string Join(IReadOnlyList<(string Series, CsvExportTable Table)> tables)
    {
        ArgumentNullException.ThrowIfNull(tables);
        var columns = new List<string>();
        foreach (var (_, table) in tables)
        {
            foreach (var column in table.Columns)
            {
                if (!columns.Contains(column))
                {
                    columns.Add(column);
                }
            }
        }

        var text = new StringBuilder("series");
        foreach (var column in columns)
        {
            text.Append(',').Append(Quote(column));
        }

        text.Append("\r\n");
        var rows = 0;
        var cells = new string[columns.Count];
        foreach (var (series, table) in tables)
        {
            var places = table.Columns.Select(column => columns.IndexOf(column)).ToArray();
            table.WriteRows(values =>
            {
                if (++rows > MaximumRows)
                {
                    throw new InvalidOperationException(string.Create(
                        CultureInfo.InvariantCulture,
                        $"The chart shows more than {MaximumRows:N0} rows; zoom in to export fewer at once."));
                }

                Array.Fill(cells, string.Empty);
                for (var i = 0; i < values.Length && i < places.Length; i++)
                {
                    cells[places[i]] = Cell(values[i]);
                }

                text.Append(Quote(series));
                foreach (var cell in cells)
                {
                    text.Append(',').Append(cell);
                }

                text.Append("\r\n");
            });
        }

        return text.ToString();
    }

    /// <summary>A value of an axis as a cell: date and time on a time axis, the name on a category axis, else the number.</summary>
    internal static Func<double, object?> AxisCell(AxisBase axis) => axis switch
    {
        DateTimeAxis time => value => time.FormatCursorValue(value - time.OriginTicks),
        CategoryAxis categories => value => double.IsInteger(value) && value >= 0 && value < categories.Categories.Count
            ? categories.Categories[(int)value]
            : value,
        _ => value => value,
    };

    /// <summary>Whether a value of the data lies in the visible range of an axis; a time axis counts from its origin.</summary>
    internal static bool IsVisible(AxisBase axis, double value)
    {
        // An axis with an automatic range shows all data, even before a frame has fitted it.
        if (axis.IsAutoRange)
        {
            return true;
        }

        var range = axis.VisibleRange;
        var at = axis is DateTimeAxis time ? value - time.OriginTicks : value;
        return at >= Math.Min(range.Min, range.Max) && at <= Math.Max(range.Min, range.Max);
    }

    /// <summary>The value zero of an axis in the units of the data: time axes count from their origin.</summary>
    internal static double Origin(AxisBase axis) => axis is DateTimeAxis time ? time.OriginTicks : 0;

    /// <summary>The points of a source in the visible ranges of both axes as x and y, and a column of the same value.</summary>
    internal static CsvExportTable Points<TX, TY>(
        IDataSource<TX, TY> source,
        AxisBase xAxis,
        AxisBase yAxis,
        string? extraColumn = null,
        double extra = 0)
        where TX : unmanaged, System.Numerics.INumber<TX>
        where TY : unmanaged, System.Numerics.INumber<TY>
    {
        IReadOnlyList<string> names = extraColumn is null ? ["x", "y"] : ["x", "y", extraColumn];
        return new CsvExportTable(names, row =>
        {
            var snapshot = source.GetSnapshot();
            var cell = AxisCell(xAxis);
            var xs = snapshot.X.Span;
            var ys = snapshot.Y.Span;
            for (var i = 0; i < xs.Length && i < ys.Length; i++)
            {
                var x = double.CreateTruncating(xs[i]);
                var y = double.CreateTruncating(ys[i]);
                if (IsVisible(xAxis, x) && IsVisible(yAxis, y))
                {
                    row(extraColumn is null ? [cell(x), y] : [cell(x), y, extra]);
                }
            }
        });
    }

    /// <summary>The cells of a grid in the visible ranges as x, y and value of their middles.</summary>
    internal static CsvExportTable Grid(
        int columns,
        int rows,
        Func<int, int, double> at,
        Func<int, double> x,
        Func<int, double> y,
        AxisBase xAxis,
        AxisBase yAxis) => new(["x", "y", "value"], row =>
        {
            var xCell = AxisCell(xAxis);
            var yCell = AxisCell(yAxis);
            for (var r = 0; r < rows; r++)
            {
                var middleY = y(r);
                if (!IsVisible(yAxis, middleY))
                {
                    continue;
                }

                for (var c = 0; c < columns; c++)
                {
                    var middleX = x(c);
                    if (IsVisible(xAxis, middleX))
                    {
                        row([xCell(middleX), yCell(middleY), at(c, r)]);
                    }
                }
            }
        });

    private static string Cell(object? value) => value switch
    {
        null => string.Empty,
        double number => double.IsNaN(number) ? string.Empty : number.ToString("R", CultureInfo.InvariantCulture),
        float number => float.IsNaN(number) ? string.Empty : number.ToString("R", CultureInfo.InvariantCulture),
        int number => number.ToString(CultureInfo.InvariantCulture),
        long number => number.ToString(CultureInfo.InvariantCulture),
        string text => Quote(text),
        _ => Quote(Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty),
    };

    private static string Quote(string text) =>
        text.AsSpan().IndexOfAny(",\"\r\n") < 0 ? text : '"' + text.Replace("\"", "\"\"", StringComparison.Ordinal) + '"';
}
