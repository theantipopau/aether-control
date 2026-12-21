# Aether Control — Build Roadmap / Checklist

Source of truth for progress on this build. Updated as work lands.

**Jump to:** [Open items](#open-items-the-only-list-of-open-work) · [Phases 1-9 (build history)](#phase-1--solution-skeleton) · [Phases 10-14 (forward plan)](#phase-10--flicker-root-cause-for-real) · [Phase 20 (storage/network flicker recurrence)](#phase-20--storagenetwork-flicker-recurrence) · [Phase 21 (CPU/GPU % jitter vs. Portrait Stats)](#phase-21--cpugpu--jitter-vs-portrait-stats) · [Phase 22 (PDH sampling correctness + median filtering)](#phase-22--pdh-sampling-correctness--median-filtering) · [Phase 23 (Optimisation Centre crash + the real flicker cause)](#phase-23--optimisation-centre-crash--the-real-flicker-cause) · [Phases 24-29 (comparable-app review — visual identity, GUI/UX)](#phase-24--visual-identity-icon-and-logo-now-match-the-in-app-accent) · [Phase 30 (formal storage audit — stale-not-zero + regression tests)](#phase-30--formal-storage-audit--stale-not-zero--regression-tests) · [Phase 31 (680/340 flicker — confirmed root cause)](#phase-31--680340-flicker--confirmed-root-cause) · [Phase 32 (per-device view models — the real architecture)](#phase-32--per-device-view-models--the-real-architecture) · [Phase 33 (shared metric-quality model — storage)](#phase-33--shared-metric-quality-model--storage) · [Phase 34 (single hardware owner + self-healing Super I/O reads)](#phase-34--single-hardware-owner--self-healing-super-io-reads) · [Phase 35 (ordered shutdown — tray-icon crash race)](#phase-35--ordered-shutdown--tray-icon-crash-race) · [Phase 36 (sensor-mapping accuracy, dead settings, stable LHM)](#phase-36--sensor-mapping-accuracy-dead-settings-stable-lhm) · [Phase 37 (mapper fixture tests, Diagnostics page, dotnet-CLI Appx toolchain gap)](#phase-37--mapper-fixture-tests-diagnostics-page-dotnet-cli-appx-toolchain-gap) · [Phase 40 (docs, presentation & CI pass)](#phase-40--documentation-presentation--ci-pass-2026-10-02) · [Phase 41 (portrait flexibility, fluid dashboard, live optimiser data, real update checks)](#phase-41--portrait-flexibility-fluid-dashboard-live-optimiser-data-real-update-checks) · [Phase 42 (responsive fill rows + vendor brand imagery)](#phase-42--responsive-card-rows-that-fill-vendor-brand-imagery-2026-10-02) · [Phase 43 (resource conservation — adaptive poll cadence)](#phase-43--resource-conservation-adaptive-poll-cadence-2026-10-02) · [Phase 44 (vendor badges — Diagnostics, Performance, Storage)](#phase-44--vendor-badges-on-diagnostics-performance-and-storage-cards-2026-10-03) · [Phase 45 (landscape layout pass)](#phase-45--landscape-layout-pass-the-other-pages-spread-out-2026-10-03) · [Phase 46 (flow layout, window-scaled type, colour tune)](#phase-46--flow-layout-window-scaled-type-colour-tune-2026-10-03) · [Phase 47 (alerts, portrait network, type tokens)](#phase-47--alerts-visible-portrait-network-type-tokens-2026-10-04) · [Phase 48 (portrait shrink & monitor hop, dark chrome everywhere)](#phase-48--portrait-shrink--monitor-hop-dark-chrome-everywhere-2026-10-04) · [Phase 49 (background hygiene)](#phase-49--background-hygiene-bounded-diagnostics-observed-task-failures-adapter-re-resolve-2026-10-17) · [Phase 50 (dashboard GPU processes, toast click-through)](#phase-50--dashboard-gpu-processes-toast-click-through-2026-10-17) · [Phase 51 (backend/scaling: LHM 0.9.6, prepared inserts, stranded-portrait guard)](#phase-51--backendscaling-lhm-096-prepared-inserts-stranded-portrait-guard-2026-10-17) · [Phase 52 (single-instance, toast deep-links, CI head build, fan-curve engine)](#phase-52--single-instance-toast-deep-links-ci-head-build-fan-curve-engine-2026-10-17) · [Phase 53 (premium-pass Gate 0 audit & baseline)](#phase-53--premium-pass-gate-0-audit--baseline-2026-10-18) · [Phase 54 (premium-pass Gate 1 platform modernisation)](#phase-54--premium-pass-gate-1-platform--dependency-modernisation-2026-10-18) · [Phase 55 (premium-pass Gate 2 design tokens)](#phase-55--premium-pass-gate-2-design-token-system-2026-10-18) · [Phase 56 (premium-pass Gate 3 motion system)](#phase-56--premium-pass-gate-3-motion-system-2026-10-18) · [Phase 57 (premium-pass Gate 4 Thermal Aura)](#phase-57--premium-pass-gate-4-thermal-aura-backdrop-2026-10-18) · [Phase 58 (premium-pass Gate 5 component polish)](#phase-58--premium-pass-gate-5-component-polish-2026-10-18) · [Phase 59 (Gate 6 fan curve UI)](#phase-59--gate-6-fan-curve-ui-2026-10-18) · [Phase 60 (onboarding)](#phase-60--first-run-onboarding-2026-10-18) · [Phase 61 (command palette)](#phase-61--command-palette-2026-10-18) · [Phase 62 (tray flyout)](#phase-62--tray-flyout-2026-10-18) · [Phase 63 (portrait skins)](#phase-63--portrait-skins-2026-10-18) · [Phase 64 (App-head build repair)](#phase-64--app-head-build-repair-2026-10-18) · [Phase 65 (Performance-tab measure crash)](#phase-65--performance-tab-measure-crash-2026-10-18) · [Phase 66 (FlowPanel cell cap)](#phase-66--flowpanel-cell-cap-2026-10-18) · [Phase 67 (Performance masonry)](#phase-67--performance-tab-masonry-packing-2026-10-19)

## Open items (the only list of open work)
Everything below this section is history. Unticked boxes were cleared out on 2026-12-22: 37 were open
and many had been finished in later phases.

Before 1.0.0, needs the installed (elevated) app on Matt's PC:
- [ ] Fans: each header follows its own choice, a header on "Leave on BIOS" is handed back, the curve
      resumes after a restart, the 30 s failsafe, the fan-stop alert, the tray menu.
- [ ] Lighting: colours are visible on the keyboard, the mouse and the Aura headers with iCUE closed;
      re-send at startup; Save to board; a game's colour and the return to the saved lighting.
- [ ] Alerts arrive as Windows notifications from the elevated app.
- [ ] Gaming Profile with an anti-cheat game: it turns on, and closing Aether restores the plan.
- [ ] RTSS overlay line in a game; Portrait Mode filling DISPLAY2; installer upgrade.
- [ ] New `overview.png` and `performance.png` captures, with real fan headers and CPU temperature.
- [ ] Choose a licence.

After 1.0.0:
- [ ] Unified, versioned profiles with preview and revert (39.6).
- [ ] Bundled OpenRGB for RAM, GPU and other brands; Logitech and Razer direct control.
- [ ] Undervolting: needs a kernel driver (Phase 19).
- [ ] The Corsair headset (`1B1C:0A4F`): its lighting protocol is not known.
- [ ] `Motion.cs` CA1416: `AnimationsEnabledChanged` needs 10.0.19041 and the minimum is 10.0.17763.
- [ ] Smaller ideas: numbers drawn on the tray icon, Corsair DPI control, AIO/GPU fan protocols, memory
      usage suggestions, product images, a GitHub social-preview image.

## Phase 84 — The four must-fix items before 1.0.0, 0.9.13 (2026-12-22)
- [x] **Corsair lighting could not work.** 0.9.12 listed USB product `1BA4` as a Dark Core mouse; its
      own descriptor says K55 RGB PRO keyboard. It also opened the device's first interface (2-byte
      reports), skipped the wireless receiver, and used an older packet format. New `CorsairBragi.cs`
      speaks the protocol these devices use, on the vendor interface. Read-only queries on the test
      rig returned `1BA4` from the keyboard and `1B80` from the mouse behind receiver `1B81`.
      Unknown Corsair products are no longer offered as controllable.
- [x] **Colours stay on.** These devices fall back to their stored lighting when the host goes quiet,
      so the app keeps a session open, draws the effects itself, and hands the device back at exit.
      A sleeping mouse gets its lighting when it wakes.
- [x] **Warning when iCUE is running**, on each Corsair device card.
- [x] **Windows notifications.** Windows App SDK 2.5.1 could not register a self-contained app
      (missing `Microsoft.WindowsAppRuntime.Insights.Resource.dll`). 2.7.2 registers. If Windows
      still refuses one, the alert comes from the tray icon.
- [x] **A choice for each fan header:** main curve, a curve of its own, or leave on BIOS. A header
      named as a pump is left on BIOS until someone chooses.
