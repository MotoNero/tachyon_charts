using System.Globalization;
using Tachyon.Charts.Core.Numerics;
using Tachyon.Charts.ThreeD.Scene;

namespace Tachyon.Charts.ThreeD.Rendering;

/// <summary>
/// Writes the data of a scene that lies inside the axes as CSV, one line per point with object, x, y, z and value:
/// markers, lines, points, surfaces, meshes, maps, columns, waterfalls, point clouds, antenna patterns (azimuth,
/// elevation and gain in x, y and z), bubbles, the voxels of volumes and the slices of pies (name and value). More than
/// five million rows ask to narrow the axes instead, as no table program opens hundreds of millions of values.
/// </summary>
internal static class SceneCsv
{
    /// <summary>The most rows of the table.</summary>
    public const int MostRows = 5_000_000;

    /// <summary>Writes the table.</summary>
    /// <param name="scene">The scene.</param>
    /// <param name="writer">Receives the text.</param>
    /// <exception cref="InvalidOperationException">The scene shows more than <see cref="MostRows"/> values, or a cloud
    /// from pages, whose points lie in its file.</exception>
    public static void Write(Scene3D scene, TextWriter writer)
    {
        var area = new Area(scene.XAxis.VisibleRange, scene.YAxis.VisibleRange, scene.ZAxis.VisibleRange);
        writer = new CountingWriter(writer);
        writer.Write("object,x,y,z,value\r\n");
        var markers = scene.Markers;
        for (var i = 0; i < markers.Count; i++)
        {
            Row(writer, area, "marker " + (i + 1).ToString(CultureInfo.InvariantCulture), markers[i].Position, markers[i].Value ?? double.NaN);
        }

        for (var i = 0; i < scene.Lines.Count; i++)
        {
            Points(writer, area, "line " + (i + 1).ToString(CultureInfo.InvariantCulture), scene.Lines[i].Points);
        }

        for (var i = 0; i < scene.Scatters.Count; i++)
        {
            Points(writer, area, "points " + (i + 1).ToString(CultureInfo.InvariantCulture), scene.Scatters[i].Points);
        }

        for (var i = 0; i < scene.Surfaces.Count; i++)
        {
            Surface(writer, area, "surface " + (i + 1).ToString(CultureInfo.InvariantCulture), scene.Surfaces[i]);
        }

        for (var i = 0; i < scene.Maps.Count; i++)
        {
            Map(writer, area, "map " + (i + 1).ToString(CultureInfo.InvariantCulture), scene.Maps[i]);
        }

        for (var i = 0; i < scene.Meshes.Count; i++)
        {
            Mesh(writer, area, "mesh " + (i + 1).ToString(CultureInfo.InvariantCulture), scene.Meshes[i]);
        }

        for (var i = 0; i < scene.Waterfalls.Count; i++)
        {
            Waterfall(writer, area, "waterfall " + (i + 1).ToString(CultureInfo.InvariantCulture), scene.Waterfalls[i]);
        }

        for (var i = 0; i < scene.Clouds.Count; i++)
        {
            Cloud(writer, area, "cloud " + (i + 1).ToString(CultureInfo.InvariantCulture), scene.Clouds[i]);
        }

        for (var i = 0; i < scene.Antennas.Count; i++)
        {
            Antenna(writer, "antenna " + (i + 1).ToString(CultureInfo.InvariantCulture), scene.Antennas[i]);
        }

        for (var i = 0; i < scene.Bars.Count; i++)
        {
            Columns(writer, area, "columns " + (i + 1).ToString(CultureInfo.InvariantCulture), scene.Bars[i]);
        }

        for (var i = 0; i < scene.Bubbles.Count; i++)
        {
            Bubbles(writer, area, "bubbles " + (i + 1).ToString(CultureInfo.InvariantCulture), scene.Bubbles[i]);
        }

        for (var i = 0; i < scene.Volumes.Count; i++)
        {
            Volume(writer, area, "volume " + (i + 1).ToString(CultureInfo.InvariantCulture), scene.Volumes[i]);
        }

        for (var i = 0; i < scene.Pies.Count; i++)
        {
            Pie(writer, "pie " + (i + 1).ToString(CultureInfo.InvariantCulture), scene.Pies[i]);
        }
    }

