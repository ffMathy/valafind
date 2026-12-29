#!/usr/bin/env bun
// The AIL desktop bridge: a desktop app, served as a web page, so an AIL agent can perform scenarios in it.
//
// `ail build` has an agent perform the scenarios of every node with a look, every flow and the root in the running app,
// through a browser: it reads the page's accessibility tree and a screenshot, and acts by role and name. This app is a
// desktop app on X11, so this bridge runs it on virtual desktops (Xvfb, openbox, a tray) and serves each as a page:
//   - the desktop's screen, as it is now;
//   - over it, an invisible element for everything the desktop's accessibility tree (AT-SPI, scripts/ail/atspi.py)
//     shows, with its role, name, text and state, so the agent finds "the button Pause indexing" as on a web page;
//   - clicks, double clicks, pointer moves and keys on the page go to the desktop at the same place (xdotool), and
//     typing into a text box types into the app's text box;
//   - a strip of desktop tools under the screen sets up what a scenario's Given needs outside the app (the clipboard,
//     files, another app, keys held down), as scripts/ail/desktop.json lists them.
// Every browser session gets a desktop of its own with a freshly started app and empty state, so each scenario starts
// from the app as it opens, and the agent's parallel scenarios never meet. A desktop is reset and warmed up again as
// soon as its session ends (its page stops asking for the screen).
//
//   bun scripts/ail/desktop-bridge.ts            serves http://127.0.0.1:<port>/ (ail.config.json run.app)
//
// Needs: xvfb openbox x11-utils xdotool imagemagick xfce4-panel at-spi2-core python3-pyatspi dbus-x11.
import { spawn, spawnSync, type ChildProcess } from "node:child_process";
import { existsSync, mkdirSync, readFileSync, rmSync } from "node:fs";
import { join, resolve } from "node:path";

/** A tool with restart: true starts the app again once it has run, keeping the desktop's files (its run may have
 *  written settings for the app's next start into $AIL_STATE). */
interface Tool { name: string; inputs?: string[]; run: string; help?: string; restart?: boolean }
interface Config {
  port: number;
  slots?: number;
  firstDisplay?: number;
  screen?: { width: number; height: number };
  /** Run once, before any desktop starts: builds the app. */
  build?: string;
  /** Starts the app on a desktop (DISPLAY, DBUS_SESSION_BUS_ADDRESS, AIL_STATE, AIL_OPENED are set). */
  app: { start: string; ready: string; timeout?: number };
  tools?: Tool[];
  /** Window classes whose windows publish no accessibility tree (the tray's menus): their text is read with OCR. */
  ocrWindows?: string[];
  /** Other apps' windows that publish no accessibility tree (a tool's message window), read the same way as text. */
  ocrOtherWindows?: string[];
}

const root = resolve(import.meta.dir, "../..");
const config: Config = JSON.parse(readFileSync(join(import.meta.dir, "desktop.json"), "utf8"));
const W = config.screen?.width ?? 1024, H = config.screen?.height ?? 704;
/** The page is 1024 wide, and 768 tall with the tools: a larger desktop is shown scaled down to fit. */
const SCALE = Math.min(1, 1024 / W, 704 / H);
const SLOTS = Number(process.env.AIL_DESKTOPS ?? config.slots ?? 4);
const PORT = Number(process.env.AIL_BRIDGE_PORT ?? config.port);
// A second bridge on another port (a repro beside a running build) gets its own folders and X displays: sharing the
// first one's would empty its desktops' folders, sockets included, under the app running there.
const ISOLATED = PORT !== Number(config.port);
const base = join(root, ".ail", ISOLATED ? `desktop-${PORT}` : "desktop");
const PYTHON = existsSync("/usr/bin/python3.12") ? "/usr/bin/python3.12" : "/usr/bin/python3";
const log = (s: string) => console.log(`[bridge] ${s}`);
const sleep = (ms: number) => new Promise((r) => setTimeout(r, ms));

