# TextDocuments · Markdown and code are read as text

✅ **Holds.** Searching "what to bring when camping" listed zq81.md (0.75) with its passage "# Packing list K7Q4 - tent - sleeping bag - a torch for the camping trip". Searching "temperature conversion" now lists zq82.py first (0.79) with the passage "# Convert a temperature from Fahrenheit to Celsius M3X9", shown under its name and again under "Why it matched".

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
- typed “# Packing list K7Q4 - tent - sleeping b…” into “Contents”
- typed “Documents/zq82.py” into “Path in the home folder, such as Docume…”
- typed “# Convert a temperature from Fahrenheit…” into “Contents”
- typed “what to bring when camping” into “Search files by meaning”
- typed “temperature conversion” into “Search files by meaning”
- Markdown file ~/Documents/zq81.md: "# Packing list K7Q4 - tent - sleeping bag - a torch for the camping trip"
- Python file ~/Documents/zq82.py: the comment "# Convert a temperature from Fahrenheit to Celsius M3X9" over a small function f(x)

**Steps** (9)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/zq81.md” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/zq81.md” into “Path in the home folder, such as Docume…”">

3. after: type “# Packing list K7Q4 - tent - sleeping b…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “# Packing list K7Q4 - tent - sleeping b…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “Documents/zq82.py” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/zq82.py” into “Path in the home folder, such as Docume…”">

6. after: type “# Convert a temperature from Fahrenheit…” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “# Convert a temperature from Fahrenheit…” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “what to bring when camping” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “what to bring when camping” into “Search files by meaning”">

9. after: type “temperature conversion” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “temperature conversion” into “Search files by meaning”">

**The screen it ended on**, after: wait 2 s

<img src="final.png" width="512" alt="Markdown and code are read as text: the final screen">