    // The value of each voxel at its middle.
    private static void Volume(TextWriter writer, in Area area, string name, Volume3D volume)
    {
        var data = volume.Data;
        for (var k = 0; k < data.Depth; k++)
        {
            var z = Middle(volume.Z, k, data.Depth);
            for (var r = 0; r < data.Height; r++)
            {
                var y = Middle(volume.Y, r, data.Height);
                for (var c = 0; c < data.Width; c++)
                {
                    Row(writer, area, name, new Point3D(Middle(volume.X, c, data.Width), y, z), data[c, r, k]);
                }
            }
        }
    }

    // A slice has a name and a value, no place in the box.
    private static void Pie(TextWriter writer, string name, Pie3D pie)
    {
        for (var j = 0; j < pie.Values.Count; j++)
        {
            Count(writer);
            writer.Write(Quote(j < pie.Names.Count && pie.Names[j].Length > 0 ? pie.Names[j] : name));
            writer.Write(",,,,");
            writer.Write(Number(pie.Values[j]));
            writer.Write("\r\n");
        }
    }

    private static double Middle(DoubleRange range, int index, int count) => range.Min + ((range.Max - range.Min) * (index + 0.5) / count);

    private static string Quote(string text) =>
        text.AsSpan().IndexOfAny(",\"\r\n") < 0 ? text : '"' + text.Replace("\"", "\"\"", StringComparison.Ordinal) + '"';

    private static void Count(TextWriter writer)
    {
        if (writer is CountingWriter counting && ++counting.Rows > MostRows)
        {
            throw new InvalidOperationException(string.Create(
                CultureInfo.InvariantCulture,
                $"The scene shows more than {MostRows:N0} values; narrow the ranges of its axes or export the data themselves."));
        }
    }

    // The value of a bubble is its own value, or else its diameter.
    private static void Bubbles(TextWriter writer, in Area area, string name, Bubbles3D bubbles)
    {
        for (var i = 0; i < bubbles.Count; i++)
        {
            Row(writer, area, name, new Point3D(bubbles.X[i], bubbles.Y[i], bubbles.Z[i]), bubbles.Values?[i] ?? bubbles.Diameters[i]);
        }
    }

    private static void Surface(TextWriter writer, in Area area, string name, Surface3D surface)
    {
        var (columns, rows) = (surface.Data.Width, surface.Data.Height);
        for (var row = 0; row < rows; row++)
        {
            for (var column = 0; column < columns; column++)
            {
                double value = surface.Data[column, row];
                var place = new Point3D(ScenePicker.Across(surface.X.Min, surface.X.Max, column, columns), ScenePicker.Across(surface.Y.Min, surface.Y.Max, row, rows), value);
                Row(writer, area, name, place, value);
            }
        }
    }

    private static void Map(TextWriter writer, in Area area, string name, MeasuredMap3D map)
    {
        for (var j = 0; j < map.X.Length; j++)
        {
            Row(writer, area, name, new Point3D(map.X[j], map.Y[j], map.Z[j]), map.Z[j]);
        }
    }

    private static void Mesh(TextWriter writer, in Area area, string name, Mesh3D mesh)
    {
        var vertices = mesh.Vertices;
        for (var j = 0; j < vertices.Count; j++)
        {
            Row(writer, area, name, vertices[j].Position, vertices[j].Position.Z);
        }
    }

    // Clouds that still load stay out; a cloud from pages lies in its file.
    private static void Cloud(TextWriter writer, in Area area, string name, PointCloud3D cloud)
    {
        if (cloud.Pages is not null)
        {
            throw new InvalidOperationException("A cloud from pages lies in its file; export its points from the file, not from the chart.");
        }

        if (!cloud.IsLoaded)
        {
            return;
        }

        for (var j = 0; j < cloud.Count; j++)
        {
            Row(writer, area, name, new Point3D(cloud.X[j], cloud.Y[j], cloud.Z[j]), double.NaN);
        }
    }