/** One virtual desktop: its X display, its session bus (with the tray and the accessibility bus), and the app on it. */
interface Slot {
  id: number; display: string; dir: string; env: Record<string, string>;
  procs: ChildProcess[]; app: ChildProcess | null; atspi: ChildProcess | null;
  atspiQueue: ((line: string) => void)[]; atspiBuffer: string;
  session: string | null; seen: number; state: "starting" | "ready" | "busy" | "failed"; detail: string;
  held: Set<string>; version: number; shot: { at: number; png: Buffer } | null;
  status: string; resetting: Promise<void> | null;
  /** The last tree read, and the screen and actions it was read at. */
  tree?: { version: number; seen: string; at: number; took: number; elements: unknown[] };
  /** When the last action reached the desktop. */
  acted?: number;
  /** The tree read under way, if one is. */
  reading?: Promise<unknown[]>;
  /** Desktop tools run in this session. */
  runs?: number;
  /** Where the pointer is, and since when: a click waits until it has rested there a moment. */
  pointer?: { x: number; y: number; at: number };
}

const slots: Slot[] = [];

function sh(cmd: string, env: Record<string, string>, timeout = 30000): { ok: boolean; out: string } {
  const r = spawnSync("sh", ["-c", cmd], { cwd: root, env: { ...process.env, ...env }, timeout, encoding: "utf8" });
  return { ok: r.status === 0, out: `${r.stdout ?? ""}${r.stderr ?? ""}`.trim() };
}

/** As sh, without holding up the other desktops and the pages being served meanwhile: for what takes seconds. */
function shLater(cmd: string, env: Record<string, string>, timeout: number): Promise<string> {
  return new Promise((done) => {
    const child = spawn("sh", ["-c", cmd], { cwd: root, env: { ...process.env, ...env }, timeout, stdio: ["ignore", "pipe", "pipe"] });
    let out = "";
    child.stdout.on("data", (d: Buffer) => { out += d.toString(); });
    child.stderr.on("data", (d: Buffer) => { out += d.toString(); });
    child.on("error", (e) => done(`${out}${e.message}`));
    // "exit", not "close": the bus and the panel it leaves running may hold the pipes open.
    child.on("exit", () => setTimeout(() => done(out.trim()), 50));
  });
}

function bg(cmd: string, args: string[], env: Record<string, string>, logFile?: string): ChildProcess {
  const out = logFile ? Bun.file(logFile) : null;
  const child = spawn(cmd, args, { cwd: root, env: { ...process.env, ...env }, detached: true, stdio: ["ignore", "pipe", "pipe"] });
  if (out) {
    let text = "";
    const keep = (d: Buffer) => { text = (text + d.toString()).slice(-200000); void Bun.write(out, text); };
    child.stdout?.on("data", keep);
    child.stderr?.on("data", keep);
  } else { child.stdout?.resume(); child.stderr?.resume(); }
  return child;
}

const kill = (c: ChildProcess | null) => { if (c?.pid) try { process.kill(-c.pid, "SIGKILL"); } catch { /* gone */ } };

async function startDesktop(slot: Slot) {
  rmSync(slot.dir, { recursive: true, force: true });
  mkdirSync(slot.dir, { recursive: true });
  const env = { DISPLAY: slot.display };
  sh(`rm -f /tmp/.X${slot.display.slice(1)}-lock /tmp/.X11-unix/X${slot.display.slice(1)}`, {});
  slot.procs.push(bg("Xvfb", [slot.display, "-screen", "0", `${W}x${H}x24`, "-nolisten", "tcp"], {}, join(slot.dir, "xvfb.log")));
  for (let i = 0; i < 100 && !sh("xdpyinfo >/dev/null 2>&1", env).ok; i++) await sleep(100);
  slot.procs.push(bg("openbox", [], env, join(slot.dir, "openbox.log")));
  await sleep(500);
}

/** A session bus with a tray (scripts/ail/tray-host.sh), then accessibility switched on, as a screen reader does. */
async function startTray(slot: Slot) {
  const dir = join(slot.dir, "tray");
  sh(`kill $(cat ${JSON.stringify(join(dir, "panel.pid"))} ${JSON.stringify(join(dir, "dbus.pid"))} 2>/dev/null) 2>/dev/null; true`, {});
  rmSync(dir, { recursive: true, force: true });
  const tray = await shLater(`scripts/ail/tray-host.sh ${JSON.stringify(dir)}`, { DISPLAY: slot.display }, 60000);
  const address = /DBUS_SESSION_BUS_ADDRESS='([^']+)'/.exec(tray)?.[1];
  if (!address) throw new Error(`no tray on ${slot.display}: ${tray}`);
  slot.env = { DISPLAY: slot.display, DBUS_SESSION_BUS_ADDRESS: address, NO_AT_BRIDGE: "0", GTK_A11Y: "atspi" };
  sh("gdbus call --session -d org.a11y.Bus -o /org/a11y/bus -m org.freedesktop.DBus.Properties.Set org.a11y.Status IsEnabled '<true>'", slot.env);
  startAtspi(slot);
}

