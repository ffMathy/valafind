# SearchFiles · a one-letter question still searches

✅ **Holds.** After typing "a", the heading row reads "Best matches by meaning" and "3 results · 316 ms". It lists recipe.txt 0.66, sort.py 0.66 and lease.txt 0.62, each with a score bar. The "Why it matched" excerpt for recipe.txt is plain text with no highlighted words or sentence. The footer reads "Up to date".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a one-letter question still searches
Given a few text files, saved and indexed (the footer reads "Up to date") before anything is typed
When the user types "a"
Then the launcher lists results with their scores, and nothing is highlighted
```

**Test data**

- typed “Documents/lease.txt” into “Path in the home folder, such as Docume…”
- typed “The tenant pays a deposit equal to thre…” into “Contents”
- typed “Documents/recipe.txt” into “Path in the home folder, such as Docume…”
- typed “Mix flour, sugar and two eggs, then bak…” into “Contents”
- typed “Documents/sort.py” into “Path in the home folder, such as Docume…”
- typed “def bubble_sort(items):
    for i in ra…” into “Contents”
- typed “a” into “Search files by meaning”
- ~/Documents/lease.txt: "The tenant pays a deposit equal to three months of rent, 36,000 kr in total."
- ~/Documents/recipe.txt: "Mix flour, sugar and two eggs, then bake the cake for forty minutes at 180 degrees."
- ~/Documents/sort.py: a Python bubble sort function

**Steps** (12)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”">

2. before: type “The tenant pays a deposit equal to thre…” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “The tenant pays a deposit equal to thre…” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: type “Documents/recipe.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “Documents/recipe.txt” into “Path in the home folder, such as Docume…”">

5. before: type “Mix flour, sugar and two eggs, then bak…” into “Contents”<br>
   <img src="step-05.png" width="320" alt="step 5: before: type “Mix flour, sugar and two eggs, then bak…” into “Contents”">

6. before: click “Run tool”<br>
   <img src="step-06.png" width="320" alt="step 6: before: click “Run tool”">

7. before: wait 1.5 s<br>
   <img src="step-07.png" width="320" alt="step 7: before: wait 1.5 s">

8. before: type “Documents/sort.py” into “Path in the home folder, such as Docume…”<br>
   <img src="step-08.png" width="320" alt="step 8: before: type “Documents/sort.py” into “Path in the home folder, such as Docume…”">

9. before: type “def bubble_sort(items):
    for i in ra…” into “Contents”<br>
   <img src="step-09.png" width="320" alt="step 9: before: type “def bubble_sort(items):
    for i in ra…” into “Contents”">

10. before: click “Run tool”<br>
   <img src="step-10.png" width="320" alt="step 10: before: click “Run tool”">

11. before: wait 2 s<br>
   <img src="step-11.png" width="320" alt="step 11: before: wait 2 s">

12. before: wait 2 s<br>
   <img src="step-12.png" width="320" alt="step 12: before: wait 2 s">

**The screen it ended on**

<img src="final.png" width="480" alt="a one-letter question still searches: the final screen">
