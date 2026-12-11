# TextDocuments · a web page is read without its markup

✅ **Holds.** Searching "jellyfish at the aquarium" lists qx7r.html (1 result, 0.77) with the passage "Aquarium visit 5294 The jellyfish tank glows blue in the dark." under its name. The details repeat that passage under "Why it matched" and "Preview". Neither "crimson" nor "trackingPixel" appears anywhere in the launcher: not in the result, the match reason or the preview. They appear only in the desktop tool's Contents box, which is outside the app.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a web page is read without its markup
Given a web page with a style "color: crimson", a script "trackingPixel" and the heading "Aquarium visit <code>"
over "The jellyfish tank glows blue in the dark."
When the user searches for "jellyfish at the aquarium"
Then the page is listed with its passage
And neither "crimson" nor "trackingPixel" is shown anywhere
```

**Test data**

- typed “Documents/qx7r.html” into “Path in the home folder, such as Docume…”
- typed “&lt;html&gt;&lt;head&gt;&lt;style&gt;body { color: crimso…” into “Contents”
- typed “jellyfish at the aquarium” into “Search files by meaning”
- a web page ~/Documents/qx7r.html with the style "body { color: crimson; }", a script "var trackingPixel = 1;", the heading "Aquarium visit 5294" and the paragraph "The jellyfish tank glows blue in the dark."

**Steps** (5)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Documents/qx7r.html” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Documents/qx7r.html” into “Path in the home folder, such as Docume…”">

2. before: type “&lt;html&gt;&lt;head&gt;&lt;style&gt;body { color: crimso…” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “&lt;html&gt;&lt;head&gt;&lt;style&gt;body { color: crimso…” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: type “jellyfish at the aquarium” into “Search files by meaning”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “jellyfish at the aquarium” into “Search files by meaning”">

5. before: wait 2 s<br>
   <img src="step-05.png" width="320" alt="step 5: before: wait 2 s">

**The screen it ended on**

<img src="final.png" width="480" alt="a web page is read without its markup: the final screen">
