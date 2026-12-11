# MailAndNotebooks · a notebook is searched by its cells, not their output

✅ **Holds.** Searching "teaching a computer to recognise cats" lists cat-training.ipynb (0.81). Its passage reads "# Training TRN-4821: a neural network that recognises cats model.fit(images, labels)". The same text appears in "Why it matched" and the Preview. The output's code "OUT-9375" ("accuracy report OUT-9375") is not shown anywhere in the launcher.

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
- typed “{"cells":[{"cell_type":"markdown","meta…” into “Contents”
- typed “teaching a computer to recognise cats” into “Search files by meaning”
- a notebook ~/Documents/cat-training.ipynb with a Markdown cell "# Training TRN-4821: a neural network that recognises cats" and a code cell "model.fit(images, labels)" whose stdout output is "accuracy report OUT-9375"

**Steps** (5)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Documents/cat-training.ipynb” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Documents/cat-training.ipynb” into “Path in the home folder, such as Docume…”">

2. before: type “{"cells":[{"cell_type":"markdown","meta…” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “{&quot;cells&quot;:[{&quot;cell_type&quot;:&quot;markdown&quot;,&quot;meta…” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: type “teaching a computer to recognise cats” into “Search files by meaning”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “teaching a computer to recognise cats” into “Search files by meaning”">

5. before: wait 3 s<br>
   <img src="step-05.png" width="320" alt="step 5: before: wait 3 s">

**The screen it ended on**

<img src="final.png" width="480" alt="a notebook is searched by its cells, not their output: the final screen">
