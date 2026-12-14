# TextDocuments · a web page is read without its markup

✅ **Holds.** The search for "jellyfish at the aquarium" lists qz-881.html (match 0.79) with the passage "Aquarium visit AQ-7731 The jellyfish tank glows blue in the dark." under its name. The same passage appears under "Why it matched", and the Preview shows only "Aquarium visit AQ-7731 / The jellyfish tank glows blue in the dark." Neither "crimson" nor "trackingPixel" appears anywhere in the launcher. The HTML is only visible in the test tool's Contents box, which is outside the app.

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

- typed “Documents/qz-881.html” into “Path in the home folder, such as Docume…”
- typed “&lt;html&gt;&lt;head&gt;&lt;style&gt;body { color: crimso…” into “Contents”
- typed “jellyfish at the aquarium” into “Search files by meaning”
- ~/Documents/qz-881.html: a web page with a style "color: crimson", a script defining trackingPixel, the heading "Aquarium visit AQ-7731" and the paragraph "The jellyfish tank glows blue in the dark."

**Steps** (5)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/qz-881.html” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/qz-881.html” into “Path in the home folder, such as Docume…”">

3. after: type “&lt;html&gt;&lt;head&gt;&lt;style&gt;body { color: crimso…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “&lt;html&gt;&lt;head&gt;&lt;style&gt;body { color: crimso…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: wait 5 s<br>
   <img src="step-05.png" width="512" alt="step 5: after: wait 5 s">

**The screen it ended on**, after: type “jellyfish at the aquarium” into “Search files by meaning”

<img src="final.png" width="512" alt="a web page is read without its markup: the final screen">
