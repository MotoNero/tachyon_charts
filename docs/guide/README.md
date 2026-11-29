# Tachyon Charts guide

Tachyon Charts draws large amounts of data in real time, in WPF and Avalonia, on the GPU and on the CPU when needed.

**Start here:** [Getting started](getting-started.md), or put a chart together in the [Configurator](configurator.md) and take its code. Coming from OxyPlot? See [Moving from OxyPlot](migration-oxyplot.md).

| Topic | Page |
|---|---|
| Data, streaming, lists | [data.md](data.md) |
| Lines | [lines.md](lines.md) |
| Point clouds | [scatter.md](scatter.md) |
| Error bars and stems | [measurements.md](measurements.md) |
| Oscilloscope, spectrum, network analysis, languages | [instruments.md](instruments.md) |
| Smith chart, ternary plot, parallel coordinates | [scientific.md](scientific.md) |
| Areas and bars | [areas-bars.md](areas-bars.md) |
| Histogram, box plot, violin | [statistics.md](statistics.md) |
| Polar and radar | [polar.md](polar.md) |
| Pie and donut | [pie.md](pie.md) |
| Candles, OHLC bars, volume, market profile | [finance.md](finance.md) |
| Drawing tools: Fibonacci, channels, pitchfork, patterns | [drawings.md](drawings.md) |
| Gantt and time lines | [gantt.md](gantt.md) |
| Sweep and stepping monitors | [sweep.md](sweep.md) |
| Polygons, heatmap inside an area | [polygons.md](polygons.md) |
| Heatmap, spectrogram, contour | [rasters.md](rasters.md) |
| Axes | [axes.md](axes.md) |
| Mouse and keyboard | [interaction.md](interaction.md) |
| Annotations | [annotations.md](annotations.md) |
| Groups and several charts | [groups.md](groups.md) |
| Themes and effects | [themes.md](themes.md) |
| Large data: files larger than memory, recording for hours, digital channels, CSV and HDF5 | [large-data.md](large-data.md) |
| Maps: countries of the world, projections, tiles from a server, shapefiles | [geo.md](geo.md) |
| Your own theme: JSON, XAML, all keys | [custom-themes.md](custom-themes.md) |
| Export, clipboard, printing | [export.md](export.md) |
| Configurator: put a chart together, take its code | [configurator.md](configurator.md) |
| GPU, fallback, diagnostics | [renderer.md](renderer.md) |
| Accessibility | [accessibility.md](accessibility.md) |
| 3D charts: types, operation, themes | [3d.md](3d.md) |
| Medical images, privacy, regulatory scope | [medical.md](medical.md) |
| Moving from OxyPlot | [migration-oxyplot.md](migration-oxyplot.md) |
| Downloads: unsigned, how to check them | [downloads.md](downloads.md) |

The complete public API is listed in [`docs/api/`](../api/).

## Features at a glance

- Lines, scatter and density, bubbles, area, band, bars, error bars, stems, histogram, box plot, violin, pie and donut
- Gantt and time lines: rows in collapsible groups, dependencies, milestones, 100 000 tasks at 60 frames per second
- Polygons with holes, 10 000 of them at 60 frames per second, and heatmaps cut out to an area
- Finance: candles and OHLC bars from a thread-safe candle store, a million candles at 60 frames per second, volume in a pane of its own, market profile with point of control and value area
- Drawing tools: trend line, Fibonacci retracement and extension, channel, pitchfork, Elliott waves, XABCD, head and shoulders and a free brush, fixed to values, saved as JSON
- Numeric, time, logarithmic and category axes, stacked panes, linked charts, scale breaks and hidden times such as weekends, axes that cross in the origin, charts turned with the X axis down for depth profiles
- Zoom, pan, crosshair with the values of all series at the pointer, tooltip, lasso selection, measuring cursors, annotations with styled labels (place, size, font, plate, frame, turn along the line, signs and more than 4 000 Material Symbols from the package `Tachyon.Charts.Icons`) and dashed lines, one undo chain for navigation and drawings
- Several legends per chart, inside or outside the plot, each with its own series; a click switches a series off and on
- Files larger than memory: column files mapped into memory, a pyramid of extremes built on all cores and kept beside the file, a coarse picture at once with a „Refining“ plate, pages read ahead while panning; recording live values for hours into a ring of files on the disk, the view rolling over billions; CSV (over 1 GB per second) and HDF5 converted once ([large data](large-data.md))
- Scatter from files: a billion points and more as a density, sorted once into tiles beside the file; wide views from a count grid, narrow ones from the points themselves, a single point far out never lost
- Maps without the internet: the countries of the world in three levels of detail, Equal Earth, Web Mercator and plain projections, layers of data on top, a reader of ESRI shapefiles, and tiles from a server the application names, with a cache and the notice of their source (package `Tachyon.Charts.Geo`)
- 3D point clouds from files: a billion points and more, sorted once into pages beside the file; a sample of every page at once, the pages in view onto the GPU as the view needs them
- Heatmaps and spectrograms from files: rasters of 64k × 64k cells or millions of rows, read through stages built once beside the file that keep the mean or the peaks
- Digital channels: signals of two levels kept as their changes or as one bit per point, a hundred billion points in a channel, many channels one above the other, no edge lost even of a single point
- Signal tools without dependencies: FFT, FIR and biquad filters, generators
- Fonts for title, axes and labels: Roboto in four cuts and Roboto Slab embedded, installed families too, all in one glyph atlas ([fonts](themes.md#fonts))
- English and German texts, numbers and month names, switchable at runtime
