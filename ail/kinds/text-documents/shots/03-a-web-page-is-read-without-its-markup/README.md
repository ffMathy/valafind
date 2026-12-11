# TextDocuments · a web page is read without its markup

✅ **Holds.** After the search "jellyfish at the aquarium", the launcher lists page-x91.html (1 result) with the passage "Visit Aquarium visit QZ47 The jellyfish tank glows blue in the dark." The same text appears under "Why it matched" and in the Preview. Neither "crimson" nor "trackingPixel" appears anywhere in the Valafind window. The style, script and comment are left out.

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

- typed “Documents/page-x91.html” into “Path in the home folder, such as Docume…”
- typed “&lt;!DOCTYPE html&gt;&lt;html&gt;&lt;head&gt;&lt;title&gt;Visit…” into “Contents”
- typed “jellyfish at the aquarium” into “Search files by meaning”
- ~/Documents/page-x91.html: a web page with the title "Visit", a style "color: crimson", a script "var trackingPixel = 1;", a comment, the heading "Aquarium visit QZ47" and the paragraph "The jellyfish tank glows blue in the dark."

**Steps** (7)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/page-x91.html” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/page-x91.html” into “Path in the home folder, such as Docume…”">

3. after: type “&lt;!DOCTYPE html&gt;&lt;html&gt;&lt;head&gt;&lt;title&gt;Visit…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “&lt;!DOCTYPE html&gt;&lt;html&gt;&lt;head&gt;&lt;title&gt;Visit…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “jellyfish at the aquarium” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “jellyfish at the aquarium” into “Search files by meaning”">

6. after: wait 5 s<br>
   <img src="step-06.png" width="512" alt="step 6: after: wait 5 s">

7. after: type “jellyfish at the aquarium” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “jellyfish at the aquarium” into “Search files by meaning”">

**The screen it ended on**, after: wait 10 s

<img src="final.png" width="512" alt="a web page is read without its markup: the final screen">
