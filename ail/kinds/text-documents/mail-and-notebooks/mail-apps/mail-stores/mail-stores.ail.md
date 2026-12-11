# Mail stores

Where each mail app keeps its messages, which files there are messages, and how each kind of message file is read.

```ail
node MailStores : fn   level: 3-system
  why   The folders mail apps write to are skipped like every other app-data or hidden folder; the walk, the watchers
        and the readers must agree on exactly which of their files are mail, on every platform, testable on any
        host. Which of them the walk and the watchers keep is decided by the exclusion rules, with this table.   <- MailApps
  what
    type MailStoreFormat = "appleMail" | "outlookMac" | "thunderbird" | "maildir" | "outlookWindows"
    type MailFileKind = "message" | "emlx" | "outlookMacSource" | "mailbox" | "dataFile"
    type MailStore = { app: text, relativePath: text, format: MailStoreFormat } — relativePath is below the home folder, '/'-separated
    STORES: map of PathFlavor to list of MailStore =
      linux:   [{ "Thunderbird", ".thunderbird", "thunderbird" }, { "Thunderbird", "snap/thunderbird/common/.thunderbird", "thunderbird" },
                { "Thunderbird", ".var/app/org.mozilla.Thunderbird/.thunderbird", "thunderbird" },
                { "Evolution", ".local/share/evolution/mail", "maildir" }, { "Evolution", ".cache/evolution/mail", "maildir" },
                { "KMail", ".local/share/local-mail", "maildir" }]
      macOS:   [{ "Apple Mail", "Library/Mail", "appleMail" },
                { "Outlook", "Library/Group Containers/UBF8T346G9.Office/Outlook/Outlook 15 Profiles", "outlookMac" },
                { "Thunderbird", "Library/Thunderbird/Profiles", "thunderbird" }]
      windows: [{ "Thunderbird", "AppData/Roaming/Thunderbird/Profiles", "thunderbird" },
                { "Outlook", "AppData/Local/Microsoft/Outlook", "outlookWindows" }]
    mailStores.kindInside(format: MailStoreFormat, parts: list of text) -> MailFileKind? — parts is the path below the
      store, the file name last; a name starting with "." is never mail
      appleMail: a name ending ".emlx" (".partial.emlx" too) => "emlx"
      outlookMac: a name ending ".olk15MsgSource" in a "Message Sources" folder => "outlookMacSource"
      maildir: a file whose folder, or that folder's folder, is "cur" or "new" => "message" ("tmp" holds unfinished messages)
      outlookWindows: a name ending ".ost" or ".pst" directly in the store => "dataFile" (its offline address books,
        caches and settings are not mail)
      thunderbird: only below a "Mail" or "ImapMail" folder; in a Maildir folder as above => "message"; otherwise a
        name not ending ".msf", ".dat", ".html", ".json", ".sqlite", ".js", ".log", ".txt", ".bak", ".tmp", ".mozlz4"
        or ".lock" => "mailbox"
    mailStores.kindOf(path: text) -> MailFileKind? — the store folder of any platform found anywhere in the path
      (exactly on Linux's, ignoring case on the others'), then kindInside; a path in no store => nothing
    reading, by kind (headers and body as for a saved e-mail):
      "emlx": a first line with the message's length in bytes, then that many bytes of message; the property list after it is not read
      "outlookMacSource": the message starts at the first header line ("Received:", "Return-Path:", "Delivered-To:",
        "From:", "Date:", "Subject:", "Message-ID:", "MIME-Version:", "To:", "Reply-To:", "Sender:" or "X-…:", any
        case) at the start of the file or after a byte below 32, within the first 64 KB; with none, the file gives nothing
      "message": the file is one message
      "mailbox": only the last 8 MB is read, from the first line there starting "From " (at the very start of the
        file, or after a line break); its messages are parsed in order, a message whose X-Mozilla-Status (hex) has
        flag 0x0008 is dropped, the newest 500 are kept, and they are given newest first, a blank line apart, up to
        the document's character limit; with no message starting in that part it gives no text, kind "mail". The
        64 MB file limit does not apply to it.
      "dataFile": read message by message (OutlookDataFiles), not by the mail reader
    a file whose kind is given by kindOf has the kind "mail", also when it is found by its name only
    examples
      mailStores.kindOf("/home/u/.thunderbird/p/ImapMail/host/INBOX") => "mailbox"
      mailStores.kindOf("/home/u/.local/share/evolution/mail/local/cur/1700000000.1.host:2,S") => "message"
      mailStores.kindOf("/home/u/.cache/evolution/mail/1a2b/folders/INBOX/cur/ab/1234") => "message"
      mailStores.kindOf("/home/u/.cache/evolution/mail/1a2b/folders/INBOX/tmp/1234") => nothing
      mailStores.kindOf("/Users/u/Library/Mail/V10/a/INBOX.mbox/b/Data/Messages/1.emlx") => "emlx"
      mailStores.kindOf("C:\Users\U\AppData\Roaming\Thunderbird\Profiles\p\Mail\Local Folders\Inbox") => "mailbox"
      mailStores.kindOf("C:\Users\U\AppData\Local\Microsoft\Outlook\me@example.com.ost") => "dataFile"
      mailStores.kindOf("C:\Users\U\AppData\Local\Microsoft\Outlook\RoamCache\Stream_Autocomplete_0.dat") => nothing
      mailStores.kindOf("/home/u/Documents/new/notes.txt") => nothing
      mailStores.kindOf("/home/u/Documents/Mail/Inbox") => nothing
  how
    decide a store's files are told apart by their names and folders, not by reading them
      because the walk and the watchers must decide in a string check, as for every other rule (ExclusionRules)
    decide read the last 8 MB of a mailbox
      because a mail folder grows for years and the newest mail is what people look for; 8 MB holds hundreds of
        ordinary messages, more than the 32,000 characters a document gives
      rejected reading the whole mailbox because an Inbox of several GB would be read again at every new message
    decide look for the headers in an Outlook for Mac message source rather than skip a fixed number of bytes
      because the layout of the file is not documented; a message source holds the message, possibly after a short
        binary prefix, and the header search reads it either way
    decide Evolution's cache folder is read too
      because Evolution keeps its copy of IMAP mail there, in the same Maildir form; its other caches are not stores
  uses      FormatRules
  sources
    src/Valafind.Core/Indexing/MailStores.cs, ExclusionRules.cs (MailStoreVerdict, IsExcludedFile), UserFileDiscovery.cs
    src/Valafind.Core/Extraction/MailExtractor.cs, DocumentReader.cs (ReadsTailOnly), MetadataOnlyExtractor.cs (KindOf)
    GNOME evolution-list, 2012 and 2025: Evolution's local mail is Maildir under ~/.local/share/evolution/mail/local,
      and its IMAP cache under ~/.cache/evolution/mail/<account>/folders/<folder>/cur/<two letters>/
    tests/Valafind.Core.Tests/Indexing/MailStoresTests.cs, tests/Valafind.Core.Tests/Extraction/MailStoreReadingTests.cs
```
