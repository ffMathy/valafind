# DetailsPane · code in the pane

✅ **Holds.** sort.py is the chosen (highlighted) result. Its Preview panel shows the code in a fixed-width font. The indentation matches the file: the docstring and "result = list(numbers)" are indented one level under "def sort_numbers(numbers):", "for j in range(...)" sits inside "for i", "if result[j] &gt; result[j + 1]:" is one level deeper, and the swap line is deeper again. "return result" is back at the function body's level.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: code in the pane
Given "sort.py" is the chosen result
Then its preview is in a fixed-width font, indented as in the file
```

**Test data**

- typed “Documents/sort.py” into “Path in the home folder, such as Docume…”
- typed “def sort_numbers(numbers):
    """Sort …” into “Contents”
- typed “sort a list of numbers” into “Search files by meaning”
- typed “sort numbers in python” into “Search files by meaning”
- a Python file ~/Documents/sort.py (314 B) with an indented bubble-sort function sort_numbers, saved and indexed before searching "sort numbers in python"

**Steps** (6)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/sort.py” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/sort.py” into “Path in the home folder, such as Docume…”">

3. after: type “def sort_numbers(numbers):
    """Sort …” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “def sort_numbers(numbers):
    &quot;&quot;&quot;Sort …” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “sort a list of numbers” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “sort a list of numbers” into “Search files by meaning”">

6. after: wait 3 s<br>
   <img src="step-06.png" width="512" alt="step 6: after: wait 3 s">

**The screen it ended on**, after: wait 2 s

<img src="final.png" width="512" alt="code in the pane: the final screen">
