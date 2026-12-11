# TextDocuments · Markdown and code are read as text

✅ **Holds.** Searching "what to bring when camping" listed zq81.md with the passage "# Packing list K7Q4 - tent - sleeping bag - a torch for the camping trip". Searching "temperature conversion" now lists zq82.py first (0.78) with the passage "# Convert a temperature from Fahrenheit to Celsius P3M9 def f_to_c(f): ...", shown again under "Why it matched".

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
- typed “# Packing list K7Q4
- tent
- sleeping b…” into “Contents”
- typed “Documents/zq82.py” into “Path in the home folder, such as Docume…”
- typed “# Convert a temperature from Fahrenheit…” into “Contents”
- typed “what to bring when camping” into “Search files by meaning”
- typed “temperature conversion” into “Search files by meaning”
- ~/Documents/zq81.md: Markdown packing list with code K7Q4
- ~/Documents/zq82.py: Python file commented 'Convert a temperature from Fahrenheit to Celsius P3M9'

**Steps** (9)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Documents/zq81.md” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Documents/zq81.md” into “Path in the home folder, such as Docume…”">

2. before: type “# Packing list K7Q4
- tent
- sleeping b…” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “# Packing list K7Q4
- tent
- sleeping b…” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: type “Documents/zq82.py” into “Path in the home folder, such as Docume…”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “Documents/zq82.py” into “Path in the home folder, such as Docume…”">

5. before: type “# Convert a temperature from Fahrenheit…” into “Contents”<br>
   <img src="step-05.png" width="320" alt="step 5: before: type “# Convert a temperature from Fahrenheit…” into “Contents”">

6. before: click “Run tool”<br>
   <img src="step-06.png" width="320" alt="step 6: before: click “Run tool”">

7. before: type “what to bring when camping” into “Search files by meaning”<br>
   <img src="step-07.png" width="320" alt="step 7: before: type “what to bring when camping” into “Search files by meaning”">

8. before: wait 4 s<br>
   <img src="step-08.png" width="320" alt="step 8: before: wait 4 s">

9. before: wait 3 s<br>
   <img src="step-09.png" width="320" alt="step 9: before: wait 3 s">

**The screen it ended on**

<img src="final.png" width="480" alt="Markdown and code are read as text: the final screen">
