# DetailsPane · code in the pane

✅ **Holds.** sort.py is the chosen (highlighted) result, and its Preview panel is in a fixed-width font. "def sort_numbers(numbers):" starts at the left edge. The docstring, "items = list(numbers)" and "return items" are indented one level, "for j" two levels, "if items[j] &gt; items[j + 1]:" three, and the swap line four, as in the saved file.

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
- typed “Documents/sort.py” into “Path in the home folder, such as Docume…”
- typed “def sort_numbers(numbers):
    """Sort …” into “Contents”
- typed “bubble sort a list of numbers” into “Search files by meaning”
- ~/Documents/sort.py, a bubble-sort Python function with 4-space indentation, saved and indexed (footer "Up to date")

**Steps** (6)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Copy a sample file” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Copy a sample file” in “Tool to run”">

3. after: choose “Save a text file” in “Tool to run”<br>
   <img src="step-03.png" width="512" alt="step 3: after: choose “Save a text file” in “Tool to run”">

4. after: type “Documents/sort.py” into “Path in the home folder, such as Docume…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Documents/sort.py” into “Path in the home folder, such as Docume…”">

5. after: type “def sort_numbers(numbers):
    """Sort …” into “Contents”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “def sort_numbers(numbers):
    &quot;&quot;&quot;Sort …” into “Contents”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

**The screen it ended on**, after: type “bubble sort a list of numbers” into “Search files by meaning”

<img src="final.png" width="512" alt="code in the pane: the final screen">
