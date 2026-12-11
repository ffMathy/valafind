# Mail apps

The e-mail that mail apps keep on the computer is found by what it says, without saving or exporting anything: classic
Outlook on Windows, Apple Mail and Outlook on a Mac, Thunderbird on every platform, Evolution and KMail on Linux.

```ail
node MailApps : flow   level: 2-experience
  why   Most people never save an e-mail as a file: an agreement or an appointment lives only in their mail app.
        Valafind must find it there, the same way it finds a saved e-mail.   <- MailAndNotebooks
  what
    Valafind reads the mail these apps keep on the computer, when they keep it in the home folder and the home folder
      is indexed:
      classic Outlook on Windows, from its data files (.ost and .pst), one result for each message (OutlookDataFiles);
      an Outlook data file anywhere in an indexed folder (an archive .pst in Documents), the same way;
      Apple Mail on a Mac, one result for each message;
      Outlook for Mac (the classic Outlook), one result for each message;
      Evolution and KMail on Linux, one result for each message;
      Thunderbird on Linux, Mac and Windows, one result for each mail folder (Inbox, Sent, a folder of the user's own).
    A message reads like a saved e-mail: Subject, From, To and Date, then its body; attachments are not read.
    A Thunderbird mail folder gives its newest messages first, from its last 8 MB, so the mail that just arrived is
      found; a message deleted in Thunderbird but still in the folder until it is compacted is left out. A folder
      of any size is read this way, also one larger than 64 MB.
    Only the mail is read from these apps: their settings, address books, calendars, caches and indexes are still
      skipped, along with every other app-data and hidden folder.
    A new message is found a few seconds after the app saves it, like any other file.
    A result for a message in an Outlook data file is named after the message's subject, and shows the data file and
      the message's folder where other results show their folder.
    Opening a result opens the message file with the app the system picks for it: Mail for Apple Mail's messages. A
      message from an Outlook data file opens as an e-mail file in the system's mail app.
    While Outlook runs it holds its data files, so their new mail is read once Outlook lets go of them (when it is
      closed); what was read before stays found meanwhile.
    Not read: the new Outlook on Windows and Mac keeps no copy of the mail on the computer that Valafind can read,
      and reaching it would mean signing in to Microsoft and sending requests over the network, which Valafind never
      does. Mail saved as an .eml, .mbox or .msg file is found as before.
    On a Mac, the system asks the user to give Valafind Full Disk Access before Apple Mail's and Outlook's mail can
      be read; without it these messages are left out.
    Scenario: a message in Thunderbird is found
      Given Thunderbird's Inbox holds a message "Dentist appointment" that says "Your teeth cleaning <code> is
        booked for Tuesday at nine."
      When the user searches for "when do I see the dentist"
      Then the Inbox is listed with a passage that holds the code
    Scenario: Thunderbird's newest message comes first
      Given Thunderbird's Inbox holds a message "We should paint the fence green this weekend.", then a newer
        message "The chess tournament <code> starts at noon."
      When the user searches for "chess competition"
      Then the Inbox is listed with a passage that starts "Subject:" and holds the code
    Scenario: a message in Evolution is found, and the rest of its folders are not read
      Given a message in Evolution's local Inbox that says "The plumber <code> comes on Friday to fix the sink."
      And Evolution's settings file next to it, saying "Kitchen sink repair schedule <other code>"
      When the user searches for "who repairs the kitchen sink"
      Then the message is listed with a passage that holds the code
      And the other code is not shown anywhere
    Scenario: a message in an Outlook data file is a result of its own and opens as an e-mail
      Given an Outlook data file in the Documents folder whose Inbox holds the message "Microsoft Outlook Test
        Message", sent automatically by Outlook while testing the account
      When the user searches for "message sent automatically by Outlook while testing"
      Then the message is listed by its subject, in the data file's Inbox
      When the user opens it
      Then an e-mail file named after the subject opens
  how
    decide read the mail apps' own stores, and nothing else of the folders they sit in
      because the user asked for the mail of the mail apps to be found; the rest of an app's folder is settings and
        caches that would bury real results, which is why those folders are skipped
    decide one result for each Thunderbird folder, newest messages first, for now
      because Thunderbird keeps a whole folder in one file; the owner chose to ship the stores that keep one file for
        each message first (owner, 2026-11-30)
      rejected reading a Thunderbird folder from its start because its oldest mail comes first, and only its first
        part is searched
    decide the new Outlook is not read
      because its mail is reachable only through Microsoft's servers, and Valafind keeps everything on the computer
        (owner, 2026-11-30)
    decide classic Outlook's .pst and .ost files are read with XstReader, one result for each message
      because the owner accepted adding XstReader for them (owner, 2026-11-30) and asked for it (owner, 2026-12-10);
        a data file holds all of a person's mail, so one result for it would find nothing useful (OutlookDataFiles)
    decide Thunderbird stays one result for each folder in this change
      because the owner asked for the .pst/.ost reader (owner, 2026-12-10); the index can now hold several entries for
        one file, which is what a result of its own for each Thunderbird message needs
    decide the stores are read only when they lie inside an indexed folder
      because the indexed folders are the user's choice of what Valafind reads
  uses      MailStores, OutlookDataFiles, MailAndNotebooks
  children  MailStores, OutlookDataFiles
  sources
    owner, 2026-11-30: "make Valafind able to search emails from the Outlook app on Windows or Microsoft Outlook, and
      then the Mail app and Microsoft Outlook on Mac, and the default mail app on Linux"; answers: stores with one file
      for each message first, XstReader accepted for .pst/.ost, the new Outlook not supported
    owner, 2026-12-10: "do the .pst/.ost follow-up with XstReader"
    src/Valafind.Core/Indexing/MailStores.cs, ExclusionRules.cs (MailStoreVerdict), UserFileDiscovery.cs (IsExcluded, EnumerateUnder), IndexingCoordinator.cs (IsExcludedFromWatch for inotify)
    src/Valafind.Core/Extraction/MailExtractor.cs (AppendNewestFirst, LoadEmlx, FindHeaderStart)
    tests/Valafind.Core.Tests/Indexing/MailStoresTests.cs, tests/Valafind.Core.Tests/Extraction/MailStoreReadingTests.cs
```
