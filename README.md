<h1>
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="docs/images/logo/tachyon-charts-lockup-dark-transparent.svg">
    <img alt="Tachyon Charts" src="docs/images/logo/tachyon-charts-lockup-light-transparent.svg" width="440">
  </picture>
</h1>

**Charts at the speed of your GPU, for .NET 10.** 100 million points per line, billions straight from the disk,
instruments, 3D and medical imaging. Built for test and measurement, laboratories and science. WPF and Avalonia, on
WebGPU, with a CPU fallback through Skia.

![The showroom app with a four-channel oscilloscope](docs/images/app-oscilloscope.png)

> **Status:** version 1.0, see [Releases](../../releases). The public API stays compatible within 1.x.

[![A tour of the showroom and the configurator, 3 min 44 s](docs/images/demo-video.png)](../../releases/tag/demo)

## At a glance

Measured on a laptop with an RTX 4070 Laptop GPU:

| | |
|---|---:|
| Line with 100 million points, zoom and pan (4K) | **158 FPS** |
| File of 21 GB (2.7 billion values): first picture | **0.3 s** |
| Digital channel of 100 billion points, zoom and pan | **over 290 FPS** |
| Point cloud of 100 million points, turning, full screen | **115 FPS** |
| Volume 512³, turning, full screen | **up to 118 FPS** |
| CT series of 2 GB: slices, windowing and 3D | **62 FPS** |
| Nearest of 100 million points under the pointer | **0.4 ms** |
| Chart at rest | **0.02 % CPU** |

All numbers: [Performance](docs/guide/performance.md).

## Why Tachyon Charts

- **Files larger than memory.** Billions of values from the disk, a first picture in a third of a second, no outlier
  lost. CSV of 5 GB converted in about 4 s.
- **Live without stutter.** Stream from any thread; record ten million values per second for hours.
- **Instruments included.** Oscilloscope, spectrum analyzer, network analyzer, sweep monitors, ready to use.
- **3D and medical as add-ons.** Surfaces, point clouds, volumes, models; DICOM and NIfTI with MPR and measuring.
- **Runs everywhere.** GPU, software adapter or CPU, chosen automatically, also over remote desktop.
- **Ready for reports.** PNG, SVG, PDF, CSV, printing and MP4 videos.

## What you can build

<table>
  <tr>
    <td><img src="docs/images/large-file.png" alt="A line from a file of billions of values"><br><b>Large data</b> · billions from files</td>
    <td><img src="docs/images/digital-channels.png" alt="Digital channels"><br><b>Digital</b> · 100 billion points per channel</td>
    <td><img src="docs/images/network.png" alt="A network analyzer"><br><b>Instruments</b> · scope, spectrum, network</td>
  </tr>
  <tr>
    <td><img src="docs/images/heatmap.png" alt="A heatmap of 16 million cells"><br><b>Rasters</b> · heatmaps, spectrograms, contours</td>
    <td><img src="docs/images/point-cloud.png" alt="50 million points as a density"><br><b>Density</b> · 50 million points</td>
    <td><img src="docs/images/candles.png" alt="OHLC bars"><br><b>Finance</b> · candles, volume, market profile</td>
  </tr>
  <tr>
    <td><img src="docs/images/3d-surface.png" alt="A 3D surface"><br><b>3D</b> · surfaces up to 4096 × 4096</td>
    <td><img src="docs/images/3d-cloud.png" alt="A 3D point cloud"><br><b>Point clouds</b> · up to a billion points</td>
    <td><img src="docs/images/3d-volume-surface.png" alt="A volume"><br><b>Volumes</b> · slices, look-through, surfaces</td>
  </tr>
  <tr>
    <td><img src="docs/images/medical-mpr.png" alt="Medical MPR"><br><b>Medical</b> · MPR, segmentation, measuring</td>
    <td><img src="docs/images/world-map.png" alt="A world map"><br><b>Maps</b> · offline, shapefiles, tiles</td>
    <td><img src="docs/images/3d-antenna.png" alt="An antenna pattern"><br><b>Antennas</b> · patterns in 3D</td>
  </tr>
  <tr>
    <td><img src="docs/images/violin.png" alt="Violin plots"><br><b>Statistics</b> · box, violin, histogram</td>
    <td><img src="docs/images/polar.png" alt="A polar chart"><br><b>Science</b> · polar, Smith, ternary</td>
    <td><img src="docs/images/pie.png" alt="A pie chart"><br><b>Business</b> · pie, bars, Gantt</td>
  </tr>