function startAtspi(slot: Slot) {
  kill(slot.atspi);
  const child = spawn(PYTHON, ["-I", join(import.meta.dir, "atspi.py")], { cwd: root, env: { ...process.env, ...slot.env }, detached: true, stdio: ["pipe", "pipe", "pipe"] });
  slot.atspi = child;
  slot.atspiQueue = [];
  slot.atspiBuffer = "";
  child.stderr?.resume();
  child.stdout?.on("data", (d: Buffer) => {
    slot.atspiBuffer += d.toString();
    let i;
    while ((i = slot.atspiBuffer.indexOf("\n")) >= 0) {
      const line = slot.atspiBuffer.slice(0, i);
      slot.atspiBuffer = slot.atspiBuffer.slice(i + 1);
      slot.atspiQueue.shift()?.(line);
    }
  });
}

const ocrCache = new Map<string, unknown[]>();
/**
 * The text of the windows that publish no accessibility tree, read with OCR (tesseract), a line per element, so the
 * agent finds "Settings…" in the tray's menu as it finds any text. Read again only when the window's pixels change.
 */
function ocrElements(slot: Slot): unknown[] {
  const out: unknown[] = [];
  const classes = [...(config.ocrWindows ?? []).map((c) => [c, true] as const), ...(config.ocrOtherWindows ?? []).map((c) => [c, false] as const)];
  for (const [cls, menu] of classes) {
    const ids = sh(`xdotool search --onlyvisible --class ${JSON.stringify(cls)}`, { DISPLAY: slot.display }, 5000).out.split("\n").filter((l) => /^\d+$/.test(l));
    for (const id of ids) {
      // xwininfo, not xdotool: xdotool's position of a framed window is off by the frame's title bar.
      const g = sh(`xwininfo -id ${id}`, { DISPLAY: slot.display }, 5000).out;
      const v = (k: string) => Number(new RegExp(`${k}:\\s*(-?\\d+)`).exec(g)?.[1] ?? NaN);
      const [x, y, w, h] = [v("Absolute upper-left X"), v("Absolute upper-left Y"), v("Width"), v("Height")];
      if (!(w > 40 && h > 20) || x < 0 || y < 0 || x + w > W || y + h > H) continue;
      const png = Bun.spawnSync(["import", "-display", slot.display, "-window", "root", "-crop", `${w}x${h}+${x}+${y}`, "png:-"], { stdout: "pipe" }).stdout;
      const key = `${x},${y},${w},${h}:${Bun.hash(png)}`;
      let lines = ocrCache.get(key);
      if (!lines) {
        const big = Bun.spawnSync(["convert", "png:-", "-resize", "300%", "png:-"], { stdin: png, stdout: "pipe" }).stdout;
        const tsv = Bun.spawnSync(["tesseract", "stdin", "stdout", "--psm", "6", "tsv"], { stdin: big, stdout: "pipe", stderr: "ignore" }).stdout.toString();
        const byLine = new Map<string, { words: string[]; l: number; t: number; r: number; b: number }>();
        for (const row of tsv.split("\n").slice(1)) {
          const c = row.split("\t");
          if (c.length < 12 || !c[11]!.trim() || Number(c[10]) < 30) continue;
          const k = `${c[2]}.${c[3]}.${c[4]}`, [l, t, ww, hh] = [Number(c[6]) / 3, Number(c[7]) / 3, Number(c[8]) / 3, Number(c[9]) / 3];
          const e = byLine.get(k) ?? { words: [], l, t, r: l + ww, b: t + hh };
          e.words.push(c[11]!.trim()); e.l = Math.min(e.l, l); e.t = Math.min(e.t, t); e.r = Math.max(e.r, l + ww); e.b = Math.max(e.b, t + hh);
          byLine.set(k, e);
        }
        // A line is as wide as its window, as a menu's item is, so a click anywhere on it chooses it.
        lines = [...byLine.values()].map((e) => ({ role: menu ? "menu item" : "label", name: e.words.join(" "), x, y: Math.round(y + e.t - 4), w, h: Math.round(e.b - e.t + 8), app: cls, depth: 1, win: 1000 + Number(id) % 1000, states: ["sensitive"] }));
        ocrCache.set(key, lines);
        if (ocrCache.size > 200) ocrCache.delete(ocrCache.keys().next().value!);
      }
      out.push({ role: "window", name: menu ? `${cls}: a menu, read from the screen` : `${cls}: another app's window, read from the screen`, x, y, w, h, app: cls, depth: 0, win: 1000 + Number(id) % 1000, states: ["sensitive"] }, ...lines);
    }
  }
  return out;
}

