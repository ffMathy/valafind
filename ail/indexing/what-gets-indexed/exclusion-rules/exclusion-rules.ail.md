# Exclusion rules

Which paths inside the indexed folders are left out, decided by name, by place and by what sits next to a folder.

```ail
node ExclusionRules : fn   level: 3-system
  why   The walk, the watchers and the clean-up of stale entries must all agree on what is out of scope, on every
        platform, and the rules must be testable without the platform at hand.   <- WhatGetsIndexed
  what
    type PathFlavor = "windows" | "macOS" | "linux"
    type ExclusionProbe = { fileExists(path: text) -> boolean, containsFile(folder: text, namesOrExtensions: list of text) -> boolean }
    ExclusionRules(flavor: PathFlavor, home: text, roots: list of text, dataFolder: text?, userExcludes: list of text, probe: ExclusionProbe?) -> ExclusionRules
    ExclusionRules.isExcluded(path: text, isDirectory: boolean) -> boolean — the full check of any path, every component below its root
    ExclusionRules.isExcludedDirectory(folder: text, parent: text) -> boolean — the walk's check of one folder whose parents were accepted
    ExclusionRules.isExcludedFileName(name: text) -> boolean
    ExclusionRules.isExcludedFile(folder: text, name: text) -> boolean — the walk's check of one file: isExcludedFileName,
      except inside a mail store, where the store's rules decide (see mail stores)
    ExclusionRules.allowedPrefixes -> list of text — folders inside skipped ones that are still walked: on a Mac
      "~/Library/Mobile Documents" and "~/Library/CloudStorage", and on every platform the mail stores inside an indexed folder
    ExclusionRules.isExcludedByNameOnly(path: text) -> boolean — the watchers' check, without touching the disk; the last part is tested as a folder and as a file
    ExclusionRules.findRoot(path: text) -> text?
    ALWAYS_EXCLUDED_FOLDERS: list of text = ["node_modules", "bower_components", "venv", "__pycache__", "$RECYCLE.BIN", "System Volume Information", "lost+found"]
    MAC_PACKAGE_EXTENSIONS: list of text = [".app", ".framework", ".bundle", ".kext", ".photoslibrary", ".musiclibrary", ".tvlibrary", ".photolibrary", ".xcarchive", ".dSYM", ".plugin", ".appex"]
    Names compare exactly on Linux and ignoring case on Windows and macOS; package extensions and project markers always ignore case.
    A user exclude "~" or starting "~/" is under the home folder; a rooted one is a path prefix; one with a separator is a
      path under the home folder; any other is a folder name excluded at every depth.
    the walk keeps a "mailbox" file only when the summary file Thunderbird keeps next to it ("<name>.msf") exists
    Mail stores: the rules let each store (MailStores.STORES) of its platform in when the store lies inside an indexed folder: the walk enters
      it through the skipped folder around it, every folder inside it is walked (dot folders too), and a file inside
      it is kept only when MailStores.kindInside gives a kind; the user's own excluded folders and names still apply. The
      watchers' check lets every path of a store through; the full check decides when the change is handled.
    ExclusionRules.leadsToAllowed(path: text) -> boolean — path is a parent of an allowed prefix (not the prefix itself)
    ExclusionRules.isExcludedFromWatch(folder: text, parent: text) -> boolean — the Linux watcher's check of one folder:
      false for a folder that leads to an allowed prefix; true for any other folder inside a skipped folder that leads
      to one; otherwise isExcludedDirectory. So the folders on the way to a mail store are watched, and a store that
      appears later (Evolution's, the first time it runs) is seen at once
    isExcludedByNameOnly is false for a folder that leads to an allowed prefix; the discovery's full check treats such a
      folder as in scope, and a walk of it walks only the allowed prefixes inside it
    in the examples, r is ExclusionRules("linux", "/home/u", ["/home/u"], "/home/u/.local/share/valafind", ["Archive", "~/Old", "Projects/tmp"], disk) unless said otherwise
    in the mail store examples, m is ExclusionRules("linux", "/home/u", ["/home/u"], nothing, [], disk) where disk holds
      "/home/u/.thunderbird/p/ImapMail/host/INBOX.msf"
    examples
      r.isExcluded("/home/u/Documents/lease.pdf", false) => false
      r.isExcluded("/srv/shared/lease.pdf", false) => true
      r.isExcluded("/home/u/.cache/thumbs/a.png", false) => true
      r.isExcluded("/home/u/.local/share/Trash/files/a.txt", false) => true
      r.isExcluded("/home/u/code/app/node_modules/x/readme.md", false) => true
      r.isExcluded("/home/u/Documents/.draft.txt", false) => true
      r.isExcluded("/home/u/Documents/~$report.docx", false) => true
      r.isExcluded("/home/u/Documents/Archive/2019.txt", false) => true
      r.isExcluded("/home/u/Old/a.txt", false) => true
      r.isExcluded("/home/u/Projects/tmp/a.txt", false) => true
      r.isExcluded("/home/u/Projects/src/a.txt", false) => false
      r.isExcludedDirectory("/home/u/web/dist", "/home/u/web") => true   where /home/u/web holds package.json
      r.isExcludedDirectory("/home/u/notes/dist", "/home/u/notes") => false   where /home/u/notes holds no package.json
      r.isExcludedDirectory("/home/u/app/bin", "/home/u/app") => true   where /home/u/app holds app.csproj
      r.isExcludedDirectory("/home/u/rust/target", "/home/u/rust") => true   where /home/u/rust holds Cargo.toml
      r.isExcludedDirectory("/home/u/data/cache", "/home/u/data") => true   where /home/u/data/cache holds CACHEDIR.TAG
      ExclusionRules("linux", "/home/u", ["/home/u/.notes"], nothing, [], disk).isExcluded("/home/u/.notes/a.txt", false) => false
      ExclusionRules("windows", "C:\Users\u", ["C:\Users\u"], nothing, [], disk).isExcluded("C:\Users\u\AppData\Local\x.txt", false) => true
      ExclusionRules("windows", "C:\Users\u", ["C:\Users\u\AppData\Roaming\Notes"], nothing, [], disk).isExcluded("C:\Users\u\AppData\Roaming\Notes\a.txt", false) => false
      ExclusionRules("macOS", "/Users/u", ["/Users/u"], nothing, [], disk).isExcluded("/Users/u/Library/Caches/a.txt", false) => true
      ExclusionRules("macOS", "/Users/u", ["/Users/u"], nothing, [], disk).isExcluded("/Users/u/Library/Mobile Documents/com~apple~CloudDocs/a.txt", false) => false
      ExclusionRules("macOS", "/Users/u", ["/Users/u"], nothing, [], disk).isExcluded("/Users/u/Apps/Tool.app/Contents/a.txt", false) => true
      ExclusionRules("macOS", "/Users/u", ["/Users/u"], nothing, [], disk).isExcludedFileName("report.pdf.icloud") => true
      r.isExcludedByNameOnly("/home/u/Documents/.git") => true
      r.isExcludedByNameOnly("/home/u/web/dist/a.js") => false
      m.isExcluded("/home/u/.thunderbird/p/ImapMail/host/INBOX", false) => false
      m.isExcluded("/home/u/.thunderbird/p/Mail/Local Folders/Drafts", false) => true   no Drafts.msf
      m.isExcluded("/home/u/.thunderbird/p/ImapMail/host/INBOX.msf", false) => true
      m.isExcluded("/home/u/.thunderbird/p/prefs.js", false) => true
      m.isExcluded("/home/u/.local/share/evolution/mail/local/folders.db", false) => true
      m.isExcluded("/home/u/.cache/evolution/addressbook/x/cur/1", false) => true
      m.isExcludedDirectory("/home/u/.local/share/evolution/mail/local/.Drafts", "/home/u/.local/share/evolution/mail/local") => false
      ExclusionRules("linux", "/home/u", ["/home/u/Documents"], nothing, [], disk).isExcluded("/home/u/.thunderbird/p/ImapMail/host/INBOX", false) => true
      ExclusionRules("macOS", "/Users/u", ["/Users/u"], nothing, [], disk).isExcluded("/Users/u/Library/Mail/V10/A/INBOX.mbox/B/Data/Messages/1.emlx", false) => false
      ExclusionRules("macOS", "/Users/u", ["/Users/u"], nothing, [], disk).isExcluded("/Users/u/Library/Mail/V10/MailData/Envelope Index", false) => true
      m.isExcludedFromWatch("/home/u/.local", "/home/u") => false
      m.isExcludedFromWatch("/home/u/.local/share/evolution", "/home/u/.local/share") => false
      m.isExcludedFromWatch("/home/u/.local/share/applications", "/home/u/.local/share") => true
      m.isExcludedFromWatch("/home/u/.config", "/home/u") => true
      m.isExcludedFromWatch("/home/u/snap/firefox", "/home/u/snap") => false   /home/u/snap is not skipped
  how
    decide watch the way to a store instead of giving each store a watcher of its own
      because a store that does not exist yet when Valafind starts would otherwise only be read at the daily check
    decide a Thunderbird mailbox is kept only next to its .msf summary
      because a profile's mail folders also hold filter rules, logs and POP state files without a telling extension;
        Thunderbird writes a summary for every folder it shows
    decide name rules apply only to components below the root that contains the path
      because a folder the user listed explicitly is never excluded by its own name (code comment)
    decide every dot folder is excluded by name
      because it covers .git, .cache, .config, .local, the Trash and .venv at once (code comment)
    decide a root placed inside AppData or Library by the user is honoured
      because the user chose it (code comment)
    decide the watchers' pre-filter never touches the disk; context rules (project files, CACHEDIR.TAG) are checked when the change is handled
      because watcher events arrive in bursts and must be cheap to drop (code comment)
  uses      MailStores
  sources
    src/Valafind.Core/Indexing/ExclusionRules.cs (MailStoreVerdict, IsExcludedFile, LeadsToAllowed, IsExcludedFromWatch)
    tests/Valafind.Core.Tests/Indexing/MailStoresTests.cs
    src/Valafind.Core/Indexing/UserFileDiscovery.cs (IsExcluded, IsExcludedByNameOnly, data folder and user excludes)
```
