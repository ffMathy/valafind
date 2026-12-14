# DetailsPane · code in the pane

✅ **Holds.** With sort.py as the chosen (and only) result, the Preview panel shows its text in a fixed-width font, indented as in the file: 'def bubble_sort(items):' at the left, 'n = len(items)' and 'for i in range(n):' one level in, 'for j in range(n - i - 1):' two, 'if items[j] &gt; items[j + 1]:' three, the swap four, and 'return items' back at one level.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: code in the pane
Given "sort.py" is the chosen result
Then its preview is in a fixed-width font, indented as in the file
```

**Test data**

- typed “Code/sort.py” into “Path in the home folder, such as Docume…”
- typed “def bubble_sort(items):
    n = len(ite…” into “Contents”
- typed “bubble sort a list of items” into “Search files by meaning”
- a Python file ~/Code/sort.py with an indented bubble_sort function, saved and indexed (footer 'Up to date'), found by searching 'bubble sort a list of items'

**Steps** (5)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Code/sort.py” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Code/sort.py” into “Path in the home folder, such as Docume…”">

3. after: type “def bubble_sort(items):
    n = len(ite…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “def bubble_sort(items):
    n = len(ite…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “bubble sort a list of items” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “bubble sort a list of items” into “Search files by meaning”">

**The screen it ended on**, after: wait 2 s

<img src="final.png" width="512" alt="code in the pane: the final screen">
