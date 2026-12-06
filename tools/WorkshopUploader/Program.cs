// Nicotine Hustle - Steam Workshop uploader for Probably Stolen.
//
// The game has no uploader of its own, and its mod scanner refuses mods that publish to the
// Workshop, so this small program does it from outside the game. It uses the Steam app that is
// already open and signed in on this PC (through the game's steam_api64.dll): no password, no login.
//
// First run:  creates the Workshop item, saves its id in published_id.txt, uploads everything.
// Later runs: uploads the mod folder again as an update of the same item.
// Settings:   workshop.cfg next to this program.
//
// Translated pages: "title.<language>" and "description_file.<language>" in workshop.cfg (Steam
// API language codes such as russian). Steam shows them to people using Steam in that language.
//
// Command line: --yes (skip the confirmation), --no-pause (don't wait for a key at the end).

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;

namespace NicotineHustleWorkshopUploader
{
    internal static class Program
    {
        private const uint AppId = 4348910;             // Probably Stolen
        private const string ConfigName = "workshop.cfg";
        private const string IdName = "published_id.txt";
        private const string PendingName = "first_upload_pending.txt";
        private const long MaxPreviewBytes = 1024 * 1024; // Steam refuses previews of 1 MB or more
        private const int MaxTitleBytes = 128;
        private const int MaxTextBytes = 7999;            // description and change note: 8000 with the terminator

        private static int Main(string[] args)
        {
            try { Console.OutputEncoding = Encoding.UTF8; } catch { /* old consoles */ }
            Console.Title = "Nicotine Hustle - Steam Workshop uploader";
            string dir = AppDomain.CurrentDomain.BaseDirectory;
            Directory.SetCurrentDirectory(dir); // Steam reads steam_appid.txt from the working folder

            int code;
            try
            {
                code = Run(dir, args.Contains("--yes"));
            }
            catch (SteamException e)
            {
                code = Fail(e.Message);
            }
            catch (DllNotFoundException)
            {
                code = Fail("steam_api64.dll is missing next to this program. Copy it from\n" +
                            "  <game folder>\\Probably Stolen_Data\\Plugins\\x86_64\\steam_api64.dll");
            }
            catch (Exception e)
            {
                code = Fail("Unexpected error:\n" + e);
            }
            finally
            {
                Steam.Shutdown();
            }

            if (!args.Contains("--no-pause") && !Console.IsInputRedirected)
            {
                Console.WriteLine();
                Console.WriteLine("Press any key to close this window.");
                Console.ReadKey(true);
            }
            return code;
        }

