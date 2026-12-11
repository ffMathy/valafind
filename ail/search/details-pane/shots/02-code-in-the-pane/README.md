# DetailsPane · code in the pane

✅ **Holds.** sort.py is the chosen result (the pane shows "sort.py", "~/Code", "PY · 266 B · Modified Today 08:04"). Its Preview panel shows the code in a fixed-width font, indented as in the file: "def bubble_sort(items):" flush left, the docstring, "n = len(items)" and "for i in range(n):" one level in, "for j in range(n - i - 1):" two levels, "if items[j] &gt; items[j + 1]:" three, the swap four, and "return items" back at one level.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: code in the pane
Given "sort.py" is the chosen result
Then its preview is in a fixed-width font, indented as in the file
```

**Test data**

- chose “Copy a sample file” in “Tool to run”
- chose “Save a text file” in “Tool to run”
- typed “Code/sort.py” into “Path in the home folder, such as Docume…”
- typed “def bubble_sort(items):
    """Sort a l…” into “Contents”
- typed “python function that sorts a list” into “Search files by meaning”
- a text file ~/Code/sort.py holding an indented Python bubble_sort function, saved and indexed ("Up to date") before searching "python function that sorts a list"

**Steps** (7)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: choose “Copy a sample file” in “Tool to run”<br>
   <img src="step-01.png" width="320" alt="step 1: before: choose “Copy a sample file” in “Tool to run”">

2. before: choose “Save a text file” in “Tool to run”<br>
   <img src="step-02.png" width="320" alt="step 2: before: choose “Save a text file” in “Tool to run”">

3. before: type “Code/sort.py” into “Path in the home folder, such as Docume…”<br>
   <img src="step-03.png" width="320" alt="step 3: before: type “Code/sort.py” into “Path in the home folder, such as Docume…”">

4. before: type “def bubble_sort(items):
    """Sort a l…” into “Contents”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “def bubble_sort(items):
    &quot;&quot;&quot;Sort a l…” into “Contents”">

5. before: click “Run tool”<br>
   <img src="step-05.png" width="320" alt="step 5: before: click “Run tool”">

6. before: type “python function that sorts a list” into “Search files by meaning”<br>
   <img src="step-06.png" width="320" alt="step 6: before: type “python function that sorts a list” into “Search files by meaning”">

7. before: wait 3 s<br>
   <img src="step-07.png" width="320" alt="step 7: before: wait 3 s">

**The screen it ended on**

<img src="final.png" width="480" alt="code in the pane: the final screen">
