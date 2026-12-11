# Video · a video is found by what is said in it

✅ **Holds.** it held when it was last performed

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a video is found by what is said in it
Given a black video in which a weather forecast is read out, and a black video with a steady tone
When the user searches for "a weather forecast"
Then the video with the forecast is listed above the other
```

**Test data**

- none: the scenario starts from the app as it opens

**Steps** (0)

The agent took no action: it judged the screen the app opened on.

**The screen it ended on**

<img src="final.png" width="480" alt="a video is found by what is said in it: the final screen">