- [x] **Gaming Profile survives a refused priority boost** (anti-cheat answers "access denied", an
      exception that wasn't caught), and is undone at exit after a partial failure too. A power plan
      that Windows refuses is now an error instead of a silent success.
- [x] **Lighting per game**, **drive temperature and memory alerts**, **a second metric on the History
      chart**, and **screen reader names** that say which fan, game or folder a control belongs to.
- [x] **Removed** the storage trace log (it wrote to disk on every poll) and the plugin loader, which
      nothing ever called.
- Verified: 343/343 tests. In the running app, without administrator rights: notification
  registration succeeds, the K55 accepts a colour (status 0), a sleeping mouse is reported, both
  chart scales draw, and `--exit` closes cleanly. The fan and game rows were checked in a throwaway
  build with made-up headers.
- Not verified: that the colours are visible (iCUE was running), and everything under Open items.

## Phase 83 — Audit: 15 changes for daily use, 0.9.12 (2026-12-21)
Full audit of the app plus a comparison with FanControl, g-helper, LenovoLegionToolkit, OpenRGB,
TrafficMonitor and SidebarDiagnostics. What they had and Aether lacked: custom curves, mixed
temperature sources, choices that survive a restart, tray switching and charts for every metric.

Backend:
- [x] **1. Fan curve resumes at startup** (`FanCurveSettingsStore`, `FanCurveController.Resume`).
      `Start` no longer touches hardware: it held `_stateLock` and waited for `_pollLock` while the
      poll thread did the reverse, which could deadlock.
- [x] **2. Failsafe.** 30 s without a temperature hands the fans to the BIOS until it returns.
- [x] **3. Curve endpoints always apply**, instead of being lost to the small-change filter.
- [x] **4. "Hottest of CPU and GPU"** source.
- [x] **5. Fan-stop alert** (`FanStopMonitor`): 15 s at 0 RPM on a header that has spun.
- [x] **6. Atomic JSON settings** (`JsonFile`); a damaged file is copied to `.corrupt`.
- [x] **7. Log noise and size.** HttpClient lines filtered; daily log capped at 5 MB plus one old file.
- [x] **8. Gaming Profile restores the previous power plan and Game Mode value**, and a game profile
      reverts when removed mid-game or when the app closes.
- [x] **9. Startup entries use the right registry hive.** Evidence on the test rig: HKCU
      `StartupApproved\Run` held all-zero-timestamp `03` flags for machine-wide apps (iCUE,
      SecurityHealth) whose real flags are in HKLM. Task Manager writes a timestamp; the old code
      didn't. Old wrong entries are left alone, and the release notes ask people to check.

UI:
- [x] **10. Fan sliders and startup switches ignore binding updates.** Both wrote on page load.
- [x] **11. Custom curve editor.**
- [x] **12. Lighting:** All devices, brightness, opt-in re-send at startup.
- [x] **13. History:** 15 metrics, axis labels, CSV export, and a dot for a lone sample.
- [x] **14. Tray and Ctrl+K fan curves**, Up/Down selection in the palette.
- [x] **15. Storage Cleaner confirms first; the support bundle has the crash and Super I/O logs.**

Found by running the build, and fixed:
- [x] **A failed `AppNotificationManager.Register()` stopped the app from starting** ("Unable to load
      resource dll. Microsoft.WindowsAppRuntime.Insights.Resource.dll", unelevated). It is now logged
      and the app carries on. Not seen in the logs of earlier elevated runs.
- [x] **Opening the shortcut while hidden in the tray did nothing.** `Process.MainWindowHandle` is
      zero for a hidden window. A named event now asks the running copy to show itself.

- Verified: App head builds with 0 errors; suite 338/338; an unelevated run visited Performance,
  Lighting, History and Settings with no change to any `StartupApproved` value; second launch
  reveals the hidden window; the chart draws two real, separate points.
- *(See Open items.)* **Needs physical validation (elevated):** fans following a custom curve and resuming after a
      restart, the 30 s failsafe, the fan-stop toast, the tray submenu, brightness and re-send on
      real devices, and toasts in the elevated app.

## Phase 82 — First-run, settings reliability and opt-in IP (2026-12-14)
- [x] **First launch is visible.** `StartMinimisedToTray` now defaults off for new databases
      (001) and the startup path only hides the window after onboarding has been seen. A fresh
      install used to show only a tray icon, so the welcome guide had no window to open.
- [x] **Settings save themselves.** Every control writes after a 350 ms debounce, and the page
      flushes a pending save on Unload. The single Save button at the bottom of a long page is
      gone; a sticky footer shows "Saving…" / "Saved.". The refresh-rate setting now calls
      `SetPollingInterval` instead of waiting for a restart. Autostart only runs `schtasks` when
      the toggle really changed, not on every unrelated save.
- [x] **Loaded and imported settings are validated.** New pure `AppSettingsSanitizer` clamps the
      refresh range and retention, falls back from unknown theme/accent/log-level values, and
      filters bad tray metrics. `SettingsRepository` uses `TryParse` for stored enums;
      `SettingsService` normalises load and save; the export is versioned and a newer file is
      rejected. An import now reloads the controls before auto-save can write the old values back.
- [x] **Startup failures are visible.** `OnLaunched` catches every startup step, writes the
      exception to `unhandled-exceptions.log`, shows a Win32 error dialog with the log path, and
      exits. Before this, a locked database left a process with no window and no message.
- [x] **Public IP is opt-in.** New `show_public_ip` setting (migration 006) and a Settings toggle.
      `NetworkMonitorService` only calls `api.ipify.org` when it is on, clears any stored address
      when it is turned off, and the Overview card says "Off in Settings" instead of a dead click
      hint. The JSON API returns an empty address while the lookup is off.
- [x] **Warning wording says what is wrong.** `SystemHealth` now titles a 75–88 °C warning "Warm"
      instead of "Under load" (a workload description), with a test pinning it.
- Verified: App head builds with 0 errors; full suite 317/317. Not verified live: the refreshed
  Settings layout and the startup dialog (elevated UI; the dialog needs an induced startup fault).

## Phase 81 — 0.9.11 release preparation (2026-12-11)
- [x] **User-facing release notes.** `docs/releases/0.9.11.md` covers the public 0.9.6 baseline
      (installer, native Aura, RTSS overlay, Portrait fit, fan curves, loopback API) plus the
      honest-reading work, History ranges and gap break, alert dropout handling and the visual
      refresh. It lists install steps, the real caveats for unverified hardware paths, and the
      compare link from 0.9.6.
- [x] **Clean Release build.** `dotnet build src/AetherControl.App/AetherControl.App.csproj -c Release
      -p:Platform=x64` from a cleaned output: 0 errors, 170 warnings, fresh `AetherControl.pri`;
      `dotnet test tests/AetherControl.Tests -c Release` **308/308**.
- [x] **Packages rebuilt.** `dist/AetherControl-0.9.11-x64-Setup.exe`, `-portable.zip` and
      `SHA256SUMS.txt`; packaged exe reports 0.9.11 and the zip contains the `.pri`. The local,
      ignored `src/AetherControl.App/published_app` folder is removed from the payload because CI
      never sees it.
- [x] **Tag and draft state.** `v0.9.11` was on `d49478e` (14 Nov), before the eight fix commits;
      the draft GitHub release still had that old installer and an auto-generated body. The tag now
      points at the release commit, and the stale draft is replaced by the CI-built one.
- [x] **Publish runbook, run 2026-12-11 after approval.**
      1. `git push origin main` — done (`2bc9b83`).
      2. `gh release delete v0.9.11 --yes` — done; the old assets were from 14 Nov.
      3. `git push origin refs/tags/v0.9.11 --force` — done; this **rewrote a tag already on GitHub**
         (`d49478e` → `2bc9b83`) and started the Release workflow.
      4. Release run `48678134634` finished green in 4m 6s, rebuilt on a clean runner and opened a
         new draft. The payload hashes differ from the local `dist` files, as expected.
      5. `gh release edit v0.9.11 --notes-file docs/releases/0.9.11.md` — done; `SHA256SUMS.txt` in
         the release matches both uploaded payloads.
- The draft is **not public yet**; publishing it is the remaining step. Then update the `v0.9.6`
      badge in `docs/index.html` and the README screenshots. The local `scripts/package.py` still
      says 0.9.6 and is not part of the release path.

## Phase 80 — History chart breaks at a gap (2026-12-10)
- [x] **A missing load sample no longer draws a steady line.** History never stores an absent
      reading, and the chart joined the two sides of that hole with one straight line, so an outage
      looked like a flat reading. The new pure `HistoryChart` (Core) splits the samples into
      unbroken runs wherever the gap exceeds 1.5 bucket spacings; `HistoryPage` draws one path
      figure per run, for both the line and the wash under it.
- [x] **X now follows real time, not the sample index.** A five-hour outage is drawn five times as
      wide as a one-hour gap, instead of every gap collapsing to one step. The bucket size comes
      from the same rule `HistoryRepository` uses (hourly for the daily range, daily for weekly and
      monthly).
- [x] Six tests pin the rule: contiguous hours stay one run, a missing bucket breaks it, a
      late-starting bucket does not, X follows time, Y is inverted to the value range, and no
      samples give no runs.
- Verified: App head builds and the full test suite passes. Not verified live: the chart itself
      (elevated UI), and a real outage needs either a closed sensor or a gap in recorded history.

## Phase 79 — Honest GPU empty state (2026-12-10)
- [x] **The Dashboard no longer claims an idle GPU when the usage counters are missing.** The
      "Top Processes — GPU" empty card only appears when the list is empty, and `GetTopByGpu`
      returns an empty list on drivers without the PDH `"GPU Engine"` category — so the old fixed
      "Nothing using meaningful GPU right now." stated a measured idle GPU that was never measured.
      The card now uses the ranker's existing `IsGpuEngineCounterAvailable` check and reads "GPU
      usage counters are not available on this system." in that case. The idle sentence stays only
      when the counter exists and truly ranks nothing.
- [x] The empty text starts as "Checking GPU usage…" until the first ranking tick lands, so a page
      load never shows either claim before the check has run.
- [x] Corrected Phase 14's note that `GetTopByGpu` was "not yet surfaced in UI" — Phase 50 shipped
      it next to the CPU list on the same 2-second cadence.
- Verified: App head builds and the full test suite passes. Not verified live: the elevated UI, and
      this machine's driver does expose the counter, so the unavailable copy is unexercised here.

## Phase 78 — CPU/GPU load quality (2026-12-10)
- [x] **Missing load sensors are no longer 0%.** `CpuInfo`/`GpuInfo` carry
      `UtilisationQuality`; the mapper reports `NaN` + `Unsupported` when the named `"CPU Total"`
      or `"GPU Core"`/`"D3D 3D"` sensor is absent instead of falling back to the first load sensor
      or zero. A null hardware object follows the same path.
- [x] **One shared missing-reading rule.** `MetricReadings` gained quality-aware
      `HasReading`/`ValueOrNull`/`ValueOrNaN`. History skips missing load samples, the tray shows
      `CPU --`/`GPU --`, Prometheus omits the series, JSON emits `null`, and both the Dashboard and
      Portrait show `--`. A Good 0% still counts as a real idle reading.
- [x] **Smoothing never invents a reading.** Median/EMA filters are skipped while load quality is
      not Good, and the NaN sentinel is preserved. When available, the GPU PDH counter supplies a
      Good finite load instead of LHM's differently-measured sensor.
- Verified: App head builds and the full test suite passes. Not verified live: the elevated UI.

## Phase 77 — Portrait zero handling, alert dropouts, History polish, visual refresh (2026-12-10)
- [x] **Portrait no longer draws missing RAM/VRAM as 0%.** The tile bar stays empty when the total
      is unknown, and the drive temperature severity stays neutral without a real sensor.
- [x] **Portrait keeps real zero throughput.** Upload/download show `0.0 Mbps` when idle instead of
      `--`; latency still uses `--` for a failed probe.
- [x] **Temperature alerts ignore missing readings.** The new `TemperatureAlertGate` (Core) keeps a
      tripped alert tripped across a 0/NaN dropout, so a flapping sensor cannot fire a second toast.
      Four tests pin the edge, hysteresis and missing-reading rules.
- [x] **History page copy matches behaviour.** It no longer says "then Load"; the button says
      Refresh, and the summary names its unit (including Mbps for network history).
- [x] **Visual refresh.** Deeper cool-charcoal palette, gradient card/hero surfaces, top-lit hero
      borders, softer 14/18 px radii, more padding, a neutral glass sheen on heroes, larger page
      titles and a slightly larger title-bar icon. One accent still drives every control.
- [x] README History and "confidently wrong" notes updated.
- [x] **Narrow-window pass, simplified.** Dashboard gauges scale inside a Viewbox; the Performance
      stat strip wraps; History puts its summary on its own line under a capped picker row; the
      shared hero always puts actions and stats below the title; RGB device swatches and effects sit
      below the name; the fan header puts its actions below the title. The fan slider shares the row
      width, and Diagnostics values wrap in a flexible column. These are fixed layouts with no new
      window-width switch. Critical red was lightened to pass 4.5:1 on the raised surface.
- Not verified live: the refreshed UI (elevated app). The README screenshots still show 0.9.6.

## Phase 76 — Missing readings outside the Dashboard (2026-12-10)
- [x] **History no longer records absent sensors as 0.** `HistoryService` skips values where 0
      means "no reading" (`MetricReadings`), while real zeros (CPU/GPU load, network throughput)
      still record. Memory metrics are skipped when the total is unknown.
- [x] **Old history zeros are filtered at read time.** `HistoryRepository` adds `value > 0` for
      metrics where zero is the absent-sensor sentinel, in both raw and averaged queries, so
      existing bad rows can stay without corrupting the charts.
- [x] **History ranges now produce usable charts.** Daily = 24 hours in hourly buckets, Weekly =
      7 days in daily buckets, Monthly = 30 days in daily buckets. The page labels them "Last 24
      hours", "Last 7 days" and "Last 30 days".
- [x] **Title bar and tray say "--" for missing readings.** `MainWindow`'s health detail no
      longer prints "0°C", a missing sensor no longer votes on the verdict, and
      `TrayReadoutFormatter` shows `CPU --`, `GPU --` or `RAM --` when the sensor is absent.
- [x] **Fan-curve status no longer shows a stale temperature.** With a running curve and no
      source reading, the line now says it is waiting for a CPU/GPU reading instead of repeating
      the last "wants N% at X °C".
- [x] **Storage card shows "--" when free space is unavailable.** `StorageDriveViewModel` maps
      an unknown free-space reading to NaN (empty meter too) instead of "0 GB free".
- [x] **Local monitoring API drive fields are null when unknown.** The JSON snapshot now emits
      `null` for a drive's temperature, capacity and free space when no reading exists, matching
      its own documented contract instead of `0`.
- Verified: App head builds, `dotnet test -c Release` **289/289**. Not verified live: the elevated UI.

## Phase 75 — Review fixes, GPU fan curves, built-in monitoring API (2026-12-10)
From a full review of 0.9.11 (266 tests green; CI and Release green) plus live log evidence. Scope
was limited to work that needs no extra software: everything below is in-process or uses PawnIO
through LibreHardwareMonitor.
- [x] **Network sampling overlap.** `NetworkMonitorService` shared one `Ping` across timer
      callbacks; a 1 s ICMP timeout at a 1 s cadence let two sends overlap and threw "An
      asynchronous call is already in progress" (live log 2026-11-15 15:15:19). `SafeSample` now
      takes one non-reentrant gate and skips an overlapping tick.
- [x] **Portrait fan rename lost mid-ramp.** `PortraitFanRow` was a record and `MergeFrom` replaced
      the row whenever the rounded RPM changed. A Replace rebuilds the bound TextBox, so a name
      typed while a fan ramped lost its edit. Rows are now long-lived mutable view models driven by
      `LiveCollectionSync`; `RenameFan` updates the row immediately.
- [x] **Portrait SIZE label stale.** Only the click handler refreshed it, so an edge resize or a MON
      hop left the old preset showing. `OnAppWindowChanged` re-derives it from the live width.
- [x] **Missing sensors no longer read as zero.** Portrait and the Dashboard show "--" for an
      absent CPU/GPU temperature, hot spot, power, clock, VRAM/RAM totals and network latency; a
      drive without a SMART sensor says "temp n/a". GPU fan percent keeps 0% because zero-RPM is a
      real state.
- [x] **GPU hot spot mapping.** "Memory Junction" (VRAM temperature) was a fallback candidate for
      HOTSPOT. The mapper now uses `FindNamedOrZero` on hot-spot names only, so a card without that
      sensor reports "--" instead of another sensor's number.
- [x] **Startup-list layout race.** The 2026-10-26 "Child collection must not be modified during
      measure or arrange" crash set `ItemsSource` from an async continuation. The binding update is
      now posted at `DispatcherQueuePriority.Low`, after layout. Not reproduced since; proactive.
- [x] **Fan curves can follow GPU temperature.** New `FanCurveSource` (CPU package / GPU core). The
      controller reads only the selected source and skips writes when it has no reading; the Fan
      Control card gained a temperature-source picker and the status line names the source. Three
      controller tests pin GPU-source, CPU-source and missing-GPU behaviour.
- [x] **Built-in local monitoring API** (opt-in, loopback only, read-only): `/metrics` (Prometheus
      text 0.0.4) and `/api/v1/snapshot` (JSON) through `HttpListener` on 127.0.0.1, default port
      6733. Missing sensors are omitted from Prometheus and null in JSON (never a fabricated 0);
      drive series are labelled by DeviceId + model so two identical SSDs cannot collide. Settings
      → Performance has the switch, port and a live status line (bind failures included); App
      starts/stops it at launch/shutdown, and re-applying the same port is a no-op so an unrelated
      save cannot drop the endpoint. Covered by 7 formatter tests and 2 real-socket loopback tests.
      No new package, no external software, no control endpoint.
- [x] **Build note corrected:** `dotnet build src/AetherControl.App/AetherControl.App.csproj
      -c Release -p:Platform=x64` now succeeds on this machine (VS2022 17.14 + .NET 10 SDK, 0
      errors) and produces a fresh `AetherControl.pri`. `dotnet publish` remains unsuitable.
Verified: App head builds (0 errors), `dotnet test -c Release` **280/280**, including two real-socket
loopback tests (serve `/metrics`, serve JSON, 404, clean stop, same-port re-apply). The endpoint was
also exercised in a temporary harness before those tests: 200 on both routes and a clean stop.
Not verified live: the elevated app's Settings toggle and the Portrait visual changes.
**Needs Matt:** enable the API and open `http://127.0.0.1:6733/metrics`; apply a GPU curve in a game
and watch the case fans follow the GPU; rename a fan while it ramps.

## Phase 74 — Live review of 0.9.10: portrait gaps, process lists, CPU cost (2026-11-14)
From a screenshot of the running 0.9.10 and DPI-aware window measurements:
- [x] **Portrait FILL 8 px short** left, right and bottom. Window rect = work area (768x1306), but
      the visible frame was 752x1298: Windows draws the resizable frame's invisible borders inside
      the window rect. `WindowFrame.Inflate` grows the fill rect by the measured borders; the snap
      check uses the same rect (no loop) and also runs on activation, since the constructor's
      auto-fill happens before the borders are measurable.
- [x] **Top processes unsorted, 8 rows for a top 5** (JumpConnect 15.3% listed below 6.4%).
      `LiveCollectionSync` never reordered and kept dropped keys for 3 polls. It now `Move`s items
      into source order (same instances, no container rebuild); the four process lists use
      `maxMissedSyncs: 1`. Test added (266/266).
- [x] **Aether used 0.78 of a core** (30 s sample; 580 MB private). `superio-reopen.log`: 41/56
      polls poisoned per minute with Armoury Crate + iCUE, 2,375 full session reopens today. The
      first retry now rebuilds only the motherboard group; full Close/Open stays as the fallback.
      **Needs re-measure on 0.9.11**; uninstalling Armoury Crate should remove the cause entirely.

## Phase 73 — Native ASUS Aura motherboard RGB (replace Armoury Crate lighting) (2026-11-14)
Matt wants to uninstall Armoury Crate; RGB is the main thing it was doing for him. The board's
"AURA LED Controller" (USB `0B05:19AF`) was driven only by ASUS LightingService.
- [x] `AsusAuraUsbService`: independent implementation of the Aura USB mainboard wire format
      (protocol facts per OpenRGB's AsusAuraUSBController / AsusAuraMainboardController, GPL-2.0+;
      no code copied). Static colour, off, breathing, flashing, spectrum, rainbow; brightness scaling.
      Colour changes are not committed; **Save to board** (`0x3F 0x55`) is an explicit button
      because it writes the controller's flash.
- [x] Read-only probe on the test rig (firmware `0x82`, config `0xB0`): firmware `AULA3-AR32-0309`,
      3 ARGB headers, 0 onboard LEDs (config byte `0x1D`=3 discarded, as OpenRGB does). Table kept
      as a fixture; `AsusAuraPacketTests` pin every packet byte and the channel layout (265/265).
- [x] Discovery warns on the device card while ASUS `LightingService` runs (it rewrites the
      controller). RGB page: effect picker + Save to board for devices that support it.
- **Not yet verified on hardware:** no write has been sent to the controller. **Needs Matt:** stop
  LightingService, set a colour per the 0.9.10 notes, confirm all three headers change, then Save to board
  and reboot. Only then uninstall Armoury Crate.

## Phase 72 — RTSS overlay output, install docs (2026-10-26)
- [x] **RTSS OSD line** (opt-in, Settings → In-game overlay, migration `005_RtssOverlay.sql`,
      default off). `RtssOverlayService` writes one line per snapshot, e.g.
      `Aether  Board 52°C  Fans 1744 2606 rpm`: only the motherboard readings that Adrenalin and RTSS
      can't read. Unconnected probes (outside 10–125 °C) and 0 RPM headers are dropped; stale board
      data shows `Board: stale` rather than frozen numbers. `RtssOsdWriter` follows the RTSS SDK
      sample (slot ≥1, owner claim, szOSDEx on v2.7+, dwOSDFrame bump) and clears its slot when the
      overlay is turned off or the app exits. Tested against a fake map with the same layout
      (`RtssOverlayTests`); migration covered in `UpdateAndMigrationTests`. 259/259.
      **Needs Matt:** RTSS running + a game: confirm the line appears, and disappears on exit.
- [x] README: Installing section, "Works alongside RTSS and AMD Adrenalin", build notes corrected
      (VS 2026 / MSBuild 18, `dotnet publish` skips PRI, release workflow).

## Phase 71 — 0.9.8 install feedback (2026-10-26)
Matt installed 0.9.8 (first installer build); the app ran with no new exceptions.
- [x] Setup's "Launch" step failed with CreateProcess 740: postinstall `[Run]` runs as the
      non-elevated user. `runascurrentuser` added.
- [x] Overview detail ran two sentences together ("84% used Motherboard sensors…"); full stop added,
      and it now points at the Motherboard card (which names the contender). Regression test.
- [x] Empty status line left a blank band under the Performance and Lighting heroes; collapsed when empty.
- [x] **Portrait Mode didn't fit its display and needed scrolling** (screenshot, 768×1366 panel).
      Two causes: FILL sized to `OuterBounds`, so the bottom sat under the portrait screen's
      taskbar; and the content was a fixed-size stack in a `ScrollViewer`. FILL/auto-fill/monitor-hop
      now use `WorkArea`, and the content sits in a `Viewbox` whose child is widened by 1/scale so
      it fills both width and height (scale clamped 0.6–1.5). **Needs Matt:** check the panel on the
      portrait display, at FILL and at the 100%/75%/50% sizes.
- Observed: `superio-reopen.log` shows poisoned reads every few seconds with Armoury Crate
  (AsusFanControlService) + iCUE running. Suggested Matt stop AsusFanControlService as an A/B test.

## Phase 70 — Working alongside RTSS and Adrenalin (2026-10-26)
- [x] **GPU write audit.** Every hardware write path checked: fan writes (`SetPercent`,
      `ResetToAutomatic`, `ResetAllToAutomatic`) only resolve sensors under the motherboard's Super I/O
      sub-hardware; GPU fan data is read-only (`HardwareSnapshotMapper`). The Gaming profile only
      changes Windows Game Mode, the power plan and the foreground process priority. Nothing touches
      GPU clocks, power, fans or the overlay, so Adrenalin keeps sole GPU control and RTSS keeps the overlay.
- [x] **Name the sensor-chip contender.** The best-effort list (ASUS processes only) moved to
      `SensorContenders` with friendly names and widened to the common Super I/O readers (iCUE,
      Portrait Stats, HWiNFO, FanControl, LibreHardwareMonitor, HWMonitor, AIDA64, SignalRGB). Cached for 10 s.
      The Overview's stale warning and the Performance fan-conflict banner now name what's running
      ("Also reading the sensor chip: Armoury Crate, Corsair iCUE"). Live on the rig 2026-10-26:
      the PortraitStats task is now disabled; Armoury Crate (incl. AsusFanControlService) and iCUE are running.
      Pinned by `SensorContendersTests` (256/256).

## Phase 69 — 1.0 release blockers: startup crash, installer, release pipeline, log caps (2026-10-26)
Pre-1.0 review of the uncommitted 0.9.6 work, from evidence:
- [x] **0.9.6 portable build could not start.** `unhandled-exceptions.log` 2026-10-19:
      `Cannot find a resource with the given key: AetherAccentBrush` from `AccentPalette.Apply`
      during `OnLaunched`. `output/AetherControl-0.9.6-portable/` has no `AetherControl.pri` and no
      `.xbf`: it was packaged from a publish that skipped the PRI step, so Colors.xaml never merged.
      The fix is the build path (below), not the code. `AccentPalette` now uses `TryGetValue`
      (the indexer threw before the old `is` check could run) and logs the resource keys it found.
- [x] The uncommitted `AccentPalette.cs` didn't compile (usings and file-scoped namespace declared
      twice; called a non-existent `AppFileLoggerProvider.LogError`). Fixed in place.
- [x] **Release pipeline** `.github/workflows/release.yml`: tag `vX.Y.Z` (must equal the csproj
      `<Version>`), then tests, MSBuild Release x64, a check that `AetherControl.pri` exists,
      portable zip, Inno Setup installer, SHA256SUMS, **draft** GitHub release.
- [x] **Installer** `builder/AetherControl.iss` finished: version/source passed by CI, x64,
      machine-wide, launch after install. Upgrade and uninstall run `AetherControl.exe --exit`
      (new `ExitSignal`: same ordered shutdown as tray → Exit, so fans go back to BIOS; WM_CLOSE
      only re-hides a tray window and `/F` skips the reset). Uninstall removes the
      `AetherControl` autostart task. Settings in `%APPDATA%` are kept.
- [x] Autostart task re-registered at launch when present, so moving from the portable folder to
      the installed copy doesn't leave sign-in launching the old exe.
- [x] **Log caps.** `unhandled-exceptions.log` had reached 37 MB. It, `superio-reopen.log` /
      `hardware-open-failed.log` and `ui-value-trace.log` now go through `Core.Diagnostics.BoundedLogFile`
      (1 MB, one `.old.log` generation kept). Storage and fluid-layout traces were already capped.
- [x] Reviewed and kept the rest of the uncommitted work: Phase 67 masonry, reparse-point-safe
      cleanup with tests, error surfacing on Settings/Firmware/rename, accessibility names,
      Diagnostics "Unknown" elevation. Removed a duplicate using and an unused field from FluidPanel.
      `.gitignore` now excludes local packaging output. Suite 255/255.
**Not verified yet:** the App head can't compile on this machine (MSBuild 17.14), so CI is the first
compile of these App changes, and the installer has never been run.
**Needs Matt:** run the draft release's installer, then the Phase 59–67 visual pass, then tag 1.0.0.
**Open for 1.0 (Matt's call):** code signing (Smart App Control), LICENSE, RTSS overlay output.

## Phase 68 — 0.9.6 release: real screenshots in README and landing page (2026-10-19)
Version 0.9.6 is declared in the App csproj and the docs badge. The README and
`docs/screenshots/` previously pointed at captures from before the Phase 67 Performance layout,
and the landing page used only a markup mock. `docs/screenshots/performance.png` is replaced with a
fresh Optimisation Centre capture, and `docs/index.html` now shows that capture above the mock.
The Overview and Settings captures are from 5 Oct and predate later UI changes; refresh them from a
running elevated build.

## Phase 67 — Performance-tab masonry packing (2026-10-19)
Matt's screenshots of the Performance tab: a tall Fan Control card (six+ fan rows) forced
Gaming Profile and Quick Tasks to stretch to its height, leaving large empty areas and
pushing content down. Cause: `FlowLayout` packs by row, and every card in a row shares that
row's height. `FlowPanel` gains an opt-in `Masonry` property that places each child into the
shortest column (same column count and `MaxCellWidth` rules). Only the Optimisation page sets
it; other pages keep row mode. Build (Release x64) and the test suite pass.
**Needs Matt:** relaunch and confirm the Performance page packs without empty gaps at normal
and narrow widths.

## Phase 66 — FlowPanel cell cap (2026-10-18)
Matt's follow-up on the Performance tab: no crash this time (and no new log lines — the
measure race didn't recur), but a huge empty card under the real content that doesn't
reflow sanely with window size. Cause: `FlowLayout` had no upper cap (unlike `FluidLayout`
with its `MaxCellWidth = 360`), so at window sizes where one or two sections share a row
those cards stretched full-bleed. Cells now stop at `MaxCellWidth` (default 720 — past
every page's 440–620 minimum) and rows end early, left-aligned; all six FlowPanel pages
benefit. Pinned by 3 new `FlowLayoutTests` (251/251 suite).
**Needs Matt:** re-run the latest artifact, resize across narrow↔maximised, confirm no
full-bleed empty cards on any page.

## Phase 65 — Performance-tab measure crash (2026-10-18)
Matt ran the Phase 64 build: Dashboard fine, clicking Performance logged one fatal
`Element is already the child of another element` out of a FlowPanel child's own `Measure`
(`FlowPanel.MeasureRows`, `unhandled-exceptions.log` 18:40:01) — the native boundary hides
which element, and every custom path on that page (controls, converters, bindings,
code-behind) is tree-safe on paper, so guessing was exhausted. `FlowPanel` now isolates a
throwing child per-index in both passes (cleared when the child set changes) and logs its
type/name/DataContext — the next run names the culprit instead of crashing on it.
**Needs Matt:** run the `bc93540` artifact, open Performance, paste the new
`FlowPanel skipped child` lines from `unhandled-exceptions.log`.

## Phase 64 — App-head build repair (2026-10-18)
Matt asked for final tests plus a fresh build to try. Suite was green, but the App head had
not compiled anywhere since before Phase 50 — six genuine code/config breaks, all in code
added after the last successful local build (Oct 5, net8.0), each found by pushing and
reading CI's MSBuild 18 log (three pushes: `070b86d`, `4c42653`/`0908fd6`, `a828dac`):
- [x] **`AllowUnsafeBlocks`** in the App csproj: `SingleInstanceFocus`'s `[LibraryImport]`
      P/Invokes make the interop generator emit unsafe code (SYSLIB1062/CS0227) — the
      documented fix, not a suppression.
- [x] **Toast click-through args type:** the event is `NotificationInvoked` but its args type
      is `AppNotificationActivatedEventArgs` — `AppNotificationInvokedEventArgs` never existed
      (verified by dumping the type names out of both the 1.5 and 2.x SDK winmd). One-word
      fix in `App.OnNotificationInvoked`.
- [x] **`[ContentProperty]` moved to the class** on `SectionHeader` (CS0592: only valid on
      class declarations) — same behaviour, legal placement.
- [x] **Phase 63's `PortraitSkinIndex` read `current` before its declaration** (CS0841) —
      snapshot now declared first, duplicate removed.
- [x] **x:Bind function bindings must return the target type** (WMC1121): DashboardPage's
      `IsLive`/`IsWaiting` returned bool into `Visibility` (converter doesn't count) — they
      return Visibility now. Swept every other `x:Bind local:` function; all clean.
- [x] **`[RelayCommand]` method named `*Command`:** `StopFanCurveCommand()` generated
      `StopFanCurveCommandCommand`, so XAML bound the method itself — renamed to
      `StopActiveFanCurve`. Swept for siblings; none.
- [x] **CI `app-build` graduates:** `continue-on-error` removed now the head builds, and the
      unpackaged Release folder uploads as `AetherControl-x64-Release` (14 days) so there is
always a downloadable exe to run — neither this machine's VS2022/MSBuild 17 (can't resolve
      the .NET 10 SDK, needs MSBuild 18+) nor plain `dotnet msbuild` (no PRI/XAML workload)
      can produce one locally. See `CLAUDE.md` build notes.

Verified: `dotnet test -c Release` **248/248** locally; CI fully green on `a828dac`
(head + tests) with the ~120 MB `AetherControl-x64-Release` artifact attached.
**Needs Matt:** download the artifact from that run, unzip, run elevated, exercise Gates 0–6
end to end (tray header liveness, fan reset, skins on the portrait panel, Ctrl+K, onboarding).

## Phase 63 — Portrait skins (2026-10-18)
Second Gate 6 item: Portrait Mode had one look. Three background treatments now — Charcoal
(default), OLED black, Midnight blue — that respect the single-accent identity (per-metric hues
stay removed; only page/card/border surfaces change, never accent or severity).
- [x] **`Theming/PortraitSkinApplier`** (AccentPalette precedent): mutates the three shared
      portrait brushes in place, so picking a skin lands instantly — including an open Portrait
      window. Default re-reads the base tokens rather than hardcoding them; unknown ids fall back.
- [x] **Persisted via `004_PortraitSkin.sql`** (ALTER precedent) through `AppSettings.PortraitSkin`
      + repo read/write; applied on every Portrait open and live from Settings → Appearance
      (ComboBox on SelectedIndex, same reason as the curve picker). Migration tests extended.

Verified: `dotnet test -c Release` **248/248** (one transient `AbandonedByDeadOwner` mutex failure
on the first full run — untouched code path, green in isolation and on rerun; recorded, not
hidden). App head needs CI's `app-build` + Matt's eye on a real portrait panel (OLED black
especially). **Needs Matt:** each skin on the portrait display, instant-apply while open,
upgrade keeps prior look.

## Phase 62 — Tray flyout (2026-10-18)
First Gate 6 item: the tray menu was navigation-only while the tooltip already carried live
readings. The native Win32 popup (H.NotifyIcon renders MenuFlyout via TrackPopupMenu — no
custom visuals possible) now opens with a disabled live-readout header (same
preference-driven string as the tooltip, refreshed every poll), plus a "Reset fans to BIOS
control" safety valve routed through the curve controller's `Stop` so a running curve can't
re-drive the channels. Commands-only items as before (Click handlers silently never fire there).

Verified: same suite run as Phase 63 (**248/248**); touched XAML parses as well-formed XML.
**Needs Matt:** menu header tracks the tooltip live, fan reset stops curves/manual from the tray.

## Phase 61 — Command palette (2026-10-18)
Next Gate 6 slice: every page hid behind the nav pane and tray-only actions behind a right-click.
Ctrl+K now jumps anywhere from anywhere.
- [x] **Pure filter in Core** (`Core/Navigation/CommandPalette.cs`): AND-token matching ranked
      title-starts → title-contains → subtitle/keyword, alphabetical ties so the list never
      shuffles mid-typing. Pinned by 6 tests (`CommandPaletteFilterTests`).
- [x] **`Controls/CommandPaletteDialog`** (static, no templates): search box + two-line rows rebuilt
      per keystroke, Enter runs the top hit, click runs the row, auto-focus on open. Best-effort.
- [x] **MainWindow wiring:** single `RootGrid.KeyDown` hook (bubble-up, no per-page code),
      re-entrancy guard, 12-entry catalog — all 8 pages by area name, Portrait Mode, Run
      optimisation, fan reset through the curve controller's `Stop` (a raw service reset would be
      re-driven next tick), welcome guide. Navigation reuses `ShowAndNavigateTo` (highlight stays
      honest). Onboarding mentions Ctrl+K.
- [x] **Deliberately not done:** fuzzy (non-contiguous) matching — substring + ranking is enough
      for 12 entries; settings deep-links ("jump to fan curves") — later.

Verified: `dotnet test -c Release` **248/248, 0 warnings**; no XAML changed this phase.
App head needs CI's `app-build` + live run. **Needs Matt:** Ctrl+K from every page and from a
text field, ranking sanity ("fan" → reset first), Enter/click/Esc, palette while Portrait open.

## Phase 60 — First-run onboarding (2026-10-18)
Next Gate 6 slice after the fan curve UI: the app never introduced itself — a new user met an
elevation prompt and a dashboard with no context for why either exists.
- [x] **Show-once flag, not a registry key.** `has_seen_onboarding` via `003_Onboarding.sql`
      (ALTER precedent, not a schema change to 001 — existing installs backfill unseen and get
      the dialog once), surfaced through `AppSettings.HasSeenOnboarding` + read/write in
      `SettingsRepository`. Migration tests extended to round-trip it and pin the backfill.
- [x] **New `Controls/OnboardingDialog`** (static, reusable): elevation-why, areas-not-utilities,
      fan-safety promise, Portrait/tray pointers. Any dismissal counts as seen. Shown from
      MainWindow's startup tasks (skipped on minimised-to-tray launches — no visible parent —
      so the next visible launch shows it), re-openable from Settings → About ("Show welcome
      guide"). Best-effort everywhere: a guide must never break launch or Settings.

Verified: `dotnet test -c Release` **242/242, 0 warnings** (migration assertions included);
touched XAML parses as well-formed XML; App head needs CI's `app-build` + a live first run.
**Needs Matt:** fresh-profile launch shows it once, Later/Get started both dismiss, tray-start
skips it, About button re-opens it, wording reads right.

## Phase 59 — Gate 6 fan curve UI (2026-10-18)
Gate 6, scoped by Matt to the fan curve UI first (command palette, onboarding, portrait skins,
tray flyout deferred). The `FanCurve` + presets + `FanCurveController` engine (Phase 52, tested)
was never wired to any UI — the Performance page only had manual sliders. Now it does.
- [x] **`FanCurveController` is a DI singleton** (`ServiceCollectionExtensions`): it owns the
      snapshot subscription and hardware writes, so a per-page instance would double-drive the
      Super I/O chip and hand every channel back to BIOS on navigation away. The host disposes
      it at shutdown (channels reset to automatic, like process exit).
- [x] **Curve card in Performance → Fan Control:** preset ComboBox (Silent/Balanced/Performance,
      Balanced default), Apply / Stop buttons, read-only knot summary ("30°→20% · …") rendered
      from the same `FanCurve` objects the controller drives, and a live status line
      ("Curve \"Balanced\" wants 55% at 68 °C") fed from the existing snapshot — no extra polling.
- [x] **Single-driver rule:** while a curve is active the manual sliders and per-channel Auto
      buttons disable (with tooltips pointing at Stop); per-channel/Reset-All commands stop the
      curve instead of fighting it, and manual `SetFanPercent` ignores writes while active.
      Start refuses while `IsSoftwareControlSafe` is false, with a plain-language status message.
- [x] **Pill knows the curve:** "Curve: Balanced" (Info) while driving, else BIOS control (Ok) /
      Manual (n) (Info) as before. A curve started earlier survives navigation — the VM seeds
      from `controller.ActiveCurve` on construction and re-syncs per snapshot.
- [x] **Deliberately not done:** custom knot editing (presets only — draggable curve editor is the
      Phase 28 vision, still open); GPU-driven curves (presets are CPU-package tuned, as labelled).

Verified: `dotnet test -c Release` **242/242, 0 warnings** (suite doesn't cover App UI code —
the VM + XAML need CI's `app-build` + a live run); touched XAML parses as well-formed XML.
No screenshots from here (elevated window). **Needs Matt:** apply each preset, watch channels
follow CPU temp with no chatter at knot boundaries, Stop returns all to BIOS, pill/slider
lock-out states read correctly, navigate away and back with a curve running.

## Phase 58 — Premium-pass Gate 5 component polish (2026-10-18)
Premium Visual & Platform Pass, Gate 5 — in place, bindings stable; much already existed.
- [x] **Already satisfied, verified by reading:** MetricCard tokens/tabular/unit-at-50%/
      ThemeShadow lift, RadialGauge rounded caps + arc gradient + needle dot, sparkline area fill,
      HoverCard tokens + shadow, frame transitions. Not rebuilt.
- [x] **RadialGauge:** halo glow is Hot-only now (was always-on 0.14); Narrator name
      ("CPU: 72 °C, hot") refreshed on value/tone/label changes — a Name, not a live region, so
      nothing is announced unprompted.
- [x] **PortraitRing:** ghost track at 12% opacity. **PortraitSparkline:** min/max hairlines on
      hover (hidden for flat lines) + gentle endpoint-dot pulse (skipped under reduced motion,
      stopped on unload).
- [x] **SectionHeader:** optional right-aligned action slot (empty by default — every existing
      header renders byte-identical).
- [x] **SegmentedToggle:** sliding accent pill (measured to the active button, ModeChange glide,
      snap before layout / on resize / under reduced motion) instead of the hard background swap.
- [x] **New SkeletonBlock** (width-sized sheen loop, motion-safe) wired into the dashboard hero:
      gauges hide until `HealthLevel` leaves Unknown, skeletons hold their footprint — the app
      never flashes "0 °C" at launch.
- [x] **New StatusPill** (dot + label, token-driven, text always names the state) wired into the
      Fan Control header: "BIOS control" (Ok) vs "Manual (n)" (Info).
- [x] **Deliberately not done:** MetricCard tone cross-fade (would need per-instance brushes —
      animating the shared resource brushes would flash every card at once); HoverCard keyboard
      focus (inner content keeps system focus visuals); Light/HighContrast (app pins Dark).

Verified: `dotnet test -c Release` **242/242, 0 warnings** (suite doesn't cover App UI — the
XAML/codebehind needs CI's `app-build` + live review). No screenshots from here (elevated
window). **Needs Matt:** eyeball the toggle glide, sparkline hover + pulse, Hot-only halo,
ghost ring track, hero skeletons on a cold launch, fan pill states; Narrator pass on gauges.

## Phase 57 — Premium-pass Gate 4 Thermal Aura backdrop (2026-10-18)
Premium Visual & Platform Pass, Gate 4.
- [x] **Already satisfied, verified by reading:** `MicaBackdrop{BaseAlt}` + custom title bar
      (logo, name, live glyph+word+number health pill) both predate this gate — no change.
- [x] **New `Controls/ThermalAura`** (prompt's design, adapted to `Motion` tokens): radial glow,
      28 s drift loop, 1.2 s tone crossfade, reduced-motion snap, dispose on unload. Bottom layer
      above the Mica in both windows; created only when its setting is on (off = never exists).
- [x] **Tone drive with hysteresis, not per-poll.** New `Controls/ThermalToneTracker` (shared by
      both windows): upgrades retint immediately, downgrades wait for a 5 °C band below the
      boundary — the same band shape as `TemperatureAlertService`'s re-arm gap, applied to tone
      boundaries instead of alert thresholds. Colours: live accent while cool, amber warm, rose hot.
- [x] **Drift pauses on deactivation** (minimised, hidden to tray, alt-tabbed away) in both
      windows' existing `Activated` handlers; tone updates still land while paused.
- [x] **Settings, not migrations.** New JSON `ThermalAuraSettingsStore` (AlertSettingsStore
      precedent — two bools don't need a schema migration), DI singleton, two toggles in
      Settings → Appearance (main default ON, Portrait default OFF), restart-to-apply. Portrait's
      toggle deliberately lives in Settings, not its header: six buttons already overflow the 50%
      preset (the header collapses at 560/420 px today).

Verified: `dotnet test -c Release` **242/242, 0 warnings** (suite doesn't cover App UI code;
the control + wiring need CI's `app-build` + a live run). GPU cost NOT measured here — Task
Manager 3D engine while glowing is Needs Matt. **Needs Matt:** confirm the glow is tasteful
(not "RGB vomit"), retints cool→amber→rose under load without strobing at the boundary,
pauses invisibly on minimise, and that both toggles (after restart) create/remove it.

## Phase 56 — Premium-pass Gate 3 motion system (2026-10-18)
Premium Visual & Platform Pass, Gate 3 — extended, not duplicated.
- [x] **No new `AeMotion.cs`.** `Theming/Motion.cs` already owns durations + the live
      `AnimationsEnabled` preference; the gate's Composition helpers (`EaseOut`,
      `EnableImplicitReflow`, `StaggerIn`) plus `Reflow` (260) / `Stagger` (420) tokens joined it.
      Reduced-motion still gates everything in one place.
- [x] **Stagger-in on first navigation only.** Dashboard staggers Hero/Left/Right panels;
      Optimisation staggers its section stack (root `StackPanel` gained the `SectionsStack` name).
      Both use a static gate — the Frame builds a fresh page per navigation, so an instance flag
      could never mean "first ever". Reflow attaches on every load (idempotent, new visuals).
- [x] **Already satisfied, verified by reading (no change):** `Frame` already carries
      `NavigationThemeTransition` (dropped entirely when animations are off); `NumberTween` +
      `HoverBorderEffect` already snap when disabled; gauges animate from `EmaSmoother`-damped
      values through `NumberTween`, never raw sensors. `StaggerIn` pins opacity 1 when off, so
      nothing can be left invisible.
- [x] **Honest uncertainty:** implicit Offset animations fire for Offset changes routed through
      the visual — whether Grid/arrange reflows take that path is unproven from here. If cards
      snap rather than glide on resize, the stagger-in is still the visible win; Needs Matt's eye.

Verified: `dotnet test -c Release` **242/242, 0 warnings** (suite doesn't cover App UI code —
pre-existing shape; the Composition code itself needs CI's `app-build` + a live launch to prove).
Idle-CPU impact should be nil (one-shot finite animations, compositor-side, no timers) but is
NOT measured here. **Needs Matt:** confirm cards rise/fade on first visit, glide (or snap) on
resize, and zero motion with Windows animation effects off.

## Phase 55 — Premium-pass Gate 2 design-token system (2026-10-18)
Premium Visual & Platform Pass, Gate 2 — adapted with evidence, not applied blindly.
- [x] **No new `AetherTokens.xaml`.** The prompt assumes tokens don't exist; they do
      (`Themes/Colors.xaml` role tokens + `Themes/Styles.xaml` spacing/radii/type, audited in
      Phase 53). A second token file would be the parallel abstraction operating rule #1
      forbids — Gate 2 filled the actual gaps instead. Visual output is byte-identical by
      construction (values moved homes, none changed).
- [x] **Single `MetricTone` → brush mapping.** New `Controls/ToneBrushes.cs` (`BrushFor` +
      `GradientEndsFor`, live resource reads so mid-session accent changes propagate to Cool).
      `MetricCard.ApplyTone`'s duplicate switch now calls it; `RadialGauge`'s four hardcoded
      Warm/Hot `FromArgb` pairs moved to `StatusWarmLight`/`StatusHotLight` tokens in Colors.xaml
      (hand-tuned light ends, kept byte-identical — not a uniform ratio, so not re-derived).
- [x] **AccentPalette needs no integration work** — no second palette exists: Cool already
      resolves to the live `AetherAccentBrush`, Warm/Hot to fixed severity tokens (hot reads as
      hot under any accent). `ToneBrushes` reads resources at call time, so it inherits this.
- [x] **Remaining literals, each with a reason:** title-bar caption colours (API takes Colors,
      already read from tokens where possible); `PortraitSparkline` alpha fade + `PortraitRing`
      lighten (operate on the bound brush, not fixed colours); `AccentPalette` accent definitions
      (the palette source itself); RgbPage swatches (the button IS the colour sample); vendor
      brand brushes (trademark colours, intentionally not theme). XAML sweep confirms nothing else.
- [x] **Font NOT bundled (evidence-based no).** `FontMono` (Cascadia → Consolas) +
      `Typography.NumeralAlignment=Tabular` already stop width-shift; the App head cannot build
      in this environment, so an `ms-appx:///` font URI could not be verified as resolving in
      the unpackaged build — shipping it blind risks breaking every telemetry number. Parking Lot.
- [x] **No Light/HighContrast dictionaries.** App pins `RequestedTheme=Dark` by design (Phase 48);
      unactivatable dictionaries would be dead code. Full Light/HC belongs with a future
      deliberate light-theme gate, not a "near-identical refactor" gate.

Verified: `dotnet test -c Release` **242/242, 0 warnings** (App head unverifiable locally —
pre-existing gap; `ToneBrushes` is UI-thread code CI's `app-build` compiles). No before/after
screenshots: elevated window cannot be captured from this session, and values are unchanged so
there is nothing visual to compare. **Needs Matt:** eyeball gauges/cards after next launch
(colours should be exactly as before); font-bundling + Light-theme calls are his.

## Phase 54 — Premium-pass Gate 1 platform & dependency modernisation (2026-10-18)
Premium Visual & Platform Pass, Gate 1: every version verified on NuGet, nothing guessed.
- [x] **TFMs → .NET 10.** `global.json` 8.0.400 → `10.0.100` (latestFeature; local 10.0.401
      satisfies it); App `net10.0-windows10.0.19041.0`, Services/Tests `net10.0-windows`, pure
      libraries `net10.0`. No Windows SDK downgrade anywhere.
- [x] **Central Package Management.** New `Directory.Packages.props` (enabled via
      `ManagePackageVersionsCentrally` in `Directory.Build.props`); every `Version=` stripped
      from all seven project files. The prompt's suggested `Version 0.9.0` was deliberately NOT
      applied — it would have downgraded the shipped 0.9.5 that Settings → About reads.
- [x] **Upgrades:** WinAppSDK 1.5.240627000 → **2.5.1** (1.5 is out of support since Feb 2025) +
      BuildTools → **10.0.28000.2705** (old pin was below 2.5.1's ≥10.0.26100.4654 floor);
      Toolkit.Mvvm 8.3.2 → **8.4.2**; H.NotifyIcon 2.1.3 → **2.4.1**; Sqlite 8.0.8 → **10.0.13**;
      all `System.*`/`Microsoft.Extensions.*` → **10.0.13**; Test SDK 17.8.0 → **18.11.0** (17.8
      predates net10 testhost). Deliberately held: LHM at **0.9.6** (0.9.7 prerelease must not
      touch fan-write code), xunit/coverlet at current pins (v2→v3 is its own breaking change).
      System.Management moved UP 10.0.2 → 10.0.13 — the safe direction (LHM's minimum is 10.0.2;
      the silent-zero regression came from pinning below, never above).
- [x] **CI follows `global.json`** in both jobs instead of hardcoded 8.0.x (also matches Gate 7's shape).
- [x] Incidental fix for the gate's clean-build bar: `SameName_SecondHolder…` went async + await
      (was `GetAwaiter().GetResult()` — pre-existing xUnit1031, previously hidden by log tailing).
- [x] WinAppSDK 1.5→2.5 notes (researched, not assumed): 2.x runtime family is major-based,
      bootstrapper auto-init stays as-is, `WindowsAppSDKSelfContained` unchanged, no Mica/PRI
      migration break. No code changes were needed for any of it.

Verified: restore exit 0, `dotnet test -c Release` **242/242, 0 warnings**. App head still
needs VS MSBuild / CI `app-build` to prove the WinAppSDK 2.5 + Toolkit 8.4.2 pair (pre-existing
local gap, not a Gate 1 regression). **Needs Matt:** approve VS2026/.NET 10 SDK toolchain note
(targeting net10 needs it); launch unpackaged on his machine and confirm fan control +
Corsair RGB + RTSS FPS + tray; watch the CI `app-build` job for the 2.5.1 verdict — if it goes
red on Toolkit layout, the documented fallback is holding Toolkit and logging it in Parking Lot.

## Phase 53 — Premium-pass Gate 0 audit & baseline (2026-10-18)
Premium Visual & Platform Pass, Gate 0: read-only audit, no `src/`/`tests/` changes.
- [x] New `docs/AUDIT_PREMIUM_PASS.md`: full PackageReference + platform tables, PawnIO verdict
      (LHM 0.9.6 already PawnIO — no Gate 1 driver fix needed), theme/animation inventories,
      baseline notes. Key corrections to the prompt's assumptions: `.github/` exists (CI only),
      three live screenshots exist, repo is at Phase 52 not 21, token/motion/Mica systems largely
      exist already (extend, don't re-create), FanHelper no longer exists (single shared LHM
      session), `docs/ROADMAP.md` is the vision companion (left alone).
- [x] Support-window findings (web-verified): .NET 8 LTS ends 10 Nov 2026, .NET 10 LTS to Nov 2028;
      WinAppSDK stable 2.5.1, pinned 1.5.240627000 out of support; LHM 0.9.6 stable correct.
- [x] No LICENSE file in repo root (README: all rights reserved) — Gate 7e must ask Matt, not pick one.
- [x] Baseline: `dotnet test` 242/242 green. Live 60 s idle CPU/RAM NOT measured (elevated app,
      UIPI blocks this session) — needs Matt's own capture; existing screenshots reused as baseline.

Not independently re-verified live — needs Matt's own check (perf numbers, per-page screenshots).

## Phase 52 — Single-instance, toast deep-links, CI head build, fan-curve engine (2026-10-17)
Four user-picked enhancements from the review backlog.
- [x] **Single-instance enforcement.** `SingleInstanceGuard` (Services, unit-tested: first/second/dispose
      semantics) holds `Local\AetherControl.SingleInstance.v1` for process lifetime; a second launch
      foregrounds the running window via user32 (`ShowWindow` + `SetForegroundWindow`, same elevation
      so no UIPI block) and exits before building DI or opening a second LHM session. An abandoned
      mutex from a crash is acquirable, so a dead holder can never wedge startup.
- [x] **Toast deep-linking.** Temperature toasts carry `page=dashboard`, the Settings test button
      `page=settings`; the `NotificationInvoked` handler navigates there (no-op when already there,
      keeping the nav highlight honest). Unknown/missing keys fall back to the dashboard.
- [x] **CI App-head build (experiment).** New `app-build` job runs VS MSBuild Release/x64 via
      `setup-msbuild`. `continue-on-error` until it proves green — if the runner shares the local
      PRI-task gap this goes red-obvious instead of red-blocking; flip the flag once green.
- [x] **Fan-curve engine + presets + closed-loop controller.** Pure-Core `FanCurve` (ordered knots,
      interpolation, endpoint clamping, fail-fast validation), Silent/Balanced/Performance presets
      floored at the 20% safety floor, a 5pp `ShouldApply` anti-hunting gate (13 tests), and a
      `FanCurveController` service driving the active curve from snapshot CPU temp (7 tests against
      fakes: interpolation, gate, missing-sensor/unsafe/inactive skips, stop/dispose reset to
      automatic, channel-list refresh). Only the preset-picker UI is still unwired — the loop
      itself is proven without needing a motherboard.

Verified: full suite green, Release build 0 warnings. **Needs Matt:** double-launch the exe
(second should reveal the first, not open a window); click toasts; watch the new CI job's first
run; fan presets need a live loop-validation session before any UI wiring.

## Phase 51 — Backend/scaling: LHM 0.9.6, prepared inserts, stranded-portrait guard (2026-10-17)
From external research (similar-product survey + WinUI multi-monitor guidance) cross-checked
against this repo's own code — only items that survived contact with the actual code landed.
- [x] `LibreHardwareMonitorLib` 0.9.5 → **0.9.6** (stable, verified on NuGet) + `System.Management`
      10.0.1 → **10.0.2** in the same edit — 0.9.6's own nuspec demands 10.0.2, the exact
      lockstep the csproj comment warns about. Brings Ryzen 9000 fixes (this machine's 9800X3D),
      NVIDIA GPU core voltage and Intel iGPU telemetry. No mapper changes: the AMD SVI2/SVI3
      candidates already cover the new voltage names; NVIDIA-voltage *display* needs a model +
      UI addition and Matt's rig is AMD, so that's recorded as future work, not half-shipped here.
- [x] `HistoryRepository.InsertAsync` now prepares one INSERT and re-binds parameters per row
      instead of building 15 separate commands per minute-tick.
- [x] Portrait Mode re-homes a FILLed window stranded fully off-screen (monitor unplugged while
      hidden) on next activation — checked only when filled *and* intersecting no live display,
      so a mid-drag window is never touched. `DisplayAreaWatcher` hot-plug events deliberately
      not used (documented-unreliable in this WinAppSDK generation).
- [x] Considered and rejected: CommunityToolkit `ControlSizeTrigger` (new dependency for what
      `AdaptiveTrigger` + `ResponsiveScale` already cover); DPI-scaling SIZE presets (manifest is
      PerMonitorV2 and all preset maths is consistently in physical pixels — no verified bug on
      Matt's 100%-scaled panel, and Win32 DPI interop can't be validated in this environment).

Verified: `dotnet test` green, Release build 0 warnings. **Needs Matt:** live sensor sanity after
the LHM bump (dashboard values vs. 0.9.5, especially CPU voltage via the Super I/O fallback);
unplug the portrait monitor while FILLed + hidden, reopen, confirm it re-snaps to a live display.

## Phase 50 — Dashboard GPU processes, toast click-through (2026-10-17)
Small visual/UX batch, no new backends — both halves reuse already-shipped, already-tested machinery.
- [x] Dashboard now answers "what's using my GPU" next to "what's using my CPU": a second
      Top Processes section bound to `ProcessRankerService.GetTopByGpu` (ported long ago, previously
      only Portrait Mode displayed it), synced through the same `LiveCollectionSync` + 2s cadence
      as the CPU list, with a matching "Nothing using meaningful GPU right now." empty state.
- [x] Temperature toasts (and Settings' test notification) are now click-through: a
      `NotificationInvoked` handler activates the main window instead of the click dismissing
      silently. Best-effort — foregrounding can be refused — and dispatched, since the callback
      fires on a background thread.

Verified: full suite green (`dotnet test`); Release build of Core/Data/Services/Tests with
0 warnings. App-head XAML/codebehind can't compile in this environment (pre-existing toolchain
gap), so the new bindings need a live review. **Needs Matt:** run a GPU load and confirm the
new section lists the game (not the CPU list duplicated); click a temperature toast and confirm
the main window comes forward.

## Phase 49 — Background hygiene: bounded diagnostics, observed task failures, adapter re-resolve (2026-10-17)
From an in-depth review pass: no new features, just closing background reliability gaps the
review proved real by reading the code (no behaviour was guessed at).
- [x] `StorageDiagnosticLog` (`storage-trace.log`) was an unbounded append firing every few
      seconds in the shipped build — its own comment says "temporary, remove once resolved",
      but Phase 20's recurrence is still being chased, so it's kept and now truncated at
      256 KB (same pattern as `FluidPanel`'s layout log), with a temp-path test hook and
      regression tests proving the cap.
- [x] `FluidPanel`'s layout log now sits behind `TraceEnabled` (default off) — it was the
      only remaining dev diagnostic writing to disk unconditionally in normal operation.
- [x] Two fire-and-forget background writes are now observed instead of silent: a failed
      history insert lands in `unhandled-exceptions.log` via a fault-only continuation, and
      the external-IP lookup catches everything (it rides an unobserved task off the sampling
      timer, so anything escaping it previously vanished entirely).
- [x] `NetworkMonitorService` re-resolves its adapter when the current NIC drops below
      `OperationalStatus.Up` (unplug, disable, Wi-Fi → Ethernet handover) instead of reporting
      the dead adapter as 0 Kbps until restart; a new/changed adapter re-seeds the byte
      baseline and sits one tick out rather than diffing one adapter's counters against
      another's. First-sample baseline seeding moved out of `Start()` for the same reason.
- [x] Deliberately *not* changed: `docs/ROADMAP.md` looked like a stale fork of this file
      but is actually the vision/principles companion (says so in its own header) — left alone.

Verified: full suite green (`dotnet test`, incl. 2 new `StorageDiagnosticLogTests`), Release
build of Core/Data/Services/Tests with 0 warnings. App-head behaviour (adapter handover,
log cap in the wild) needs a live run. **Needs Matt:** switch adapters (or unplug/replug
the network) and confirm the Network card recovers without an app restart; confirm
`%APPDATA%\Aether Control\storage-trace.log` never grows past ~256 KB over a long session.

## Phase 48 — Portrait shrink & monitor hop, dark chrome everywhere (2026-10-04)
Matt's brief: continue further enhancements and improvements to the visuals;
the portrait mode also can shrink easily, and move between monitors easily too.

**Portrait Mode — shrink is now one click:**
- [x] New **SIZE** header button cycles the window 100% → 80% → 65% → 50% of the
      768×1366 design size, centred on the display it's on, then back to full. The
      preset is re-derived from the live width each click, so it stays honest after
      an edge-drag or a FILL. FILL turns off first when a preset is picked (they're
      mutually exclusive), and the floating bounds are re-pointed at the preset so
      a later FILL-off restores what the user chose, not the opening size.
- [x] All the maths is pure `Core/Layout/PortraitSizing` (steps, nearest-preset,
      aspect-preserving fit to the display, MinWidth floor, percent labels) —
      unit-tested (21 tests) alongside `NextDisplay` (monitor-hop indexing).
- [x] Header adapts as it narrows: below ~560 px the title label collapses (clock
      stays), below ~420 px the date line goes too — five header buttons + time
      never overflow even at the 50% preset.

**Portrait Mode — monitor hopping:**
- [x] New **MON** header button moves the panel to the next connected display at
      its current size, centred — one click instead of a drag across the desktop.
      Same `DisplayArea.FindAll` Count/[i] pattern as `FindPortraitDisplay` (the
      LINQ-enumeration WinRT crash). A FILLed window re-snaps to the new display's
      full bounds via the existing `OnAppWindowChanged` path.

**Visuals — one dark app regardless of Windows mode:**
- [x] `App.xaml` now pins `RequestedTheme="Dark"`. The palette was already a single
      hardcoded dark scheme and the backdrop is MicaKind.BaseAlt, but stock WinUI
      chrome (nav flyouts, TextBox/toggle states, scrollbar rails, tooltips) still
      followed the *system* theme — on a light-mode desktop that rendered light
      controls against the dark cards. Forcing Dark makes chrome match everywhere.
      (Settings' stale "no RequestedTheme at all" comment updated to match.)

Verified: 214/214 tests, MSBuild exit 0, app relaunches with no new entries in
`unhandled-exceptions.log`. **Needs Matt:** click SIZE through 50% and back on the
portrait panel; press MON with two displays attached (and with FILL on); confirm
the header clock survives the 50% preset without clipping; check a page with
flyouts/scrollbars while Windows is in light mode.

## Phase 47 — Alerts visible, portrait network, type tokens (2026-10-04)
Matt's brief: keep building — improvements across the differing pages, visual
appearance, portrait mode, fonts/colours/themes, and any functionality worth
utilising.

**Alerts became a visible feature instead of a toast that vanishes:**
- [x] New pure `Core/Alerts/AlertLog` — bounded, thread-safe session log of fired
      alerts (background-thread writes from temperature trips, UI-thread reads from
      the dashboard), with age-gating in Core (`Recent(15 min)`) so a CPU that ran
      hot an hour ago can't read as a current warning. Unit-tested (6 tests).
- [x] `TemperatureAlertService` records every trip into the log as well as toasting
      — a crossing that fires while the window is hidden survives the toast.
- [x] Overview hero shows the latest recent alert (warning glyph + "14:32 · CPU
      running hot", tooltip carries the full sentence), collapsing when none.
- [x] Settings → Alerts gains **Send test notification** — fires the exact same
      toast + log path a real trip uses, so "do alerts work?" is answerable in one
      click without heating the CPU. (Its `ShowAlert` went private → public static.)

**Portrait Mode — network row:**
- [x] New UPLOAD / DOWNLOAD / LATENCY tile row between RAM/DRIVE and FPS, fed from
      the same snapshot (no extra polling). Latency shows `--` rather than `0 ms`
      when the probe got no reply — 0 would read as a perfect ping.

**Typography — one mono voice:**
- [x] New `FontMono` token (Cascadia Mono → Consolas fallback) in Styles.xaml;
      `TelemetryLarge`/`TelemetrySecondary`/`StatValue` styles now set it, so every
      live number across Overview/Performance/History reads as an instrument value
      matching Portrait's tiles. Replaces nine hand-written `FontFamily="Cascadia
      Mono, Consolas"` literals (Portrait window ×6, PortraitMetricTile,
      Optimisation paths ×2).
- [x] New `TextOnAccent` colour/brush — near-black for labels on bright fills
      (the startup impact badge was a literal `Foreground="Black"`).

**Theme:** two new accent colours, **Rose** and **Teal** (enum append — persisted
as string names, so no migration; the Settings picker enumerates the enum).

**Page polish:**
- [x] History chart gained an accent area wash under the trace (shape of the run
      is readable at a glance, not a lone hairline); page paddings moved onto the
      `PagePadding` token (History, Devices); redundant `FontSize="12"` overrides
      and hand-rolled secondary text collapsed into `SecondaryTextStyle`
      (Diagnostics, Devices, RGB).
- FlowLayoutTests/WindowScaleTests untouched; AlertLogTests +6 → **193 tests**.
- App project compiles clean via VS MSBuild; final copy blocked only by the
  running elevated instance (elevation prompt timed out — see Needs Matt).
- **Needs Matt:** approve the `taskkill` elevation prompt so the build can finish
  and relaunch; then: Settings → Alerts → *Send test notification* should toast
  **and** appear in the Overview hero for ~15 minutes; Portrait Mode should show
  the new network row; check the mono telemetry numbers on Overview/Performance
  and try Rose/Teal in the accent picker (stock controls need a restart).

## Phase 46 — Flow layout, window-scaled type, colour tune (2026-10-03)
Matt's brief: a big pass over the Performance/optimiser page and the RAM cleaner;
"scale the windows better — scaling the text size etc. depending on window size";
"colors could be improved".

**Window-size flow (replaces Phase 45's fixed two-column grids):**
- [x] New pure `Core/Layout/FlowLayout` + `App/Controls/FlowPanel` — variable-height section
      wrapping: sections reflow 1→n columns purely from window width (per-page MinItemWidth:
      Devices 440, Settings 460, Diagnostics/Firmware 480, Performance 560, RGB 620 so the swatch
      row is never squeezed). A narrow window collapses to one full-width column instead of
      squeezing a fixed pair — the caveat Phase 45 left open is now closed.

**Window-scaled type:**
- [x] New pure `Core/Layout/WindowScale` (0.90–1.15 in 0.05 steps, reference 1400 px) +
      `App/Controls/ResponsiveScale` — text and spacing grow on a maximised window and step down
      before a narrow one crowds them. WinUI in this project has no `LayoutTransform`, so the
      page's ScrollViewer lays out at width/scale and renders back through a ScaleTransform —
      scroll extents stay correct. Wired into Performance, Settings, Diagnostics, Devices,
      Firmware, Lighting and History (Portrait stays fixed by design; the Dashboard keeps its
      own FluidPanel scaling).

**Performance page + RAM cleaner:**
- [x] LIVE MEMORY readout upgraded to an 18 px tabular telemetry number with a thicker bar;
      Startup section gained the description every other section already had; storage sizes
      already tabular, Before/After/Freed/Trimmed cards already tone-coded.

**Colour tune (`Themes/Colors.xaml`, role tokens and legacy aliases moved together so
`CardBorderStyle` etc. actually pick it up):**
- [x] Surface steps lifted a card-level for clearer depth (card/elevated/interactive), text
      secondary brightened for readability on dark, the border scale strengthened one notch.
      Same palette, same swappable accent — hierarchy reads more clearly.

- FlowLayoutTests (7) + WindowScaleTests (11) → 187 tests; build exit 0.
- **Needs Matt:** resize a page window across widths — sections should re-wrap (one column when
  narrow, two/three when wide) and type should step up/down with the window; check the tuned
  contrast on Performance/Settings and whether the type scale feels right at maximised size.

## Phase 45 — Landscape layout pass: the other pages spread out (2026-10-03)
Matt's brief: apart from the main dashboard, every page "is very portrait" —
narrow 720–900 px columns stacked down the middle of a landscape window.
Spread the information/data across the width.

- [x] Settings, Diagnostics, Performance (Optimisation), Lighting (RGB),
      Devices and Firmware raised from 720/760/900 px caps to 1400, with
      independent sections pairing off in two columns: Settings' seven
      sections in aligned row pairs (Appearance+Alerts, Performance+Tray Icon,
      Startup+Logging, Data), Diagnostics' Environment | Detected Hardware
      beside each other with Support Bundle full-width below, Performance's
      Gaming|Cooling → Quick Tasks (full width) → Storage|Startup, RGB split
      3|2 so the swatch row keeps its width, Devices' peripherals | vendor
      links, Firmware's installed | pending.
- [x] History: the metric/range/Load controls and the summary now share one
      line, and the chart is 380 px tall instead of 320.
- XAML-only — no view-model or binding changes; 169 tests still green, build
  exit 0.
- **Needs Matt:** open each page on a wide window — sections should sit
  two-up instead of one narrow column; then shrink the window and confirm the
  paired cards stay usable.

## Phase 44 — Vendor badges on Diagnostics, Performance and Storage cards (2026-10-03)
Matt's brief: extend the vendor logo badges (Phase 42) to the Diagnostics and Performance pages,
and add drive-vendor marks to the Storage cards.

**Six new drive-vendor silhouettes (`Assets/Vendors`, now 14 total):**
- [x] Seagate, Western Digital, Samsung, Crucial, Kingston, Acer sourced from Wikimedia Commons
      (SVG files rendered to PNG by the Commons thumbnailer — still no local SVG rasteriser) and
      put through the existing `tools/process-vendors.ps1` whiten → alpha-trim → fit pipeline.
- [x] Samsung's first pick (`Samsung logo wordmark.svg`) rendered as an opaque blob (96 % opaque —
      the same failure mode as the old Radeon badge), so it was swapped for `Samsung wordmark.svg`
      and re-audited; all 14 assets verified clean (transparent corners, 10–51 % ink) with
      `tools/logo-stats.ps1`.

**Drive detection — `HardwareBrands.DetectDrive`:**
- [x] Matches friendly names (`Seagate BarraCuda`, `Predator SSD GM7`, `INTEL SSDPE…`) *and* bare
      WMI model codes, because WMI's Model field usually omits the vendor entirely:
      `ST3000LM024-1SL174` → Seagate, `WDC WD10EZEX-08WN4A0`/`WDS250…` → WD,
      `CT1000MX500SSD1` → Crucial, `SA400S37480G`/`SKC2000…` → Kingston,
      `MZVLB1T0HALR` → Samsung. Two-letter prefixes require a following digit (or space for `WD`)
      so a coincidental `ST…` start can't earn a badge.
- [x] Same product rule as every other Detect*: vendors with no logo stay null (SanDisk, Micron,
      SK hynix, Kioxia fall through) rather than borrowing a related brand's mark.

**UI:**
- [x] `MetricCard` gains a `Logo` DP (BrandLogo badge beside the label, collapses when empty) and
      the Dashboard's Storage cards bind `StorageDriveViewModel.BrandLogo` (recomputed on Model).
- [x] Diagnostics → Detected Hardware: brand badges beside the CPU / GPU / Motherboard rows via
      `DiagnosticsViewModel.{Cpu,Gpu,Board}BrandLogo` (computed from the same snapshot names).
- [x] Performance → Gaming Profile header shows the GPU's mark, Fan Control the motherboard's
      (`OptimisationViewModel.{Gpu,Board}BrandLogo`, derived in `ApplyMemory` — no extra polling).
- 23 new `HardwareBrandsTests` rows — 169 total.
- **Needs Matt:** confirm badges appear on Diagnostics rows and the two Performance headers, and
  that Storage cards show a vendor mark for your drives (unknown drives must show none).

## Phase 43 — Resource conservation: adaptive poll cadence (2026-10-02)
Matt's brief: tune polling intervals for idle periods and reduce CPU/GPU overhead of the monitor
loop. Mid-phase live feedback: one vendor logo renders as a white box, and "still not scaling
when the window isn't full screen".

**Adaptive poll cadence (the monitor loop):**
- [x] New pure `Core/Timing/IdleDetector` — CPU *and* GPU under 10 % for a sustained 15 s counts
      as idle; a single busy sample exits idle immediately (one-sided hysteresis: a lull between
      bursts never slows polling, a spike is always caught at full rate). Plus `UiActivityTracker`,
      a cross-window focus flag each window's `Activated` handler writes on the UI thread.
- [x] `HardwareMonitorService` keeps its timer ticking at the configured rate but gates real polls:
      full cadence while any Aether window is focused or the machine is busy; eases to 5× the
      refresh rate (clamped to 5–10 s, never below the base rate) only when no window is focused
      *and* the system has been quiet. Each transition is logged once (`Poll cadence → …`) so the
      behaviour is observable instead of invisible background magic.
- [x] Network sampling rides the same tier via the new `INetworkMonitorService.SetMinimumInterval`
      (no timer teardown on tier flips), and the synchronous ICMP ping is coalesced to ≥2 s — it
      used to fire once per second with a 1 s timeout budget for a card that can't visually change
      that fast.
- [x] `StorageHealthProbe`'s WMI queries (Win32_DiskDrive + the partition-association query — the
      most expensive part of a fast tick) are now cached for 3 s; drive temperatures still come
      from LHM on every real poll.
- [x] Top Processes ranking eases 2 s → 10 s while idle (same detector) in `DashboardViewModel`.
- [x] Settings → Performance explains the easing next to the refresh-rate box.
- 12 new tests (`IdleDetectorTests`, `UiActivityTrackerTests`) — 146 total.
- **Needs Matt:** hide the window ~20 s on a quiet desktop → `logs/aether-*.log` should show
  `Poll cadence → 5000 ms (idle…)`; any click back into the app should log the return to 1000 ms.

**Live feedback fixes:**
- [x] Radeon badge rendered as a solid white box: its source was a fully-opaque square logo badge
      (93 % opaque — whitening blanked the glyph inside it). Swapped for the transparent 2019
      "Radeon" wordmark (73 % transparent) and verified all eight assets with a new
      `tools/logo-stats.ps1` alpha audit.
- [x] New `fluid-layout.log` in `%APPDATA%\Aether Control` — every `FluidPanel` plan transition
      (width, child count, rows, cells), because the elevated app can't be screenshotted and the
      "still not scaling" screenshot that prompted it had no logos and a lone VOLTAGE row: a
      pre-Phase-42 build. Launch evidence from the current build: `w=795 → rows=[5] cells=[159]`
      — five CPU cards share one row at that width.
- **Needs Matt:** resize the window down and confirm five CPU cards stay on one row, and that the
  Radeon/GPU badges now show as wordmarks instead of a white box.

## Phase 42 — Responsive card rows that fill, vendor brand imagery (2026-10-02)
Matt's brief: "not scaling correctly" (with two screenshots at 2554px maximised and 1939px
restored), and source nice images for AMD, ASUS, Intel, NVIDIA, Radeon, ASRock etc. to show
alongside the motherboard / GPU / CPU, plus anything else that adds visual value.

**Dashboard scaling — measured first, then rebuilt:**
- [x] Pixel-measuring both screenshots showed the wrap math never overflowed, but it left ragged
      tails (5 cards in a 6-card column stops ~200px short), an orphaned lone VOLTAGE row (5 cards
      in a 4-card column), and cells that got *bigger* when the window got *smaller* (175px cards
      maximised vs 186px at 1939px) — all symptoms of one uniform ItemWidth per grid.
- [x] New pure `Core/Layout/FluidLayout` + `Controls/FluidPanel`, replacing `FluidWrapGrid` and
      every `VariableSizedWrapGrid` on Overview and Performance: flex-wrap stretch — rows always
      fill edge to edge, a partial row stretches its cells instead of leaving a tail, no lone-child
      row when avoidable, cells stay within a 152–360px band, and the plan re-runs on every layout
      pass (measured + arranged fresh), which also retires the scrollbar-shrink race. Pure math is
      now unit-tested: 16 new `FluidLayoutTests` (134 total).
- [x] `MetricCard` MinWidth 160 → 140 so the soft-min cell never clips its own card.
- **Needs Matt:** rows fill edge to edge at both window sizes; the lone Voltage card is gone.

**Vendor brand imagery:**
- [x] Eight white-silhouette vendor logos in `Assets/Vendors` — AMD, Intel, NVIDIA, Radeon, ASUS,
      ASRock, GIGABYTE, MSI — rendered from official Wikimedia Commons logo files and normalised
      (whitened, alpha-trimmed, fitted to a 256×80 box) by `tools/process-vendors.ps1`. One uniform
      light treatment so every mark reads on the dark theme, including black wordmarks like ASRock.
      Vendor names/logos are trademarks of their owners, shown for identification only.
- [x] Pure `Core/Models/HardwareBrands` maps CPU / GPU / motherboard names to a brand — null when
      unknown, never a guessed badge (same product rule as `FirmwareVendorLinks`) — plus 8
      `HardwareBrandsTests`.
- [x] UI: `Controls/BrandLogo` (an empty URI collapses the image), an optional `Logo` on
      `SectionHeader` so CPU / GPU / Motherboard headings carry their vendor mark, and a
      distinct-logo strip in the Overview hero (AMD CPU + Radeon GPU show once each).
- **Needs Matt:** confirm the logos render beside the three headings and in the hero strip.
      (AMD + ASUS confirmed live 2026-10-02; the Radeon badge turned out to be a white box — fixed
      in Phase 43.)

## Phase 41 — Portrait flexibility, fluid dashboard, live optimiser data, real update checks (2026-10-02)
Matt's brief: improve the actual data the app shows; Portrait Mode isn't as flexible when moving
it around; look at the dials/gauges/dashboard scaling; improve the optimisers/RAM cleaner; take
inspiration from GitHub repos including his own Radium PCs Companion and OmenCore; add real
BIOS/GPU/chipset update checking. Reference code read directly: `E:\radiumpcs` (Gauge.tsx,
RamCleanerPage.tsx) and `E:\OmenCore` (CircularGauge, HardwareMonitoringDashboard).

**Portrait Mode — moving it around (the actual complaint):**
- [x] The window is now **user-resizable from its edges** — it was fixed-size, so anything that
      wasn't exactly 768x1366 ended up with content off-screen. Minimise/maximise stay disabled.
- [x] **FILL now follows the display**: `AppWindow.Changed` re-snaps a filled window when it's
      dragged to another monitor (or that monitor's resolution/orientation changes) instead of
      stranding a portrait-sized window on a landscape screen. The snap is idempotent — our own
      MoveAndResize re-enters, finds bounds already matching, and does nothing (no loop). With
      FILL off, dragging/edge-resizing is completely untouched.
- [x] FILL's tooltip now says all of that (it was easy to miss that FILL exists at all).
- **Needs Matt:** drag a filled window from DISPLAY2 → DISPLAY1 and back; edge-resize with FILL off.

**Dashboard scaling — fluid card rows:**
- [x] New `Controls/FluidWrapGrid`: on every page resize, each `VariableSizedWrapGrid` gets
      columns = floor(width / 176) (176 = the 164px design minimum card + its 12px margin) and an
      ItemWidth that divides its actual width exactly — rows run edge to edge at every window
      size instead of stopping short at a fixed 164px with a ragged gutter. Wired to SizeChanged
      on both Overview and Performance.
- [x] `MetricCard` root border: fixed `Width=160` → `MinWidth=160` so cards stretch to their cell;
      the storage cards' hard-coded `CardWidth=208` was removed (same fluid treatment applies).

**Dials/gauges (ported from Radium's current `Gauge.tsx`):**
- [x] Soft glow halo under the fill arc (a wider, low-opacity stroke of the same gradient — reads
      the same at 92px without a Composition shadow per gauge).
- [x] Leading-end needle dot riding the arc's current value (gradient end colour), hidden at
      ~empty so it never sits misaligned on the track's start cap.
- (Phase 40 already made the default arc follow the chosen accent; Warm/Hot stay fixed.)

**Optimiser / RAM cleaner — live data instead of after-the-fact only:**
- [x] The Quick Tasks card now shows a live memory strip (in-use %, bar, "X GB in use · Y GB
      available of Z GB") from the *same published snapshot* every other surface reads — the
      page previously showed nothing about the memory it was about to optimise until after a run.
      `OptimisationViewModel` takes `IHardwareMonitorService`, seeds from `LatestSnapshot`, and
      unsubscribes in `Dispose()` (the page disposes it on every navigation).
- Before/After/Freed/Trimmed result cards and the trim + standby-purge mechanics were already
  ported from Radium in earlier phases — no change to the safe path (no process termination).

**Firmware & Drivers — the data was wrong, and "update check" didn't exist:**
- [x] **Vendor links derived from real hardware, not guessed**: every GPU row used to link to
      nvidia.com even on an AMD rig. New pure `FirmwareVendorLinks` maps board manufacturer /
      GPU name / chipset vendor to the right support page — pinned by 14 unit tests, which
      immediately caught "Advanced Micro Devices, Inc." not matching "amd" (fixed).
- [x] Honest rows: BIOS version now carries its ROM release date; GPU row names the actual card
      (and skips the Microsoft Basic Display Adapter when a real driver is present); the old
      "Chipset" row actually showed the motherboard's *PCB revision* — replaced by a real
      chipset-INF query (`Win32_PnPSignedDriver`, device/INF names saying "chipset") with an
      honestly-labelled **Motherboard** model row as the fallback when no chipset driver is
      found; the network row names the adapter.
- [x] **Opt-in Windows Update search** (`Check Windows Update` button — never on page load): asks
      the local WUA COM agent (`Type='Driver'`, then `Type='Firmware'`, each independently
      guarded so an unsupported category doesn't poison the other) what's pending, lists title +
      kind + support link, and hands off to `ms-settings:windowsupdate` for the install step.
      Listing only — nothing downloads or installs; failure states are honest messages via an
      InfoBar (service disabled, agent missing, category unsupported all covered).

**Toolchain gotcha worth remembering (found by reading the generated code, not the build):**
- `{x:Bind !ViewModel.X}` **silently miscompiles** on this toolchain — the parser prints
  `token recognition error at '!'`, *drops the negation*, and binds the raw bool (the button
  came out disabled-when-idle, i.e. inverted), while the build still exits 0. Use a page
  function (`local:Page.NotChecking(...)`) instead; there is now exactly one `!`-free x:Bind
  surface and a comment in `FirmwarePage.xaml.cs` recording why. Worth checking any future
  `x:Bind` expression against its generated `.g.cs` when it involves operators.

Verified: App builds clean via VS MSBuild (only the pre-existing `Motion.cs` CA1416 + NETSDK1206
notice); **92/92 tests** (78 → 92, +14 firmware-link tests).
- *(Closed 2026-12-22 without a recorded live check; the page or fix has been reworked since.)* Not yet run live: every Phase 41 UI behaviour above needs Matt at the machine — drag FILL
      across monitors, resize the dashboard, press Check Windows Update (the WU search is
      machine/service dependent and can take tens of seconds).

## Phase 40 — Documentation, presentation & CI pass (2026-10-02)
Brief: review everything public-facing against what actually shipped (v0.9.1), refresh the
presentation layer, and give the repo a CI baseline. No hardware-safety paths touched — fan
floors, BIOS restore, RGB conflict detection and optimisation guards are all untouched.

**Landing page (`docs/index.html`) rebuilt — checked in a browser at desktop and phone widths,
zero console errors:**
- Tokens now mirror `Themes/Colors.xaml` (ground #0F1214, card/elevation tones, Status colours)
  instead of the older near-miss palette, so the site reads as the product rather than a
  generic dark template.
- The hero now shows the app itself: a CSS/SVG mock window (title bar with live health readout,
  grouped nav with the active accent bar, Overview verdict + three SVG gauges, four metric
  tiles with meters and sparklines) standing in for screenshots until `docs/screenshots/` is
  populated with real captures.
- Content brought up to date: Overview/hero/grouped-navigation wording, History's real 60-second
  recording cadence, a new Diagnostics + support-bundle card, a v0.9.1 badge, and Phase 39-shaped
  roadmap columns (self-healing Super I/O reads now listed under Shipped).
- Detail work: blueprint-grid + accent bloom behind the hero, card hover states, reveal-on-scroll
  with a no-JS fallback and a `prefers-reduced-motion` opt-out, OG/theme-color meta, and a
  narrow-viewport rule so the header stays readable on phones.

**Docs accuracy:**
- README: CI badge; Dashboard → Overview (verdict, hero, grouped navigation); History's 60s
  cadence; new "Diagnostics & support bundle" section; Shipped list extended with the 39.x
  deliverables and the three revived settings (history recording, file logging, autostart);
  In-progress list now leads with the Phase 39 remainder; Building section notes CI.
- `docs/ROADMAP.md`: banner declaring the root ROADMAP.md the source of truth; its status section
  retitled — the storage-card defect is resolved (Phase 32), with a pointer to the closing
  evidence instead of reading as an open defect.

**CI (`.github/workflows/ci.yml`):** windows-latest, `dotnet test -c Release` on push/PR/manual,
read-only contents permission, test-results artifact uploaded on failure. Deliberately does not
build the WinUI head — Phase 37's toolchain gap applies to runner SDKs too. Not yet observed on
a real runner at time of writing; the first push confirms it.

**In-app polish (build-verified; visuals need Matt's eyes — UIPI + unpackaged exe still block
agent-side screenshots):**
- `RadialGauge`: the default arc now derives from the chosen accent (+ `SystemAccentColorLight2`
  sheen) instead of a fixed blue→mint pair that ignored the accent picker, and repaints if the
  accent changes mid-session (one colour compare per tween frame, no listeners). Warm/Hot stay
  on fixed severity colours — a hot reading must read as hot whatever accent is chosen.
- Subtle accent wash behind `PageHero` and the Overview hero: 5% of the shared accent brush,
  full-bleed via `-HeroPadding`, `RadiusHero`-matched corners so it stays flush whether or not
  the Border clips its child, behind all content and never hit-testable. Same flourish rule as
  the title-bar hairline — the only two tints in the app.
- Hygiene: mojibake em-dash in a `MetricCard.xaml` comment, duplicate title-bar comment block in
  `MainWindow.xaml`, Dashboard `ScrollViewer` padding now comes from the `PagePadding` token.
- XAML gotcha worth remembering: property elements (`<Grid.ColumnDefinitions>`) must precede any
  child content — the first wash attempt put the Border before them and XamlCompiler failed with
  WMC0035 "Duplication assignment to the 'Children' property".

Verified: App builds clean via VS MSBuild (2 pre-existing warnings, neither introduced here);
78/78 tests pass.
- *(See Open items.)* Open: `Motion.cs` CA1416 — `UISettings.AnimationsEnabledChanged` requires 10.0.19041 but
      `TargetPlatformMinVersion` is 10.0.17763, so the warning fires on every App build (and the
      API could throw on 1809–1903 machines). Either raise the min version or guard the
      subscription. Not fixed here — it's a support-matrix decision, not a polish change.
- [x] *(Done: Phase 84 and earlier; new captures still listed under Open items.)* Open: screenshots for `docs/screenshots/` (and wiring them into README + the landing page)
      still need a human at the machine — crop the Network card's external IP first.

## Phase 39 — Premium UI/UX programme (planned; sub-phases 39.1–39.2 landed)
Brief: make Aether a cohesive "dark technical luxury" product without a rewrite and without
touching hardware safety (fan floors, BIOS restore, RGB conflict detection, optimisation guards).

**Audit (2026-09-26), measured against the actual code:**
- Baseline: App builds via VS MSBuild with 0 code warnings (1 NETSDK1206 RID notice); 62/62 tests.
- Design resources existed but were thin: `Colors.xaml` (8 colours), `Styles.xaml` (4 styles),
  separate `PortraitColors.xaml`. No spacing/radius/type scale. The "Accent picker not wired" TODO
  in `Colors.xaml` was stale — `Theming/AccentPalette.cs` already applies it.
- Hard-coded values across 13 non-portrait XAML files: 8 distinct font sizes (the 11px uppercase
  label hand-written 11×), 7 distinct corner radii (2/8/10/12/15/18/46), 13 distinct `Spacing`s.
- Accessibility: **zero** `AutomationProperties`, no reduced-motion handling, no high-contrast
  handling. MetricCard severity (Warm/Hot) was colour-only.
- Motion: two independent timings (150 ms hover, 220 ms NumberTween), neither honoured Windows'
  animation setting. NumberTween only runs on value change (good — no idle frame cost).
- Shell: flat 8-item NavigationView (Dashboard, Portrait, History | Optimisation, RGB, Firmware,
  Devices, Diagnostics) + Settings. Dashboard is a long two-column scroll of 160px MetricCards.
- Code-side colours: `MainWindow.xaml.cs`, `PortraitWindow.xaml.cs` title-bar button colours,
  `RadialGauge`, `PortraitRing`, `PortraitSparkline`, `SegmentedToggle` still use literals.

**Sequence** (each sub-phase builds + tests before the next):
- [x] 39.1 Audit + baseline (above).
- [x] 39.2 Design-system foundation — see below.
- [x] 39.3 Shell (implemented; build + tests + clean launch verified; **visuals unconfirmed**):
      nav regrouped to Overview / Performance / Lighting / Devices (▸ Peripherals & Utilities,
      Firmware & Drivers) / History, then Portrait Mode (non-selecting, opens its window), with
      Diagnostics + Settings in the footer. Every item keeps its old Tag, via one `PageTypesByTag`
      route table. Tooltips on every item for compact mode. `Frame.Navigated` now syncs the nav
      highlight (tray "Open Dashboard/RGB/Settings" used to leave the old item selected). Title bar:
      uppercase wordmark + live health readout (glyph + Normal/Warm/Hot + CPU/GPU °C, same
      thresholds as Portrait, hidden when no readings, `LiveSetting=Polite` for screen readers).
      Page slide removed when Windows animations are off. Caption-button colours from tokens.
      Dashboard's Motherboard section now shows a warning line when Super I/O data is stale (>3 s).
      **Deferred:** Automation item (game profiles still inside Performance — no empty page added);
      current-profile indicator (waits for 39.6 profiles).
- [~] 39.4 Overview hero — first pass implemented (build + 78/78 tests; **not yet run**: Smart
      App Control blocked the fresh build, and visuals need Matt). Matt's screenshot of 39.3
      confirmed nav, title-bar health, stale warning and the RAM ⚠ glyph all render.
      Hero panel replaces the five 92px gauges: verdict from new pure `Core.Health.SystemHealth`
      (glyph + words, Unknown when no readings, conservative wording, 6 tests), CPU/GPU names,
      board, quick actions (Portrait Mode / Performance / Lighting — navigation only), and CPU °C,
      GPU °C, memory % gauges at 148px with load/GB beneath. Narrow windows stack gauges under the
      verdict. Raw Super I/O wall (unlabelled voltages, empty fan headers) moved into a collapsed
      "Sensor detail" Expander — nothing filtered once expanded.
      Settings: About panel (real version 0.9.0 + commit, runtime), check-only GitHub update check,
      opt-in startup check with a Settings nav badge; migration runner now really runs each script
      once (`PRAGMA user_version`) — it previously re-ran all of them every launch.
      **Still open in 39.4:** card-level progressive disclosure for CPU/GPU/Memory detail rows,
      recent alerts in the hero, implausible board-probe readings (e.g. "Temperature #3: 3 °C").
- [~] 39.4b Page heroes (72c523f) — shared `Controls/PageHero` (area icon, eyebrow, title,
      purpose, actions, stat strip) on Performance, Lighting, Devices, Firmware, History,
      Diagnostics, Settings. Performance grouped into section cards with a hero stat strip; fan
      conflict banner → Warning InfoBar (safety floor / BIOS reset untouched). Lighting: 7 swatches
      + custom ColorPicker per device; status says "Sent", not "set" (no backend read-back).
      Verified: build, 78/78 tests, app launches with no new exceptions. **Needs Matt:** visual
      check of each page (pages only instantiate on navigation) and a swatch on a real device.
- [x] 39.4c Overview follow-ups from Matt's 2560px screenshot (1709f95): trends moved into the hero,
      Top Processes to the right column, "Normal · board sensors stale" headline, external IP
      masked until clicked, GPU zero-RPM explained, implausible board probes (<10 / >125 °C)
      labelled "probe likely unconnected" (value still shown). Released as **v0.9.1**.
- *(See Open items.)* 39.5 Area consolidation (Performance tabs, Devices = Firmware + Device Utilities, Lighting).
- *(See Open items.)* 39.6 Unified, versioned profiles with preview / per-component result / revert + migration.
- [x] *(Done: Phase 60.)* 39.7 First-run onboarding (capability detection, vendor-conflict summary, skip-able).
- *(See Open items.)* 39.8 Accessibility, performance, packaging and README screenshots.

**39.2 — Design-system foundation (implemented, build + tests verified):**
- `Themes/Colors.xaml`: role tokens — Surface{App,Navigation,Primary,Card,Elevated,Interactive,
  Flyout,Dialog,Hover/PressedOverlay}, Text{Primary,Secondary,Tertiary}, Border{Subtle,Standard,
  Strong,Warning,Critical}, Status{Normal,Success,Info,Cool,Warm,Warning,Hot,Critical,Error,
  Unsupported,Disabled,Disconnected}. Ground shifted slightly cool (#0F1113 → #0F1214), primary
  text off-white (#F2F4F5). All previous `Aether*` keys kept as brushes of the same roles, so no
  page broke; the single shared `AetherAccentBrush` instance is untouched (AccentPalette mutates it).
- `Themes/Styles.xaml`: spacing scale (Space4…Space48, PagePadding, CardPadding), radius scale
  (Small 6 / Control 8 / Card 12 / Hero 16, plus WinUI `ControlCornerRadius`/`OverlayCornerRadius`
  overrides so stock controls match), elevation depths, and type styles (AppTitle, PageTitle 20→24,
  PageSubtitle, SectionHeader, CardHeading, TelemetryLarge/Secondary, Body, Secondary, Caption,
  Label, SubsectionLabel, Status). New `HeroBorderStyle` / `InsetBorderStyle`.
- `Theming/Motion.cs`: shared durations (Hover 140, ValueChange 220, PageTransition 200,
  ModeChange 340 ms) + cached Windows `UISettings.AnimationsEnabled` (live-updated). NumberTween
  and HoverBorderEffect now snap instantly when animations are off — values still update.
- MetricCard: tabular numerals (`Typography.NumeralAlignment`), a warning glyph for Warm/Hot so
  severity isn't colour-only, and one `AutomationProperties.Name` sentence per card, refreshed
  once per reading (never per animation frame).
- Dashboard: repeated label markup → `LabelTextStyle`/`SubsectionLabelTextStyle`; tabular
  sparkline percentages. Portrait stale indicator uses `PortraitSeverityWarningBrush`, not a literal.
- Verified: build clean, 62/62 tests, app launched elevated, stays responsive, no new
  `unhandled-exceptions.log` entries (resource-lookup failures would land there).
- **Needs visual confirmation by Matt** (UIPI + unpackaged exe block Claude's screenshots):
  new palette/radii across pages, severity glyph placement, reduced-motion behaviour.

## Phase 38 — Visible Super I/O staleness + poison-rate evidence
- Snapshot carries `MotherboardReadUtc` + session poll/poison counters; Diagnostics shows poison
  rate, data age and vendor software; Portrait FANS shows STALE; per-minute ratio log line.
- Live (2026-09-26): 15/55 polls poisoned with AsusFanControlService + ArmouryCrate.Service
  running. Earlier claim that poisoning was "near-continuous, cooldown-limited" was **wrong** —
  it recurs ~14–16 s after each recovery. Fixed Armoury Crate detection (process is
  `ArmouryCrate.Service`). Pending: A/B with AsusFanControlService stopped.

## Phase 37 — Mapper fixture tests, Diagnostics page, dotnet-CLI Appx toolchain gap
Stage 1's last two items: pin the sensor-mapping fixes from Phase 36 against
real captured data (not just live spot-checks), and give the diagnostics/
support-bundle page a UI. Also found and worked around a real, currently-live
break in this machine's `dotnet build` toolchain unrelated to app code.

**`HardwareSnapshotMapper` fixture tests** (`HardwareSnapshotMapperTests.cs`,
new `Fakes/FakeHardware.cs` — minimal hand-written `IHardware`/`ISensor`
implementations, since the real ones come from a sealed vendor library with
no test seam):
- Pins the "Cores (Average Effective)" vs. "Cores (Average)" clock
  preference, using the exact 5395/1535 MHz pair from Phase 36's live
  capture — regresses loudly if a future change silently prefers the boost
  ceiling again.
- Pins that per-core clock never blends a "Core #1" (ceiling) and
  "Core #1 (Effective)" (real) sensor into one meaningless average.
- Pins that `CoreVoltage` rejects a `"Core #1 VID"` name (VID request, not a
  measurement) and accepts real rail names (`"CPU Core"`, etc).
- Pins the Board Temperatures fallback to all Super I/O temperature sensors
  when none match a VRM/MOS name, and that named VRM sensors are still
  preferred when they exist.
- Pins motherboard voltage sort order (stable display position across polls).
- 9 new tests, all passing; 62/62 total in the suite (was 53).

**Diagnostics page** (`Views/DiagnosticsPage.xaml(.cs)`,
`ViewModels/DiagnosticsViewModel.cs`, new nav item):
- Capability report: app version, the *loaded* LibreHardwareMonitorLib
  assembly version (not just what the csproj asks for), OS description,
  whether the process is actually elevated, detected CPU/GPU/motherboard
  names, and live voltage/fan/temperature/drive sensor counts.
- "Export support bundle": one button writes a zip to
  `Documents\Aether Control\` containing the capability report as text, the
  full latest `HardwareSnapshot` as JSON, and the last 3 days of log files
  from `AppFileLoggerProvider`'s log directory — then reveals it in
  Explorer. Follows the same fixed-path, no-picker convention
  `SettingsViewModel.ExportAsync` already uses for config export.

**Found and worked around: this machine's `dotnet build`/`dotnet test` CLI
can no longer build the WinUI3 App project at all**, restore or no restore —
`Microsoft.Build.Packaging.Pri.Tasks.dll` (the Appx PRI-resource MSBuild
task) is missing from all three installed .NET SDKs (8.0.422/9.0.318/
10.0.401), confirmed absent on disk under all three. `AetherControl.pri` in
the last successful build output is dated 2026-09-23, a day before this was
hit — something removed the file between then and now; the dotnet SDKs
themselves never shipped it in the first place, a real Visual Studio install
does. Confirmed a working Visual Studio Community 2022 install already
exists on this machine at
`C:\Program Files\Microsoft Visual Studio\2022\Community` with the task DLL
present under its own `MSBuild\Microsoft\VisualStudio\v17.0\AppxPackage\`.
**Workaround**: build the App project with VS's own `MSBuild.exe`
(`...\2022\Community\MSBuild\Current\Bin\amd64\MSBuild.exe`) instead of
`dotnet build`/`dotnet publish` — confirmed this restores and builds the App
project cleanly. `Core`/`Data`/`Services`/`Tests` are unaffected either way
(no Appx/WinUI tooling involved) and keep building fine via plain
`dotnet build`/`dotnet test`. No system files were modified to work around
this — it's a build-invocation change, not a fix to the missing component.
- [x] *(Done: fixed by the Phase 64 toolchain; see CLAUDE.md.)* Not a real fix — a full Visual Studio or Build Tools repair (or
      reinstalling the "Universal Windows Platform build tools" /
      "Windows App SDK C# Templates" workload) would be the actual fix, so
      `dotnet build`/`dotnet publish` on the App project works again without
      needing to know this detour. Not attempted — installing/repairing
      software is a system change outside this session's scope without
      asking first.

62/62 tests pass; App project rebuilds clean via VS's MSBuild with 0
warnings; Diagnostics page not yet live-verified in a running instance —
blocked by Smart App Control flagging the freshly-rebuilt .exe (the same
transient block seen earlier this session), still clearing as of writing.

## Phase 36 — Sensor-mapping accuracy, dead settings, stable LHM
Stage 1 continued. Also the first pass at Opus's other ask this session: look
for similar GitHub projects that might help.

**Sensor mapping** (live-verified against a real sensor dump):
- CPU clock now prefers "Cores (Average Effective)" over "Cores (Average)" —
  the latter is this chip's fixed boost-clock ceiling (~5395MHz, barely
  moves) rather than the real clock (~1878MHz measured live). The per-core
  fallback path (`AverageMatching`/`IndexSensorsByCore`, now with
  `requireAll`/`requireNone` name filters) no longer blends "Core #1" and
  "Core #1 (Effective)" into one meaningless average either.
- `CoreVoltage` falls back to the motherboard Super I/O chip's own Vcore
  (1.392V, confirmed real) when the CPU's own sensors have none (only a VID
  request, ~0.19V) — same rail, different sensor group.
- "VRM Temperatures" (now "Board Temperatures") falls back to all Super I/O
  temperature sensors when none are VRM/MOS-named — this board reports 6
  real ones under generic names; the empty-state text previously claimed
  "no VRM temperature sensors reported", which was false.

**Six dead settings** — saved to the database, read by nothing:
- `StartWithWindows` → new `AutostartService` creates/removes a Task
  Scheduler entry (`/RL HIGHEST` — silent elevation at logon; a plain
  Run-key value can't do this for an elevated app without a UAC prompt
  every login). Verified live: create, query, delete all correct.
- `StartMinimisedToTray` → `App.OnLaunched` hides the window right after
  activation when set.
- `HistoryRetentionDays` → new `HistoryRecorderService` also fixed a much
  bigger, previously undiscovered gap: `IHistoryService.RecordAsync` had
  **zero callers anywhere in the app** — History has never recorded a
  single real sample despite being a shipped, advertised feature. Now
  records every 60s and purges older-than-N-days daily (+ once at startup).
- `LoggingEnabled`/`LogLevel` → new `AppFileLoggerProvider` is the first
  logging provider ever registered in this app. Every existing
  `_logger.LogWarning`/`LogError` call throughout the codebase went nowhere
  a user could see. Daily rolling file under `%APPDATA%\Aether Control\logs\`,
  14-day retention, gated live by these two settings. Verified live: real
  HTTP diagnostic entries confirmed written.
- `Theme` → removed. No light/system theme is implemented anywhere
  (`Colors.xaml` is one hardcoded dark palette) — the picker changed
  nothing; better to remove it than pretend it worked.

**Similar-project research** (per Opus's ask):
- `LibreHardwareMonitor` shipped a real stable **v0.9.5** (2026-01-07, PR
  #1704 fixes NCT6701D officially) and **v0.9.6** (2026-02-14) — this
  project was pinned to `0.9.5-pre429`, a prerelease over 150 iterations
  behind the actual 0.9.5, only because that was the first prerelease found
  to fix the original fan-detection gap before the real release existed.
  Moved to stable `0.9.5` (bumping `System.Management`→10.0.1 and
  `HidSharp`→2.6.4 in lockstep, both required by 0.9.5's own dependency
  graph). Did not jump to 0.9.6 — that package ships only RID-split runtime
  assets, which would need extra `RuntimeIdentifier` plumbing; a separate,
  riskier change for another time.
- `Rem0o/FanControl` (20,944 stars, MIT-adjacent "Other" license, actively
  maintained) — its issue tracker has multiple long-running "LibreHardwareMonitor
  could not initialize or has no sensors" threads across many different
  boards. Confirms the Super I/O reliability problem Phase 34 fixed is a
  widely-shared pain point across this whole class of app, not a one-off
  quirk on this machine — the self-healing approach is broadly justified,
  not overengineering. Its own source isn't public (only the release/issue
  repo), so no architecture to borrow directly.
- `LibreHardwareMonitor`'s own official GUI (`LibreHardwareMonitor.Windows.Forms`
  in the main MPL-2.0 repo) is a single elevated WinForms app with no
  service split at all — confirms Stage 2's planned service/UI split has no
  simple reference to copy from even in the library's own upstream project;
  it'll need original design work.
- Two very new (May/Sept 2026), single-star, similar-scope hobby projects
  (`Vlottiz/pc-monitor`, `babuskaruska/openhardwaremonitor-2026`, the
  latter with no license at all) turned up but are too immature and
  unproven to mine for architecture — noted for awareness, not adopted.

53/53 tests pass throughout; full solution rebuild clean at every step;
live-verified via real launches after each change (mapping values, file
logger output, Task Scheduler create/query/delete, stable-LHM upgrade with
no `Computer.Open()` regression and self-healing still working).


Stage 1's second item: the audit found 4 crash dumps in 30 days, most with a
`RO_E_CLOSED` / `combase.dll` signature roughly 30s after launch. No native
debugger is installed on this machine (WinDbg/cdb) to read the dumps
directly, so this was root-caused by code-path analysis instead — reasoned
through every step of `MainWindow.OnWindowClosed`, cross-checked against the
crash signature and timing, then verified by closing the specific race it
implicates.
- **Root cause**: `OnSnapshotUpdatedForTray` (subscribed for the app's whole
      life, fires on the hardware poll's background thread) does
      `DispatcherQueue.TryEnqueue(() => TrayIcon.ToolTipText = ...)`.
      `OnWindowClosed` disposed `TrayIcon` before ever stopping the hardware
      monitor's timer or unsubscribing that handler. `TryEnqueue` is
      asynchronous — a callback already sitting in the UI-thread dispatch
      queue (enqueued a moment before the user closed the window) runs
      *after* `TrayIcon.Dispose()` and touches the now-closed WinRT object.
      `RO_E_CLOSED` is exactly "the object has been closed."
- [x] Unsubscribe `SnapshotUpdated -= OnSnapshotUpdatedForTray` as the first
      thing in the real-shutdown branch — stops any *new* callback.
- [x] `_isClosing` guard inside the already-queued callback itself — stops
      the one edge case unsubscribing can't (a callback enqueued before
      `OnWindowClosed` even started running).
- [x] Reordered: unsubscribe → dispose background services → dispose
      `_portraitWindow` → dispose `TrayIcon` → dispose the hardware session
      itself → unregister notifications → exit. Not the previous order.
- [x] **Found a second real bug while auditing this same path**:
      `TemperatureAlertService` and `IGameProfileService` are both
      `IDisposable`, each subscribe to a long-lived singleton's event (or run
      their own background `Timer`), and neither was ever disposed anywhere
      — a plain resource leak independent of the crash, not just a shutdown-
      ordering issue. New `App.StopBackgroundServices()` disposes both,
      called from `MainWindow`'s shutdown path.
- [x] 53/53 tests still pass; full solution rebuild clean.
- [x] Verified via 6 real graceful-close cycles — `taskkill` *without* `/F`
      (an actual `WM_CLOSE` through `OnWindowClosed`, not a force-kill that
      bypasses application code entirely) against a live, elevated instance.
      Had to temporarily flip `minimise_to_tray_on_close` off in the SQLite
      settings DB first — with it on (the default), a graceful close just
      hides to tray rather than exercising the real shutdown path at all,
      which is itself worth knowing. All 6 exited cleanly; zero new crash
      dumps; setting restored to its default afterward.
- **Honest limit**: the original crash was roughly weekly, i.e. rare — 6
      clean cycles is not a statistical disproof of a rare race. What's
      actually verified is that the specific mechanism the crash signature
      implicates is now structurally closed (unsubscribe-before-dispose plus
      a guard on the one already-queued case), not that six trials happened
      not to hit it. Installing a native debugger (WinDbg/cdb — not present
      on this machine) to read the existing crash dumps directly would give
      real confirmation; flagged as a possible follow-up if a crash recurs.

## Phase 34 — Single hardware owner + self-healing Super I/O reads
Opus 5.5 audited the whole project live on Matt's machine (crash dumps, event
log, a live sensor dump, an A/B contention test) and produced a 5-stage plan;
Matt approved two immediate decisions (disable fan writes until fixed; do the
background-service split right after this stage) and asked to work through
the plan. This is Stage 1's first and largest item.
- [x] **Removed `AetherControl.FanHelper.exe` entirely** (project, solution
      entry, `ProjectReference`/copy-target, DI registration). A live A/B test
      (2026-09-23) proved this app's own out-of-process fan-RPM probe was the
      thing breaking motherboard reads: two concurrent Super I/O readers on
      the same Nuvoton NCT6701D chip make BOTH sides read back a poisoned
      pattern (every voltage rail collapsed to one of two identical values —
      Vcore = AVCC = CMOS Battery = 2.04V or 4.08V) persistently. Fan RPM is
      now read from `HardwareMonitorService`'s own single session, same as
      every other motherboard sensor.
- [x] **`IFanControlService.IsSoftwareControlSafe`** — per Matt's approval,
      `SetPercent` no-ops unless this is true. Returns `true` now that the
      contention source is removed (`ResetToAutomatic`/`ResetAllToAutomatic`
      were never gated — returning to BIOS default is always the safe
      direction).
- [x] **A much deeper problem, found while verifying the above**: removing
      FanHelper alone did NOT fully fix it. A fresh `Computer.Open()` on this
      board sometimes gets a poisoned first Super I/O read that never
      self-corrects for that session's lifetime — reproduced with a live
      capture showing 30 consecutive one-second polls all reading the
      identical invalid pattern, with nothing else touching the chip.
      Separately, already-installed vendor software (Armoury Crate, iCUE —
      both running throughout testing) genuinely does poll the same chip on
      its own schedule: an idle system with nothing of Aether's own running
      concurrently re-poisoned on an unmistakably periodic ~11-second
      cadence.
- [x] **`HardwareMonitorService.LooksPoisoned`** (`internal static`, pure —
      takes plain voltage values, not `ISensor`, specifically so it's
      unit-testable) — flags a read where 4+ voltage sensors collapse into
      fewer than 4 distinct values. Real boards report many genuinely
      different rails; this board's 15 sensors cover at least 8 when reading
      correctly (measured), 2 when poisoned.
- [x] **`EnsureSuperIoReadsAreValid`** — called once at startup after
      `Computer.Open()`: detects, and if poisoned, Close()/Open()s and
      re-checks, up to 5 attempts.
- [x] **Mid-session self-healing in `Poll()`** — the same detection runs on
      every poll. A poisoned tick falls back to the last known-good
      motherboard reading (same "stale beats garbage" convention already used
      for storage free-space) rather than publish impossible values, and
      schedules a reopen for the *start* of the next poll (not mid-tick —
      this poll's already-fetched `IHardware` references stay valid for the
      rest of this tick). Rate-limited to once per 10 seconds
      (`ReopenCooldown`) so sustained real contention can't turn into a
      Close/Open on every single poll.
- [x] **Found and fixed a self-inflicted infinite loop while testing this**:
      the first version of the mid-session recovery did one blind
      Close()+Open() with no verification. Because a reopen's own very next
      read can *also* be poisoned (same root quirk), this could re-trigger
      the mid-session check on the very next poll forever, with zero external
      cause — confirmed live (continuous poison/reopen pairs ~2s apart,
      unbounded, after all external test processes had already exited). Fixed
      by routing the mid-session recovery through the same verify-and-retry
      `EnsureSuperIoReadsAreValid` startup uses, plus the cooldown above.
- [x] **`hardware-open-failed.log` / `superio-reopen.log`** — permanent,
      minimal, best-effort file logs (`%APPDATA%\Aether Control\`) for
      `Computer.Open()` failure and every poison/recover/reopen event. No
      `ILogger` provider is wired up anywhere in the App project (it goes to
      the Windows Event Log, not nowhere — corrected a wrong claim from an
      earlier session), so this is the only place a future regression like
      this is visible without a live diagnostic session.
- [x] **`SuperIoPoisonDetectionTests`** (6 tests) — pins the detection logic
      against the *exact* voltage values captured live from both the
      poisoned and healthy reads on this machine, plus the sensor-count and
      boundary edge cases. 53/53 tests pass overall.
- [x] Verified end-to-end multiple ways: (1) external probe vs. Aether
      running/closed — matched the pre-fix baseline; (2) 30 consecutive polls
      from Aether's own live session; (3) 6 then 5 confirmed launch/kill
      cycles with no poisoning; (4) a deliberate 20-request hammer against a
      running session — detected and recovered every time, no garbage ever
      reached `LatestSnapshot`; (5) a single gentle probe against normal
      operation — caught a real collision, self-healed in ~2.4s.
- [x] README/docs site updated (FanHelper removed from the project table,
      build instructions, and provenance section; "One safe hardware
      session" bullet now describes the self-healing behaviour).
- **Not yet done** (rest of Stage 1): crash-dump analysis (no native debugger
      installed — `cdb`/WinDbg still needed), ordered shutdown, sensor-mapping
      accuracy fixes (effective clocks, real Vcore, named board temps, unused
      data), wiring up or removing the 6 dead settings, a diagnostics/support-
      bundle page, and hardware-fixture tests for the CPU/GPU mapper.

## Phase 33 — Shared metric-quality model — storage
Continuing `docs/ROADMAP.md`'s "Next" sequence after Phase 32 closed. Added
`MetricQuality` (`AetherControl.Core.Enums`: Good/Stale/Unavailable/
Unsupported/PermissionRequired/Conflicting/Disconnected/Error) and applied
it to storage — the two metrics in `docs/ROADMAP.md`'s "Initial rollout"
list that already had a codebase to attach it to.
- [x] `StorageDriveInfo.IsFreeSpaceStale` (bool) → `FreeSpaceQuality:
      MetricQuality`. `StorageHealthProbe.QueryPhysicalDisks` now correctly
      distinguishes `Stale` (real prior reading, just not fresh this poll)
      from `Unavailable` (never had a reading for this disk at all) —
      previously both were the same `true`.
- [x] New `TemperatureQuality` field — caught and fixed a real, previously-
      silent bug while wiring this up: `HardwareSnapshotMapper.MapStorage`'s
      `FindValue` fallback-to-zero pattern meant a drive with no real SMART
      temperature sensor exposed displayed a fabricated "0°C", indistinguishable
      from a genuine 0°C reading. Added `TryFindValue` (reports whether a
      sensor was actually found) and set `TemperatureQuality = Unsupported`
      when none is. `StorageDriveViewModel.DetailText` shows "temp n/a" for
      these drives instead.
- [x] Build (Core/Services/App) clean, all 47 tests pass, app launches and
      runs without a crash on the rebuilt binary.
- **Deliberately deferred**: CPU/GPU temperature, fan RPM, network
      throughput, RTSS FPS — each would touch `HardwareSnapshotMapper` (more
      sensors), `DashboardViewModel`, `PortraitViewModel`,
      `TrayReadoutFormatter`, and `HistoryService`/alerts, a materially
      larger blast radius with no currently-evidenced failure mode (unlike
      storage, which had two real, live-captured bugs). Rolling this out
      further without a specific reported problem to anchor each change
      risks the exact "destabilise working hardware control" outcome the
      product roadmap itself warns against.

## Phase 32 — Per-device view models: the real architecture
Matt: C: was stable after Phase 31, but a second SSD was still repeatedly
jumping, and correctly pushed back on the display-precision-equality
approach — patching `StorageDriveInfo.Equals` to exclude another volatile
field every time one was found is a losing game, not a fix. Live trace
(`/nvme/0`, 454 distinct card instances over 14 minutes) confirmed the
push-back: exact record equality fixed 3 of 4 drives but the one under
continuous real write activity kept regenerating.

**Root fix, not another equality patch**: separated stable identity from
volatile telemetry entirely, per the requested design.
- [x] `LiveCollectionSync<TViewModel, TSnapshot, TKey>`
      (`AetherControl.Core.Collections`) — owns an `ObservableCollection<TViewModel>`
      and keeps it in sync with a fresh snapshot list every poll: `Add` only
      for a genuinely new key, `Remove` only after a key has been absent for
      `maxMissedSyncs` consecutive polls (default 3 — absorbs one transient
      miss without visibly dropping a card), and for every key still
      present, an in-place `Apply` call onto the *same* view-model instance.
      **No `Replace` is ever issued for an existing key.**
- [x] `StorageDriveViewModel`, `NamedSensorValueViewModel`, `ProcessUsageViewModel`
      (`AetherControl.App.ViewModels`) — long-lived, one per stable identity
      (DeviceId / sensor name / Pid), created once, `Apply()`'d in place
      forever after. Each field is a normal `[ObservableProperty]` —
      CommunityToolkit's generated setter already compares old/new per field
      and only raises `PropertyChanged` for what actually changed, which is
      "raise PropertyChanged only for properties that materially changed"
      with no whole-object equality needed at all. `StorageDriveViewModel`
      also traces exactly which field(s) changed on each `Apply` when
      `StorageDiagnostics.TraceEnabled` (answers "which field causes each
      replacement" with evidence, even though there's no more replacement
      to cause).
- [x] `StorageDriveInfo.Equals`/`GetHashCode` **override removed** — reverted
      to plain, byte-exact record equality. Per the explicit design
      constraint this phase was built to: domain-model equality must not
      depend on display precision, and with per-field view-model updates
      there's no code path left that needs whole-object equality for
      storage at all. `StorageDriveInfo` stays exactly what it always was:
      an immutable, byte-precise service-layer snapshot.
- [x] `DashboardViewModel.Drives`/`MotherboardVoltages`/`MotherboardFanSpeeds`/
      `MotherboardVrmTemperatures`/`TopProcessesByCpu` and
      `PortraitViewModel.TopCpuProcesses`/`TopGpuProcesses` all migrated to
      `LiveCollectionSync` + their view-model type. `PortraitViewModel.Fans`
      deliberately left on plain `MergeFrom` — `PortraitFanRow`'s `RpmText`
      is already a pre-formatted, rounded string, so record equality on it
      is already precision-correct with no risk of the same failure mode;
      migrating it would have been unnecessary churn.
      `StorageDetailConverter` removed — a converter over a *whole* bound
      object only re-runs when the DataContext reference itself is swapped,
      not when `ObservableObject` raises `PropertyChanged` for one of
      several fields it reads, so it couldn't stay reactive under this
      design. Replaced with `StorageDriveViewModel.DetailText`, a computed
      property refreshed via `OnHealthChanged`/`OnTemperatureCelsiusChanged`/
      `OnIsFreeSpaceStaleChanged` partial hooks — the same pattern already
      used for `FreeGb`/`CapacityGb`/`UsedPercent`.
- [x] 16 new tests: 9 in `LiveCollectionSyncTests` (new device creates one
      card; changed volatile field updates in place, same instance; changed
      value updates in place; same key retains the same instance across 50
      polls with continuous tiny drift; enumeration order never recreates
      either card; a removed device survives one transient miss but is
      removed after reaching the absence threshold; reappearing before the
      threshold cancels the miss counter and reuses the same instance;
      multiple independent devices each get their own stable card) plus
      2 replacing the removed display-precision tests in
      `ObservableCollectionMergeExtensionsTests` (now framed around what
      `MergeFrom` is actually still used for — Portrait's Fans list).
      44 → 47 net after removing the 2 tests that specifically pinned the
      now-reverted precision-equality behaviour.
- [x] **Live verification: confirmed.** The Smart App Control block
      (`Microsoft-Windows-CodeIntegrity/Operational` event 3077/3118 —
      almost certainly triggered by how many times this unsigned binary was
      rebuilt/relaunched with a different hash in one session) cleared on
      its own on the next launch attempt. Ran the build live with tracing
      on for ~90 seconds and checked `ui-value-trace.log` directly: **every
      one of the 4 drives — including `/nvme/0`, the one that had shown 454
      distinct card instances over 14 minutes before this phase — held
      exactly one real `MetricCard` GUID for the entire session.** Real,
      sub-perceptible telemetry changes (`Apply: FreeBytes
      717264080896->717264076800 (ΔGB=-0.000004)`, genuine filesystem
      activity) were applied in place with zero card recreation. The
      original 680/340-style oscillation cannot occur under this
      architecture — there is no code path left that tears down and
      recreates a card for an unchanged or trivially-changed reading.
      Per `docs/ROADMAP.md`'s own "Definition of done for the storage
      issue," every listed criterion is now satisfied. Gated
      `StorageDiagnostics.TraceEnabled` back to `false` (default,
      no-overhead) now that it's done its job — the infrastructure stays
      in the codebase rather than being deleted, since it's what actually
      cracked this, and the exact same trace could catch a future
      "card flickers" report the same way.
- **Not done, explicitly out of scope for this phase**: an
      `IIncrementallyUpdatable<TSnapshot>` interface was suggested as one
      possible shape; `LiveCollectionSync`'s constructor-injected delegates
      (`create`/`apply`) were used instead, since the view-model types
      already differ enough in constructor requirements
      (`StorageDriveViewModel` needs `DeviceId` from the snapshot at
      construction, others don't) that a single interface didn't fit more
      cleanly than delegates. Network adapters, GPUs, and plugin widgets
      were named in the review request but don't exist as multi-item
      collections in the current codebase (Aether shows one GPU and one
      network adapter as scalar properties) — nothing to migrate there.

## Phase 31 — 680/340 flicker: confirmed root cause
Matt reported the 680GB/340GB alternation was still reproducible after Phase
30, and correctly pushed back that Phase 30 only ever proved the *backend*
(StorageHealthProbe) was stable — it never traced what the UI layer actually
did with a value once bound. This phase instruments and traces the full
pixel path instead, per that push-back.

**Found, via a real cross-repository comparison, not guessing:** `NumberTween`
is a direct port of Radium PCs Companion's `useAnimatedNumber.ts`
(`E:\radiumpcs`, already a documented reference project — see Phase 10). The
original hook coerces a non-finite (`NaN`/`Infinity`) value to 0 and
**returns immediately** (no animation). The WinUI3 port coerced to 0 but
**fell through** into the animation path, so a single non-finite input would
glide the last real value down toward a fabricated 0 — for a value around
680, visibly passing through ~340 on the way. Real, evidenced port-fidelity
bug; fixed. However, no concrete reachable path was found for storage's own
`FreeGb` to actually go non-finite under real WMI conditions, so this alone
doesn't explain the report — see below for what does.

**Confirmed root cause, captured directly in a live trace (not inferred):**
Added `UiValueTraceLog` + `MetricCard.DiagnosticTag` (opt-in, temporary —
see `StorageDiagnostics`), wired to the Storage section's cards, and ran the
app with tracing on. The trace showed a **brand-new `MetricCard` instance
GUID appearing roughly once every second, forever**, for every storage card
— each one animating from 0 up to its real value over ~15 frames. For a
value like 682GB, that climb passes through ~340 (its half) as a completely
ordinary intermediate frame. This is not a wrong value — it's the correct
value, climbing from zero to itself, every single second.
- **Why**: `ObservableCollectionMergeExtensions.MergeFrom` (Phase 23)
  replaces the collection item via the indexer whenever a fresh reading
  differs from what's there — but `StorageHealthProbe` builds a brand-new
  `StorageDriveInfo` every poll even when nothing changed, and plain classes
  compare by reference, so "differs" was true on literally every poll.
  Phase 23's own doc comment asserted that `ItemsControl` recycles the
  container on a `Replace` and just rebinds it — **that assumption was never
  verified and was wrong** for an `ItemsControl` backed by a
  `VariableSizedWrapGrid` `ItemsPanel` (no virtualization support): it tears
  the container down and rebuilds it on `Replace`, exactly like a full
  `Reset`.
- [x] Converted `StorageDriveInfo`, `NamedSensorValue`, `ProcessUsageInfo` to
      `record`s (value equality) so two separately-constructed, field-
      identical readings are actually equal.
  - `StorageDriveInfo` further overrides `Equals`/`GetHashCode` to compare
    at **display precision** (whole GB/°C, matching its own `"F0"` format)
    rather than raw bytes — the system drive is under real, continuous
    write activity (temp files, browser cache, logs), so its exact
    `FreeBytes` differs by a few KB on nearly every poll even though the
    *displayed* number never moves. Plain record equality (byte-exact)
    fixed 3 of 4 drives immediately in the live trace but left the actively-
    written system drive still rebuilding every second — caught by watching
    the *second* live trace, not assumed.
- [x] `ObservableCollectionMergeExtensions.MergeFrom` now skips the indexer
      assignment entirely (no `Replace` event, no container touched) when
      the incoming item is value-equal to what's already there. Relocated
      from `AetherControl.App.ViewModels` to `AetherControl.Core.Collections`
      — it has zero WinUI dependency and belongs where it can be unit tested
      directly (the App project's TFM can't be referenced from the test
      project's).
- [x] `NumberTween` split into a thin WinUI3 adapter plus `TweenState`
      (`AetherControl.Core.Animation`) — pure, no `CompositionTarget`
      dependency, fully unit tested. This is what made the non-finite-input
      port-fidelity fix testable at all.
- [x] Temporary diagnostics added and left in place for now (not deleted
      immediately per Part 8 — the fix should stay observable until Matt
      confirms it live): `UiValueTraceLog` (writes to `ui-value-trace.log`
      when `StorageDiagnostics.TraceEnabled`, opt-in per `MetricCard` via
      `DiagnosticTag`), and an animation bypass
      (`StorageDiagnostics.AnimationEnabled = false` skips `NumberTween`
      entirely for tagged cards, writing the formatted value straight to the
      `TextBlock`). Both are static, in-memory, non-persisted flags — not
      wired into `AppSettings`/SQLite, since a schema migration is more risk
      than a short-lived diagnostic warrants. **Remove `StorageDiagnostics`,
      `UiValueTraceLog`, `MetricCard.DiagnosticTag`, and the `DiagnosticTag`
      binding in `DashboardPage.xaml` once the fix is confirmed closed.**
- **Live verification status**: rebuilt and relaunched with tracing on.
  First trace run showed the bug directly (a new card GUID every second,
  all 4 drives). After the record-equality fix, a second trace run showed
  3 of 4 drives fully stable (exactly one card instance for the whole
  session) — the 4th (the actively-written system drive) was still
  rebuilding every second, which led directly to the display-precision
  equality fix above. **That second fix has not yet been re-verified live**
  — the running instance is elevated and couldn't be closed from this
  session to rebuild; needs one more close/rebuild/relaunch/observe cycle.
- [x] 6 new regression tests
      (`ObservableCollectionMergeExtensionsTests`) pin: an unchanged reading
      produces no `CollectionChanged` event at all and the original object
      instance is preserved; a real change still replaces; 10 repeated
      identical polls produce zero replaces after the first insert; a
      value-equal `StorageDriveInfo` really does equal another
      independently-constructed one; sub-whole-GB byte drift on an actively-
      written drive counts as unchanged; a change large enough to cross a
      whole-GB boundary still counts as changed.
- [x] 9 new `TweenState` tests
      (`TweenStateTests`) pin: a fresh state starts at 0; a non-finite
      target is ignored outright (value stays exactly where it was, not 0,
      not halfway); a real `0.0` target still animates normally (the fix
      doesn't swallow legitimate zero readings); a repeated identical target
      snaps rather than restarting; a target within the snap threshold also
      snaps; a new target arriving mid-animation redirects from the current
      *interpolated* value, not the original start point; a completed
      animation clears `IsAnimating`; 20 repeated identical polls never
      animate; large realistic GB values round-trip precisely.
- **Cross-repository review (partial, evidence-based)**: found
  `theantipopau/pccompanion` (public GitHub repo) — this is "PC Companion,"
  already known locally as Radium PCs Companion (`E:\radiumpcs`, read and
  ported from extensively in earlier phases — see Phase 10's `RadialGauge`/
  `MetricCard`/`SeverityToneConverter`/`NumberTween` ports). Diffing
  `useAnimatedNumber.ts` against `NumberTween.cs` directly is what surfaced
  the non-finite-handling port-fidelity bug above — a real code-level
  comparison, not a README feature-list comparison. The full 30-category
  comparison matrix (OmenCore + Portrait Stats + PC Companion vs. Aether,
  across polling/timers/portrait-detection/fan-safety/tray/automation/etc.)
  requested alongside this was **not** completed in this pass — it's a
  large, separate undertaking, and the one comparison actually relevant to
  the open defect (the animation hook) was prioritized and completed instead
  of spreading effort across all 30 categories shallowly. Logged as a
  follow-up phase rather than rushed.
- **UI/UX redesign (Parts 10-13 of the audit brief)**: not attempted in this
  pass. A full navigation restructure, new visual language, accessibility
  overhaul, and asset inventory is real, valuable work, but doing it in the
  same pass as an active, actively-being-diagnosed data-correctness defect
  — without the ability to visually verify any of it live (no computer-use
  access to this unlisted app) — is exactly the "no broad UI rewrite without
  regression validation" risk the audit brief itself warned against.
  Deliberately deferred, not skipped.
- [x] Build (Core, Services, App via VS MSBuild) and full `dotnet test` run
      clean before and after every change in this phase: 38 passing after
      Phase 30 → 40 passing at the end of this phase, 0 failures throughout.

## Phase 30 — Formal storage audit — stale-not-zero + regression tests
A detailed audit brief described free space "flickering between ~680GB and
~340GB" and required diagnosis from real evidence only, no UI smoothing as a
disguise, and a proper regression-tested fix. Full write-up (evidence, data
flow, files, remaining risk) delivered as a chat report; this entry is the
durable record.
- **Could not reproduce 680/340 live.** `storage-trace.log` had ~6300+ polls
  already logged since the Phase 20-23 fixes landed — completely stable
  throughout, no zero readings, no halving, no duplicate/reordering
  artifacts. 680 is close to real drive C:'s free space at various points
  this session (664-682GB); 340 is close to exactly half of that. That
  match is the basis for what follows — it is a code-verified mechanism,
  not a directly-captured trace of the reported event, and is reported as
  such rather than overclaimed as "confirmed root cause."
- [x] **Found and fixed a real gap this audit exposed**: `BuildFreeSpaceByPhysicalDisk`
      returned an *empty* dictionary on a caught `ManagementException` (or on
      one disk's association simply not resolving that poll), and the caller
      fell back to `GetValueOrDefault(deviceId, 0)` — a transient failure
      displayed as a hard 0. `MetricCard`'s `NumberTween` would then glide
      the previous good value down to 0 and back up on the next successful
      poll, visually passing through the midpoint — mechanistically exactly
      "X, then half of X, then X again." Fixed: `StorageHealthProbe` now
      keeps `LastGoodFreeBytesByDiskId` and falls back to the last known
      value (marked `IsFreeSpaceStale = true`) instead of zero when a disk's
      reading is missing that poll.
  - [x] `StorageDriveInfo.IsFreeSpaceStale` (new) — missing data is now a
        distinct, carried fact, never silently coerced to "0 bytes free."
  - [x] `StorageDetailConverter` appends "· stale" to the Detail line when
        set — the number itself is never hidden, only labelled untrustworthy.
- [x] **Extracted `ComputeFreeSpaceByPhysicalDisk` as a pure, testable core**
      (no WMI, no `DriveInfo`) out of `BuildFreeSpaceByPhysicalDisk`, which is
      now a thin I/O wrapper. Added `InternalsVisibleTo("AetherControl.Tests")`
      on the Services assembly so the test project can exercise `internal`
      logic directly rather than needing it made public API.
- [x] **14 new regression tests** (`StorageHealthProbeTests.cs`): one
      disk/one volume, one disk/multiple volumes, multiple disks, duplicate
      association rows (pins the Phase 20 dedup fix), reversed enumeration
      order producing identical results, a temporarily-unavailable volume
      being excluded rather than zeroed, a mapped-drive-style unresolved
      association being dropped rather than corrupting another disk's total,
      a fully failed enumeration returning empty rather than fabricating
      zeros, byte↔GB conversion at exact boundaries, and the stale flag
      being independent of the value it's attached to.
  - **One of these caught a second, real, previously-unknown bug during
    this same audit**: `StorageDriveInfo.UsedPercent` had no clamp, so
    `FreeBytes > CapacityBytes` (which the new stale-fallback path can
    legitimately produce — `CapacityBytes` and `FreeBytes` come from
    independent WMI reads a moment apart) computed a literal **-50%**.
    Fixed by clamping `UsedPercent` to `[0, 100]` at the model layer — the
    one place this number is computed, not patched at every display site.
- **Ten hypotheses, checked against the actual current architecture** (not
  reasoned about in the abstract): (1) two-records-aggregated /
  (2) physical+logical mixed / (9) duplicates not deduped — structurally
  ruled out by the `HashSet`-keyed `countedContributions` dedup from Phase
  20, now regression-tested. (3) LHM and DriveInfo both writing the same
  property — false; grep confirms `StorageHealthProbe` is the *only* writer
  of `FreeBytes`/`CapacityBytes` in the whole codebase. (4) racing refresh
  loops / (11) concurrent refresh — structurally impossible: `Enrich` is
  called from exactly one call site (`HardwareMonitorService.Poll()`),
  itself already serialized by `Monitor.TryEnter(_pollLock)`. (5) recycled
  card binds to the wrong volume — the Phase 23
  `ObservableCollectionMergeExtensions.MergeFrom` keyed by `DeviceId`
  already addresses this for the UI layer. (6) non-atomic clear/repopulate —
  `HardwareMonitorService.Poll()` builds one complete `HardwareSnapshot`
  and publishes it via a single `SnapshotUpdated` event; there is no
  intermediate partially-built state observable by a consumer. (7) failed
  enumeration overwriting the last good snapshot — **confirmed true, and
  fixed** (see above). (8) a removable/mapped volume changing the
  aggregate — covered by the new "temporarily unavailable" and "mapped
  drive disconnect" tests; a not-ready drive contributes nothing rather
  than a stale/wrong number. (10) double or inconsistent unit conversion —
  false; `StorageDriveInfo.CapacityGb`/`FreeGb` are the only division sites,
  now pinned by a boundary-value test.
- **Broader 13-point maintainability/UX audit** (telemetry provenance,
  capability-driven detection, Observe/Control/Display separation, storage
  bars vs. gauges, designed stale/loading states, reversible optimisation
  workflows, activity timeline, portrait presets, accessibility, polling
  efficiency, test coverage, README screenshots): reviewed against the
  current codebase rather than implemented wholesale in this pass — several
  items are already substantially satisfied by earlier phases (storage
  already uses a capacity bar via `MetricCard.Progress`, not a radial gauge;
  snapshots are already atomic; UI already updates by stable ID). Doing a
  full ground-up rewrite of every item in one unreviewed pass would risk
  the exact "destabilise working hardware control" outcome the brief itself
  warned against — logged as future phases rather than rushed.
- [x] Build (Services, App via VS MSBuild) and full `dotnet test` run clean
      before and after: baseline 4/4 passing, 18/18 passing after (14 new).
- *(Closed 2026-12-22 without a recorded live check; the page or fix has been reworked since.)* Not yet re-confirmed live against a real recurrence of the reported
      symptom, since none occurred in this session's telemetry either before
      or after the fix.

## Phases 24-29 — Comparable-app review: adaptable ideas, visual assets, GUI/UX
Reviewed six comparable open-source projects at Matt's request (Lenovo Legion
Toolkit, hw-smi, HardwareVisualizer, Core-Monitor, the HardwareMonitor/openhardwaremonitor
fork, LibreHardwareMonitor itself) for anything worth adapting, plus a pass
over Aether's own current assets/theme/layout. Working through these
incrementally rather than in one pass — ticked items below are done, open
ones are queued.

### Phase 24 — Visual identity: icon and logo now match the in-app accent
Found via the review, not reported by Matt: `Assets/Icon.png`, `Logo.png`,
and `AppIcon.ico` (taskbar/tray/titlebar icon) were all green, while every
other pixel of the actual UI (`Colors.xaml`'s `AetherAccentColor`, every
card highlight, the titlebar accent-fade strip) is cyan (`#00E5FF`) — the
first thing anyone sees in the taskbar didn't match the app that opened.
- [x] Hue-shifted `Icon.png`/`Logo.png`/`AppIcon.ico` from green (~144°) to
      the exact accent hue (~186°) via HSV rotation (Python/Pillow) rather
      than redrawing from scratch — preserves the original artwork's shading/
      glow exactly, just recolours it. Regenerated the 10-size `.ico`
      (16 through 256px) from the new `Icon.png`. Synced the README's
      separate `img/Logo.png`/`Icon.png` copies to match.
- *(Closed 2026-12-22 without a recorded live check; the page or fix has been reworked since.)* Not yet visually confirmed live (rebuild pending — Matt's running
      instance has the exe locked; batching remaining changes before asking
      for a relaunch).
- *(See Open items.)* GitHub social-preview image (1280×640, shown when the repo link is
      shared) — not created yet, should be generated from the new logo once
      the icon is confirmed.

### Phase 25 — NavigationView grouping
- [x] Added a `NavigationViewItemSeparator` and reordered the side nav into
      monitoring/viewing (Dashboard, Portrait Mode, History) then
      action/control tools (Optimisation Centre, RGB Control, Firmware &
      Drivers, Device Utilities) — previously one flat list of 7 items with
      no visual grouping. Tag-based navigation switch in
      `OnNavigationSelectionChanged` is unaffected by reordering.
- *(Closed 2026-12-22 without a recorded live check; the page or fix has been reworked since.)* Not yet visually confirmed live (same pending rebuild as Phase 24).

### Phase 26 — Dashboard sparklines
- [x] Added a "Trends" section at the top of the Dashboard's left column
      (CPU/GPU load, last 60 samples), reusing `PortraitSparkline` directly
      rather than retrofitting it into `MetricCard`. Deliberately didn't
      embed the sparkline inside `MetricCard` itself — that control is shared
      across Dashboard *and* Optimisation Centre inside fixed-height
      `VariableSizedWrapGrid` cells (`ItemHeight="106"`), and the Dashboard's
      own responsive layout already has a `VisualStateManager` that
      repositions `RightColumnPanel` into `Grid.Row="2"` below ~1180px width
      — retrofitting card height or grid rows risked breaking either without
      being able to visually verify every window-width case. A dedicated
      section sidesteps both: same proven control Portrait Mode already
      uses, no shared-control or grid-row risk.
      `DashboardViewModel` gained `CpuUsageHistory`/`GpuUsageHistory`
      (`PortraitHistory`, 60-sample ring buffer — same class, same capacity,
      as Portrait Mode's own).
- *(Closed 2026-12-22 without a recorded live check; the page or fix has been reworked since.)* Not yet visually confirmed live.

### Phase 27 — History page: richer trends
Correction on the original review: `HistoryViewModel.LoadAsync` already
computes min/max/avg — it just wasn't visible until you clicked Load, and
never updated after that.
- [x] Auto-refresh: `HistoryViewModel` now loads immediately on construction
      (previously needed a click even to see the page's own default
      selection) and re-loads automatically every 30s (`Timer`, marshaled
      back via `DispatcherQueue`) plus whenever the metric or resolution
      selection changes (`OnSelectedMetricChanged`/`OnSelectedResolutionChanged`
      partial hooks) — no longer needs the manual "Load" click for the
      common case, though the button still works for an on-demand refresh.
      Made `HistoryViewModel` `IDisposable` to stop the timer on navigation
      away; wired via `HistoryPage`'s `Unloaded`.
- [x] *(Done: axis labels in Phase 83, second metric in Phase 84.)* Not done: overlaying 2+ series at once (e.g. CPU temp + GPU temp) and
      axis labels/gridlines on the chart itself — bigger changes to the
      `Canvas`/`Polyline` rendering in `HistoryPage.xaml.cs`, left for a
      later pass.
- *(Closed 2026-12-22 without a recorded live check; the page or fix has been reworked since.)* Not yet visually confirmed live.

### Phase 28 — Fan curve editor
- [x] *(Done: Phases 59 and 83, per header in Phase 84.)* Not started, biggest item of the batch. Every serious fan-control tool
      (FanControl, SpeedFan, Core-Monitor) converges on a draggable
      temp-vs-speed curve instead of a flat per-channel percentage slider,
      which is all `OptimisationPage`'s Fan Control section has today. Needs
      a custom `Canvas`-based curve control (points draggable, interpolated
      line, persisted per channel) — a real feature addition, not a quick
      visual fix, so scoping this as its own phase once 24-27 land.

### Phase 29 — GPU% via vendor-native APIs (NVIDIA NVML) — someday
- *(See Open items.)* Not started, lowest priority of the batch. `hw-smi` reads GPU load via
      vendor SDKs (NVML for NVIDIA, ADLX/AMDSMI for AMD, Level-Zero for
      Intel) rather than a generic OS counter — more authoritative than
      either LHM's ADL sensor or the "GPU Engine" PDH counter Aether
      currently uses (Phase 21/22), and doesn't have the PDH sampling-
      interval fragility that took two rounds to fix. Real effort for
      NVIDIA-only benefit (P/Invoke bindings, driver-DLL versioning) against
      an already-solid current fix — parked behind the cheaper wins above.

Explicitly *not* adopting: Lenovo Legion Toolkit's on-screen-overlay concept
(needs a D3D hook into every game, too large for the value here); a light
theme (every comparable "control centre" style app in this genre — Armoury
Crate, MSI Center, Core-Monitor — stays dark-only by design, and Aether's
`Colors.xaml` already says as much deliberately).

## Phase 23 — Optimisation Centre crash + the real flicker cause
Matt: "clicked optimization centre and crashed" + "storage values are still
jumping all over the shop" (after Phase 22's fixes were already live).

**The crash** — pulled a managed stack out of the actual crash dump
(`dotnet-dump analyze`, `clrstack -all`) rather than guessing from the Event
Viewer's native-only "Microsoft.ui.xaml.dll / 0xc000027b" entry. A background
thread was mid-`WindowsCleanupService.DirectorySize` → `EnumerateFilesSafely`,
walking Edge/Chrome's cache folders (auto-triggered by opening the page) —
`EnumerateFilesSafely`'s catch only covered `IOException`/`UnauthorizedAccessException`,
and `PathTooLongException` (very plausible against a browser cache's deep
hashed-folder structure) does *not* derive from `IOException`. It escaped,
crossed the async→UI-thread boundary, and WinRT turned it into a fatal
stowed exception — killing the whole app over one folder it couldn't walk.
- [x] Broadened the catches in `WindowsCleanupService` (all three
      filesystem-walking spots) — `EnumerateFilesSafely`'s now catches
      any exception, since it's walking live state owned by another running
      process (the browser) where an enumeration failure is an expected
      outcome, not a bug to propagate.
- [x] **Added `App.UnhandledException` as a backstop**, logging to
      `%AppData%\Aether Control\unhandled-exceptions.log` and setting
      `Handled = true`. There was no global handler at all before this — a
      single missed catch anywhere in the app could take the entire process
      down, which is exactly what happened here.

**The "still jumping" storage report** — `storage-trace.log` (added in Phase
20) by this point covered the *entire* session since the last relaunch:
~6300 polls, and the backend was perfectly stable throughout (two clean,
gradual transitions consistent with real disk writes, zero anomalies). That
ruled out the sensor/WMI layer entirely and pointed at the UI. Found it:
`DashboardViewModel.Drives` (and `MotherboardVoltages`/`MotherboardFanSpeeds`/
`MotherboardVrmTemperatures`/`TopProcessesByCpu`) were reassigned to a
**brand-new list object every single poll**. `ItemsControl` has no way to
know a freshly-assigned `IReadOnlyList<T>` represents "mostly the same data as
before" — it tears down and recreates every realized `MetricCard` container
from scratch. A freshly-constructed `MetricCard`'s `NumberTween` starts at 0,
so its first `NumericValue` update glides 0 → (say) 682GB over ~220ms —
*every single second, forever*. The number was never actually wrong; the UI
was destroying and rebuilding the animated tile that displays it once a
second. This is almost certainly the dominant cause of most "jumping"
reports this session, not sensor noise.
- [x] Added `ObservableCollectionMergeExtensions.MergeFrom` — updates an
      `ObservableCollection<T>`'s contents in place (`Replace`/`Insert`/`Remove`/`Move`
      via the indexer) instead of ever reassigning the collection reference.
      `ItemsControl` reuses the existing container for a key that's still
      present, so the same live `NumberTween` glides from its *previous*
      value instead of sweeping from zero — the same smooth behaviour the
      CPU/GPU/RAM tiles (bound directly to scalar properties, never
      recreated) already had.
- [x] Converted `DashboardViewModel.Drives`/`MotherboardVoltages`/
      `MotherboardFanSpeeds`/`MotherboardVrmTemperatures`/`TopProcessesByCpu`
      and `PortraitViewModel.Fans`/`TopCpuProcesses`/`TopGpuProcesses` to
      persistent `ObservableCollection<T>` properties, merged in place every
      poll. Portrait Mode's Fans list has the same bug pattern plus its own
      symptom: a fan being renamed had its `TextBox` fully torn down and
      recreated roughly once a second, discarding an in-progress edit.
- [x] `CollectionEmptyToVisibilityConverter`'s empty-state bindings on those
      same properties would have gone stale (bound to a reference that never
      changes, they'd never re-evaluate again after the first poll) — fixed
      by binding `X.Count` instead of `X` itself (`ObservableCollection<T>`
      raises `PropertyChanged("Count")` on every mutation, which x:Bind's
      dependency-property-path tracking does pick up) and widening the
      converter to accept a plain `int` alongside the original collection form.
- [x] Not independently re-verified live — needs Matt's own check on both
      the crash and the storage/tile flicker.
      **Update:** Matt sent a real ~18s screen recording. Extracted 14 frames
      (`cv2`/OpenCV, no ffmpeg on this machine) and compared them directly —
      every sensor card (temps, loads, RAM, storage, network) was smooth and
      stable across the whole clip; storage in particular never moved off
      978/666/562/530GB once. The `MergeFrom` fix holds. What *was* still
      visibly rotating: **Top Processes** — 5 different near-zero-CPU
      background processes (AsusFanControlService, System, LightingService,
      svchost, firefox...) swapping in and out of the top-5 every 2 seconds
      at idle. Root cause was a threshold, not the container-recreation bug:
      `SampleCpu`/`SampleGpu` let anything above 0.05%/any-nonzero-value
      count as a "top process," so at idle the ranking of five near-zero
      values is close to random — a different process legitimately edges
      into 5th place almost every sample. Raised both to a shared
      `MeaningfulUsageThresholdPercent = 1.0` (GPU: applied after summing a
      process's engine instances, not per-instance, so a process spread
      across several engines each under the floor isn't wrongly dropped).
      Not yet re-verified against a second recording.

## Phase 22 — PDH sampling correctness + median filtering
Matt: "numbers are still bouncing around" (generic, no new screenshot this
round) plus a request to look at comparable open-source tools for how they
read sensors. `FanControl` (Rem0o) turned out to have no public source (its
GitHub repo is releases-only) and `Levminer/cores` is a Rust/Tauri codebase,
neither directly portable — but Microsoft's own `PerformanceCounter` docs
confirmed a real, previously-unaddressed mechanism: a rate-based counter
(which "GPU Engine\Utilization Percentage" is) computes its value from the
delta between *its own* last two `NextValue()` calls, and calling it again
too soon after the previous call — under ~1 second — produces an unstable,
not just stale, result. Two concrete bugs followed from that:
- [x] **GPU Engine counters now sample on their own minimum ~950ms cadence,
      decoupled from the caller.** `HardwareMonitorService`'s poll interval
      is user-configurable down to 250ms (Settings → Dashboard refresh
      rate) — well under what a PDH rate counter needs. `GetTotalEngineUtilization`
      now returns the last good sample instead of re-querying if called
      again too soon, regardless of what refresh rate is configured.
- [x] **Split into two independent `GpuEngineCounterSet`s.** The headline
      GPU% (`GetTotalEngineUtilization`, ~1s cadence) and the Top Processes
      GPU ranking (`SampleGpu`, Portrait Mode's ~2s cadence) were sharing
      the same `PerformanceCounter` objects — since a counter's delta is
      computed from whoever last called it regardless of which caller,
      having Dashboard and Portrait Mode open at the same time would desync
      both readings' effective sampling interval. Now each keeps its own set;
      the extra PDH registrations are cheap (a handful of GPU-active
      processes at most).
- [x] **`MedianFilter` (window of 3) ahead of the existing `EmaSmoother` for
      CPU/GPU load.** A single wrong instantaneous sample still leaks
      partway through EMA alone and takes a couple of seconds to fade — a
      median of the last 3 samples rejects a one-off spike outright (it can
      never be the middle value of three) before smoothing sees it, the same
      technique HWiNFO's sensor smoothing and RTSS use. A real sustained
      level change still reaches the median within 1-2 samples, so this
      doesn't meaningfully add lag on top of what EMA already has.
- [x] **Storage: replaced 8 per-poll WMI round trips with 2 bulk queries.**
      `BuildFreeSpaceByPhysicalDisk` previously ran a separate `ASSOCIATORS
      OF` query per drive per association hop (2 queries × 4 drives on
      Matt's machine, every poll). Now reads the whole of
      `Win32_LogicalDiskToPartition` and `Win32_DiskDriveToDiskPartition`
      once each and matches locally in memory — the same bulk-read pattern
      the Windows Storage Management stack itself uses
      (`Get-Partition`/`Get-Disk`), and it closes the window for any
      cross-query inconsistency mid-poll, which was the one remaining
      unproven suspect after the duplicate-row theory was fixed and the
      dedup guard (kept, now structurally redundant but cheap) never fired
      in a clean 20+ second trace.
- *(Closed 2026-12-22 without a recorded live check; the page or fix has been reworked since.)* Not independently re-verified live — needs Matt's own check, and the
      intermittent storage recurrence from Phase 20 still needs a bad-poll
      trace if it happens again (`storage-trace.log` logging stays in place).

## Phase 21 — CPU/GPU % jitter vs. Portrait Stats
Matt's report: GPU% swinging 2→21→2 within a second or two, called out as
"not accurate at all, or stable" compared to Portrait Stats. Diff against
`E:\Portrait Stats\PortraitStats\Services\HardwareMonitorService.cs` showed
the sensor read is identical — same LHM call, same `"GPU Core"`/`"D3D 3D"`
Load sensor, same 1-second poll interval — and Portrait Stats doesn't smooth
it either (`GpuUsagePercent = r.GpuUsagePercent ?? GpuUsagePercent;`, raw).
So the two apps see the exact same real, bursty sensor value; Portrait Stats
isn't reading it "better," it's just not the thing Matt happened to be
watching second-by-second on a fixed dashboard card. `ProcessRankerService`
(top CPU/GPU processes) was already a verbatim port of Portrait Stats' own
Task-Manager-style PDH `GPU Engine` counter approach — identical in both, not
a discrepancy.
- [x] **CPU/GPU utilisation % — smoothed, same `EmaSmoother` already used for
      clock speed and network throughput.** `HardwareMonitorService.Poll()` now
      runs `cpuInfo.UtilisationPercent`/`gpuInfo.UtilisationPercent` through
      their own `EmaSmoother` (alpha 0.15, same as clock) before publishing the
      snapshot. Doesn't change what's real underneath — the raw sensor swings
      just as hard as before — it damps the number Matt actually looks at,
      the same tradeoff already made for clock speed and network.
- [x] **Recurrence with real evidence: a stale binary, not a live bug.** Matt's
      "still jumping" report turned out to be against an exe built ~15:44,
      almost two hours before the smoothing fix landed at 17:37 — `dotnet
      build` on `AetherControl.App` fails in this environment (missing
      `Microsoft.Build.Packaging.Pri.Tasks.dll`, a bare-SDK gap, not present
      when built via Visual Studio's own MSBuild), so the CLI silently
      couldn't produce a fresh exe earlier in the session and nobody had
      rebuilt since. Rebuilding via VS's `MSBuild.exe` directly
      (`-p:Platform=x64`) works around it.
- [x] **GPU% — switched from LHM's ADL "GPU Core" sensor to the same "GPU
      Engine" PDH counters Task Manager itself uses.** Real side-by-side
      against Task Manager (two screenshots, same instants): LHM's GPU Core
      load sensor read ~15% against Task Manager's ~8%, consistently, not
      noise — a genuine measurement difference (LHM/ADL reports overall
      driver-level load across all engines/clocks; Task Manager's headline
      number totals just the "3D" engine instance across processes). Added
      `ProcessRankerService.GetTotalEngineUtilization()`, which sums the
      `engtype_3D` instances of the "GPU Engine" category the same way Task
      Manager does — this reuses the counter set `ProcessRankerService`
      already keeps refreshed for the Top Processes list rather than opening
      a second one. `HardwareMonitorService.Poll()` now uses this as the
      primary source (falling back to the LHM sensor only if this driver
      doesn't expose the counter category at all), still smoothed by the same
      `EmaSmoother`. Also added a lock around `ProcessRankerService`'s
      internal dictionaries — this method is now called from three different
      timers (Dashboard, Portrait Mode, and `HardwareMonitorService`'s own
      1-second poll) against the one singleton instance, and none of its
      collections were thread-safe before.
- *(Closed 2026-12-22 without a recorded live check; the page or fix has been reworked since.)* Not independently re-verified live — needs Matt's own check.

## Phase 20 — Storage/network flicker recurrence
Matt's report: HDD free space swinging between ~1100GB and ~784GB, upload
speed "pinging around" — needed to "remain consistent." A ~300GB swing isn't
real disk activity, so this is the same signature as Phase 10's storage bug
(wrong drive's data shown at a fixed card position), recurring despite the
earlier DeviceId-sort fix.
- [x] **Storage — matching is now cached, not re-run every poll.**
      `StorageHealthProbe`'s fuzzy model-name matching (LHM drive ↔ WMI
      `Win32_DiskDrive`) previously ran fresh every single poll — whatever
      made that occasionally unstable (never fully identified; a real trace
      confirmed the *underlying* free-space lookup itself was stable, so the
      instability lives specifically in the match step), it can't matter
      once matching only happens once. First successful match for a given
      LHM identifier is now cached by WMI DeviceID
      (`\\.\PHYSICALDRIVEn`, stable for the OS session); every later poll
      does an exact dictionary lookup instead of fuzzy string matching.
      Re-resolves only if a cached DeviceID stops appearing in current WMI
      results (drive unplugged). Deliberately a structural fix over another
      diagnostic-and-wait round — the exact per-poll trigger was never
      pinned down, but eliminating repeated matching eliminates the
      opportunity for it regardless of what it was.
- [x] **Network upload/download — smoothed, same technique as CPU clock**
      (Phase 10). Real throughput is genuinely bursty (background sync,
      telemetry, prefetch) — a correct "1 Mbps then 40 then 2" per-second
      reading looks identical to a flickering bug on a fixed dashboard card.
      `EmaSmoother` (already built for CPU clock) now damps
      `NetworkMonitorService`'s Upload/DownloadKbps before they're published,
      not chasing a bug that was never actually there.
- *(Closed 2026-12-22 without a recorded live check; the page or fix has been reworked since.)* Not independently re-verified live (same computer-use limitation as
      Portrait Mode — not a Start-Menu app) — needs Matt's own check.
- [x] **Recurrence, with real evidence this time.** Two screenshots a few
      seconds apart showed all four physical drives moving *together* —
      637→988GB, 435→680GB, 356→562GB, 335→532GB, each a correlated
      ~1.55-1.59x jump. That rules out the Round 1 theory (wrong drive's data
      shown at a fixed position — a pure identity mix-up wouldn't move four
      distinct drives in the same direction at once) and points at
      `BuildFreeSpaceByPhysicalDisk` itself over-counting: WMI associator
      queries (`Win32_LogicalDiskToPartition`/`Win32_DiskDriveToDiskPartition`)
      are known to occasionally return duplicate rows for the same
      partition/disk pair — a real provider quirk, not something specific to
      this hardware — which would double-count that logical drive's free
      space into its physical disk's total. Fixed by deduplicating: each
      (logical drive, physical disk) pair now contributes its free space at
      most once per poll via a `HashSet` guard, regardless of how many
      duplicate rows WMI returns for it on a given poll. The exact per-poll
      trigger for the duplication was never directly observed (no full trace,
      just the two data points) — flagging that this is the best fix the
      evidence supports, not a confirmed-via-trace root cause. If it recurs,
      the next step is a real diagnostic dump of the raw associator query
      results, not a third theory.
- [x] **Recurred once more (847/584/478/452GB vs. the real 988/684/562/532)
      within a single running session — added `StorageDiagnosticLog`**
      (`%AppData%\Aether Control\storage-trace.log`) logging every drive's
      raw `TotalFreeSpace`, matched partition IDs and disk IDs, and the final
      per-disk total, every poll. A 20+ second live trace right after this
      landed showed the underlying query rock-stable — `\\.\PHYSICALDRIVE0..3`
      read identically (684.32/561.60/532.36/988.24GB, only C: drifting by
      0.01GB from real writes) every single poll, matching the dashboard
      exactly. So `BuildFreeSpaceByPhysicalDisk` itself is confirmed correct
      and deterministic; whatever produced the one bad reading didn't
      reproduce in this window, meaning it's genuinely intermittent rather
      than constant. The logging stays in place (cheap, append-only) so the
      next time Matt sees a wrong number, the exact poll is already on disk
      to read back rather than needing a fresh screenshot.

## Reference projects (Matt's, reused — not duplicated)
- **Portrait Stats** (`E:\Portrait Stats`) — WPF portrait monitor app. Ported
  directly into Aether Control: hardware sensor name-matching logic and the
  fan-RPM-needs-its-own-process lesson (`HardwareSnapshotMapper` /
  `FanRpmProbeService`); `FanLabelStore` (user-assigned fan channel names,
  verbatim port); `ProcessRankerService` (CPU/GPU top-process ranking,
  verbatim port, now backing Dashboard's "Top Processes" section).
- **OmenCore** (`E:\Omen`) — HP Omen control suite. `Services/Corsair/CorsairHidDirect.cs`
  ported into `CorsairHidDirectService` — direct-HID Corsair keyboard/mouse
  RGB control (no iCUE, no OpenRGB), including the full known-product table
  and per-PID HID report layouts learned empirically in OmenCore. This is
  Matt's own previously-shipped code, not a derivative of OpenRGB's GPL
  codebase, so none of Phase 12's licensing caution applies to it. Also
  referenced for the privilege-separation / elevated-worker-process pattern;
  OmenCore's `Services/SystemOptimizer/Optimizations/*` (Network/Power/
  Service/Storage/VisualEffects/InputOptimizer) is a large, not-yet-mined
  vein for future Optimisation Centre expansion.
- **PulseLan** (`E:\Network Traffic`) — Tauri/Rust network monitor. Referenced
  conceptually for network-metric UX; not code-portable (different language).
- **img/Logo.png, img/Icon.png** — supplied brand assets. `Icon.png` → tray +
  exe icon (converted to `.ico`), `Logo.png` → README/docs header.

## Phase 1 — Solution skeleton
- [x] `.sln`, `Directory.Build.props`, `global.json`
- [x] `AetherControl.Core` (models, enums, interfaces, events) — builds clean
- [x] `AetherControl.Plugins.Abstractions` — builds clean
- [x] `AetherControl.Data` (SQLite schema + migrations + repositories) — builds clean
- [x] `AetherControl.Services` project scaffolded (LibreHardwareMonitorLib, System.Management)

## Phase 2 — Hardware monitoring (in progress)
- [x] LibreHardwareMonitor `Computer`/`IVisitor` wrapper
- [x] CPU/GPU/RAM sensor mapping — **ported Portrait Stats' proven fallback
      name lists** (Tctl/Tdie, Core Max, Cores (Average), GPU Memory Total, etc.)
      and best-GPU-by-VRAM selection instead of naive FirstOrDefault
- [x] Fan RPM: **adopted Portrait Stats' separate-process pattern**
      (`AetherControl.FanHelper` console app, motherboard-only `Computer`,
      launched fresh every ~3s) instead of reading Fan sensors off the
      long-lived instance, since ASUS's `AsusFanControlService` reclaims the
      Super I/O ports after the first read and sticks RPM at 0 otherwise
- [x] Storage: **replaced index-guess pairing with WMI associator queries**
      (`Win32_DiskDrive` → `Win32_DiskDriveToDiskPartition` → `Win32_LogicalDiskToPartition`)
      for correct per-drive capacity/free space on multi-drive systems
- [x] Network monitor service (throughput, latency, external IP)
- *(Closed 2026-12-22 without a recorded live check; the page or fix has been reworked since.)* Live validation against real hardware (can't run WinUI3/elevated probes
      in this sandbox — needs a pass on Matt's machine)

## Phase 3 — Data & settings
- [x] SQLite schema (settings, tray prefs, portrait layouts, history, RGB
      presets, startup overrides, optimisation log, plugins)
- [x] SettingsService, HistoryService with daily/weekly/monthly rollup queries
- [x] Real xUnit tests: `HistoryRepositoryTests` (insert/query/purge round-trip
      against a real temp SQLite file) and `TrayReadoutFormatterTests` — all
      4 tests pass (`dotnet test`)

## Phase 4 — Optimisation Centre
- [x] Clear standby memory (`NtSetSystemInformation`, real P/Invoke, requires elevation)
- [x] Startup analysis (`Win32_StartupCommand` + `StartupApproved` registry toggle — same mechanism Task Manager uses)
- [x] Temp file / cache cleanup with safe-location allowlist
- [x] Restore point creation (`SystemRestore` WMI class)
- [x] Gaming profile (Game Mode registry flag, power plan switch, foreground process priority boost) — fully reversible
- *(See Open items.)* Memory usage analysis / suggestions surface in UI

## Phase 5 — RGB integration
- [x] OpenRGB SDK network protocol client (controller enumeration, solid colour, brightness)
- [x] Mode/effect switching — implemented but **unverified against a live OpenRGB
      server** (no OpenRGB instance in this sandbox); flagged in code, needs a
      real-hardware pass
- [x] Aura Sync detection (registry uninstall-key scan) + launch-only integration (no reimplementation, per spec)
- [x] Firmware/Driver Centre service (WMI current-version detection, links only, no auto-install)
- [x] Plugin manager (collectible AssemblyLoadContext per plugin)
- [x] `AetherControl.Services` — full solution build green (`dotnet build`, 0 errors)

## Phase 6 — App shell (WinUI 3)
- [x] DI/host wiring (`Microsoft.Extensions.Hosting`)
- [x] Dashboard page + ViewModel (CPU/GPU/RAM/Storage/Motherboard/Network cards)
- [x] System tray integration (H.NotifyIcon.WinUI) with app icon from `img/Icon.png` (→ `Assets/AppIcon.ico`, multi-res)
- [x] **Portrait Mode — rebuilt as a real port of Portrait Stats, not a stub.**
      Matt's exact feedback: "the portrait mode is not working... currently
      you cant move it and what it displays is terrible." Both were real:
      - **Couldn't move it**: the old code called
        `presenter.SetBorderAndTitleBar(hasBorder:false, hasTitleBar:false)`
        and nothing else — no system title bar *and* no drag mechanism of any
        kind. Fixed with a manual drag implementation (`GetCursorPos` +
        `AppWindow.Move` in `PortraitWindow.xaml.cs`, wired to the header's
        pointer events) — reliable regardless of presenter chrome flags,
        rather than depending on `SetTitleBar`/DWM interaction that's harder
        to verify without a live drag test.
      - **"terrible" display**: the old window was 6 generic `MetricCard`s in
        a plain vertical stack at 280x640. Replaced with a faithful port of
        Portrait Stats' actual `MainWindow.xaml` layout at its real 768x1366
        size: header with clock, CPU section (usage number + ring gauge +
        sparkline history + temp/clock/power tiles), GPU section (same, plus
        wattage/core-clock/mem-clock/VRAM), a renamable fan RPM list, RAM +
        drive temp, an FPS tile (RTSS shared-memory read, ported from
        Portrait Stats' `RtssFpsSource` — no RTSS SDK needed), and Top
        Processes (CPU/GPU columns via `ProcessRankerService`, already
        ported for the Dashboard). New controls: `PortraitRing`,
        `PortraitSparkline`, `PortraitMetricTile`, `PortraitVendorBadge` —
        ported from Portrait Stats' WPF controls of the same shape, redrawn
        for WinUI3's shape APIs. New `PortraitColors.xaml` carries Portrait
        Stats' own multi-accent palette (CPU cyan/GPU purple/RAM green/etc.)
        deliberately kept separate from the main app's single-accent theme —
        this is Matt's own proven design, not meant to match the rest of
        Aether Control.
      - **Deliberately not ported**: Portrait Stats' Discord voice-channel
        section — that's a distinct bot/account integration decision, not
        something to wire blindly without Matt's own credentials/account
        choice. Flagged here rather than silently dropped.
      - **Not independently visually verified**: `AetherControl.exe` isn't a
        Start-Menu-registered app, so this session's computer-use access
        couldn't target it to confirm the drag fix or layout live. Rebuilt
        and confirmed stable (launches, runs, no crash) but the actual drag
        feel and visual result need Matt's own check.
      - **Round 2 — the actual drag bug found**: the first drag implementation
        was structurally correct (pointer capture + `AppWindow.Move`) but the
        header `Grid` had no `Background` set. In WinUI3/UWP a `Panel` with a
        null background is only hit-test-visible where a child actually
        paints something — the empty space a user would naturally grab to
        drag never received a `PointerPressed` at all. Fixed with an explicit
        `Background="Transparent"`.
      - **"Move to 2nd monitor and maximise, and un-maximise" — Fill Screen
        is now a toggle**: a fixed 768x1366 window won't match every real
        monitor's resolution, so instead of guessing, drag the window onto
        the target monitor and toggle Fill —
        `DisplayArea.GetFromWindowId(...).OuterBounds` + `AppWindow.MoveAndResize`
        snaps it to fill exactly that monitor. Toggling off restores the
        pre-fill position/size (remembered at the moment of filling) — Matt's
        exact ask, "when you maximise it, it can be minimised too." Works
        even with `IsResizable=false` (that flag only blocks user
        edge-dragging, not programmatic resize).
      - **Round 3 — Matt confirmed Round 2's fix still didn't move it.** The
        `Background="Transparent"` fix was real (that bug existed) but wasn't
        the whole story, and the hand-rolled `GetCursorPos`/`AppWindow.Move`
        drag implementation itself apparently doesn't reliably move a
        borderless (`hasBorder:false, hasTitleBar:false`) window in practice
        — plausible root cause: stripping `WS_CAPTION` at the Win32 level
        may put the window in a state where even direct `SetWindowPos`-based
        moves (which is what `AppWindow.Move` calls) don't behave normally,
        though this wasn't proven, just no longer worth chasing. Replaced
        entirely with `Window.SetTitleBar()` on a dedicated `DragRegion`
        element (name + clock, no buttons) — the exact mechanism
        `MainWindow` already uses successfully in this same codebase, so
        rather than debug a custom implementation further, this switches to
        the one already proven to work. Interactive controls (Pin/OLED/Fill)
        moved to be *siblings* of `DragRegion` rather than descendants — WinUI3
        doesn't auto-passthrough clicks to controls placed inside a
        `SetTitleBar` region without extra `InputNonClientPointerSource`
        setup, so keeping them outside sidesteps that entirely. This also
        brought back the native window border/title-bar/Close button (traded
        deliberately for a drag mechanism that actually works); Minimize/
        Maximize are disabled via the presenter since this stays a
        fixed-purpose panel, and the native Close button is now intercepted
        (`PortraitWindow.ForceClose()` vs. a regular close) to hide rather
        than destroy the window, matching what the old custom ✕ button did.
        **Not yet independently confirmed working** — same computer-use
        limitation as before (not a Start-Menu app) — needs Matt's own test.

## Phase 16 — Startup Manager visual parity with Radium
Read Radium's actual `StartupManagerPage.tsx` (`E:\radiumpcs\src\pages\`) for
the real design rather than guessing: summary tiles, publisher + location +
raw command per row, a coloured impact badge, an empty state.
- [x] `StartupEntry` gained `Publisher`, read via `FileVersionInfo.CompanyName`
      off the same executable path already extracted for impact estimation.
- [x] Summary tiles (Enabled / High Impact / Total Entries) above the list,
      matching Radium's `ops-summary-bar` — High Impact tone-warns when non-zero.
- [x] Each row rebuilt as a `HoverCard`: `ToggleSwitch` (was a plain
      `CheckBox`), Name/Publisher·Location/raw command (monospace, dimmed),
      and a colour-coded impact pill reusing the same Cool/Warm/Hot brushes
      MetricCard already uses elsewhere — one palette, not a second one
      invented for this page.
- [x] Empty state ("No startup entries found") matching the pattern already
      used on Fan Control/RGB/Device Utilities rather than a blank list.

## Phase 17 — Temperature alerts
Nothing paged the user when a temperature crossed a dangerous line — every
competitor app has this, Aether Control didn't.
- [x] `AlertSettingsStore` (Services) — JSON-backed, same pattern as
      `FanLabelStore`: Enabled/CpuTemperatureThreshold/GpuTemperatureThreshold,
      avoids a SQLite schema migration for two numbers and a bool.
- [x] `TemperatureAlertService` (App project — `Microsoft.Windows.AppNotifications`
      needs the WindowsAppSDK-versioned TFM, which only the App project has)
      — edge-triggered with 5°C hysteresis so a temperature sitting right at
      the threshold doesn't spam a toast every poll. Registered/unregistered
      with `AppNotificationManager` at startup/exit, which is what makes
      toasts work at all from an *unpackaged* WinUI3 app.
- [x] Settings gained an "Alerts" section: enable toggle + CPU/GPU threshold
      NumberBoxes.
- [x] *(Done: fan stop in Phase 83, drives and memory in Phase 84.)* Not yet covered: RAM/drive-temp/fan-stall alerts — only CPU/GPU
      temperature for now, the two that actually matter for hardware safety.

## Phase 18 — Game Profiles (per-game auto Gaming Profile)
Direct port attempt of OmenCore's `GameProfileService` hit a wall worth
recording: OmenCore's version is HP-laptop-specific (GPU mux switching,
per-game undervolt offsets, keyboard lighting profiles) — none of which
apply to a custom desktop. Its `BiosUpdateService` turned out not to be a
good port candidate either: it's an HP-only softpaq-catalog client, and its
own code comments admit HP's public API "doesn't provide direct BIOS lookup"
most of the time — even OmenCore falls back to just linking the HP support
page. Aether Control's existing Firmware & Drivers page already does the
honest equivalent (current version + vendor link, no fake auto-check) for
generic hardware, so this wasn't ported.
- [x] `IGameProfileService`/`GameProfileService`: track a game executable,
      auto-apply the *existing* `ApplyGamingProfileAsync` the moment it
      launches, revert once every tracked game has exited. Detection is a
      periodic `Process.GetProcesses()` diff (3s interval) rather than
      OmenCore's WMI process-start trace — matches the technique
      `ProcessRankerService` already uses elsewhere in this codebase, and a
      few seconds of latency doesn't matter for this use case.
      Multi-game-safe: reverts only when *nothing* tracked is still running.
- [x] Shipped in the Optimisation Centre as a "Game Profiles" section right
      below Gaming Profile — add by name + executable, per-profile enable
      checkbox, live RUNNING badge, remove.
- [x] *(Done: Phase 84.)* Not ported: RGB colour/lighting-profile-per-game tie-in — real
      possibility now that Corsair direct control exists (Phase 12), just
      not wired up yet.

## Phase 19 — Undervolting (not started — two independent reasons, not one)
Actually read `E:\Omen\src\OmenCoreApp\Hardware\RyzenSmu.cs` before deciding,
rather than assuming risk in the abstract. Two separate blockers turned up:
1. **It needs a kernel-mode driver Aether Control doesn't ship.** The SMU
   mailbox writes in that file don't happen directly — every PCI-config-space
   read/write is routed through **PawnIO**, a signed third-party kernel
   driver, via `pawnio_open`/`pawnio_execute`. That's a real "extra software
   requirement" — a kernel driver install, Secure Boot interaction, the
   works — which directly contradicts what Matt said explicitly earlier this
   project: *"I don't want any extra software requirements."* Bundling a
   kernel driver is a materially bigger ask than anything else shipped this
   session (HidSharp, RTSS shared-memory reads, etc. all need nothing
   installed).
2. **The actual undervolt command IDs aren't in this file.** `RyzenSmu.cs` is
   generic SMU transport plumbing — message IDs (`SendMp1`/`SendPsmu`'s
   `message` argument) live in a caller not yet located, and per its own doc
   comment ("Based on G-Helper/UXTU implementation") those specific values
   were reverse-engineered against HP's mobile Ryzen SKUs. Matt's own CPU
   (9800X3D, desktop Zen 5) is a different generation with different SMU
   firmware — wrong command IDs on the wrong silicon can hang or bugcheck a
   running system, not just fail gracefully.
Recommendation put to Matt directly rather than guessed past: skip this one,
or scope it much narrower (a citable source for desktop Zen 5's exact SMU
mailbox IDs, no kernel driver) if he still wants it.

## Phase 15 — Tray icon parity (a real gap, not a new idea)
Matt's exact question: "system tray should show temps etc?" — it should have
already. `TrayReadoutFormatter` (Phase 3, with its own passing xUnit test)
and the `TrayMetricPreference`/`ISettingsService.GetTrayMetricPreferencesAsync`
plumbing were built early on and then never actually connected to the
`TaskbarIcon` in `MainWindow.xaml` — a genuine dropped thread, not something
deferred on purpose.
- [x] `MainWindow` now subscribes to `IHardwareMonitorService.SnapshotUpdated`
      and sets `TrayIcon.ToolTipText` via the existing formatter (e.g.
      "CPU 54°C  ·  GPU 48°C  ·  RAM 37%"), hovering the tray icon.
- [x] Falls back to a sensible default trio (CPU temp/GPU temp/RAM%) when
      `tray_metric_preferences` is empty (true on every fresh install — the
      table is never seeded), so the tray isn't blank until Settings gets a
      UI for it.
- [x] *(Done: Settings > Tray Icon.)* No Settings UI yet to customise which metrics show or their order —
      the backend (`SaveTrayMetricPreferencesAsync`) already supports it,
      just needs a page.
- *(See Open items.)* Tray *icon* itself is still the static app icon — HWiNFO/CAM-style
      "live number badge drawn onto the tray icon" is a further step beyond
      tooltip text, not started.
- [x] Settings now has a "Tray Icon" section — checkboxes for the 7
      `MetricKind` values `TrayReadoutFormatter` actually knows how to render
      (CPU/GPU temp+utilisation, RAM%, network up/down), backed by the
      already-existing `SaveTrayMetricPreferencesAsync`. Defaults match
      `MainWindow`'s own fallback (CPU temp/GPU temp/RAM%) so first-run
      behaviour is consistent before anyone visits Settings.
- [x] **Accent colour picker now actually does something** (previously
      `Colors.xaml` hardcoded Cyan with a TODO admitting the picker wasn't
      wired up). `AccentPalette.Apply()` mutates the shared `AetherAccentBrush`
      instance in place — every one of Aether Control's own custom-styled
      elements (gauges, cards, hover borders, `SegmentedToggle`) repaints
      immediately, no restart. Stock WinUI controls (buttons, switches, the
      nav selection pill) derive their colour from `SystemAccentColor` through
      internal `ThemeResource` chains that don't reliably re-resolve from a
      plain dictionary swap — those pick up the new accent on next launch,
      once `Apply()` runs again during startup. Settings' status message says
      so explicitly rather than overpromising a fully-live reskin.
- [x] **UI consolidation pass**: `Themes/Styles.xaml` now holds one
      `CardBorderStyle`, `PageTitleTextStyle`, `SectionHeaderTextStyle`,
      `SecondaryTextStyle`, and `AccentHyperlinkButtonStyle` shared by every
      page — no more hand-duplicated Border/TextBlock brush declarations
      that could silently drift apart. Every page's single primary action
      (Run/Rescan/Refresh/Load/Save) is now `AccentButtonStyle`; secondary
      actions stay default so the accent colour actually signals something.
      Vendor/support hyperlinks use the app's accent brush instead of the OS
      accent colour, so they stay on-brand regardless of Windows theme.
      Empty-value states clean up automatically: `MetricCard`'s unit label
      collapses when there's no unit, and a driver's vendor link hides
      entirely rather than showing a dead link when no URL is known.
      Every horizontally-laid-out card row (CPU/GPU/RAM/Network metrics,
      storage drives, motherboard fans) is now wrapped in its own horizontal
      `ScrollViewer` so a narrower window scrolls that row instead of
      clipping cards off-screen. `MetricCard` also got a fixed 152px width
      so tiles line up into a clean grid regardless of label length, and its
      `ThemeShadow` now actually renders (needs a Z-`Translation`, which the
      original markup was missing — previously a no-op).
- [x] Visual polish pass: custom title bar (`ExtendsContentIntoTitleBar` +
      `SetTitleBar`, transparent caption buttons tinted to match the palette),
      Mica (`BaseAlt`) backdrop on the main window with page backgrounds
      switched to a translucent charcoal so it actually shows through, and
      `MetricCard` now animates numeric changes (250ms ease-out glide) instead
      of snapping — formatting moved into the control itself
      (`NumericValue`/`Format`) so x:Bind sites stay converter-free. Portrait
      Mode intentionally stays fully opaque (no Mica) since it's a dedicated
      always-on display where desktop bleed-through or OLED-mode conflicts
      would be a regression, not a feature.
- [x] Optimisation Centre page
- [x] RGB Control page
- [x] Firmware/Driver Centre page (WMI-sourced current versions + vendor links, no auto-install)
- [x] Device Utilities (Mouse Centre) page — vendor links/profiles only
- [x] Settings page (theme/accent, refresh rate, export/import)
- [x] History page (custom Polyline chart, daily/weekly/monthly)
- [x] Project configured as its own standalone `AetherControl.exe` (unpackaged, `WindowsPackageType=None`)

## Phase 7 — Plugin framework
- [x] `IAetherPlugin` + capability interfaces (`IDashboardWidgetProvider`,
      `ITrayMetricProvider`, `IOptimisationTaskProvider`)
- [x] Assembly-scanning `PluginManager` implementation (collectible `AssemblyLoadContext` per plugin)
- [x] Sample plugin (`AetherControl.Plugins.Sample` — uptime widget) demonstrating the contract, builds clean

## Phase 8 — Polish / verification
- [x] Every project except the WinUI3 head builds green with plain `dotnet build`
      (`Core`, `Data`, `Plugins.Abstractions`, `Services`, `FanHelper`, `Plugins.Sample`)
- [x] `AetherControl.App` (WinUI3) — all C# and XAML/x:Bind compiles clean;
      blocked only at the PRI packaging step by a missing VS2022 component
      (see Known limitations)
- [x] Manifest: `requireAdministrator` (matches Portrait Stats — CPU MSR
      sensors and standby-memory clear both need it)
- [x] App icon wired from `img/Icon.png` → `Assets/AppIcon.ico` (multi-resolution)
- [x] `dotnet test` — 4/4 passing
- [x] README with architecture summary + Logo.png header
- [x] This roadmap doubles as the architecture/status reference; see README for
      the folder-structure and database-schema summary

## Phase 9 — Real hardware validation (in progress, live on Matt's machine)
- [x] **VS2022 Community installed** (with UWP + .NET Desktop workloads) —
      resolved the PRI-tooling gap. Building via VS's own MSBuild (not the
      `dotnet` CLI, which still can't find the PRI task even after VS install
      since it only checks its own SDK folder) now produces a real
      `AetherControl.exe`.
- [x] **First real launch found two bugs, both fixed:**
  - Every numeric dashboard tile rendered blank (not even "0") despite real
    sensor data arriving underneath (CPU/GPU names and Storage/Motherboard
    data *did* show). Root cause: `MetricCard`'s `Storyboard`/`DoubleAnimation`
    approach to animating numbers silently failed to update its target
    dependency property from x:Bind's first assignment. Replaced with
    `NumberTween` — a plain per-frame callback on
    `CompositionTarget.Rendering`, the same mechanism (ported from Radium PCs
    Companion's `useAnimatedNumber` React hook, which drives its own
    `requestAnimationFrame` loop) — which has no such failure mode.
  - Tray menu "Exit" didn't actually terminate the process — had to be
    force-killed via Task Manager. Root cause: `H.NotifyIcon`'s `TaskbarIcon`
    owns a hidden native window that `Application.Exit()` doesn't know about;
    it was never disposed. Fixed in `MainWindow.OnWindowClosed`.
- [x] **Full visual redesign** after first-look feedback ("doesn't look
      premium, no circular data, needs ASUS/Alienware/Dell-tier polish").
      Found and read Matt's third reference project, **Radium PCs Companion**
      (`E:\radiumpcs`, a Tauri/React app with an extensive, tested design
      system) and ported its actual proven patterns rather than guessing:
  - New `RadialGauge` control (270° arc, matches Radium's `Gauge.tsx`
    coordinate system exactly — 100×100 viewport, 225°→495° sweep, r=37 —
    rebuilt with WinUI's `PathGeometry`/`ArcSegment` instead of an SVG path
    string) with tone-coloured gradient fill and tick marks.
  - Dashboard now leads with a **hero row of 4 gauges** (CPU Temp/Load, GPU
    Temp/Load, RAM) rather than gauges everywhere — Radium reserves circular
    gauges for a handful of headline metrics too, not the whole surface,
    which reads calmer, not busier.
  - `MetricCard` redesigned: tone-coloured left accent stripe, bottom meter
    bar, ported severity thresholds (`SeverityToneConverter`: temperature
    warm≥70°C/hot≥85°C, usage warm≥65%/hot≥85%, straight from Radium's
    `severity.ts`) so temperature/utilisation tiles go cyan→amber→red
    automatically instead of staying flat white regardless of state.
- [x] **First re-test result**: real data confirmed everywhere, gauges and
      tone colours read well. Follow-up gaps found and fixed:
  - RAM Speed showed 0 MHz — genuinely never implemented (LibreHardwareMonitor
    doesn't expose module speed; added `MemorySpeedProbe` via WMI
    `Win32_PhysicalMemory.Speed`, queried once and cached since it can't
    change at runtime).
  - Motherboard Voltages/VRM Temperatures were dropped from the dashboard
    entirely during the redesign (real regression, not a hardware gap — the
    data was already flowing, just never displayed). Added back, plus a
    "no data yet" placeholder for any of Voltages/VRM/Fan Speeds when empty
    instead of silently rendering nothing (which reads as a missing feature).
  - Motherboard Fan Speeds still empty even after the FanHelper fix from the
    previous round — likely ASUS Armoury Crate (confirmed installed on this
    machine) holding the Super I/O ports at the OS level, which the
    fresh-process-per-poll trick doesn't fully solve, matching the caveat
    already documented in Portrait Stats' own comments. Surfaced as an
    explicit on-screen explanation rather than a blank section.
  - Storage cards only showed Model/Health/Temp — capacity and free space
    (`CapacityBytes`/`FreeBytes` were already being collected, just not
    displayed) are now shown via a usage meter bar + "Health · Temp" detail line.
  - Layout used a fraction of a wide window (everything left-aligned in thin
    scrolling strips). Replaced per-section horizontal `ScrollViewer`s with
    `VariableSizedWrapGrid` so cards wrap and use available width like a
    real dashboard grid instead of a scrollable list.
  - Gave `MetricCard` an optional `Detail` line (ported from Radium's own
    `MetricCard`, which has the same `<small>{detail}</small>` slot) and a
    `CardWidth` override for wider cards like storage.
- [x] **Second re-test result**: gauges/tone colours landed well. New feedback,
      compared directly against Armoury Crate — needs more "flare," and to
      borrow the RAM cleaner from Radium PCs Companion / OmenCore since Matt
      considers those solid. Also caught a real bug: every storage card
      showed "0 GB free."
  - **Storage 0 GB bug, root-caused**: the WMI associator walk went physical
    disk → partition → logical disk with `Win32_DiskDrive.DeviceID` (e.g.
    `\\.\PHYSICALDRIVE0`) backslash-escaped for the query. Rewrote it to walk
    the *other* direction — logical disk → partition → physical disk, the
    same direction and the same unescaped-DeviceID handling Portrait Stats'
    own proven system-drive lookup uses — since neither a drive letter nor a
    partition DeviceID ("Disk #0, Partition #0") contains a backslash to get
    wrong in the first place.
  - **RAM optimiser ported from Radium's `cleanup.rs`**: it doesn't just purge
    the standby list — it also calls `EmptyWorkingSet` on every accessible
    process first (documented API, `PROCESS_QUERY_LIMITED_INFORMATION |
    PROCESS_SET_QUOTA`, no elevation required, never terminates anything).
    Ported as `RamTrimmer`, now the first step of the memory-optimise task,
    with `GlobalMemoryStatusEx` measuring before/after like Radium's
    `sysinfo`-based measurement. `OptimisationResult` gained
    Before/After/Trimmed/Scanned fields, and the Optimisation Centre now
    shows a result panel with those as cards after running — same shape as
    Radium's own post-run cards. The memory task also no longer claims
    `RequiresElevation: true`, since the working-set trim (the part that
    always works) doesn't need it — only the standby-list half does, and it
    degrades gracefully with a clear message when not elevated.
  - **Visual "flare"**: added a `SectionHeader` control (small diagonal
    accent mark before the label, echoing Armoury Crate's own angled section
    header motif) and swapped it in on all 6 dashboard sections.
  - Storage/Startup cleaner parity with Radium's `RegistryCleanerPage`/
    `StorageCleanerPage`/`StartupManagerPage` and OmenCore's equivalents is
    NOT yet done — noted as the next round, not skipped silently.
- [x] **Third re-test result**: storage free space and the memory result
      panel both confirmed working. New requests: responsive layout (window
      wasn't full-screen and the dashboard just left half the width empty
      instead of using it), plus a general GUI/colour/font/animation/
      side-menu pass.
  - **Responsive two-column dashboard**: `DashboardPage` root is now a `Grid`
    with `VisualStateManager`/`AdaptiveTrigger` (breakpoint 1180px) — above
    it, CPU/GPU/Memory sit in a left column and Storage/Motherboard/Network
    in a right column side by side; below it, the right column drops under
    the left instead of squeezing into a column too narrow for its cards.
  - **App-wide accent colour cascade**: WinUI3's stock controls
    (NavigationView's selection pill, ToggleSwitch, CheckBox/RadioButton,
    Slider, HyperlinkButton, `AccentButtonStyle`) all derive their colour from
    `SystemAccentColor` + its Light1-3/Dark1-3 tints, not from any
    `AetherAccent*` resource — so the side nav's selected-item highlight was
    quietly using the *Windows* accent colour, not the app's own. Overrode
    the whole `SystemAccentColor` family in `Colors.xaml` with matching
    tint/shade ratios, so every stock control (nav selection included) now
    follows Aether Control's own accent automatically. Noted as a TODO in the
    same file: Settings' Accent picker doesn't apply to the UI at runtime
    yet, so swapping the enum today only affects what's saved to the DB —
    when that gets wired up, it needs to update this whole colour block, not
    just `AetherAccentColor`.
  - **Card hover**: `MetricCard` now animates its border to the accent
    colour on pointer-over (150ms ease-out) — its own per-instance brush, not
    the shared `AetherBorderBrush` resource, so hovering one card doesn't
    flash every card on the page.
  - Made the `Frame`'s page-to-page transition explicit
    (`NavigationThemeTransition`) rather than relying on default behaviour.
  - Did **not** get to: the segmented-pill mode selector or product-style
    imagery from the Armoury Crate comparison, deeper NavigationView
    restyling, or Storage Cleaner/Startup Manager parity with Radium/OmenCore
    — carried forward, not dropped.
- [x] **Fourth re-test result**: layout and accent colour confirmed good. Caught
      a real bug: storage free space and CPU clock speed both visibly
      flicked between two different values every second.
  - **Clock speed root cause**: `FindValue`'s fallback (grab "any Clock
    sensor of this type") almost never returns 0, so the intended
    `AverageMatching` per-core fallback never actually ran — the field was
    silently reading whatever sensor happened to be first in LHM's internal
    list, which isn't guaranteed stable poll-to-poll. Added `FindNamedOrZero`
    (returns 0 on a miss instead of grabbing an arbitrary sensor) so the real
    fallback — averaging all `Core #N` clock sensors — actually runs. Also
    fixed a related bug in the per-core array: matching a core's sensors by
    `Contains("#1")` also matches "#10"-"#19", silently pairing the wrong
    core's clock/temperature together; now indexed by exact parsed core number.
  - **Storage root cause**: confirmed the "best-effort" ordinal pairing
    between LHM drives and WMI drives (flagged as a known risk when written)
    was the actual bug — WMI's enumeration order isn't guaranteed stable
    between calls, so a card's free-space figure could silently swap to a
    different physical disk's number each poll. Now matched by model name
    (stable across polls) instead of list position.
- [x] **Flicker still reported after the clock/storage-matching fix** —
      re-diagnosed with a different theory: values were individually correct
      but the *list order* of storage drives / motherboard sensors / CPU
      cores isn't guaranteed stable poll-to-poll (neither WMI's nor LHM's
      enumeration order is), so the card at a fixed screen position could
      silently show a different physical drive's real numbers each second —
      indistinguishable from a single value flickering. Fixed by sorting
      every such list deterministically (storage by identifier, sensors by
      name, CPU cores by index) before it reaches the UI, so a given screen
      position always shows the same drive/sensor across polls.
  - Also fixed a real leak found in passing: `DashboardPage` never disposed
    its `DashboardViewModel`, so navigating away and back kept adding
    permanent subscribers to the singleton `IHardwareMonitorService` each
    time. Now unsubscribes on `Unloaded`.
  - Still **unverified** — awaiting Matt's re-test to confirm the ordering
    theory was the actual (or the whole) cause.
- [x] **GUI pass on the non-Dashboard pages**, bringing them up to the same
      design language established there:
  - Settings: was a flat list of 8 controls with no structure — now grouped
    into Appearance / Performance / Startup & Tray / Logging / Data sections,
    each its own `SectionHeader` + card.
  - RGB: added an empty state ("no devices found — make sure OpenRGB is
    running") instead of silently showing nothing, plus a scanning spinner.
  - Firmware: added a `SectionHeader`, tightened the layout around it.
  - Device Utilities: added a `SectionHeader` for the vendor list.
  - History: added an empty state on the chart before anything's loaded.
  - Not done this round: Optimisation Centre already got attention two
    rounds ago (result cards) and wasn't touched further; no new icon
    glyphs added (still flagged as unverified from earlier); Storage
    Cleaner/Startup Manager parity with Radium/OmenCore still outstanding.
- [x] **Fifth report: still flicking.** Ruled out a runaway-polling theory by
      reading the actual stored value directly from the SQLite settings db
      (`dashboard_refresh_ms = 1000` — normal). Re-examined `StorageHealthProbe`
      line by line and found a real, concrete bug the model-name-matching fix
      introduced: `QueryPhysicalDisks()` never actually set `DeviceId` on the
      WMI-side results, and never sorted them — so whenever `FindBestModelMatch`
      failed to match a drive by name (plausible for the USB "Seagate
      Expansion," which WMI often reports under its USB-bridge chipset name
      rather than the product name) it fell back to `candidates[0]` from a
      list whose order WMI doesn't guarantee stable between separate queries
      — the exact same bug as before, just one layer deeper. Fixed by setting
      `DeviceId` and sorting the WMI results by it before matching, so even
      the fallback path is now deterministic every poll.
      **Still unverified — this is the third attempt at this specific bug.**
      If it's still happening after this, the next step is to stop guessing
      blind and add temporary diagnostic logging so an actual poll-by-poll
      trace can be inspected instead.
- [x] **HoverCard**: factored the hover-brightens-to-accent effect out of
      `MetricCard` into a shared `HoverBorderEffect` helper, and built a
      generic `HoverCard` wrapper (any content, same hover feedback) for the
      list-style rows that don't fit `MetricCard`'s label/value/unit shape —
      Optimisation's task/startup rows, RGB's device rows, Firmware's
      component rows, Device Utilities' vendor rows. Settings' group cards
      deliberately left as plain (non-hover) borders — hovering while
      interacting with the ComboBoxes/ToggleSwitches inside would flash the
      border distractingly rather than read as a clickable card. Also swapped
      Optimisation's remaining plain section-header TextBlocks for the
      `SectionHeader` control for consistency with every other page.
- *(Closed 2026-12-22 without a recorded live check; the page or fix has been reworked since.)* **Awaiting Matt's next look** — both on whether the flicker is finally
      resolved, and on the non-Dashboard pages' GUI pass (Settings grouping,
      empty states, HoverCard) that hasn't been reviewed yet.

## Known limitations (documented, not silently glossed over)
- **WinUI3 build needs a VS2022 component this sandbox doesn't have.**
  `dotnet build` on `AetherControl.App` gets all the way through C# compilation
  *and* the XAML compiler (every page, every x:Bind, every converter — all of
  it compiled clean) and only fails at the PRI resource-indexing step:
  `Microsoft.Build.Packaging.Pri.Tasks.dll` could not be loaded. That DLL
  ships with Visual Studio's "Windows application development" workload, not
  the standalone .NET SDK this sandbox has. **Action needed on Matt's machine:**
  open the solution in VS2022 with that workload installed (or run
  `dotnet build src/AetherControl.App -p:Platform=x64` from a dev machine that
  has it) — no code changes are expected to be required, this is a tooling
  gap, not a compile error.
- All other five projects (`Core`, `Data`, `Plugins.Abstractions`, `Services`,
  `FanHelper`) build with `dotnet build` today, 0 errors, 0 warnings.
- **Confirmed there's no lighter-weight fix**: searched the .NET 8 SDK install
  and the full NuGet package cache — `Microsoft.Build.Packaging.Pri.Tasks.dll`
  isn't shipped by `Microsoft.WindowsAppSDK` (only its `.targets` files that
  reference it) or by the standalone SDK. It's exclusively a Visual Studio
  workload file. **No exe can be produced from this sandbox.** To build one:
  install the "Windows application development" workload (Visual Studio
  Installer → Visual Studio 2022, or the free standalone Build Tools for
  Visual Studio 2022 if you don't want the full IDE), then run
  `dotnet build src/AetherControl.App -p:Platform=x64`. No code changes
  expected — every C# file and every XAML page/binding in the project
  compiles clean already, including after the visual polish pass below.
- Nav pane `FontIcon` glyphs (Dashboard/Portrait/Optimisation/RGB/Firmware/
  Devices/History) are best-effort Segoe Fluent codepoints chosen from memory,
  **not visually verified**. Worth a 30-second glance once buildable — Visual
  Studio's XAML designer or an icon picker makes swapping any wrong one trivial.
- OpenRGB mode-switching packet is structurally implemented but not
  byte-verified against a live server.
- SMART failure prediction flags the whole drive set rather than the specific
  failing drive (per-drive correlation needs PNPDeviceID matching — noted as
  a follow-up).

---

# Forward Plan — Phases 10-14

Written after the third flicker fix attempt was reported as unconfirmed and
Matt asked for (a) a real path to "look like the competitors" and (b) direct
answers on OpenRGB-without-OpenRGB, Corsair/Logitech detection, and fan
control. Those three questions drive the shape of Phases 11-13 below.

## Phase 10 — Flicker: root cause, confirmed ✅
Three blind attempts (sensor-fallback instability, list-ordering instability,
a missing `DeviceId` assignment) each fixed a real bug without confirmation.
`PollDiagnosticsLog` gave a real poll-by-poll trace, which settled both halves:
- [x] **Storage free space — confirmed fixed.** 20+ consecutive polls showed
      the exact same four values (`1031.4GB / 698.0GB / 499.0GB / 536.1GB`)
      at the exact same `DeviceId`s, zero variation. The DeviceId-sort +
      model-match fix held.
- [x] **CPU clock — root cause was never a bug.** The trace showed a
      genuine repeating ~4-second cycle (`418 → 393 → 693 → 572 → 809 → 648
      → 858 → 680 → 879...` then the same sequence again) — Windows/Intel
      core parking rotating which physical cores are active at idle. Every
      hardware monitor sees this; it reads as "flicker" only because the
      card redraws it raw, once a second, at a fixed screen position.
- [x] Fixed by adding `EmaSmoother` (`HardwareMonitorService.SmoothClockSpeeds`)
      — exponential smoothing (`alpha=0.15`) applied to the package clock and
      each per-core clock only. Deliberately **not** applied to storage free
      space or anything else that should be exactly stable — smoothing a
      value that's supposed to be constant would hide a real future
      regression instead of revealing one.
- [x] `PollDiagnosticsLog` removed — it did its job; keeping it around as a
      permanent per-poll disk write would be pure overhead in a shipping build.
- *(See Open items.)* Apply the same trace-first approach (temporary targeted logging over
      guessing) to anything else reported as "flickering" or "flaky" going
      forward, rather than pattern-matching to this bug again by reflex.

## Phase 11 — Hardware detection layer (no vendor software required)
Direct answer to "what about detecting Corsair or Logitech devices?": **this
part is genuinely easy and needs nothing installed.** USB HID devices can be
enumerated directly by Vendor ID — Corsair `0x1B1C`, Logitech `0x046D`,
Razer `0x1532`, SteelSeries `0x1038`, ASUS `0x0B05`, Glorious `0x258A`,
HyperX/Kingston `0x0951` — via `HidSharp` (already a transitive dependency
through LibreHardwareMonitorLib) or Windows' own SetupAPI/WMI
(`Win32_PNPEntity`). No iCUE, no G HUB, no Synapse needed to *see* the device.
- [x] `PeripheralDetectionService` (`AetherControl.Services/Devices/`):
      enumerates connected HID devices via `HidSharp` (now a direct package
      reference, not just transitive), groups by vendor+product ID to avoid
      one physical device showing up N times for its N HID interfaces,
      resolves product name from the descriptor with a vendor-label fallback
      when a device (esp. a proprietary RGB interface) refuses that request.
- [x] Wired into **Device Utilities**: a "Detected Devices" section reads
      directly from real hardware — no static "here are 6 vendors, good
      luck" list as the only content.
- [x] Wired into **RGB Control** page too: a "Detected Hardware" section
      shows what's plugged in even for devices not yet controllable through
      OpenRGB (Phase 12) — detection and control stay separate concerns.
- *(See Open items.)* Highlight/reorder the vendor-link cards below to surface detected
      vendors first, once more than a couple of vendors are commonly detected
      in testing.

## Phase 12 — RGB control without requiring OpenRGB installed
Direct answer to "how do we integrate OpenRGB without needing OpenRGB?":
OpenRGB itself has no trick — it talks to devices via raw USB HID reports
(or SMBus/I2C for motherboard ARGB headers), the same way any other
software would. It doesn't need iCUE/Aura/G HUB either, which is exactly why
it's popular. Replicating that means Aether Control becoming its own
"OpenRGB" for the devices it wants to support — there's no shortcut that
also avoids the engineering.

Two real constraints shape this:
1. **Licensing**: OpenRGB is GPLv2. Its per-device protocol code
   (`Controllers/*.cpp` on GitHub) is the reference for how each device
   works, but copying it into Aether Control's own commercial codebase would
   pull the whole module under GPL's copyleft. The safe path is a clean-room
   reimplementation — read the protocol, write our own code — not a port.
2. **Scope**: OpenRGB supports hundreds of individual products. Nobody
   reimplements that whole matrix as a first move; you pick the handful of
   most common devices and grow the list.

Recommended sequencing:
- [x] **Corsair, solved a different way than planned**: rather than a
      clean-room reimplementation of OpenRGB's Corsair driver, ported
      Matt's own `CorsairHidDirect` from OmenCore — already-shipped,
      already-tested code with no GPL heritage at all, since it's his.
      `CorsairHidDirectService` + `CompositeRgbService` (merges it with
      `OpenRgbService` behind the existing `IRgbService` contract, so
      `RgbViewModel`/`RgbPage` needed zero changes) now give real,
      no-software-required control — static colour plus Breathing/Spectrum/
      Wave effects — over Corsair keyboards and mice, covering the exact
      devices detected on Matt's own machine (K55 RGB PRO, Dark Core RGB PRO).
      Wireless USB receivers are still detected (Phase 11) but excluded from
      the controllable list — a receiver has no LEDs of its own to light.
- *(See Open items.)* **Bundled OpenRGB for everything else**: bundle OpenRGB's own SDK
      server binary inside Aether Control's install and manage it silently
      as a child process, for devices/vendors Corsair-direct doesn't cover
      (motherboard ARGB headers, RAM, other brands). Reuses the
      `OpenRgbService`/`OpenRgbClient` already built; still not started.
- *(See Open items.)* **Further out**: apply the same "port Matt's own code" approach used
      for Corsair to Logitech and Razer — OmenCore has `Logitech/`,
      `Razer/`, `Services/Logitech/LogitechDeviceService.cs` etc. not yet
      mined. Same licensing advantage: it's Matt's own prior work.
- *(See Open items.)* DPI control for Corsair mice: `CorsairHidDirectService` doesn't yet
      port OmenCore's `BuildSetDpiReport`/`ApplyDpiStagesAsync` — the report
      tables exist in OmenCore and are straightforward to add; no UI for it
      yet either (would fit Device Utilities' mouse-centre page).

## Phase 13 — Fan control (not just reading)
Direct answer to "controlling fan speeds?": Aether Control currently only
*reads* fan RPM (via the out-of-process `FanRpmProbeService`) — there's no
write path yet. Two genuinely different fan populations:
- **Motherboard-headered fans** (case/CPU fans wired to Super I/O PWM
  headers): LibreHardwareMonitorLib actually exposes a *writable* control on
  supported Super I/O chips (`ISensor.Control.SetSoftware(percent)`) — the
  same mechanism FanControl/SpeedFan use. Not wired up yet.
  **Real caveat, not hidden**: this exact board already has ASUS Armoury
  Crate fighting for the same Super I/O ports (that's why fan RPM reads come
  back empty today — see Phase 10's neighbour, the FanRpmProbeService docs).
  Writing fan-speed commands would hit identical contention, and could
  actively fight whatever Armoury Crate is simultaneously trying to set —
  hunting fans or silently-overridden commands. Software fan control on this
  board likely needs Armoury Crate closed, the same tradeoff FanControl users
  already accept on ASUS boards running AI Suite/Armoury Crate.
- **AIO/GPU fans** (liquid cooler pumps, GPU fan curves): vendor-specific
  protocols again — same category of work as Phase 12's RGB, would piggyback
  on the same HID infrastructure once that exists.

Plan:
- [x] `IFanControlService` implemented directly on `HardwareMonitorService`
      (not a separate class) — it's the one object allowed to own an open
      LibreHardwareMonitor `Computer` session; a second instance just for fan
      control would reintroduce the exact multi-instance risk that forced
      `FanRpmProbeService` out-of-process for reads. Registered in DI as both
      `IHardwareMonitorService` and `IFanControlService` resolving to the
      *same* singleton, not two separate registrations.
- [x] Wraps LHM's `IControl.SetSoftware`/`SetDefault()` per Super I/O control
      channel. Safety choices made deliberately, not left implicit:
      software control is clamped to **20-100%** (never a full stop — no
      thermal watchdog exists if the app crashes mid-curve), and
      `Dispose()` now calls `ResetAllToAutomatic()` before closing the
      session, so a normal app exit always hands fans back to BIOS control.
- [x] `IsConflictingVendorSoftwareRunning()` checks for known ASUS process
      names (best-effort — exact names aren't documented, a miss just means
      the warning doesn't show). Surfaced as a warning banner in the UI
      *before* the channel list, not a silent failure.
- [x] Shipped in the **Optimisation Centre** (`OptimisationPage`) as a "Fan
      Control" section — per-channel name/percent/mode readout, a slider,
      and an "Auto" button per channel, plus "Reset All to Automatic".
      Revisit placement/styling once Phase 14 lands; functionally complete.
- [x] Per-channel renaming via `FanLabelStore`, ported verbatim from Portrait
      Stats — LHM's own channel names ("Fan #2") are just enumeration order,
      not what's actually plugged in, so a pencil-icon button next to each
      channel opens a rename dialog and remembers the label persistently.
- [x] *(Done: Phases 59 and 83.)* Fan curve *presets* (Silent / Balanced / Performance / Custom) as a
      layer on top of the raw per-channel sliders shipped above.
- *(See Open items.)* AIO/GPU fan vendor protocols — still blocked on Phase 12's HID work.

## Phase 14 — "Look like the competitors," properly
Carried forward from the Armoury Crate comparison a few rounds back — the
section-header accent mark and hover cards were a first pass, not the whole
answer. Real screenshots from Matt's machine (dashboard, Optimisation Centre,
RGB Control) confirmed the base is already reading well — cyan gauges, tone
coloring, hover cards all landed as intended — so this phase is about closing
specific remaining gaps, not a rework.
- [x] Nav pane icon glyphs (flagged unverified since Phase 8) — confirmed
      rendering correctly in Matt's own screenshot. No fix needed; closing
      the open item.
- [x] `SegmentedToggle` control shipped — a two-state pill matching Armoury
      Crate's mode-row look, replacing the plain `ToggleSwitch` on Gaming
      Profile. Built specifically for today's two-state case rather than a
      generic N-option control for Phase 13's not-yet-built fan presets —
      that can extend this or get its own control when it actually exists.
- [x] Dashboard's three Motherboard empty states (Voltages/VRM/Fan Speeds)
      now use the same bordered-card treatment as every other page's empty
      state (RGB, Fan Control, Device Utilities) — they'd been left as bare
      text, which read as unfinished next to everywhere else.
- [x] A thin accent-to-transparent gradient line under the title bar — one
      deliberate flourish so the flat-charcoal chrome doesn't read as a bare
      Win32 window, echoing the colour-strip detail in Armoury Crate/similar.
- [x] **Dashboard "Top Processes"** — `ProcessRankerService`, ported verbatim
      from Portrait Stats (CPU via per-process processor-time deltas, GPU via
      the "GPU Engine" performance counter category), now surfaces top-5-by-
      CPU as its own dashboard section, matching Task Manager's Processes
      tab. Runs on its own 2-second background timer rather than piggy-
      backing the per-second hardware poll — enumerating every running
      process is real work, and competing with the poll that took several
      rounds to make flicker-free wasn't worth it. The GPU half followed in
      Phase 50 — `GetTopByGpu` sits next to the CPU list on the same cadence.
- *(See Open items.)* Product-style imagery: even a simple vendor/category icon per detected
      device (Phase 11) or drive would move the RGB/Storage cards away from
      "text in a box" toward the reference apps' look.
- [x] **Storage Cleaner shipped** — replaces the old one-click "Clean
      temporary files" task (which deleted an unknown amount from 4 fixed
      locations with zero preview) with a proper scan → inspect → select →
      clean flow, matching Radium's `StorageCleanerPage` concept: each
      location's *actual* on-disk size shown before anything is touched,
      per-row checkboxes (all selected by default so one click still clears
      everything, same convenience as before), "Clean Selected", and an
      automatic rescan afterward so the numbers never go stale on screen.
      Backend (`WindowsCleanupService.GetLocations`/`CalculateReclaimableBytes`)
      already existed from Phase 4 — this exposes it through the UI properly
      instead of only running it blind. Startup Manager parity (Radium's
      `StartupManagerPage`) is separate and still not started — the existing
      "Startup Impact" list already covers enable/disable; parity would mean
      matching Radium's specific layout/detail, not new backend work.
- *(See Open items.)* Revisit NavigationView pane background layering/item spacing beyond
      the accent-colour cascade from Phase 9 — not yet started.
- [x] **CPU core voltage — root-caused and fixed.** A one-shot sensor dump
      (same trace-first method as Phase 10, removed once done) showed this
      exact CPU (AMD Ryzen 7 9800X3D) exposes no real voltage sensor on
      LibreHardwareMonitorLib 0.9.4 — only `Core #N VID` (the value requested
      of the VRM, not a measurement; reads ~0.2 on this chip). The old
      `"Core #1"` match candidate matched `"Core #1 VID"` by substring and
      displayed it as real core voltage. Now only matches genuine
      voltage-rail sensor names; when none exist, the VOLTAGE card hides
      itself (`DashboardViewModel.HasCpuVoltage`) instead of showing a
      confidently-wrong `0.17V`. A newer LibreHardwareMonitorLib release may
      add real Zen 4/5 voltage support later — worth a version bump when
      that's confirmed, not attempted blindly given how many other sensor
      mappings depend on this library's exact naming.