</table>

More pictures of every type: [Gallery](docs/guide/gallery.md).

## Quick start

```csharp
using Tachyon.Charts.Core.Data;
using Tachyon.Charts.Wpf; // or Tachyon.Charts.Avalonia

var data = new DataSource<double, double>();
for (var i = 0; i < 1000; i++)
{
    data.Append(i * 0.01, Math.Sin(i * 0.01));
}

var chart = new Chart().Configure(c => c
    .Title("Signal")
    .XAxis(a => a.Numeric("x").Title("Time in s").AutoRange())
    .YAxis(a => a.Numeric("y").Title("Value").AutoRange())
    .AddLine(data, s => s.Thickness(2))
    .Modifiers(m => m.ZoomPan().RubberBand().Crosshair().Tooltip()));
```

An oscilloscope is just as short:

```csharp
var display = new ScopeDisplay { TimePerDivision = 1e-3 };
var channel = display.AddChannel();
chart.Configure(c => c.Oscilloscope(display).Theme(BuiltInThemes.Instrument));

channel.SetWaveform(time, volts); // from your measuring thread
```

More in [Getting started](docs/guide/getting-started.md) and the [3D guide](docs/guide/3d.md).

## Try it

Download the showroom from [Releases](../../releases), unpack and start the `.exe`, no .NET needed. The programs are not
signed; see [Downloads](docs/guide/downloads.md) for the checksums. From source with the .NET 10 SDK:

```bash
dotnet run --project samples/Tachyon.Charts.Samples.Wpf -c Release
```

## No code? Use the configurator

![The configurator with a spectrum analyzer: settings on the left, the chart in the middle, the generated C# on the right](docs/images/configurator.png)

Click a chart together and take the code: fluent C#, view model, XAML window or a complete WPF or Avalonia project.
Every page of the showroom opens in it. [Configurator guide](docs/guide/configurator.md)

```bash
dotnet tool install -g Tachyon.Charts.Configurator.Tool   # then: tachyon-configurator
```

## Medical data

`Tachyon.Charts.Medical` reads DICOM and NIfTI privacy-first (pixels and geometry only, no patient information) and
shows linked slices, 3D, segmentations and measurements in millimetres.
[Medical data and privacy](docs/guide/medical.md)

Tachyon Charts is not a medical device and is not approved or certified for diagnosis or therapy under the EU Medical
Device Regulation (MDR). The application developer and operator remain responsible for the intended use, validation,
privacy and every applicable regulatory requirement.

## Documentation

- [User guide](docs/guide/README.md): every feature, one page each
- [Getting started](docs/guide/getting-started.md) · [Configurator](docs/guide/configurator.md) · [Gallery](docs/guide/gallery.md)
- [Large data](docs/guide/large-data.md) · [3D charts](docs/guide/3d.md) · [Maps](docs/guide/geo.md) · [Medical data](docs/guide/medical.md)
- [Instruments](docs/guide/instruments.md) · [Finance](docs/guide/finance.md) · [Annotations](docs/guide/annotations.md) · [Drawing tools](docs/guide/drawings.md)
- [Your own theme](docs/guide/custom-themes.md) · [Performance](docs/guide/performance.md) · [Downloads](docs/guide/downloads.md)
- [Moving from OxyPlot](docs/guide/migration-oxyplot.md) · [API lists](docs/api)

## Build

```bash
dotnet build Tachyon.Charts.sln -c Release
```

## License

Licensed under the [Apache License 2.0](LICENSE). See [NOTICE](NOTICE).
