# TextDocuments · a web page is read without its markup

✅ **Holds.** Searching "jellyfish at the aquarium" lists zx81q.html with the passage "Aquarium visit AQ4729 The jellyfish tank glows blue in the dark." It shows under the name, again under "Why it matched", and in the Preview. Nowhere in the Valafind window shows "crimson" or "trackingPixel". They appear only in the desktop tool's Contents box, outside the app, where the file was written.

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

- typed “Documents/zx81q.html” into “Path in the home folder, such as Docume…”
- typed “&lt;html&gt;&lt;head&gt;&lt;style&gt;body { color: crimso…” into “Contents”
- typed “jellyfish at the aquarium” into “Search files by meaning”
- ~/Documents/zx81q.html: a web page with a style "color: crimson", a script setting up "trackingPixel", a comment, the heading "Aquarium visit AQ4729" and the paragraph "The jellyfish tank glows blue in the dark."

**Steps** (6)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/zx81q.html” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/zx81q.html” into “Path in the home folder, such as Docume…”">

3. after: type “&lt;html&gt;&lt;head&gt;&lt;style&gt;body { color: crimso…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “&lt;html&gt;&lt;head&gt;&lt;style&gt;body { color: crimso…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: wait 5 s<br>
   <img src="step-05.png" width="512" alt="step 5: after: wait 5 s">

6. after: type “jellyfish at the aquarium” into “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “jellyfish at the aquarium” into “Search files by meaning”">

**The screen it ended on**, after: wait 3 s

<img src="final.png" width="512" alt="a web page is read without its markup: the final screen">
