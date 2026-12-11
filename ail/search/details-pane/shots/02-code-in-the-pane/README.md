# DetailsPane · code in the pane

✅ **Holds.** sort.py is the chosen result (highlighted in the list; the pane shows "sort.py", "PY · 312 B · Modified Today 13:40"). Its Preview is set in a fixed-width font, and the lines keep the file's indentation: the docstring and "result = list(values)" sit one level in, "for j in range…" two levels, "if result[j] &gt; result[j + 1]:" three and the swap four, with "return result" back at one level.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: code in the pane
Given "sort.py" is the chosen result
Then its preview is in a fixed-width font, indented as in the file
```

**Test data**

- typed “Documents/sort.py” into “Path in the home folder, such as Docume…”
- typed “def sort_numbers(values):
    """Sort a…” into “Contents”
- typed “sort a list of numbers python” into “Search files by meaning”
- ~/Documents/sort.py, a 312-byte indented Python sort_numbers function, saved and indexed before the search "sort a list of numbers python"

**Steps** (5)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/sort.py” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/sort.py” into “Path in the home folder, such as Docume…”">

3. after: type “def sort_numbers(values):
    """Sort a…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “def sort_numbers(values):
    &quot;&quot;&quot;Sort a…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “sort a list of numbers python” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “sort a list of numbers python” into “Search files by meaning”">

**The screen it ended on**, after: wait 3 s

<img src="final.png" width="512" alt="code in the pane: the final screen">
