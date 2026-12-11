# TextDocuments · a web page is read without its markup

✅ **Holds.** Searching "jellyfish at the aquarium" lists zx81q.html with the passage "Aquarium visit QX7342 The jellyfish tank glows blue in the dark.". The same text appears under "Why it matched" and in the Preview. Neither "crimson" nor "trackingPixel" appears anywhere in the launcher's list, details or preview.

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
- ~/Documents/zx81q.html: a web page with a style "color: crimson", a script "var trackingPixel = 1", a comment, the heading "Aquarium visit QX7342" and the paragraph "The jellyfish tank glows blue in the dark."

**Steps** (5)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Documents/zx81q.html” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Documents/zx81q.html” into “Path in the home folder, such as Docume…”">

2. before: type “&lt;html&gt;&lt;head&gt;&lt;style&gt;body { color: crimso…” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “&lt;html&gt;&lt;head&gt;&lt;style&gt;body { color: crimso…” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: wait 3 s<br>
   <img src="step-04.png" width="320" alt="step 4: before: wait 3 s">

5. before: wait 2 s<br>
   <img src="step-05.png" width="320" alt="step 5: before: wait 2 s">

**The screen it ended on**

<img src="final.png" width="480" alt="a web page is read without its markup: the final screen">
