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

## See it live in two minutes

**Without .NET (Windows):** download `Tachyon.Charts.Showroom-Wpf-<version>-win-x64.zip` from
[Releases](../../releases), unpack it and start `Tachyon.Charts.Samples.Wpf.exe`. The configurator lies beside it,
`Tachyon.Charts.Configurator.Wpf.exe`. Releases also bring the showroom with Avalonia and the configurator alone for
Windows, Linux and macOS. The programs are not signed; see [Downloads](docs/guide/downloads.md) for the checksums.

**From source,** with the [.NET 10 SDK](https://dotnet.microsoft.com/download):

```bash
git clone https://github.com/MotoNero/tachyon_charts.git
cd tachyon_charts
dotnet run --project samples/Tachyon.Charts.Samples.Wpf -c Release            # showroom, WPF
dotnet run --project samples/Tachyon.Charts.Samples.Avalonia -c Release       # showroom, Avalonia
dotnet run --project src/Tachyon.Charts.Configurator.Wpf -c Release           # configurator, WPF
dotnet run --project src/Tachyon.Charts.Configurator.Avalonia -c Release      # configurator, Avalonia
```

**As a tool:** `dotnet tool install -g Tachyon.Charts.Configurator.Tool`, then `tachyon-configurator`.

The **showroom** lists every feature on a page of its own; theme and language are at the top right, F11 shows the
source code of a page, the red button records it as an MP4 video, and **Open in configurator** takes the page into
the **configurator**, where you click a chart together and copy its C#, XAML or a complete project.

## What you can build

Every picture is a scene of the showroom. Click one to see it larger.

<!-- gallery -->

### Large data and maps

<table>
  <tr>
    <td width="25%" valign="top"><a href="docs/images/gallery/large-file.jpg"><img src="docs/images/gallery/large-file.jpg" alt="Large file"></a><br><sub>Large file</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/digital-channels.jpg"><img src="docs/images/gallery/digital-channels.jpg" alt="Digital channels"></a><br><sub>Digital channels</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/scatter-file.jpg"><img src="docs/images/gallery/scatter-file.jpg" alt="Scatter file"></a><br><sub>Scatter file</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/heatmap-file.jpg"><img src="docs/images/gallery/heatmap-file.jpg" alt="Heatmap file"></a><br><sub>Heatmap file</sub></td>
  </tr>
  <tr>
    <td width="25%" valign="top"><a href="docs/images/gallery/recording.jpg"><img src="docs/images/gallery/recording.jpg" alt="Recording"></a><br><sub>Recording</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/world-map.jpg"><img src="docs/images/gallery/world-map.jpg" alt="World map"></a><br><sub>World map</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/tile-map.jpg"><img src="docs/images/gallery/tile-map.jpg" alt="Tile map"></a><br><sub>Tile map</sub></td>
  </tr>
</table>

### Medical

<table>
  <tr>
    <td width="25%" valign="top"><a href="docs/images/gallery/MedicalAxial.jpg"><img src="docs/images/gallery/MedicalAxial.jpg" alt="Medical axial"></a><br><sub>Medical axial</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/MedicalCoronal.jpg"><img src="docs/images/gallery/MedicalCoronal.jpg" alt="Medical coronal"></a><br><sub>Medical coronal</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/MedicalSagittal.jpg"><img src="docs/images/gallery/MedicalSagittal.jpg" alt="Medical sagittal"></a><br><sub>Medical sagittal</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/MedicalMeasurements.jpg"><img src="docs/images/gallery/MedicalMeasurements.jpg" alt="Medical measurements"></a><br><sub>Medical measurements</sub></td>
  </tr>
  <tr>
    <td width="25%" valign="top"><a href="docs/images/gallery/MedicalAnalysisSlice.jpg"><img src="docs/images/gallery/MedicalAnalysisSlice.jpg" alt="Medical analysis slice"></a><br><sub>Medical analysis slice</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/MedicalProfile.jpg"><img src="docs/images/gallery/MedicalProfile.jpg" alt="Medical profile"></a><br><sub>Medical profile</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/MedicalHistogram.jpg"><img src="docs/images/gallery/MedicalHistogram.jpg" alt="Medical histogram"></a><br><sub>Medical histogram</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/MedicalThoraxAxial.jpg"><img src="docs/images/gallery/MedicalThoraxAxial.jpg" alt="Medical thorax axial"></a><br><sub>Medical thorax axial</sub></td>
  </tr>
  <tr>
    <td width="25%" valign="top"><a href="docs/images/gallery/MedicalThoraxCoronal.jpg"><img src="docs/images/gallery/MedicalThoraxCoronal.jpg" alt="Medical thorax coronal"></a><br><sub>Medical thorax coronal</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/MedicalReformatSlice.jpg"><img src="docs/images/gallery/MedicalReformatSlice.jpg" alt="Medical reformat slice"></a><br><sub>Medical reformat slice</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/MedicalOblique.jpg"><img src="docs/images/gallery/MedicalOblique.jpg" alt="Medical oblique"></a><br><sub>Medical oblique</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/MedicalCurved.jpg"><img src="docs/images/gallery/MedicalCurved.jpg" alt="Medical curved"></a><br><sub>Medical curved</sub></td>
  </tr>
  <tr>
    <td width="25%" valign="top"><a href="docs/images/gallery/MedicalMpr.jpg"><img src="docs/images/gallery/MedicalMpr.jpg" alt="Medical MPR"></a><br><sub>Medical MPR</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/MedicalSegmentationVolume.jpg"><img src="docs/images/gallery/MedicalSegmentationVolume.jpg" alt="Medical segmentation volume"></a><br><sub>Medical segmentation volume</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/MedicalMeasurements3D.jpg"><img src="docs/images/gallery/MedicalMeasurements3D.jpg" alt="Medical measurements 3D"></a><br><sub>Medical measurements 3D</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/MedicalSegmentationSurface.jpg"><img src="docs/images/gallery/MedicalSegmentationSurface.jpg" alt="Medical segmentation surface"></a><br><sub>Medical segmentation surface</sub></td>
  </tr>
</table>

### 3D

<table>
  <tr>
    <td width="25%" valign="top"><a href="docs/images/gallery/Box3D.jpg"><img src="docs/images/gallery/Box3D.jpg" alt="Box 3D"></a><br><sub>Box 3D</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/Surface3D.jpg"><img src="docs/images/gallery/Surface3D.jpg" alt="Surface 3D"></a><br><sub>Surface 3D</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/Surface3DGap.jpg"><img src="docs/images/gallery/Surface3DGap.jpg" alt="Surface 3D gap"></a><br><sub>Surface 3D gap</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/Contours3D.jpg"><img src="docs/images/gallery/Contours3D.jpg" alt="Contours 3D"></a><br><sub>Contours 3D</sub></td>
  </tr>
  <tr>
    <td width="25%" valign="top"><a href="docs/images/gallery/Contours3DWalls.jpg"><img src="docs/images/gallery/Contours3DWalls.jpg" alt="Contours 3D walls"></a><br><sub>Contours 3D walls</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/Contours3DChosen.jpg"><img src="docs/images/gallery/Contours3DChosen.jpg" alt="Contours 3D chosen"></a><br><sub>Contours 3D chosen</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/Map3D.jpg"><img src="docs/images/gallery/Map3D.jpg" alt="Map 3D"></a><br><sub>Map 3D</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/Line3D.jpg"><img src="docs/images/gallery/Line3D.jpg" alt="Line 3D"></a><br><sub>Line 3D</sub></td>
  </tr>
  <tr>
    <td width="25%" valign="top"><a href="docs/images/gallery/Scatter3D.jpg"><img src="docs/images/gallery/Scatter3D.jpg" alt="Scatter 3D"></a><br><sub>Scatter 3D</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/Plane3D.jpg"><img src="docs/images/gallery/Plane3D.jpg" alt="Plane 3D"></a><br><sub>Plane 3D</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/Model3D.jpg"><img src="docs/images/gallery/Model3D.jpg" alt="Model 3D"></a><br><sub>Model 3D</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/Knot3D.jpg"><img src="docs/images/gallery/Knot3D.jpg" alt="Knot 3D"></a><br><sub>Knot 3D</sub></td>
  </tr>
  <tr>
    <td width="25%" valign="top"><a href="docs/images/gallery/Pie3D.jpg"><img src="docs/images/gallery/Pie3D.jpg" alt="Pie 3D"></a><br><sub>Pie 3D</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/Donut3D.jpg"><img src="docs/images/gallery/Donut3D.jpg" alt="Donut 3D"></a><br><sub>Donut 3D</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/Planes3D.jpg"><img src="docs/images/gallery/Planes3D.jpg" alt="Planes 3D"></a><br><sub>Planes 3D</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/Bubbles3D.jpg"><img src="docs/images/gallery/Bubbles3D.jpg" alt="Bubbles 3D"></a><br><sub>Bubbles 3D</sub></td>
  </tr>
  <tr>
    <td width="25%" valign="top"><a href="docs/images/gallery/Bubbles1M3D.jpg"><img src="docs/images/gallery/Bubbles1M3D.jpg" alt="A million bubbles 3D"></a><br><sub>A million bubbles 3D</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/Plane3DTypes.jpg"><img src="docs/images/gallery/Plane3DTypes.jpg" alt="Plane 3D types"></a><br><sub>Plane 3D types</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/Cloud3D.jpg"><img src="docs/images/gallery/Cloud3D.jpg" alt="Cloud 3D"></a><br><sub>Cloud 3D</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/Volume3DSlices.jpg"><img src="docs/images/gallery/Volume3DSlices.jpg" alt="Volume 3D slices"></a><br><sub>Volume 3D slices</sub></td>
  </tr>
  <tr>
    <td width="25%" valign="top"><a href="docs/images/gallery/Volume3DThrough.jpg"><img src="docs/images/gallery/Volume3DThrough.jpg" alt="Volume 3D through"></a><br><sub>Volume 3D through</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/Volume3DMixed.jpg"><img src="docs/images/gallery/Volume3DMixed.jpg" alt="Volume 3D mixed"></a><br><sub>Volume 3D mixed</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/Volume3DMaximum.jpg"><img src="docs/images/gallery/Volume3DMaximum.jpg" alt="Volume 3D maximum"></a><br><sub>Volume 3D maximum</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/Volume3DSurface.jpg"><img src="docs/images/gallery/Volume3DSurface.jpg" alt="Volume 3D surface"></a><br><sub>Volume 3D surface</sub></td>
  </tr>
  <tr>
    <td width="25%" valign="top"><a href="docs/images/gallery/Coupled3D.jpg"><img src="docs/images/gallery/Coupled3D.jpg" alt="Coupled 3D"></a><br><sub>Coupled 3D</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/Bars3D.jpg"><img src="docs/images/gallery/Bars3D.jpg" alt="Bars 3D"></a><br><sub>Bars 3D</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/Bars3DParallel.jpg"><img src="docs/images/gallery/Bars3DParallel.jpg" alt="Bars 3D parallel"></a><br><sub>Bars 3D parallel</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/Line3DBends.jpg"><img src="docs/images/gallery/Line3DBends.jpg" alt="Line 3D bends"></a><br><sub>Line 3D bends</sub></td>
  </tr>
  <tr>
    <td width="25%" valign="top"><a href="docs/images/gallery/Antenna3D.jpg"><img src="docs/images/gallery/Antenna3D.jpg" alt="Antenna 3D"></a><br><sub>Antenna 3D</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/Antenna3DPole.jpg"><img src="docs/images/gallery/Antenna3DPole.jpg" alt="Antenna 3D pole"></a><br><sub>Antenna 3D pole</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/Waterfall3D.jpg"><img src="docs/images/gallery/Waterfall3D.jpg" alt="Waterfall 3D"></a><br><sub>Waterfall 3D</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/Waterfall3DLines.jpg"><img src="docs/images/gallery/Waterfall3DLines.jpg" alt="Waterfall 3D lines"></a><br><sub>Waterfall 3D lines</sub></td>
  </tr>
  <tr>
    <td width="25%" valign="top"><a href="docs/images/gallery/Waterfall3DMask.jpg"><img src="docs/images/gallery/Waterfall3DMask.jpg" alt="Waterfall 3D mask"></a><br><sub>Waterfall 3D mask</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/Mesh3DLit.jpg"><img src="docs/images/gallery/Mesh3DLit.jpg" alt="Mesh 3D lit"></a><br><sub>Mesh 3D lit</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/Mesh3DFlat.jpg"><img src="docs/images/gallery/Mesh3DFlat.jpg" alt="Mesh 3D flat"></a><br><sub>Mesh 3D flat</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/Mesh3DTransparent.jpg"><img src="docs/images/gallery/Mesh3DTransparent.jpg" alt="Mesh 3D transparent"></a><br><sub>Mesh 3D transparent</sub></td>
  </tr>
  <tr>
    <td width="25%" valign="top"><a href="docs/images/gallery/Box3DLogAxis.jpg"><img src="docs/images/gallery/Box3DLogAxis.jpg" alt="Box 3D log axis"></a><br><sub>Box 3D log axis</sub></td>
  </tr>
</table>

### Instruments

<table>
  <tr>
    <td width="25%" valign="top"><a href="docs/images/gallery/Oscilloscope.jpg"><img src="docs/images/gallery/Oscilloscope.jpg" alt="Oscilloscope"></a><br><sub>Oscilloscope</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/ColorGrade.jpg"><img src="docs/images/gallery/ColorGrade.jpg" alt="Color grade"></a><br><sub>Color grade</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/Spectrum.jpg"><img src="docs/images/gallery/Spectrum.jpg" alt="Spectrum"></a><br><sub>Spectrum</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/Network.jpg"><img src="docs/images/gallery/Network.jpg" alt="Network"></a><br><sub>Network</sub></td>
  </tr>
  <tr>
    <td width="25%" valign="top"><a href="docs/images/gallery/Sweep.jpg"><img src="docs/images/gallery/Sweep.jpg" alt="Sweep"></a><br><sub>Sweep</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/Stepping.jpg"><img src="docs/images/gallery/Stepping.jpg" alt="Stepping"></a><br><sub>Stepping</sub></td>
  </tr>
</table>

### Science

<table>
  <tr>
    <td width="25%" valign="top"><a href="docs/images/gallery/Smith.jpg"><img src="docs/images/gallery/Smith.jpg" alt="Smith"></a><br><sub>Smith</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/Ternary.jpg"><img src="docs/images/gallery/Ternary.jpg" alt="Ternary"></a><br><sub>Ternary</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/ParallelCoordinates.jpg"><img src="docs/images/gallery/ParallelCoordinates.jpg" alt="Parallel coordinates"></a><br><sub>Parallel coordinates</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/Polar.jpg"><img src="docs/images/gallery/Polar.jpg" alt="Polar"></a><br><sub>Polar</sub></td>
  </tr>
  <tr>
    <td width="25%" valign="top"><a href="docs/images/gallery/Radar.jpg"><img src="docs/images/gallery/Radar.jpg" alt="Radar"></a><br><sub>Radar</sub></td>
  </tr>
</table>

### Rasters and areas

<table>
  <tr>
    <td width="25%" valign="top"><a href="docs/images/gallery/Colormaps.jpg"><img src="docs/images/gallery/Colormaps.jpg" alt="Colormaps"></a><br><sub>Colormaps</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/Heatmap4k.jpg"><img src="docs/images/gallery/Heatmap4k.jpg" alt="Heatmap 4096²"></a><br><sub>Heatmap 4096²</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/HeatmapNonUniform.jpg"><img src="docs/images/gallery/HeatmapNonUniform.jpg" alt="Uneven heatmap"></a><br><sub>Uneven heatmap</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/Spectrogram.jpg"><img src="docs/images/gallery/Spectrogram.jpg" alt="Spectrogram"></a><br><sub>Spectrogram</sub></td>
  </tr>
  <tr>
    <td width="25%" valign="top"><a href="docs/images/gallery/Contour.jpg"><img src="docs/images/gallery/Contour.jpg" alt="Contour"></a><br><sub>Contour</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/ContourLabels.jpg"><img src="docs/images/gallery/ContourLabels.jpg" alt="Contour labels"></a><br><sub>Contour labels</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/Polygons.jpg"><img src="docs/images/gallery/Polygons.jpg" alt="Polygons"></a><br><sub>Polygons</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/HeatmapInAnArea.jpg"><img src="docs/images/gallery/HeatmapInAnArea.jpg" alt="Heatmap in an area"></a><br><sub>Heatmap in an area</sub></td>
  </tr>
</table>

### Finance and planning

<table>
  <tr>
    <td width="25%" valign="top"><a href="docs/images/gallery/Candles.jpg"><img src="docs/images/gallery/Candles.jpg" alt="Candles"></a><br><sub>Candles</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/OhlcLight.jpg"><img src="docs/images/gallery/OhlcLight.jpg" alt="OHLC bars"></a><br><sub>OHLC bars</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/MarketProfile.jpg"><img src="docs/images/gallery/MarketProfile.jpg" alt="Market profile"></a><br><sub>Market profile</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/Drawings.jpg"><img src="docs/images/gallery/Drawings.jpg" alt="Drawings"></a><br><sub>Drawings</sub></td>
  </tr>
  <tr>
    <td width="25%" valign="top"><a href="docs/images/gallery/DrawingPatterns.jpg"><img src="docs/images/gallery/DrawingPatterns.jpg" alt="Drawing patterns"></a><br><sub>Drawing patterns</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/Gantt.jpg"><img src="docs/images/gallery/Gantt.jpg" alt="Gantt"></a><br><sub>Gantt</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/GanttCollapsedLight.jpg"><img src="docs/images/gallery/GanttCollapsedLight.jpg" alt="Gantt, groups closed"></a><br><sub>Gantt, groups closed</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/CandlesWithoutWeekends.jpg"><img src="docs/images/gallery/CandlesWithoutWeekends.jpg" alt="Candles without weekends"></a><br><sub>Candles without weekends</sub></td>
  </tr>
</table>

### Statistics and business

<table>
  <tr>
    <td width="25%" valign="top"><a href="docs/images/gallery/ErrorBars.jpg"><img src="docs/images/gallery/ErrorBars.jpg" alt="Error bars"></a><br><sub>Error bars</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/Stem.jpg"><img src="docs/images/gallery/Stem.jpg" alt="Stem"></a><br><sub>Stem</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/BarsGrouped.jpg"><img src="docs/images/gallery/BarsGrouped.jpg" alt="Bars grouped"></a><br><sub>Bars grouped</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/BarsStacked.jpg"><img src="docs/images/gallery/BarsStacked.jpg" alt="Bars stacked"></a><br><sub>Bars stacked</sub></td>
  </tr>
  <tr>
    <td width="25%" valign="top"><a href="docs/images/gallery/BarsPercent.jpg"><img src="docs/images/gallery/BarsPercent.jpg" alt="Bars percent"></a><br><sub>Bars percent</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/BarsHorizontal.jpg"><img src="docs/images/gallery/BarsHorizontal.jpg" alt="Bars horizontal"></a><br><sub>Bars horizontal</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/Histogram.jpg"><img src="docs/images/gallery/Histogram.jpg" alt="Histogram"></a><br><sub>Histogram</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/CategoryAxis.jpg"><img src="docs/images/gallery/CategoryAxis.jpg" alt="Category axis"></a><br><sub>Category axis</sub></td>
  </tr>
  <tr>
    <td width="25%" valign="top"><a href="docs/images/gallery/CategoryThinning.jpg"><img src="docs/images/gallery/CategoryThinning.jpg" alt="Category thinning"></a><br><sub>Category thinning</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/BoxViolin.jpg"><img src="docs/images/gallery/BoxViolin.jpg" alt="Box and violin"></a><br><sub>Box and violin</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/Pie.jpg"><img src="docs/images/gallery/Pie.jpg" alt="Pie"></a><br><sub>Pie</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/DonutLight.jpg"><img src="docs/images/gallery/DonutLight.jpg" alt="Donut"></a><br><sub>Donut</sub></td>
  </tr>
</table>

### Points and areas

<table>
  <tr>
    <td width="25%" valign="top"><a href="docs/images/gallery/PointCloud50M.jpg"><img src="docs/images/gallery/PointCloud50M.jpg" alt="50 million points"></a><br><sub>50 million points</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/Bubble.jpg"><img src="docs/images/gallery/Bubble.jpg" alt="Bubble"></a><br><sub>Bubble</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/Area.jpg"><img src="docs/images/gallery/Area.jpg" alt="Area"></a><br><sub>Area</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/AreaStacked.jpg"><img src="docs/images/gallery/AreaStacked.jpg" alt="Area stacked"></a><br><sub>Area stacked</sub></td>
  </tr>
  <tr>
    <td width="25%" valign="top"><a href="docs/images/gallery/Band.jpg"><img src="docs/images/gallery/Band.jpg" alt="Band"></a><br><sub>Band</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/ScatterMarkers.jpg"><img src="docs/images/gallery/ScatterMarkers.jpg" alt="Scatter markers"></a><br><sub>Scatter markers</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/ScatterPerPointColor.jpg"><img src="docs/images/gallery/ScatterPerPointColor.jpg" alt="Scatter per point color"></a><br><sub>Scatter per point color</sub></td>
  </tr>
</table>

### Interaction and annotations

<table>
  <tr>
    <td width="25%" valign="top"><a href="docs/images/gallery/ZoomPreview.jpg"><img src="docs/images/gallery/ZoomPreview.jpg" alt="Zoom preview"></a><br><sub>Zoom preview</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/Crosshair.jpg"><img src="docs/images/gallery/Crosshair.jpg" alt="Crosshair"></a><br><sub>Crosshair</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/CrosshairSnap.jpg"><img src="docs/images/gallery/CrosshairSnap.jpg" alt="Crosshair snap"></a><br><sub>Crosshair snap</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/Rollover.jpg"><img src="docs/images/gallery/Rollover.jpg" alt="Rollover"></a><br><sub>Rollover</sub></td>
  </tr>
  <tr>
    <td width="25%" valign="top"><a href="docs/images/gallery/Annotations.jpg"><img src="docs/images/gallery/Annotations.jpg" alt="Annotations"></a><br><sub>Annotations</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/AnnotationStyles.jpg"><img src="docs/images/gallery/AnnotationStyles.jpg" alt="Annotation styles"></a><br><sub>Annotation styles</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/TextFonts.jpg"><img src="docs/images/gallery/TextFonts.jpg" alt="Text fonts"></a><br><sub>Text fonts</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/AnnotationSymbols.jpg"><img src="docs/images/gallery/AnnotationSymbols.jpg" alt="Annotation symbols"></a><br><sub>Annotation symbols</sub></td>
  </tr>
  <tr>
    <td width="25%" valign="top"><a href="docs/images/gallery/Selection.jpg"><img src="docs/images/gallery/Selection.jpg" alt="Selection"></a><br><sub>Selection</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/MeasureCursors.jpg"><img src="docs/images/gallery/MeasureCursors.jpg" alt="Measure cursors"></a><br><sub>Measure cursors</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/Legend.jpg"><img src="docs/images/gallery/Legend.jpg" alt="Legend"></a><br><sub>Legend</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/CrosshairValues.jpg"><img src="docs/images/gallery/CrosshairValues.jpg" alt="Crosshair values"></a><br><sub>Crosshair values</sub></td>
  </tr>
  <tr>
    <td width="25%" valign="top"><a href="docs/images/gallery/CrosshairValuesTurned.jpg"><img src="docs/images/gallery/CrosshairValuesTurned.jpg" alt="Crosshair values turned"></a><br><sub>Crosshair values turned</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/Legends.jpg"><img src="docs/images/gallery/Legends.jpg" alt="Legends"></a><br><sub>Legends</sub></td>
  </tr>
</table>

### Axes and layout

<table>
  <tr>
    <td width="25%" valign="top"><a href="docs/images/gallery/GroupStacked.jpg"><img src="docs/images/gallery/GroupStacked.jpg" alt="Group stacked"></a><br><sub>Group stacked</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/Overview.jpg"><img src="docs/images/gallery/Overview.jpg" alt="Overview"></a><br><sub>Overview</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/LogAxis.jpg"><img src="docs/images/gallery/LogAxis.jpg" alt="Log axis"></a><br><sub>Log axis</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/ScaleBreak.jpg"><img src="docs/images/gallery/ScaleBreak.jpg" alt="Scale break"></a><br><sub>Scale break</sub></td>
  </tr>
  <tr>
    <td width="25%" valign="top"><a href="docs/images/gallery/AxesInTheOrigin.jpg"><img src="docs/images/gallery/AxesInTheOrigin.jpg" alt="Axes in the origin"></a><br><sub>Axes in the origin</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/DepthProfile.jpg"><img src="docs/images/gallery/DepthProfile.jpg" alt="Depth profile"></a><br><sub>Depth profile</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/GridBands.jpg"><img src="docs/images/gallery/GridBands.jpg" alt="Grid bands"></a><br><sub>Grid bands</sub></td>
  </tr>
</table>

### Themes

<table>
  <tr>
    <td width="25%" valign="top"><a href="docs/images/gallery/GlowNeon.jpg"><img src="docs/images/gallery/GlowNeon.jpg" alt="Glow neon"></a><br><sub>Glow neon</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/Gradients.jpg"><img src="docs/images/gallery/Gradients.jpg" alt="Gradients"></a><br><sub>Gradients</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/ThemeHighContrast.jpg"><img src="docs/images/gallery/ThemeHighContrast.jpg" alt="Theme high contrast"></a><br><sub>Theme high contrast</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/ThemeNeon.jpg"><img src="docs/images/gallery/ThemeNeon.jpg" alt="Theme neon"></a><br><sub>Theme neon</sub></td>
  </tr>
  <tr>
    <td width="25%" valign="top"><a href="docs/images/gallery/ThemePaper.jpg"><img src="docs/images/gallery/ThemePaper.jpg" alt="Theme paper"></a><br><sub>Theme paper</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/ThemeInstrument.jpg"><img src="docs/images/gallery/ThemeInstrument.jpg" alt="Theme instrument"></a><br><sub>Theme instrument</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/ThemeSignal.jpg"><img src="docs/images/gallery/ThemeSignal.jpg" alt="Theme signal"></a><br><sub>Theme signal</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/ThemeDark.jpg"><img src="docs/images/gallery/ThemeDark.jpg" alt="Theme dark"></a><br><sub>Theme dark</sub></td>
  </tr>
  <tr>
    <td width="25%" valign="top"><a href="docs/images/gallery/ThemeLight.jpg"><img src="docs/images/gallery/ThemeLight.jpg" alt="Theme light"></a><br><sub>Theme light</sub></td>
  </tr>
</table>

### Lines

<table>
  <tr>
    <td width="25%" valign="top"><a href="docs/images/gallery/LineBasic.jpg"><img src="docs/images/gallery/LineBasic.jpg" alt="Line basic"></a><br><sub>Line basic</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/LineDash.jpg"><img src="docs/images/gallery/LineDash.jpg" alt="Line dash"></a><br><sub>Line dash</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/LineStep.jpg"><img src="docs/images/gallery/LineStep.jpg" alt="Line step"></a><br><sub>Line step</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/LineGaps.jpg"><img src="docs/images/gallery/LineGaps.jpg" alt="Line gaps"></a><br><sub>Line gaps</sub></td>
  </tr>
  <tr>
    <td width="25%" valign="top"><a href="docs/images/gallery/LineFifoWrap.jpg"><img src="docs/images/gallery/LineFifoWrap.jpg" alt="Rolling line"></a><br><sub>Rolling line</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/Spline.jpg"><img src="docs/images/gallery/Spline.jpg" alt="Spline"></a><br><sub>Spline</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/LastValue.jpg"><img src="docs/images/gallery/LastValue.jpg" alt="Last value"></a><br><sub>Last value</sub></td>
    <td width="25%" valign="top"><a href="docs/images/gallery/ValueLabels.jpg"><img src="docs/images/gallery/ValueLabels.jpg" alt="Value labels"></a><br><sub>Value labels</sub></td>
  </tr>
</table>

<!-- /gallery -->

## Use it in your app

```bash
dotnet add package Tachyon.Charts.Wpf        # or Tachyon.Charts.Avalonia
dotnet add package Tachyon.Charts.ThreeD.Wpf # 3D, optional; also .Medical, .Geo, .Icons, .Hdf5
```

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

## No code? Use the configurator

![The configurator with a spectrum analyzer: settings on the left, the chart in the middle, the generated C# on the right](docs/images/configurator.png)

Click a chart together and take the code: fluent C#, view model, XAML window or a complete WPF or Avalonia project.
Every page of the showroom opens in it. [Configurator guide](docs/guide/configurator.md)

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