let treeLock = new Map<number, Promise<unknown>>();
async function readTree(slot: Slot): Promise<unknown[]> {
  const prev = treeLock.get(slot.id) ?? Promise.resolve();
  const next = prev.then(() => new Promise<unknown[]>((res) => {
    if (!slot.atspi?.stdin?.writable) return res([]);
    const timer = setTimeout(() => { startAtspi(slot); res([]); }, 8000);
    slot.atspiQueue.push((line) => { clearTimeout(timer); try { const v = JSON.parse(line); res(Array.isArray(v) ? v : []); } catch { res([]); } });
    slot.atspi.stdin.write("tree\n");
  }));
  treeLock.set(slot.id, next.catch(() => {}));
  return next;
}

/**
 * The tree as it is now, for the page. The app answers each read on its UI thread, which a read keeps busy for up to
 * seconds, and the page asks every 200 ms while it settles: read each time, the app had no time left for the click
 * the page was waiting on (a menu's item, chosen seconds late, read as a menu that would not take a click). So after
 * a read the app has as long again to itself (at least 800 ms), and after an action 300 ms before the next read; in
 * between, the last read is the answer. A screen unchanged since a read keeps it for up to 5 s.
 */
async function currentTree(slot: Slot): Promise<unknown[]> {
  const t = slot.tree;
  const free = t ? t.at + Math.max(800, t.took) : 0;
  if (t && t.version === slot.version) {
    const seen = Bun.hash(await screen(slot)).toString();
    if ((t.seen === seen && Date.now() - t.at < 5000) || Date.now() < free) return t.elements;
  }
  // An action since: its effect is read once the app has had its time, never answered by the tree from before it.
  // Requests that come meanwhile share the one read.
  return slot.reading ??= (async () => {
    const wait = Math.max(free, (slot.acted ?? 0) + 300) - Date.now();
    if (wait > 0) await sleep(wait);
    const version = slot.version, start = Date.now();
    const shot = Bun.hash(await screen(slot)).toString();
    const elements = await readTree(slot);
    slot.tree = { version, seen: shot, at: Date.now(), took: Date.now() - start, elements };
    return elements;
  })().finally(() => { slot.reading = undefined; });
}

/** Stop the app, empty its state (unless keep), start it again and wait until it is ready. */
async function resetApp(slot: Slot, keep = false) {
  slot.state = "starting";
  slot.detail = "starting the app";
  for (const k of slot.held) sh(`xdotool keyup ${k}`, slot.env);
  slot.held.clear();
  sh("xdotool mouseup 1 mouseup 3 key Escape mousemove 512 300; true", { DISPLAY: slot.display });
  // Other apps' windows a tool opened go with the session.
  for (const cls of config.ocrOtherWindows ?? []) sh(`for w in $(xdotool search --class ${JSON.stringify(cls)}); do xdotool windowkill $w; done; true`, { DISPLAY: slot.display });
  slot.pointer = undefined;
  kill(slot.app);
  slot.app = null;
  await sleep(300);
  // Everything else the last session may have left on the desktop (an open menu of the panel, a tooltip) goes too.
  await startTray(slot);
  const state = join(slot.dir, "state");
  if (!keep) rmSync(state, { recursive: true, force: true });
  mkdirSync(state, { recursive: true });
  const env = { ...slot.env, AIL_STATE: state, AIL_OPENED: join(state, "opened.txt"), AIL_DISPLAY: slot.display, PATH: `${join(import.meta.dir, "bin")}:${process.env.PATH}` };
  slot.app = bg("sh", ["-c", config.app.start], env, join(slot.dir, "app.log"));
  const until = Date.now() + (config.app.timeout ?? 240) * 1000;
  while (!sh(config.app.ready, env, 10000).ok) {
    if (slot.app.exitCode !== null || Date.now() > until) {
      slot.state = "failed";
      slot.detail = `the app ${slot.app.exitCode !== null ? `exited (${slot.app.exitCode})` : "was not ready in time"}: see ${join(slot.dir, "app.log")}`;
      log(`desktop ${slot.id}: ${slot.detail}`);
      return;
    }
    await sleep(500);
  }
  // Its tray icon registers with the panel a moment after it is ready.
  await sleep(1500);
  slot.state = "ready";
  slot.detail = "";
  slot.status = "";
  slot.runs = 0;
  slot.version++;
  log(`desktop ${slot.id} (${slot.display}): the app is ready`);
}

