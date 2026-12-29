# TextDocuments · a web page is read without its markup

✅ **Holds.** Searching "jellyfish at the aquarium" lists zz-4417.html with the passage "Aquarium visit QX7381 The jellyfish tank glows blue in the dark." The list row, "Why it matched" and the Preview show only that text; neither "crimson" nor "trackingPixel" appears anywhere in the app.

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

- typed “Documents/zz-4417.html” into “Path in the home folder, such as Docume…”
- typed “&lt;!DOCTYPE html&gt;&lt;html&gt;&lt;head&gt;&lt;style&gt;h1 { …” into “Contents”
- typed “jellyfish at the aquarium” into “Search files by meaning”
- a web page ~/Documents/zz-4417.html with the style "color: crimson", a script "var trackingPixel = 1;", the heading "Aquarium visit QX7381" and the paragraph "The jellyfish tank glows blue in the dark."

**Steps** (5)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/zz-4417.html” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/zz-4417.html” into “Path in the home folder, such as Docume…”">

3. after: type “&lt;!DOCTYPE html&gt;&lt;html&gt;&lt;head&gt;&lt;style&gt;h1 { …” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “&lt;!DOCTYPE html&gt;&lt;html&gt;&lt;head&gt;&lt;style&gt;h1 { …” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “jellyfish at the aquarium” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “jellyfish at the aquarium” into “Search files by meaning”">

**The screen it ended on**, after: wait 3 s

<img src="final.png" width="512" alt="a web page is read without its markup: the final screen">
