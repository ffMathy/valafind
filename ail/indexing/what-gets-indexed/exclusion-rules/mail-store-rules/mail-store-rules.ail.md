# Mail store rules

How the exclusion rules let the mail stores inside an indexed folder in, though they sit in folders that are
otherwise skipped, and how the Linux watcher sees a store that appears later.

```ail
node MailStoreRules : fn   level: 3-system
  why   Mail lives in dot folders and Library folders that are left out by
        name; without these rules no mail would ever be found.   <- ExclusionRules
  what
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
    in the mail store examples, m is ExclusionRules("linux", "/home/u", ["/home/u"], nothing, [], disk) where disk holds
      "/home/u/.thunderbird/p/ImapMail/host/INBOX.msf"
    examples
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
  uses      MailStores
  sources
    src/Valafind.Core/Indexing/ExclusionRules.cs (MailStoreVerdict, IsExcludedFile, LeadsToAllowed, IsExcludedFromWatch)
    tests/Valafind.Core.Tests/Indexing/MailStoresTests.cs
```
