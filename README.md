# Valafind

[![Written in Agentic Intermediate Language](https://img.shields.io/badge/written%20in-Agentic%20Intermediate%20Language-b45309)](https://ffmathy.github.io/agentic-intermediate-language/)

<p align="center"><img src="docs/screenshots/cover@2x.png" alt="Valafind: find files by what they mean, not what they're called. Semantic search for documents, photos, audio and video that runs entirely on your computer, shown next to its launcher answering a question"></p>

<p align="center"><a href="https://apps.microsoft.com/detail/9P4FF64XJHD1?mode=direct"><img src="https://get.microsoft.com/images/en-us%20dark.svg" width="200" alt="Get it from Microsoft"></a></p>
<p align="center"><b>Free</b> from <a href="https://github.com/ffMathy/valafind/releases/latest">GitHub</a>. The Microsoft Store copy is paid: buying it supports the project.</p>

**Find files by what they mean.** Press <kbd>Ctrl</kbd>+<kbd>Alt</kbd>+<kbd>Space</kbd>, ask in your own words, and get the
file, even when it is written in another language and named `scan_0042.pdf`. It works for **documents, photos, audio and
video**: *"where did we negotiate the deposit?"* finds the e-mail and the lease, *"a red car in the snow"* finds the
picture and *"the meeting about the budget"* finds the recording. Everything runs on your computer.

<table>
  <tr>
    <th>Windows</th>
    <th>macOS</th>
    <th>Linux</th>
  </tr>
  <tr>
    <td><img src="docs/screenshots/windows-launcher.png" alt="Windows: results on the left, the selected file's details, why it matched and a preview of the file on the right"></td>
    <td><img src="docs/screenshots/macos-launcher.png" alt="macOS floating bar: results grouped by kind, a photo shown as its thumbnail, the top match previewed with the sentence that answers the question"></td>
    <td><img src="docs/screenshots/linux-launcher.png" alt="Linux GNOME-style dialog: results with highlighted passages and the selected file's details and preview"></td>
  </tr>
</table>

<p align="center"><sub>An English question finds a Danish lease and the landlord's e-mail. The highlighted sentence shows <i>why</i> it matched.</sub></p>

## Not just documents: photos, video and audio too

<img src="docs/screenshots/media-search.png" width="680" alt="Searching for &quot;our dog playing on the beach&quot; finds a photo of a dog on a beach, a video, a sound recording and more photos, none of them named after what is in them">

Valafind looks at your pictures, watches your videos and listens to your recordings, so you find them by what is *in*
them. *"our dog playing on the beach"* finds the photo, the video and the voice memo from that day, even though they're
called `IMG_20250712_163045.jpg`, `VID_20250712_170211.mp4` and `Recording 2025-07-12 16.58.m4a`. No tags, albums or
file names needed.

## Stays out of your way

<img src="docs/screenshots/indexing-pace.png" width="680" alt="Index panel: Phase 1 done and Phase 2 open as a tab at 86%, its four stages with documents done and pictures being indexed, how many files in cloud folders are indexed, and CPU and disk meters with a tick at the level indexing steers towards">

Indexing uses the CPU and disk your computer isn't using, up to the limits you set in Settings (30 % CPU and 25 % disk
by default). It speeds up when the machine is quiet, works on several files at once on a multi-core machine, and slows
down as other programs get busy. Two feedback (PID) controllers watch total CPU and disk activity every two seconds and
keep both just under their limits; the tick on each meter in the index panel marks that target. It never pauses for
load: when the machine is busy it slows to a trickle instead. Only you (or unplugging, if you turned on *pause on
battery*) pause it. Files you use often are indexed
first (Phase 1), so your recent documents, photos and recordings are searchable early, then the rest of your files
(Phase 2). Within each phase, Valafind always goes **documents → pictures → audio → video**: everything you write and
read is searchable before it starts on your photo library, and the slow video work comes last. The index panel shows the phase under way as a tab with its four stages, how many files of each are done,
and how many online-only files it has read: each is downloaded once, read, then made online-only again. The panel only appears while indexing is under way, and a yellow notice under the search box says that results
may be incomplete until then; once everything is indexed, the launcher just shows a small ✓ *Up to date*.

While it runs, Valafind watches your folders and updates the index a few seconds after a file is added, changed, moved
or deleted. Changes made while it wasn't running are picked up about 90 seconds after it starts, so it stays out of the
way of everything else starting at login. On macOS it asks the system's change log (FSEvents) what changed since it last
ran; on Windows and Linux it compares each file's size and modification date from the folder listing with the index,
which costs no more than reading the folders, and only reads files that changed. Every folder is also re-checked once a day.

<img src="docs/screenshots/settings.png" width="420" alt="Settings: global shortcut, indexed folders, CPU, disk and GPU limits, pause on battery">

## Nothing leaves your computer

The [EmbeddingGemma 2](https://huggingface.co/google/embeddinggemma-2) model runs locally and is built into the app, so
there is nothing else to download. It puts text, pictures, audio and video in one space, so *"a red car in the snow"*
finds the photo and *"the meeting where we talked about the budget"* finds the voice memo. Your files, the index and your searches never leave your computer. The only network
request Valafind makes is checking GitHub for a newer release every few hours (see below); turn that off in Settings.

## Written in Agentic Intermediate Language

<a href="https://ffmathy.github.io/agentic-intermediate-language/"><img src="https://img.shields.io/badge/written%20in-Agentic%20Intermediate%20Language-b45309?style=for-the-badge" alt="Written in Agentic Intermediate Language"></a>

Valafind is written in [AIL](https://github.com/ffMathy/agentic-intermediate-language), the Agentic Intermediate
Language. The spec in [`ail/`](ail) is the source of truth: it says why each part exists, what it does and how it was
decided, and the code is compiled from it. To change what Valafind does, change the spec and run `ail build`.

## Get it

Valafind is **free**: download the file for your platform from the
[latest release](https://github.com/ffMathy/valafind/releases/latest). On Windows it is also in the
[Microsoft Store](https://apps.microsoft.com/detail/9P4FF64XJHD1?mode=direct), where it costs a little and keeps itself
up to date; buying it there is a way to support the project. The release file is
a single executable with the model inside. Every merge to `main` publishes a new release, once CI has started each
of its files on its own platform and seen the app come up (`tools/smoke-test-release.sh`).

| Platform | File |
|---|---|
| Windows (x64 / Arm64) | `valafind-win-x64.exe`, `valafind-win-arm64.exe` |
| macOS (Apple silicon / Intel) | `valafind-osx-arm64.app.zip`, `valafind-osx-x64.app.zip` (open it and double-click `Valafind.app`), or the bare `valafind-osx-*` executable (`chmod +x` it and start it from Terminal; double-clicking it opens it in TextEdit) |
| Linux (x64 / Arm64) | `valafind-linux-x64`, `valafind-linux-arm64` (`chmod +x` it first) |

Run it, and Valafind installs itself for your user (no administrator rights), sets itself to start at login and sits in
the tray (menu bar on macOS) until you press the shortcut. On first start it unpacks the model (~850 MB) into its data
folder, which takes a few seconds. `SHA256SUMS.txt` in each release lists the checksums.

<details>
<summary><b>Installing, updating and uninstalling</b></summary>

| OS | Installed to | Also |
|---|---|---|
| Windows | `%LOCALAPPDATA%\Programs\Valafind` | Start menu shortcut, entry in Apps and Control Panel |
| macOS | `~/Applications/Valafind.app` | |
| Linux | `~/.local/bin/valafind` | desktop entry `app.valafind.Valafind.desktop` in `~/.local/share/applications` |

Valafind checks the latest GitHub release a minute after it starts and every six hours after that. A newer version
is downloaded, checked against its published SHA-256 and put in place of the running one, and Valafind restarts into
it once the launcher and Settings are closed. Turn this off in Settings, or set `VALAFIND_NO_UPDATE=1`; **Check for
updates** in the tray menu and Settings checks right away.

The update that moved Valafind from EmbeddingGemma-300m (text only) to EmbeddingGemma 2 builds the index again from
scratch, because the two models' vectors are not comparable. It removes the old model folder (`models/embeddinggemma-300m`).

Start it with `--no-install` (or set `VALAFIND_NO_INSTALL=1`) to run a copy where it is. Uninstall it from Apps or
Control Panel on Windows, or run it with `--uninstall` anywhere; your settings and index stay in the data folder.
</details>

<details>
<summary><b>Build from source</b></summary>

Download the model once (on Windows: `tools\fetch-model.ps1`), then publish with it built in:

```bash
tools/fetch-model.sh "$PWD/.model/embeddinggemma-2"
dotnet publish src/Valafind.App -c Release -r linux-x64 --self-contained -p:PublishSingleFile=true \
  -p:ValafindModelDir="$PWD/.model/embeddinggemma-2" -o publish
```

Runtimes: `win-x64`, `win-arm64`, `osx-arm64`, `osx-x64`, `linux-x64`, `linux-arm64`. For a macOS app bundle, run
`packaging/macos/make-app-bundle.sh publish dist`.

A single-file build installs itself on first start and updates to the latest release. While trying out such a build,
start it with `--no-install` and set `VALAFIND_NO_UPDATE=1`. `dotnet run` and the tests are never installed or updated.

Leave out `-p:ValafindModelDir` for a smaller build without the model. It ships the `tools/fetch-model.*` scripts next
to the executable and, on first run, shows the command that installs the model; it notices the model without a restart.

<img src="docs/screenshots/first-run.png" width="560" alt="First run of a build without the model: the screen shows the exact command to install it and notices it automatically">
</details>

<details>
<summary><b>Keyboard</b></summary>

| | |
|---|---|
| <kbd>Ctrl</kbd>+<kbd>Alt</kbd>+<kbd>Space</kbd> (⌃⌥Space on macOS) | Open / close (change it in Settings) |
| <kbd>↑</kbd> <kbd>↓</kbd> | Move through results |
| <kbd>Enter</kbd> | Open the file |
| <kbd>Ctrl</kbd>+<kbd>Enter</kbd> (⌘↵) | Show it in the file manager |
| <kbd>Tab</kbd> | Toggle the preview |
| <kbd>Esc</kbd> | Close |

**Wayland:** apps can't grab keys there. On KDE Plasma and GNOME 48+, Valafind asks the desktop to register the shortcut.
Elsewhere, bind your own shortcut to `valafind --toggle` (`~/.local/bin/valafind`); Settings shows the exact command.
The desktop recognizes the app through the desktop entry the installer writes.
</details>

<details>
<summary><b>What gets indexed</b></summary>

- **Text:** text, Markdown, code, HTML/JSON/XML/YAML, PDF, Word/Excel/PowerPoint, OpenDocument, EPUB, RTF, e-mail
  (`.eml`, `.mbox`) and Jupyter notebooks, embedded by their text. Each document contributes up to its first ~32,000
  characters.
- **Your mail apps:** the mail that classic **Outlook** keeps on Windows (its `.ost`/`.pst` data files, and any
  `.pst` archive in your folders), **Apple Mail** and **Outlook for Mac** (the classic one) keep on a Mac,
  **Thunderbird** keeps on Windows, macOS and Linux, and **Evolution** and **KMail** keep on Linux is found by what it
  says, without exporting anything. Each Outlook, Apple Mail, Outlook for Mac, Evolution and KMail message is a result
  of its own (opening an Outlook message opens it as an e-mail file); a Thunderbird folder (Inbox, Sent, …) is one
  result, read from its newest messages. Outlook holds its data files while it runs, so new Outlook mail is picked up
  once Outlook is closed. On a Mac, give Valafind *Full Disk Access* in System Settings → Privacy & Security for this.
  Not planned: the new Outlook (Windows and Mac) keeps no readable copy of your mail on the computer, and Valafind
  won't sign in to Microsoft to fetch it.
- **Pictures** (PNG, JPEG, GIF, BMP, WebP; HEIC/HEIF and TIFF on macOS): what they show, including text in them.
- **Audio** (WAV everywhere; MP3, AAC/M4A, FLAC, … through the system's codecs): what is said or heard, as up to four
  30-second clips, spread over the file when it is longer than two minutes.
- **Video**: eight frames spread over the video, plus up to two 30-second clips of its sound.
- **Name only:** archives, legacy `.doc`/`.xls`/`.ppt`/`.msg`, iWork files, and media no decoder can read.
- **Online-only cloud files** (OneDrive Files On-Demand, iCloud Drive, Dropbox, Google Drive, …): indexed like any
  other file, then made online-only again, so they don't stay on your disk. Valafind asks the sync client to download
  up to 1,000 of the next ones ahead (on Windows by marking them *Always keep on this device*), as long as they fit in
  10 % of the free disk space, and indexes each one as it arrives. Cloud files have a queue of their own: the files
  already on your computer are indexed meanwhile and never wait for a download. The
  requests are kept in the index database: after a restart, files that arrived meanwhile are indexed and every request
  is undone. Files you keep on the device yourself stay downloaded. The index panel counts every file in a cloud folder
  (OneDrive, iCloud Drive, Dropbox and the folders other sync clients register), whether or not it is on the device.

  Valafind never deletes, moves or writes your files. It frees a file's space again only when the sync client reports
  it fully uploaded and no one has written to it since Valafind fetched it; a file you edited, pinned (or whose folder
  you pinned) or that is still uploading stays on your device. When Valafind can't tell, it leaves the file as it is.
  Uninstalling Valafind gives back the files it still has requested. Documents over 64 MB, media over 1 GB, and any
  file that would leave less than 2 GB free are indexed by name until they are on your device. On macOS, a provider
  that refuses to take a file back is not downloaded from again; its files are indexed by name.
- **Where:** your home folder. On Windows, a fresh install starts with the locations picked in Windows' own *Indexing
  Options* instead, without what Windows leaves out of them. Change the folders any time in Settings.
- **Skipped:** hidden and app-data folders (except the mail apps' mail above), `node_modules`, `.git`, build output,
  caches and the Trash.

Pictures, audio and video are also findable by their names. Audio and video use Media Foundation on Windows and
AVFoundation on macOS. On Linux they need `ffmpeg` (`sudo apt install ffmpeg`, `sudo dnf install ffmpeg`, …); without
it, audio other than WAV and video are indexed by name only.

With a graphics card, the model runs on the GPU (WebGPU: Direct3D 12 on Windows, Vulkan on Linux, Metal on Apple
silicon; no CUDA or other toolkit needed). On a GTX 1070 that takes about 70 ms per text chunk, a third of a second per
picture and well under a second per 30-second audio clip, 10 to 20 times faster than the CPU. Without a usable GPU it runs on the
CPU: about a second per text chunk on two threads, five seconds per picture and seven per audio clip. Valafind runs as many
of these at once as your CPU limit leaves room for, but on the CPU a large home folder can still take days of *idle* time
to index fully. That is why your everyday files and your documents go first. `"UseGpu": false` in `settings.json` keeps
the model on the CPU; the log's *Core services ready* line says where it runs.
</details>

<details>
<summary><b>Languages</b></summary>

Valafind speaks 21 languages: English, Chinese (Simplified), Hindi, Spanish, Arabic, French, Bengali, Portuguese,
Russian, Indonesian, Urdu, German, Japanese, Marathi, Vietnamese, Telugu, Hausa, Turkish, Tamil, Korean and Danish.
It follows your operating system's language; pick another one under **Settings → General → Language** (applies at the next start).
Arabic and Urdu use a right-to-left layout.

Searching works across languages regardless of the UI language: EmbeddingGemma matches meaning, not words.
</details>

<details>
<summary><b>Where your data lives</b></summary>

| OS | Folder |
|---|---|
| Windows | `%LOCALAPPDATA%\Valafind` |
| macOS | `~/Library/Application Support/Valafind` |
| Linux | `${XDG_DATA_HOME:-~/.local/share}/valafind` |

That folder holds `settings.json`, `index.db`, `models/` (the unpacked model) and `logs/`. The folder and its files are readable only by you,
because the index holds excerpts of your files. Delete `index.db` to rebuild the index, or set `VALAFIND_DATA_DIR` to
use a different folder.
</details>

<details>
<summary><b>Development</b></summary>

```bash
dotnet build Valafind.slnx
```

```bash
dotnet test --solution Valafind.slnx
```

Tests that need the real model, such as tokenizer and embedding parity (text, pictures, audio and video against
`tools/make-embedding-reference.py`) and end-to-end search, run when you point them at a model folder:

```bash
VALAFIND_TEST_MODEL_DIR=~/.local/share/valafind/models/embeddinggemma-2 dotnet test --solution Valafind.slnx
```

Add `VALAFIND_TEST_GPU=1` to also check that the GPU (WebGPU) produces the same vectors as the CPU.

`tools/Valafind.Bench` times every stage of indexing (extraction, chunking, embedding, media decoding) per file, on a
sample of your own files or on a fixed workload, on the CPU or the GPU:

```bash
dotnet run -c Release --project tools/Valafind.Bench -- --micro --provider gpu --compare <model folder>
```

- `VALAFIND_UI=windows|mac|linux` switches the launcher design.
- UI text lives in `src/Valafind.App/Localization/Strings.resx` (English) and `Strings.<culture>.resx` (translations).
  Add a text to every file; `LocalizationTests` fails when a translation misses a text or a `{0}` placeholder.
- `VALAFIND_SCREENSHOT_DIR=<dir>` makes `tests/Valafind.App.Tests` render the launchers headlessly.
- The code is in `src/Valafind.Core`: `Embedding`, `Extraction`, `Storage`, `Search`, `Indexing` and `Platform`. The
  Avalonia app is in `src/Valafind.App`; `src/Valafind.Model` embeds the model files when built with
  `-p:ValafindModelDir=…`.
</details>

---

<sub>Release binaries contain the EmbeddingGemma 2 weights (8-bit ONNX export by onnx-community) by Google DeepMind,
licensed under the [Apache License 2.0](https://www.apache.org/licenses/LICENSE-2.0); use must also follow the
[Gemma Prohibited Use Policy](https://ai.google.dev/gemma/prohibited_use_policy). Each release includes this notice as
`NOTICE-Gemma.txt`.</sub>
