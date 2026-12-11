# TextDocuments · Markdown and code are read as text

✅ **Holds.** Searching "what to bring when camping" listed zq81.md with "# Packing list PK4471 - tent - sleeping bag - a torch for the camping trip". Searching "temperature conversion" now lists kv37.py first (0.77) with "# Convert a temperature from Fahrenheit to Celsius TC9052 def f_to_c(f)..." under its name, and the same passage appears under "Why it matched".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Markdown and code are read as text
Given a Markdown file "# Packing list <code> - tent - sleeping bag - a torch for the camping trip"
And a Python file whose comment says "Convert a temperature from Fahrenheit to Celsius <code>"
When the user searches for "what to bring when camping", and then for "temperature conversion"
Then each search lists its file with its passage
```

**Test data**

- typed “Documents/zq81.md” into “Path in the home folder, such as Docume…”
- typed “# Packing list PK4471

- tent
- sleepin…” into “Contents”
- typed “Documents/kv37.py” into “Path in the home folder, such as Docume…”
- typed “# Convert a temperature from Fahrenheit…” into “Contents”
- typed “what to bring when camping” into “Search files by meaning”
- typed “temperature conversion” into “Search files by meaning”
- ~/Documents/zq81.md, a Markdown packing list with code PK4471
- ~/Documents/kv37.py, a Python file whose comment converts Fahrenheit to Celsius, code TC9052

**Steps** (11)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/zq81.md” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/zq81.md” into “Path in the home folder, such as Docume…”">

3. after: type “# Packing list PK4471

- tent
- sleepin…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “# Packing list PK4471

- tent
- sleepin…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “Documents/kv37.py” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/kv37.py” into “Path in the home folder, such as Docume…”">

6. after: type “# Convert a temperature from Fahrenheit…” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “# Convert a temperature from Fahrenheit…” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: wait 2 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 2 s">

9. after: wait 4 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 4 s">

10. after: type “what to bring when camping” into “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “what to bring when camping” into “Search files by meaning”">

11. after: type “temperature conversion” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “temperature conversion” into “Search files by meaning”">

**The screen it ended on**, after: wait 1.5 s

<img src="final.png" width="512" alt="Markdown and code are read as text: the final screen">
