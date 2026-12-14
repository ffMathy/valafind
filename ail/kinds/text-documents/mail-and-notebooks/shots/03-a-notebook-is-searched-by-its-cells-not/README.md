# MailAndNotebooks · a notebook is searched by its cells, not their output

✅ **Holds.** Searching "teaching a computer to recognise cats" lists cat-training.ipynb (0.81). Its passage reads "# Training TRN-4417: a neural network that recognises cats model.fit(images, labels)". The same text appears in "Why it matched" and the Preview. The output's code OUT-9083 ("accuracy report") is not shown in the list, the details or the preview.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a notebook is searched by its cells, not their output
Given a notebook with a Markdown cell "# Training <code>: a neural network that recognises cats", a code cell
"model.fit(images, labels)" and that cell's output "accuracy report <other code>"
When the user searches for "teaching a computer to recognise cats"
Then the notebook is listed with its passage
And the output's code is not shown anywhere
```

**Test data**

- typed “Documents/cat-training.ipynb” into “Path in the home folder, such as Docume…”
- typed “{"cells": [{"cell_type": "markdown", "m…” into “Contents”
- typed “teaching a computer to recognise cats” into “Search files by meaning”
- ~/Documents/cat-training.ipynb: a notebook with a Markdown cell "# Training TRN-4417: a neural network that recognises cats", a code cell "model.fit(images, labels)" and that cell's stdout output "accuracy report OUT-9083"

**Steps** (6)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/cat-training.ipynb” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/cat-training.ipynb” into “Path in the home folder, such as Docume…”">

3. after: type “{"cells": [{"cell_type": "markdown", "m…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “{&quot;cells&quot;: [{&quot;cell_type&quot;: &quot;markdown&quot;, &quot;m…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: wait 4 s<br>
   <img src="step-05.png" width="512" alt="step 5: after: wait 4 s">

6. after: type “teaching a computer to recognise cats” into “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “teaching a computer to recognise cats” into “Search files by meaning”">

**The screen it ended on**, after: wait 1.5 s

<img src="final.png" width="512" alt="a notebook is searched by its cells, not their output: the final screen">
