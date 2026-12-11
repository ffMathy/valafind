# Reads what a desktop shows through its accessibility tree (AT-SPI), for the AIL desktop bridge
# (scripts/ail/desktop-bridge.ts). It reads one command per line on stdin and answers each with one line of JSON:
#   tree     every element that is showing, in screen coordinates:
#            [{"role", "name", "text", "value", "x", "y", "w", "h", "states": [...], "app", "depth"}]
# Run it with the system Python, which has the AT-SPI bindings (sudo apt-get install -y python3-pyatspi at-spi2-core):
#   DISPLAY=:97 DBUS_SESSION_BUS_ADDRESS=... /usr/bin/python3 -I scripts/ail/atspi.py
import json
import re
import sys

import pyatspi

# Elements whose name is only the class of the control that draws them (Avalonia names an unnamed one after its type).
TYPE_NAME = re.compile(r"^[A-Z][A-Za-z0-9]*$")
# A list item bound to a view model without a name of its own is named after the model's type: Shapeshifter.Desktop.ViewModels.X.
DOTTED_TYPE = re.compile(r"^[A-Z][\w`]*(\.[A-Z][\w`]*){2,}(\[.*\])?$")  # three capitalised parts or more: "lease_alpha.txt" is a name
CONTROL_TYPES = {"TextBox", "TextBlock", "SelectableTextBlock", "Button", "ToggleButton", "RepeatButton", "CheckBox",
                 "RadioButton", "ComboBox", "ComboBoxItem", "ListBox", "ListBoxItem", "ItemsControl", "ContentControl",
                 "ContentPresenter", "Image", "Border", "Grid", "StackPanel", "DockPanel", "Panel", "Canvas", "Viewbox",
                 "ScrollViewer", "ScrollContentPresenter", "ScrollBar", "Slider", "ProgressBar", "Menu", "MenuItem",
                 "ContextMenu", "TabControl", "TabItem", "Expander", "ToggleSwitch", "Separator", "Path", "Rectangle",
                 "Ellipse", "Label", "HyperlinkButton", "NumericUpDown", "ButtonSpinner", "Window", "Popup", "PopupRoot",
                 "OverlayPopupHost", "ToolTip", "VisualLayerManager", "WindowChrome", "WrapPanel", "UniformGrid",
                 "LayoutTransformControl", "TransitioningContentControl", "Carousel", "TreeView", "TreeViewItem",
                 "DataGrid", "SplitView", "SplitButton", "DropDownButton", "AutoCompleteBox", "CalendarDatePicker",
                 "DatePicker", "TimePicker", "MaskedTextBox", "Thumb", "Track", "AccessText", "Run", "InlineUIContainer"}
STRUCTURE = {"panel", "filler", "unknown", "redundant object", "layered pane", "scroll pane", "viewport", "invalid",
             "section", "grouping", "split pane", "root pane", "glass pane", "option pane", "desktop frame"}
STATES = {
    pyatspi.STATE_FOCUSED: "focused", pyatspi.STATE_CHECKED: "checked", pyatspi.STATE_SELECTED: "selected",
    pyatspi.STATE_EXPANDED: "expanded", pyatspi.STATE_EDITABLE: "editable", pyatspi.STATE_PRESSED: "pressed",
    pyatspi.STATE_SENSITIVE: "sensitive", pyatspi.STATE_MULTI_LINE: "multiline", pyatspi.STATE_ACTIVE: "active",
}
MAX = 1500


def text_of(acc):
    try:
        t = acc.queryText()
        return t.getText(0, min(t.characterCount, 2000))
    except Exception:
        return None


def value_of(acc):
    try:
        v = acc.queryValue()
        return {"now": v.currentValue, "min": v.minimumValue, "max": v.maximumValue}
    except Exception:
        return None


def tree():
    out = []
    desktop = pyatspi.Registry.getDesktop(0)
    # libatspi caches names, states and children until the app announces a change, and Avalonia does not announce
    # every one (a title shown in place of another kept its old text and state): read every app afresh.
    for app in desktop:
        try:
            app.clear_cache()
        except Exception:
            pass

    # Each element is cut to what holds it: a list reports all its rows, those scrolled out of its view too, at
    # their places below or above it, where they would cover what the window shows there.
    def walk(acc, app, depth, win, clip=None):
        if len(out) >= MAX or depth > 60:
            return
        try:
            states = acc.getState()
            if not states.contains(pyatspi.STATE_SHOWING):
                return
            role = acc.getRoleName()
            name = acc.name or ""
            x, y, w, h = acc.queryComponent().getExtents(pyatspi.DESKTOP_COORDS)
        except Exception:
            return
        if clip is not None and w > 0 and h > 0:
            cx0, cy0, cx1, cy1 = clip
            x0, y0, x1, y1 = max(x, cx0), max(y, cy0), min(x + w, cx1), min(y + h, cy1)
            if x1 - x0 <= 0 or y1 - y0 <= 0:
                return
            x, y, w, h = x0, y0, x1 - x0, y1 - y0
        inner = (x, y, x + w, y + h) if w > 0 and h > 0 else clip
        structural = role in STRUCTURE and (not name or TYPE_NAME.match(name))
        if not structural and w > 0 and h > 0:
            entry = {"role": role, "name": "" if name in CONTROL_TYPES or DOTTED_TYPE.match(name) or (role in STRUCTURE and TYPE_NAME.match(name)) else name,
                     "x": x, "y": y, "w": w, "h": h, "app": app, "depth": depth, "win": win,
                     "states": [s for k, s in STATES.items() if states.contains(k)]}
            # A label whose words are runs (a file name with the question's words in bold) has no name, only text.
            if role in ("text", "entry", "password text", "paragraph", "terminal", "document text", "editbar") or (role == "label" and not entry["name"]):
                entry["text"] = text_of(acc)
            if role in ("slider", "spin button", "progress bar", "scroll bar"):
                entry["value"] = value_of(acc)
            out.append(entry)
        try:
            children = list(acc)
        except Exception:
            children = []
        for child in children:
            if child is not None:
                walk(child, app, depth + 1, win, inner)

    win = 0
    for app in desktop:
        if app is None:
            continue
        try:
            name = app.name or ""
            for window in app:
                if window is not None:
                    win += 1
                    walk(window, name, 0, win)
        except Exception:
            continue
    return out


for line in sys.stdin:
    command = line.strip()
    try:
        if command == "tree":
            print(json.dumps(tree()), flush=True)
        else:
            print(json.dumps({"error": f"unknown command {command!r}"}), flush=True)
    except Exception as e:  # a dying app can fail a read: answer, and keep serving
        print(json.dumps({"error": str(e)}), flush=True)
