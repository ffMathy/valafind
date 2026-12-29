# DetailsPane · code in the pane

✅ **Holds.** sort.py is the chosen result (its row is highlighted and the pane is headed "sort.py", "PY · 329 B"). Its Preview is in a fixed-width font, and the lines are indented as in the saved file: the docstring, "for i" and "return numbers" at 4 spaces, "for j" at 8, "if" at 12 and the swap line at 16, with "def" and "print" at the margin. Long lines only wrap at the pane's width.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: code in the pane
Given "sort.py" is the chosen result
Then its preview is in a fixed-width font, indented as in the file
```

**Test data**

- typed “Documents/sort.py” into “Path in the home folder, such as Docume…”
- typed “def bubble_sort(numbers):
    """Sort a…” into “Contents”
- chose “Show a file of the home folder” in “Tool to run”
- typed “Documents/sort.py” into “Path in the home folder, such as .confi…”
- typed “sort a list of numbers” into “Search files by meaning”
- a Python file ~/Documents/sort.py (329 B) with a bubble_sort function indented by 4, 8, 12 and 16 spaces
- the search "sort a list of numbers", which found sort.py as its only result

**Steps** (7)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/sort.py” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/sort.py” into “Path in the home folder, such as Docume…”">

3. after: type “def bubble_sort(numbers):
    """Sort a…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “def bubble_sort(numbers):
    &quot;&quot;&quot;Sort a…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: choose “Show a file of the home folder” in “Tool to run”<br>
   <img src="step-05.png" width="512" alt="step 5: after: choose “Show a file of the home folder” in “Tool to run”">

6. after: type “Documents/sort.py” into “Path in the home folder, such as .confi…”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Documents/sort.py” into “Path in the home folder, such as .confi…”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

**The screen it ended on**, after: type “sort a list of numbers” into “Search files by meaning”

<img src="final.png" width="512" alt="code in the pane: the final screen">