    // An antenna pattern has its own coordinates: the angles and the gain, not places in the box.
    private static void Antenna(TextWriter writer, string name, AntennaPattern3D antenna)
    {
        for (var e = 0; e < antenna.Elevations.Length; e++)
        {
            for (var a = 0; a < antenna.Azimuths.Length; a++)
            {
                var gain = antenna.Gains[e, a];
                Row(writer, Area.Everything, name, new Point3D(antenna.Azimuths[a], antenna.Elevations[e], gain), gain);
            }
        }
    }

    private static void Columns(TextWriter writer, in Area area, string name, Bars3D bars)
    {
        var (columns, rows) = (bars.Data.Width, bars.Data.Height);
        for (var row = 0; row < rows; row++)
        {
            for (var column = 0; column < columns; column++)
            {
                double value = bars.Data[column, row];
                var x = bars.X.Min + ((column + 0.5) * (bars.X.Max - bars.X.Min) / columns);
                var y = bars.Y.Min + ((row + 0.5) * (bars.Y.Max - bars.Y.Min) / rows);
                Row(writer, area, name, new Point3D(x, y, value), value);
            }
        }
    }

    // The rows of the ring that the waterfall shows, the oldest first.
    private static void Waterfall(TextWriter writer, in Area area, string name, Waterfall3D waterfall)
    {
        var (columns, rows) = (waterfall.Data.Columns, waterfall.Data.Rows);
        var first = waterfall.Data.TotalRows - rows;
        for (var row = 0; row < rows; row++)
        {
            var y = ScenePicker.Across(waterfall.Y.Min, waterfall.Y.Max, row, rows);
            for (var column = 0; column < columns; column++)
            {
                if (waterfall.Data.TryRead(first + row, column, out var value))
                {
                    Row(writer, area, name, new Point3D(ScenePicker.Across(waterfall.X.Min, waterfall.X.Max, column, columns), y, value), value);
                }
            }
        }
    }

    // The points of a ring, the oldest first.
    private static void Points(TextWriter writer, in Area area, string name, Points3D points)
    {
        var (total, count) = (points.Total, points.Count);
        var first = total > points.Capacity ? (int)(total % points.Capacity) : 0;
        for (var i = 0; i < count; i++)
        {
            var place = points.GetSlot((first + i) % points.Capacity);
            Row(writer, area, name, place, double.NaN);
        }
    }

    private static void Row(TextWriter writer, in Area area, string name, in Point3D place, double value)
    {
        if (!area.Contains(place))
        {
            return;
        }

        Count(writer);
        writer.Write(name);
        writer.Write(',');
        writer.Write(Number(place.X));
        writer.Write(',');
        writer.Write(Number(place.Y));
        writer.Write(',');
        writer.Write(Number(place.Z));
        writer.Write(',');
        writer.Write(double.IsNaN(value) ? string.Empty : Number(value));
        writer.Write("\r\n");
    }

    private static string Number(double value) => value.ToString("R", CultureInfo.InvariantCulture);

    private readonly record struct Area(DoubleRange X, DoubleRange Y, DoubleRange Z)
    {
        public static Area Everything { get; } = new(new DoubleRange(double.MinValue, double.MaxValue), new DoubleRange(double.MinValue, double.MaxValue), new DoubleRange(double.MinValue, double.MaxValue));

        public bool Contains(in Point3D place) => Inside(X, place.X) && Inside(Y, place.Y) && Inside(Z, place.Z);

        private static bool Inside(DoubleRange range, double value) =>
            value >= Math.Min(range.Min, range.Max) && value <= Math.Max(range.Min, range.Max);
    }
}

/// <summary>A writer that counts the rows of a scene table written through it.</summary>
/// <param name="inner">The writer that receives the text.</param>
internal sealed class CountingWriter(TextWriter inner) : TextWriter
{
    /// <summary>Gets or sets the rows written so far.</summary>
    public int Rows { get; set; }

    /// <inheritdoc />
    public override System.Text.Encoding Encoding => inner.Encoding;

    /// <inheritdoc />
    public override void Write(char value) => inner.Write(value);

    /// <inheritdoc />
    public override void Write(string? value) => inner.Write(value);
}