function reset(slot: Slot) {
  slot.resetting = resetApp(slot).finally(() => { slot.resetting = null; });
  return slot.resetting;
}

/** A desktop for a new browser session: a fresh one, waiting for one to come free. */
// A request whose browser gave up waiting (its signal aborted) gets none: a desktop handed to it would sit unused until
// the idle check reset it, and with more pages waiting than desktops every desktop freed went that way.
async function claim(signal?: AbortSignal): Promise<Slot | null> {
  const until = Date.now() + 120000;
  while (Date.now() < until && !signal?.aborted) {
    const free = slots.find((s) => !s.session && s.state === "ready" && !s.resetting) ?? slots.find((s) => !s.session && !s.resetting && s.state === "failed");
    if (free) {
      if (free.state === "failed") { void reset(free); }
      free.session = crypto.randomUUID();
      free.seen = Date.now();
      return free;
    }
    await sleep(250);
  }
  return null;
}

// A session ends when its page stops asking (its browser context closed): the desktop is reset for the next one.
setInterval(() => {
  for (const s of slots) if (s.session && Date.now() - s.seen > 6000) {
    log(`desktop ${s.id}: session over, resetting`);
    s.session = null;
    void reset(s);
  }
}, 1000);

async function screen(slot: Slot): Promise<Buffer> {
  if (slot.shot && Date.now() - slot.shot.at < 200) return slot.shot.png;
  const r = Bun.spawnSync(["import", "-display", slot.display, "-window", "root", "png:-"], { stdout: "pipe", stderr: "pipe" });
  const png = Buffer.from(r.stdout);
  slot.shot = { at: Date.now(), png };
  return png;
}

// Keys as the page names them (KeyboardEvent.code, else key) to X keysyms.
const KEYS: Record<string, string> = {
  ControlLeft: "Control_L", ControlRight: "Control_R", ShiftLeft: "Shift_L", ShiftRight: "Shift_R", AltLeft: "Alt_L",
  AltRight: "Alt_R", MetaLeft: "Super_L", MetaRight: "Super_R", Enter: "Return", NumpadEnter: "KP_Enter", Escape: "Escape",
  Tab: "Tab", Backspace: "BackSpace", Delete: "Delete", Insert: "Insert", ArrowUp: "Up", ArrowDown: "Down",
  ArrowLeft: "Left", ArrowRight: "Right", Home: "Home", End: "End", PageUp: "Prior", PageDown: "Next", Space: "space",
  Minus: "minus", Equal: "equal", BracketLeft: "bracketleft", BracketRight: "bracketright", Backslash: "backslash",
  Semicolon: "semicolon", Quote: "apostrophe", Comma: "comma", Period: "period", Slash: "slash", Backquote: "grave",
  ContextMenu: "Menu", CapsLock: "Caps_Lock",
  Control: "Control_L", Shift: "Shift_L", Alt: "Alt_L", Meta: "Super_L", " ": "space", ArrowKey: "Up",
};
const NAMES: Record<string, string> = { ctrl: "ctrl", control: "ctrl", shift: "shift", alt: "alt", altgr: "ISO_Level3_Shift", super: "super", meta: "super", win: "super", cmd: "super", enter: "Return", return: "Return", esc: "Escape", escape: "Escape", space: "space", tab: "Tab", backspace: "BackSpace", delete: "Delete", del: "Delete", up: "Up", down: "Down", left: "Left", right: "Right", home: "Home", end: "End", pageup: "Prior", pagedown: "Next" };

