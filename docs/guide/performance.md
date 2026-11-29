# Performance

Offscreen on an RTX 4070 Laptop GPU at 4K.

| Scenario | Result |
|---|---:|
| Line, 100 million points, zoom and pan | 158 FPS |
| Scatter, 10 million points with own colors | 79 FPS |
| Streaming, 10 series at 100k points/s | 147 FPS |
| Spectrogram 4096 × 4096 | 270 FPS |
| Nearest point, 100 million points | 0.4 ms |

3D in a real full-screen window (2560 × 1440) on the same GPU while the view turns, with the frame rate cap of the chart raised from 60 to 120:

| Scenario | Result |
|---|---:|
| Point cloud, 100 million points | 115 FPS |
| Surface 4096 × 4096 | 115 FPS |
| Waterfall, 60 new rows per second | 117 FPS |
| Volume 512³, slices, look-through, maximum or surface | 114 to 118 FPS |
| Lines, 10 million points | 95 FPS |
| Scatter, 10 million points | 117 FPS |
| Columns, 1 million | 99 FPS |
| Bubbles, 1 million | 59 FPS, 3 ms per frame (screen at 60 Hz) |
| Model, 1 million triangles | 60 FPS, 5.8 ms per frame (screen at 60 Hz) |
| Four large 3D charts at once | 52 FPS |
| Chart at rest | no frames, 0.02 % CPU |

A synthetic CT series of 1024 × 1024 × 1000 values of 16 bits (2.1 GB) in the medical page with three planes and 3D, at 60 steps per second: reading 1000 DICOM files takes 1.8 s, the way to the graphics card 3.1 s, and turning in 3D, moving through the slices and windowing each run at 62 FPS.

By default the charts draw as many frames per second as the fastest screen shows; every single scenario above reaches 60.

3D, offscreen on the same GPU at full HD while the view turns:

| Scenario | Result |
|---|---:|
| Surface 4096 × 4096 | 7.1 ms per frame |
| Lines, 10 million points | 83 FPS |
| Scatter, 10 million points with own colors | 85 FPS |
| Columns, 1 million | 102 FPS |
| Point cloud, 100 million points | 60 FPS, in a real window as well |
| Live cloud, 20 million points, a million new per second | 67 FPS |
| Through a volume, 512³ with 16 bits | 185 FPS |
| Value under the pointer, surface of 4096 × 4096 | 25 µs |

Measured on a laptop GPU only. A point cloud draws at most 30 million points per frame and lowers this number by itself when the GPU needs more time than a frame has.

To measure a window on your own machine, set `TACHYON_FRAME_LOG` to a file and start the showroom with a page and `--turn`, which turns the view without a mouse. `--near` zooms in first.

In real windows with 8 live charts: 60 FPS on the GPU, 21.6 FPS on the CPU. With 50 charts that all change per frame, their work spread over the cores: 50 to 57 FPS; a group of 50 linked charts zooming together: over 60 FPS.

Files larger than memory, on the internal SSD of the same laptop:

| Scenario | Result |
|---|---:|
| 21 GB, 2.7 billion values: first picture | 0.24–0.30 s |
| 21 GB: pyramid complete, the next opening | 4.2 s, 0.11 s |
| 21 GB: dragging, slowest of 100 frames | 10–16 ms |
| CSV of 5 GB into a column file | 3.7–4.2 s |
| Digital channel, 100 billion points (11 million changes): zoom and pan | 350–820 FPS |
| The same as packed bits, a file of 12.5 GB: index, frames | 1.6 s, 240–500 FPS |
| 64 digital channels, 100 billion points together | 81–530 FPS |
| Scatter of 1 billion points from a file (8 GB): tiles, frames | 16 s once, 90–240 FPS |
| Heatmap of 64k × 64k cells (16 GB): stages, frames | 15 s once, 190–840 FPS |
| Spectrogram of 2048 bins × 2 million rows (16 GB): frames | 170–840 FPS |
| 3D cloud of 1 billion points (12 GB): first whole picture, turning | 0.8 s, 76–95 FPS |
| Recording 1 h at 10 million values/s into a ring of 5.4 GB (36 billion values): rolling view of 1.3 billion, memory | 580–770 FPS, 330–380 MB throughout |

On the CPU fallback (Skia, full HD): streaming 10 series of 100k points per second 42 FPS, a scatter of 10 million points 13 FPS, a line of 100 million points 34 FPS.
