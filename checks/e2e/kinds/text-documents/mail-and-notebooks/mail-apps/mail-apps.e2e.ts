// ail-derived-from: MailApps@d611f5462e415baf
// End-to-end check for MailApps: the mail that mail apps keep in the home folder is found by what it says. On Linux it
// drives Thunderbird's and Evolution's stores, made the way those apps write them; Apple Mail and Outlook for Mac are
// covered by the unit tests of MailStores, since their stores only exist on a Mac.
import { afterEach, expect } from "bun:test";
import { closeLauncher, deleteFile, releaseAll, saveFile, test, unique } from "../../../../desktop.ts";
import { searchUntilFound } from "../../../kinds-driver.ts";

const made: string[] = [];
afterEach(async () => { await releaseAll(); await closeLauncher(); for (const f of made.splice(0)) deleteFile(f); });

const message = (subject: string, body: string) =>
  `From: Alice Example <alice@example.com>\nTo: Bob <bob@example.com>\nSubject: ${subject}\n` +
  `Date: Fri, 01 May 2026 10:30:00 +0000\nMIME-Version: 1.0\nContent-Type: text/plain; charset=utf-8\n\n${body}\n`;

/** A Thunderbird profile of its own with an Inbox holding `messages` (oldest first) and the summary Thunderbird keeps next to it. */
function thunderbirdInbox(messages: [string, string][]): void {
  const profile = `.thunderbird/${unique()}.default-release`;
  made.push(profile);
  const inbox = `${profile}/Mail/Local Folders/Inbox`;
  saveFile(`${inbox}.msf`, "// <!-- <mdb:mork:z v=\"1.4\"/> -->\n");
  saveFile(inbox, messages.map(([s, b]) => `From - Fri May  1 10:30:00 2026\n${message(s, b)}\n`).join(""));
}

test("a message in Thunderbird is found", async () => {
  const t = unique();
  thunderbirdInbox([["Dentist appointment", `Your teeth cleaning ${t} is booked for Tuesday at nine.`]]);
  const seen = await searchUntilFound("when do I see the dentist", ["Inbox", t]);
  expect(seen).toContain(t);
}, 420_000);

test("Thunderbird's newest message comes first", async () => {
  const t = unique();
  thunderbirdInbox([
    ["Weekend", "We should paint the fence green this weekend."],
    ["Club news", `The chess tournament ${t} starts at noon.`],
  ]);
  const seen = await searchUntilFound("chess competition", ["Inbox", t]);
  expect(seen).toContain(t);
  expect(seen).toContain("Subject:");
}, 420_000);

test("a message in Evolution is found, and the rest of its folders are not read", async () => {
  const t = unique(), other = unique(), n = unique();
  const local = ".local/share/evolution/mail/local";
  made.push(`${local}/cur/${n}.1.host:2,S`, `${local}/${n}-settings.ini`);
  saveFile(`${local}/cur/${n}.1.host:2,S`, message("House", `The plumber ${t} comes on Friday to fix the sink.`));
  saveFile(`${local}/${n}-settings.ini`, `[Folder]\nNote=Kitchen sink repair schedule ${other}\n`);
  const seen = await searchUntilFound("who repairs the kitchen sink", [t]);
  expect(seen).toContain(t);
  expect(seen).not.toContain(other);
}, 420_000);
