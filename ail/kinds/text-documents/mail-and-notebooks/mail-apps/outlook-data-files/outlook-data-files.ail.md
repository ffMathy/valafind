# Outlook data files

How the e-mail inside classic Outlook's data files (.pst and .ost) becomes one result for each message, and how such a
result is opened.

```ail
node OutlookDataFiles : fn   level: 3-system
  why   Classic Outlook on Windows keeps all of a person's mail in one or two data files of many GB. One result for
        the whole file would find nothing useful; each message must be a result of its own, kept up to date without
        reading the whole file again for every new message.   <- MailApps
  what
    type OutlookMessage = { key: text, folders: list of text, subject: text, date: time, modified: time, size: number }
    a data file is a file whose name ends ".pst" or ".ost" (any case), wherever it lies in an indexed folder; Outlook's
      own folder AppData/Local/Microsoft/Outlook is a mail store (MailStores) whose data files directly in it are read
    listing a data file (XstReader, no Outlook needed): every message of every folder whose message class starts
      "IPM.Note" or "IPM.Schedule.Meeting" (e-mail, signed or encrypted e-mail, meeting requests); contacts,
      appointments, tasks, notes and Outlook's hidden items are left out; newest first
      folders: the folders below the top folder ("Top of Personal Folders", "Top of Outlook data file",
        "Top of Information Store", "IPM_SUBTREE"), as Outlook shows them: ["Inbox"], ["Inbox", "Projects"]
      key: the first 16 hex digits of SHA-256 over the folders, the Message-ID, the subject and the date; a second
        identical message in the same folder gets "-2" after it, a third "-3"
      at most 32 folder levels and 20,000 folders are read, so a damaged file cannot make the walk go on forever
    a message's path: the data file, its folders, then "#" and its key, joined by the system's separator, for example
      "C:\Users\me\Documents\Outlook Files\me.pst\Inbox\#3f2a9c1e0b7d4a55"; in a folder name '/', '\' and control
      characters become '-', trailing dots and spaces are dropped, and an empty name or one starting "#" gets "_" in
      front. Such a path never exists on disk; the data file is the folder of its messages in the index.
    indexing a data file:
      each message is an entry of kind "mail" at its path, titled with its subject ("(no subject)" when it has none),
        with the message's size and Outlook's last-modified time as its size and time
      its text: Subject, From, To, Cc and Date lines, a blank line, then the body (HTML and RTF turned into text), up
        to the document's character limit; attachments are not read; a message whose text cannot be read is indexed
        by its subject and folder
      a message already in the index with the same size and time is not read again; messages the index holds for the
        data file that the file no longer has (deleted, moved to another folder) are removed, only after a full listing
      each message is stored as soon as it is embedded; the data file's own entry (by its name) is written last, so a
        pass that stops early leaves the data file "changed" and the next pass carries on
      a data file that cannot be opened because another program holds it (Outlook while it runs) is left as it is in
        the index and tried again when it next changes; a file XstReader cannot read is indexed by its name only
      a data file that is deleted takes all its messages out of the index; a message stays while its data file exists
    a result for a message shows its subject as its name and the data file and folders as its folder
    opening a message: it is read from the data file and written as "<subject, at most 80 characters> (<key>).eml" to
      the folder "opened-mail" in Valafind's data folder, which then opens with the system's mail app; earlier files
      there older than a day are deleted; when the data file is held by Outlook (Windows), Outlook is started (it
      comes to the front); when the message is gone, the data file is shown in the file manager
    showing a message in the file manager shows its data file; copying its path copies the data file's path
    the preview pane shows the start of the message's text, read from the data file (nothing while Outlook holds it)
    examples
      dataFileOf("/home/a/me.pst/Inbox/#0123456789abcdef") => "/home/a/me.pst"
      dataFileOf("/home/a/notes/#tag") => nothing
      dataFileOf("/home/a/me.pst") => nothing
      compose("/home/a/me.pst", ["Inbox", "a/b", ".."], "0123456789abcdef") => "/home/a/me.pst/Inbox/a-b/_/#0123456789abcdef"
  how
    decide one entry in the index for each message, under a path below its data file
      because results, the walk's clean-up and removal all work on paths; with the data file as the folder of its
        messages, deleting it removes them and listing it lists them, with no new kind of entry
      rejected one entry for the data file with every message in it because a change to one message would embed the
        whole file again, and a result could not point to one message
    decide a key made from what the message says rather than XstReader's node id
      because XstReader does not expose the node id; folder, Message-ID, subject and date stay the same while a
        message stays in its folder, and a moved message is simply indexed again
    decide never run XstReader's own clean-up; open, share and close the file ourselves
      because XstReader's ClearContents and Dispose read the file again on a thread of their own, and an error there
        (the file gone or locked) ends the whole program; opening the file ourselves also lets Outlook keep writing it
    decide open a message as an .eml file written for the purpose
      because Outlook can only be pointed to a message by an id that its own files do not hold, and a message that
        opens in the mail app is what the user wants from a result
    decide the new Outlook stays unsupported
      because its mail is only on Microsoft's servers (owner, 2026-11-30)
  uses      MailStores, FormatRules
  sources
    owner, 2026-12-10: "do the .pst/.ost follow-up with XstReader"
    XstReader.Api 1.0.6 (Ms-PL), https://github.com/iluvadev/XstReader
    src/Valafind.Core/Extraction/OutlookDataFile.cs, src/Valafind.Core/Indexing/MailItemPath.cs,
      src/Valafind.Core/Indexing/IndexingCoordinator.Outlook.cs, IndexingCoordinator.cs (Prepare, IsStale, EmbedAndStore),
      src/Valafind.Core/Storage/SqliteIndexStore.cs (title), src/Valafind.Core/Search/SearchService.cs (FileName)
    src/Valafind.App/Platform/OutlookMessageOpener.cs, src/Valafind.App/Services/AppHost.cs (Open, Reveal),
      src/Valafind.App/Services/FilePreviewService.cs (LoadMessagePreviewAsync)
    tests/Valafind.Core.Tests/Extraction/OutlookDataFileTests.cs, tests/Valafind.Core.Tests/Indexing/OutlookIndexingTests.cs
    tests/Valafind.Core.Tests/Fixtures/Outlook/example-2013.ost.gz (java-libpst, Apache-2.0)
```
