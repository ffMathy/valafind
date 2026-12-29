# The locations Windows indexes

Which folders a fresh install on Windows starts with: the ones picked in Windows' own Indexing Options.

```ail
node WindowsLocations : fn   level: 3-system   @existing
  why   A Windows user has already said which folders are worth searching, in Indexing Options, and should not have to
        say it again.   <- WhatGetsIndexed
  what
    type WindowsSearchLocations = { Folders: list of text, Excludes: list of text }
    type SearchScopeRule = { Url: text, IsIncluded: boolean }
    windowsLocations(home: text) -> WindowsSearchLocations or nothing — asks Windows Search and changes nothing there;
      nothing when this is not Windows, when Windows Search is off, missing or silent for 5 s, or when no indexed folder exists
    resolve(rules: list of SearchScopeRule) -> WindowsSearchLocations or nothing — the rules in Windows' order
    Only file locations count; mail, browser history and patterns starting with "*" are left aside. A drive's volume id
      ("[…]" after the drive) is not part of the path.
    Windows' verdict on a location overrules its rule; folders that do not exist are left out; a folder inside another
      listed one is covered by it.
    Excludes holds what Windows leaves out inside those folders. A "*" in the place of one folder stands for every
      folder there. The home folder's AppData is not among them: ExclusionRules skips it already.
    in the examples, the home folder is "C:\Users\me", "C:\Users" holds "me" and "Default", and every folder exists
    examples
      resolve([{ Url: "file:///C:\Users\", IsIncluded: true }, { Url: "file:///C:\Users\*\AppData\", IsIncluded: false }]) => { Folders: ["C:\Users"], Excludes: ["C:\Users\Default\AppData"] }
      resolve([{ Url: "file:///C:\", IsIncluded: true }, { Url: "file:///C:\Windows\", IsIncluded: false }]) => { Folders: ["C:\"], Excludes: ["C:\Windows"] }
      resolve([{ Url: "iehistory://{S-1-5-21}/", IsIncluded: true }]) => nothing
  how
    decide take over what Windows leaves out as well as what it indexes
      because with "Enhanced" indexing Windows lists the whole drive and keeps Windows and the programs out by exclusion
    decide leave the home folder's AppData to ExclusionRules
      because an exclude would also hide the mail that classic Outlook and Thunderbird keep there
    decide ask the Windows Search interface
      because it is the documented way to read the locations
      rejected reading them from the registry, because their layout there is not documented
  sources
    asked by the owner, 2026-12-29
    src/Valafind.Core/Platform/WindowsSearchScope.cs; tests/Valafind.Core.Tests/Platform/WindowsSearchScopeTests.cs
```
