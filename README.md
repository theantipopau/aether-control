<p align="center">
  <img src="img/Logo.png" width="140" alt="Aether Control logo" />
</p>

<h1 align="center">Aether Control</h1>

<p align="center">
  An all-in-one control suite for custom gaming PCs — hardware monitoring,
  a real portrait-display mode, a Windows optimisation centre, RGB control
  without extra software, and per-game automation — in one clean, fast,
  unpackaged Windows app.
</p>

<p align="center">
  <img alt="Platform" src="https://img.shields.io/badge/platform-Windows%2010%2F11-0078D4" />
  <img alt=".NET" src="https://img.shields.io/badge/.NET-10.0-512BD4" />
  <img alt="UI" src="https://img.shields.io/badge/UI-WinUI%203-4A00E0" />
  <img alt="Status" src="https://img.shields.io/badge/status-active%20development-orange" />
  <img alt="CI" src="https://github.com/theantipopau/aether-control/actions/workflows/ci.yml/badge.svg" />
</p>

---

## Why

Every existing option is either bloated and slow (HWiNFO's sheer density,
Armoury Crate's background services), locked to one vendor's ecosystem
(NZXT CAM, ASUS Aura), or asks you to install something else first (OpenRGB,
RTSS, iCUE) just to see your own hardware. Aether Control is built to be
**significantly cleaner, faster, and more focused** than any of them — real
sensor data, real RGB control, real Windows tuning, with as few extra moving
parts as the platform allows.

## Screenshots

**Overview** — system verdict, headline gauges and live sensor cards:

![Overview — system status, gauges, CPU/GPU/memory/storage/network cards and top processes](docs/screenshots/overview.png)

**Performance** — Optimisation Centre: Gaming Profile, Fan Control and Quick Tasks:

![Performance — Optimisation Centre with gaming profile, fan control and quick tasks](docs/screenshots/performance.png)

**Settings** — appearance, polling, startup, alerts, tray, logging and data:

![Settings — appearance, performance, startup and tray, alerts, tray icon, logging and data options](docs/screenshots/settings.png)

## Features

### Overview (Dashboard)
The first screen answers one question: *is my PC OK right now?* — a system
verdict in words (never colour alone), CPU/GPU/memory headline gauges,
last-minute load trends, and quick actions. Below it, live CPU / GPU / RAM /
Storage / Motherboard / Network cards with sparkline history and tone-based
severity colouring (a metric doesn't just show a number — it tells you at a
glance whether it's fine, warm, or hot). A "Top Processes" panel answers
"what's actually using my CPU right now" without opening Task Manager.
Navigation is grouped into Overview · Performance · Lighting · Devices ·
History, each area opening on a hero panel that states what it's for. The
card rows scale with the window — they run edge to edge at any width instead
of sitting at a fixed size with a ragged right edge, never orphaning a single
card onto its own row. Vendor marks detected from your hardware (AMD, Intel,
NVIDIA, Radeon, ASUS, ASRock, GIGABYTE, MSI — plus Seagate, Western Digital,
Samsung, Crucial, Kingston and Acer drives) appear as clean white badges
beside the CPU / GPU / Motherboard sections, in the hero strip, on the
Diagnostics and Performance pages, and on each Storage card. While no
Aether window is focused and the machine is quiet, polling eases to 5× the
configured refresh rate (up to 10 s) to cut background CPU, disk and network
overhead — any activity snaps it straight back.

### Portrait Mode
A dedicated layout for a second monitor rotated to portrait — CPU/GPU usage
rings with history sparklines, per-fan RPM with click-to-rename, RAM/drive
temp, live FPS (reads RTSS shared memory directly, no plugin needed), a
network row (upload / download / latency), and a top-processes panel. Drag it
onto any monitor and one-click fill the screen exactly; toggle again to
restore. The window is resizable from its edges, and while FILL is on it
follows the display you drag it onto instead of getting stranded as a
portrait-sized rectangle on a landscape screen. A **SIZE** button cycles the
panel through 100 / 80 / 65 / 50% presets centred on the current display, and
a **MON** button hops it to the next connected display at the same size — one
click each instead of an edge-drag or a drag across the desktop. The header
sheds its title, then the date, as the window narrows so the clock and
buttons never clip at the smallest preset.

### Windows Optimisation Centre
- **Memory optimisation** — trims working sets and purges the standby list,
  with a live memory readout (used %, in use / available / total) and a
  before/after/freed/trimmed result. Never terminates or interferes with any
  process.
- **Storage Cleaner** — scans real on-disk sizes per location before
  touching anything; you pick what to clear, and it lists the choice and asks
  before deleting.
- **Startup Manager** — publisher, launch location, and impact per entry
  (not just a name and a toggle), with an at-a-glance high-impact count.
- **Fan Control** — reads *and writes* motherboard PWM fan headers directly
  via LibreHardwareMonitor, with a 20% safety floor and automatic revert to
  BIOS control on exit. Three preset curves plus **your own custom curve** (one
  slider per temperature) follow the CPU, the GPU or whichever is hottest, so
  case fans can ramp with the graphics card during games. The running curve
  resumes at the next start, can be switched from the tray or Ctrl+K, and hands
  the fans back to the BIOS if its temperature reading is missing for 30 seconds.
  Warns you if vendor fan software is fighting for the same ports instead of
  failing silently.
- **Gaming Profile** — Game Mode + High Performance power plan. Turning it off
  restores the plan and Game Mode setting you had before.
- **Game Profiles** — track a game's executable; Gaming Profile applies the
  moment it launches and reverts once every tracked game has closed.

### RGB Control
Corsair keyboards and mice and the ASUS Aura motherboard controller are driven
**directly over USB** — no iCUE, no Armoury Crate, no OpenRGB, nothing to
install. (Aura colour changes are not yet confirmed on real hardware.)
Everything else routes through OpenRGB's SDK server if it's running. An **All
devices** card sends one colour or effect to everything, one brightness slider
covers every device, and an opt-in switch re-sends your last lighting when the
app starts. Peripheral *detection* (what's plugged in, by vendor)
works independently of control and needs zero vendor software either.

### Device Utilities & Firmware Centre
Detected peripherals by vendor (Corsair/Logitech/Razer/SteelSeries/ASUS/
Glorious/HyperX) and quick links to each vendor's own configuration software.
The firmware/driver overview reports what's really installed — BIOS version
+ ROM date, GPU name + driver, chipset INF version (or an honest "Motherboard"
model row when the board exposes no chipset driver), network adapter +
driver — each linked to *that vendor's* support page, and an optional
"Check Windows Update" lists pending driver/firmware updates straight from
the local Windows Update agent. Aether Control never installs anything: you
review and install through Windows.

### Alerts & Tray
Windows toast notifications when CPU/GPU temperature crosses a threshold you
set, with hysteresis so it doesn't spam you sitting right at the line, and when
a case fan that was spinning stops. Every
fired alert is also recorded in a session alert log — the Overview hero shows
the latest one (age-gated, so a spike an hour ago can't read as a current
warning) — and Settings has a one-click **Send test notification** that runs
the exact same toast → log → hero path without heating the CPU. The tray
icon's tooltip shows live metrics on hover — configurable in Settings — and its
menu switches fan curves.

### History
Last 24 hours, 7 days and 30 days of 15 metrics, charted in hourly or daily
points with value and time labels. **Export CSV** saves every recorded sample in
the range. Samples are recorded on a 60-second cadence with configurable
retention. Missing sensors are skipped, not stored as zero, so a gap never
looks like a real reading — the chart breaks its line at the gap.

### Diagnostics & support bundle
A capability report (app and loaded library versions, OS, whether the process
is really elevated, detected hardware, live sensor counts), plus one-click
export of a support zip — capability report, latest hardware snapshot and the
last three days of logs, plus the crash and motherboard-sensor logs — so a bug report carries its own evidence. The About
panel shows version + commit and does a check-only update check against GitHub
releases (opt-in at startup, never auto-installs).

### Works alongside RTSS and AMD Adrenalin
Aether never writes to the GPU: GPU tuning and fans stay with Adrenalin, and the
overlay stays with RTSS. Aether owns the motherboard (board temperatures, case
fans). The opt-in **In-game overlay** setting adds one line to the RTSS
on-screen display with the board temperature and case-fan RPM, which neither
overlay can read on its own. FPS is read from RTSS when it's running. If
another program is reading the same motherboard sensor chip (Armoury Crate,
iCUE, HWiNFO, FanControl…), the Overview names it.

### Local monitoring API (optional)
An opt-in, loopback-only endpoint with no control surface. `/metrics` serves
Prometheus text and `/api/v1/snapshot` serves the same readings as JSON, so
Grafana, Home Assistant or a small script can use the data without another
sensor program. It is off by default and bound to 127.0.0.1 only, so nothing
is exposed to the network.

### Plugin framework (scaffold)
`IAetherPlugin` plus optional capability interfaces
(`IDashboardWidgetProvider`, `ITrayMetricProvider`, `IOptimisationTaskProvider`).
The loader and a sample project exist, but startup does not call the loader
yet — treat this as groundwork, not a working extension point.

## What's here

| Project | TFM | Purpose |
|---|---|---|
| `AetherControl.Core` | net10.0 | Models, enums, service interfaces, events — no dependencies |
| `AetherControl.Plugins.Abstractions` | net10.0 | `IAetherPlugin` and capability interfaces third-party modules implement |
| `AetherControl.Data` | net10.0 | SQLite schema, migrations, repositories (settings, history, layouts) |
| `AetherControl.Services` | net10.0-windows | Hardware monitoring (LibreHardwareMonitor), optimisation, RGB (Corsair direct HID + OpenRGB), firmware/driver detection, plugin loading |
| `AetherControl.App` | net10.0-windows10.0.19041.0 | WinUI 3 shell — dashboard, portrait mode, tray, all feature pages |
| `AetherControl.Plugins.Sample` | net10.0 | Reference plugin (system uptime widget) |
| `tests/AetherControl.Tests` | net10.0-windows | xUnit tests against the Data/Services layer |

## Installing

Download `AetherControl-<version>-x64-Setup.exe` from
[Releases](https://github.com/theantipopau/aether-control/releases) and run it
(administrator: the app needs elevation for its hardware driver and fan control).
A portable zip and `SHA256SUMS.txt` are attached too. Upgrades close the running
copy cleanly (fans handed back to BIOS control first); settings in
`%APPDATA%\Aether Control` are kept across upgrades and uninstalls. Builds are
not code-signed yet, so Windows Smart App Control may block them.

## Building

```bash
dotnet build src/AetherControl.Core
dotnet build src/AetherControl.Data
dotnet build src/AetherControl.Plugins.Abstractions
dotnet build src/AetherControl.Services
dotnet build src/AetherControl.Plugins.Sample
dotnet test  tests/AetherControl.Tests
```

The WinUI 3 head project needs **Visual Studio 2026 (MSBuild 18+)** with the
**Windows application development** workload (PRI resource indexing and the
XAML compiler, needed even in unpackaged builds). `dotnet publish` is not a
substitute: it skips the PRI step, and the app then can't start.

```bash
msbuild src/AetherControl.App/AetherControl.App.csproj -restore -p:Configuration=Release -p:Platform=x64
```

Aether Control ships as its own standalone `.exe` — unpackaged, not MSIX.

CI ([.github/workflows/ci.yml](.github/workflows/ci.yml)) runs the tests and
builds the WinUI head on every push. Pushing a `vX.Y.Z` tag that matches the
csproj `<Version>` runs [.github/workflows/release.yml](.github/workflows/release.yml),
which builds the installer and portable zip into a draft GitHub release.

## Architecture at a glance

- **MVVM** throughout the app layer — `CommunityToolkit.Mvvm` for
  `ObservableObject`/`[RelayCommand]`, plain constructor injection resolved
  from a `Microsoft.Extensions.Hosting` container (`App.Services`).
- **Modular by service interface** — every feature (hardware monitoring,
  optimisation, RGB, firmware, tray, alerts, game profiles) is an interface
  in `Core` with an implementation in `Services`, registered in
  `ServiceCollectionExtensions.AddAetherControlServices()`. Any one of them
  can be swapped or disabled without touching the others.
- **SQLite** (`Microsoft.Data.Sqlite`, WAL mode) for settings, tray
  preferences, portrait layouts, sensor history, RGB presets, startup
  overrides, and the optimisation run log — plus small standalone JSON
  stores (fan labels, fan curves, lighting, alert thresholds, game profiles)
  for state that doesn't need a relational shape. They share one helper that
  writes atomically and sets a damaged file aside instead of losing it.
- **One safe hardware session, with self-healing reads.** LibreHardwareMonitor
  doesn't support multiple concurrent `Computer` instances safely, so exactly
  one service owns it — fan RPM is read from that same session, not a second
  process (see below for why an earlier out-of-process design was removed).
  Already-installed vendor software (Armoury Crate, iCUE) still polls the same
  motherboard chip on its own schedule regardless of anything Aether does, and
  a live capture confirmed a real board can return an impossible "poisoned"
  read (every voltage rail collapsed to one of two identical values) that
  never self-corrects on its own. `HardwareMonitorService` detects this,
  serves the last known-good reading instead of publishing garbage, and
  reopens the session (rate-limited) until a clean read returns — confirmed
  self-healing in under 2 seconds against a real ~11-second periodic
  collision on this machine.

## Design principles that shaped real decisions

- **No extra software required, wherever avoidable.** Corsair RGB is
  controlled directly over USB HID — the same wire-level access OpenRGB
  itself uses, just without needing OpenRGB installed. FPS reads RTSS's
  shared memory segment directly rather than requiring a plugin.
- **Confidently wrong is worse than honestly unavailable.** When a sensor
  doesn't exist for a given board/CPU (e.g. this AMD Ryzen 7 9800X3D exposes
  no real core-voltage sensor on the LibreHardwareMonitor version in use —
  only a VRM-requested VID, not a measurement), the UI hides that card
  rather than display a plausible-looking wrong number. The same rule covers
  History, the title bar, the tray and storage: an absent reading shows "--"
  wherever zero cannot be a real value, and is not recorded as 0. Load
  sensors carry a quality flag too: a real 0% stays 0%, while a missing
  load sensor shows "--" and is not recorded.
- **Trace real data before fixing.** More than one "obvious" sensor-mapping
  bug turned out to be a real hardware/OS behaviour (Windows core-parking
  rotating which CPU cores are active at idle looks identical to a flicker
  bug at a glance) — see [ROADMAP.md](ROADMAP.md) Phase 10 for the full story
  of chasing that down with a real diagnostic trace instead of a fourth guess.
- **A vendor library's own number isn't automatically the right one.** GPU%
  is read from the same Windows GPU-engine performance counter Task Manager
  itself uses rather than LibreHardwareMonitor's driver-level load sensor
  (confirmed, side by side, to measure something different); RAM usage is
  read via `GlobalMemoryStatusEx` directly after LibreHardwareMonitor's own
  Memory sensor was caught — via a live diagnostic — reporting physically
  impossible numbers on real hardware. When a metric can be sourced two
  ways, the one that matches what the OS itself reports wins.
- **Reversibility for anything touching live hardware state.** Fan control
  clamps away from 0% and always reverts to automatic/BIOS control on exit;
  memory optimisation never terminates a process; Storage Cleaner previews
  real sizes before deleting anything.
- **The public IP lookup is opt-in.** The public IP card is off by default; Aether
  Control contacts `api.ipify.org` only after you enable it in Settings. The local
  monitoring API stays loopback-only.

## Reused from Matt's existing projects

Rather than re-deriving hardware-sensor behaviour from scratch, the parts
that needed real-hardware validation were ported from proven, already-tested
code:

- **Portrait Stats** — CPU/GPU/RAM sensor name-matching (AMD `Tctl/Tdie`,
  `Core Max`, `Cores (Average)` fallbacks), best-GPU-by-VRAM selection for
  multi-GPU systems, `FanLabelStore` (user-assigned fan channel names),
  `ProcessRankerService` (CPU/GPU top-process ranking), `RtssFpsSource`
  (direct RTSS shared-memory FPS reads), and Portrait Mode's entire layout
  and control set (`RadialGauge`, `Sparkline`, `MetricTile`, `VendorBadge`)
  — ported rather than reinvented, at Matt's own request. Fan RPM used to be
  read by a separate short-lived process (`AetherControl.FanHelper.exe`),
  under the assumption that `AsusFanControlService` reclaiming the Super I/O
  ports caused RPM to stick at 0. A live A/B test disproved that specific
  claim — the real cause then was a LibreHardwareMonitorLib version gap — but
  a second process reading the same chip turned out to cause a *worse*,
  related problem: two concurrent readers can make both sides read back
  garbage persistently. `AetherControl.FanHelper.exe` was removed; fan RPM is
  now read from the single shared session, which self-heals from genuine
  external contention instead (see "One safe hardware session" above).
  Portrait Mode's colour palette was later unified with Aether Control's own
  single-accent theme instead of staying a separate port.
- **OmenCore** — `CorsairHidDirect` ported into `CorsairHidDirectService`:
  direct-HID Corsair keyboard/mouse RGB control (no iCUE, no OpenRGB),
  including the full known-product table and per-PID HID report layouts
  learned empirically in that project. Also the source of the honest "why
  not" answer on two other features considered and deliberately not ported —
  see [ROADMAP.md](ROADMAP.md) Phase 18/19 for why its BIOS-checker and
  undervolting code don't transfer safely to this project.
- **Radium PCs Companion** — visual reference for radial gauges, animated
  numbers, severity-based tone colouring, the RAM cleaner technique, and
  Startup Manager's actual layout (summary tiles, publisher + location +
  raw command per row, a coloured impact badge) — read from its real
  `StartupManagerPage.tsx` rather than guessed.

## Roadmap

Aether Control has been built in tracked phases — [ROADMAP.md](ROADMAP.md)
is the full, honest build log: what's done, what's deliberately deferred and
why, and bugs that were root-caused with real diagnostic traces rather than
guessed at. Highlights of where things stand:

**Shipped**
- Overview hero — system verdict, headline gauges, last-minute trends, quick
  actions, over a responsive two-column dashboard with radial gauges,
  sparkline history, and tone-based severity colouring
- Grouped navigation (Overview · Performance · Lighting · Devices · History)
  with a page hero per area and a shared design-token system (colour roles,
  spacing, radii, type, motion) behind it
- Portrait Mode — a real, complete port of the reference app's layout, not a
  stub, with working drag-to-monitor and fill-to-screen
- Optimisation Centre: memory optimisation, Storage Cleaner, Startup
  Manager, Fan Control (read *and* write, custom curves), Gaming Profile, Game
  Profiles
- RGB Control: direct-HID Corsair and ASUS Aura control (no extra software) +
  OpenRGB for everything else, merged behind one interface
- Peripheral detection by USB vendor ID, zero vendor software required
- Temperature and fan-stop alerts (Windows toast, configurable thresholds,
  hysteresis)
- Tray icon live metrics on hover
- Accent colour theming (gauges, cards, chrome all follow the chosen accent —
  seven accents including Rose and Teal)
- Diagnostics page: capability report + one-click support-bundle export
- About panel with version/commit and check-only update detection
- History actually records (60s cadence + retention purge), file logging,
  and silent-elevation autostart — three settings that previously saved but
  were read by nothing
- Self-healing Super I/O reads: poisoned sensor values are detected,
  withheld from the UI, and the session reopened until reads are clean
- Plugin framework with a working sample plugin
- Responsive layout programme (Phases 42–46): card rows that flow and fill at
  any window width, window-scaled type, landscape width caps on every page,
  and a shared design-token colour/type pass
- Vendor brand imagery (AMD, Intel, NVIDIA, drive vendors and more) beside
  hardware sections, in the hero strip, on Diagnostics / Performance headers
  and every Storage card
- Idle-aware polling — sampling eases to 5× the configured rate while
  nothing is focused or watching, and snaps back on any activity
- Session alert log surfaced on the Overview hero, plus a one-click test
  notification in Settings
- Portrait Mode: live network row, one-click size presets (100 → 50%),
  one-click monitor hopping, and a header that adapts as the window narrows
- Dark chrome pinned app-wide (`RequestedTheme="Dark"`) so stock WinUI
  controls match the dark palette even when Windows is in light mode

**Deliberately not done (and why, not just "later")**
- Undervolting — the reference implementation needs a kernel-mode driver
  (a real "extra software requirement") and its exact register values were
  tuned for different silicon than what this project targets; flagged
  rather than shipped blind
- HP-style BIOS auto-checking — the reference implementation is HP-laptop
  specific and, by its own admission, mostly just links to a support page
  rather than doing a real version check
- Per-game RGB colour/lighting profiles — a real possibility now that
  direct RGB control exists, just not wired up yet

**In progress / next**
- Premium UI/UX programme (ROADMAP Phase 39): area consolidation,
  unified versioned profiles with preview/revert, first-run onboarding,
  then an accessibility + packaging + screenshots pass
- Bundled OpenRGB management for non-Corsair RGB devices (removing the
  "start OpenRGB yourself" step entirely)
- Logitech/Razer direct control, same approach as Corsair

## Known limitations

See the "Known limitations" notes throughout [ROADMAP.md](ROADMAP.md) —
notably that the OpenRGB mode-switching packet is structurally implemented
per the documented protocol but not yet verified against a live OpenRGB
server, and that Settings' accent-colour picker fully re-skins the app's own
custom controls live but stock WinUI controls (buttons, switches) need a
restart to pick up a new accent.

## License

All rights reserved. This is Matt's personal project, shared publicly for
visibility; no license is granted for reuse without permission.
