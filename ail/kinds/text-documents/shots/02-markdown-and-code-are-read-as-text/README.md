# TextDocuments · Markdown and code are read as text

✅ **Holds.** Searching "what to bring when camping" listed packing-k7q2.md first (0.74) with its passage "# Packing list KX7Q2M - tent - sleeping bag - a torch for the camping trip". Searching "temperature conversion" then listed convert.py first (0.79) with its passage "# Convert a temperature from Fahrenheit to Celsius PY4R9T def convert(f): return (f - 32) * 5 / 9", shown again under "Why it matched".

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

- typed “Documents/packing-k7q2.md” into “Path in the home folder, such as Docume…”
- typed “# Packing list KX7Q2M - tent - sleeping…” into “Contents”
- typed “Documents/convert.py” into “Path in the home folder, such as Docume…”
- typed “# Convert a temperature from Fahrenheit…” into “Contents”
- typed “what to bring when camping” into “Search files by meaning”
- typed “temperature conversion” into “Search files by meaning”
- Markdown file ~/Documents/packing-k7q2.md: "# Packing list KX7Q2M - tent - sleeping bag - a torch for the camping trip"
- Python file ~/Documents/convert.py: comment "Convert a temperature from Fahrenheit to Celsius PY4R9T" over a small convert(f) function

**Steps** (13)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/packing-k7q2.md” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/packing-k7q2.md” into “Path in the home folder, such as Docume…”">

3. after: type “# Packing list KX7Q2M - tent - sleeping…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “# Packing list KX7Q2M - tent - sleeping…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “Documents/convert.py” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/convert.py” into “Path in the home folder, such as Docume…”">

6. after: type “# Convert a temperature from Fahrenheit…” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “# Convert a temperature from Fahrenheit…” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: wait 4 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 4 s">

9. after: type “what to bring when camping” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “what to bring when camping” into “Search files by meaning”">

10. after: wait 2 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 2 s">

11. 👁 watched, 1 s after type “temperature conversion” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1 s after type “temperature conversion” into “Search files by meaning”">

12. 👁 watched, 2 s after type “temperature conversion” into “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 2 s after type “temperature conversion” into “Search files by meaning”">

13. 👁 watched, 3 s after type “temperature conversion” into “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 3 s after type “temperature conversion” into “Search files by meaning”">

**The screen it ended on**, after: type “temperature conversion” into “Search files by meaning”

<img src="final.png" width="512" alt="Markdown and code are read as text: the final screen">