function keysym(code: string, key: string): string | null {
  if (KEYS[code]) return KEYS[code]!;
  let m;
  if ((m = /^Key([A-Z])$/.exec(code))) return m[1]!.toLowerCase();
  if ((m = /^Digit(\d)$/.exec(code))) return m[1]!;
  if ((m = /^Numpad(\d)$/.exec(code))) return `KP_${m[1]}`;
  if (/^F\d{1,2}$/.test(code)) return code;
  if (KEYS[key]) return KEYS[key]!;
  if (/^F\d{1,2}$/.test(key)) return key;
  if (key.length === 1) return /[a-z0-9]/i.test(key) ? key.toLowerCase() : null;
  return null;
}

/** "ctrl+v", "Control+Shift+V", "v" → X keysyms. */
function chord(text: string): string[] {
  return text.split(/\s*\+\s*/).filter(Boolean).map((k) => NAMES[k.toLowerCase()] ?? (k.length === 1 ? k.toLowerCase() : k));
}

function xdo(slot: Slot, args: string[]) {
  Bun.spawnSync(["xdotool", ...args], { env: { ...process.env, ...slot.env }, stdout: "ignore", stderr: "ignore" });
  slot.shot = null;
  slot.acted = Date.now();
  slot.version++;
}

function opened(slot: Slot): string[] {
  const f = join(slot.dir, "state", "opened.txt");
  return existsSync(f) ? readFileSync(f, "utf8").split("\n").filter(Boolean).slice(-3) : [];
}

const page = readFileSync(join(import.meta.dir, "desktop-page.html"), "utf8")
  .replaceAll("__WIDTH__", String(W)).replaceAll("__HEIGHT__", String(H)).replaceAll("__SCALE__", String(SCALE))
  .replace("__TOOLS__", JSON.stringify((config.tools ?? []).map((t) => ({ name: t.name, inputs: t.inputs ?? [], help: t.help ?? "" }))));

function slotOf(req: Request): Slot | null {
  const token = /(?:^|;\s*)ail-desktop=([^;]+)/.exec(req.headers.get("cookie") ?? "")?.[1];
  const s = token ? slots.find((x) => x.session === token) : undefined;
  if (s) s.seen = Date.now();
  return s ?? null;
}

const json = (v: unknown, status = 200) => new Response(JSON.stringify(v), { status, headers: { "content-type": "application/json", "cache-control": "no-store" } });