        private static int Run(string dir, bool skipConfirm)
        {
            Heading("Nicotine Hustle - Steam Workshop uploader");

            // ---- settings and files ----
            string configPath = Path.Combine(dir, ConfigName);
            if (!File.Exists(configPath)) return Fail(ConfigName + " is missing. It must be in the same folder as this program.");
            Config cfg = Config.Load(configPath);

            string content = FullPath(dir, cfg.Content);
            if (!Directory.Exists(content)) return Fail("Mod folder not found:\n  " + content + "\nFix 'content' in " + ConfigName + ".");
            string manifestPath = Path.Combine(content, "manifest.xml");
            if (!File.Exists(manifestPath)) return Fail("No manifest.xml in\n  " + content + "\n'content' must point at the mod folder.");
            if (File.Exists(Path.Combine(content, ConfigName)))
                return Fail("'content' points at the uploader's own folder. It must point at the mod folder.");
            ModInfo mod = ModInfo.Read(manifestPath);
            string[] files = Directory.GetFiles(content, "*", SearchOption.AllDirectories);
            long contentBytes = files.Sum(f => new FileInfo(f).Length);

            string preview = FullPath(dir, cfg.Preview);
            if (!File.Exists(preview)) return Fail("Preview image not found:\n  " + preview);
            long previewBytes = new FileInfo(preview).Length;
            if (previewBytes >= MaxPreviewBytes) return Fail("The preview image is " + Size(previewBytes) + ". Steam needs it under 1 MB.");

            string title = string.IsNullOrWhiteSpace(cfg.Title) ? mod.Name : cfg.Title;
            if (Encoding.UTF8.GetByteCount(title) > MaxTitleBytes) return Fail("The title is too long (128 bytes at most).");
            string description = FillToken(ReadText(dir, cfg.DescriptionFile, "description"), "{github}", cfg.Github);
            if (Encoding.UTF8.GetByteCount(description) > MaxTextBytes) return Fail("The description is too long (8000 bytes at most).");
            string changeNote = ReadText(dir, cfg.ChangeNoteFile, "change note").Replace("{version}", mod.Version);
            if (Encoding.UTF8.GetByteCount(changeNote) > MaxTextBytes) return Fail("The change note is too long (8000 bytes at most).");

            var pages = new List<LocalizedPage>();
            foreach (KeyValuePair<string, string> entry in cfg.DescriptionFiles)
            {
                string pageTitle = cfg.Titles.TryGetValue(entry.Key, out string t) && !string.IsNullOrWhiteSpace(t) ? t : title;
                string pageText = FillToken(ReadText(dir, entry.Value, entry.Key + " description"), "{github}", cfg.Github);
                if (Encoding.UTF8.GetByteCount(pageTitle) > MaxTitleBytes) return Fail("The " + entry.Key + " title is too long (128 bytes at most).");
                if (Encoding.UTF8.GetByteCount(pageText) > MaxTextBytes) return Fail("The " + entry.Key + " description is too long (8000 bytes at most).");
                pages.Add(new LocalizedPage { Language = entry.Key, Title = pageTitle, Description = pageText });
            }

            string idPath = Path.Combine(dir, IdName);
            string pendingPath = Path.Combine(dir, PendingName);
            ulong existingId = ReadId(idPath);
            // An item whose first upload never finished still needs its title, description and visibility.
            bool firstUpload = existingId == 0 || File.Exists(pendingPath);

            // ---- summary and confirmation ----
            Console.WriteLine("Mod          " + mod.Name + " " + mod.Version + "   (mod id: " + mod.Id + ")");
            Console.WriteLine("Mod folder   " + content);
            Console.WriteLine("             " + files.Length + " files, " + Size(contentBytes));
            Console.WriteLine("Preview      " + Path.GetFileName(preview) + " (" + Size(previewBytes) + ")");
            if (existingId == 0)
            {
                Console.WriteLine("Workshop     NEW item \"" + title + "\", visibility: " + cfg.VisibilityName);
            }
            else if (firstUpload)
            {
                Console.WriteLine("Workshop     item " + existingId + " (finishing its first upload), visibility: " + cfg.VisibilityName);
            }
            else
            {
                Console.WriteLine("Workshop     update of item " + existingId +
                    (cfg.UpdatePage ? " (files, preview, title and description" + (cfg.Tags.Count > 0 ? ", tags" : "") + ")" : " (files, preview and change note)"));
            }
            Console.WriteLine("Change note  " + FirstLine(changeNote));
            if (pages.Count > 0 && (firstUpload || cfg.UpdatePage))
                Console.WriteLine("Also         page in " + string.Join(", ", pages.Select(pg => pg.Language).ToArray()) + " (title and description)");
            Console.WriteLine();

            if (!skipConfirm)
            {
                Console.Write("Upload now? Type Y and press Enter: ");
                string answer = Console.ReadLine();
                if (!string.Equals(answer?.Trim(), "y", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Cancelled. Nothing was uploaded.");
                    return 2;
                }
                Console.WriteLine();
            }

            // ---- Steam ----
            string appIdPath = Path.Combine(dir, "steam_appid.txt");
            if (!File.Exists(appIdPath)) File.WriteAllText(appIdPath, AppId.ToString());
            Environment.SetEnvironmentVariable("SteamAppId", AppId.ToString());
            Environment.SetEnvironmentVariable("SteamGameId", AppId.ToString());

            Step("Connecting to Steam...");
            string initError = Steam.Init();
            if (initError != null)
                return Fail("Could not connect to Steam: " + initError + "\n" +
                            "Open the Steam app, sign in to the account that owns Probably Stolen, and run this again.");

            bool needsLegal = false;
            ulong id = existingId;
            if (id == 0)
            {
                Step("Creating the Workshop item...");
                CreateResult c = Steam.CreateItem(AppId);
                if (c.Result != Steam.ResultOK) return Fail("Steam did not create the item. " + Steam.Describe(c.Result));
                id = c.PublishedFileId;
                // Saved right away, so a failed upload never makes a second item; the marker
                // makes the next run send the page again if this first upload doesn't finish.
                File.WriteAllText(idPath, id.ToString());
                File.WriteAllText(pendingPath, "The first upload of Workshop item " + id + " has not finished yet.\r\n" +
                                               "The uploader deletes this file when it does.\r\n");
                needsLegal |= c.NeedsLegalAgreement;
                Console.WriteLine("  Item " + id + " created (id saved in " + IdName + ").");
            }

            ulong handle = Steam.StartItemUpdate(AppId, id);
            if (handle == Steam.InvalidUpdateHandle) return Fail("Steam could not start an update for item " + id + ".");
            if (firstUpload || cfg.UpdatePage)
            {
                Require(Steam.SetItemTitle(handle, title), "title");
                Require(Steam.SetItemDescription(handle, description), "description");
                // Tags are only sent when workshop.cfg lists some: sending an empty list (to clear them)
                // made Steam answer EResult 2 on an update.
                if (cfg.Tags.Count > 0) Require(Steam.SetItemTags(handle, cfg.Tags), "tags");
            }
            if (firstUpload) Require(Steam.SetItemVisibility(handle, cfg.Visibility), "visibility");
            Require(Steam.SetItemContent(handle, content), "mod folder");
            Require(Steam.SetItemPreview(handle, preview), "preview image");

            Step("Uploading...");
            string lastLine = null;
            SubmitResult s = Steam.SubmitItemUpdate(handle, changeNote, (status, done, total) =>
            {
                string line = "  " + StatusText(status) + (total > 0 ? "  " + Size((long)done) + " / " + Size((long)total) : "");
                if (line == lastLine) return;
                Console.Write("\r" + line.PadRight(Math.Max(lastLine?.Length ?? 0, line.Length)));
                lastLine = line;
            });
            if (lastLine != null) Console.WriteLine();
            if (s.Result != Steam.ResultOK) return Fail("The upload failed. " + Steam.Describe(s.Result) + "\nRun the uploader again to retry; it reuses item " + id + ".");
            needsLegal |= s.NeedsLegalAgreement;
            if (File.Exists(pendingPath)) File.Delete(pendingPath);

            // Each translated page is its own small update: language, title and description, no files.
            if (firstUpload || cfg.UpdatePage)
            {
                foreach (LocalizedPage page in pages)
                {
                    Step("Sending the " + page.Language + " page...");
                    ulong pageHandle = Steam.StartItemUpdate(AppId, id);
                    if (pageHandle == Steam.InvalidUpdateHandle) return Fail("The files were uploaded, but Steam could not start the " + page.Language + " page.");
                    Require(Steam.SetItemUpdateLanguage(pageHandle, page.Language), page.Language + " language");
                    Require(Steam.SetItemTitle(pageHandle, page.Title), page.Language + " title");
                    Require(Steam.SetItemDescription(pageHandle, page.Description), page.Language + " description");
                    SubmitResult pr = Steam.SubmitItemUpdate(pageHandle, "", null);
                    if (pr.Result != Steam.ResultOK)
                        return Fail("The files and the English page were uploaded, but Steam refused the " + page.Language + " page. " + Steam.Describe(pr.Result));
                    Console.WriteLine("  " + page.Language + " page sent.");
                }
            }

            // ---- done ----
            string url = "https://steamcommunity.com/sharedfiles/filedetails/?id=" + id;
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(firstUpload ? "Uploaded! The Workshop item is ready." : "Update uploaded!");
            Console.ResetColor();
            Console.WriteLine("  " + url);
            if (firstUpload && cfg.Visibility != Steam.VisibilityPublic)
                Console.WriteLine("  It is " + cfg.VisibilityName + " for now. Check the page, then use 'Visibility' on the right to make it Public.");
            if (needsLegal)
            {
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Steam needs you to accept the Workshop legal agreement once.");
                Console.WriteLine("Until you do, the item stays hidden from everyone but you. Opening the agreement page...");
                Console.ResetColor();
                Open("https://steamcommunity.com/sharedfiles/workshoplegalagreement");
            }
            Open("steam://url/CommunityFilePage/" + id);
            return 0;
        }

        // ---- helpers ----

        private static void Require(bool ok, string what)
        {
            if (!ok) throw new SteamException("Steam did not accept the " + what + ". Check it in " + ConfigName + " and try again.");
        }

        private static string StatusText(int status)
        {
            switch (status)
            {
                case 1: return "Preparing...";
                case 2: return "Preparing files...";
                case 3: return "Uploading files...";
                case 4: return "Uploading preview...";
                case 5: return "Saving on Steam...";
                default: return "Working...";
            }
        }

        private static string FullPath(string dir, string path) => Path.GetFullPath(Path.Combine(dir, path ?? ""));

        private static string ReadText(string dir, string file, string what)
        {
            if (string.IsNullOrWhiteSpace(file)) return "";
            string path = FullPath(dir, file);
            if (!File.Exists(path)) throw new SteamException("The " + what + " file was not found:\n  " + path);
            return File.ReadAllText(path, Encoding.UTF8).Replace("\r\n", "\n").Trim();
        }

        /// <summary>Replaces <paramref name="token"/> with <paramref name="value"/>; with no value, drops the lines that use it.</summary>
        private static string FillToken(string text, string token, string value)
        {
            if (!string.IsNullOrWhiteSpace(value)) return text.Replace(token, value.Trim());
            var kept = text.Split(new[] { '\n' }).Where(line => line.IndexOf(token, StringComparison.Ordinal) < 0);
            return string.Join("\n", kept.ToArray()).Trim();
        }

        private static ulong ReadId(string path)
        {
            if (!File.Exists(path)) return 0;
            string text = File.ReadAllText(path).Trim();
            if (text.Length == 0) return 0;
            if (!ulong.TryParse(text, out ulong id)) throw new SteamException(IdName + " does not contain a Workshop item id: \"" + text + "\"");
            return id;
        }

        private static string FirstLine(string text)
        {
            if (string.IsNullOrEmpty(text)) return "(none)";
            string first = text.Split(new[] { '\n' })[0].Trim();
            return first.Length > 70 ? first.Substring(0, 67) + "..." : first;
        }

        private static string Size(long bytes)
        {
            if (bytes < 1024) return bytes + " B";
            if (bytes < 1024 * 1024) return (bytes / 1024.0).ToString("0.0") + " KB";
            return (bytes / (1024.0 * 1024.0)).ToString("0.0") + " MB";
        }

        private static void Open(string target)
        {
            try { Process.Start(new ProcessStartInfo(target) { UseShellExecute = true }); }
            catch { Console.WriteLine("  (Could not open " + target + " automatically.)"); }
        }

        private static void Heading(string text)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(text);
            Console.WriteLine(new string('-', text.Length));
            Console.ResetColor();
            Console.WriteLine();
        }

