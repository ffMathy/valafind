# TextDocuments · a web page is read without its markup

✅ **Holds.** Searching "jellyfish at the aquarium" lists zx41.html (1 result, 0.79) with the passage "Aquarium visit AQV-5813 The jellyfish tank glows blue in the dark." under its name. The same text appears under "Why it matched" and in the Preview. Neither "crimson" nor "trackingPixel" appears anywhere in the Valafind window: not in the list, the details or the preview. They appear only in the desktop tool's Contents box, outside the app, where the file was written.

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

- typed “Documents/zx41.html” into “Path in the home folder, such as Docume…”
- typed “&lt;html&gt;&lt;head&gt;&lt;style&gt;body { color: crimso…” into “Contents”
- typed “jellyfish at the aquarium” into “Search files by meaning”
- a web page ~/Documents/zx41.html with a style "body { color: crimson; }", a script "var trackingPixel = 1;", the heading "Aquarium visit AQV-5813" and the paragraph "The jellyfish tank glows blue in the dark."

**Steps** (8)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Documents/zx41.html” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Documents/zx41.html” into “Path in the home folder, such as Docume…”">

2. before: type “&lt;html&gt;&lt;head&gt;&lt;style&gt;body { color: crimso…” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “&lt;html&gt;&lt;head&gt;&lt;style&gt;body { color: crimso…” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: type “jellyfish at the aquarium” into “Search files by meaning”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “jellyfish at the aquarium” into “Search files by meaning”">

5. 👁 watched, 1 s after type “jellyfish at the aquarium” into “Search files by meaning”<br>
   <img src="step-05.png" width="320" alt="step 5: 👁 watched, 1 s after type “jellyfish at the aquarium” into “Search files by meaning”">

6. 👁 watched, 2 s after type “jellyfish at the aquarium” into “Search files by meaning”<br>
   <img src="step-06.png" width="320" alt="step 6: 👁 watched, 2 s after type “jellyfish at the aquarium” into “Search files by meaning”">

7. 👁 watched, 3.1 s after type “jellyfish at the aquarium” into “Search files by meaning”<br>
   <img src="step-07.png" width="320" alt="step 7: 👁 watched, 3.1 s after type “jellyfish at the aquarium” into “Search files by meaning”">

8. 👁 watched, 4.1 s after type “jellyfish at the aquarium” into “Search files by meaning”<br>
   <img src="step-08.png" width="320" alt="step 8: 👁 watched, 4.1 s after type “jellyfish at the aquarium” into “Search files by meaning”">

**The screen it ended on**

<img src="final.png" width="480" alt="a web page is read without its markup: the final screen">