async function serve(req: Request): Promise<Response> {
  const url = new URL(req.url);
  // Ready once every desktop is: AIL starts a check for each at once, and a page kept waiting for a desktop still
  // starting gives up after 30 s. A desktop whose app failed to start is reset when claimed, so it does not hold this up.
  if (url.pathname === "/ready") return slots.every((s) => s.state === "ready" || s.state === "failed") && slots.some((s) => s.state === "ready") ? new Response("ready") : new Response("starting", { status: 503 });
  if (url.pathname === "/favicon.ico") return new Response(null, { status: 204 });
  let slot = slotOf(req);
  if (req.method === "GET" && !url.pathname.startsWith("/api/")) {
    // A page: a session that has no desktop yet gets a fresh one.
    let cookie: string | undefined;
    if (!slot) {
      slot = await claim(req.signal);
      if (!slot) return new Response("every desktop is busy", { status: 503 });
      cookie = `ail-desktop=${slot.session}; Path=/; SameSite=Lax`;
      log(`desktop ${slot.id}: new session`);
    }
    return new Response(page, { headers: { "content-type": "text/html; charset=utf-8", "cache-control": "no-store", ...(cookie ? { "set-cookie": cookie } : {}) } });
  }
  if (!slot) return json({ error: "no desktop for this session: open / first" }, 409);
  const body = req.method === "POST" ? await req.json().catch(() => ({})) as Record<string, any> : {};
  switch (url.pathname) {
    case "/api/state": {
      const elements = slot.state === "ready" ? [...await currentTree(slot), ...ocrElements(slot)] : [];
      return json({ version: slot.version, state: slot.state, detail: slot.detail, elements, held: [...slot.held], opened: opened(slot), status: slot.status });
    }
    case "/api/screen.png": return new Response(await screen(slot), { headers: { "content-type": "image/png", "cache-control": "no-store" } });
    case "/api/mouse": {
      const x = Math.round(Number(body.x)), y = Math.round(Number(body.y));
      if (body.action !== "move") log(`desktop ${slot.id}: ${body.action} at ${x},${y}`);
      // The pointer rests a moment before it clicks, as a hand's does: some controls (the tray's icons) take a click
      // only once the pointer has entered them.
      if (slot.pointer?.x !== x || slot.pointer?.y !== y) { xdo(slot, ["mousemove", "--sync", String(x), String(y)]); slot.pointer = { x, y, at: Date.now() }; }
      if (body.action !== "move") await sleep(Math.max(0, slot.pointer.at + 400 - Date.now()));
      if (body.action === "click") xdo(slot, ["click", "1"]);
      else if (body.action === "dblclick") xdo(slot, ["click", "--repeat", "2", "--delay", "80", "1"]);
      else if (body.action === "right") xdo(slot, ["click", "3"]);
      else if (body.action === "drag") {
        // Press here, move in steps to (toX, toY) and let go there, as a hand drags a slider's thumb.
        const tx = Math.round(Number(body.toX)), ty = Math.round(Number(body.toY));
        xdo(slot, ["mousedown", "1"]);
        for (let i = 1; i <= 8; i++) { xdo(slot, ["mousemove", "--sync", String(Math.round(x + (tx - x) * i / 8)), String(Math.round(y + (ty - y) * i / 8))]); await sleep(30); }
        xdo(slot, ["mouseup", "1"]);
        slot.pointer = { x: tx, y: ty, at: Date.now() };
      }
      else if (body.action === "wheel") xdo(slot, ["click", "--repeat", String(Math.min(20, Math.max(1, Math.round(Math.abs(Number(body.dy) || 1) / 50)))), Number(body.dy) > 0 ? "5" : "4"]);
      return json({ ok: true });
    }
    case "/api/key": {
      // A character typed without Ctrl, Alt or Super is typed as itself: by its key alone, "S" and "~" lost their Shift.
      const shortcut = body.ctrl || body.alt || body.meta || [...slot.held].some((h) => /^(ctrl|control|alt|super|meta)/i.test(h));
      if (typeof body.key === "string" && [...body.key].length === 1 && !shortcut) {
        if (body.type === "down") xdo(slot, ["type", "--delay", "0", "--", body.key]);
        return json({ ok: true });
      }
      const k = keysym(String(body.code ?? ""), String(body.key ?? ""));
      if (!k) {
        if (body.type === "down" && typeof body.key === "string" && body.key.length === 1) xdo(slot, ["type", "--delay", "0", body.key]);
        return json({ ok: true });
      }
      if (body.type === "down") { xdo(slot, ["keydown", k]); }
      else xdo(slot, ["keyup", k]);
      return json({ ok: true });
    }
    case "/api/fill": {
      const x = Math.round(Number(body.x)), y = Math.round(Number(body.y));
      if (slot.pointer?.x !== x || slot.pointer?.y !== y) { xdo(slot, ["mousemove", "--sync", String(x), String(y)]); slot.pointer = { x, y, at: Date.now() }; }
      await sleep(Math.max(0, slot.pointer.at + 400 - Date.now()));
      xdo(slot, ["click", "1"]);
      await sleep(120);
      xdo(slot, ["key", "ctrl+a"]);
      xdo(slot, ["key", "BackSpace"]);
      const value = String(body.value ?? "");
      // Typed without holding up the bridge, at a typist's pace, so the screens taken meanwhile show what the app does
      // while a question is being typed (such as "Searching…").
      if (value) {
        await Bun.spawn(["xdotool", "type", "--delay", "40", "--", value], { env: { ...process.env, ...slot.env }, stdout: "ignore", stderr: "ignore" }).exited;
        slot.shot = null; slot.version++;
      }
      return json({ ok: true });
    }
    case "/api/hold": {
      const keys = chord(String(body.keys ?? ""));
      if (!keys.length) { slot.status = "Name the keys first, such as ctrl+v"; return json({ ok: false }); }
      if (body.action === "down") { for (const k of keys) { xdo(slot, ["keydown", k]); slot.held.add(k); } }
      else if (body.action === "up") {
        // A key held down here never repeats, as a real one does, so a person never holds a letter on its own past a
        // moment: letting go of a modifier lets go of the other keys still held first (ctrl after ctrl+v lets go of v).
        const MODIFIERS = new Set(["ctrl", "shift", "alt", "super", "ISO_Level3_Shift"]);
        const first = keys.some((k) => MODIFIERS.has(k)) ? [...slot.held].filter((k) => !MODIFIERS.has(k) && !keys.includes(k)) : [];
        for (const k of [...first, ...[...keys].reverse()]) { xdo(slot, ["keyup", k]); slot.held.delete(k); }
      }
      else xdo(slot, ["key", keys.join("+")]);
      slot.status = body.action === "down" ? `Holding ${keys.join("+")}` : body.action === "up" ? `Let go of ${keys.join("+")}` : `Tapped ${keys.join("+")}`;
      return json({ ok: true });
    }
    case "/api/tool": {
      const tool = (config.tools ?? []).find((t) => t.name === body.name);
      if (!tool) return json({ error: `no tool ${body.name}` }, 404);
      const inputs: string[] = Array.isArray(body.inputs) ? body.inputs.map(String) : [];
      const env: Record<string, string> = { ...slot.env, AIL_STATE: join(slot.dir, "state"), AIL_ROOT: root };
      inputs.forEach((v, i) => { env[`INPUT${i + 1}`] = v; });
      const r = sh(tool.run, env, 60000);
      if (r.ok && tool.restart) {
        slot.resetting = resetApp(slot, true).finally(() => { slot.resetting = null; });
        await slot.resetting;
      }
      // All of what the tool said, line after line: what it found out is often several lines (the clipboard's files).
      const said = r.out.split("\n").map((l) => l.trim()).filter(Boolean).join(" · ");
      // Each run is counted, so a second run of the same tool shows as new, not as the last one's status still there.
      slot.runs = (slot.runs ?? 0) + 1;
      slot.status = `Run ${slot.runs}, ${tool.name}: ${r.ok ? "done" : "failed"}${said ? ` (${said.length > 1200 ? `${said.slice(0, 1200)}…` : said})` : ""}`;
      slot.shot = null;
      slot.version++;
      return json({ ok: r.ok, out: r.out });
    }
  }
  return json({ error: "not found" }, 404);
}