        private static void Step(string text)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(text);
            Console.ResetColor();
        }

        private static int Fail(string message)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("ERROR: " + message);
            Console.ResetColor();
            return 1;
        }
    }

    /// <summary>workshop.cfg: "name = value" lines, # starts a comment.</summary>
    internal sealed class Config
    {
        public string Content, Title, DescriptionFile, Preview, ChangeNoteFile, Github;
        public List<string> Tags = new List<string>();
        public Dictionary<string, string> Titles = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        public Dictionary<string, string> DescriptionFiles = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        public int Visibility = Steam.VisibilityPrivate;
        public string VisibilityName = "private";
        public bool UpdatePage;

        public static Config Load(string path)
        {
            var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (line.Length == 0 || line.StartsWith("#")) continue;
                int eq = line.IndexOf('=');
                if (eq <= 0) throw new SteamException(Path.GetFileName(path) + ", line " + (i + 1) + ": expected 'name = value'.");
                values[line.Substring(0, eq).Trim()] = line.Substring(eq + 1).Trim();
            }

            string Get(string key) => values.TryGetValue(key, out string v) ? v : null;
            var cfg = new Config
            {
                Content = Get("content"),
                Title = Get("title"),
                DescriptionFile = Get("description_file"),
                Preview = Get("preview"),
                ChangeNoteFile = Get("changenote_file"),
                Github = Get("github"),
                UpdatePage = IsYes(Get("update_page")),
            };
            if (string.IsNullOrWhiteSpace(cfg.Content)) throw new SteamException("'content' is missing in " + Path.GetFileName(path) + ".");
            if (string.IsNullOrWhiteSpace(cfg.Preview)) throw new SteamException("'preview' is missing in " + Path.GetFileName(path) + ".");

            foreach (KeyValuePair<string, string> kv in values)
            {
                if (kv.Key.StartsWith("title.", StringComparison.OrdinalIgnoreCase))
                    cfg.Titles[kv.Key.Substring(6).Trim().ToLowerInvariant()] = kv.Value;
                else if (kv.Key.StartsWith("description_file.", StringComparison.OrdinalIgnoreCase) && kv.Value.Length > 0)
                    cfg.DescriptionFiles[kv.Key.Substring(17).Trim().ToLowerInvariant()] = kv.Value;
            }

            string tags = Get("tags");
            if (!string.IsNullOrWhiteSpace(tags))
                cfg.Tags = tags.Split(new[] { ',' }).Select(t => t.Trim()).Where(t => t.Length > 0).ToList();

            string vis = (Get("visibility") ?? "private").Trim().ToLowerInvariant();
            switch (vis)
            {
                case "public": cfg.Visibility = Steam.VisibilityPublic; break;
                case "friends": case "friendsonly": case "friends-only": cfg.Visibility = Steam.VisibilityFriendsOnly; vis = "friends-only"; break;
                case "unlisted": cfg.Visibility = Steam.VisibilityUnlisted; break;
                case "private": cfg.Visibility = Steam.VisibilityPrivate; break;
                default: throw new SteamException("visibility must be public, friends, unlisted or private (found \"" + vis + "\").");
            }
            cfg.VisibilityName = vis;
            return cfg;
        }

        private static bool IsYes(string v) =>
            v != null && (v.Equals("yes", StringComparison.OrdinalIgnoreCase) || v.Equals("true", StringComparison.OrdinalIgnoreCase) || v == "1");
    }

    internal sealed class LocalizedPage
    {
        public string Language, Title, Description;
    }

    /// <summary>ID, name and version from the mod's manifest.xml.</summary>
    internal sealed class ModInfo
    {
        public string Id, Name, Version;

        public static ModInfo Read(string path)
        {
            var doc = new XmlDocument();
            doc.Load(path);
            XmlElement root = doc.DocumentElement;
            string Text(string name) => root?[name]?.InnerText?.Trim();
            var info = new ModInfo { Id = Text("ID"), Name = Text("Name"), Version = Text("ModVersion") };
            if (string.IsNullOrEmpty(info.Id)) throw new SteamException("manifest.xml has no <ID>.");
            if (string.IsNullOrEmpty(info.Name)) info.Name = info.Id;
            if (string.IsNullOrEmpty(info.Version)) info.Version = "?";
            return info;
        }
    }
}
