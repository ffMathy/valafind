# TextDocuments · Markdown and code are read as text

✅ **Holds.** The search "what to bring when camping" listed zq81.md with the passage "# Packing list PK4471 - tent - sleeping bag - a torch for the camping trip". The search "temperature conversion" now lists vk27.py first (0.77), with the passage "# Convert a temperature from Fahrenheit to Celsius TC9053 def f_to_c(f)…". The same text shows under "Why it matched" and in the preview.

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
- typed “Documents/vk27.py” into “Path in the home folder, such as Docume…”
- typed “# Convert a temperature from Fahrenheit…” into “Contents”
- typed “what to bring when camping” into “Search files by meaning”
- typed “temperature conversion” into “Search files by meaning”
- a Markdown file ~/Documents/zq81.md: "# Packing list PK4471 - tent - sleeping bag - a torch for the camping trip"
- a Python file ~/Documents/vk27.py whose comment says "Convert a temperature from Fahrenheit to Celsius TC9053", above a def f_to_c(f)

**Steps** (8)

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

5. after: type “Documents/vk27.py” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/vk27.py” into “Path in the home folder, such as Docume…”">

6. after: type “# Convert a temperature from Fahrenheit…” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “# Convert a temperature from Fahrenheit…” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “what to bring when camping” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “what to bring when camping” into “Search files by meaning”">

**The screen it ended on**, after: type “temperature conversion” into “Search files by meaning”

<img src="final.png" width="512" alt="Markdown and code are read as text: the final screen">
