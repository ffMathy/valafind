# The desktop bridge

`ail build` and `ail adopt` prove the app by having an agent perform each
scenario in a browser (`run.app` in `ail.config.json`). The app is a desktop
app, so `desktop-bridge.ts` serves it as web pages: each browser session gets
its own virtual desktop (Xvfb, openbox and an xfce4-panel tray) with a fresh
copy of the app, shown as a screenshot under an overlay of the app's
accessibility tree, so the agent can act by role and name. A strip of desktop
tools (described in `desktop.json`) does what a person would do outside the
app: copy things, hold keys, save files.

```sh
bun scripts/ail/desktop-bridge.ts       # then open the port desktop.json names
```

It needs Linux with: xvfb openbox x11-utils xdotool imagemagick xfce4-panel
at-spi2-core python3-pyatspi dbus-x11 tesseract-ocr xclip zip ffmpeg, and the
.NET SDK the app builds with.

- `desktop.json`: the port, the number of desktops, the screen, how to build
  and start the app, and the tools.
- `start-app.sh`: starts the app with its state in `$AIL_STATE`, a folder
  wiped for every session.
- `atspi.py`: reads the accessibility tree; `tray-host.sh` hosts the tray;
  `bin/xdg-open` records what the app opens instead of opening it.