async function main() {
  if (config.build) {
    log(`building: ${config.build}`);
    const r = sh(config.build, {}, 900000);
    if (!r.ok) { console.error(r.out); process.exit(1); }
  }
  mkdirSync(base, { recursive: true });
  for (let i = 0; i < SLOTS; i++) {
    const n = (config.firstDisplay ?? 110) + (ISOLATED ? 100 + (PORT % 100) : 0) + i;
    slots.push({ id: i, display: `:${n}`, dir: join(base, String(i)), env: {}, procs: [], app: null, atspi: null, atspiQueue: [], atspiBuffer: "", session: null, seen: 0, state: "starting", detail: "", held: new Set(), version: 0, shot: null, status: "", resetting: null });
  }
  const stopAll = () => { for (const s of slots) { kill(s.app); kill(s.atspi); for (const p of s.procs) kill(p); sh(`kill $(cat ${JSON.stringify(join(s.dir, "tray", "panel.pid"))} ${JSON.stringify(join(s.dir, "tray", "dbus.pid"))} 2>/dev/null) 2>/dev/null; true`, {}); } process.exit(0); };
  process.on("SIGTERM", stopAll);
  process.on("SIGINT", stopAll);
  process.on("SIGHUP", stopAll);
  Bun.serve({ port: PORT, hostname: "127.0.0.1", idleTimeout: 120, fetch: serve });
  log(`serving http://127.0.0.1:${PORT}/ with ${SLOTS} desktop(s) of ${W}×${H}`);
  for (const s of slots) {
    await startDesktop(s);
    void reset(s);
    await sleep(2000);
  }
}

await main();
