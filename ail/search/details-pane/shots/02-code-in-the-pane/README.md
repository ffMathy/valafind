# DetailsPane · code in the pane

✅ **Holds.** sort.py is the chosen result and the pane shows it. Its preview is in a fixed-width font, unlike the proportional font of the rest of the pane, and is indented as in the file: the body at 4 spaces, 'for j' at 8, 'if' at 12, the swap at 16, 'return numbers' back at 4, and print at 4 under 'if __name__'. Long lines only wrap at the panel's edge.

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
- typed “def bubble_sort(numbers):
    """Sort a…” into “Contents”
- chose “Show a file of the home folder” in “Tool to run”
- typed “Documents/sort.py” into “Path in the home folder, such as .confi…”
- typed “sort a list of numbers in python” into “Search files by meaning”
- ~/Documents/sort.py: a 363 B Python bubble sort with 4-space nested indentation, saved and indexed (footer "Up to date") before the search
- search "sort a list of numbers in python", which gave sort.py as the only, chosen result (0.80)

**Steps** (10)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Copy a sample file” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Copy a sample file” in “Tool to run”">

3. after: choose “Save a text file” in “Tool to run”<br>
   <img src="step-03.png" width="512" alt="step 3: after: choose “Save a text file” in “Tool to run”">

4. after: type “Documents/sort.py” into “Path in the home folder, such as Docume…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Documents/sort.py” into “Path in the home folder, such as Docume…”">

5. after: type “def bubble_sort(numbers):
    """Sort a…” into “Contents”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “def bubble_sort(numbers):
    &quot;&quot;&quot;Sort a…” into “Contents”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: choose “Show a file of the home folder” in “Tool to run”<br>
   <img src="step-07.png" width="512" alt="step 7: after: choose “Show a file of the home folder” in “Tool to run”">

8. after: type “Documents/sort.py” into “Path in the home folder, such as .confi…”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “Documents/sort.py” into “Path in the home folder, such as .confi…”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: type “sort a list of numbers in python” into “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “sort a list of numbers in python” into “Search files by meaning”">

**The screen it ended on**, after: wait 3 s

<img src="final.png" width="512" alt="code in the pane: the final screen">
