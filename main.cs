// =============================================================================
// Streamer.bot Multirank System (sbot_multirank)
// Version: 2.0.2
// Author:  NEoShadow02
// Repo:    https://github.com/neoshadow02/sbot_multirank
//
// Compatible with: C# 7.3 / .NET Framework 4.8 (Streamer.bot v0.2.4+ / v1.0+)
// Required References:
//   - C:\Windows\Microsoft.NET\Framework64\v4.0.30319\mscorlib.dll
//   - C:\Windows\Microsoft.NET\Framework64\v4.0.30319\System.dll
//   - C:\Windows\Microsoft.NET\Framework64\v4.0.30319\System.Core.dll
//   - .\Newtonsoft.Json.dll
//   - C:\Windows\Microsoft.NET\Framework64\v4.0.30319\WPF\PresentationFramework.dll
//   - C:\Windows\Microsoft.NET\Framework64\v4.0.30319\WPF\PresentationCore.dll
//   - C:\Windows\Microsoft.NET\Framework64\v4.0.30319\WPF\WindowsBase.dll
//   - C:\Windows\Microsoft.NET\Framework64\v4.0.30319\System.Xaml.dll
// =============================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

public class CPHInline
{
    // =========================================================================
    // CONSTANTS & CONFIGURATION KEYS
    // =========================================================================
    private const string ScriptVersion = "2.1.1";
    private const string GitHubRepoOwner = "neoshadow02";
    private const string GitHubRepoName = "sbot_multirank";
    private const string GitHubRepoUrl = "https://github.com/" + GitHubRepoOwner + "/" + GitHubRepoName;
    private const string GitHubLatestReleaseUrl = "https://api.github.com/repos/" + GitHubRepoOwner + "/" + GitHubRepoName + "/releases/latest";
    private const string GitHubDevCommitUrl = "https://api.github.com/repos/" + GitHubRepoOwner + "/" + GitHubRepoName + "/commits/dev";
    private const string GitHubDevCommitsListUrl = "https://api.github.com/repos/" + GitHubRepoOwner + "/" + GitHubRepoName + "/commits?sha=dev&per_page=25";
    private const string GitHubReleasesListUrl = "https://api.github.com/repos/" + GitHubRepoOwner + "/" + GitHubRepoName + "/releases?per_page=15";
    private const string GitHubReleasesFallbackUrl = "https://github.com/" + GitHubRepoOwner + "/" + GitHubRepoName + "/releases/latest";
    private const string GitHubReleaseUrlPrefix = "https://github.com/" + GitHubRepoOwner + "/" + GitHubRepoName + "/";
    private const string GitHubRawFileUrlTemplate = "https://raw.githubusercontent.com/" + GitHubRepoOwner + "/" + GitHubRepoName + "/{0}/{1}";
    private const bool RequireSha256Verification = true; // Strict supply-chain integrity check against SHA256SUMS
    private const string Sha256SumsFileName = "SHA256SUMS";
    private const int MaxSha256SumsBytes = 64 * 1024;
    private const string PluginsRootFolderName = "plugins";
    private const string PluginUpdatesFolderName = "updates";
    private const string PluginDataFolderName = "data";
    private const string DefaultBackupFolderName = "backups";
    private const string DefaultExportsFolderName = "exports";
    private const string CoreCSharpSubActionId = "90af9575-aa1c-4402-8697-8fe24bd61c0f";
    private const string DefaultQueueId = "00000000-0000-0000-0000-000000000000";
    private const string SettingsFileName = "settings.json";
    private const int SettingsBackupKeepCount = 10;
    private const string PluginReadmeLinkFileName = "readme.lnk";
    private const string PluginReadmeUrlFallbackFileName = "readme.url";
    private const string GitHubTokenFileName = "github_token.txt";
    private const string GitHubTokenEnvVar = "SBOT_MULTIRANK_GITHUB_TOKEN";
    private const string LogTag = "[Multirank]";
    private const string GlobalPrefix = "sbot_multirank_";
    private const string LegacyGlobalPrefix = "MULTIRANK_";
    private const string VarLeaderboardPrefix = GlobalPrefix + "leaderboard_";

    private const int UpdateCheckIntervalHours = 24;
    private const int ManualUpdateCooldownSeconds = 15;
    private const int ResetConfirmTimeoutSeconds = 30;
    private const int UpdateCheckTimeoutMs = 8000;
    private const int UpdateDownloadTimeoutMs = 15000;
    private const int MaxChatMessageLength = 490;
    private const int MaxLeaderboardEntries = 100;
    private const int MaxTopPlaces = 25;
    private const int MaxRankDefinitions = 200;
    private const int MaxMultiSystems = 10;
    private const int DefaultMultiDelayMs = 300;
    private const int MaxMultiDelayMs = 5000;
    private const int MaxReleaseJsonBytes = 512 * 1024;             // 512 KB
    private const int MaxChangelogJsonBytes = 512 * 1024;           // 512 KB
    private const int MaxImportDownloadBytes = 2 * 1024 * 1024;     // 2 MB
    private const int MaxImportDecompressedBytes = 4 * 1024 * 1024; // 4 MB (zip-bomb protection)

    private const string VarLanguage = GlobalPrefix + "multirankLanguage";
    private const string VarDebug = GlobalPrefix + "multirankDebug";
    private const string VarBotGroupName = GlobalPrefix + "multirankBotGroupName";
    private const string VarBackupFolder = GlobalPrefix + "multirankBackupFolder";
    private const string VarSendChatResponses = GlobalPrefix + "multirankSendChatResponses";
    private const string VarCheckForUpdates = GlobalPrefix + "multirankCheckForUpdates";
    private const string VarUpdateNotifyChat = GlobalPrefix + "multirankUpdateNotifyChat";
    private const string VarUpdateChannel = GlobalPrefix + "updateChannel";
    private const string VarScriptVersion = GlobalPrefix + "script_version";
    private const string VarLatestVersion = GlobalPrefix + "latest_version";
    private const string VarInstalledDevSha = GlobalPrefix + "installed_dev_sha";
    private const string VarLastDevSha = GlobalPrefix + "last_dev_sha";
    private const string VarUpdateAvailable = GlobalPrefix + "update_available";
    private const string VarLastUpdateCheckIso = GlobalPrefix + "last_update_check_iso";
    private const string VarLastManualUpdateIso = GlobalPrefix + "last_manual_update_iso";
    private const string VarKnownSystems = GlobalPrefix + "knownSystems";

    private static readonly object StateLock = new object();
    private static readonly object SettingsLock = new object();
    private static readonly object GuiLock = new object();
    private static Window ActiveSettingsWindow = null;
    private static MultirankSettings CachedSettings = null;
    private static DateTime CachedSettingsMtimeUtc = DateTime.MinValue;
    private static string PendingResetSystem = null;
    private static string PendingResetUser = null;
    private static DateTime PendingResetExpiresUtc = DateTime.MinValue;
    private static readonly TimeSpan RegexTimeout = TimeSpan.FromMilliseconds(200);

    [DllImport("dwmapi.dll", PreserveSig = true)]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

    private static readonly Regex StrictTagNameRegex = new Regex(
        @"^[vV]?\d+\.\d+(?:\.\d+){0,2}(?:-[0-9A-Za-z.-]+)?$",
        RegexOptions.Compiled,
        RegexTimeout);

    private static readonly Regex StrictCleanVersionRegex = new Regex(
        @"^\d+\.\d+(?:\.\d+){0,2}$",
        RegexOptions.Compiled,
        RegexTimeout);

    private static readonly Regex StrictCommitShaRegex = new Regex(
        @"^[0-9a-fA-F]{7,64}$",
        RegexOptions.Compiled,
        RegexTimeout);

    private static readonly Regex StrictUpdateFolderRegex = new Regex(
        @"^(?:\d+\.\d+(?:\.\d+){0,2}|dev-[0-9a-fA-F]{7,12})$",
        RegexOptions.Compiled,
        RegexTimeout);

    private static readonly string[] CustomMessageKeys = new string[]
    {
        "mrMsgNoRank",
        "mrMsgMaxRank",
        "mrMsgUserRank",
        "mrMsgUserRankMax",
        "mrMsgSystemNotFound",
        "mrMsgPointsSet",
        "mrMsgPointsReset",
        "mrMsgPointsAdded",
        "mrMsgPointsRemoved",
        "mrMsgPointsRemovedReset",
        "mrMsgMissingTargetUser",
        "mrMsgInvalidPoints",
        "mrMsgLeaderboardHeader",
        "mrMsgLeaderboardEmpty",
        "mrMsgLeaderboardEntry",
        "mrMsgPointsUnit",
        "mrMsgPermissionDenied",
        "mrMsgSystemInitialized",
        "mrMsgSystemReset",
        "mrMsgSystemResetConfirm",
        "mrMsgSystemResetFailed",
        "mrMsgSystemResetCancelled",
        "mrMsgSystemResetNoPending",
        "mrMsgSystemResetUsage",
        "mrMsgExportSuccess",
        "mrMsgImportSuccess",
        "mrMsgUpdateAvailable",
        "mrMsgUpdateUpToDate",
        "mrMsgUpdateCheckFailed",
        "mrMsgUpdateDenied",
        "mrMsgUpdateDownloadSuccess",
        "mrMsgUpdateDownloadFileOnly",
        "mrMsgUpdateDownloadFailed",
        "mrMsgUpdateDownloadDenied"
    };

    // =========================================================================
    // DATA STRUCTURES
    // =========================================================================
    public class RankData
    {
        public string Rank { get; set; }
        public int Points { get; set; }
    }

    public class LeaderboardEntry
    {
        public string Username { get; set; }
        public string UserId { get; set; }
        public int Points { get; set; }
    }

    public class MultiQueryPreset
    {
        public string Name { get; set; } = "default";
        public string Systems { get; set; } = "Zelda, Giveaway";
        public int TopPlaces { get; set; } = 10;
        public int DelayMs { get; set; } = DefaultMultiDelayMs;
        public bool SkipEmpty { get; set; } = false;
        public bool SendChat { get; set; } = true;
    }

    public class MultirankSettings
    {
        public string Language { get; set; } = "";
        public bool Debug { get; set; } = true;
        public string BotGroupName { get; set; } = "";
        public string BackupFolder { get; set; } = "";
        public bool SendChatResponses { get; set; } = true;
        public bool CheckForUpdates { get; set; } = true;
        public bool UpdateNotifyChat { get; set; } = true;
        public string UpdateChannel { get; set; } = "stable";
        public int MultiDefaultDelayMs { get; set; } = DefaultMultiDelayMs;
        public bool MultiDefaultSkipEmpty { get; set; } = false;
        public List<MultiQueryPreset> MultiPresets { get; set; } = new List<MultiQueryPreset>();
        public Dictionary<string, string> CustomMessages { get; set; } = new Dictionary<string, string>(StringComparer.Ordinal);
    }

    private class UpdateCheckResult
    {
        public bool Success;
        public bool UpdateAvailable;
        public string Channel;
        public string LatestLabel;
        public string FolderName;
        public string DownloadRef;
        public string ReleaseUrl;
        public string ErrorMessage;
    }

    private class UpdateDownloadResult
    {
        public bool Success;
        public bool AlreadyUpToDate;
        public bool CopiedToClipboard;
        public string Channel;
        public string TargetLabel;
        public string FilePath;
        public string ReleaseUrl;
        public string ErrorMessage;
    }

    private class ChangelogEntry
    {
        public string TagOrSha;
        public string TypeBadge;
        public string BadgeBg;
        public string BadgeFg;
        public string Title;
        public string DateText;
        public string Url;
    }

    // =========================================================================
    // JSON SETTINGS PERSISTENCE (plugins\sbot_multirank\data\settings.json)
    // =========================================================================
    protected virtual string GetSettingsFilePath()
    {
        return Path.Combine(GetDataDirectory(), SettingsFileName);
    }

    private static string NormalizeUpdateChannel(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return "stable";
        string s = raw.Trim().ToLowerInvariant();
        if (s == "dev" || s == "beta" || s == "develop") return "dev";
        return "stable";
    }

    private MultirankSettings GetSettings()
    {
        lock (SettingsLock)
        {
            string path = GetSettingsFilePath();
            if (File.Exists(path))
            {
                try
                {
                    DateTime mtime = File.GetLastWriteTimeUtc(path);
                    if (CachedSettings != null && mtime == CachedSettingsMtimeUtc)
                        return CachedSettings;

                    string json = File.ReadAllText(path, Encoding.UTF8);
                    MultirankSettings loaded = JsonConvert.DeserializeObject<MultirankSettings>(json) ?? new MultirankSettings();
                    NormalizeSettings(loaded);
                    CachedSettings = loaded;
                    CachedSettingsMtimeUtc = mtime;
                    return loaded;
                }
                catch (Exception ex)
                {
                    CPH.LogWarn(LogTag + " Could not read settings.json, using defaults: " + SanitizeLogText(ex.Message));
                }
            }
            else if (CachedSettings == null && HasLegacySettings())
            {
                MultirankSettings migrated = ReadLegacySettings();
                SaveSettingsInternal(migrated, createBackup: false);
                CPH.LogInfo(LogTag + " Auto-migrated legacy settings to plugins\\" + GitHubRepoName + "\\data\\settings.json.");
                return migrated;
            }

            if (CachedSettings == null)
            {
                CachedSettings = new MultirankSettings();
                NormalizeSettings(CachedSettings);
            }
            return CachedSettings;
        }
    }

    private void NormalizeSettings(MultirankSettings s)
    {
        if (s == null) return;
        s.Language = NormalizeLanguage(s.Language);
        s.UpdateChannel = NormalizeUpdateChannel(s.UpdateChannel);
        if (s.BotGroupName == null) s.BotGroupName = "";
        if (s.BackupFolder == null) s.BackupFolder = "";
        if (s.MultiDefaultDelayMs < 0) s.MultiDefaultDelayMs = 0;
        if (s.MultiDefaultDelayMs > MaxMultiDelayMs) s.MultiDefaultDelayMs = MaxMultiDelayMs;
        if (s.MultiPresets == null)
            s.MultiPresets = new List<MultiQueryPreset>();

        var cleanedPresets = new List<MultiQueryPreset>();
        var seenNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        for (int i = 0; i < s.MultiPresets.Count; i++)
        {
            MultiQueryPreset p = s.MultiPresets[i];
            if (p == null) continue;
            string pName = (p.Name ?? "").Trim();
            if (string.IsNullOrEmpty(pName))
                pName = "preset_" + (cleanedPresets.Count + 1).ToString(CultureInfo.InvariantCulture);
            if (!seenNames.Add(pName))
                continue;
            p.Name = pName;
            p.Systems = (p.Systems ?? "").Trim();
            if (p.TopPlaces < 1) p.TopPlaces = 1;
            if (p.TopPlaces > MaxTopPlaces) p.TopPlaces = MaxTopPlaces;
            if (p.DelayMs < 0) p.DelayMs = 0;
            if (p.DelayMs > MaxMultiDelayMs) p.DelayMs = MaxMultiDelayMs;
            cleanedPresets.Add(p);
        }

        if (cleanedPresets.Count == 0)
        {
            cleanedPresets.Add(new MultiQueryPreset
            {
                Name = "default",
                Systems = "Zelda, Giveaway",
                TopPlaces = 10,
                DelayMs = s.MultiDefaultDelayMs,
                SkipEmpty = s.MultiDefaultSkipEmpty,
                SendChat = true
            });
        }
        s.MultiPresets = cleanedPresets;

        if (s.CustomMessages == null)
            s.CustomMessages = new Dictionary<string, string>(StringComparer.Ordinal);
    }

    private void SaveSettingsWithBackup(MultirankSettings s)
    {
        lock (SettingsLock)
        {
            SaveSettingsInternal(s, createBackup: true);
        }
    }

    private void SaveSettingsInternal(MultirankSettings s, bool createBackup)
    {
        NormalizeSettings(s);
        EnsurePluginDirectoryAndReadmeLink();

        string dataDir = GetDataDirectory();
        Directory.CreateDirectory(dataDir);
        string path = GetSettingsFilePath();

        if (createBackup && File.Exists(path))
        {
            try
            {
                string backupDir = GetDefaultBackupDirectory();
                Directory.CreateDirectory(backupDir);
                string stamp = GetUtcNow().ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture);
                string backupPath = Path.Combine(backupDir, "settings_" + stamp + ".json");
                File.Copy(path, backupPath, true);
                RotateSettingsBackups(backupDir, SettingsBackupKeepCount);
            }
            catch (Exception ex)
            {
                CPH.LogWarn(LogTag + " Settings backup failed: " + SanitizeLogText(ex.Message));
            }
        }

        string tmpPath = path + ".tmp";
        string json = JsonConvert.SerializeObject(s, Formatting.Indented);
        File.WriteAllText(tmpPath, json, new UTF8Encoding(false));
        if (File.Exists(path))
            File.Replace(tmpPath, path, null);
        else
            File.Move(tmpPath, path);

        CachedSettings = s;
        CachedSettingsMtimeUtc = File.GetLastWriteTimeUtc(path);
    }

    private void RotateSettingsBackups(string backupDir, int keepCount)
    {
        try
        {
            string[] files = Directory.GetFiles(backupDir, "settings_*.json");
            if (files.Length <= keepCount) return;
            Array.Sort(files, StringComparer.OrdinalIgnoreCase);
            int toDelete = files.Length - keepCount;
            for (int i = 0; i < toDelete; i++)
            {
                try { File.Delete(files[i]); } catch { }
            }
        }
        catch { }
    }

    private string GetLegacyOrCurrentGlobal(string unifiedKey)
    {
        string v = GetGlobalStringRaw(unifiedKey);
        if (!string.IsNullOrEmpty(v)) return v;
        if (unifiedKey != null && unifiedKey.StartsWith(GlobalPrefix, StringComparison.Ordinal))
            return GetGlobalStringRaw(LegacyGlobalPrefix + unifiedKey.Substring(GlobalPrefix.Length));
        return "";
    }

    private string GetLegacyOrCurrentGlobalPreserveSpaces(string unifiedKey)
    {
        string v = GetGlobalStringPreserveSpaces(unifiedKey);
        if (!string.IsNullOrEmpty(v)) return v;
        if (unifiedKey != null && unifiedKey.StartsWith(GlobalPrefix, StringComparison.Ordinal))
            return GetGlobalStringPreserveSpaces(LegacyGlobalPrefix + unifiedKey.Substring(GlobalPrefix.Length));
        return "";
    }

    private bool HasLegacySettings()
    {
        string[] legacyVars = new string[]
        {
            VarLanguage, VarDebug, VarBotGroupName, VarBackupFolder,
            VarSendChatResponses, VarCheckForUpdates, VarUpdateNotifyChat, VarUpdateChannel
        };
        for (int i = 0; i < legacyVars.Length; i++)
        {
            if (!string.IsNullOrEmpty(GetLegacyOrCurrentGlobal(legacyVars[i])))
                return true;
        }
        for (int i = 0; i < CustomMessageKeys.Length; i++)
        {
            string key = CustomMessageKeys[i];
            string val = GetLegacyOrCurrentGlobalPreserveSpaces(GlobalPrefix + key);
            if (!string.IsNullOrEmpty(val) && val != GetBuiltInMessage(key, "de") && val != GetBuiltInMessage(key, "en"))
                return true;
        }
        return false;
    }

    private MultirankSettings ReadLegacySettings()
    {
        var s = new MultirankSettings();
        string rawLang = GetLegacyOrCurrentGlobal(VarLanguage);
        if (!string.IsNullOrEmpty(rawLang)) s.Language = NormalizeLanguage(rawLang);

        if (TryParseBool(GetLegacyOrCurrentGlobal(VarDebug), out bool dbg)) s.Debug = dbg;
        string botGrp = GetLegacyOrCurrentGlobal(VarBotGroupName);
        if (!string.IsNullOrEmpty(botGrp)) s.BotGroupName = botGrp;
        string bkpDir = GetLegacyOrCurrentGlobal(VarBackupFolder);
        if (!string.IsNullOrEmpty(bkpDir)) s.BackupFolder = bkpDir;
        if (TryParseBool(GetLegacyOrCurrentGlobal(VarSendChatResponses), out bool sendChat)) s.SendChatResponses = sendChat;
        if (TryParseBool(GetLegacyOrCurrentGlobal(VarCheckForUpdates), out bool chkUpd)) s.CheckForUpdates = chkUpd;
        if (TryParseBool(GetLegacyOrCurrentGlobal(VarUpdateNotifyChat), out bool notifyChat)) s.UpdateNotifyChat = notifyChat;
        string chan = GetLegacyOrCurrentGlobal(VarUpdateChannel);
        if (!string.IsNullOrEmpty(chan)) s.UpdateChannel = NormalizeUpdateChannel(chan);

        for (int i = 0; i < CustomMessageKeys.Length; i++)
        {
            string key = CustomMessageKeys[i];
            string val = GetLegacyOrCurrentGlobalPreserveSpaces(GlobalPrefix + key);
            if (!string.IsNullOrEmpty(val))
                s.CustomMessages[key] = val;
        }
        NormalizeSettings(s);
        return s;
    }

    // =========================================================================
    // ENTRY POINT 1: INITIALIZE RANK SYSTEM
    // =========================================================================
    public bool InitializeRankSystem()
    {
        return InizialRankSystem();
    }

    // Legacy method name kept for 100% backwards compatibility with existing actions
    public bool InizialRankSystem()
    {
        try
        {
            string lang = GetLanguage();
            SyncSettingsFromArgs(lang);

            if (!HasBroadcasterPermission(out string callerName))
            {
                CPH.LogWarn(LogTag + " Broadcaster permission denied (triggerName='" + SanitizeLogText(GetArgString("triggerName")) +
                    "', triggerCategory='" + SanitizeLogText(GetArgString("triggerCategory")) +
                    "', eventSource='" + SanitizeLogText(GetArgString("eventSource")) +
                    "', commandSource='" + SanitizeLogText(GetArgString("commandSource")) + "').");
                if (ShouldSendChatResponses())
                    SafeSendMessage(Msg("mrMsgPermissionDenied", lang).Replace("%user%", SanitizeUserName(callerName)));
                return true;
            }

            EnsurePluginDirectoryAndReadmeLink();

            bool debug = GetArgBool("debug", IsConfigBoolTrue("multirankDebug", VarDebug, true));
            string systemName = GetSystemName();

            List<RankData> rankList = new List<RankData>();
            int configuredCount = GetArgInt("rankCount", 0);
            int maxRanks = (configuredCount > 0 && configuredCount <= MaxRankDefinitions) ? configuredCount : MaxRankDefinitions;
            for (int i = 1; i <= maxRanks; i++)
            {
                string nameKey = "rank_" + i + "_name";
                string pointsKey = "rank_" + i + "_points";
                string rankName = GetArgString(nameKey);
                string pointsRaw = GetArgString(pointsKey);

                if (string.IsNullOrEmpty(rankName) && string.IsNullOrEmpty(pointsRaw))
                    break;

                if (!string.IsNullOrEmpty(rankName) && TryParseInt(pointsRaw, out int points))
                {
                    if (points < 0) points = 0;
                    rankList.Add(new RankData { Rank = rankName, Points = points });
                }
            }

            rankList.Sort(CompareRankAscending);

            lock (StateLock)
            {
                CPH.SetGlobalVar(systemName, JsonConvert.SerializeObject(rankList), true);
                RegisterKnownSystemUnsafe(systemName);
            }

            if (debug)
                CPH.LogInfo(LogTag + " Initialized rank system '" + SanitizeLogText(systemName) + "' with " + rankList.Count + " ranks.");

            CPH.SetArgument("rankCount", rankList.Count);
            CPH.SetArgument("rankSystemName", systemName);
            return true;
        }
        catch (Exception ex)
        {
            CPH.LogError(LogTag + " Error in InizialRankSystem: " + SanitizeLogText(ex.Message));
            return false;
        }
    }

    // =========================================================================
    // ENTRY POINT 2: QUERY USER RANK & POINTS (e.g. !gs [@user] / !rank [@user])
    // =========================================================================
    public bool Execute()
    {
        return QueryUserRankInternal(true, false);
    }

    // =========================================================================
    // ENTRY POINT 2b: QUERY USER RANK & POINTS SILENTLY (SUBACTION ARGUMENTS ONLY)
    // =========================================================================
    public bool GetUserRankSilent()
    {
        return QueryUserRankInternal(false, false);
    }

    // =========================================================================
    // ENTRY POINT 2c: MULTI-SYSTEM USER RANK (e.g. !rank = !zrank + !gs)
    // =========================================================================
    public bool GetMultiUserRank()
    {
        return QueryUserRankInternal(true, true);
    }

    // =========================================================================
    // ENTRY POINT 2d: MULTI-SYSTEM USER RANK SILENTLY (SUBACTION ARGUMENTS ONLY)
    // =========================================================================
    public bool GetMultiUserRankSilent()
    {
        return QueryUserRankInternal(false, true);
    }

    private bool QuerySingleUserRank(
        string targetUser,
        string systemName,
        string lang,
        out string currentRank,
        out int currentPoints,
        out string nextRankName,
        out int pointsNeeded,
        out int nextRankPoints,
        out int maxRankPoints,
        out bool isMaxRank,
        out string chatMessage,
        out bool isInitialized)
    {
        string varName = "watchtimePoints_" + systemName;
        List<RankData> ranks = LoadRanksDescending(systemName);
        if (ranks == null || ranks.Count == 0)
        {
            CPH.LogWarn(LogTag + " Rank system '" + SanitizeLogText(systemName) + "' is not initialized.");
            isInitialized = false;
            currentRank = Msg("mrMsgNoRank", lang);
            currentPoints = 0;
            nextRankName = "";
            pointsNeeded = 0;
            nextRankPoints = 0;
            maxRankPoints = 0;
            isMaxRank = false;
            chatMessage = Msg("mrMsgSystemNotFound", lang).Replace("%system%", SanitizeUserName(systemName));
            return true;
        }

        isInitialized = true;
        currentPoints = GetUserPointsSafe(targetUser, varName);
        currentRank = Msg("mrMsgNoRank", lang);
        for (int i = 0; i < ranks.Count; i++)
        {
            if (currentPoints >= ranks[i].Points)
            {
                currentRank = ranks[i].Rank;
                break;
            }
        }

        // ranks is sorted descending, so the lowest rank above currentPoints is the last matching item
        RankData nextRankData = null;
        for (int i = ranks.Count - 1; i >= 0; i--)
        {
            if (ranks[i].Points > currentPoints)
            {
                nextRankData = ranks[i];
                break;
            }
        }

        isMaxRank = nextRankData == null;
        nextRankName = nextRankData != null ? nextRankData.Rank : Msg("mrMsgMaxRank", lang);
        pointsNeeded = nextRankData != null ? (nextRankData.Points - currentPoints) : 0;
        nextRankPoints = nextRankData != null ? nextRankData.Points : 0;
        maxRankPoints = ranks[0].Points;

        string templateKey = nextRankData != null ? "mrMsgUserRank" : "mrMsgUserRankMax";
        chatMessage = Msg(templateKey, lang)
            .Replace("%user%", SanitizeUserName(targetUser))
            .Replace("%targetUser%", SanitizeUserName(targetUser))
            .Replace("%system%", SanitizeUserName(systemName))
            .Replace("%points%", currentPoints.ToString(CultureInfo.InvariantCulture))
            .Replace("%currentPoints%", currentPoints.ToString(CultureInfo.InvariantCulture))
            .Replace("%rank%", currentRank)
            .Replace("%currentRank%", currentRank)
            .Replace("%nextRank%", nextRankName)
            .Replace("%pointsNeeded%", pointsNeeded.ToString(CultureInfo.InvariantCulture));
        return true;
    }

    private bool QueryUserRankInternal(bool sendChatMessage, bool preferDefaultPreset)
    {
        try
        {
            string lang = GetLanguage();
            SyncSettingsFromArgs(lang);

            string inputTarget = GetArgString("input0").TrimStart('@');
            string argTarget = GetArgString("targetUser").TrimStart('@');
            string targetUser;
            if (!string.IsNullOrEmpty(inputTarget))
            {
                targetUser = (!string.IsNullOrEmpty(argTarget) && string.Equals(argTarget, inputTarget, StringComparison.OrdinalIgnoreCase))
                    ? argTarget
                    : inputTarget;
            }
            else
            {
                targetUser = argTarget;
            }
            if (string.IsNullOrEmpty(targetUser))
                targetUser = GetArgString("userName");
            if (string.IsNullOrEmpty(targetUser))
                targetUser = GetArgString("user");

            if (string.IsNullOrEmpty(targetUser))
            {
                CPH.LogWarn(LogTag + " " + (sendChatMessage ? "Execute" : "GetUserRankSilent") + " aborted: no targetUser/userName provided.");
                return false;
            }

            ResolveMultiQueryConfig(
                preferDefaultPreset,
                out List<string> systems,
                out int unusedTopPlaces,
                out int delayMs,
                out bool skipEmpty,
                out bool presetSendChat);

            bool shouldSendChat = sendChatMessage && presetSendChat && ShouldSendChatResponses();
            bool isMulti = systems.Count > 1;
            var allOutputs = new List<string>();
            int sentCount = 0;

            CPH.SetArgument("targetUser", targetUser);
            CPH.SetArgument("rankSystemCount", systems.Count);
            CPH.SetArgument("rankSystems", string.Join(",", systems.ToArray()));

            for (int i = 0; i < systems.Count; i++)
            {
                string systemName = systems[i];
                QuerySingleUserRank(
                    targetUser,
                    systemName,
                    lang,
                    out string currentRank,
                    out int currentPoints,
                    out string nextRankName,
                    out int pointsNeeded,
                    out int nextRankPoints,
                    out int maxRankPoints,
                    out bool isMaxRank,
                    out string chatMessage,
                    out bool isInitialized);

                string suffix = SanitizeArgKeySuffix(systemName);
                CPH.SetArgument("currentRank_" + suffix, currentRank);
                CPH.SetArgument("currentPoints_" + suffix, currentPoints);
                CPH.SetArgument("nextRank_" + suffix, nextRankName);
                CPH.SetArgument("pointsNeeded_" + suffix, pointsNeeded);
                CPH.SetArgument("nextRankPoints_" + suffix, nextRankPoints);
                CPH.SetArgument("maxRankPoints_" + suffix, maxRankPoints);
                CPH.SetArgument("isMaxRank_" + suffix, isMaxRank);
                CPH.SetArgument("rankOutput_" + suffix, chatMessage);

                if (i == 0)
                {
                    CPH.SetArgument("currentRank", currentRank);
                    CPH.SetArgument("currentPoints", currentPoints);
                    CPH.SetArgument("nextRank", nextRankName);
                    CPH.SetArgument("pointsNeeded", pointsNeeded);
                    CPH.SetArgument("nextRankPoints", nextRankPoints);
                    CPH.SetArgument("maxRankPoints", maxRankPoints);
                    CPH.SetArgument("isMaxRank", isMaxRank);
                }

                if (!skipEmpty || isInitialized || !isMulti)
                    allOutputs.Add(chatMessage);

                if (shouldSendChat && (!skipEmpty || isInitialized))
                {
                    if (sentCount > 0 && delayMs > 0)
                        CPH.Wait(delayMs);
                    SafeSendMessage(chatMessage);
                    sentCount++;
                }
            }

            CPH.SetArgument("rankOutput", allOutputs.Count == 1 ? allOutputs[0] : string.Join(" || ", allOutputs.ToArray()));

            if (sendChatMessage)
                TryRunScheduledUpdateCheck(lang);
            return true;
        }
        catch (Exception ex)
        {
            CPH.LogError(LogTag + " Error in " + (sendChatMessage ? "Execute" : "GetUserRankSilent") + ": " + SanitizeLogText(ex.Message));
            return false;
        }
    }

    // =========================================================================
    // ENTRY POINT 3: LEADERBOARD OUTPUT (e.g. !top10gs / !top10z)
    // =========================================================================
    public bool getLeaderboard()
    {
        return QueryLeaderboardInternal(false);
    }

    // =========================================================================
    // ENTRY POINT 3b: MULTI-SYSTEM LEADERBOARD OUTPUT (e.g. !top10 = !top10z + !top10gs)
    // =========================================================================
    public bool getMultiLeaderboard()
    {
        return QueryLeaderboardInternal(true);
    }

    private bool QuerySingleLeaderboard(
        string systemName,
        int topPlaces,
        string lang,
        out string leaderboardOutput,
        out string chatMessage,
        out bool hasEntries)
    {
        List<LeaderboardEntry> lb;
        lock (StateLock)
        {
            lb = LoadLeaderboardUnsafe(systemName);
        }

        if (lb == null || lb.Count == 0)
        {
            hasEntries = false;
            leaderboardOutput = Msg("mrMsgLeaderboardEmpty", lang).Replace("%system%", SanitizeUserName(systemName));
            chatMessage = leaderboardOutput;
            return true;
        }

        hasEntries = true;
        int count = Math.Min(topPlaces, lb.Count);
        string entryTemplate = Msg("mrMsgLeaderboardEntry", lang);
        string pointsUnit = Msg("mrMsgPointsUnit", lang);
        StringBuilder sb = new StringBuilder();

        for (int i = 0; i < count; i++)
        {
            if (i > 0) sb.Append(" | ");
            string entryText = entryTemplate
                .Replace("%pos%", (i + 1).ToString(CultureInfo.InvariantCulture))
                .Replace("%user%", SanitizeUserName(lb[i].Username))
                .Replace("%points%", lb[i].Points.ToString(CultureInfo.InvariantCulture))
                .Replace("%unit%", pointsUnit);
            sb.Append(entryText);
        }

        leaderboardOutput = sb.ToString();
        chatMessage = Msg("mrMsgLeaderboardHeader", lang)
            .Replace("%top%", count.ToString(CultureInfo.InvariantCulture))
            .Replace("%topPlaces%", topPlaces.ToString(CultureInfo.InvariantCulture))
            .Replace("%system%", SanitizeUserName(systemName))
            .Replace("%entries%", leaderboardOutput)
            .Replace("%leaderboardOutput%", leaderboardOutput);
        return true;
    }

    private bool QueryLeaderboardInternal(bool preferDefaultPreset)
    {
        try
        {
            string lang = GetLanguage();
            SyncSettingsFromArgs(lang);

            ResolveMultiQueryConfig(
                preferDefaultPreset,
                out List<string> systems,
                out int topPlaces,
                out int delayMs,
                out bool skipEmpty,
                out bool presetSendChat);

            bool shouldSendChat = presetSendChat && ShouldSendChatResponses();
            bool isMulti = systems.Count > 1;
            var allOutputs = new List<string>();
            var allMessages = new List<string>();
            int sentCount = 0;

            CPH.SetArgument("leaderboardSystemCount", systems.Count);
            CPH.SetArgument("leaderboardSystems", string.Join(",", systems.ToArray()));

            for (int i = 0; i < systems.Count; i++)
            {
                string systemName = systems[i];
                QuerySingleLeaderboard(
                    systemName,
                    topPlaces,
                    lang,
                    out string leaderboardOutput,
                    out string chatMessage,
                    out bool hasEntries);

                string suffix = SanitizeArgKeySuffix(systemName);
                CPH.SetArgument("leaderboardOutput_" + suffix, leaderboardOutput);
                CPH.SetArgument("leaderboardMessage_" + suffix, chatMessage);

                if (!skipEmpty || hasEntries || !isMulti)
                {
                    allOutputs.Add(leaderboardOutput);
                    allMessages.Add(chatMessage);
                }

                if (shouldSendChat && (!skipEmpty || hasEntries))
                {
                    if (sentCount > 0 && delayMs > 0)
                        CPH.Wait(delayMs);
                    SafeSendMessage(chatMessage);
                    sentCount++;
                }
            }

            CPH.SetArgument("leaderboardOutput", allOutputs.Count == 1 ? allOutputs[0] : string.Join(" || ", allOutputs.ToArray()));
            CPH.SetArgument("leaderboardMessage", allMessages.Count == 1 ? allMessages[0] : string.Join(" || ", allMessages.ToArray()));

            TryRunScheduledUpdateCheck(lang);
            return true;
        }
        catch (Exception ex)
        {
            CPH.LogError(LogTag + " Error in " + (preferDefaultPreset ? "getMultiLeaderboard" : "getLeaderboard") + ": " + SanitizeLogText(ex.Message));
            return false;
        }
    }

    // =========================================================================
    // ENTRY POINT 4: ADD WATCHTIME POINTS (Present Viewers / Timer - Fast Path)
    // =========================================================================
    public bool addWatchPoints()
    {
        try
        {
            // Fast path: do NOT reload Settings - Language or run update checks in timers
            int pointsToAdd = GetArgInt("pointsToAdd", 1);
            if (pointsToAdd == 0)
                return true;

            string systemName = GetSystemName();
            string varName = "watchtimePoints_" + systemName;

            string botGroupName = GetArgString("botGroupName");
            if (string.IsNullOrEmpty(botGroupName))
            {
                botGroupName = GetGlobalStringRaw(VarBotGroupName);
                if (string.IsNullOrEmpty(botGroupName))
                    botGroupName = "Bots";
            }

            Dictionary<string, bool> ignoredUsers = LoadIgnoredUsersCached(botGroupName);

            object rawUsersObj;
            if (!TryGetRawArg("users", out rawUsersObj) || rawUsersObj == null)
            {
                CPH.LogWarn(LogTag + " addWatchPoints ('" + SanitizeLogText(systemName) + "'): argument 'users' is missing.");
                return true;
            }

            IEnumerable rawUsers = rawUsersObj as IEnumerable;
            if (rawUsers == null || rawUsersObj is string)
                return true;

            int addedCount = 0;
            int skippedCount = 0;

            lock (StateLock)
            {
                List<LeaderboardEntry> lb = LoadLeaderboardUnsafe(systemName);
                var lbIndex = BuildLeaderboardIndex(lb);

                foreach (object item in rawUsers)
                {
                    if (item == null) continue;

                    string userName;
                    string userId;
                    ExtractUserFromViewerItem(item, out userName, out userId);

                    if (string.IsNullOrEmpty(userName) || ignoredUsers.ContainsKey(userName))
                    {
                        skippedCount++;
                        continue;
                    }

                    int currentPoints = GetUserPointsSafe(userName, varName);
                    long computed = (long)currentPoints + pointsToAdd;
                    int newPoints = computed > int.MaxValue ? int.MaxValue : (computed < 0 ? 0 : (int)computed);

                    if (newPoints <= 0)
                        CPH.UnsetTwitchUserVar(userName, varName);
                    else
                        CPH.SetTwitchUserVar(userName, varName, newPoints, true);

                    UpsertLeaderboardEntryInMemory(lb, userName, newPoints, userId, lbIndex);
                    addedCount++;
                }

                if (addedCount > 0)
                    SaveLeaderboardUnsafe(systemName, lb);
            }

            bool debug = GetArgBool("debug", IsConfigBoolTrue("multirankDebug", VarDebug, true));
            if (debug)
                CPH.LogInfo(LogTag + " Timer '" + SanitizeLogText(systemName) + "': " + addedCount + " user(s) received " + (pointsToAdd >= 0 ? "+" : "") + pointsToAdd + " pts (" + skippedCount + " skipped).");

            return true;
        }
        catch (Exception ex)
        {
            CPH.LogError(LogTag + " Error in addWatchPoints: " + SanitizeLogText(ex.Message));
            return false;
        }
    }

    // =========================================================================
    // ENTRY POINT 5: SET POINTS MANUALLY (Moderators & Broadcaster only)
    // =========================================================================
    public bool setWatchPoints()
    {
        try
        {
            string lang = GetLanguage();
            SyncSettingsFromArgs(lang);

            if (!HasAdminPermission(out string callerName))
            {
                if (ShouldSendChatResponses())
                    SafeSendMessage(Msg("mrMsgPermissionDenied", lang).Replace("%user%", SanitizeUserName(callerName)));
                return true;
            }

            string targetUser = GetArgString("targetUser").TrimStart('@');
            if (string.IsNullOrEmpty(targetUser))
                targetUser = GetArgString("input0").TrimStart('@');
            if (string.IsNullOrEmpty(targetUser))
                targetUser = GetArgString("userName");

            if (string.IsNullOrEmpty(targetUser))
            {
                CPH.LogWarn(LogTag + " setWatchPoints aborted: no targetUser specified.");
                return false;
            }

            string pointsRaw = GetArgString("pointsToSet");
            if (string.IsNullOrEmpty(pointsRaw))
                pointsRaw = GetArgString("input1");

            if (!TryParseInt(pointsRaw, out int pointsToSet))
            {
                CPH.LogWarn(LogTag + " setWatchPoints aborted: invalid points value '" + SanitizeLogText(pointsRaw) + "'.");
                if (ShouldSendChatResponses())
                    SafeSendMessage(Msg("mrMsgInvalidPoints", lang).Replace("%user%", SanitizeUserName(callerName)));
                return false;
            }

            if (pointsToSet < 0) pointsToSet = 0;

            string targetUserId = GetArgString("targetUserId");
            if (string.IsNullOrEmpty(targetUserId))
                targetUserId = "0";

            string systemName = GetSystemName();
            string varName = "watchtimePoints_" + systemName;

            lock (StateLock)
            {
                if (pointsToSet <= 0)
                    CPH.UnsetTwitchUserVar(targetUser, varName);
                else
                    CPH.SetTwitchUserVar(targetUser, varName, pointsToSet, true);

                List<LeaderboardEntry> lb = LoadLeaderboardUnsafe(systemName);
                UpsertLeaderboardEntryInMemory(lb, targetUser, pointsToSet, targetUserId);
                SaveLeaderboardUnsafe(systemName, lb);
                RegisterKnownSystemUnsafe(systemName);
            }

            CPH.LogInfo(LogTag + " User '" + SanitizeLogText(targetUser) + "' manually set to " + pointsToSet + " pts (system: '" + SanitizeLogText(systemName) + "').");

            if (ShouldSendChatResponses())
            {
                string key = pointsToSet <= 0 ? "mrMsgPointsReset" : "mrMsgPointsSet";
                SafeSendMessage(Msg(key, lang)
                    .Replace("%user%", SanitizeUserName(targetUser))
                    .Replace("%targetUser%", SanitizeUserName(targetUser))
                    .Replace("%points%", pointsToSet.ToString(CultureInfo.InvariantCulture))
                    .Replace("%system%", SanitizeUserName(systemName)));
            }

            return true;
        }
        catch (Exception ex)
        {
            CPH.LogError(LogTag + " Error in setWatchPoints: " + SanitizeLogText(ex.Message));
            return false;
        }
    }

    // =========================================================================
    // ENTRY POINT 5B: ADD / REMOVE POINTS MANUALLY (Chat Command: Mod/Broadcaster,
    //                 Redeem / Run Action: any triggering user or targetUser)
    // =========================================================================
    public bool AddPoints()
    {
        return addPoints();
    }

    public bool addPoints()
    {
        try
        {
            string lang = GetLanguage();
            SyncSettingsFromArgs(lang);

            bool isChatCommand = !string.IsNullOrEmpty(GetArgString("command")) || !string.IsNullOrEmpty(GetArgString("commandId"));
            bool requireAdmin = GetArgBool("requireAdmin", isChatCommand);
            bool silent = GetArgBool("silent", false) || GetArgBool("pointsSilent", false);
            bool sendChat = ShouldSendChatResponses() && !silent;

            string callerName = GetArgString("user");
            if (string.IsNullOrEmpty(callerName))
                callerName = GetArgString("userName");
            if (string.IsNullOrEmpty(callerName))
                callerName = "Admin";

            if (requireAdmin && !HasAdminPermission(out string permCaller))
            {
                string denyName = !string.IsNullOrEmpty(permCaller) ? permCaller : callerName;
                CPH.SetArgument("pointsSuccess", false);
                if (sendChat)
                    SafeSendMessage(Msg("mrMsgPermissionDenied", lang).Replace("%user%", SanitizeUserName(denyName)));
                return true;
            }

            // 1. Ziel-User bestimmen (Variante B: Chat-Command verlangt expliziten User;
            //    Redeem / Run Action nutzt targetUser oder Fallback auf Ausloeser)
            // input0/input1 sind Zuschauertext (z. B. Kanalpunkte):
            //   - Mods/Broadcaster duerfen input0 (Ziel-User) und input1 (Punkte) nutzen.
            //   - allowViewerInput=true gibt fuer normale Viewer ausschliesslich input0 (Ziel-User) frei;
            //     input1 (Punkte) bleibt fuer Viewer gesperrt (Punkte kommen sicher aus pointsToAdd).
            bool isAdminCaller = HasAdminPermission(out _);
            bool trustInputTarget = isAdminCaller || GetArgBool("allowViewerInput", false);
            bool trustInputPoints = isAdminCaller;

            string targetUser = "";
            string rawTargetArg = GetArgString("targetUser");
            if (!string.IsNullOrEmpty(rawTargetArg) && !IsUnexpandedPlaceholder(rawTargetArg))
                targetUser = rawTargetArg.TrimStart('@').Trim();

            if (string.IsNullOrEmpty(targetUser))
            {
                string rawInput0 = trustInputTarget ? GetArgString("input0") : "";
                if (!string.IsNullOrEmpty(rawInput0) && !IsUnexpandedPlaceholder(rawInput0))
                    targetUser = rawInput0.TrimStart('@').Trim();
            }

            if (isChatCommand)
            {
                if (string.IsNullOrEmpty(targetUser) || TryParseInt(targetUser, out _))
                {
                    string missingMsg = Msg("mrMsgMissingTargetUser", lang)
                        .Replace("%user%", SanitizeUserName(callerName));
                    CPH.LogWarn(LogTag + " addPoints aborted: missing targetUser in chat command.");
                    CPH.SetArgument("pointsSuccess", false);
                    CPH.SetArgument("pointsMessage", missingMsg);
                    if (sendChat)
                        SafeSendMessage(missingMsg);
                    return false;
                }
            }
            else if (string.IsNullOrEmpty(targetUser))
            {
                string fallbackUser = GetArgString("userName");
                if (string.IsNullOrEmpty(fallbackUser))
                    fallbackUser = GetArgString("user");
                targetUser = (fallbackUser ?? "").TrimStart('@').Trim();

                if (string.IsNullOrEmpty(targetUser))
                {
                    string missingMsg = Msg("mrMsgMissingTargetUser", lang)
                        .Replace("%user%", SanitizeUserName(callerName));
                    CPH.LogWarn(LogTag + " addPoints aborted: no targetUser or userName available.");
                    CPH.SetArgument("pointsSuccess", false);
                    CPH.SetArgument("pointsMessage", missingMsg);
                    if (sendChat)
                        SafeSendMessage(missingMsg);
                    return false;
                }
            }

            // 2. Punkte-Delta bestimmen (Standard: +1; negativ zum Abziehen)
            int delta = 1;
            string rawPointsArg = GetArgString("pointsToAdd");
            if (!string.IsNullOrEmpty(rawPointsArg) && !IsUnexpandedPlaceholder(rawPointsArg))
            {
                if (!TryParseInt(rawPointsArg, out delta) || delta == 0)
                {
                    string errMsg = Msg("mrMsgInvalidPoints", lang).Replace("%user%", SanitizeUserName(callerName));
                    CPH.LogWarn(LogTag + " addPoints aborted: invalid pointsToAdd '" + SanitizeLogText(rawPointsArg) + "'.");
                    CPH.SetArgument("pointsSuccess", false);
                    CPH.SetArgument("pointsMessage", errMsg);
                    if (sendChat)
                        SafeSendMessage(errMsg);
                    return false;
                }
            }
            else
            {
                string rawInput1 = trustInputPoints ? GetArgString("input1") : "";
                if (!string.IsNullOrEmpty(rawInput1) && !IsUnexpandedPlaceholder(rawInput1))
                {
                    if (!TryParseInt(rawInput1, out delta) || delta == 0)
                    {
                        string errMsg = Msg("mrMsgInvalidPoints", lang).Replace("%user%", SanitizeUserName(callerName));
                        CPH.LogWarn(LogTag + " addPoints aborted: invalid input1 '" + SanitizeLogText(rawInput1) + "'.");
                        CPH.SetArgument("pointsSuccess", false);
                        CPH.SetArgument("pointsMessage", errMsg);
                        if (sendChat)
                            SafeSendMessage(errMsg);
                        return false;
                    }
                }
            }

            string targetUserId = GetArgString("targetUserId");
            if (string.IsNullOrEmpty(targetUserId) || IsUnexpandedPlaceholder(targetUserId))
            {
                string fallbackUid = GetArgString("userId");
                if (!isChatCommand && !string.IsNullOrEmpty(fallbackUid) && !IsUnexpandedPlaceholder(fallbackUid))
                    targetUserId = fallbackUid;
                else
                    targetUserId = "0";
            }

            string systemName = GetSystemName();
            string varName = "watchtimePoints_" + systemName;

            int newPoints;
            lock (StateLock)
            {
                int current = 0;
                try
                {
                    current = CPH.GetTwitchUserVar<int>(targetUser, varName, true);
                    if (current < 0) current = 0;
                }
                catch
                {
                    current = 0;
                }

                long computed = (long)current + delta;
                newPoints = computed > int.MaxValue ? int.MaxValue : (computed < 0 ? 0 : (int)computed);

                if (newPoints <= 0)
                    CPH.UnsetTwitchUserVar(targetUser, varName);
                else
                    CPH.SetTwitchUserVar(targetUser, varName, newPoints, true);

                List<LeaderboardEntry> lb = LoadLeaderboardUnsafe(systemName);
                UpsertLeaderboardEntryInMemory(lb, targetUser, newPoints, targetUserId);
                SaveLeaderboardUnsafe(systemName, lb);
                RegisterKnownSystemUnsafe(systemName);
            }

            int absDelta = delta < 0 ? -delta : delta;
            string msgKey = delta > 0
                ? "mrMsgPointsAdded"
                : (newPoints <= 0 ? "mrMsgPointsRemovedReset" : "mrMsgPointsRemoved");

            string resultMsg = Msg(msgKey, lang)
                .Replace("%user%", SanitizeUserName(callerName))
                .Replace("%targetUser%", SanitizeUserName(targetUser))
                .Replace("%amount%", absDelta.ToString(CultureInfo.InvariantCulture))
                .Replace("%points%", newPoints.ToString(CultureInfo.InvariantCulture))
                .Replace("%system%", SanitizeUserName(systemName));

            CPH.LogInfo(LogTag + " User '" + SanitizeLogText(targetUser) + "' delta " + (delta > 0 ? "+" : "") + delta + " -> " + newPoints + " pts (system: '" + SanitizeLogText(systemName) + "').");

            CPH.SetArgument("pointsSuccess", true);
            CPH.SetArgument("currentPoints", newPoints);
            CPH.SetArgument("pointsDelta", delta);
            CPH.SetArgument("pointsMessage", resultMsg);
            CPH.SetArgument("rankSystemName", systemName);
            CPH.SetArgument("targetUser", targetUser);

            if (sendChat)
                SafeSendMessage(resultMsg);

            return true;
        }
        catch (Exception ex)
        {
            CPH.LogError(LogTag + " Error in addPoints: " + SanitizeLogText(ex.Message));
            CPH.SetArgument("pointsSuccess", false);
            return false;
        }
    }

    private static bool IsUnexpandedPlaceholder(string value)
    {
        return !string.IsNullOrEmpty(value)
            && value.Length >= 2
            && value.StartsWith("%", StringComparison.Ordinal)
            && value.EndsWith("%", StringComparison.Ordinal);
    }

    // =========================================================================
    // ENTRY POINT 6A: IMPORT POINTS FROM OWN EXPORT FILE (Broadcaster only)
    // Format: userID;platform;username;points
    // =========================================================================
    public bool importPoints()
    {
        try
        {
            string lang = GetLanguage();
            SyncSettingsFromArgs(lang);

            if (!HasBroadcasterPermission(out string callerName))
            {
                CPH.LogWarn(LogTag + " Broadcaster permission denied (triggerName='" + SanitizeLogText(GetArgString("triggerName")) +
                    "', triggerCategory='" + SanitizeLogText(GetArgString("triggerCategory")) +
                    "', eventSource='" + SanitizeLogText(GetArgString("eventSource")) +
                    "', commandSource='" + SanitizeLogText(GetArgString("commandSource")) + "').");
                if (ShouldSendChatResponses())
                    SafeSendMessage(Msg("mrMsgPermissionDenied", lang).Replace("%user%", SanitizeUserName(callerName)));
                return true;
            }

            string systemName = GetSystemName();
            string filePath = ResolveInputFilePath(GetArgString("filePath"), systemName + ".txt");
            if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
            {
                CPH.LogWarn(LogTag + " importPoints aborted: file not found ('" + SanitizeLogText(filePath) + "').");
                return false;
            }

            string varName = "watchtimePoints_" + systemName;
            string importMode = NormalizeImportMode(GetArgString("importMode"));
            string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);
            int importedCount = 0;

            lock (StateLock)
            {
                List<LeaderboardEntry> lb = LoadLeaderboardUnsafe(systemName);
                var lbIndex = BuildLeaderboardIndex(lb);

                for (int i = 0; i < lines.Length; i++)
                {
                    string line = lines[i];
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    string lowerLine = line.ToLowerInvariant();
                    if (lowerLine.Contains("userid") || lowerLine.Contains("platform")) continue;

                    string[] parts = line.Split(';');
                    if (parts.Length >= 4 && TryParseInt(parts[3].Trim(), out int importedPoints) && importedPoints > 0)
                    {
                        string userId = parts[0].Trim();
                        string username = parts[2].Trim();
                        if (string.IsNullOrEmpty(username)) continue;

                        int currentPoints = GetUserPointsSafe(username, varName);
                        int newPoints = ComputeImportedPoints(currentPoints, importedPoints, importMode);

                        CPH.SetTwitchUserVar(username, varName, newPoints, true);
                        UpsertLeaderboardEntryInMemory(lb, username, newPoints, userId, lbIndex);
                        importedCount++;
                    }
                }

                SaveLeaderboardUnsafe(systemName, lb);
            }

            CPH.LogInfo(LogTag + " Imported " + importedCount + " user(s) into '" + SanitizeLogText(systemName) + "' (mode: " + importMode + ") from '" + SanitizeLogText(filePath) + "'.");
            CPH.SetArgument("importedCount", importedCount);
            return true;
        }
        catch (Exception ex)
        {
            CPH.LogError(LogTag + " Error in importPoints: " + SanitizeLogText(ex.Message));
            return false;
        }
    }

    // =========================================================================
    // ENTRY POINT 6B: IMPORT POINTS FROM MIXITUP FILE (Broadcaster only)
    // =========================================================================
    public bool importPointsMixItUp()
    {
        try
        {
            string lang = GetLanguage();
            SyncSettingsFromArgs(lang);

            if (!HasBroadcasterPermission(out string callerName))
            {
                CPH.LogWarn(LogTag + " Broadcaster permission denied (triggerName='" + SanitizeLogText(GetArgString("triggerName")) +
                    "', triggerCategory='" + SanitizeLogText(GetArgString("triggerCategory")) +
                    "', eventSource='" + SanitizeLogText(GetArgString("eventSource")) +
                    "', commandSource='" + SanitizeLogText(GetArgString("commandSource")) + "').");
                if (ShouldSendChatResponses())
                    SafeSendMessage(Msg("mrMsgPermissionDenied", lang).Replace("%user%", SanitizeUserName(callerName)));
                return true;
            }

            string systemName = GetSystemName();
            string filePath = ResolveInputFilePath(GetArgString("filePath"), systemName + "_mixitup.txt");
            if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
            {
                CPH.LogWarn(LogTag + " importPointsMixItUp aborted: file not found ('" + SanitizeLogText(filePath) + "').");
                return false;
            }

            string varName = "watchtimePoints_" + systemName;
            string importMode = NormalizeImportMode(GetArgString("importMode"));
            string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);
            int importedCount = 0;

            lock (StateLock)
            {
                List<LeaderboardEntry> lb = LoadLeaderboardUnsafe(systemName);
                var lbIndex = BuildLeaderboardIndex(lb);

                for (int i = 0; i < lines.Length; i++)
                {
                    string line = lines[i];
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    string lowerLine = line.ToLowerInvariant();
                    if (lowerLine.Contains("mixitupid") || line.StartsWith("---", StringComparison.Ordinal) || line.StartsWith("===", StringComparison.Ordinal))
                        continue;

                    string[] parts = line.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length >= 5 && TryParseInt(parts[4].Trim(), out int importedPoints) && importedPoints > 0)
                    {
                        string userId = parts[2].Trim();
                        string username = parts[3].Trim();
                        if (string.IsNullOrEmpty(username)) continue;

                        int currentPoints = GetUserPointsSafe(username, varName);
                        int newPoints = ComputeImportedPoints(currentPoints, importedPoints, importMode);

                        CPH.SetTwitchUserVar(username, varName, newPoints, true);
                        UpsertLeaderboardEntryInMemory(lb, username, newPoints, userId, lbIndex);
                        importedCount++;
                    }
                }

                SaveLeaderboardUnsafe(systemName, lb);
            }

            CPH.LogInfo(LogTag + " MixItUp import: " + importedCount + " user(s) into '" + SanitizeLogText(systemName) + "' (mode: " + importMode + ") from '" + SanitizeLogText(filePath) + "'.");
            CPH.SetArgument("importedCount", importedCount);
            return true;
        }
        catch (Exception ex)
        {
            CPH.LogError(LogTag + " Error in importPointsMixItUp: " + SanitizeLogText(ex.Message));
            return false;
        }
    }

    // =========================================================================
    // ENTRY POINT 6C: INITIALIZE / REBUILD LEADERBOARD (Broadcaster only)
    // Fixes missing 'initLeaderboardFromFile' referenced by original actions.
    // If filePath is provided and exists, builds leaderboard from that file;
    // otherwise rebuilds leaderboard directly from persisted user variables.
    // =========================================================================
    public bool initLeaderboardFromFile()
    {
        try
        {
            string lang = GetLanguage();
            SyncSettingsFromArgs(lang);

            if (!HasBroadcasterPermission(out string callerName))
            {
                CPH.LogWarn(LogTag + " Broadcaster permission denied (triggerName='" + SanitizeLogText(GetArgString("triggerName")) +
                    "', triggerCategory='" + SanitizeLogText(GetArgString("triggerCategory")) +
                    "', eventSource='" + SanitizeLogText(GetArgString("eventSource")) +
                    "', commandSource='" + SanitizeLogText(GetArgString("commandSource")) + "').");
                if (ShouldSendChatResponses())
                    SafeSendMessage(Msg("mrMsgPermissionDenied", lang).Replace("%user%", SanitizeUserName(callerName)));
                return true;
            }

            string systemName = GetSystemName();
            string rawPath = GetArgString("filePath");
            string filePath = "";
            if (!string.IsNullOrEmpty(rawPath))
            {
                filePath = ResolveInputFilePath(rawPath, systemName + ".txt");
                if (string.IsNullOrEmpty(filePath))
                    return false;
            }

            if (!string.IsNullOrEmpty(filePath) && File.Exists(filePath))
            {
                string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);
                int count = 0;

                lock (StateLock)
                {
                    List<LeaderboardEntry> lb = new List<LeaderboardEntry>();
                    var lbIndex = BuildLeaderboardIndex(lb);

                    for (int i = 0; i < lines.Length; i++)
                    {
                        string line = lines[i];
                        if (string.IsNullOrWhiteSpace(line)) continue;

                        string lowerLine = line.ToLowerInvariant();
                        if (lowerLine.Contains("userid") || lowerLine.Contains("platform") || lowerLine.Contains("mixitupid") ||
                            line.StartsWith("---", StringComparison.Ordinal) || line.StartsWith("===", StringComparison.Ordinal))
                            continue;

                        string userId = "0";
                        string username = "";
                        int pts = 0;

                        if (line.IndexOf(';') >= 0)
                        {
                            string[] parts = line.Split(';');
                            if (parts.Length >= 4 && TryParseInt(parts[3].Trim(), out pts) && pts > 0)
                            {
                                userId = parts[0].Trim();
                                username = parts[2].Trim();
                            }
                        }
                        else
                        {
                            string[] parts = line.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                            if (parts.Length >= 5 && TryParseInt(parts[4].Trim(), out pts) && pts > 0)
                            {
                                userId = parts[2].Trim();
                                username = parts[3].Trim();
                            }
                        }

                        if (!string.IsNullOrEmpty(username) && pts > 0)
                        {
                            UpsertLeaderboardEntryInMemory(lb, username, pts, userId, lbIndex);
                            count++;
                        }
                    }

                    SaveLeaderboardUnsafe(systemName, lb);
                }

                CPH.LogInfo(LogTag + " Rebuilt leaderboard '" + SanitizeLogText(systemName) + "' from file '" + SanitizeLogText(filePath) + "' (" + count + " entries).");
                CPH.SetArgument("leaderboardEntryCount", count);
                return true;
            }

            return rebuildLeaderboard();
        }
        catch (Exception ex)
        {
            CPH.LogError(LogTag + " Error in initLeaderboardFromFile: " + SanitizeLogText(ex.Message));
            return false;
        }
    }

    public bool rebuildLeaderboard()
    {
        try
        {
            string lang = GetLanguage();
            SyncSettingsFromArgs(lang);

            if (!HasBroadcasterPermission(out string callerName))
            {
                CPH.LogWarn(LogTag + " Broadcaster permission denied (triggerName='" + SanitizeLogText(GetArgString("triggerName")) +
                    "', triggerCategory='" + SanitizeLogText(GetArgString("triggerCategory")) +
                    "', eventSource='" + SanitizeLogText(GetArgString("eventSource")) +
                    "', commandSource='" + SanitizeLogText(GetArgString("commandSource")) + "').");
                if (ShouldSendChatResponses())
                    SafeSendMessage(Msg("mrMsgPermissionDenied", lang).Replace("%user%", SanitizeUserName(callerName)));
                return true;
            }

            string systemName = GetSystemName();
            string varName = "watchtimePoints_" + systemName;
            var userVarList = CPH.GetTwitchUsersVar<int>(varName, true);
            int count = 0;

            lock (StateLock)
            {
                List<LeaderboardEntry> lb = new List<LeaderboardEntry>();
                var lbIndex = BuildLeaderboardIndex(lb);
                if (userVarList != null)
                {
                    for (int i = 0; i < userVarList.Count; i++)
                    {
                        var uv = userVarList[i];
                        if (uv == null || string.IsNullOrEmpty(uv.UserName) || uv.Value <= 0)
                            continue;

                        UpsertLeaderboardEntryInMemory(lb, uv.UserName, uv.Value, uv.UserId, lbIndex);
                        count++;
                    }
                }
                SaveLeaderboardUnsafe(systemName, lb);
            }

            CPH.LogInfo(LogTag + " Rebuilt leaderboard '" + SanitizeLogText(systemName) + "' from stored user variables (" + count + " entries).");
            CPH.SetArgument("leaderboardEntryCount", count);
            return true;
        }
        catch (Exception ex)
        {
            CPH.LogError(LogTag + " Error in rebuildLeaderboard: " + SanitizeLogText(ex.Message));
            return false;
        }
    }

    // =========================================================================
    // ENTRY POINT 7: EXPORT POINTS TO TEXT FILE (Broadcaster only)
    // =========================================================================
    public bool exportPoints()
    {
        try
        {
            string lang = GetLanguage();
            SyncSettingsFromArgs(lang);

            if (!HasBroadcasterPermission(out string callerName))
            {
                CPH.LogWarn(LogTag + " Broadcaster permission denied (triggerName='" + SanitizeLogText(GetArgString("triggerName")) +
                    "', triggerCategory='" + SanitizeLogText(GetArgString("triggerCategory")) +
                    "', eventSource='" + SanitizeLogText(GetArgString("eventSource")) +
                    "', commandSource='" + SanitizeLogText(GetArgString("commandSource")) + "').");
                if (ShouldSendChatResponses())
                    SafeSendMessage(Msg("mrMsgPermissionDenied", lang).Replace("%user%", SanitizeUserName(callerName)));
                return true;
            }

            string systemName = GetSystemName();
            EnsurePluginDirectoryAndReadmeLink();
            string exportDir = ResolveExportDirectory(GetArgString("exportPath"));
            if (string.IsNullOrEmpty(exportDir))
                return false;
            Directory.CreateDirectory(exportDir);

            string varName = "watchtimePoints_" + systemName;
            var userVarList = CPH.GetTwitchUsersVar<int>(varName, true);
            if (userVarList == null || userVarList.Count == 0)
            {
                CPH.LogWarn(LogTag + " Export aborted: no stored points found for '" + SanitizeLogText(varName) + "'.");
                return false;
            }

            string safeSystemFileName = SanitizeFileNameSegment(systemName);
            string timestamp = GetUtcNow().ToString("yyyy-MM-dd_HH-mm-ss", CultureInfo.InvariantCulture);
            string fileName = safeSystemFileName + "_" + timestamp + ".txt";
            string fullExportDir = Path.GetFullPath(exportDir);
            string fullPath = Path.GetFullPath(Path.Combine(fullExportDir, fileName));

            string expectedPrefix = fullExportDir.EndsWith(Path.DirectorySeparatorChar.ToString(), StringComparison.Ordinal)
                ? fullExportDir
                : fullExportDir + Path.DirectorySeparatorChar;
            if (!fullPath.StartsWith(expectedPrefix, StringComparison.OrdinalIgnoreCase))
            {
                CPH.LogError(LogTag + " Export aborted: resolved path escaped export directory.");
                return false;
            }

            List<string> lines = new List<string>();
            lines.Add("userID;platform;username;points");
            int exportedCount = 0;

            for (int i = 0; i < userVarList.Count; i++)
            {
                var userVar = userVarList[i];
                if (userVar == null || string.IsNullOrEmpty(userVar.UserName) || userVar.Value <= 0)
                    continue;

                string userName = userVar.UserName;
                string twitchUserId = userVar.UserId;
                if (string.IsNullOrEmpty(twitchUserId) || twitchUserId == "0")
                {
                    string storedId = CPH.GetTwitchUserVar<string>(userName, "twitchUserId", true);
                    twitchUserId = !string.IsNullOrEmpty(storedId) ? storedId : "0";
                }

                lines.Add(twitchUserId + ";Twitch;" + userName + ";" + userVar.Value.ToString(CultureInfo.InvariantCulture));
                exportedCount++;
            }

            File.WriteAllLines(fullPath, lines.ToArray(), Encoding.UTF8);
            CPH.LogInfo(LogTag + " Export created: '" + SanitizeLogText(fullPath) + "' (" + exportedCount + " users exported).");
            CPH.SetArgument("exportFilePath", fullPath);
            CPH.SetArgument("exportedCount", exportedCount);
            return true;
        }
        catch (Exception ex)
        {
            CPH.LogError(LogTag + " Error in exportPoints: " + SanitizeLogText(ex.Message));
            return false;
        }
    }

    // =========================================================================
    // ENTRY POINT 8: RESET RANK SYSTEM (Broadcaster only, requires confirmReset=true)
    // =========================================================================
    public bool resetSystem()
    {
        string lang = "de";
        string systemName = "Rank_Giveaway";
        try
        {
            lang = GetLanguage();
            SyncSettingsFromArgs(lang);

            if (!HasBroadcasterPermission(out string callerName))
            {
                CPH.LogWarn(LogTag + " Broadcaster permission denied (triggerName='" + SanitizeLogText(GetArgString("triggerName")) +
                    "', triggerCategory='" + SanitizeLogText(GetArgString("triggerCategory")) +
                    "', eventSource='" + SanitizeLogText(GetArgString("eventSource")) +
                    "', commandSource='" + SanitizeLogText(GetArgString("commandSource")) + "').");
                if (ShouldSendChatResponses())
                    SafeSendMessage(Msg("mrMsgPermissionDenied", lang).Replace("%user%", SanitizeUserName(callerName)));
                return true;
            }

            systemName = GetSystemName();
            bool confirmReset = GetArgBool("confirmReset", false);
            if (!confirmReset)
            {
                CPH.LogWarn(LogTag + " Reset for '" + SanitizeLogText(systemName) + "' aborted: 'confirmReset' is not 'true'.");
                if (ShouldSendChatResponses())
                    SafeSendMessage(Msg("mrMsgSystemResetCancelled", lang).Replace("%system%", SanitizeUserName(systemName)));
                return false;
            }

            if (ResetSystemCore(systemName, out int clearedCount, out string errMsg))
            {
                CPH.SetArgument("clearedCount", clearedCount);
                if (ShouldSendChatResponses())
                {
                    SafeSendMessage(Msg("mrMsgSystemReset", lang)
                        .Replace("%system%", SanitizeUserName(systemName))
                        .Replace("%count%", clearedCount.ToString(CultureInfo.InvariantCulture)));
                }
                return true;
            }

            CPH.LogError(LogTag + " Error in resetSystem: " + SanitizeLogText(errMsg));
            if (ShouldSendChatResponses())
                SafeSendMessage(Msg("mrMsgSystemResetFailed", lang).Replace("%system%", SanitizeUserName(systemName)));
            return false;
        }
        catch (Exception ex)
        {
            CPH.LogError(LogTag + " Error in resetSystem: " + SanitizeLogText(ex.Message));
            if (ShouldSendChatResponses())
                SafeSendMessage(Msg("mrMsgSystemResetFailed", lang).Replace("%system%", SanitizeUserName(systemName)));
            return false;
        }
    }

    // =========================================================================
    // ENTRY POINT 8b: CHAT 2-STEP RESET (!resetRank <System> -> confirm / cancel)
    // =========================================================================
    public bool RequestResetSystem()
    {
        string lang = "de";
        try
        {
            lang = GetLanguage();
            SyncSettingsFromArgs(lang);

            if (!HasBroadcasterPermission(out string callerName))
            {
                CPH.LogWarn(LogTag + " Broadcaster permission denied (triggerName='" + SanitizeLogText(GetArgString("triggerName")) +
                    "', triggerCategory='" + SanitizeLogText(GetArgString("triggerCategory")) +
                    "', eventSource='" + SanitizeLogText(GetArgString("eventSource")) +
                    "', commandSource='" + SanitizeLogText(GetArgString("commandSource")) + "').");
                if (ShouldSendChatResponses())
                    SafeSendMessage(Msg("mrMsgPermissionDenied", lang).Replace("%user%", SanitizeUserName(callerName)));
                return true;
            }

            string rawInput = (GetArgString("rawInput") ?? "").Trim();
            if (string.IsNullOrEmpty(rawInput))
            {
                if (ShouldSendChatResponses())
                    SafeSendMessage(Msg("mrMsgSystemResetUsage", lang));
                return true;
            }

            string[] parts = rawInput.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            string firstToken = parts.Length > 0 ? parts[0].Trim() : "";
            string secondToken = parts.Length > 1 ? rawInput.Substring(rawInput.IndexOf(firstToken, StringComparison.Ordinal) + firstToken.Length).Trim() : "";

            // Step 2a: Cancel pending reset
            if (string.Equals(firstToken, "cancel", StringComparison.OrdinalIgnoreCase)
                || string.Equals(firstToken, "abort", StringComparison.OrdinalIgnoreCase)
                || string.Equals(firstToken, "abbrechen", StringComparison.OrdinalIgnoreCase))
            {
                string cancelledSystem = null;
                lock (StateLock)
                {
                    if (!string.IsNullOrEmpty(PendingResetSystem) && DateTime.UtcNow <= PendingResetExpiresUtc)
                        cancelledSystem = PendingResetSystem;
                    PendingResetSystem = null;
                    PendingResetUser = null;
                    PendingResetExpiresUtc = DateTime.MinValue;
                }

                if (ShouldSendChatResponses())
                {
                    if (!string.IsNullOrEmpty(cancelledSystem))
                        SafeSendMessage(Msg("mrMsgSystemResetCancelled", lang).Replace("%system%", SanitizeUserName(cancelledSystem)));
                    else
                        SafeSendMessage(Msg("mrMsgSystemResetNoPending", lang));
                }
                return true;
            }

            // Step 2b: Confirm pending reset
            if (string.Equals(firstToken, "confirm", StringComparison.OrdinalIgnoreCase)
                || string.Equals(firstToken, "bestätigen", StringComparison.OrdinalIgnoreCase)
                || string.Equals(firstToken, "bestaetigen", StringComparison.OrdinalIgnoreCase))
            {
                string targetSystem = null;
                lock (StateLock)
                {
                    bool hasValidPending = !string.IsNullOrEmpty(PendingResetSystem)
                        && DateTime.UtcNow <= PendingResetExpiresUtc
                        && (string.IsNullOrEmpty(PendingResetUser)
                            || string.Equals(PendingResetUser, callerName, StringComparison.OrdinalIgnoreCase));

                    if (hasValidPending && !string.IsNullOrEmpty(secondToken)
                        && !string.Equals(PendingResetSystem, secondToken, StringComparison.OrdinalIgnoreCase))
                    {
                        hasValidPending = false;
                    }

                    if (hasValidPending)
                        targetSystem = PendingResetSystem;

                    PendingResetSystem = null;
                    PendingResetUser = null;
                    PendingResetExpiresUtc = DateTime.MinValue;
                }

                if (string.IsNullOrEmpty(targetSystem))
                {
                    if (ShouldSendChatResponses())
                        SafeSendMessage(Msg("mrMsgSystemResetNoPending", lang));
                    return true;
                }

                if (ResetSystemCore(targetSystem, out int clearedCount, out string errMsg))
                {
                    CPH.SetArgument("clearedCount", clearedCount);
                    CPH.SetArgument("rankSystemName", targetSystem);
                    if (ShouldSendChatResponses())
                    {
                        SafeSendMessage(Msg("mrMsgSystemReset", lang)
                            .Replace("%system%", SanitizeUserName(targetSystem))
                            .Replace("%count%", clearedCount.ToString(CultureInfo.InvariantCulture)));
                    }
                    return true;
                }

                CPH.LogError(LogTag + " Error in RequestResetSystem confirm: " + SanitizeLogText(errMsg));
                if (ShouldSendChatResponses())
                    SafeSendMessage(Msg("mrMsgSystemResetFailed", lang).Replace("%system%", SanitizeUserName(targetSystem)));
                return false;
            }

            // Step 1: Request confirmation for the specified rank system
            string requestedSystem = ResolveCanonicalSystemName(rawInput, GetSettings());
            InspectRankSystem(requestedSystem, out bool isInitialized, out int rankCount, out int userCount);
            if (!isInitialized && userCount == 0)
            {
                if (ShouldSendChatResponses())
                    SafeSendMessage(Msg("mrMsgSystemNotFound", lang).Replace("%system%", SanitizeUserName(requestedSystem)));
                return true;
            }

            lock (StateLock)
            {
                PendingResetSystem = requestedSystem;
                PendingResetUser = callerName;
                PendingResetExpiresUtc = DateTime.UtcNow.AddSeconds(ResetConfirmTimeoutSeconds);
            }

            CPH.LogInfo(LogTag + " Reset confirmation requested for '" + SanitizeLogText(requestedSystem)
                + "' by " + SanitizeLogText(callerName) + " (" + userCount + " user(s), " + ResetConfirmTimeoutSeconds + "s TTL).");

            if (ShouldSendChatResponses())
            {
                SafeSendMessage(Msg("mrMsgSystemResetConfirm", lang)
                    .Replace("%user%", SanitizeUserName(callerName))
                    .Replace("%system%", SanitizeUserName(requestedSystem))
                    .Replace("%count%", userCount.ToString(CultureInfo.InvariantCulture))
                    .Replace("%seconds%", ResetConfirmTimeoutSeconds.ToString(CultureInfo.InvariantCulture)));
            }
            return true;
        }
        catch (Exception ex)
        {
            CPH.LogError(LogTag + " Error in RequestResetSystem: " + SanitizeLogText(ex.Message));
            if (ShouldSendChatResponses())
                SafeSendMessage(Msg("mrMsgSystemResetFailed", lang).Replace("%system%", "Multirank"));
            return false;
        }
    }

    private bool ResetSystemCore(string systemName, out int clearedCount, out string errorMessage)
    {
        clearedCount = 0;
        errorMessage = "";
        if (string.IsNullOrWhiteSpace(systemName))
        {
            errorMessage = "Rank system name is empty.";
            return false;
        }

        systemName = systemName.Trim();
        try
        {
            string lbVarName = VarLeaderboardPrefix + systemName;
            string varName = "watchtimePoints_" + systemName;

            lock (StateLock)
            {
                Dictionary<string, bool> usersToClear = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);

                // Collect ALL users with persisted points (not just Top 100!)
                var userVarList = CPH.GetTwitchUsersVar<int>(varName, true);
                if (userVarList != null)
                {
                    for (int i = 0; i < userVarList.Count; i++)
                    {
                        var uv = userVarList[i];
                        if (uv != null && !string.IsNullOrEmpty(uv.UserName))
                            usersToClear[uv.UserName] = true;
                    }
                }

                // Also include any entries from the cached leaderboard
                List<LeaderboardEntry> lb = LoadLeaderboardUnsafe(systemName);
                for (int i = 0; i < lb.Count; i++)
                {
                    if (!string.IsNullOrEmpty(lb[i].Username))
                        usersToClear[lb[i].Username] = true;
                }

                // Unset only this rank system's variable (NEVER unset shared 'twitchUserId'!)
                foreach (KeyValuePair<string, bool> kv in usersToClear)
                {
                    CPH.UnsetTwitchUserVar(kv.Key, varName);
                    clearedCount++;
                }

                CPH.UnsetGlobalVar(lbVarName, true);
            }

            CPH.LogInfo(LogTag + " System '" + SanitizeLogText(systemName) + "' has been reset (" + clearedCount + " user(s) cleared).");
            return true;
        }
        catch (Exception ex)
        {
            errorMessage = ex.Message ?? "Unknown error";
            CPH.LogError(LogTag + " Error resetting system '" + SanitizeLogText(systemName) + "': " + SanitizeLogText(errorMessage));
            return false;
        }
    }

    private void InspectRankSystem(string systemName, out bool isInitialized, out int rankCount, out int userCount)
    {
        isInitialized = false;
        rankCount = 0;
        userCount = 0;
        if (string.IsNullOrWhiteSpace(systemName))
            return;

        systemName = systemName.Trim();
        try
        {
            List<RankData> ranks = LoadRanksDescending(systemName);
            if (ranks != null && ranks.Count > 0)
            {
                isInitialized = true;
                rankCount = ranks.Count;
            }

            Dictionary<string, bool> users = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
            string varName = "watchtimePoints_" + systemName;
            var userVarList = CPH.GetTwitchUsersVar<int>(varName, true);
            if (userVarList != null)
            {
                for (int i = 0; i < userVarList.Count; i++)
                {
                    var uv = userVarList[i];
                    if (uv != null && !string.IsNullOrEmpty(uv.UserName))
                        users[uv.UserName] = true;
                }
            }

            List<LeaderboardEntry> lb = LoadLeaderboardUnsafe(systemName);
            for (int i = 0; i < lb.Count; i++)
            {
                if (!string.IsNullOrEmpty(lb[i].Username))
                    users[lb[i].Username] = true;
            }

            userCount = users.Count;
        }
        catch (Exception ex)
        {
            CPH.LogWarn(LogTag + " InspectRankSystem failed for '" + SanitizeLogText(systemName) + "': " + SanitizeLogText(ex.Message));
        }
    }

    private void RegisterKnownSystemUnsafe(string systemName)
    {
        if (string.IsNullOrWhiteSpace(systemName))
            return;
        string trimmed = systemName.Trim();
        try
        {
            List<string> list = new List<string>();
            string raw = CPH.GetGlobalVar<string>(VarKnownSystems, true);
            if (!string.IsNullOrEmpty(raw))
            {
                List<string> parsed = JsonConvert.DeserializeObject<List<string>>(raw);
                if (parsed != null)
                    list = parsed;
            }

            bool exists = false;
            for (int i = 0; i < list.Count; i++)
            {
                if (string.Equals(list[i], trimmed, StringComparison.OrdinalIgnoreCase))
                {
                    exists = true;
                    break;
                }
            }

            if (!exists)
            {
                list.Add(trimmed);
                CPH.SetGlobalVar(VarKnownSystems, JsonConvert.SerializeObject(list), true);
            }
        }
        catch { }
    }

    private void UnregisterKnownSystemUnsafe(string systemName)
    {
        if (string.IsNullOrWhiteSpace(systemName))
            return;
        string trimmed = systemName.Trim();
        try
        {
            string raw = CPH.GetGlobalVar<string>(VarKnownSystems, true);
            if (string.IsNullOrEmpty(raw))
                return;
            List<string> list = JsonConvert.DeserializeObject<List<string>>(raw);
            if (list == null)
                return;

            bool changed = false;
            for (int i = list.Count - 1; i >= 0; i--)
            {
                if (string.Equals(list[i], trimmed, StringComparison.OrdinalIgnoreCase))
                {
                    list.RemoveAt(i);
                    changed = true;
                }
            }
            if (changed)
                CPH.SetGlobalVar(VarKnownSystems, JsonConvert.SerializeObject(list), true);
        }
        catch { }
    }

    private bool DeleteRankSystem(string systemName, bool deleteUserPoints, out int clearedUsers, out string errorMessage)
    {
        clearedUsers = 0;
        errorMessage = "";
        if (string.IsNullOrWhiteSpace(systemName))
        {
            errorMessage = "Ungültiger Rangsystem-Name.";
            return false;
        }

        systemName = systemName.Trim();
        try
        {
            string lbVarName = VarLeaderboardPrefix + systemName;
            string varName = "watchtimePoints_" + systemName;

            lock (StateLock)
            {
                if (deleteUserPoints)
                {
                    Dictionary<string, bool> usersToClear = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
                    var userVarList = CPH.GetTwitchUsersVar<int>(varName, true);
                    if (userVarList != null)
                    {
                        for (int i = 0; i < userVarList.Count; i++)
                        {
                            var uv = userVarList[i];
                            if (uv != null && !string.IsNullOrEmpty(uv.UserName))
                                usersToClear[uv.UserName] = true;
                        }
                    }

                    List<LeaderboardEntry> lb = LoadLeaderboardUnsafe(systemName);
                    for (int i = 0; i < lb.Count; i++)
                    {
                        if (!string.IsNullOrEmpty(lb[i].Username))
                            usersToClear[lb[i].Username] = true;
                    }

                    foreach (KeyValuePair<string, bool> kv in usersToClear)
                    {
                        CPH.UnsetTwitchUserVar(kv.Key, varName);
                        clearedUsers++;
                    }
                }

                CPH.UnsetGlobalVar(systemName, true);
                CPH.UnsetGlobalVar(lbVarName, true);
                CPH.UnsetGlobalVar(lbVarName + "_corrupt_backup", true);
                CPH.UnsetGlobalVar("leaderboard_" + systemName, true);
                UnregisterKnownSystemUnsafe(systemName);
            }

            lock (RankCache)
            {
                RankCache.Remove(systemName);
            }

            CPH.LogInfo(LogTag + " Deleted rank system '" + SanitizeLogText(systemName) + "' (deleteUserPoints=" + deleteUserPoints + ", clearedUsers=" + clearedUsers + ").");
            return true;
        }
        catch (Exception ex)
        {
            errorMessage = ex.Message ?? "Unknown error";
            CPH.LogError(LogTag + " Error deleting rank system '" + SanitizeLogText(systemName) + "': " + SanitizeLogText(errorMessage));
            return false;
        }
    }

    private List<string> GetKnownSystems(MultirankSettings settings)
    {
        var seen = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        try
        {
            string raw = CPH.GetGlobalVar<string>(VarKnownSystems, true);
            if (!string.IsNullOrEmpty(raw))
            {
                List<string> parsed = JsonConvert.DeserializeObject<List<string>>(raw);
                if (parsed != null)
                {
                    for (int i = 0; i < parsed.Count; i++)
                    {
                        string s = (parsed[i] ?? "").Trim();
                        if (!string.IsNullOrEmpty(s) && !seen.ContainsKey(s))
                            seen[s] = s;
                    }
                }
            }
        }
        catch { }

        var candidates = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        if (settings != null && settings.MultiPresets != null)
        {
            for (int i = 0; i < settings.MultiPresets.Count; i++)
            {
                MultiQueryPreset p = settings.MultiPresets[i];
                if (p == null || string.IsNullOrWhiteSpace(p.Systems)) continue;
                string[] parts = p.Systems.Split(new[] { ',', ';', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
                for (int j = 0; j < parts.Length; j++)
                {
                    string s = parts[j].Trim();
                    if (!string.IsNullOrEmpty(s) && !seen.ContainsKey(s) && !candidates.ContainsKey(s))
                        candidates[s] = s;
                }
            }
        }

        string[] defaults = new string[] { "Giveaway", "Zelda" };
        for (int i = 0; i < defaults.Length; i++)
        {
            if (!seen.ContainsKey(defaults[i]) && !candidates.ContainsKey(defaults[i]))
                candidates[defaults[i]] = defaults[i];
        }

        // Backup- und Export-Dateien scannen, aber nur uebernehmen, wenn sie live in Streamer.bot existieren
        ScanDirectoryForSystemNames(GetDefaultBackupDirectory(), "*.txt", candidates);
        ScanDirectoryForSystemNames(GetExportsDirectory(), "*.sb", candidates);

        foreach (KeyValuePair<string, string> kv in candidates)
        {
            if (!seen.ContainsKey(kv.Key) && TryProbeRankSystem(kv.Value, out _, out _))
                seen[kv.Key] = kv.Value;
        }

        List<string> result = new List<string>(seen.Values);
        result.Sort(StringComparer.OrdinalIgnoreCase);
        return result;
    }

    private void ScanDirectoryForSystemNames(string dirPath, string searchPattern, Dictionary<string, string> seen)
    {
        try
        {
            if (string.IsNullOrEmpty(dirPath) || !Directory.Exists(dirPath))
                return;
            string[] files = Directory.GetFiles(dirPath, searchPattern);
            for (int i = 0; i < files.Length; i++)
            {
                string baseName = Path.GetFileNameWithoutExtension(files[i]);
                if (string.IsNullOrWhiteSpace(baseName)) continue;
                if (baseName.StartsWith("settings_", StringComparison.OrdinalIgnoreCase)) continue;
                if (baseName.EndsWith("_mixitup", StringComparison.OrdinalIgnoreCase))
                    baseName = baseName.Substring(0, baseName.Length - "_mixitup".Length);
                baseName = baseName.Trim();
                if (!string.IsNullOrEmpty(baseName) && IsValidRankSystemName(baseName) && !seen.ContainsKey(baseName))
                    seen[baseName] = baseName;
            }
        }
        catch { }
    }

    private string ResolveCanonicalSystemName(string inputName, MultirankSettings settings)
    {
        string trimmed = (inputName ?? "").Trim();
        if (string.IsNullOrEmpty(trimmed))
            return "";

        List<string> known = GetKnownSystems(settings);
        for (int i = 0; i < known.Count; i++)
        {
            if (string.Equals(known[i], trimmed, StringComparison.OrdinalIgnoreCase))
                return known[i];
        }
        return trimmed;
    }

    private string GetExportsDirectory()
    {
        return Path.Combine(GetDataDirectory(), DefaultExportsFolderName);
    }

    private static bool IsValidRankSystemName(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) return false;
        string trimmed = name.Trim();
        if (trimmed.Length > 48) return false;
        for (int i = 0; i < trimmed.Length; i++)
        {
            char c = trimmed[i];
            bool ok = (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9')
                || c == '_' || c == '-' || c == ' ';
            if (!ok) return false;
        }
        return true;
    }

    private bool TryProbeRankSystem(string systemName, out int rankCount, out int lbCount)
    {
        rankCount = 0;
        lbCount = 0;
        if (string.IsNullOrWhiteSpace(systemName)) return false;
        string trimmed = systemName.Trim();
        bool found = false;

        try
        {
            string rawRanks = CPH.GetGlobalVar<string>(trimmed, true);
            if (!string.IsNullOrWhiteSpace(rawRanks))
            {
                List<RankData> ranks = JsonConvert.DeserializeObject<List<RankData>>(rawRanks);
                if (ranks != null)
                {
                    rankCount = ranks.Count;
                    found = true;
                }
            }
        }
        catch { }

        try
        {
            string rawLb = CPH.GetGlobalVar<string>(VarLeaderboardPrefix + trimmed, true);
            if (string.IsNullOrWhiteSpace(rawLb))
                rawLb = CPH.GetGlobalVar<string>("leaderboard_" + trimmed, true);
            if (!string.IsNullOrWhiteSpace(rawLb))
            {
                List<LeaderboardEntry> lb = JsonConvert.DeserializeObject<List<LeaderboardEntry>>(rawLb);
                if (lb != null)
                {
                    lbCount = lb.Count;
                    found = true;
                }
            }
        }
        catch { }

        return found;
    }

    private List<RankData> LoadRankDefinitionsForSystem(string systemName)
    {
        var result = new List<RankData>();
        if (string.IsNullOrWhiteSpace(systemName)) return result;
        try
        {
            string raw = CPH.GetGlobalVar<string>(systemName.Trim(), true);
            if (!string.IsNullOrWhiteSpace(raw))
            {
                List<RankData> parsed = JsonConvert.DeserializeObject<List<RankData>>(raw);
                if (parsed != null)
                {
                    parsed.Sort(CompareRankAscending);
                    return parsed;
                }
            }
        }
        catch { }
        return result;
    }

    private void SaveRankDefinitionsForSystem(string systemName, List<RankData> ranks)
    {
        string trimmed = (systemName ?? "").Trim();
        if (string.IsNullOrEmpty(trimmed)) return;
        List<RankData> clean = new List<RankData>();
        if (ranks != null)
        {
            for (int i = 0; i < ranks.Count; i++)
            {
                if (ranks[i] == null || string.IsNullOrWhiteSpace(ranks[i].Rank)) continue;
                int pts = ranks[i].Points < 0 ? 0 : ranks[i].Points;
                clean.Add(new RankData { Rank = ranks[i].Rank.Trim(), Points = pts });
            }
        }
        clean.Sort(CompareRankAscending);
        lock (StateLock)
        {
            CPH.SetGlobalVar(trimmed, JsonConvert.SerializeObject(clean), true);
            RegisterKnownSystemUnsafe(trimmed);
        }
    }

    private static bool ParseRankDefinitionsText(string text, out List<RankData> ranks, out string error)
    {
        ranks = new List<RankData>();
        error = null;
        string[] lines = (text ?? "").Split(new char[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i].Trim();
            if (string.IsNullOrEmpty(line) || line.StartsWith("#", StringComparison.Ordinal))
                continue;

            int sepIdx = line.IndexOf(';');
            if (sepIdx < 0) sepIdx = line.IndexOf('|');
            if (sepIdx < 0) sepIdx = line.IndexOf(':');
            if (sepIdx <= 0 || sepIdx >= line.Length - 1)
            {
                error = "Zeile " + (i + 1) + " ungültig (erwartet: Rangname;Punkte): " + line;
                return false;
            }

            string rName = line.Substring(0, sepIdx).Trim();
            string rPtsRaw = line.Substring(sepIdx + 1).Trim();
            if (string.IsNullOrEmpty(rName) || !int.TryParse(rPtsRaw, NumberStyles.Integer, CultureInfo.InvariantCulture, out int pts) || pts < 0)
            {
                error = "Zeile " + (i + 1) + " hat ungültige Punkte (>= 0 erwartet): " + line;
                return false;
            }

            ranks.Add(new RankData { Rank = rName, Points = pts });
            if (ranks.Count >= MaxRankDefinitions)
                break;
        }

        if (ranks.Count == 0)
        {
            error = "Mindestens ein Rang muss definiert sein (z. B. Einsteiger;0).";
            return false;
        }

        ranks.Sort(CompareRankAscending);
        return true;
    }

    private static string FormatRankDefinitionsText(List<RankData> ranks)
    {
        if (ranks == null || ranks.Count == 0)
            return "Einsteiger;0";
        var sb = new StringBuilder();
        for (int i = 0; i < ranks.Count; i++)
        {
            if (ranks[i] == null || string.IsNullOrWhiteSpace(ranks[i].Rank)) continue;
            if (sb.Length > 0) sb.AppendLine();
            sb.Append(ranks[i].Rank.Trim()).Append(";").Append(ranks[i].Points.ToString(CultureInfo.InvariantCulture));
        }
        return sb.Length > 0 ? sb.ToString() : "Einsteiger;0";
    }

    public class RankSystemExportConfig
    {
        public string SystemName { get; set; }
        public List<RankData> Ranks { get; set; } = new List<RankData>();
        public string CmdUserRank { get; set; }
        public string CmdLeaderboard { get; set; }
        public string CmdAddPoints { get; set; }
        public string CmdSetPoints { get; set; }
        public bool CommandsEnabled { get; set; } = true;
        public bool IncludeTimer { get; set; } = false;
        public int TimerPointsPerTick { get; set; } = 1;
        public int TopPlaces { get; set; } = 10;
    }

    private static string DeterministicGuid(string seed)
    {
        using (SHA256 sha = SHA256.Create())
        {
            byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes("sbot_multirank:" + (seed ?? "")));
            byte[] g = new byte[16];
            Array.Copy(hash, 0, g, 0, 16);
            g[6] = (byte)((g[6] & 0x0F) | 0x50); // Version 5 style
            g[8] = (byte)((g[8] & 0x3F) | 0x80); // RFC 4122 variant
            return new Guid(g).ToString();
        }
    }

    private static JObject MakeSbAction(string actId, string name, string group, JArray subActions, JArray triggers, JArray collapsedGroups)
    {
        return new JObject
        {
            ["id"] = actId,
            ["queue"] = DefaultQueueId,
            ["enabled"] = true,
            ["excludeFromHistory"] = false,
            ["excludeFromPending"] = false,
            ["name"] = name,
            ["group"] = group,
            ["alwaysRun"] = false,
            ["randomAction"] = false,
            ["concurrent"] = false,
            ["triggers"] = triggers ?? new JArray(),
            ["subActions"] = subActions ?? new JArray(),
            ["collapsedGroups"] = collapsedGroups ?? new JArray()
        };
    }

    private static JObject MakeSbCommand(string cmdId, string name, string command, string group, bool enabled, string[] permittedGroups)
    {
        JArray perms = new JArray();
        if (permittedGroups != null)
        {
            for (int i = 0; i < permittedGroups.Length; i++)
                perms.Add(permittedGroups[i]);
        }
        return new JObject
        {
            ["id"] = cmdId,
            ["name"] = name,
            ["enabled"] = enabled,
            ["include"] = false,
            ["mode"] = 0,
            ["command"] = command,
            ["regexExplicitCapture"] = false,
            ["location"] = 0,
            ["ignoreBotAccount"] = true,
            ["ignoreInternal"] = true,
            ["sources"] = 3,
            ["persistCounter"] = false,
            ["persistUserCounter"] = false,
            ["caseSensitive"] = false,
            ["globalCooldown"] = 0,
            ["userCooldown"] = 0,
            ["group"] = group,
            ["grantType"] = 0,
            ["permittedUsers"] = new JArray(),
            ["permittedGroups"] = perms,
            ["_uiIwwMNAAL8h4D3YWTFGiJcGDYdb"] = command
        };
    }

    private static JObject MakeSbSetArg(string seed, string varName, object value, int index, string parentId)
    {
        return new JObject
        {
            ["variableName"] = varName,
            ["value"] = value != null ? JToken.FromObject(value) : JValue.CreateString(""),
            ["autoType"] = true,
            ["id"] = DeterministicGuid(seed),
            ["weight"] = 0.0,
            ["type"] = 123,
            ["parentId"] = parentId != null ? (JToken)JValue.CreateString(parentId) : JValue.CreateNull(),
            ["enabled"] = true,
            ["index"] = index
        };
    }

    private static JObject MakeSbComment(string seed, string text, int index, string color)
    {
        return new JObject
        {
            ["value"] = text,
            ["color"] = color,
            ["id"] = DeterministicGuid(seed),
            ["weight"] = 0.0,
            ["type"] = 1009,
            ["parentId"] = JValue.CreateNull(),
            ["enabled"] = true,
            ["index"] = index
        };
    }

    private static JObject MakeSbGroup(string seed, string name, int index, JArray children, string color)
    {
        string gid = DeterministicGuid(seed);
        for (int i = 0; i < children.Count; i++)
        {
            JObject ch = children[i] as JObject;
            if (ch != null)
            {
                ch["parentId"] = gid;
                ch["index"] = i;
            }
        }
        return new JObject
        {
            ["name"] = name,
            ["color"] = color,
            ["random"] = false,
            ["subActions"] = children,
            ["id"] = gid,
            ["weight"] = 0.0,
            ["type"] = 99900,
            ["parentId"] = JValue.CreateNull(),
            ["enabled"] = true,
            ["index"] = index
        };
    }

    private static JObject MakeSbExecMethod(string seed, string methodName, int index, string parentId)
    {
        return new JObject
        {
            ["executeCodeId"] = CoreCSharpSubActionId,
            ["method"] = methodName,
            ["runOnUiThread"] = false,
            ["saveResultToVariable"] = false,
            ["saveToVariable"] = JValue.CreateNull(),
            ["id"] = DeterministicGuid(seed),
            ["weight"] = 0.0,
            ["type"] = 99998,
            ["parentId"] = parentId != null ? (JToken)JValue.CreateString(parentId) : JValue.CreateNull(),
            ["enabled"] = true,
            ["index"] = index
        };
    }

    private static JObject MakeSbTriggerCmd(string seed, string cmdId)
    {
        return new JObject
        {
            ["commandId"] = cmdId,
            ["id"] = DeterministicGuid(seed),
            ["type"] = 401,
            ["enabled"] = true,
            ["exclusions"] = new JArray()
        };
    }

    private static JObject MakeSbTriggerSimple(string seed, int trigType)
    {
        return new JObject
        {
            ["id"] = DeterministicGuid(seed),
            ["type"] = trigType,
            ["enabled"] = true,
            ["exclusions"] = new JArray()
        };
    }

    public string BuildRankSystemSbExport(RankSystemExportConfig cfg)
    {
        if (cfg == null || !IsValidRankSystemName(cfg.SystemName))
            throw new ArgumentException("Ungültiger Rangsystem-Name.");

        string sys = cfg.SystemName.Trim();
        string sysKey = sys.ToLowerInvariant();
        string group = "[sbot_multirank] Multirank - " + sys;
        string cmdGroup = "[sbot_multirank] Multirank - " + sys;
        int topPlaces = cfg.TopPlaces < 1 ? 10 : (cfg.TopPlaces > MaxTopPlaces ? MaxTopPlaces : cfg.TopPlaces);
        int timerPts = cfg.TimerPointsPerTick < 1 ? 1 : cfg.TimerPointsPerTick;

        List<RankData> ranks = cfg.Ranks != null && cfg.Ranks.Count > 0
            ? new List<RankData>(cfg.Ranks)
            : new List<RankData> { new RankData { Rank = "Einsteiger", Points = 0 } };
        ranks.Sort(CompareRankAscending);

        JArray actions = new JArray();
        JArray commands = new JArray();

        // 1. Initialize Rank System (Trigger 706 = Streamer.bot Started)
        JArray initSubs = new JArray();
        JArray initCollapsed = new JArray();
        initSubs.Add(MakeSbGroup("rank:" + sysKey + ":init:grp:sys", "Set Rank System Name", 0, new JArray
        {
            MakeSbSetArg("rank:" + sysKey + ":init:sys", "rankSystemName", sys, 0, null),
            MakeSbSetArg("rank:" + sysKey + ":init:allow", "allowEditorTest", true, 1, null),
            MakeSbSetArg("rank:" + sysKey + ":init:count", "rankCount", ranks.Count, 2, null)
        }, "#B31DA2FF"));

        for (int i = 0; i < ranks.Count; i++)
        {
            int num = i + 1;
            JObject rGrp = MakeSbGroup("rank:" + sysKey + ":init:grp:r" + num, "Rank " + num, num, new JArray
            {
                MakeSbSetArg("rank:" + sysKey + ":init:r" + num + ":n", "rank_" + num + "_name", ranks[i].Rank, 0, null),
                MakeSbSetArg("rank:" + sysKey + ":init:r" + num + ":p", "rank_" + num + "_points", ranks[i].Points, 1, null)
            }, "#B31DA2FF");
            initSubs.Add(rGrp);
            if (ranks.Count > 3)
                initCollapsed.Add(rGrp["id"]);
        }
        initSubs.Add(MakeSbExecMethod("rank:" + sysKey + ":init:exec", "InizialRankSystem", initSubs.Count, null));
        actions.Add(MakeSbAction(
            DeterministicGuid("rank:" + sysKey + ":act:init"),
            "[Multirank] - " + sys + " - Initialize Rank System",
            group,
            initSubs,
            new JArray { MakeSbTriggerSimple("rank:" + sysKey + ":init:trig", 706) },
            initCollapsed));

        // 2. Command User Rank
        JArray rankTrigs = new JArray();
        string cmdRank = (cfg.CmdUserRank ?? "").Trim();
        if (!string.IsNullOrEmpty(cmdRank))
        {
            string cmdId = DeterministicGuid("rank:" + sysKey + ":cmd:rank");
            commands.Add(MakeSbCommand(cmdId, "[Multirank] Rank (" + sys + ")", cmdRank, cmdGroup, cfg.CommandsEnabled, null));
            rankTrigs.Add(MakeSbTriggerCmd("rank:" + sysKey + ":rank:trig", cmdId));
        }
        actions.Add(MakeSbAction(
            DeterministicGuid("rank:" + sysKey + ":act:rank"),
            "[Multirank] - " + sys + " - Command User Rank",
            group,
            new JArray
            {
                MakeSbGroup("rank:" + sysKey + ":rank:grp", "Set Rank System Name", 0, new JArray
                {
                    MakeSbSetArg("rank:" + sysKey + ":rank:sys", "rankSystemName", sys, 0, null)
                }, "#B31DA2FF"),
                MakeSbExecMethod("rank:" + sysKey + ":rank:exec", "Execute", 1, null)
            },
            rankTrigs,
            new JArray()));

        // 3. Command Leaderboard
        JArray lbTrigs = new JArray();
        string cmdLb = (cfg.CmdLeaderboard ?? "").Trim();
        if (!string.IsNullOrEmpty(cmdLb))
        {
            string cmdId = DeterministicGuid("rank:" + sysKey + ":cmd:lb");
            commands.Add(MakeSbCommand(cmdId, "[Multirank] Leaderboard (" + sys + ")", cmdLb, cmdGroup, cfg.CommandsEnabled, null));
            lbTrigs.Add(MakeSbTriggerCmd("rank:" + sysKey + ":lb:trig", cmdId));
        }
        actions.Add(MakeSbAction(
            DeterministicGuid("rank:" + sysKey + ":act:lb"),
            "[Multirank] - " + sys + " - Command Leaderboard",
            group,
            new JArray
            {
                MakeSbGroup("rank:" + sysKey + ":lb:grp", "Leaderboard Settings", 0, new JArray
                {
                    MakeSbSetArg("rank:" + sysKey + ":lb:sys", "rankSystemName", sys, 0, null),
                    MakeSbSetArg("rank:" + sysKey + ":lb:top", "topPlaces", topPlaces, 1, null)
                }, "#B31DA2FF"),
                MakeSbExecMethod("rank:" + sysKey + ":lb:exec", "getLeaderboard", 1, null)
            },
            lbTrigs,
            new JArray()));

        // 4. Command Add Points (addPoints — Chat: Mod/Broadcaster "<User> [Punkte]", Redeem/Run Action: Ausloeser +1 oder pointsToAdd)
        JArray addTrigs = new JArray();
        string cmdAdd = (cfg.CmdAddPoints ?? "").Trim();
        if (!string.IsNullOrEmpty(cmdAdd))
        {
            string cmdId = DeterministicGuid("rank:" + sysKey + ":cmd:add");
            commands.Add(MakeSbCommand(cmdId, "[Multirank] Add Points (" + sys + ")", cmdAdd, cmdGroup, cfg.CommandsEnabled, new string[] { "Moderators" }));
            addTrigs.Add(MakeSbTriggerCmd("rank:" + sysKey + ":add:trig", cmdId));
        }
        actions.Add(MakeSbAction(
            DeterministicGuid("rank:" + sysKey + ":act:add"),
            "[Multirank] - " + sys + " - Command Add Points",
            group,
            new JArray
            {
                MakeSbComment("rank:" + sysKey + ":add:note", "Chat (Mod/Broadcaster): " + (string.IsNullOrEmpty(cmdAdd) ? "!add" : cmdAdd) + " @User [Punkte] (Default +1, negativ zum Abziehen). Per Redeem / Run Action optional: targetUser, pointsToAdd, silent=True.", 0, "#80FF00"),
                MakeSbGroup("rank:" + sysKey + ":add:grp", "Add Points Settings", 1, new JArray
                {
                    MakeSbSetArg("rank:" + sysKey + ":add:sys", "rankSystemName", sys, 0, null)
                }, "#B31DA2FF"),
                MakeSbExecMethod("rank:" + sysKey + ":add:exec", "addPoints", 2, null)
            },
            addTrigs,
            new JArray()));

        // 5. Command Set Points
        JArray setTrigs = new JArray();
        string cmdSet = (cfg.CmdSetPoints ?? "").Trim();
        if (!string.IsNullOrEmpty(cmdSet))
        {
            string cmdId = DeterministicGuid("rank:" + sysKey + ":cmd:set");
            commands.Add(MakeSbCommand(cmdId, "[Multirank] Set Points (" + sys + ")", cmdSet, cmdGroup, cfg.CommandsEnabled, new string[] { "Moderators" }));
            setTrigs.Add(MakeSbTriggerCmd("rank:" + sysKey + ":set:trig", cmdId));
        }
        actions.Add(MakeSbAction(
            DeterministicGuid("rank:" + sysKey + ":act:set"),
            "[Multirank] - " + sys + " - Command Set Points",
            group,
            new JArray
            {
                MakeSbGroup("rank:" + sysKey + ":set:grp", "Set Points Arguments", 0, new JArray
                {
                    MakeSbSetArg("rank:" + sysKey + ":set:sys", "rankSystemName", sys, 0, null),
                    MakeSbSetArg("rank:" + sysKey + ":set:user", "targetUser", "%input0%", 1, null),
                    MakeSbSetArg("rank:" + sysKey + ":set:pts", "pointsToSet", "%input1%", 2, null)
                }, "#B31DA2FF"),
                MakeSbExecMethod("rank:" + sysKey + ":set:exec", "setWatchPoints", 1, null)
            },
            setTrigs,
            new JArray()));

        // 6. Optional: Timer Add Points (Present Viewers)
        if (cfg.IncludeTimer)
        {
            string ifId = DeterministicGuid("rank:" + sysKey + ":timer:if");
            string trueId = DeterministicGuid("rank:" + sysKey + ":timer:true");
            string falseId = DeterministicGuid("rank:" + sysKey + ":timer:false");
            JObject trueBranch = new JObject
            {
                ["subActions"] = new JArray { MakeSbExecMethod("rank:" + sysKey + ":timer:exec", "addWatchPoints", 0, trueId) },
                ["id"] = trueId,
                ["weight"] = 0.0,
                ["type"] = 99901,
                ["parentId"] = ifId,
                ["enabled"] = true,
                ["index"] = 0
            };
            JObject falseBranch = new JObject
            {
                ["subActions"] = new JArray(),
                ["id"] = falseId,
                ["weight"] = 0.0,
                ["type"] = 99902,
                ["parentId"] = ifId,
                ["enabled"] = true,
                ["index"] = 1
            };
            JObject ifSa = new JObject
            {
                ["input"] = "%isLive%",
                ["operation"] = 0,
                ["value"] = "True",
                ["autoType"] = true,
                ["subActions"] = new JArray { trueBranch, falseBranch },
                ["id"] = ifId,
                ["weight"] = 0.0,
                ["type"] = 120,
                ["parentId"] = JValue.CreateNull(),
                ["enabled"] = true,
                ["index"] = 0
            };
            JObject getLive = new JObject
            {
                ["source"] = 0,
                ["variableName"] = "isTwitchLive",
                ["persisted"] = false,
                ["destinationVariable"] = "isLive",
                ["defaultValue"] = false,
                ["id"] = DeterministicGuid("rank:" + sysKey + ":timer:getlive"),
                ["weight"] = 0.0,
                ["type"] = 121,
                ["parentId"] = JValue.CreateNull(),
                ["enabled"] = true,
                ["index"] = 0
            };
            actions.Add(MakeSbAction(
                DeterministicGuid("rank:" + sysKey + ":act:timer"),
                "[Multirank] - " + sys + " - Timer Add Points",
                group,
                new JArray
                {
                    MakeSbGroup("rank:" + sysKey + ":timer:grp:live", "Check if Twitch is Live", 0, new JArray { getLive }, "#B31DA2FF"),
                    MakeSbGroup("rank:" + sysKey + ":timer:grp:sys", "Set Rank System Name", 1, new JArray
                    {
                        MakeSbSetArg("rank:" + sysKey + ":timer:sys", "rankSystemName", sys, 0, null)
                    }, "#B31DA2FF"),
                    MakeSbGroup("rank:" + sysKey + ":timer:grp:pts", "Points per Tick", 2, new JArray
                    {
                        MakeSbSetArg("rank:" + sysKey + ":timer:pts", "pointsToAdd", timerPts, 0, null)
                    }, "#B31DA2FF"),
                    MakeSbGroup("rank:" + sysKey + ":timer:grp:exec", "Execute Logic", 3, new JArray { ifSa }, "#B31DA2FF")
                },
                new JArray { MakeSbTriggerSimple("rank:" + sysKey + ":timer:trig", 124) },
                new JArray()));
        }

        // 7. Admin Actions (Export, Import, Rebuild, Reset)
        actions.Add(MakeSbAction(
            DeterministicGuid("rank:" + sysKey + ":act:export"),
            "[Multirank] - " + sys + " - Admin Export Points",
            group,
            new JArray
            {
                MakeSbGroup("rank:" + sysKey + ":exp:grp", "Export Settings", 0, new JArray
                {
                    MakeSbSetArg("rank:" + sysKey + ":exp:sys", "rankSystemName", sys, 0, null),
                    MakeSbSetArg("rank:" + sysKey + ":exp:path", "exportPath", @"plugins\sbot_multirank\data\backups", 1, null)
                }, "#B31DA2FF"),
                MakeSbExecMethod("rank:" + sysKey + ":exp:exec", "exportPoints", 1, null)
            },
            new JArray(),
            new JArray()));

        actions.Add(MakeSbAction(
            DeterministicGuid("rank:" + sysKey + ":act:import"),
            "[Multirank] - " + sys + " - Admin Import Points",
            group,
            new JArray
            {
                MakeSbGroup("rank:" + sysKey + ":imp:grp", "Import Settings", 0, new JArray
                {
                    MakeSbSetArg("rank:" + sysKey + ":imp:sys", "rankSystemName", sys, 0, null),
                    MakeSbSetArg("rank:" + sysKey + ":imp:path", "filePath", @"plugins\sbot_multirank\data\backups\" + sys + ".txt", 1, null)
                }, "#B31DA2FF"),
                MakeSbExecMethod("rank:" + sysKey + ":imp:exec", "importPoints", 1, null)
            },
            new JArray(),
            new JArray()));

        actions.Add(MakeSbAction(
            DeterministicGuid("rank:" + sysKey + ":act:rebuild"),
            "[Multirank] - " + sys + " - Admin Rebuild Leaderboard",
            group,
            new JArray
            {
                MakeSbGroup("rank:" + sysKey + ":reb:grp", "Rebuild Settings (leave filePath empty to rebuild from Streamer.bot DB)", 0, new JArray
                {
                    MakeSbSetArg("rank:" + sysKey + ":reb:sys", "rankSystemName", sys, 0, null),
                    MakeSbSetArg("rank:" + sysKey + ":reb:path", "filePath", "", 1, null)
                }, "#B31DA2FF"),
                MakeSbExecMethod("rank:" + sysKey + ":reb:exec", "initLeaderboardFromFile", 1, null)
            },
            new JArray(),
            new JArray()));

        actions.Add(MakeSbAction(
            DeterministicGuid("rank:" + sysKey + ":act:reset"),
            "[Multirank] - " + sys + " - Admin Reset System",
            group,
            new JArray
            {
                MakeSbComment("rank:" + sysKey + ":rst:warn", "Safety: Set confirmReset to True before running manually to wipe all " + sys + " points!", 0, "#FF8000"),
                MakeSbGroup("rank:" + sysKey + ":rst:grp", "Reset Settings", 1, new JArray
                {
                    MakeSbSetArg("rank:" + sysKey + ":rst:sys", "rankSystemName", sys, 0, null),
                    MakeSbSetArg("rank:" + sysKey + ":rst:confirm", "confirmReset", false, 1, null)
                }, "#B31DA2FF"),
                MakeSbExecMethod("rank:" + sysKey + ":rst:exec", "resetSystem", 2, null)
            },
            new JArray(),
            new JArray()));

        string multirankQueueId = DeterministicGuid("queue:multirank:core");
        JObject multirankQueue = new JObject
        {
            ["id"] = multirankQueueId,
            ["blocking"] = true,
            ["name"] = "[Multirank] - Queue - Core"
        };
        for (int ai = 0; ai < actions.Count; ai++)
        {
            JObject actObj = actions[ai] as JObject;
            if (actObj != null)
                actObj["queue"] = multirankQueueId;
        }

        JObject root = new JObject
        {
            ["meta"] = new JObject
            {
                ["name"] = "Multirank - " + sys,
                ["author"] = "sbot_multirank GUI",
                ["version"] = ScriptVersion,
                ["description"] = "Rank system package for '" + sys + "' (requires sbot_multirank Core Engine)."
            },
            ["data"] = new JObject
            {
                ["actions"] = actions,
                ["commands"] = commands,
                ["timers"] = new JArray(),
                ["queues"] = new JArray { multirankQueue }
            },
            ["version"] = 24,
            ["exportedFrom"] = "1.0.7",
            ["minimumVersion"] = "1.0.0-alpha.1"
        };

        byte[] jsonBytes = new UTF8Encoding(false).GetBytes(root.ToString(Formatting.None));
        byte[] gzBytes;
        using (var ms = new MemoryStream())
        {
            using (var gz = new GZipStream(ms, CompressionLevel.Optimal, true))
            {
                gz.Write(jsonBytes, 0, jsonBytes.Length);
            }
            gzBytes = ms.ToArray();
        }
        // Deterministischer GZip-Header (MTIME = 0 -> U0JBRR+LCAAAAAAA)
        if (gzBytes.Length >= 8)
        {
            gzBytes[4] = 0;
            gzBytes[5] = 0;
            gzBytes[6] = 0;
            gzBytes[7] = 0;
        }

        byte[] payload = new byte[4 + gzBytes.Length];
        payload[0] = (byte)'S';
        payload[1] = (byte)'B';
        payload[2] = (byte)'A';
        payload[3] = (byte)'E';
        Array.Copy(gzBytes, 0, payload, 4, gzBytes.Length);
        return Convert.ToBase64String(payload);
    }

    // =========================================================================
    // UPDATE CHECKER & 1-CLICK DOWNLOADER (Broadcaster only)
    // =========================================================================
    public bool CheckForUpdate()
    {
        try
        {
            EnsurePluginDirectoryAndReadmeLink();
            string lang = GetLanguage();
            SyncSettingsFromArgs(lang);
            if (!IsConfigBoolTrue("multirankCheckForUpdates", VarCheckForUpdates, GetSettings().CheckForUpdates))
                return true;

            RunUpdateCheck(lang, false);
        }
        catch (Exception ex)
        {
            CPH.LogError(LogTag + " Error in CheckForUpdate: " + SanitizeLogText(ex.Message));
        }
        return true;
    }

    public bool CheckUpdateManual()
    {
        try
        {
            string lang = GetLanguage();
            SyncSettingsFromArgs(lang);

            string rawInput = GetArgString("rawInput").ToLowerInvariant();
            string[] tokens = rawInput.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            if (tokens.Length > 0 && (tokens[0] == "get" || tokens[0] == "getupdate" || tokens[0] == "download"))
            {
                ParseUpdateDownloadFlags(rawInput, out bool forceDownload, out bool fullImport, out string channelOverride);
                bool allowDowngrade = string.Equals(channelOverride, "stable", StringComparison.OrdinalIgnoreCase);
                HandleGetUpdateCommand(lang, forceDownload, fullImport, channelOverride, allowDowngrade);
                return true;
            }

            if (!HasBroadcasterPermission(out string userName))
            {
                SafeSendMessage(Msg("mrMsgUpdateDenied", lang).Replace("%user%", SanitizeUserName(userName)));
                return true;
            }

            if (IsManualUpdateRateLimited())
            {
                CPH.LogInfo(LogTag + " Manual update check throttled (cooldown active).");
                return true;
            }

            SetVar(VarLastManualUpdateIso, GetUtcNow().ToString("o", CultureInfo.InvariantCulture));
            RunUpdateCheck(lang, true);
        }
        catch (Exception ex)
        {
            CPH.LogError(LogTag + " Error in CheckUpdateManual: " + SanitizeLogText(ex.Message));
        }
        return true;
    }

    public bool DownloadUpdate()
    {
        try
        {
            string lang = GetLanguage();
            SyncSettingsFromArgs(lang);
            ParseUpdateDownloadFlags(GetArgString("rawInput"), out bool forceDownload, out bool fullImport, out string channelOverride);
            bool allowDowngrade = string.Equals(channelOverride, "stable", StringComparison.OrdinalIgnoreCase);
            HandleGetUpdateCommand(lang, forceDownload, fullImport, channelOverride, allowDowngrade);
        }
        catch (Exception ex)
        {
            CPH.LogError(LogTag + " Error in DownloadUpdate: " + SanitizeLogText(ex.Message));
        }
        return true;
    }

    private void ParseUpdateDownloadFlags(string rawInput, out bool forceDownload, out bool fullImport, out string channelOverride)
    {
        forceDownload = false;
        fullImport = false;
        channelOverride = "";
        if (string.IsNullOrWhiteSpace(rawInput)) return;
        string[] parts = rawInput.ToLowerInvariant().Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
        for (int i = 0; i < parts.Length; i++)
        {
            string p = parts[i];
            if (p == "force") forceDownload = true;
            else if (p == "full" || p == "all" || p == "init" || p == "initial") fullImport = true;
            else if (p == "stable" || p == "main" || p == "rollback") channelOverride = "stable";
            else if (p == "dev" || p == "beta") channelOverride = "dev";
        }
    }

    private string GetActiveUpdateChannel(string channelOverride = "")
    {
        if (!string.IsNullOrWhiteSpace(channelOverride))
            return NormalizeUpdateChannel(channelOverride);
        string argChan = GetArgString("multirankUpdateChannel");
        if (!string.IsNullOrWhiteSpace(argChan))
            return NormalizeUpdateChannel(argChan);
        return NormalizeUpdateChannel(GetSettings().UpdateChannel);
    }

    private UpdateCheckResult CheckForUpdateInternal(string channelOverride = "")
    {
        string channel = GetActiveUpdateChannel(channelOverride);
        var res = new UpdateCheckResult
        {
            Success = false,
            UpdateAvailable = false,
            Channel = channel,
            LatestLabel = ScriptVersion,
            FolderName = "",
            DownloadRef = "",
            ReleaseUrl = GitHubReleasesFallbackUrl,
            ErrorMessage = ""
        };

        SetVar(VarScriptVersion, ScriptVersion);
        SetVar(VarLastUpdateCheckIso, GetUtcNow().ToString("o", CultureInfo.InvariantCulture));

        try
        {
            if (channel == "dev")
            {
                string json = FetchLatestReleaseJson(GitHubDevCommitUrl, UpdateCheckTimeoutMs);
                if (string.IsNullOrEmpty(json))
                {
                    res.ErrorMessage = "GitHub dev-Branch nicht erreichbar.";
                    return res;
                }
                JObject obj = JObject.Parse(json);
                string fullSha = obj["sha"] != null ? obj["sha"].ToString().Trim() : "";
                if (!StrictCommitShaRegex.IsMatch(fullSha))
                {
                    res.ErrorMessage = "Ungültige Commit-SHA vom dev-Branch.";
                    return res;
                }
                string shortSha = fullSha.Substring(0, 7).ToLowerInvariant();
                string htmlUrl = ValidateReleaseUrl(obj["html_url"] != null ? obj["html_url"].ToString().Trim() : "");
                string installedDevSha = GetGlobalStringRaw(VarInstalledDevSha).ToLowerInvariant();
                if (string.IsNullOrEmpty(installedDevSha))
                    installedDevSha = GetGlobalStringRaw(VarLastDevSha).ToLowerInvariant();
                if (installedDevSha.Length > 7)
                    installedDevSha = installedDevSha.Substring(0, 7);
                bool updateAvail = string.IsNullOrEmpty(installedDevSha) || !installedDevSha.StartsWith(shortSha, StringComparison.OrdinalIgnoreCase);

                res.Success = true;
                res.UpdateAvailable = updateAvail;
                res.LatestLabel = ScriptVersion + " (" + shortSha + ")";
                res.FolderName = "dev-" + shortSha;
                res.DownloadRef = fullSha;
                res.ReleaseUrl = htmlUrl;

                SetVar(VarLatestVersion, res.LatestLabel);
                SetVar(VarUpdateAvailable, updateAvail ? "true" : "false");
                return res;
            }
            else
            {
                string json = FetchLatestReleaseJson(GitHubLatestReleaseUrl, UpdateCheckTimeoutMs);
                if (string.IsNullOrEmpty(json))
                {
                    res.ErrorMessage = "GitHub Releases-API nicht erreichbar.";
                    return res;
                }
                JObject obj = JObject.Parse(json);
                string tagName = obj["tag_name"] != null ? obj["tag_name"].ToString().Trim() : "";
                string releaseUrl = ValidateReleaseUrl(obj["html_url"] != null ? obj["html_url"].ToString().Trim() : "");
                string cleanLatest = NormalizeVersionString(tagName);

                if (!IsSafeTagName(tagName) || !IsSafeCleanVersion(cleanLatest))
                {
                    res.ErrorMessage = "Ungültiges Release-Tag: " + SanitizeLogText(tagName);
                    return res;
                }

                bool updateAvail = IsNewerVersion(ScriptVersion, cleanLatest);
                res.Success = true;
                res.UpdateAvailable = updateAvail;
                res.LatestLabel = cleanLatest;
                res.FolderName = cleanLatest;
                res.DownloadRef = tagName;
                res.ReleaseUrl = releaseUrl;

                SetVar(VarLatestVersion, cleanLatest);
                SetVar(VarUpdateAvailable, updateAvail ? "true" : "false");
                return res;
            }
        }
        catch (Exception ex)
        {
            res.ErrorMessage = SanitizeLogText(ex.Message);
            return res;
        }
    }

    private UpdateDownloadResult DownloadUpdateInternal(bool forceDownload, bool fullImport, string channelOverride, bool allowDowngrade)
    {
        UpdateCheckResult check = CheckForUpdateInternal(channelOverride);
        var res = new UpdateDownloadResult
        {
            Success = false,
            AlreadyUpToDate = false,
            CopiedToClipboard = false,
            Channel = check.Channel,
            TargetLabel = check.LatestLabel,
            FilePath = "",
            ReleaseUrl = check.ReleaseUrl,
            ErrorMessage = check.ErrorMessage
        };

        if (!check.Success)
            return res;

        if (!check.UpdateAvailable && !forceDownload && !allowDowngrade)
        {
            res.Success = true;
            res.AlreadyUpToDate = true;
            return res;
        }

        if (string.IsNullOrEmpty(check.FolderName) || !StrictUpdateFolderRegex.IsMatch(check.FolderName))
        {
            res.ErrorMessage = "Ungültiger Zielordnername.";
            return res;
        }

        string targetFileKind = fullImport ? "import" : "update";
        string rawUrl = string.Format(CultureInfo.InvariantCulture, GitHubRawFileUrlTemplate, Uri.EscapeDataString(check.DownloadRef), targetFileKind + ".sb");
        string importContent = DownloadImportString(rawUrl, UpdateDownloadTimeoutMs);

        if (string.IsNullOrEmpty(importContent) && !fullImport)
        {
            CPH.LogInfo(LogTag + " No update.sb found for " + SanitizeLogText(check.DownloadRef) + ", falling back to full import.sb.");
            targetFileKind = "import";
            rawUrl = string.Format(CultureInfo.InvariantCulture, GitHubRawFileUrlTemplate, Uri.EscapeDataString(check.DownloadRef), "import.sb");
            importContent = DownloadImportString(rawUrl, UpdateDownloadTimeoutMs);
        }

        if (string.IsNullOrEmpty(importContent))
        {
            res.ErrorMessage = "Download von " + targetFileKind + ".sb fehlgeschlagen.";
            return res;
        }

        importContent = importContent.Trim();
        if (!ValidateStreamerBotImportPayload(importContent, out string validationError))
        {
            res.ErrorMessage = "Integritätsprüfung fehlgeschlagen: " + SanitizeLogText(validationError);
            return res;
        }

        if (RequireSha256Verification)
        {
            string shaFileName = targetFileKind == "update" ? "update.sb" : "import.sb";
            string sumsUrl = string.Format(CultureInfo.InvariantCulture, GitHubRawFileUrlTemplate, Uri.EscapeDataString(check.DownloadRef), Sha256SumsFileName);
            string sumsContent = HttpGetBounded(sumsUrl, "raw.githubusercontent.com", "text/plain", UpdateCheckTimeoutMs, MaxSha256SumsBytes);
            if (!VerifyPayloadSha256(importContent, shaFileName, sumsContent, out string shaError))
            {
                res.ErrorMessage = "SHA-256-Prüfung fehlgeschlagen: " + SanitizeLogText(shaError);
                return res;
            }
        }

        EnsurePluginDirectoryAndReadmeLink();

        string updatesBaseDir = Path.GetFullPath(GetUpdateOutputDirectory());
        string versionDir = Path.GetFullPath(GetUpdateVersionDirectory(check.FolderName));
        string updatesBasePrefix = updatesBaseDir.EndsWith(Path.DirectorySeparatorChar.ToString(), StringComparison.Ordinal)
            ? updatesBaseDir
            : updatesBaseDir + Path.DirectorySeparatorChar;
        if (!versionDir.StartsWith(updatesBasePrefix, StringComparison.OrdinalIgnoreCase))
        {
            res.ErrorMessage = "Zielverzeichnis liegt außerhalb des Update-Ordners.";
            return res;
        }

        Directory.CreateDirectory(versionDir);
        string fileName = targetFileKind == "update" ? "update.sb" : "import.sb";
        string filePath = Path.GetFullPath(Path.Combine(versionDir, fileName));

        string expectedPrefix = versionDir.EndsWith(Path.DirectorySeparatorChar.ToString(), StringComparison.Ordinal)
            ? versionDir
            : versionDir + Path.DirectorySeparatorChar;
        if (!filePath.StartsWith(expectedPrefix, StringComparison.OrdinalIgnoreCase))
        {
            res.ErrorMessage = "Zieldatei liegt außerhalb des Zielverzeichnisses.";
            return res;
        }

        File.WriteAllText(filePath, importContent, Encoding.ASCII);

        if (check.Channel == "dev" && check.DownloadRef.Length >= 7)
        {
            string dlShort = check.DownloadRef.Substring(0, 7).ToLowerInvariant();
            SetVar(VarInstalledDevSha, dlShort);
            SetVar(VarLastDevSha, dlShort);
        }

        bool copied = TryCopyToClipboard(importContent);
        CPH.LogInfo(LogTag + " Downloaded " + SanitizeLogText(check.LatestLabel) + " " + targetFileKind + ".sb to '" + SanitizeLogText(filePath) + "' (clipboard: " + copied + ").");

        res.Success = true;
        res.CopiedToClipboard = copied;
        res.FilePath = filePath;
        return res;
    }

    private void HandleGetUpdateCommand(string lang, bool forceDownload, bool fullImport = false, string channelOverride = "", bool allowDowngrade = false)
    {
        if (!HasBroadcasterPermission(out string userName))
        {
            SafeSendMessage(Msg("mrMsgUpdateDownloadDenied", lang).Replace("%user%", SanitizeUserName(userName)));
            return;
        }

        UpdateDownloadResult res = DownloadUpdateInternal(forceDownload, fullImport, channelOverride, allowDowngrade);
        if (!res.Success)
        {
            CPH.LogError(LogTag + " Update download failed: " + SanitizeLogText(res.ErrorMessage));
            SafeSendMessage(Msg("mrMsgUpdateDownloadFailed", lang)
                .Replace("%latestVersion%", res.TargetLabel)
                .Replace("%currentVersion%", ScriptVersion));
            return;
        }

        if (res.AlreadyUpToDate)
        {
            SafeSendMessage(Msg("mrMsgUpdateUpToDate", lang)
                .Replace("%currentVersion%", ScriptVersion)
                .Replace("%latestVersion%", res.TargetLabel)
                .Replace("%url%", res.ReleaseUrl));
            return;
        }

        string templateKey = res.CopiedToClipboard ? "mrMsgUpdateDownloadSuccess" : "mrMsgUpdateDownloadFileOnly";
        SafeSendMessage(Msg(templateKey, lang)
            .Replace("%latestVersion%", res.TargetLabel)
            .Replace("%currentVersion%", ScriptVersion)
            .Replace("%filePath%", FormatChatSafePath(res.FilePath, false))
            .Replace("%url%", res.ReleaseUrl));
    }

    private void TryRunScheduledUpdateCheck(string lang)
    {
        try
        {
            if (!IsConfigBoolTrue("multirankCheckForUpdates", VarCheckForUpdates, GetSettings().CheckForUpdates))
                return;

            string rawLastCheck = GetGlobalStringRaw(VarLastUpdateCheckIso);
            if (TryParseIsoUtc(rawLastCheck, out DateTime lastCheckUtc))
            {
                if ((GetUtcNow() - lastCheckUtc).TotalHours < UpdateCheckIntervalHours)
                    return;
            }

            // Zeitstempel sowie Action-Argumente sofort auf dem Action-Thread aufloesen,
            // HTTP-Pruefung im Hintergrund ausfuehren (blockiert nicht die Action-Queue).
            SetVar(VarLastUpdateCheckIso, GetUtcNow().ToString("o", CultureInfo.InvariantCulture));
            bool notify = IsConfigBoolTrue("multirankUpdateNotifyChat", VarUpdateNotifyChat, GetSettings().UpdateNotifyChat);
            string activeChannel = GetActiveUpdateChannel();
            string updateAvailableTemplate = Msg("mrMsgUpdateAvailable", lang);
            ThreadPool.QueueUserWorkItem(delegate
            {
                try { RunUpdateCheck(lang, false, notify, activeChannel, updateAvailableTemplate); }
                catch (Exception ex) { CPH.LogWarn(LogTag + " Background update check failed: " + SanitizeLogText(ex.Message)); }
            });
        }
        catch (Exception ex)
        {
            CPH.LogWarn(LogTag + " Scheduled update check skipped: " + SanitizeLogText(ex.Message));
        }
    }

    private void RunUpdateCheck(string lang, bool isManualCommand, bool? notifyChat = null, string channelOverride = "", string preloadedUpdateAvailableMsg = null)
    {
        UpdateCheckResult check = CheckForUpdateInternal(channelOverride);
        if (!check.Success)
        {
            CPH.LogWarn(LogTag + " Update check failed: " + SanitizeLogText(check.ErrorMessage));
            if (isManualCommand)
                SafeSendMessage(Msg("mrMsgUpdateCheckFailed", lang).Replace("%currentVersion%", ScriptVersion));
            return;
        }

        if (check.UpdateAvailable)
        {
            CPH.LogWarn(LogTag + " Update available (" + check.Channel + ")! Current: v" + ScriptVersion + " -> Latest: v" + check.LatestLabel + " | " + check.ReleaseUrl);
            if (isManualCommand || (notifyChat ?? IsConfigBoolTrue("multirankUpdateNotifyChat", VarUpdateNotifyChat, GetSettings().UpdateNotifyChat)))
            {
                string template = !string.IsNullOrEmpty(preloadedUpdateAvailableMsg) ? preloadedUpdateAvailableMsg : Msg("mrMsgUpdateAvailable", lang);
                SafeSendMessage(template
                    .Replace("%currentVersion%", ScriptVersion)
                    .Replace("%latestVersion%", check.LatestLabel)
                    .Replace("%url%", check.ReleaseUrl));
            }
        }
        else
        {
            CPH.LogInfo(LogTag + " Up to date (v" + ScriptVersion + ", latest: v" + check.LatestLabel + ").");
            if (isManualCommand)
            {
                SafeSendMessage(Msg("mrMsgUpdateUpToDate", lang)
                    .Replace("%currentVersion%", ScriptVersion)
                    .Replace("%latestVersion%", check.LatestLabel)
                    .Replace("%url%", check.ReleaseUrl));
            }
        }
    }

    private List<ChangelogEntry> FetchRepositoryChangelog(string mode, out string errorMsg)
    {
        errorMsg = "";
        var items = new List<ChangelogEntry>();
        try
        {
            bool isReleases = string.Equals(mode, "releases", StringComparison.OrdinalIgnoreCase);
            string apiUrl = isReleases ? GitHubReleasesListUrl : GitHubDevCommitsListUrl;
            string json = HttpGetBounded(apiUrl, "api.github.com", "application/vnd.github+json", UpdateCheckTimeoutMs, MaxChangelogJsonBytes);
            if (string.IsNullOrEmpty(json))
            {
                errorMsg = "Keine Antwort von GitHub API.";
                return items;
            }

            JArray arr = JArray.Parse(json);
            for (int i = 0; i < arr.Count; i++)
            {
                JObject item = arr[i] as JObject;
                if (item == null) continue;

                if (isReleases)
                {
                    string tag = item["tag_name"] != null ? item["tag_name"].ToString().Trim() : "";
                    string name = item["name"] != null ? item["name"].ToString().Trim() : tag;
                    string published = item["published_at"] != null ? item["published_at"].ToString().Trim() : "";
                    string url = ValidateReleaseUrl(item["html_url"] != null ? item["html_url"].ToString().Trim() : "");
                    string dateStr = published.Length >= 10 ? published.Substring(0, 10) : "";

                    items.Add(new ChangelogEntry
                    {
                        TagOrSha = tag,
                        TypeBadge = "RELEASE",
                        BadgeBg = "#2E2248",
                        BadgeFg = "#C49BFF",
                        Title = string.IsNullOrEmpty(name) ? tag : name,
                        DateText = dateStr,
                        Url = url
                    });
                }
                else
                {
                    string sha = item["sha"] != null ? item["sha"].ToString().Trim() : "";
                    string shortSha = sha.Length >= 7 ? sha.Substring(0, 7) : sha;
                    JObject commitObj = item["commit"] as JObject;
                    string msg = commitObj != null && commitObj["message"] != null ? commitObj["message"].ToString() : "";
                    string firstLine = msg.Split(new char[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Length > 0
                        ? msg.Split(new char[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)[0].Trim()
                        : "(kein Titel)";
                    JObject authorObj = commitObj != null ? commitObj["author"] as JObject : null;
                    string rawDate = authorObj != null && authorObj["date"] != null ? authorObj["date"].ToString().Trim() : "";
                    string dateStr = rawDate.Length >= 10 ? rawDate.Substring(0, 10) : "";
                    string url = ValidateReleaseUrl(item["html_url"] != null ? item["html_url"].ToString().Trim() : "");

                    string lower = firstLine.ToLowerInvariant();
                    string badge = "CHORE";
                    string bg = "#252532";
                    string fg = "#A8A8C0";
                    if (lower.StartsWith("fix") || lower.Contains("bug"))
                    {
                        badge = "FIX"; bg = "#3B181E"; fg = "#F87171";
                    }
                    else if (lower.StartsWith("feat") || lower.StartsWith("add"))
                    {
                        badge = "FEAT"; bg = "#143022"; fg = "#4ADE80";
                    }
                    else if (lower.StartsWith("improve") || lower.StartsWith("refactor") || lower.StartsWith("perf"))
                    {
                        badge = "IMPROVE"; bg = "#3A2B12"; fg = "#FBBF24";
                    }

                    items.Add(new ChangelogEntry
                    {
                        TagOrSha = shortSha,
                        TypeBadge = badge,
                        BadgeBg = bg,
                        BadgeFg = fg,
                        Title = firstLine,
                        DateText = dateStr,
                        Url = url
                    });
                }
            }
        }
        catch (Exception ex)
        {
            errorMsg = SanitizeLogText(ex.Message);
            CPH.LogWarn(LogTag + " Changelog fetch failed (" + mode + "): " + errorMsg);
        }
        return items;
    }

    // =========================================================================
    // LEADERBOARD & RANK HELPERS
    // =========================================================================
    private string GetSystemName()
    {
        string name = GetArgString("rankSystemName");
        return !string.IsNullOrEmpty(name) ? name : "Rank_Giveaway";
    }

    private MultiQueryPreset FindMultiPreset(MultirankSettings settings, string presetName)
    {
        if (settings == null || settings.MultiPresets == null || settings.MultiPresets.Count == 0)
            return null;

        if (!string.IsNullOrWhiteSpace(presetName))
        {
            string trimmed = presetName.Trim();
            for (int i = 0; i < settings.MultiPresets.Count; i++)
            {
                MultiQueryPreset p = settings.MultiPresets[i];
                if (p != null && string.Equals(p.Name, trimmed, StringComparison.OrdinalIgnoreCase))
                    return p;
            }
            CPH.LogWarn(LogTag + " Multi-query preset '" + SanitizeLogText(trimmed) + "' not found; falling back to default.");
        }

        for (int i = 0; i < settings.MultiPresets.Count; i++)
        {
            MultiQueryPreset p = settings.MultiPresets[i];
            if (p != null && string.Equals(p.Name, "default", StringComparison.OrdinalIgnoreCase))
                return p;
        }
        return settings.MultiPresets[0];
    }

    private void ResolveMultiQueryConfig(
        bool preferDefaultPreset,
        out List<string> systems,
        out int topPlaces,
        out int delayMs,
        out bool skipEmpty,
        out bool presetSendChat)
    {
        MultirankSettings settings = GetSettings();
        string argPreset = GetArgString("multiPreset");
        string argMultiSystems = GetArgString("rankSystemNames");
        string argSingleSystem = GetArgString("rankSystemName");

        MultiQueryPreset preset = null;
        if (!string.IsNullOrEmpty(argPreset))
        {
            preset = FindMultiPreset(settings, argPreset);
        }
        else if (preferDefaultPreset && string.IsNullOrEmpty(argMultiSystems) && string.IsNullOrEmpty(argSingleSystem))
        {
            preset = FindMultiPreset(settings, "default");
        }

        topPlaces = preset != null ? preset.TopPlaces : 10;
        delayMs = preset != null ? preset.DelayMs : settings.MultiDefaultDelayMs;
        skipEmpty = preset != null ? preset.SkipEmpty : settings.MultiDefaultSkipEmpty;
        presetSendChat = preset != null ? preset.SendChat : true;

        string rawSystems = preset != null ? (preset.Systems ?? "") : "";
        if (!string.IsNullOrEmpty(argMultiSystems))
            rawSystems = argMultiSystems;
        else if (string.IsNullOrEmpty(rawSystems))
            rawSystems = argSingleSystem;

        if (!string.IsNullOrEmpty(GetArgString("topPlaces")))
            topPlaces = GetArgInt("topPlaces", topPlaces);
        if (!string.IsNullOrEmpty(GetArgString("multiDelayMs")))
            delayMs = GetArgInt("multiDelayMs", delayMs);
        if (!string.IsNullOrEmpty(GetArgString("multiSkipEmpty")))
            skipEmpty = GetArgBool("multiSkipEmpty", skipEmpty);

        if (topPlaces < 1) topPlaces = 1;
        if (topPlaces > MaxTopPlaces) topPlaces = MaxTopPlaces;
        if (delayMs < 0) delayMs = 0;
        if (delayMs > MaxMultiDelayMs) delayMs = MaxMultiDelayMs;

        systems = ParseSystemNames(rawSystems);
    }

    private static List<string> ParseSystemNames(string raw)
    {
        var result = new List<string>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        if (!string.IsNullOrWhiteSpace(raw))
        {
            string[] parts = raw.Split(new char[] { ',', ';', '|' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < parts.Length; i++)
            {
                string trimmed = parts[i].Trim();
                if (string.IsNullOrEmpty(trimmed)) continue;
                if (!seen.Add(trimmed)) continue;
                result.Add(trimmed);
                if (result.Count >= MaxMultiSystems)
                    break;
            }
        }

        if (result.Count == 0)
            result.Add("Rank_Giveaway");

        return result;
    }

    private static string SanitizeArgKeySuffix(string systemName)
    {
        if (string.IsNullOrWhiteSpace(systemName))
            return "System";
        var sb = new StringBuilder(systemName.Length);
        for (int i = 0; i < systemName.Length; i++)
        {
            char c = systemName[i];
            if ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '_')
                sb.Append(c);
            else if (c == ' ' || c == '-')
                sb.Append('_');
        }
        string cleaned = sb.ToString();
        return string.IsNullOrEmpty(cleaned) ? "System" : cleaned;
    }

    private static readonly Dictionary<string, KeyValuePair<string, List<RankData>>> RankCache =
        new Dictionary<string, KeyValuePair<string, List<RankData>>>(StringComparer.Ordinal);

    private List<RankData> LoadRanksDescending(string systemName)
    {
        string jsonArray = CPH.GetGlobalVar<string>(systemName, true);
        if (string.IsNullOrEmpty(jsonArray))
            return null;

        try
        {
            lock (RankCache)
            {
                if (RankCache.TryGetValue(systemName, out KeyValuePair<string, List<RankData>> hit) && hit.Key == jsonArray)
                    return hit.Value;
            }
            List<RankData> ranks = JsonConvert.DeserializeObject<List<RankData>>(jsonArray);
            if (ranks == null || ranks.Count == 0)
                return null;
            ranks.Sort(CompareRankDescending);
            lock (RankCache) { RankCache[systemName] = new KeyValuePair<string, List<RankData>>(jsonArray, ranks); }
            return ranks;
        }
        catch (Exception ex)
        {
            CPH.LogError(LogTag + " Failed to parse rank list for '" + SanitizeLogText(systemName) + "': " + SanitizeLogText(ex.Message));
            return null;
        }
    }

    private List<LeaderboardEntry> LoadLeaderboardUnsafe(string systemName)
    {
        string lbVarName = VarLeaderboardPrefix + systemName;
        string json = CPH.GetGlobalVar<string>(lbVarName, true);
        if (string.IsNullOrWhiteSpace(json))
            json = CPH.GetGlobalVar<string>("leaderboard_" + systemName, true);
        if (string.IsNullOrEmpty(json))
            return new List<LeaderboardEntry>();

        try
        {
            List<LeaderboardEntry> lb = JsonConvert.DeserializeObject<List<LeaderboardEntry>>(json);
            return lb != null ? lb : new List<LeaderboardEntry>();
        }
        catch (Exception ex)
        {
            CPH.SetGlobalVar(lbVarName + "_corrupt_backup", json, true);
            CPH.LogWarn(LogTag + " Corrupted leaderboard cache for '" + SanitizeLogText(systemName) + "', backed up to '" + lbVarName + "_corrupt_backup' and resetting cache: " + SanitizeLogText(ex.Message));
            return new List<LeaderboardEntry>();
        }
    }

    // Nur unter StateLock verwenden.
    private const int MaxWrittenUserIdsCacheEntries = 10000;
    private static readonly Dictionary<string, string> WrittenUserIds = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

    private static Dictionary<string, LeaderboardEntry> BuildLeaderboardIndex(List<LeaderboardEntry> lb)
    {
        var index = new Dictionary<string, LeaderboardEntry>(StringComparer.OrdinalIgnoreCase);
        for (int i = 0; i < lb.Count; i++)
        {
            if (lb[i] != null && !string.IsNullOrEmpty(lb[i].Username) && !index.ContainsKey(lb[i].Username))
                index[lb[i].Username] = lb[i];
        }
        return index;
    }

    private void UpsertLeaderboardEntryInMemory(List<LeaderboardEntry> lb, string username, int points, string userId, Dictionary<string, LeaderboardEntry> index = null)
    {
        if (string.IsNullOrEmpty(username)) return;

        if (string.IsNullOrEmpty(userId) || userId == "0")
        {
            string storedId = CPH.GetTwitchUserVar<string>(username, "twitchUserId", true);
            userId = !string.IsNullOrEmpty(storedId) ? storedId : "0";
        }
        else if (!WrittenUserIds.TryGetValue(username, out string known) || known != userId)
        {
            CPH.SetTwitchUserVar(username, "twitchUserId", userId, true);
            if (WrittenUserIds.Count >= MaxWrittenUserIdsCacheEntries)
                WrittenUserIds.Clear();
            WrittenUserIds[username] = userId;
        }

        LeaderboardEntry existing = null;
        if (index != null)
        {
            index.TryGetValue(username, out existing);
        }
        else
        {
            for (int i = 0; i < lb.Count; i++)
            {
                if (lb[i] != null && string.Equals(lb[i].Username, username, StringComparison.OrdinalIgnoreCase))
                {
                    existing = lb[i];
                    break;
                }
            }
        }

        if (existing != null)
        {
            existing.Points = points;
            existing.UserId = userId;
            existing.Username = username;
        }
        else if (points > 0)
        {
            var entry = new LeaderboardEntry { Username = username, UserId = userId, Points = points };
            lb.Add(entry);
            if (index != null) index[username] = entry;
        }
    }

    private void SaveLeaderboardUnsafe(string systemName, List<LeaderboardEntry> lb)
    {
        for (int i = lb.Count - 1; i >= 0; i--)
        {
            if (lb[i] == null || lb[i].Points <= 0 || string.IsNullOrEmpty(lb[i].Username))
                lb.RemoveAt(i);
        }

        lb.Sort(CompareLeaderboardDescending);

        if (lb.Count > MaxLeaderboardEntries)
            lb.RemoveRange(MaxLeaderboardEntries, lb.Count - MaxLeaderboardEntries);

        string lbVarName = VarLeaderboardPrefix + systemName;
        CPH.SetGlobalVar(lbVarName, JsonConvert.SerializeObject(lb), true);
    }

    private static int CompareRankAscending(RankData a, RankData b)
    {
        if (a == null && b == null) return 0;
        if (a == null) return -1;
        if (b == null) return 1;
        return a.Points.CompareTo(b.Points);
    }

    private static int CompareRankDescending(RankData a, RankData b)
    {
        if (a == null && b == null) return 0;
        if (a == null) return 1;
        if (b == null) return -1;
        return b.Points.CompareTo(a.Points);
    }

    private static int CompareLeaderboardDescending(LeaderboardEntry a, LeaderboardEntry b)
    {
        if (a == null && b == null) return 0;
        if (a == null) return 1;
        if (b == null) return -1;
        int cmp = b.Points.CompareTo(a.Points);
        if (cmp != 0) return cmp;
        return string.Compare(a.Username, b.Username, StringComparison.OrdinalIgnoreCase);
    }

    private int GetUserPointsSafe(string userName, string varName)
    {
        try
        {
            return CPH.GetTwitchUserVar<int>(userName, varName, true);
        }
        catch
        {
            return 0;
        }
    }

    private static readonly object BotCacheLock = new object();
    private static Dictionary<string, bool> BotCache;
    private static string BotCacheGroup;
    private static DateTime BotCacheExpiresUtc;

    private Dictionary<string, bool> LoadIgnoredUsersCached(string botGroupName)
    {
        lock (BotCacheLock)
        {
            if (BotCache == null || !string.Equals(BotCacheGroup, botGroupName, StringComparison.OrdinalIgnoreCase) || DateTime.UtcNow >= BotCacheExpiresUtc)
            {
                BotCache = LoadIgnoredUsers(botGroupName);
                BotCacheGroup = botGroupName;
                BotCacheExpiresUtc = DateTime.UtcNow.AddSeconds(60);
            }
            return BotCache;
        }
    }

    private Dictionary<string, bool> LoadIgnoredUsers(string botGroupName)
    {
        Dictionary<string, bool> ignored = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
        if (string.IsNullOrEmpty(botGroupName))
            return ignored;

        try
        {
            var groupUsers = CPH.UsersInGroup(botGroupName);
            if (groupUsers != null)
            {
                foreach (var bot in groupUsers)
                {
                    if (bot != null && !string.IsNullOrEmpty(bot.Username))
                        ignored[bot.Username] = true;
                }
            }
        }
        catch (Exception ex)
        {
            CPH.LogWarn(LogTag + " Could not load bot group '" + SanitizeLogText(botGroupName) + "': " + SanitizeLogText(ex.Message));
        }

        return ignored;
    }

    private void ExtractUserFromViewerItem(object item, out string userName, out string userId)
    {
        userName = "";
        userId = "0";

        Dictionary<string, object> dict = item as Dictionary<string, object>;
        if (dict != null)
        {
            object val;
            if (dict.TryGetValue("login", out val) && val != null) userName = val.ToString();
            else if (dict.TryGetValue("display_name", out val) && val != null) userName = val.ToString();
            else if (dict.TryGetValue("userName", out val) && val != null) userName = val.ToString();
            else if (dict.TryGetValue("name", out val) && val != null) userName = val.ToString();

            if (dict.TryGetValue("id", out val) && val != null) userId = val.ToString();
            else if (dict.TryGetValue("userId", out val) && val != null) userId = val.ToString();
            else if (dict.TryGetValue("user_id", out val) && val != null) userId = val.ToString();
            return;
        }

        Type type = item.GetType();
        var loginProp = type.GetProperty("Login") ?? type.GetProperty("Name") ?? type.GetProperty("UserName") ?? type.GetProperty("Username");
        if (loginProp != null)
        {
            object v = loginProp.GetValue(item, null);
            if (v != null) userName = v.ToString();
        }

        var idProp = type.GetProperty("Id") ?? type.GetProperty("UserId");
        if (idProp != null)
        {
            object v = idProp.GetValue(item, null);
            if (v != null) userId = v.ToString();
        }
    }

    private string NormalizeImportMode(string rawMode)
    {
        string normalized = (rawMode ?? "").Trim().ToLowerInvariant();
        if (string.IsNullOrEmpty(normalized) || normalized == "overwrite" || normalized == "replace" || normalized == "set")
            return "overwrite";
        if (normalized == "add" || normalized == "sum")
            return "add";
        if (normalized == "max" || normalized == "highest")
            return "max";

        CPH.LogWarn(LogTag + " Unknown importMode '" + SanitizeLogText(rawMode) + "', falling back to 'overwrite'.");
        return "overwrite";
    }

    private static int ComputeImportedPoints(int currentPoints, int importedPoints, string importMode)
    {
        if (importMode == "add")
        {
            long sum = (long)currentPoints + importedPoints;
            return sum > int.MaxValue ? int.MaxValue : (int)sum;
        }
        if (importMode == "max")
            return importedPoints > currentPoints ? importedPoints : currentPoints;
        return importedPoints;
    }

    private bool IsPathWithinPluginRoot(string candidatePath)
    {
        if (string.IsNullOrWhiteSpace(candidatePath))
            return false;
        try
        {
            string pluginRoot = Path.GetFullPath(GetPluginRootDirectory());
            string fullCandidate = Path.GetFullPath(candidatePath);
            string rootTrimmed = pluginRoot.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            if (string.Equals(fullCandidate.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar), rootTrimmed, StringComparison.OrdinalIgnoreCase))
                return true;
            string rootPrefix = rootTrimmed + Path.DirectorySeparatorChar;
            return fullCandidate.StartsWith(rootPrefix, StringComparison.OrdinalIgnoreCase);
        }
        catch
        {
            return false;
        }
    }

    private string ValidateAllowedFileSystemPath(string resolvedPath, string argName)
    {
        if (string.IsNullOrWhiteSpace(resolvedPath))
            return "";
        bool allowExternal = GetArgBool("allowExternalPath", false);
        if (!allowExternal && !IsPathWithinPluginRoot(resolvedPath))
        {
            CPH.LogWarn(LogTag + " Blocked path outside plugin directory for '" + argName + "' ('" + SanitizeLogText(resolvedPath) + "'). Set allowExternalPath=true to explicitly allow external paths.");
            return "";
        }
        return resolvedPath;
    }

    private string ResolveExportDirectory(string rawPath)
    {
        string resolved;
        if (!string.IsNullOrWhiteSpace(rawPath))
        {
            string trimmed = rawPath.Trim();
            resolved = Path.IsPathRooted(trimmed)
                ? trimmed
                : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, trimmed);
        }
        else
        {
            string configured = GetGlobalStringRaw(VarBackupFolder);
            if (!string.IsNullOrWhiteSpace(configured))
            {
                string trimmed = configured.Trim();
                resolved = Path.IsPathRooted(trimmed)
                    ? trimmed
                    : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, trimmed);
            }
            else
            {
                resolved = GetDefaultBackupDirectory();
            }
        }

        return ValidateAllowedFileSystemPath(resolved, "exportPath");
    }

    private string ResolveInputFilePath(string rawPath, string defaultFileName)
    {
        string resolved;
        if (string.IsNullOrWhiteSpace(rawPath))
        {
            string defaultDir = ResolveExportDirectory("");
            if (string.IsNullOrEmpty(defaultDir))
                return "";
            resolved = Path.Combine(defaultDir, defaultFileName);
        }
        else
        {
            string trimmed = rawPath.Trim();
            if (Path.IsPathRooted(trimmed))
            {
                resolved = trimmed;
            }
            else
            {
                string relativeToBase = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, trimmed);
                if (File.Exists(relativeToBase))
                {
                    resolved = relativeToBase;
                }
                else
                {
                    string defaultDir = ResolveExportDirectory("");
                    resolved = string.IsNullOrEmpty(defaultDir)
                        ? relativeToBase
                        : Path.Combine(defaultDir, trimmed);
                }
            }
        }

        return ValidateAllowedFileSystemPath(resolved, "filePath");
    }

    private string SanitizeFileNameSegment(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) return "RankSystem";
        char[] invalid = Path.GetInvalidFileNameChars();
        StringBuilder sb = new StringBuilder(name.Length);
        for (int i = 0; i < name.Length; i++)
        {
            char c = name[i];
            bool isInvalid = c == '.' || c == '/' || c == '\\';
            if (!isInvalid)
            {
                for (int j = 0; j < invalid.Length; j++)
                {
                    if (c == invalid[j]) { isInvalid = true; break; }
                }
            }
            sb.Append(isInvalid ? '_' : c);
        }
        string result = sb.ToString().Trim('_');
        return string.IsNullOrEmpty(result) ? "RankSystem" : result;
    }

    // =========================================================================
    // PERMISSION HELPERS (Hardened Defense-in-Depth + Streamer.bot Standard)
    // - Prioritizes strict UserId == BroadcastUserId matching.
    // - Name-based fallback is restricted to Twitch (YouTube display names are not unique).
    // - Blocks Shared Chat guests and rejects spoofable flag-only args without chat context.
    // - Direct editor test requires manual test trigger (not Timer/WS/HTTP DoAction),
    //   with optional explicit opt-in (allowEditorTest=true) for scripts/timers.
    // =========================================================================
    private bool IsTwitchCommandSource()
    {
        string source = GetArgString("commandSource").ToLowerInvariant();
        return source == "twitch" || source == "twitchwhisper" || source == "whisper";
    }

    private bool HasVerifiedChatCommandContext()
    {
        string source = GetArgString("commandSource");
        string userId = GetArgString("userId");
        return !string.IsNullOrEmpty(source) && !string.IsNullOrEmpty(userId);
    }

    private bool IsDirectManualEditorTest()
    {
        string userId = GetArgString("userId");
        string userName = GetArgString("user");
        if (string.IsNullOrEmpty(userName))
            userName = GetArgString("userName");
        if (!string.IsNullOrEmpty(userId) || !string.IsNullOrEmpty(userName))
            return false;

        // Explicit opt-in for timers / automated internal actions without user context
        if (GetArgBool("allowEditorTest", false))
            return true;

        // Reject any chat/command source
        if (!string.IsNullOrEmpty(GetArgString("commandSource")))
            return false;

        // Reject non-local / remote event sources (WebSocket, HTTP, StreamDeck, Timer, Twitch, YouTube, etc.)
        // Only empty, "Core", "General", "Application", "Streamerbot", "Streamer.bot", or "misc" (Streamer.bot Core/Startup/Test triggers) are local sources.
        string eventSource = GetArgString("eventSource");
        bool isMiscSource = string.Equals(eventSource, "misc", StringComparison.OrdinalIgnoreCase);
        if (!string.IsNullOrEmpty(eventSource) &&
            !isMiscSource &&
            !string.Equals(eventSource, "Core", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(eventSource, "General", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(eventSource, "Application", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(eventSource, "Streamerbot", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(eventSource, "Streamer.bot", StringComparison.OrdinalIgnoreCase))
            return false;

        string triggerName = GetArgString("triggerName");
        string triggerCategory = GetArgString("triggerCategory");
        if (!string.IsNullOrEmpty(triggerName))
        {
            return string.Equals(triggerName, "Test", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(triggerName, "Streamer.bot Started", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(triggerName, "StreamerbotStarted", StringComparison.OrdinalIgnoreCase);
        }
        if (!string.IsNullOrEmpty(triggerCategory))
        {
            return string.Equals(triggerCategory, "Core", StringComparison.OrdinalIgnoreCase) ||
                   triggerCategory.StartsWith("Core/", StringComparison.OrdinalIgnoreCase);
        }

        // Fallback for manual Run / unit-test harnesses where trigger metadata is absent and no remote args exist
        return !isMiscSource && string.IsNullOrEmpty(GetArgString("rawInput")) && string.IsNullOrEmpty(GetArgString("command"));
    }

    private bool IsCurrentUserBroadcaster()
    {
        if (IsArgTrue("isFromSharedChatGuest"))
            return false;

        string userId = GetArgString("userId");
        string userLogin = GetArgString("userName");
        string userDisplay = GetArgString("user");
        string effectiveLogin = !string.IsNullOrEmpty(userLogin) ? userLogin : userDisplay;

        string bcId = GetArgString("broadcastUserId");
        string bcLogin = GetArgString("broadcastUserName");
        string bcDisplay = GetArgString("broadcastUser");

        // 1. Primary: Strict ID comparison (platform-independent, unspoofable by display name)
        if (!string.IsNullOrEmpty(userId) && !string.IsNullOrEmpty(bcId))
            return string.Equals(userId, bcId, StringComparison.OrdinalIgnoreCase);

        // 2. Twitch API broadcaster check (ID-first, login fallback only on Twitch)
        if (IsTwitchCommandSource() && IsConnectedTwitchBroadcaster(userId, effectiveLogin, userDisplay))
            return true;

        // 3. Name-based fallback ONLY for Twitch (YouTube display names are NOT unique!)
        if (IsTwitchCommandSource())
        {
            if (!string.IsNullOrEmpty(effectiveLogin) && !string.IsNullOrEmpty(bcLogin))
                return string.Equals(effectiveLogin, bcLogin, StringComparison.OrdinalIgnoreCase);

            if (!string.IsNullOrEmpty(userDisplay) && !string.IsNullOrEmpty(bcDisplay))
                return string.Equals(userDisplay, bcDisplay, StringComparison.OrdinalIgnoreCase);
        }

        // 4. Role/flag fallback ONLY when a verified chat command context is present
        if (HasVerifiedChatCommandContext())
        {
            string role = GetArgString("role");
            if (role == "4" || string.Equals(role, "broadcaster", StringComparison.OrdinalIgnoreCase))
                return true;

            if (IsArgTrue("isBroadcaster") || IsArgTrue("isOwner") || IsArgTrue("isChannelOwner") || IsArgTrue("isTwitchBroadcaster"))
                return true;
        }

        return false;
    }

    protected virtual bool IsConnectedTwitchBroadcaster(string userId, string userLogin, string userDisplay)
    {
        try
        {
            if (!IsTwitchCommandSource())
                return false;

            var bc = CPH.TwitchGetBroadcaster();
            if (bc == null)
                return false;

            if (!string.IsNullOrEmpty(userId) && !string.IsNullOrEmpty(bc.UserId))
                return string.Equals(userId, bc.UserId, StringComparison.OrdinalIgnoreCase);

            if (!string.IsNullOrEmpty(userLogin) && !string.IsNullOrEmpty(bc.UserLogin))
                return string.Equals(userLogin, bc.UserLogin, StringComparison.OrdinalIgnoreCase);

            if (!string.IsNullOrEmpty(userDisplay) && !string.IsNullOrEmpty(bc.UserName))
                return string.Equals(userDisplay, bc.UserName, StringComparison.OrdinalIgnoreCase);
        }
        catch (Exception ex)
        {
            CPH.LogWarn(LogTag + " TwitchGetBroadcaster fallback failed: " + SanitizeLogText(ex.Message));
        }
        return false;
    }

    private bool IsCurrentUserMod()
    {
        if (IsArgTrue("isFromSharedChatGuest") || !HasVerifiedChatCommandContext())
            return false;

        if (IsArgTrue("isMod") || IsArgTrue("isModerator"))
            return true;

        string role = GetArgString("role");
        return role == "3" ||
               string.Equals(role, "moderator", StringComparison.OrdinalIgnoreCase) ||
               string.Equals(role, "mod", StringComparison.OrdinalIgnoreCase);
    }

    private bool HasBroadcasterPermission(out string userName)
    {
        userName = GetArgString("user");
        if (string.IsNullOrEmpty(userName))
            userName = GetArgString("userName");
        return IsCurrentUserBroadcaster() || IsDirectManualEditorTest();
    }

    private bool HasAdminPermission(out string userName)
    {
        userName = GetArgString("user");
        if (string.IsNullOrEmpty(userName))
            userName = GetArgString("userName");
        return IsCurrentUserBroadcaster() || IsCurrentUserMod() || IsDirectManualEditorTest();
    }

    // =========================================================================
    // SETTINGS & ARGUMENT HELPERS
    // =========================================================================
    private void SyncSettingsFromArgs(string lang)
    {
        SyncBoolSetting("multirankDebug", VarDebug);
        SyncStringSetting("multirankBotGroupName", VarBotGroupName);
        SyncStringSetting("multirankBackupFolder", VarBackupFolder);
        SyncBoolSetting("multirankSendChatResponses", VarSendChatResponses);
        SyncBoolSetting("multirankCheckForUpdates", VarCheckForUpdates);
        SyncBoolSetting("multirankUpdateNotifyChat", VarUpdateNotifyChat);

        if (NormalizeLanguage(lang) == "custom")
        {
            for (int i = 0; i < CustomMessageKeys.Length; i++)
            {
                string key = CustomMessageKeys[i];
                string val = GetArgStringRaw(key);
                if (!string.IsNullOrEmpty(val))
                    SetVar(GlobalPrefix + key, val);
            }
        }
    }

    private void SyncBoolSetting(string argName, string globalVarName)
    {
        string raw = GetArgString(argName);
        if (!string.IsNullOrEmpty(raw))
        {
            if (TryParseBool(raw, out bool parsed))
                SetVar(globalVarName, parsed ? "true" : "false");
        }
    }

    private void SyncStringSetting(string argName, string globalVarName)
    {
        string raw = GetArgString(argName);
        if (!string.IsNullOrEmpty(raw))
            SetVar(globalVarName, raw);
    }

    private bool ShouldSendChatResponses()
    {
        return IsConfigBoolTrue("multirankSendChatResponses", VarSendChatResponses, GetSettings().SendChatResponses);
    }

    private bool TryGetRawArg(string key, out object value)
    {
        // Always use Streamer.bot's action-scoped, thread-safe CPH.TryGetArg() instead of
        // the shared CPHInline.args instance field (which leaks/overwrites keys across actions).
        return CPH.TryGetArg(key, out value);
    }

    private string GetArgString(string key)
    {
        string raw = GetArgStringRaw(key);
        return raw != null ? raw.Trim() : "";
    }

    private string GetArgStringRaw(string key)
    {
        if (TryGetRawArg(key, out object val) && val != null)
            return val.ToString();
        return "";
    }

    private int GetArgInt(string key, int defaultValue)
    {
        string raw = GetArgString(key);
        if (TryParseInt(raw, out int parsed))
            return parsed;
        return defaultValue;
    }

    private bool GetArgBool(string key, bool defaultValue)
    {
        string raw = GetArgString(key);
        if (TryParseBool(raw, out bool parsed))
            return parsed;
        return defaultValue;
    }

    private bool IsArgTrue(string key)
    {
        string raw = GetArgString(key);
        return TryParseBool(raw, out bool parsed) && parsed;
    }

    private bool IsConfigBoolTrue(string argKey, string globalVarKey, bool defaultValue)
    {
        string argRaw = GetArgString(argKey);
        if (TryParseBool(argRaw, out bool argParsed))
            return argParsed;

        MultirankSettings s = GetSettings();
        if (s != null)
        {
            if (globalVarKey == VarDebug) return s.Debug;
            if (globalVarKey == VarSendChatResponses) return s.SendChatResponses;
            if (globalVarKey == VarCheckForUpdates) return s.CheckForUpdates;
            if (globalVarKey == VarUpdateNotifyChat) return s.UpdateNotifyChat;
        }

        string globalRaw = GetGlobalStringRaw(globalVarKey);
        if (TryParseBool(globalRaw, out bool globalParsed))
            return globalParsed;

        return defaultValue;
    }

    private string GetGlobalStringRaw(string varName)
    {
        try
        {
            string val = CPH.GetGlobalVar<string>(varName, true);
            return val != null ? val.Trim() : "";
        }
        catch
        {
            return "";
        }
    }

    private string GetGlobalStringPreserveSpaces(string varName)
    {
        try
        {
            string val = CPH.GetGlobalVar<string>(varName, true);
            return val != null ? val : "";
        }
        catch
        {
            return "";
        }
    }

    private void SetVar(string varName, string value)
    {
        CPH.SetGlobalVar(varName, value, true);
    }

    private static bool TryParseInt(string raw, out int value)
    {
        value = 0;
        if (string.IsNullOrWhiteSpace(raw)) return false;
        return int.TryParse(raw.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
    }

    private static bool TryParseBool(string raw, out bool value)
    {
        value = false;
        if (string.IsNullOrWhiteSpace(raw)) return false;
        string s = raw.Trim().ToLowerInvariant();
        if (s == "true" || s == "1" || s == "yes" || s == "ja" || s == "on")
        {
            value = true;
            return true;
        }
        if (s == "false" || s == "0" || s == "no" || s == "nein" || s == "off")
        {
            value = false;
            return true;
        }
        return false;
    }

    private static bool TryParseIsoUtc(string raw, out DateTime utc)
    {
        utc = DateTime.MinValue;
        if (string.IsNullOrWhiteSpace(raw)) return false;
        return DateTime.TryParse(
            raw.Trim(),
            CultureInfo.InvariantCulture,
            DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal,
            out utc);
    }

    // =========================================================================
    // PROTECTED VIRTUAL HOOKS (for deterministic C# unit tests)
    // =========================================================================
    protected virtual DateTime GetUtcNow() { return DateTime.UtcNow; }

    protected virtual string FetchLatestReleaseJson(string apiUrl, int timeoutMs)
    {
        return HttpGetBounded(apiUrl, "api.github.com", "application/vnd.github+json", timeoutMs, MaxReleaseJsonBytes);
    }

    protected virtual string DownloadImportString(string rawUrl, int timeoutMs)
    {
        return HttpGetBounded(rawUrl, "raw.githubusercontent.com", "text/plain", timeoutMs, MaxImportDownloadBytes);
    }

    protected virtual string GetPluginRootDirectory()
    {
        return Path.Combine(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, PluginsRootFolderName), GitHubRepoName);
    }

    protected virtual string GetUpdateOutputDirectory()
    {
        return Path.Combine(GetPluginRootDirectory(), PluginUpdatesFolderName);
    }

    protected virtual string GetUpdateVersionDirectory(string folderName)
    {
        return Path.Combine(GetUpdateOutputDirectory(), folderName);
    }

    protected virtual string GetDataDirectory()
    {
        return Path.Combine(GetPluginRootDirectory(), PluginDataFolderName);
    }

    protected virtual string GetDefaultBackupDirectory()
    {
        return Path.Combine(GetDataDirectory(), DefaultBackupFolderName);
    }

    private void EnsurePluginDirectoryAndReadmeLink()
    {
        try
        {
            string pluginRoot = Path.GetFullPath(GetPluginRootDirectory());
            Directory.CreateDirectory(pluginRoot);

            string lnkPath = Path.Combine(pluginRoot, PluginReadmeLinkFileName);
            if (File.Exists(lnkPath))
                return;

            if (TryCreatePluginReadmeShortcut(pluginRoot, GitHubRepoUrl))
                return;

            string urlFallbackPath = Path.Combine(pluginRoot, PluginReadmeUrlFallbackFileName);
            if (!File.Exists(urlFallbackPath))
            {
                string content = "[InternetShortcut]\r\nURL=" + GitHubRepoUrl + "\r\n";
                File.WriteAllText(urlFallbackPath, content, new UTF8Encoding(false));
            }
        }
        catch (Exception ex)
        {
            CPH.LogWarn(LogTag + " Could not create plugin readme link: " + SanitizeLogText(ex.Message));
        }
    }

    protected virtual bool TryCreatePluginReadmeShortcut(string pluginRoot, string repoUrl)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(pluginRoot) || string.IsNullOrWhiteSpace(repoUrl))
                return false;
            if (!repoUrl.StartsWith("https://github.com/", StringComparison.OrdinalIgnoreCase))
                return false;

            string lnkPath = Path.Combine(pluginRoot, PluginReadmeLinkFileName);
            string windowsDir = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
            if (string.IsNullOrEmpty(windowsDir))
                return false;

            // Use WScript.Shell via COM reflection (no powershell.exe process spawn / no AV/EDR false positives)
            Type shellType = Type.GetTypeFromProgID("WScript.Shell");
            if (shellType == null)
                return false;

            object shell = Activator.CreateInstance(shellType);
            if (shell == null)
                return false;

            object shortcut = shellType.InvokeMember("CreateShortcut", System.Reflection.BindingFlags.InvokeMethod, null, shell, new object[] { lnkPath });
            if (shortcut == null)
                return false;

            Type scType = shortcut.GetType();
            scType.InvokeMember("TargetPath", System.Reflection.BindingFlags.SetProperty, null, shortcut, new object[] { Path.Combine(windowsDir, "explorer.exe") });
            scType.InvokeMember("Arguments", System.Reflection.BindingFlags.SetProperty, null, shortcut, new object[] { repoUrl });
            scType.InvokeMember("Description", System.Reflection.BindingFlags.SetProperty, null, shortcut, new object[] { repoUrl });
            scType.InvokeMember("Save", System.Reflection.BindingFlags.InvokeMethod, null, shortcut, null);

            return File.Exists(lnkPath);
        }
        catch
        {
            return false;
        }
    }

    private const string DpapiSecretPrefix = "dpapi:";

    private static bool ResolveProtectedDataTypes(out Type pdType, out Type scopeType)
    {
        pdType = Type.GetType("System.Security.Cryptography.ProtectedData, System.Security, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", false)
            ?? Type.GetType("System.Security.Cryptography.ProtectedData, System.Security.Cryptography.ProtectedData", false)
            ?? Type.GetType("System.Security.Cryptography.ProtectedData, System.Security", false);
        scopeType = Type.GetType("System.Security.Cryptography.DataProtectionScope, System.Security, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", false)
            ?? Type.GetType("System.Security.Cryptography.DataProtectionScope, System.Security.Cryptography.ProtectedData", false)
            ?? Type.GetType("System.Security.Cryptography.DataProtectionScope, System.Security", false);
        if (pdType == null || scopeType == null)
        {
            try
            {
                System.Reflection.Assembly asm = System.Reflection.Assembly.Load("System.Security, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a");
                if (asm != null)
                {
                    pdType = asm.GetType("System.Security.Cryptography.ProtectedData", false);
                    scopeType = asm.GetType("System.Security.Cryptography.DataProtectionScope", false);
                }
            }
            catch { }
        }
        return pdType != null && scopeType != null;
    }

    private static bool TryProtectSecretDpapi(string plainText, out string protectedText)
    {
        protectedText = null;
        try
        {
            if (!ResolveProtectedDataTypes(out Type pdType, out Type scopeType))
                return false;

            object currentUserScope = Enum.Parse(scopeType, "CurrentUser");
            var method = pdType.GetMethod("Protect", new Type[] { typeof(byte[]), typeof(byte[]), scopeType });
            if (method == null)
                return false;

            byte[] plainBytes = new UTF8Encoding(false).GetBytes(plainText);
            byte[] cipherBytes = (byte[])method.Invoke(null, new object[] { plainBytes, null, currentUserScope });
            if (cipherBytes == null || cipherBytes.Length == 0)
                return false;

            protectedText = DpapiSecretPrefix + Convert.ToBase64String(cipherBytes);
            return true;
        }
        catch
        {
            return false;
        }
    }

    private static bool TryUnprotectSecretDpapi(string storedText, out string plainText)
    {
        plainText = null;
        try
        {
            if (string.IsNullOrEmpty(storedText) || !storedText.StartsWith(DpapiSecretPrefix, StringComparison.Ordinal))
                return false;

            if (!ResolveProtectedDataTypes(out Type pdType, out Type scopeType))
                return false;

            object currentUserScope = Enum.Parse(scopeType, "CurrentUser");
            var method = pdType.GetMethod("Unprotect", new Type[] { typeof(byte[]), typeof(byte[]), scopeType });
            if (method == null)
                return false;

            byte[] cipherBytes = Convert.FromBase64String(storedText.Substring(DpapiSecretPrefix.Length).Trim());
            byte[] plainBytes = (byte[])method.Invoke(null, new object[] { cipherBytes, null, currentUserScope });
            if (plainBytes == null)
                return false;

            plainText = new UTF8Encoding(false).GetString(plainBytes);
            return true;
        }
        catch
        {
            return false;
        }
    }

    protected string ReadSecretFile(string fileName)
    {
        try
        {
            string safeName = Path.GetFileName(fileName ?? "");
            if (string.IsNullOrEmpty(safeName)) return "";
            string dataDir = GetDataDirectory();
            if (string.IsNullOrEmpty(dataDir)) return "";
            string path = Path.Combine(dataDir, safeName);
            if (!File.Exists(path)) return "";
            string raw = StripControlChars(File.ReadAllText(path, Encoding.UTF8)).Trim();
            if (raw.StartsWith(DpapiSecretPrefix, StringComparison.Ordinal))
            {
                return TryUnprotectSecretDpapi(raw, out string decrypted)
                    ? StripControlChars(decrypted).Trim()
                    : "";
            }
            if (!string.IsNullOrEmpty(raw))
            {
                try { SaveSecretFile(safeName, raw); } catch { }
            }
            return raw;
        }
        catch
        {
            return "";
        }
    }

    protected bool SaveSecretFile(string fileName, string secretValue)
    {
        try
        {
            string safeName = Path.GetFileName(fileName ?? "");
            if (string.IsNullOrEmpty(safeName)) return false;
            string dataDir = GetDataDirectory();
            if (string.IsNullOrEmpty(dataDir)) return false;
            Directory.CreateDirectory(dataDir);
            string path = Path.Combine(dataDir, safeName);
            string cleaned = StripControlChars(secretValue ?? "").Trim();
            if (string.IsNullOrEmpty(cleaned))
            {
                if (File.Exists(path)) File.Delete(path);
                return true;
            }
            if (!TryProtectSecretDpapi(cleaned, out string toWrite) || string.IsNullOrEmpty(toWrite) || !toWrite.StartsWith(DpapiSecretPrefix, StringComparison.Ordinal))
            {
                CPH.LogWarn($"{LogTag} DPAPI nicht verfügbar - Secret wurde NICHT gespeichert (kein Klartext-Fallback).");
                return false;
            }
            string tmpPath = path + ".tmp";
            File.WriteAllText(tmpPath, toWrite, new UTF8Encoding(false));
            if (File.Exists(path))
                File.Replace(tmpPath, path, null);
            else
                File.Move(tmpPath, path);
            return true;
        }
        catch (Exception ex)
        {
            CPH.LogWarn(LogTag + " Failed to save secret file: " + SanitizeLogText(ex.Message));
            return false;
        }
    }

    protected virtual string GetOptionalGitHubToken()
    {
        string fileToken = ReadSecretFile(GitHubTokenFileName);
        if (!string.IsNullOrEmpty(fileToken)) return fileToken;

        try
        {
            string envToken = Environment.GetEnvironmentVariable(GitHubTokenEnvVar);
            string cleaned = StripControlChars(envToken).Trim();
            if (!string.IsNullOrEmpty(cleaned)) return cleaned;
        }
        catch { }

        return "";
    }

    protected virtual bool TryCopyToClipboard(string text)
    {
        if (string.IsNullOrEmpty(text)) return false;
        try
        {
            string systemDir = Environment.GetFolderPath(Environment.SpecialFolder.System);
            string clipPath = !string.IsNullOrEmpty(systemDir) ? Path.Combine(systemDir, "clip.exe") : "clip.exe";
            if (!File.Exists(clipPath)) return false;

            var startInfo = new ProcessStartInfo
            {
                FileName = clipPath,
                UseShellExecute = false,
                RedirectStandardInput = true,
                CreateNoWindow = true
            };
            using (var process = Process.Start(startInfo))
            {
                if (process == null) return false;
                using (StreamWriter writer = process.StandardInput) { writer.Write(text); }
                if (!process.WaitForExit(3000))
                {
                    try { process.Kill(); } catch { }
                    return false;
                }
                return process.ExitCode == 0;
            }
        }
        catch (Exception ex)
        {
            CPH.LogWarn(LogTag + " Clipboard copy failed: " + SanitizeLogText(ex.Message));
            return false;
        }
    }

    // =========================================================================
    // SECURITY, HTTP & SANITIZATION HELPERS
    // =========================================================================
    private string HttpGetBounded(string url, string expectedHost, string acceptHeader, int timeoutMs, int maxBytes)
    {
        try
        {
            if (!Uri.TryCreate(url, UriKind.Absolute, out Uri parsedUri) ||
                !string.Equals(parsedUri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase) ||
                !string.Equals(parsedUri.Host, expectedHost, StringComparison.OrdinalIgnoreCase))
            {
                CPH.LogError(LogTag + " Blocked unexpected URL/host: '" + SanitizeLogText(url) + "'");
                return null;
            }

            try { ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12; } catch { }

            var request = (HttpWebRequest)WebRequest.Create(parsedUri);
            request.Method = "GET";
            if (!string.IsNullOrEmpty(acceptHeader)) request.Accept = acceptHeader;
            request.UserAgent = "Streamer.bot-" + GitHubRepoName + "/" + ScriptVersion;
            request.Timeout = timeoutMs;
            request.ReadWriteTimeout = timeoutMs;

            if (string.Equals(parsedUri.Host, "api.github.com", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(parsedUri.Host, "raw.githubusercontent.com", StringComparison.OrdinalIgnoreCase))
            {
                string token = GetOptionalGitHubToken();
                if (!string.IsNullOrEmpty(token))
                    request.Headers["Authorization"] = "Bearer " + token;
            }

            using (var response = (HttpWebResponse)request.GetResponse())
            {
                Uri finalUri = response.ResponseUri;
                if (finalUri == null ||
                    !string.Equals(finalUri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase) ||
                    (!string.Equals(finalUri.Host, expectedHost, StringComparison.OrdinalIgnoreCase) &&
                     !finalUri.Host.EndsWith(".githubusercontent.com", StringComparison.OrdinalIgnoreCase)))
                {
                    CPH.LogError(LogTag + " Blocked unexpected HTTP redirect target.");
                    return null;
                }

                using (var responseStream = response.GetResponseStream())
                {
                    return responseStream == null ? "" : ReadStreamBoundedUtf8(responseStream, maxBytes);
                }
            }
        }
        catch (Exception ex)
        {
            CPH.LogWarn(LogTag + " HTTP GET failed for '" + expectedHost + "': " + SanitizeLogText(ex.Message));
            LogGitHubTokenHint(ex);
            return null;
        }
    }

    private void LogGitHubTokenHint(Exception ex)
    {
        try
        {
            var webEx = ex as WebException;
            var httpResp = webEx != null ? webEx.Response as HttpWebResponse : null;
            if (httpResp == null) return;

            int code = (int)httpResp.StatusCode;
            if (code != 404 && code != 401 && code != 403) return;

            string tokenPath = Path.Combine(GetDataDirectory(), GitHubTokenFileName);
            if (string.IsNullOrEmpty(GetOptionalGitHubToken()))
            {
                CPH.LogWarn(LogTag + " HINT: HTTP " + code + " from GitHub. If the repository '" + GitHubRepoOwner + "/" + GitHubRepoName + "' is PRIVATE, a GitHub token is required. " +
                    "Create the file '" + SanitizeLogText(tokenPath) + "' (1 line: Fine-Grained PAT with 'Contents: Read-only' for this repo) " +
                    "or set the environment variable '" + GitHubTokenEnvVar + "' and restart Streamer.bot.");
            }
            else
            {
                CPH.LogWarn(LogTag + " HINT: HTTP " + code + " from GitHub although a token was found. Check that the token is valid, not expired, and has 'Contents: Read-only' access to '" + GitHubRepoOwner + "/" + GitHubRepoName + "'.");
            }
        }
        catch { }
    }

    private string ReadStreamBoundedUtf8(Stream stream, int maxBytes)
    {
        using (var ms = new MemoryStream())
        {
            byte[] buffer = new byte[8192];
            int totalRead = 0;
            int read;
            while ((read = stream.Read(buffer, 0, buffer.Length)) > 0)
            {
                totalRead += read;
                if (totalRead > maxBytes)
                    throw new InvalidOperationException("HTTP response exceeded maximum allowed size.");
                ms.Write(buffer, 0, read);
            }
            return Encoding.UTF8.GetString(ms.ToArray());
        }
    }

    private bool VerifyPayloadSha256(string payloadText, string expectedFileName, string sha256SumsContent, out string error)
    {
        error = null;
        if (string.IsNullOrWhiteSpace(sha256SumsContent))
        {
            error = "SHA256SUMS fehlt oder konnte nicht geladen werden.";
            return false;
        }

        string expectedHash = null;
        string[] lines = sha256SumsContent.Split(new char[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i].Trim();
            if (line.Length == 0 || line.StartsWith("#", StringComparison.Ordinal))
                continue;

            int sep = line.IndexOfAny(new char[] { ' ', '\t' });
            if (sep <= 0)
                continue;

            string hashPart = line.Substring(0, sep).Trim().ToLowerInvariant();
            string namePart = line.Substring(sep).Trim().TrimStart('*');
            if (string.Equals(Path.GetFileName(namePart), expectedFileName, StringComparison.OrdinalIgnoreCase) &&
                hashPart.Length == 64)
            {
                expectedHash = hashPart;
                break;
            }
        }

        if (string.IsNullOrEmpty(expectedHash))
        {
            error = "Kein SHA-256-Eintrag für '" + expectedFileName + "' in SHA256SUMS gefunden.";
            return false;
        }

        using (var sha = SHA256.Create())
        {
            Func<string, string> computeHex = delegate (string txt)
            {
                byte[] h = sha.ComputeHash(new UTF8Encoding(false).GetBytes(txt ?? ""));
                var hex = new StringBuilder(64);
                for (int i = 0; i < h.Length; i++)
                    hex.Append(h[i].ToString("x2", CultureInfo.InvariantCulture));
                return hex.ToString();
            };
            string rawPayload = payloadText ?? "";
            string actualHash = computeHex(rawPayload);
            bool matched = string.Equals(actualHash, expectedHash, StringComparison.OrdinalIgnoreCase);
            if (!matched && !rawPayload.EndsWith("\n", StringComparison.Ordinal))
                matched = string.Equals(computeHex(rawPayload + "\n"), expectedHash, StringComparison.OrdinalIgnoreCase);
            if (!matched)
            {
                string trimmedPayload = rawPayload.Trim();
                if (trimmedPayload.Length != rawPayload.Length)
                    matched = string.Equals(computeHex(trimmedPayload), expectedHash, StringComparison.OrdinalIgnoreCase);
            }

            if (!matched)
            {
                error = "Hash-Abweichung für '" + expectedFileName + "' (erwartet: " + expectedHash.Substring(0, 12) + "..., erhalten: " + actualHash.Substring(0, 12) + "...).";
                return false;
            }
        }
        return true;
    }

    private bool ValidateStreamerBotImportPayload(string importContent, out string error)
    {
        error = null;
        if (string.IsNullOrEmpty(importContent) || !importContent.StartsWith("U0JBRR", StringComparison.Ordinal))
        {
            error = "Missing Streamer.bot SBAE header.";
            return false;
        }
        if (importContent.Length > MaxImportDownloadBytes)
        {
            error = "Import string exceeds maximum allowed length.";
            return false;
        }
        try
        {
            byte[] rawBytes = Convert.FromBase64String(importContent);
            if (rawBytes.Length < 14 ||
                rawBytes[0] != (byte)'S' || rawBytes[1] != (byte)'B' ||
                rawBytes[2] != (byte)'A' || rawBytes[3] != (byte)'E' ||
                rawBytes[4] != 0x1F || rawBytes[5] != 0x8B)
            {
                error = "Invalid SBAE/GZip binary header.";
                return false;
            }
            string jsonText;
            using (var inputMs = new MemoryStream(rawBytes, 4, rawBytes.Length - 4))
            using (var gzip = new GZipStream(inputMs, CompressionMode.Decompress))
            {
                jsonText = ReadStreamBoundedUtf8(gzip, MaxImportDecompressedBytes);
            }
            JObject parsed = JObject.Parse(jsonText);
            if (parsed["version"] == null || parsed["meta"] == null || parsed["data"] == null)
            {
                error = "Decompressed JSON missing required 'version', 'meta', or 'data' fields.";
                return false;
            }
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    private string ValidateReleaseUrl(string rawUrl)
    {
        if (!string.IsNullOrEmpty(rawUrl) &&
            rawUrl.StartsWith(GitHubReleaseUrlPrefix, StringComparison.OrdinalIgnoreCase) &&
            Uri.TryCreate(rawUrl, UriKind.Absolute, out Uri uri) &&
            string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
        {
            return rawUrl;
        }
        return GitHubReleasesFallbackUrl;
    }

    private bool IsSafeTagName(string tagName)
    {
        return !string.IsNullOrEmpty(tagName) && tagName.Length <= 32 && StrictTagNameRegex.IsMatch(tagName);
    }

    private bool IsSafeCleanVersion(string cleanVersion)
    {
        return !string.IsNullOrEmpty(cleanVersion) && cleanVersion.Length <= 24 && StrictCleanVersionRegex.IsMatch(cleanVersion);
    }

    private bool IsManualUpdateRateLimited()
    {
        string raw = GetGlobalStringRaw(VarLastManualUpdateIso);
        if (TryParseIsoUtc(raw, out DateTime lastUtc))
        {
            double delta = (GetUtcNow() - lastUtc).TotalSeconds;
            return delta >= 0 && delta < ManualUpdateCooldownSeconds;
        }
        return false;
    }

    private string NormalizeVersionString(string raw)
    {
        if (string.IsNullOrEmpty(raw)) return "";
        string s = raw.Trim();
        if (s.StartsWith("v", StringComparison.OrdinalIgnoreCase)) s = s.Substring(1);
        int idx = s.IndexOfAny(new char[] { '-', '+' });
        if (idx >= 0) s = s.Substring(0, idx);
        return s.Trim();
    }

    private bool IsNewerVersion(string currentRaw, string latestRaw)
    {
        return Version.TryParse(NormalizeVersionString(currentRaw), out Version cur) &&
               Version.TryParse(NormalizeVersionString(latestRaw), out Version lat) &&
               lat > cur;
    }

    private string FormatChatSafePath(string fullPath, bool isDirectory)
    {
        if (string.IsNullOrWhiteSpace(fullPath)) return isDirectory ? ".\\" : "";
        try
        {
            string normalizedTarget = Path.GetFullPath(fullPath).TrimEnd('\\', '/');
            string baseDirRaw = AppDomain.CurrentDomain.BaseDirectory;
            if (!string.IsNullOrWhiteSpace(baseDirRaw))
            {
                string baseDir = Path.GetFullPath(baseDirRaw).TrimEnd('\\', '/');
                string basePrefix = baseDir + Path.DirectorySeparatorChar;
                if (normalizedTarget.StartsWith(basePrefix, StringComparison.OrdinalIgnoreCase))
                {
                    string rel = normalizedTarget.Substring(basePrefix.Length).Replace('/', '\\').Trim('\\');
                    string baseFolderName = Path.GetFileName(baseDir);
                    string combined = !string.IsNullOrEmpty(baseFolderName) ? ".\\" + baseFolderName + "\\" + rel : ".\\" + rel;
                    return isDirectory ? combined + "\\" : combined;
                }
            }
            if (isDirectory)
            {
                string leaf = Path.GetFileName(normalizedTarget);
                return !string.IsNullOrEmpty(leaf) ? ".\\" + leaf + "\\" : ".\\";
            }
            string fileName = Path.GetFileName(normalizedTarget);
            string parentDir = Path.GetDirectoryName(normalizedTarget);
            string parentName = !string.IsNullOrEmpty(parentDir) ? Path.GetFileName(parentDir.TrimEnd('\\', '/')) : "";
            return !string.IsNullOrEmpty(parentName) && !string.IsNullOrEmpty(fileName)
                ? ".\\" + parentName + "\\" + fileName
                : (!string.IsNullOrEmpty(fileName) ? ".\\" + fileName : ".\\");
        }
        catch
        {
            return isDirectory ? ".\\" + PluginsRootFolderName + "\\" + GitHubRepoName + "\\" : "update.sb";
        }
    }

    private void SafeSendMessage(string message)
    {
        if (string.IsNullOrEmpty(message)) return;
        string sanitized = StripControlChars(message).Trim();
        if (string.IsNullOrEmpty(sanitized)) return;
        if (sanitized.StartsWith("/", StringComparison.Ordinal) || sanitized.StartsWith(".", StringComparison.Ordinal))
            sanitized = LogTag + " " + sanitized;
        if (sanitized.Length > MaxChatMessageLength)
            sanitized = sanitized.Substring(0, MaxChatMessageLength);
        try { CPH.SendMessage(sanitized, true); }
        catch (Exception ex) { CPH.LogWarn(LogTag + " SendMessage failed: " + SanitizeLogText(ex.Message)); }
    }

    private static string StripControlChars(string input)
    {
        if (string.IsNullOrEmpty(input)) return "";
        StringBuilder sb = new StringBuilder(input.Length);
        for (int i = 0; i < input.Length; i++)
        {
            char c = input[i];
            if (c >= 32 && c != 127)
                sb.Append(c);
            else if (c == '\r' || c == '\n' || c == '\t')
                sb.Append(' ');
        }
        return sb.ToString();
    }

    private static string SanitizeLogText(string input)
    {
        string cleaned = StripControlChars(input);
        return cleaned.Length > 400 ? cleaned.Substring(0, 400) + "..." : cleaned;
    }

    private static string SanitizeUserName(string userName)
    {
        string cleaned = StripControlChars(userName).Trim();
        return string.IsNullOrEmpty(cleaned) ? "User" : cleaned;
    }

    // =========================================================================
    // MULTILINGUAL SYSTEM (8 Built-in Languages + custom + OS Auto-Detection + GUI i18n)
    // =========================================================================
    protected virtual string GetOsCultureName()
    {
        try
        {
            var ui = CultureInfo.CurrentUICulture;
            if (ui != null && !string.IsNullOrEmpty(ui.Name)) return ui.Name;
            var inst = CultureInfo.InstalledUICulture;
            if (inst != null && !string.IsNullOrEmpty(inst.Name)) return inst.Name;
        }
        catch { }
        return "en";
    }

    protected string DetectSystemLanguage()
    {
        string raw = (GetOsCultureName() ?? "").Trim().ToLowerInvariant().Replace("_", "-");
        if (string.IsNullOrEmpty(raw)) return "en";
        if (raw == "de" || raw.StartsWith("de-")) return "de";
        if (raw == "en" || raw.StartsWith("en-")) return "en";
        if (raw == "es" || raw.StartsWith("es-")) return "es";
        if (raw == "fr" || raw.StartsWith("fr-")) return "fr";
        if (raw == "pt" || raw.StartsWith("pt-")) return "pt-br";
        if (raw == "tr" || raw.StartsWith("tr-")) return "tr";
        if (raw == "nl" || raw.StartsWith("nl-")) return "nl";
        if (raw == "pl" || raw.StartsWith("pl-")) return "pl";
        return "en";
    }

    protected string ResolveGuiLanguage(string lang)
    {
        string normalized = NormalizeLanguage(lang);
        return normalized == "custom" ? "en" : normalized;
    }

    private static int GetGuiLangIndex(string lang)
    {
        if (string.IsNullOrEmpty(lang)) return 1;
        switch (lang.Trim().ToLowerInvariant())
        {
            case "de": return 0;
            case "en": return 1;
            case "es": return 2;
            case "fr": return 3;
            case "pt-br": return 4;
            case "tr": return 5;
            case "nl": return 6;
            case "pl": return 7;
            default: return 1;
        }
    }

    // [0]=de, [1]=en, [2]=es, [3]=fr, [4]=pt-br, [5]=tr, [6]=nl, [7]=pl
    private static readonly Dictionary<string, string[]> GuiTexts = new Dictionary<string, string[]>(StringComparer.Ordinal)
    {
        ["hdr_title"] = new[] { "🏆 Multirank Settings", "🏆 Multirank Settings", "🏆 Ajustes de Multirank", "🏆 Paramètres Multirank", "🏆 Configurações Multirank", "🏆 Multirank Ayarları", "🏆 Multirank Instellingen", "🏆 Ustawienia Multirank" },
        ["hdr_chan_dev"] = new[] { "CHANNEL: DEV", "CHANNEL: DEV", "CANAL: DEV", "CANAL : DEV", "CANAL: DEV", "KANAL: DEV", "KANAAL: DEV", "KANAŁ: DEV" },
        ["hdr_chan_stable"] = new[] { "CHANNEL: STABLE", "CHANNEL: STABLE", "CANAL: STABLE", "CANAL : STABLE", "CANAL: STABLE", "KANAL: STABLE", "KANAAL: STABLE", "KANAŁ: STABLE" },
        ["nav_0"] = new[] { "1. Allgemein", "1. General", "1. General", "1. Général", "1. Geral", "1. Genel", "1. Algemeen", "1. Ogólne" },
        ["nav_1"] = new[] { "2. Rangsysteme", "2. Rank Systems", "2. Sistemas de Rango", "2. Systèmes de Rang", "2. Sistemas de Rank", "2. Rütbe Sistemleri", "2. Rangsystemen", "2. Systemy Rang" },
        ["nav_2"] = new[] { "3. Sprache & Texte", "3. Language & Texts", "3. Idioma y Textos", "3. Langue & Textes", "3. Idioma e Textos", "3. Dil ve Metinler", "3. Taal & Teksten", "3. Język i Teksty" },
        ["nav_3"] = new[] { "4. Update & Kanal", "4. Update & Channel", "4. Actualización y Canal", "4. Mise à jour & Canal", "4. Atualização e Canal", "4. Güncelleme ve Kanal", "4. Update & Kanaal", "4. Aktualizacja i Kanał" },
        ["nav_4"] = new[] { "5. System & Status", "5. System & Status", "5. Sistema y Estado", "5. Système & Statut", "5. Sistema e Status", "5. Sistem ve Durum", "5. Systeem & Status", "5. System i Status" },
        ["nav_5"] = new[] { "6. Changelog", "6. Changelog", "6. Historial", "6. Changelog", "6. Changelog", "6. Değişiklikler", "6. Changelog", "6. Zmiany" },
        ["btn_defaults"] = new[] { "↺ Standardwerte", "↺ Defaults", "↺ Predeterminados", "↺ Par défaut", "↺ Padrões", "↺ Varsayılanlar", "↺ Standaard", "↺ Domyślne" },
        ["btn_close"] = new[] { "Schließen", "Close", "Cerrar", "Fermer", "Fechar", "Kapat", "Sluiten", "Zamknij" },
        ["btn_save"] = new[] { "💾 Speichern", "💾 Save", "💾 Guardar", "💾 Enregistrer", "💾 Salvar", "💾 Kaydet", "💾 Opslaan", "💾 Zapisz" },
        ["status_ready"] = new[] { "Bereit.", "Ready.", "Listo.", "Prêt.", "Pronto.", "Hazır.", "Gereed.", "Gotowe." },
        ["status_saved"] = new[] { "✅ Gespeichert in {0}", "✅ Saved to {0}", "✅ Guardado en {0}", "✅ Enregistré dans {0}", "✅ Salvo em {0}", "✅ Kaydedildi: {0}", "✅ Opgeslagen in {0}", "✅ Zapisano w {0}" },
        ["status_defaults_saved"] = new[] { "↺ Standardwerte wiederhergestellt & gespeichert (Backup angelegt).", "↺ Defaults restored & saved (backup created).", "↺ Predeterminados restaurados y guardados.", "↺ Valeurs par défaut restaurées et enregistrées.", "↺ Padrões restaurados e salvos (backup criado).", "↺ Varsayılanlar geri yüklendi ve kaydedildi.", "↺ Standaardwaarden hersteld en opgeslagen.", "↺ Przywrócono i zapisano wartości domyślne." },
        ["msg_defaults_title"] = new[] { "Standardwerte wiederherstellen", "Restore Defaults", "Restaurar predeterminados", "Rétablir les défauts", "Restaurar padrões", "Varsayılanları Geri Yükle", "Standaardwaarden herstellen", "Przywróć domyślne" },
        ["msg_defaults_confirm"] = new[] { "Alle Einstellungen auf Standardwerte zurücksetzen?\nEin Backup der aktuellen settings.json wird automatisch angelegt.", "Reset all settings to default values?\nA backup of your current settings.json will be created automatically.", "¿Restablecer todos los ajustes a los valores predeterminados?\nSe creará una copia de seguridad automática de settings.json.", "Réinitialiser tous les paramètres aux valeurs par défaut ?\nUne sauvegarde de settings.json sera créée automatiquement.", "Redefinir todas as configurações para os padrões?\nUm backup automático do settings.json será criado.", "Tüm ayarlar varsayılan değerlere sıfırlansın mı?\nMevcut settings.json otomatik olarak yedeklenecektir.", "Alle instellingen terugzetten naar standaardwaarden?\nEr wordt automatisch een back-up van settings.json gemaakt.", "Zresetować wszystkie ustawienia do domyślnych?\nAutomatycznie zostanie utworzona kopia zapasowa settings.json." },
        ["subtab_general"] = new[] { "⚙️ Allgemein", "⚙️ General", "⚙️ General", "⚙️ Général", "⚙️ Geral", "⚙️ Genel", "⚙️ Algemeen", "⚙️ Ogólne" },
        ["subtab_vars"] = new[] { "🔧 Erweitert (Variablen)", "🔧 Advanced (Variables)", "🔧 Avanzado (Variables)", "🔧 Avancé (Variables)", "🔧 Avançado (Variáveis)", "🔧 Gelişmiş (Değişkenler)", "🔧 Geavanceerd (Variabelen)", "🔧 Zaawansowane (Zmienne)" },
        ["t1_base_title"] = new[] { "⚙️ MULTIRANK GRUNDEINSTELLUNGEN", "⚙️ MULTIRANK GENERAL SETTINGS", "⚙️ AJUSTES GENERALES DE MULTIRANK", "⚙️ PARAMÈTRES GÉNÉRAUX MULTIRANK", "⚙️ CONFIGURAÇÕES GERAIS MULTIRANK", "⚙️ MULTIRANK GENEL AYARLAR", "⚙️ MULTIRANK ALGEMENE INSTELLINGEN", "⚙️ OGÓLNE USTAWIENIA MULTIRANK" },
        ["t1_chk_chat"] = new[] { "Chat-Antworten aktivieren (multirankSendChatResponses)", "Enable chat responses (multirankSendChatResponses)", "Activar respuestas en el chat (multirankSendChatResponses)", "Activer les réponses dans le chat (multirankSendChatResponses)", "Ativar respostas no chat (multirankSendChatResponses)", "Sohbet yanıtlarını etkinleştir (multirankSendChatResponses)", "Chatantwoorden inschakelen (multirankSendChatResponses)", "Włącz odpowiedzi na czacie (multirankSendChatResponses)" },
        ["t1_bot_lbl"] = new[] { "Bot-Gruppe zum Ignorieren (multirankBotGroupName)", "Bot group to ignore (multirankBotGroupName)", "Grupo de bots a ignorar (multirankBotGroupName)", "Groupe de bots à ignorer (multirankBotGroupName)", "Grupo de bots a ignorar (multirankBotGroupName)", "Yoksayılacak bot grubu (multirankBotGroupName)", "Botgroep om te negeren (multirankBotGroupName)", "Grupa botów do ignorowania (multirankBotGroupName)" },
        ["t1_bot_hint"] = new[] { "Streamer.bot User-Gruppe (z. B. Bots), deren Accounts keine WatchPoints erhalten und nicht im Leaderboard erscheinen.", "Streamer.bot user group (e.g. Bots) excluded from WatchPoints and leaderboards.", "Grupo de usuarios de Streamer.bot (ej. Bots) excluido de puntos y clasificaciones.", "Groupe Streamer.bot (ex. Bots) exclu des WatchPoints et classements.", "Grupo de usuários do Streamer.bot (ex. Bots) excluído de pontos e rankings.", "WatchPoints ve sıralamadan hariç tutulan Streamer.bot kullanıcı grubu (örn. Bots).", "Streamer.bot-gebruikersgroep (bijv. Bots) uitgesloten van WatchPoints en ranglijsten.", "Grupa użytkowników Streamer.bot (np. Bots) wykluczona z punktów i rankingów." },
        ["t1_bkp_lbl"] = new[] { "Benutzerdefinierter Export-/Backup-Ordner (optional)", "Custom export / backup folder (optional)", "Carpeta personalizada de exportación / respaldo (opcional)", "Dossier d'export / sauvegarde personnalisé (optionnel)", "Pasta personalizada de exportação / backup (opcional)", "Özel dışa aktarma / yedekleme klasörü (isteğe bağlı)", "Aangepaste export-/back-upmap (optioneel)", "Niestandardowy folder eksportu / kopii (opcjonalnie)" },
        ["t1_bkp_hint"] = new[] { "Leer lassen für Standard: plugins\\sbot_multirank\\data\\backups", "Leave empty for default: plugins\\sbot_multirank\\data\\backups", "Dejar vacío para predeterminado: plugins\\sbot_multirank\\data\\backups", "Laisser vide par défaut : plugins\\sbot_multirank\\data\\backups", "Deixe vazio para padrão: plugins\\sbot_multirank\\data\\backups", "Varsayılan için boş bırakın: plugins\\sbot_multirank\\data\\backups", "Leeg laten voor standaard: plugins\\sbot_multirank\\data\\backups", "Pozostaw puste dla domyślnego: plugins\\sbot_multirank\\data\\backups" },
        ["t1_info_title"] = new[] { "🏆 RANGSYSTEME & BEFEHLE", "🏆 RANK SYSTEMS & COMMANDS", "🏆 SISTEMAS DE RANGO Y COMANDOS", "🏆 SYSTÈMES DE RANG & COMMANDES", "🏆 SISTEMAS DE RANK E COMANDOS", "🏆 RÜTBE SİSTEMLERİ VE KOMUTLAR", "🏆 RANGSYSTEMEN & COMMANDO'S", "🏆 SYSTEMY RANG I KOMENDY" },
        ["t1_info_body"] = new[] { "Multirank unterstützt beliebig viele parallele Rang- & Punktesysteme (z. B. Giveaway, Zelda).\n\nMit Multi-Abfragen (!top10 / !rank) lassen sich mehrere Systeme gleichzeitig über benannte Presets (Tab 2) oder das Argument rankSystemNames abfragen.", "Multirank supports unlimited parallel rank & point systems (e.g. Giveaway, Zelda).\n\nWith multi-queries (!top10 / !rank) you can query multiple systems at once via named presets (Tab 2) or the rankSystemNames argument.", "Multirank admite sistemas de rango paralelos ilimitados (ej. Giveaway, Zelda).\n\nCon consultas múltiples (!top10 / !rank) puedes consultar varios sistemas a la vez mediante presets (Pestaña 2).", "Multirank prend en charge un nombre illimité de systèmes de rang parallèles (ex. Giveaway, Zelda).\n\nLes requêtes multiples (!top10 / !rank) interrogent plusieurs systèmes via des presets (Onglet 2).", "Multirank suporta sistemas de rank paralelos ilimitados (ex. Giveaway, Zelda).\n\nCom consultas múltiplas (!top10 / !rank) você consulta vários sistemas de uma vez via presets (Aba 2).", "Multirank sınırsız paralel rütbe ve puan sistemini destekler (örn. Giveaway, Zelda).\n\nÇoklu sorgular (!top10 / !rank) ile birden fazla sistemi tek seferde sorgulayabilirsiniz (Sekme 2).", "Multirank ondersteunt onbeperkte parallelle rang- en puntensystemen (bijv. Giveaway, Zelda).\n\nMet multi-queries (!top10 / !rank) vraag je meerdere systemen tegelijk op via presets (Tab 2).", "Multirank obsługuje nieograniczoną liczbę równoległych systemów rang (np. Giveaway, Zelda).\n\nZapytania wielokrotne (!top10 / !rank) pozwalają odpytywać wiele systemów naraz przez presety (Zakładka 2)." },
        ["t1_upd_hint"] = new[] { "Broadcaster-Update-Befehle:\n• !multirankUpdate — Prüft auf neue Version\n• !multirankGetUpdate [full] [stable|dev] — Lädt update.sb / import.sb herunter", "Broadcaster update commands:\n• !multirankUpdate — Checks for a new version\n• !multirankGetUpdate [full] [stable|dev] — Downloads update.sb / import.sb", "Comandos de actualización (Broadcaster):\n• !multirankUpdate — Comprueba nueva versión\n• !multirankGetUpdate [full] [stable|dev] — Descarga update.sb / import.sb", "Commandes de mise à jour (Broadcaster) :\n• !multirankUpdate — Vérifie les mises à jour\n• !multirankGetUpdate [full] [stable|dev] — Télécharge update.sb / import.sb", "Comandos de atualização (Broadcaster):\n• !multirankUpdate — Verifica nova versão\n• !multirankGetUpdate [full] [stable|dev] — Baixa update.sb / import.sb", "Yayıncı güncelleme komutları:\n• !multirankUpdate — Yeni sürümü kontrol eder\n• !multirankGetUpdate [full] [stable|dev] — update.sb / import.sb indirir", "Broadcaster-updatecommando's:\n• !multirankUpdate — Controleert op nieuwe versie\n• !multirankGetUpdate [full] [stable|dev] — Downloadt update.sb / import.sb", "Komendy aktualizacji (Broadcaster):\n• !multirankUpdate — Sprawdza nową wersję\n• !multirankGetUpdate [full] [stable|dev] — Pobiera update.sb / import.sb" },
        ["t2_sub_ranks"] = new[] { "🏆 Rangsysteme", "🏆 Rank Systems", "🏆 Sistemas de Rango", "🏆 Systèmes de Rang", "🏆 Sistemas de Rank", "🏆 Rütbe Sistemleri", "🏆 Rangsystemen", "🏆 Systemy Rang" },
        ["t2_sub_multi"] = new[] { "📋 Multi-Abfragen (!top10 / !rank)", "📋 Multi-Queries (!top10 / !rank)", "📋 Consultas Múltiples (!top10 / !rank)", "📋 Multi-Requêtes (!top10 / !rank)", "📋 Multi-Consultas (!top10 / !rank)", "📋 Çoklu Sorgular (!top10 / !rank)", "📋 Multi-Queries (!top10 / !rank)", "📋 Zapytania Wielokrotne (!top10 / !rank)" },
        ["t2_detected_title"] = new[] { "🏆 ERKANNTE RANGSYSTEME", "🏆 DETECTED RANK SYSTEMS", "🏆 SISTEMAS DETECTADOS", "🏆 SYSTÈMES DÉTECTÉS", "🏆 SISTEMAS DETECTADOS", "🏆 ALGILANAN SİSTEMLER", "🏆 GEDETECTEERDE SYSTEMEN", "🏆 WYKRYTE SYSTEMY" },
        ["t2_btn_new"] = new[] { "➕ Neu", "➕ New", "➕ Nuevo", "➕ Nouveau", "➕ Novo", "➕ Yeni", "➕ Nieuw", "➕ Nowy" },
        ["t2_btn_scan"] = new[] { "🔄 Scannen", "🔄 Scan", "🔄 Escanear", "🔄 Scanner", "🔄 Escanear", "🔄 Tara", "🔄 Scannen", "🔄 Skanuj" },
        ["t2_discover_title"] = new[] { "🔍 SYSTEM SUCHEN / AUFNEHMEN", "🔍 DISCOVER / ADD SYSTEM", "🔍 BUSCAR / AÑADIR SISTEMA", "🔍 CHERCHER / AJOUTER SYSTÈME", "🔍 BUSCAR / ADICIONAR SISTEMA", "🔍 SİSTEM ARA / EKLE", "🔍 SYSTEEM ZOEKEN / TOEVOEGEN", "🔍 ZNAJDŹ / DODAJ SYSTEM" },
        ["t2_discover_hint"] = new[] { "Prüft, ob ein System bereits in Streamer.bot existiert, und nimmt es in die Liste auf.", "Checks whether a system already exists in Streamer.bot and adds it to the list.", "Comprueba si un sistema existe en Streamer.bot y lo añade a la lista.", "Vérifie si un système existe déjà dans Streamer.bot et l'ajoute à la liste.", "Verifica se um sistema já existe no Streamer.bot e o adiciona à lista.", "Bir sistemin Streamer.bot'ta zaten var olup olmadığını kontrol eder ve listeye ekler.", "Controleert of een systeem al in Streamer.bot bestaat en voegt het toe.", "Sprawdza, czy system istnieje już w Streamer.bot i dodaje go do listy." },
        ["t2_btn_check"] = new[] { "Prüfen", "Check", "Comprobar", "Vérifier", "Verificar", "Kontrol Et", "Controleren", "Sprawdź" },
        ["t2_edit_title"] = new[] { "✨ RANGSYSTEM BEARBEITEN / NEU ERSTELLEN", "✨ EDIT / CREATE RANK SYSTEM", "✨ EDITAR / CREAR SISTEMA DE RANGO", "✨ MODIFIER / CRÉER UN SYSTÈME", "✨ EDITAR / CRIAR SISTEMA DE RANK", "✨ RÜTBE SİSTEMİNİ DÜZENLE / OLUŞTUR", "✨ RANGSYSTEEM BEWERKEN / MAKEN", "✨ EDYTUJ / UTWÓRZ SYSTEM RANG" },
        ["t2_sys_name_lbl"] = new[] { "Rangsystem-Name (z. B. Potsgeworfen, Zelda, Saison1)", "Rank system name (e.g. Giveaway, Zelda, Season1)", "Nombre del sistema (ej. Giveaway, Zelda, Temporada1)", "Nom du système (ex. Giveaway, Zelda, Saison1)", "Nome do sistema (ex. Giveaway, Zelda, Temporada1)", "Rütbe sistemi adı (örn. Giveaway, Zelda, Sezon1)", "Naam rangsysteem (bijv. Giveaway, Zelda, Seizoen1)", "Nazwa systemu rang (np. Giveaway, Zelda, Sezon1)" },
        ["t2_pts_tick_lbl"] = new[] { "Punkte/Tick", "Points/Tick", "Puntos/Tick", "Points/Tick", "Pontos/Tick", "Puan/Tick", "Punten/Tick", "Punkty/Tick" },
        ["t2_cmd_rank"] = new[] { "Rank-Command", "Rank Command", "Comando Rank", "Commande Rank", "Comando Rank", "Rütbe Komutu", "Rank-commando", "Komenda Rank" },
        ["t2_cmd_lb"] = new[] { "Top10-Command", "Top10 Command", "Comando Top10", "Commande Top10", "Comando Top10", "Top10 Komutu", "Top10-commando", "Komenda Top10" },
        ["t2_cmd_add"] = new[] { "Add-Command (Mod)", "Add Command (Mod)", "Comando Add (Mod)", "Commande Add (Mod)", "Comando Add (Mod)", "Ekle Komutu (Mod)", "Add-commando (Mod)", "Komenda Add (Mod)" },
        ["t2_cmd_set"] = new[] { "Set-Command (Mod)", "Set Command (Mod)", "Comando Set (Mod)", "Commande Set (Mod)", "Comando Set (Mod)", "Ayarla Komutu (Mod)", "Set-commando (Mod)", "Komenda Set (Mod)" },
        ["t2_chk_cmds_en"] = new[] { "Commands beim Import aktivieren", "Enable commands on import", "Activar comandos al importar", "Activer les commandes à l'import", "Ativar comandos ao importar", "İçe aktarırken komutları etkinleştir", "Commando's activeren bij import", "Włącz komendy przy imporcie" },
        ["t2_chk_timer"] = new[] { "Watchtime-Timer-Action (Present Viewers) mit erzeugen", "Include watchtime timer action (Present Viewers)", "Incluir acción de temporizador Watchtime (Present Viewers)", "Inclure l'action timer Watchtime (Present Viewers)", "Incluir ação de timer Watchtime (Present Viewers)", "Watchtime zamanlayıcı eylemini dahil et (Present Viewers)", "Watchtime-timeractie meesturen (Present Viewers)", "Dołącz akcję timera Watchtime (Present Viewers)" },
        ["t2_defs_lbl"] = new[] { "Rang-Definitionen (eine Zeile pro Rang: Rangname;Punkte)", "Rank definitions (one line per rank: RankName;Points)", "Definiciones de rango (una línea por rango: Nombre;Puntos)", "Définitions de rang (une ligne par rang : Nom;Points)", "Definições de rank (uma linha por rank: Nome;Pontos)", "Rütbe tanımları (satır başına bir rütbe: Ad;Puan)", "Rangdefinities (één regel per rang: Rangnaam;Punten)", "Definicje rang (jedna linia na rangę: Nazwa;Punkty)" },
        ["t2_action_hint"] = new[] { "Erstellt die Gruppe [sbot_multirank] Multirank - <Name> inkl. addPoints(), setWatchPoints(), User-Rank, Leaderboard & Admin-Actions als .sb-Paket.", "Creates group [sbot_multirank] Multirank - <Name> incl. addPoints(), setWatchPoints(), User Rank, Leaderboard & Admin actions as a .sb package.", "Crea el grupo [sbot_multirank] Multirank - <Nombre> con addPoints(), setWatchPoints(), Rango, Leaderboard y acciones Admin como paquete .sb.", "Crée le groupe [sbot_multirank] Multirank - <Nom> avec addPoints(), setWatchPoints(), Rang, Leaderboard & actions Admin en paquet .sb.", "Cria o grupo [sbot_multirank] Multirank - <Nome> com addPoints(), setWatchPoints(), Rank, Leaderboard e ações Admin como pacote .sb.", "[sbot_multirank] Multirank - <Ad> grubunu addPoints(), setWatchPoints(), Rütbe, Sıralama ve Yönetici eylemleriyle .sb paketi olarak oluşturur.", "Maakt groep [sbot_multirank] Multirank - <Naam> incl. addPoints(), setWatchPoints(), Rang, Leaderboard & Admin-acties als .sb-pakket.", "Tworzy grupę [sbot_multirank] Multirank - <Nazwa> z addPoints(), setWatchPoints(), Rangą, Rankingiem i akcjami Admina jako pakiet .sb." },
        ["t2_btn_save_live"] = new[] { "💾 Ränge live speichern", "💾 Save Ranks Live", "💾 Guardar rangos en vivo", "💾 Enregistrer rangs live", "💾 Salvar ranks ao vivo", "💾 Rütbeleri Canlı Kaydet", "💾 Rangen live opslaan", "💾 Zapisz rangi na żywo" },
        ["t2_btn_export_sb"] = new[] { "📦 .sb-Paket erstellen & kopieren", "📦 Build & Copy .sb Package", "📦 Crear y copiar paquete .sb", "📦 Créer & copier paquet .sb", "📦 Criar e copiar pacote .sb", "📦 .sb Paketi Oluştur ve Kopyala", "📦 .sb-pakket maken & kopiëren", "📦 Utwórz i skopiuj pakiet .sb" },
        ["t2_btn_exports_dir"] = new[] { "📂 Exports-Ordner", "📂 Exports Folder", "📂 Carpeta Exports", "📂 Dossier Exports", "📂 Pasta Exports", "📂 Dışa Aktarım Klasörü", "📂 Exportmap", "📂 Folder Eksportu" },
        ["t2_btn_delete_sys"] = new[] { "🗑️ System löschen", "🗑️ Delete System", "🗑️ Eliminar sistema", "🗑️ Supprimer système", "🗑️ Excluir sistema", "🗑️ Sistemi Sil", "🗑️ Systeem verwijderen", "🗑️ Usuń system" },
        ["t2_multi_title"] = new[] { "📋 MULTI-ABFRAGE-PRESETS", "📋 MULTI-QUERY PRESETS", "📋 PRESETS MULTI-CONSULTA", "📋 PRESETS MULTI-REQUÊTES", "📋 PRESETS MULTI-CONSULTA", "📋 ÇOKLU SORGU ÖN AYARLARI", "📋 MULTI-QUERY PRESETS", "📋 PRESETY MULTI-ZAPYTAŃ" },
        ["t2_btn_del"] = new[] { "🗑️ Löschen", "🗑️ Delete", "🗑️ Eliminar", "🗑️ Supprimer", "🗑️ Excluir", "🗑️ Sil", "🗑️ Verwijderen", "🗑️ Usuń" },
        ["t2_multi_def_title"] = new[] { "⚙️ GLOBALE MULTI-DEFAULTS", "⚙️ GLOBAL MULTI DEFAULTS", "⚙️ VALORES PREDETERMINADOS MULTI", "⚙️ DÉFAUTS MULTI GLOBAUX", "⚙️ PADRÕES MULTI GLOBAIS", "⚙️ GENEL ÇOKLU VARSAYILANLAR", "⚙️ GLOBALE MULTI-STANDAARDEN", "⚙️ GLOBALNE DOMYŚLNE MULTI" },
        ["t2_multi_def_delay"] = new[] { "Standard-Pause zwischen Nachrichten (ms)", "Default delay between messages (ms)", "Pausa predeterminada entre mensajes (ms)", "Délai par défaut entre messages (ms)", "Atraso padrão entre mensagens (ms)", "Mesajlar arası varsayılan gecikme (ms)", "Standaardpauze tussen berichten (ms)", "Domyślna przerwa między wiadomościami (ms)" },
        ["t2_multi_def_skip"] = new[] { "Leere Systeme standardmäßig überspringen", "Skip empty systems by default", "Omitir sistemas vacíos por defecto", "Ignorer les systèmes vides par défaut", "Ignorar sistemas vazios por padrão", "Boş sistemleri varsayılan olarak atla", "Lege systemen standaard overslaan", "Domyślnie pomijaj puste systemy" },
        ["t2_preset_title"] = new[] { "✏️ PRESET-KONFIGURATION (!top10 / !rank)", "✏️ PRESET CONFIGURATION (!top10 / !rank)", "✏️ CONFIGURACIÓN DE PRESET (!top10 / !rank)", "✏️ CONFIGURATION PRESET (!top10 / !rank)", "✏️ CONFIGURAÇÃO DE PRESET (!top10 / !rank)", "✏️ ÖN AYAR YAPILANDIRMASI (!top10 / !rank)", "✏️ PRESET-CONFIGURATIE (!top10 / !rank)", "✏️ KONFIGURACJA PRESETU (!top10 / !rank)" },
        ["t2_preset_name"] = new[] { "Preset-Name (für Action-Argument multiPreset)", "Preset name (for action argument multiPreset)", "Nombre del preset (para argumento multiPreset)", "Nom du preset (pour argument multiPreset)", "Nome do preset (para argumento multiPreset)", "Ön ayar adı (multiPreset argümanı için)", "Presetnaam (voor actie-argument multiPreset)", "Nazwa presetu (dla argumentu multiPreset)" },
        ["t2_preset_sys"] = new[] { "Rangsysteme (kommagetrennt, in Ausgabereihenfolge, max. 10)", "Rank systems (comma-separated, in output order, max 10)", "Sistemas de rango (separados por coma, máx. 10)", "Systèmes de rang (séparés par virgule, max 10)", "Sistemas de rank (separados por vírgula, máx. 10)", "Rütbe sistemleri (virgülle ayrılmış, en fazla 10)", "Rangsystemen (kommagescheiden, max. 10)", "Systemy rang (oddzielone przecinkami, maks. 10)" },
        ["t2_preset_sys_hint"] = new[] { "Beispiel: Zelda, Giveaway — gibt nacheinander erst Zelda, dann Giveaway aus.", "Example: Zelda, Giveaway — outputs Zelda first, then Giveaway.", "Ejemplo: Zelda, Giveaway — muestra primero Zelda y luego Giveaway.", "Exemple : Zelda, Giveaway — affiche Zelda puis Giveaway.", "Exemplo: Zelda, Giveaway — exibe primeiro Zelda e depois Giveaway.", "Örnek: Zelda, Giveaway — önce Zelda, sonra Giveaway çıktısı verir.", "Voorbeeld: Zelda, Giveaway — toont eerst Zelda, daarna Giveaway.", "Przykład: Zelda, Giveaway — wyświetla najpierw Zelda, potem Giveaway." },
        ["t2_preset_top"] = new[] { "Top-Plätze für Leaderboard (1–25)", "Top places for leaderboard (1–25)", "Posiciones Top para clasificación (1–25)", "Places Top pour le classement (1–25)", "Posições Top para ranking (1–25)", "Sıralama için üst sıralar (1–25)", "Top-plaatsen voor ranglijst (1–25)", "Liczba miejsc w rankingu (1–25)" },
        ["t2_preset_delay"] = new[] { "Pause zwischen Chat-Nachrichten (0–5000 ms)", "Delay between chat messages (0–5000 ms)", "Pausa entre mensajes de chat (0–5000 ms)", "Délai entre messages chat (0–5000 ms)", "Atraso entre mensagens de chat (0–5000 ms)", "Sohbet mesajları arası gecikme (0–5000 ms)", "Pauze tussen chatberichten (0–5000 ms)", "Przerwa między wiadomościami (0–5000 ms)" },
        ["t2_preset_skip"] = new[] { "Leere / nicht initialisierte Systeme im Chat überspringen", "Skip empty / uninitialized systems in chat", "Omitir sistemas vacíos / no inicializados en el chat", "Ignorer les systèmes vides / non initialisés", "Ignorar sistemas vazios / não inicializados no chat", "Boş / başlatılmamış sistemleri sohbette atla", "Lege / niet-geïnitialiseerde systemen overslaan", "Pomijaj puste / niezainicjowane systemy na czacie" },
        ["t2_preset_chat"] = new[] { "Chat-Ausgabe für dieses Preset aktivieren", "Enable chat output for this preset", "Activar salida de chat para este preset", "Activer la sortie chat pour ce preset", "Ativar saída de chat para este preset", "Bu ön ayar için sohbet çıktısını etkinleştir", "Chatuitvoer voor deze preset inschakelen", "Włącz wysyłanie na czat dla tego presetu" },
        ["var_all_cats"] = new[] { "Alle Kategorien", "All Categories", "Todas las categorías", "Toutes les catégories", "Todas as categorias", "Tüm Kategoriler", "Alle categorieën", "Wszystkie kategorie" },
        ["var_search_tip"] = new[] { "Nach Variablenname oder Beschreibung filtern", "Filter by variable name or description", "Filtrar por nombre de variable o descripción", "Filtrer par nom de variable ou description", "Filtrar por nome da variável ou descrição", "Değişken adına veya açıklamasına göre filtrele", "Filteren op variabelenaam of beschrijving", "Filtruj według nazwy zmiennej lub opisu" },
        ["var_btn_reload"] = new[] { "🔄 Live laden", "🔄 Reload Live", "🔄 Recargar", "🔄 Recharger", "🔄 Recarregar", "🔄 Yenile", "🔄 Herladen", "🔄 Odśwież" },
        ["var_list_title"] = new[] { "📋 STREAMER.BOT GLOBAL VARIABLES (LIVE)", "📋 STREAMER.BOT GLOBAL VARIABLES (LIVE)", "📋 VARIABLES GLOBALES DE STREAMER.BOT (LIVE)", "📋 VARIABLES GLOBALES STREAMER.BOT (LIVE)", "📋 VARIÁVEIS GLOBAIS DO STREAMER.BOT (LIVE)", "📋 STREAMER.BOT GENEL DEĞİŞKENLERİ (CANLI)", "📋 STREAMER.BOT GLOBALE VARIABELEN (LIVE)", "📋 ZMIENNE GLOBALNE STREAMER.BOT (LIVE)" },
        ["var_edit_title"] = new[] { "✏️ WERT KORRIGIEREN / LIVE SETZEN", "✏️ EDIT / SET LIVE VALUE", "✏️ EDITAR / ESTABLECER VALOR EN VIVO", "✏️ MODIFIER / DÉFINIR EN DIRECT", "✏️ EDITAR / DEFINIR VALOR AO VIVO", "✏️ DEĞERİ DÜZENLE / CANLI AYARLA", "✏️ WAARDE BEWERKEN / LIVE INSTELLEN", "✏️ EDYTUJ / USTAW NA ŻYWO" },
        ["var_select_hint"] = new[] { "Wähle links eine Variable aus.", "Select a variable on the left.", "Selecciona una variable a la izquierda.", "Sélectionnez une variable à gauche.", "Selecione uma variável à esquerda.", "Soldan bir değişken seçin.", "Selecteer links een variabele.", "Wybierz zmienną po lewej." },
        ["var_int_lbl"] = new[] { "Ganzzahl-Wert:", "Integer Value:", "Valor entero:", "Valeur entière :", "Valor inteiro:", "Tam Sayı Değeri:", "Geheel getal:", "Wartość całkowita:" },
        ["var_bool_lbl"] = new[] { "Status (Boolean):", "Status (Boolean):", "Estado (Booleano):", "Statut (Booléen) :", "Status (Booleano):", "Durum (Boolean):", "Status (Boolean):", "Status (Boolean):" },
        ["var_str_lbl"] = new[] { "Text-Wert:", "Text Value:", "Valor de texto:", "Valeur texte :", "Valor de texto:", "Metin Değeri:", "Tekstwaarde:", "Wartość tekstowa:" },
        ["var_btn_apply"] = new[] { "✅ Live setzen", "✅ Set Live", "✅ Aplicar", "✅ Appliquer", "✅ Aplicar", "✅ Uygula", "✅ Toepassen", "✅ Zastosuj" },
        ["var_btn_reset"] = new[] { "↺ Standard", "↺ Default", "↺ Predet.", "↺ Défaut", "↺ Padrão", "↺ Varsayılan", "↺ Standaard", "↺ Domyślna" },
        ["var_unset_tip"] = new[] { "Variable in Streamer.bot löschen (Unset)", "Delete variable in Streamer.bot (Unset)", "Eliminar variable en Streamer.bot (Unset)", "Supprimer la variable dans Streamer.bot (Unset)", "Excluir variável no Streamer.bot (Unset)", "Streamer.bot'ta değişkeni sil (Unset)", "Variabele verwijderen in Streamer.bot (Unset)", "Usuń zmienną w Streamer.bot (Unset)" },
        ["var_custom_title"] = new[] { "➕ Freie Global-Variable setzen", "➕ Set Custom Global Variable", "➕ Establecer variable global libre", "➕ Définir une variable globale libre", "➕ Definir variável global livre", "➕ Özel Genel Değişken Ayarla", "➕ Vrije globale variabele instellen", "➕ Ustaw dowolną zmienną globalną" },
        ["var_custom_apply"] = new[] { "Setzen", "Set", "Fijar", "Définir", "Definir", "Ayarla", "Instellen", "Ustaw" },
        ["var_status_reloaded"] = new[] { "🔄 Alle Live-Variablen frisch aus Streamer.bot geladen.", "🔄 Reloaded all live variables from Streamer.bot.", "🔄 Variables en vivo recargadas desde Streamer.bot.", "🔄 Variables en direct rechargées depuis Streamer.bot.", "🔄 Variáveis ao vivo recarregadas do Streamer.bot.", "🔄 Tüm canlı değişkenler Streamer.bot'tan yenilendi.", "🔄 Alle live-variabelen opnieuw geladen uit Streamer.bot.", "🔄 Przeładowano zmienne na żywo ze Streamer.bot." },
        ["var_status_applied"] = new[] { "✅ Live gesetzt: {0} = {1}", "✅ Set live: {0} = {1}", "✅ Aplicado: {0} = {1}", "✅ Défini : {0} = {1}", "✅ Definido: {0} = {1}", "✅ Ayarlandı: {0} = {1}", "✅ Ingesteld: {0} = {1}", "✅ Ustawiono: {0} = {1}" },
        ["var_status_reset"] = new[] { "↺ Auf Standard zurückgesetzt: {0} = {1}", "↺ Reset to default: {0} = {1}", "↺ Restablecido: {0} = {1}", "↺ Réinitialisé : {0} = {1}", "↺ Redefinido: {0} = {1}", "↺ Sıfırlandı: {0} = {1}", "↺ Gereset: {0} = {1}", "↺ Przywrócono: {0} = {1}" },
        ["var_status_unset"] = new[] { "🗑️ Variable gelöscht (Unset): {0}", "🗑️ Variable deleted (Unset): {0}", "🗑️ Variable eliminada (Unset): {0}", "🗑️ Variable supprimée (Unset) : {0}", "🗑️ Variável excluída (Unset): {0}", "🗑️ Değişken silindi (Unset): {0}", "🗑️ Variabele verwijderd (Unset): {0}", "🗑️ Usunięto zmienną (Unset): {0}" },
        ["var_status_unset_err"] = new[] { "⚠️ Unset fehlgeschlagen: {0}", "⚠️ Unset failed: {0}", "⚠️ Error al eliminar: {0}", "⚠️ Échec de suppression : {0}", "⚠️ Falha ao excluir: {0}", "⚠️ Silme başarısız: {0}", "⚠️ Verwijderen mislukt: {0}", "⚠️ Błąd usuwania: {0}" },
        ["var_status_custom_ok"] = new[] { "✅ Freie Variable live gesetzt: {0} ({1}) = {2}", "✅ Custom variable set live: {0} ({1}) = {2}", "✅ Variable libre aplicada: {0} ({1}) = {2}", "✅ Variable libre définie : {0} ({1}) = {2}", "✅ Variável livre definida: {0} ({1}) = {2}", "✅ Özel değişken ayarlandı: {0} ({1}) = {2}", "✅ Vrije variabele ingesteld: {0} ({1}) = {2}", "✅ Ustawiono zmienną: {0} ({1}) = {2}" },
        ["lang_title"] = new[] { "🌍 SPRACHE", "🌍 LANGUAGE", "🌍 IDIOMA", "🌍 LANGUE", "🌍 IDIOMA", "🌍 DİL", "🌍 TAAL", "🌍 JĘZYK" },
        ["lang_btn_tpl"] = new[] { "📋 Vorlage in Custom kopieren", "📋 Copy Template to Custom", "📋 Copiar plantilla a Custom", "📋 Copier modèle vers Custom", "📋 Copiar modelo para Custom", "📋 Şablonu Özele Kopyala", "📋 Sjabloon naar Custom kopiëren", "📋 Kopiuj szablon do Custom" },
        ["lang_keys_title"] = new[] { "NACHRICHTEN-SCHLÜSSEL", "MESSAGE KEYS", "CLAVES DE MENSAJE", "CLÉS DE MESSAGE", "CHAVES DE MENSAGEM", "MESAJ ANAHTARLARI", "BERICHTSLEUTELS", "KLUCZE WIADOMOŚCI" },
        ["lang_editor_title"] = new[] { "✏️ TEXT-EDITOR & PLATZHALTER", "✏️ TEXT EDITOR & PLACEHOLDERS", "✏️ EDITOR DE TEXTO Y MARCADORES", "✏️ ÉDITEUR DE TEXTE & VARIABLES", "✏️ EDITOR DE TEXTO E MARCADORES", "✏️ METİN DÜZENLEYİCİ VE YER TUTUCULAR", "✏️ TEKSTEDITOR & PLAATSHOUDERS", "✏️ EDYTOR TEKSTU I ZNACZNIKI" },
        ["lang_tokens_hint"] = new[] { "Klicke auf einen Platzhalter zum Einfügen (im custom-Modus):", "Click a placeholder to insert (in custom mode):", "Haz clic en un marcador para insertar (en modo custom):", "Cliquez sur une variable pour insérer (en mode custom) :", "Clique em um marcador para inserir (no modo custom):", "Eklemek için bir yer tutucuya tıklayın (custom modunda):", "Klik op een plaatshouder om in te voegen (in custom-modus):", "Kliknij znacznik, aby wstawić (w trybie custom):" },
        ["lang_preview_title"] = new[] { "💬 LIVE-CHAT-VORSCHAU", "💬 LIVE CHAT PREVIEW", "💬 VISTA PREVIA DEL CHAT", "💬 APERÇU DU CHAT EN DIRECT", "💬 PRÉVIA DO CHAT AO VIVO", "💬 CANLI SOHBET ÖNİZLEMESİ", "💬 LIVE CHATVOORBEELD", "💬 PODGLĄD CZATU NA ŻYWO" },
        ["lang_tpl_copied"] = new[] { "Vorlage ({0}) in 'custom' übernommen.", "Template ({0}) copied to 'custom'.", "Plantilla ({0}) copiada a 'custom'.", "Modèle ({0}) copié dans 'custom'.", "Modelo ({0}) copiado para 'custom'.", "Şablon ({0}) 'custom' moduna kopyalandı.", "Sjabloon ({0}) naar 'custom' gekopieerd.", "Szablon ({0}) skopiowany do 'custom'." },
        ["upd_chan_title"] = new[] { "📡 UPDATE-KANAL & AUTOMATIK", "📡 UPDATE CHANNEL & AUTOMATION", "📡 CANAL DE ACTUALIZACIÓN Y AUTOMATIZACIÓN", "📡 CANAL DE MISE À JOUR & AUTOMATISATION", "📡 CANAL DE ATUALIZAÇÃO E AUTOMAÇÃO", "📡 GÜNCELLEME KANALI VE OTOMASYON", "📡 UPDATEKANAAL & AUTOMATISERING", "📡 KANAŁ AKTUALIZACJI I AUTOMATYZACJA" },
        ["upd_stable_radio"] = new[] { "📦 Stable (GitHub-Releases)", "📦 Stable (GitHub Releases)", "📦 Stable (Lanzamientos de GitHub)", "📦 Stable (Releases GitHub)", "📦 Stable (Releases do GitHub)", "📦 Stable (GitHub Sürümleri)", "📦 Stable (GitHub Releases)", "📦 Stable (Wydania GitHub)" },
        ["upd_stable_hint"] = new[] { "Stabile Releases von main.", "Stable releases from main.", "Versiones estables desde main.", "Versions stables depuis main.", "Versões estáveis do branch main.", "main dalından kararlı sürümler.", "Stabiele releases van main.", "Stabilne wydania z gałęzi main." },
        ["upd_dev_radio"] = new[] { "🧪 Dev / Beta (dev-Branch)", "🧪 Dev / Beta (dev branch)", "🧪 Dev / Beta (rama dev)", "🧪 Dev / Bêta (branche dev)", "🧪 Dev / Beta (branch dev)", "🧪 Dev / Beta (dev dalı)", "🧪 Dev / Beta (dev-branch)", "🧪 Dev / Beta (gałąź dev)" },
        ["upd_dev_hint"] = new[] { "Neueste Builds direkt vom dev-Branch.", "Latest builds directly from the dev branch.", "Últimas compilaciones directamente de la rama dev.", "Dernières versions directement depuis la branche dev.", "Compilações mais recentes diretamente do branch dev.", "Doğrudan dev dalından en yeni derlemeler.", "Nieuwste builds direct van de dev-branch.", "Najnowsze kompilacje bezpośrednio z gałęzi dev." },
        ["upd_auto_chk"] = new[] { "Automatisch auf Updates prüfen (alle 24h)", "Automatically check for updates (every 24h)", "Comprobar actualizaciones automáticamente (cada 24h)", "Vérifier automatiquement les mises à jour (toutes les 24h)", "Verificar atualizações automaticamente (a cada 24h)", "Güncellemeleri otomatik kontrol et (her 24 saatte)", "Automatisch controleren op updates (elke 24u)", "Automatycznie sprawdzaj aktualizacje (co 24h)" },
        ["upd_notify_chk"] = new[] { "Bei neuem Update im Twitch-Chat benachrichtigen", "Notify in Twitch chat when an update is available", "Notificar en el chat de Twitch si hay actualización", "Notifier dans le chat Twitch en cas de mise à jour", "Notificar no chat da Twitch quando houver atualização", "Yeni güncellemede Twitch sohbetinde bildir", "Melden in Twitch-chat bij een nieuwe update", "Powiadamiaj na czacie Twitch o nowej aktualizacji" },
        ["upd_tok_title"] = new[] { "🔑 GITHUB-TOKEN (OPTIONAL, DPAPI-VERSCHLÜSSELT)", "🔑 GITHUB TOKEN (OPTIONAL, DPAPI-ENCRYPTED)", "🔑 TOKEN DE GITHUB (OPCIONAL, CIFRADO DPAPI)", "🔑 JETON GITHUB (OPTIONNEL, CHIFFRÉ DPAPI)", "🔑 TOKEN GITHUB (OPCIONAL, CRIPTOGRAFADO DPAPI)", "🔑 GITHUB TOKENİ (İSTEĞE BAĞLI, DPAPI ŞİFRELİ)", "🔑 GITHUB-TOKEN (OPTIONEEL, DPAPI-VERSLEUTELD)", "🔑 TOKEN GITHUB (OPCJONALNY, SZYFROWANY DPAPI)" },
        ["upd_tok_save"] = new[] { "🔒 Token verschlüsselt speichern", "🔒 Save Encrypted Token", "🔒 Guardar token cifrado", "🔒 Enregistrer le jeton chiffré", "🔒 Salvar token criptografado", "🔒 Şifreli Tokeni Kaydet", "🔒 Token versleuteld opslaan", "🔒 Zapisz zaszyfrowany token" },
        ["upd_tok_clear"] = new[] { "🗑️ Entfernen", "🗑️ Remove", "🗑️ Eliminar", "🗑️ Supprimer", "🗑️ Remover", "🗑️ Kaldır", "🗑️ Verwijderen", "🗑️ Usuń" },
        ["upd_ctrl_title"] = new[] { "🚀 UPDATE-STEUERUNG", "🚀 UPDATE CONTROLS", "🚀 CONTROL DE ACTUALIZACIONES", "🚀 CONTRÔLE DES MISES À JOUR", "🚀 CONTROLE DE ATUALIZAÇÕES", "🚀 GÜNCELLEME KONTROLÜ", "🚀 UPDATEBEHEER", "🚀 STEROWANIE AKTUALIZACJĄ" },
        ["upd_installed_lbl"] = new[] { "Installierte Version:", "Installed Version:", "Versión instalada:", "Version installée :", "Versão instalada:", "Yüklü Sürüm:", "Geïnstalleerde versie:", "Zainstalowana wersja:" },
        ["upd_remote_checking"] = new[] { "Remote-Version: wird geprüft...", "Remote Version: checking...", "Versión remota: comprobando...", "Version distante : vérification...", "Versão remota: verificando...", "Uzak Sürüm: kontrol ediliyor...", "Remote versie: controleren...", "Wersja zdalna: sprawdzanie..." },
        ["upd_status_checking"] = new[] { "Automatischer Abgleich mit GitHub läuft...", "Syncing with GitHub...", "Sincronizando con GitHub...", "Synchronisation avec GitHub...", "Sincronizando com o GitHub...", "GitHub ile eşitleniyor...", "Synchroniseren met GitHub...", "Synchronizacja z GitHub..." },
        ["upd_btn_check"] = new[] { "🔍 Jetzt auf Updates prüfen", "🔍 Check for Updates Now", "🔍 Comprobar actualizaciones ahora", "🔍 Vérifier les mises à jour", "🔍 Verificar atualizações agora", "🔍 Şimdi Güncellemeleri Kontrol Et", "🔍 Nu op updates controleren", "🔍 Sprawdź aktualizacje teraz" },
        ["upd_btn_dl"] = new[] { "⬇️ Update herunterladen (update.sb)", "⬇️ Download Update (update.sb)", "⬇️ Descargar actualización (update.sb)", "⬇️ Télécharger la mise à jour (update.sb)", "⬇️ Baixar atualização (update.sb)", "⬇️ Güncellemeyi İndir (update.sb)", "⬇️ Update downloaden (update.sb)", "⬇️ Pobierz aktualizację (update.sb)" },
        ["upd_btn_rb"] = new[] { "⏪ Rollback auf letztes Stable-Release", "⏪ Rollback to Latest Stable Release", "⏪ Volver a la última versión Stable", "⏪ Revenir à la dernière version Stable", "⏪ Reverter para a última Stable", "⏪ Son Kararlı Sürüme Geri Dön", "⏪ Terugzetten naar laatste Stable", "⏪ Przywróć ostatnią wersję Stable" },
        ["upd_btn_open"] = new[] { "📂 Update-Ordner öffnen", "📂 Open Updates Folder", "📂 Abrir carpeta de actualizaciones", "📂 Ouvrir le dossier des mises à jour", "📂 Abrir pasta de atualizações", "📂 Güncelleme Klasörünü Aç", "📂 Updatemap openen", "📂 Otwórz folder aktualizacji" },
        ["upd_remote_unknown"] = new[] { "Remote-Version: unbekannt", "Remote Version: unknown", "Versión remota: desconocida", "Version distante : inconnue", "Versão remota: desconhecida", "Uzak Sürüm: bilinmiyor", "Remote versie: onbekend", "Wersja zdalna: nieznana" },
        ["upd_status_unknown"] = new[] { "Status unbekannt ({0})", "Status unknown ({0})", "Estado desconocido ({0})", "Statut inconnu ({0})", "Status desconhecido ({0})", "Durum bilinmiyor ({0})", "Status onbekend ({0})", "Status nieznany ({0})" },
        ["upd_status_outdated"] = new[] { "Update erforderlich! Neue Version auf GitHub verfügbar.", "Update required! New version available on GitHub.", "¡Actualización requerida! Nueva versión disponible en GitHub.", "Mise à jour requise ! Nouvelle version disponible sur GitHub.", "Atualização necessária! Nova versão disponível no GitHub.", "Güncelleme gerekli! GitHub'da yeni sürüm mevcut.", "Update vereist! Nieuwe versie beschikbaar op GitHub.", "Wymagana aktualizacja! Nowa wersja dostępna na GitHub." },
        ["upd_status_ok"] = new[] { "Aktuell — du nutzt die neueste Version.", "Up to date — you are running the latest version.", "Actualizado — usas la última versión.", "À jour — vous utilisez la dernière version.", "Atualizado — você está usando a versão mais recente.", "Güncel — en son sürümü kullanıyorsunuz.", "Up-to-date — je gebruikt de nieuwste versie.", "Aktualna — korzystasz z najnowszej wersji." },
        ["upd_dl_ready_title"] = new[] { "Update bereit", "Update Ready", "Actualización lista", "Mise à jour prête", "Atualização pronta", "Güncelleme Hazır", "Update gereed", "Aktualizacja gotowa" },
        ["upd_dl_ready_msg"] = new[] { "Update {0} gespeichert ({1}) & in Zwischenablage kopiert!\n\nIn Streamer.bot: Import → Strg+V → Overwrite Existing → Import.\n\nAlle Einstellungen wurden gespeichert und dieses Fenster wird jetzt automatisch geschlossen, damit der Import in Streamer.bot nicht hängt.", "Update {0} saved ({1}) & copied to clipboard!\n\nIn Streamer.bot: Import → Ctrl+V → Overwrite Existing → Import.\n\nAll settings have been saved and this window will now close automatically so the Streamer.bot import does not hang.", "¡Actualización {0} guardada ({1}) y copiada al portapapeles!\n\nEn Streamer.bot: Import → Ctrl+V → Overwrite Existing → Import.\n\nLos ajustes se guardaron y esta ventana se cerrará automáticamente.", "Mise à jour {0} enregistrée ({1}) et copiée dans le presse-papiers !\n\nDans Streamer.bot : Import → Ctrl+V → Overwrite Existing → Import.\n\nLes paramètres sont enregistrés et cette fenêtre va se fermer automatiquement.", "Atualização {0} salva ({1}) e copiada para a área de transferência!\n\nNo Streamer.bot: Import → Ctrl+V → Overwrite Existing → Import.\n\nTodas as configurações foram salvas e esta janela será fechada automaticamente.", "Güncelleme {0} kaydedildi ({1}) ve panoya kopyalandı!\n\nStreamer.bot'ta: Import → Ctrl+V → Overwrite Existing → Import.\n\nTüm ayarlar kaydedildi ve bu pencere şimdi otomatik olarak kapanacak.", "Update {0} opgeslagen ({1}) & naar klembord gekopieerd!\n\nIn Streamer.bot: Import → Ctrl+V → Overwrite Existing → Import.\n\nAlle instellingen zijn opgeslagen en dit venster sluit nu automatisch.", "Aktualizacja {0} zapisana ({1}) i skopiowana do schowka!\n\nW Streamer.bot: Import → Ctrl+V → Overwrite Existing → Import.\n\nUstawienia zostały zapisane, a okno zamknie się automatycznie." },
        ["upd_rb_ready_title"] = new[] { "Rollback bereit", "Rollback Ready", "Reversión lista", "Retour arrière prêt", "Reversão pronta", "Geri Dönüş Hazır", "Terugzetten gereed", "Przywracanie gotowe" },
        ["sys_live_title"] = new[] { "📡 LIVE-STATUS", "📡 LIVE STATUS", "📡 ESTADO EN VIVO", "📡 STATUT EN DIRECT", "📡 STATUS AO VIVO", "📡 CANLI DURUM", "📡 LIVE STATUS", "📡 STATUS NA ŻYWO" },
        ["sys_badge_ready"] = new[] { "BEREIT", "READY", "LISTO", "PRÊT", "PRONTO", "HAZIR", "GEREED", "GOTOWE" },
        ["sys_badge_upd"] = new[] { "UPDATE VERFÜGBAR", "UPDATE AVAILABLE", "ACTUALIZACIÓN DISPONIBLE", "MISE À JOUR DISPONIBLE", "ATUALIZAÇÃO DISPONÍVEL", "GÜNCELLEME MEVCUT", "UPDATE BESCHIKBAAR", "DOSTĘPNA AKTUALIZACJA" },
        ["sys_reset_title"] = new[] { "⚠️ RANGSYSTEM ZURÜCKSETZEN", "⚠️ RESET RANK SYSTEM", "⚠️ RESTABLECER SISTEMA", "⚠️ RÉINITIALISER SYSTÈME", "⚠️ REDEFINIR SISTEMA", "⚠️ RÜTBE SİSTEMİNİ SIFIRLA", "⚠️ RANGSYSTEEM RESETTEN", "⚠️ RESETUJ SYSTEM RANG" },
        ["sys_reset_lbl"] = new[] { "Rangsystem auswählen oder eingeben:", "Select or enter rank system:", "Selecciona o escribe un sistema:", "Sélectionner ou saisir un système :", "Selecione ou digite um sistema:", "Rütbe sistemi seçin veya girin:", "Selecteer of voer rangsysteem in:", "Wybierz lub wpisz system rang:" },
        ["sys_reset_tip"] = new[] { "Rangsystem-Liste aktualisieren", "Refresh rank system list", "Actualizar lista de sistemas", "Actualiser la liste des systèmes", "Atualizar lista de sistemas", "Rütbe sistemi listesini yenile", "Rangsystemenlijst vernieuwen", "Odśwież listę systemów rang" },
        ["sys_reset_btn"] = new[] { "🗑️ Rangsystem zurücksetzen", "🗑️ Reset Rank System", "🗑️ Restablecer sistema", "🗑️ Réinitialiser système", "🗑️ Redefinir sistema", "🗑️ Rütbe Sistemini Sıfırla", "🗑️ Rangsysteem resetten", "🗑️ Resetuj system rang" },
        ["sys_diag_title"] = new[] { "🛠️ DIAGNOSE, DEBUG & ABLAGE", "🛠️ DIAGNOSTICS, DEBUG & STORAGE", "🛠️ DIAGNÓSTICO, DEBUG Y ALMACENAMIENTO", "🛠️ DIAGNOSTIC, DEBUG & STOCKAGE", "🛠️ DIAGNÓSTICO, DEBUG E ARMAZENAMENTO", "🛠️ TANILAMA, HATA AYIKLAMA VE DEPOLAMA", "🛠️ DIAGNOSE, DEBUG & OPSLAG", "🛠️ DIAGNOSTYKA, DEBUG I PLIKI" },
        ["sys_debug_chk"] = new[] { "Erweitertes Debug-Logging im Streamer.bot-Log aktivieren", "Enable verbose debug logging in Streamer.bot log", "Activar registro de depuración detallado en Streamer.bot", "Activer les logs de débogage détaillés dans Streamer.bot", "Ativar log de depuração detalhado no Streamer.bot", "Streamer.bot günlüğünde ayrıntılı hata ayıklamayı etkinleştir", "Uitgebreide debug-logging in Streamer.bot-log inschakelen", "Włącz szczegółowe logowanie debugowania w Streamer.bot" },
        ["sys_btn_plugin_dir"] = new[] { "📂 Plugin-Ordner", "📂 Plugin Folder", "📂 Carpeta Plugin", "📂 Dossier Plugin", "📂 Pasta do Plugin", "📂 Eklenti Klasörü", "📂 Pluginmap", "📂 Folder wtyczki" },
        ["sys_btn_data_dir"] = new[] { "📁 Data-Ordner", "📁 Data Folder", "📁 Carpeta Data", "📁 Dossier Data", "📁 Pasta Data", "📁 Veri Klasörü", "📁 Datamap", "📁 Folder Data" },
        ["sys_btn_backups_dir"] = new[] { "🗂️ Backups-Ordner", "🗂️ Backups Folder", "🗂️ Carpeta Backups", "🗂️ Dossier Backups", "🗂️ Pasta Backups", "🗂️ Yedekler Klasörü", "🗂️ Back-upmap", "🗂️ Folder kopii" },
        ["sys_btn_migrate"] = new[] { "📋 Legacy-Migration", "📋 Legacy Migration", "📋 Migración Legacy", "📋 Migration Legacy", "📋 Migração Legacy", "📋 Eski Veri Aktarımı", "📋 Legacy-migratie", "📋 Migracja Legacy" },
        ["chg_btn_dev"] = new[] { "🧪 Dev-Commits", "🧪 Dev Commits", "🧪 Commits Dev", "🧪 Commits Dev", "🧪 Commits Dev", "🧪 Dev Commitleri", "🧪 Dev-commits", "🧪 Commity Dev" },
        ["chg_btn_stable"] = new[] { "📦 Releases", "📦 Releases", "📦 Releases", "📦 Releases", "📦 Releases", "📦 Sürümler", "📦 Releases", "📦 Wydania" },
        ["chg_btn_refresh"] = new[] { "🔄 Aktualisieren", "🔄 Refresh", "🔄 Actualizar", "🔄 Actualiser", "🔄 Atualizar", "🔄 Yenile", "🔄 Vernieuwen", "🔄 Odśwież" },
        ["chg_btn_github"] = new[] { "↗ Auf GitHub öffnen", "↗ Open on GitHub", "↗ Abrir en GitHub", "↗ Ouvrir sur GitHub", "↗ Abrir no GitHub", "↗ GitHub'da Aç", "↗ Openen op GitHub", "↗ Otwórz na GitHub" },
        ["chg_meta_init"] = new[] { "Klicke auf „Aktualisieren“, um den Verlauf von GitHub zu laden.", "Click 'Refresh' to load the history from GitHub.", "Haz clic en 'Actualizar' para cargar el historial desde GitHub.", "Cliquez sur 'Actualiser' pour charger l'historique GitHub.", "Clique em 'Atualizar' para carregar o histórico do GitHub.", "GitHub geçmişini yüklemek için 'Yenile'ye tıklayın.", "Klik op 'Vernieuwen' om de geschiedenis van GitHub te laden.", "Kliknij 'Odśwież', aby załadować historię z GitHub." }
    };

    protected string UiText(string key, string lang)
    {
        if (string.IsNullOrEmpty(key)) return "";
        int idx = GetGuiLangIndex(ResolveGuiLanguage(lang));
        string[] row;
        if (GuiTexts.TryGetValue(key, out row) && row != null)
        {
            if (idx >= 0 && idx < row.Length && !string.IsNullOrEmpty(row[idx])) return row[idx];
            if (row.Length > 1 && !string.IsNullOrEmpty(row[1])) return row[1];
            if (row.Length > 0 && !string.IsNullOrEmpty(row[0])) return row[0];
        }
        return key;
    }

    protected string UiTextFmt(string key, string lang, params object[] args)
    {
        string tpl = UiText(key, lang);
        if (args == null || args.Length == 0) return tpl;
        try { return string.Format(CultureInfo.InvariantCulture, tpl, args); }
        catch { return tpl; }
    }

    private void ApplyGuiLanguageToTree(DependencyObject root, string uiLang)
    {
        if (root == null) return;
        FrameworkElement fe = root as FrameworkElement;
        if (fe != null && fe.Tag is string tagStr && tagStr.StartsWith("i18n:", StringComparison.Ordinal))
        {
            string spec = tagStr.Substring(5);
            string textKey = spec;
            string tipKey = null;
            int sep = spec.IndexOf("|tip:", StringComparison.Ordinal);
            if (sep >= 0)
            {
                textKey = spec.Substring(0, sep);
                tipKey = spec.Substring(sep + 5);
            }
            if (!string.IsNullOrEmpty(textKey))
            {
                string localized = UiText(textKey, uiLang);
                TextBlock tb = fe as TextBlock;
                if (tb != null) tb.Text = localized;
                else
                {
                    ContentControl cc = fe as ContentControl;
                    if (cc != null) cc.Content = localized;
                }
            }
            if (!string.IsNullOrEmpty(tipKey))
                fe.ToolTip = UiText(tipKey, uiLang);
        }

        foreach (object child in LogicalTreeHelper.GetChildren(root))
        {
            DependencyObject dep = child as DependencyObject;
            if (dep != null)
                ApplyGuiLanguageToTree(dep, uiLang);
        }
    }

    private string GetLanguage()
    {
        string argLang = GetArgString("multirankLanguage");
        if (!string.IsNullOrEmpty(argLang))
        {
            string normalizedArg = NormalizeLanguage(argLang);
            SetVar(VarLanguage, normalizedArg);
            return normalizedArg;
        }
        return GetStoredLanguageFast();
    }

    private string GetStoredLanguageFast()
    {
        MultirankSettings s = GetSettings();
        if (s != null && !string.IsNullOrEmpty(s.Language))
            return NormalizeLanguage(s.Language);
        string globalLang = GetGlobalStringRaw(VarLanguage);
        return !string.IsNullOrEmpty(globalLang) ? NormalizeLanguage(globalLang) : DetectSystemLanguage();
    }

    private string NormalizeLanguage(string raw)
    {
        if (string.IsNullOrEmpty(raw)) return DetectSystemLanguage();
        string s = raw.Trim().ToLowerInvariant().Replace("_", "-");
        switch (s)
        {
            case "custom": case "eigen": case "benutzerdefiniert": return "custom";
            case "de": case "german": case "deutsch": case "deu": return "de";
            case "en": case "english": case "eng": return "en";
            case "es": case "spanish": case "espanol": case "español": case "esp": return "es";
            case "fr": case "french": case "francais": case "français": case "fra": return "fr";
            case "pt": case "pt-br": case "ptbr": case "portuguese": case "portugues": case "português": case "por": return "pt-br";
            case "tr": case "turkish": case "turkce": case "türkçe": case "tur": return "tr";
            case "nl": case "dutch": case "nederlands": case "nld": return "nl";
            case "pl": case "polish": case "polski": case "pol": return "pl";
            default: return "en";
        }
    }

    private string Msg(string key, string lang)
    {
        string normalized = NormalizeLanguage(lang);
        if (normalized == "custom")
        {
            string argVal = GetArgStringRaw(key);
            if (!string.IsNullOrEmpty(argVal))
                return argVal;
            MultirankSettings s = GetSettings();
            if (s != null && s.CustomMessages != null && s.CustomMessages.TryGetValue(key, out string jsonVal) && !string.IsNullOrEmpty(jsonVal))
                return jsonVal;

            string savedVal = GetGlobalStringPreserveSpaces(GlobalPrefix + key);
            if (!string.IsNullOrEmpty(savedVal))
                return savedVal;

            return GetBuiltInMessage(key, "en");
        }
        return GetBuiltInMessage(key, normalized);
    }

    private string GetBuiltInMessage(string key, string lang)
    {
        switch (lang)
        {
            case "en": return GetMessagesEn(key);
            case "es": return GetMessagesEs(key);
            case "fr": return GetMessagesFr(key);
            case "pt-br": return GetMessagesPtBr(key);
            case "tr": return GetMessagesTr(key);
            case "nl": return GetMessagesNl(key);
            case "pl": return GetMessagesPl(key);
            default: return GetMessagesDe(key);
        }
    }

    private string GetMessagesDe(string key)
    {
        switch (key)
        {
            case "mrMsgNoRank": return "Kein Rang";
            case "mrMsgMaxRank": return "Max";
            case "mrMsgUserRank": return "@%targetUser%, du hast %currentPoints% Punkte und den Rang \"%currentRank%\" (%system%). Bis zum nächsten Rang \"%nextRank%\" fehlen noch %pointsNeeded% Punkte.";
            case "mrMsgUserRankMax": return "@%targetUser%, du hast %currentPoints% Punkte und den höchsten Rang \"%currentRank%\" (%system%) erreicht!";
            case "mrMsgSystemNotFound": return "⚠️ Das Rangsystem \"%system%\" wurde noch nicht initialisiert.";
            case "mrMsgPointsSet": return "✅ Punkte für %targetUser% im System \"%system%\" wurden auf %points% gesetzt.";
            case "mrMsgPointsReset": return "✅ Punkte für %targetUser% im System \"%system%\" wurden zurückgesetzt.";
            case "mrMsgPointsAdded": return "✅ +%amount% Punkte für %targetUser% im System \"%system%\" hinzugefügt! Aktuell: %points%.";
            case "mrMsgPointsRemoved": return "✅ %amount% Punkte bei %targetUser% im System \"%system%\" abgezogen! Aktuell: %points%.";
            case "mrMsgPointsRemovedReset": return "✅ %amount% Punkte bei %targetUser% im System \"%system%\" abgezogen! Aktuell: 0 (zurückgesetzt).";
            case "mrMsgMissingTargetUser": return "❌ %user%, bitte gib einen Ziel-User an!";
            case "mrMsgInvalidPoints": return "❌ %user%, bitte gib eine gültige Punktezahl an!";
            case "mrMsgLeaderboardHeader": return "🏆 Top %top% (%system%): %entries%";
            case "mrMsgLeaderboardEmpty": return "ℹ️ Für \"%system%\" sind noch keine Leaderboard-Daten vorhanden.";
            case "mrMsgLeaderboardEntry": return "%pos%. %user% (%points% %unit%)";
            case "mrMsgPointsUnit": return "Pkt";
            case "mrMsgPermissionDenied": return "❌ %user%, du hast keine Berechtigung für diesen Befehl! (Nur Moderatoren/Broadcaster)";
            case "mrMsgSystemInitialized": return "✅ Rangsystem \"%system%\" initialisiert.";
            case "mrMsgSystemReset": return "✅ Rangsystem \"%system%\" wurde zurückgesetzt (%count% User geleert).";
            case "mrMsgSystemResetConfirm": return "⚠️ @%user%: Rangsystem \"%system%\" (%count% User) wirklich komplett zurücksetzen? Bestätige innerhalb von %seconds%s mit \"!resetRank confirm\" oder brich mit \"!resetRank cancel\" ab.";
            case "mrMsgSystemResetFailed": return "❌ Zurücksetzen des Rangsystems \"%system%\" fehlgeschlagen. Details im Streamer.bot-Log.";
            case "mrMsgSystemResetCancelled": return "ℹ️ Zurücksetzen des Rangsystems \"%system%\" wurde abgebrochen.";
            case "mrMsgSystemResetNoPending": return "ℹ️ Keine aktive Reset-Anfrage vorhanden oder die Bestätigungszeit ist abgelaufen.";
            case "mrMsgSystemResetUsage": return "ℹ️ Verwendung: !resetRank <System> | Bestätigen: !resetRank confirm | Abbrechen: !resetRank cancel";
            case "mrMsgExportSuccess": return "✅ Export für \"%system%\" gespeichert (%filePath%).";
            case "mrMsgImportSuccess": return "✅ Import für \"%system%\" abgeschlossen.";
            case "mrMsgUpdateAvailable": return "🔔 Multirank-Update verfügbar! Aktuell: v%currentVersion% → Neu: v%latestVersion% | %url%";
            case "mrMsgUpdateUpToDate": return "✅ Multirank ist auf dem neuesten Stand (v%currentVersion%).";
            case "mrMsgUpdateCheckFailed": return "⚠️ Update-Prüfung fehlgeschlagen (aktuell: v%currentVersion%). Details im Streamer.bot-Log.";
            case "mrMsgUpdateDenied": return "❌ %user%, nur der Broadcaster darf den Update-Check ausführen!";
            case "mrMsgUpdateDownloadSuccess": return "📦 Update v%latestVersion% gespeichert (%filePath%) & in die Zwischenablage kopiert! In Streamer.bot: Import → Strg+V → Import.";
            case "mrMsgUpdateDownloadFileOnly": return "📦 Update v%latestVersion% gespeichert unter: %filePath% (Inhalt kopieren → Streamer.bot → Import).";
            case "mrMsgUpdateDownloadFailed": return "❌ Download von Update v%latestVersion% fehlgeschlagen. Details im Streamer.bot-Log.";
            case "mrMsgUpdateDownloadDenied": return "❌ %user%, nur der Broadcaster darf das Update herunterladen!";
            default: return "";
        }
    }

    private string GetMessagesEn(string key)
    {
        switch (key)
        {
            case "mrMsgNoRank": return "No Rank";
            case "mrMsgMaxRank": return "Max";
            case "mrMsgUserRank": return "@%targetUser%, you have %currentPoints% points and rank \"%currentRank%\" (%system%). %pointsNeeded% more points needed for \"%nextRank%\".";
            case "mrMsgUserRankMax": return "@%targetUser%, you have %currentPoints% points and reached the highest rank \"%currentRank%\" (%system%)!";
            case "mrMsgSystemNotFound": return "⚠️ Rank system \"%system%\" has not been initialized yet.";
            case "mrMsgPointsSet": return "✅ Points for %targetUser% in \"%system%\" have been set to %points%.";
            case "mrMsgPointsReset": return "✅ Points for %targetUser% in \"%system%\" have been reset.";
            case "mrMsgPointsAdded": return "✅ Added +%amount% points for %targetUser% in \"%system%\"! Current: %points%.";
            case "mrMsgPointsRemoved": return "✅ Removed %amount% points from %targetUser% in \"%system%\"! Current: %points%.";
            case "mrMsgPointsRemovedReset": return "✅ Removed %amount% points from %targetUser% in \"%system%\"! Current: 0 (reset).";
            case "mrMsgMissingTargetUser": return "❌ %user%, please specify a target user!";
            case "mrMsgInvalidPoints": return "❌ %user%, please provide a valid number of points!";
            case "mrMsgLeaderboardHeader": return "🏆 Top %top% (%system%): %entries%";
            case "mrMsgLeaderboardEmpty": return "ℹ️ No leaderboard data available for \"%system%\" yet.";
            case "mrMsgLeaderboardEntry": return "%pos%. %user% (%points% %unit%)";
            case "mrMsgPointsUnit": return "pts";
            case "mrMsgPermissionDenied": return "❌ %user%, you don't have permission to use this command! (Moderators/Broadcaster only)";
            case "mrMsgSystemInitialized": return "✅ Rank system \"%system%\" initialized.";
            case "mrMsgSystemReset": return "✅ Rank system \"%system%\" has been reset (%count% user(s) cleared).";
            case "mrMsgSystemResetConfirm": return "⚠️ @%user%: Really reset rank system \"%system%\" (%count% user(s))? Confirm within %seconds%s using \"!resetRank confirm\" or abort with \"!resetRank cancel\".";
            case "mrMsgSystemResetFailed": return "❌ Failed to reset rank system \"%system%\". Check Streamer.bot logs for details.";
            case "mrMsgSystemResetCancelled": return "ℹ️ Reset of rank system \"%system%\" was cancelled.";
            case "mrMsgSystemResetNoPending": return "ℹ️ No pending reset request found or the confirmation has expired.";
            case "mrMsgSystemResetUsage": return "ℹ️ Usage: !resetRank <System> | Confirm: !resetRank confirm | Cancel: !resetRank cancel";
            case "mrMsgExportSuccess": return "✅ Export for \"%system%\" saved (%filePath%).";
            case "mrMsgImportSuccess": return "✅ Import for \"%system%\" completed.";
            case "mrMsgUpdateAvailable": return "🔔 Multirank update available! Current: v%currentVersion% → Latest: v%latestVersion% | %url%";
            case "mrMsgUpdateUpToDate": return "✅ Multirank is up to date (v%currentVersion%).";
            case "mrMsgUpdateCheckFailed": return "⚠️ Update check failed (current: v%currentVersion%). Check Streamer.bot logs for details.";
            case "mrMsgUpdateDenied": return "❌ %user%, only the broadcaster can run the update check!";
            case "mrMsgUpdateDownloadSuccess": return "📦 Update v%latestVersion% saved (%filePath%) & copied to clipboard! In Streamer.bot: Import → Ctrl+V → Import.";
            case "mrMsgUpdateDownloadFileOnly": return "📦 Update v%latestVersion% saved to: %filePath% (copy contents → Streamer.bot → Import).";
            case "mrMsgUpdateDownloadFailed": return "❌ Failed to download update v%latestVersion%. Check Streamer.bot logs for details.";
            case "mrMsgUpdateDownloadDenied": return "❌ %user%, only the broadcaster can download updates!";
            default: return GetMessagesDe(key);
        }
    }

    private string GetMessagesEs(string key)
    {
        switch (key)
        {
            case "mrMsgNoRank": return "Sin rango";
            case "mrMsgMaxRank": return "Máx";
            case "mrMsgUserRank": return "@%targetUser%, tienes %currentPoints% puntos y el rango \"%currentRank%\" (%system%). Faltan %pointsNeeded% puntos para \"%nextRank%\".";
            case "mrMsgUserRankMax": return "@%targetUser%, tienes %currentPoints% puntos y alcanzaste el rango máximo \"%currentRank%\" (%system%)!";
            case "mrMsgSystemNotFound": return "⚠️ El sistema de rangos \"%system%\" aún no ha sido inicializado.";
            case "mrMsgPointsSet": return "✅ Los puntos de %targetUser% en \"%system%\" se establecieron en %points%.";
            case "mrMsgPointsReset": return "✅ Los puntos de %targetUser% en \"%system%\" han sido restablecidos.";
            case "mrMsgPointsAdded": return "✅ ¡Se añadieron +%amount% puntos a %targetUser% en \"%system%\"! Total: %points%.";
            case "mrMsgPointsRemoved": return "✅ ¡Se restaron %amount% puntos a %targetUser% en \"%system%\"! Total: %points%.";
            case "mrMsgPointsRemovedReset": return "✅ ¡Se restaron %amount% puntos a %targetUser% en \"%system%\"! Total: 0 (restablecido).";
            case "mrMsgMissingTargetUser": return "❌ %user%, ¡por favor indica un usuario objetivo!";
            case "mrMsgInvalidPoints": return "❌ %user%, ¡por favor indica una cantidad válida de puntos!";
            case "mrMsgLeaderboardHeader": return "🏆 Top %top% (%system%): %entries%";
            case "mrMsgLeaderboardEmpty": return "ℹ️ Aún no hay datos de clasificación para \"%system%\".";
            case "mrMsgLeaderboardEntry": return "%pos%. %user% (%points% %unit%)";
            case "mrMsgPointsUnit": return "pts";
            case "mrMsgPermissionDenied": return "❌ %user%, no tienes permiso para usar este comando. (Solo Moderadores/Broadcaster)";
            case "mrMsgSystemInitialized": return "✅ Sistema de rangos \"%system%\" inicializado.";
            case "mrMsgSystemReset": return "✅ El sistema de rangos \"%system%\" ha sido restablecido (%count% usuario(s) borrados).";
            case "mrMsgSystemResetConfirm": return "⚠️ @%user%: ¿Restablecer por completo el sistema \"%system%\" (%count% usuario(s))? Confirma en %seconds%s con \"!resetRank confirm\" o cancela con \"!resetRank cancel\".";
            case "mrMsgSystemResetFailed": return "❌ Error al restablecer el sistema de rangos \"%system%\". Revisa el registro de Streamer.bot.";
            case "mrMsgSystemResetCancelled": return "ℹ️ El restablecimiento del sistema \"%system%\" fue cancelado.";
            case "mrMsgSystemResetNoPending": return "ℹ️ No hay ninguna solicitud de restablecimiento pendiente o ha expirado.";
            case "mrMsgSystemResetUsage": return "ℹ️ Uso: !resetRank <Sistema> | Confirmar: !resetRank confirm | Cancelar: !resetRank cancel";
            case "mrMsgExportSuccess": return "✅ Exportación para \"%system%\" guardada (%filePath%).";
            case "mrMsgImportSuccess": return "✅ Importación para \"%system%\" completada.";
            case "mrMsgUpdateAvailable": return "🔔 ¡Actualización de Multirank disponible! Actual: v%currentVersion% → Nueva: v%latestVersion% | %url%";
            case "mrMsgUpdateUpToDate": return "✅ Multirank está actualizado (v%currentVersion%).";
            case "mrMsgUpdateCheckFailed": return "⚠️ Error al comprobar actualizaciones (actual: v%currentVersion%). Revisa el registro de Streamer.bot.";
            case "mrMsgUpdateDenied": return "❌ %user%, ¡solo el broadcaster puede comprobar actualizaciones!";
            case "mrMsgUpdateDownloadSuccess": return "📦 ¡Actualización v%latestVersion% guardada (%filePath%) y copiada al portapapeles! En Streamer.bot: Import → Ctrl+V → Import.";
            case "mrMsgUpdateDownloadFileOnly": return "📦 Actualización v%latestVersion% guardada en: %filePath% (copia el contenido → Streamer.bot → Import).";
            case "mrMsgUpdateDownloadFailed": return "❌ Error al descargar la actualización v%latestVersion%. Revisa el registro de Streamer.bot.";
            case "mrMsgUpdateDownloadDenied": return "❌ %user%, ¡solo el broadcaster puede descargar actualizaciones!";
            default: return GetMessagesEn(key);
        }
    }

    private string GetMessagesFr(string key)
    {
        switch (key)
        {
            case "mrMsgNoRank": return "Aucun rang";
            case "mrMsgMaxRank": return "Max";
            case "mrMsgUserRank": return "@%targetUser%, vous avez %currentPoints% points et le rang \"%currentRank%\" (%system%). Il vous manque %pointsNeeded% points pour \"%nextRank%\".";
            case "mrMsgUserRankMax": return "@%targetUser%, vous avez %currentPoints% points et avez atteint le rang maximum \"%currentRank%\" (%system%) !";
            case "mrMsgSystemNotFound": return "⚠️ Le système de rangs \"%system%\" n'est pas encore initialisé.";
            case "mrMsgPointsSet": return "✅ Les points de %targetUser% dans \"%system%\" ont été définis à %points%.";
            case "mrMsgPointsReset": return "✅ Les points de %targetUser% dans \"%system%\" ont été réinitialisés.";
            case "mrMsgPointsAdded": return "✅ +%amount% point(s) ajouté(s) pour %targetUser% dans \"%system%\" ! Total : %points%.";
            case "mrMsgPointsRemoved": return "✅ %amount% point(s) retiré(s) à %targetUser% dans \"%system%\" ! Total : %points%.";
            case "mrMsgPointsRemovedReset": return "✅ %amount% point(s) retiré(s) à %targetUser% dans \"%system%\" ! Total : 0 (réinitialisé).";
            case "mrMsgMissingTargetUser": return "❌ %user%, veuillez indiquer un utilisateur cible !";
            case "mrMsgInvalidPoints": return "❌ %user%, veuillez indiquer un nombre de points valide !";
            case "mrMsgLeaderboardHeader": return "🏆 Top %top% (%system%) : %entries%";
            case "mrMsgLeaderboardEmpty": return "ℹ️ Aucune donnée de classement disponible pour \"%system%\" pour le moment.";
            case "mrMsgLeaderboardEntry": return "%pos%. %user% (%points% %unit%)";
            case "mrMsgPointsUnit": return "pts";
            case "mrMsgPermissionDenied": return "❌ %user%, vous n'avez pas la permission d'utiliser cette commande ! (Modérateurs/Broadcaster uniquement)";
            case "mrMsgSystemInitialized": return "✅ Système de rangs \"%system%\" initialisé.";
            case "mrMsgSystemReset": return "✅ Le système de rangs \"%system%\" a été réinitialisé (%count% utilisateur(s) effacé(s)).";
            case "mrMsgSystemResetConfirm": return "⚠️ @%user% : Réinitialiser complètement \"%system%\" (%count% utilisateur(s)) ? Confirmez dans %seconds%s avec \"!resetRank confirm\" ou annulez avec \"!resetRank cancel\".";
            case "mrMsgSystemResetFailed": return "❌ Échec de la réinitialisation du système \"%system%\". Voir les logs Streamer.bot.";
            case "mrMsgSystemResetCancelled": return "ℹ️ La réinitialisation du système \"%system%\" a été annulée.";
            case "mrMsgSystemResetNoPending": return "ℹ️ Aucune demande de réinitialisation en attente ou le délai a expiré.";
            case "mrMsgSystemResetUsage": return "ℹ️ Utilisation : !resetRank <Système> | Confirmer : !resetRank confirm | Annuler : !resetRank cancel";
            case "mrMsgExportSuccess": return "✅ Export pour \"%system%\" enregistré (%filePath%).";
            case "mrMsgImportSuccess": return "✅ Import pour \"%system%\" terminé.";
            case "mrMsgUpdateAvailable": return "🔔 Mise à jour Multirank disponible ! Actuelle : v%currentVersion% → Nouvelle : v%latestVersion% | %url%";
            case "mrMsgUpdateUpToDate": return "✅ Multirank est à jour (v%currentVersion%).";
            case "mrMsgUpdateCheckFailed": return "⚠️ Échec de la vérification de mise à jour (actuelle : v%currentVersion%). Voir les logs Streamer.bot.";
            case "mrMsgUpdateDenied": return "❌ %user%, seul le broadcaster peut vérifier les mises à jour !";
            case "mrMsgUpdateDownloadSuccess": return "📦 Mise à jour v%latestVersion% enregistrée (%filePath%) et copiée dans le presse-papiers ! Streamer.bot : Import → Ctrl+V → Import.";
            case "mrMsgUpdateDownloadFileOnly": return "📦 Mise à jour v%latestVersion% enregistrée dans : %filePath% (copiez le contenu → Streamer.bot → Import).";
            case "mrMsgUpdateDownloadFailed": return "❌ Échec du téléchargement de la mise à jour v%latestVersion%. Voir les logs Streamer.bot.";
            case "mrMsgUpdateDownloadDenied": return "❌ %user%, seul le broadcaster peut télécharger les mises à jour !";
            default: return GetMessagesEn(key);
        }
    }

    private string GetMessagesPtBr(string key)
    {
        switch (key)
        {
            case "mrMsgNoRank": return "Sem ranque";
            case "mrMsgMaxRank": return "Máx";
            case "mrMsgUserRank": return "@%targetUser%, você tem %currentPoints% pontos e o ranque \"%currentRank%\" (%system%). Faltam %pointsNeeded% pontos para \"%nextRank%\".";
            case "mrMsgUserRankMax": return "@%targetUser%, você tem %currentPoints% pontos e atingiu o ranque máximo \"%currentRank%\" (%system%)!";
            case "mrMsgSystemNotFound": return "⚠️ O sistema de ranques \"%system%\" ainda não foi inicializado.";
            case "mrMsgPointsSet": return "✅ Os pontos de %targetUser% em \"%system%\" foram definidos para %points%.";
            case "mrMsgPointsReset": return "✅ Os pontos de %targetUser% em \"%system%\" foram zerados.";
            case "mrMsgPointsAdded": return "✅ +%amount% ponto(s) adicionado(s) para %targetUser% em \"%system%\"! Total: %points%.";
            case "mrMsgPointsRemoved": return "✅ %amount% ponto(s) removido(s) de %targetUser% em \"%system%\"! Total: %points%.";
            case "mrMsgPointsRemovedReset": return "✅ %amount% ponto(s) removido(s) de %targetUser% em \"%system%\"! Total: 0 (zerado).";
            case "mrMsgMissingTargetUser": return "❌ %user%, informe um usuário alvo!";
            case "mrMsgInvalidPoints": return "❌ %user%, informe uma quantidade válida de pontos!";
            case "mrMsgLeaderboardHeader": return "🏆 Top %top% (%system%): %entries%";
            case "mrMsgLeaderboardEmpty": return "ℹ️ Ainda não há dados de ranking para \"%system%\".";
            case "mrMsgLeaderboardEntry": return "%pos%. %user% (%points% %unit%)";
            case "mrMsgPointsUnit": return "pts";
            case "mrMsgPermissionDenied": return "❌ %user%, você não tem permissão para usar este comando! (Apenas Moderadores/Broadcaster)";
            case "mrMsgSystemInitialized": return "✅ Sistema de ranques \"%system%\" inicializado.";
            case "mrMsgSystemReset": return "✅ O sistema de ranques \"%system%\" foi redefinido (%count% usuário(s) limpo(s)).";
            case "mrMsgSystemResetConfirm": return "⚠️ @%user%: Redefinir completamente o sistema \"%system%\" (%count% usuário(s))? Confirme em %seconds%s com \"!resetRank confirm\" ou cancele com \"!resetRank cancel\".";
            case "mrMsgSystemResetFailed": return "❌ Falha ao redefinir o sistema de ranques \"%system%\". Veja os logs do Streamer.bot.";
            case "mrMsgSystemResetCancelled": return "ℹ️ A redefinição do sistema \"%system%\" foi cancelada.";
            case "mrMsgSystemResetNoPending": return "ℹ️ Nenhuma solicitação de redefinição pendente ou o tempo expirou.";
            case "mrMsgSystemResetUsage": return "ℹ️ Uso: !resetRank <Sistema> | Confirmar: !resetRank confirm | Cancelar: !resetRank cancel";
            case "mrMsgExportSuccess": return "✅ Exportação para \"%system%\" salva (%filePath%).";
            case "mrMsgImportSuccess": return "✅ Importação para \"%system%\" concluída.";
            case "mrMsgUpdateAvailable": return "🔔 Atualização de Multirank disponível! Atual: v%currentVersion% → Nova: v%latestVersion% | %url%";
            case "mrMsgUpdateUpToDate": return "✅ Multirank está atualizado (v%currentVersion%).";
            case "mrMsgUpdateCheckFailed": return "⚠️ Falha ao verificar atualizações (atual: v%currentVersion%). Veja os logs do Streamer.bot.";
            case "mrMsgUpdateDenied": return "❌ %user%, apenas o broadcaster pode verificar atualizações!";
            case "mrMsgUpdateDownloadSuccess": return "📦 Atualização v%latestVersion% salva (%filePath%) e copiada para a área de transferência! Streamer.bot: Import → Ctrl+V → Import.";
            case "mrMsgUpdateDownloadFileOnly": return "📦 Atualização v%latestVersion% salva em: %filePath% (copie o conteúdo → Streamer.bot → Import).";
            case "mrMsgUpdateDownloadFailed": return "❌ Falha ao baixar a atualização v%latestVersion%. Veja os logs do Streamer.bot.";
            case "mrMsgUpdateDownloadDenied": return "❌ %user%, apenas o broadcaster pode baixar atualizações!";
            default: return GetMessagesEn(key);
        }
    }

    private string GetMessagesTr(string key)
    {
        switch (key)
        {
            case "mrMsgNoRank": return "Rütbe Yok";
            case "mrMsgMaxRank": return "Maks";
            case "mrMsgUserRank": return "@%targetUser%, %currentPoints% puanın ve \"%currentRank%\" rütben var (%system%). \"%nextRank%\" için %pointsNeeded% puan daha gerekiyor.";
            case "mrMsgUserRankMax": return "@%targetUser%, %currentPoints% puanla en yüksek \"%currentRank%\" rütbesine ulaştın (%system%)!";
            case "mrMsgSystemNotFound": return "⚠️ \"%system%\" rütbe sistemi henüz başlatılmadı.";
            case "mrMsgPointsSet": return "✅ %targetUser% kullanıcısının \"%system%\" puanı %points% olarak ayarlandı.";
            case "mrMsgPointsReset": return "✅ %targetUser% kullanıcısının \"%system%\" puanı sıfırlandı.";
            case "mrMsgPointsAdded": return "✅ %targetUser% için \"%system%\" sisteminde +%amount% puan eklendi! Güncel: %points%.";
            case "mrMsgPointsRemoved": return "✅ %targetUser% kullanıcısından \"%system%\" sisteminde %amount% puan düşüldü! Güncel: %points%.";
            case "mrMsgPointsRemovedReset": return "✅ %targetUser% kullanıcısından \"%system%\" sisteminde %amount% puan düşüldü! Güncel: 0 (sıfırlandı).";
            case "mrMsgMissingTargetUser": return "❌ %user%, lütfen bir hedef kullanıcı belirtin!";
            case "mrMsgInvalidPoints": return "❌ %user%, lütfen geçerli bir puan sayısı girin!";
            case "mrMsgLeaderboardHeader": return "🏆 İlk %top% (%system%): %entries%";
            case "mrMsgLeaderboardEmpty": return "ℹ️ \"%system%\" için henüz liderlik tablosu verisi yok.";
            case "mrMsgLeaderboardEntry": return "%pos%. %user% (%points% %unit%)";
            case "mrMsgPointsUnit": return "puan";
            case "mrMsgPermissionDenied": return "❌ %user%, bu komutu kullanma yetkiniz yok! (Sadece Moderatörler/Yayıncı)";
            case "mrMsgSystemInitialized": return "✅ \"%system%\" rütbe sistemi başlatıldı.";
            case "mrMsgSystemReset": return "✅ \"%system%\" rütbe sistemi sıfırlandı (%count% kullanıcı temizlendi).";
            case "mrMsgSystemResetConfirm": return "⚠️ @%user%: \"%system%\" rütbe sistemi (%count% kullanıcı) tamamen sıfırlansın mı? %seconds% sn içinde \"!resetRank confirm\" ile onaylayın veya \"!resetRank cancel\" ile iptal edin.";
            case "mrMsgSystemResetFailed": return "❌ \"%system%\" rütbe sistemi sıfırlanamadı. Ayrıntılar için Streamer.bot loglarını kontrol edin.";
            case "mrMsgSystemResetCancelled": return "ℹ️ \"%system%\" rütbe sistemini sıfırlama işlemi iptal edildi.";
            case "mrMsgSystemResetNoPending": return "ℹ️ Bekleyen sıfırlama isteği yok veya onay süresi doldu.";
            case "mrMsgSystemResetUsage": return "ℹ️ Kullanım: !resetRank <Sistem> | Onayla: !resetRank confirm | İptal: !resetRank cancel";
            case "mrMsgExportSuccess": return "✅ \"%system%\" dışa aktarımı kaydedildi (%filePath%).";
            case "mrMsgImportSuccess": return "✅ \"%system%\" içe aktarımı tamamlandı.";
            case "mrMsgUpdateAvailable": return "🔔 Multirank güncellemesi mevcut! Mevcut: v%currentVersion% → Yeni: v%latestVersion% | %url%";
            case "mrMsgUpdateUpToDate": return "✅ Multirank güncel (v%currentVersion%).";
            case "mrMsgUpdateCheckFailed": return "⚠️ Güncelleme kontrolü başarısız (mevcut: v%currentVersion%). Streamer.bot loglarını kontrol edin.";
            case "mrMsgUpdateDenied": return "❌ %user%, güncelleme kontrolünü sadece yayıncı çalıştırabilir!";
            case "mrMsgUpdateDownloadSuccess": return "📦 v%latestVersion% güncellemesi kaydedildi (%filePath%) ve panoya kopyalandı! Streamer.bot: Import → Ctrl+V → Import.";
            case "mrMsgUpdateDownloadFileOnly": return "📦 v%latestVersion% güncellemesi şuraya kaydedildi: %filePath% (içeriği kopyala → Streamer.bot → Import).";
            case "mrMsgUpdateDownloadFailed": return "❌ v%latestVersion% güncellemesi indirilemedi. Streamer.bot loglarını kontrol edin.";
            case "mrMsgUpdateDownloadDenied": return "❌ %user%, güncellemeleri sadece yayıncı indirebilir!";
            default: return GetMessagesEn(key);
        }
    }

    private string GetMessagesNl(string key)
    {
        switch (key)
        {
            case "mrMsgNoRank": return "Geen rang";
            case "mrMsgMaxRank": return "Max";
            case "mrMsgUserRank": return "@%targetUser%, je hebt %currentPoints% punten en rang \"%currentRank%\" (%system%). Nog %pointsNeeded% punten nodig voor \"%nextRank%\".";
            case "mrMsgUserRankMax": return "@%targetUser%, je hebt %currentPoints% punten en de hoogste rang \"%currentRank%\" (%system%) bereikt!";
            case "mrMsgSystemNotFound": return "⚠️ Rangsysteem \"%system%\" is nog niet geïnitialiseerd.";
            case "mrMsgPointsSet": return "✅ Punten voor %targetUser% in \"%system%\" zijn ingesteld op %points%.";
            case "mrMsgPointsReset": return "✅ Punten voor %targetUser% in \"%system%\" zijn gereset.";
            case "mrMsgPointsAdded": return "✅ +%amount% punt(en) toegevoegd voor %targetUser% in \"%system%\"! Huidig: %points%.";
            case "mrMsgPointsRemoved": return "✅ %amount% punt(en) afgetrokken bij %targetUser% in \"%system%\"! Huidig: %points%.";
            case "mrMsgPointsRemovedReset": return "✅ %amount% punt(en) afgetrokken bij %targetUser% in \"%system%\"! Huidig: 0 (gereset).";
            case "mrMsgMissingTargetUser": return "❌ %user%, geef een doelgebruiker op!";
            case "mrMsgInvalidPoints": return "❌ %user%, geef een geldig aantal punten op!";
            case "mrMsgLeaderboardHeader": return "🏆 Top %top% (%system%): %entries%";
            case "mrMsgLeaderboardEmpty": return "ℹ️ Nog geen ranglijstgegevens beschikbaar voor \"%system%\".";
            case "mrMsgLeaderboardEntry": return "%pos%. %user% (%points% %unit%)";
            case "mrMsgPointsUnit": return "ptn";
            case "mrMsgPermissionDenied": return "❌ %user%, je hebt geen rechten voor dit commando! (Alleen Moderators/Broadcaster)";
            case "mrMsgSystemInitialized": return "✅ Rangsysteem \"%system%\" geïnitialiseerd.";
            case "mrMsgSystemReset": return "✅ Rangsysteem \"%system%\" is gereset (%count% gebruiker(s) gewist).";
            case "mrMsgSystemResetConfirm": return "⚠️ @%user%: Rangsysteem \"%system%\" (%count% gebruiker(s)) echt volledig resetten? Bevestig binnen %seconds%s met \"!resetRank confirm\" of annuleer met \"!resetRank cancel\".";
            case "mrMsgSystemResetFailed": return "❌ Resetten van rangsysteem \"%system%\" mislukt. Controleer de Streamer.bot-logs.";
            case "mrMsgSystemResetCancelled": return "ℹ️ Resetten van rangsysteem \"%system%\" is geannuleerd.";
            case "mrMsgSystemResetNoPending": return "ℹ️ Geen actief resetverzoek gevonden of de bevestigingstijd is verlopen.";
            case "mrMsgSystemResetUsage": return "ℹ️ Gebruik: !resetRank <Systeem> | Bevestigen: !resetRank confirm | Annuleren: !resetRank cancel";
            case "mrMsgExportSuccess": return "✅ Export voor \"%system%\" opgeslagen (%filePath%).";
            case "mrMsgImportSuccess": return "✅ Import voor \"%system%\" voltooid.";
            case "mrMsgUpdateAvailable": return "🔔 Multirank-update beschikbaar! Huidig: v%currentVersion% → Nieuw: v%latestVersion% | %url%";
            case "mrMsgUpdateUpToDate": return "✅ Multirank is up-to-date (v%currentVersion%).";
            case "mrMsgUpdateCheckFailed": return "⚠️ Update-controle mislukt (huidig: v%currentVersion%). Controleer de Streamer.bot-logs.";
            case "mrMsgUpdateDenied": return "❌ %user%, alleen de broadcaster mag op updates controleren!";
            case "mrMsgUpdateDownloadSuccess": return "📦 Update v%latestVersion% opgeslagen (%filePath%) & naar klembord gekopieerd! Streamer.bot: Import → Ctrl+V → Import.";
            case "mrMsgUpdateDownloadFileOnly": return "📦 Update v%latestVersion% opgeslagen in: %filePath% (kopieer inhoud → Streamer.bot → Import).";
            case "mrMsgUpdateDownloadFailed": return "❌ Downloaden van update v%latestVersion% mislukt. Controleer de Streamer.bot-logs.";
            case "mrMsgUpdateDownloadDenied": return "❌ %user%, alleen de broadcaster mag updates downloaden!";
            default: return GetMessagesEn(key);
        }
    }

    private string GetMessagesPl(string key)
    {
        switch (key)
        {
            case "mrMsgNoRank": return "Brak rangi";
            case "mrMsgMaxRank": return "Maks";
            case "mrMsgUserRank": return "@%targetUser%, masz %currentPoints% pkt i rangę \"%currentRank%\" (%system%). Brakuje %pointsNeeded% pkt do rangi \"%nextRank%\".";
            case "mrMsgUserRankMax": return "@%targetUser%, masz %currentPoints% pkt i osiągnąłeś najwyższą rangę \"%currentRank%\" (%system%)!";
            case "mrMsgSystemNotFound": return "⚠️ System rang \"%system%\" nie został jeszcze zainicjalizowany.";
            case "mrMsgPointsSet": return "✅ Punkty użytkownika %targetUser% w systemie \"%system%\" ustawiono na %points%.";
            case "mrMsgPointsReset": return "✅ Punkty użytkownika %targetUser% w systemie \"%system%\" zostały zresetowane.";
            case "mrMsgPointsAdded": return "✅ Dodano +%amount% pkt dla %targetUser% w systemie \"%system%\"! Aktualnie: %points%.";
            case "mrMsgPointsRemoved": return "✅ Odjęto %amount% pkt użytkownikowi %targetUser% w systemie \"%system%\"! Aktualnie: %points%.";
            case "mrMsgPointsRemovedReset": return "✅ Odjęto %amount% pkt użytkownikowi %targetUser% w systemie \"%system%\"! Aktualnie: 0 (zresetowano).";
            case "mrMsgMissingTargetUser": return "❌ %user%, podaj docelowego użytkownika!";
            case "mrMsgInvalidPoints": return "❌ %user%, podaj prawidłową liczbę punktów!";
            case "mrMsgLeaderboardHeader": return "🏆 Top %top% (%system%): %entries%";
            case "mrMsgLeaderboardEmpty": return "ℹ️ Brak jeszcze danych rankingu dla \"%system%\".";
            case "mrMsgLeaderboardEntry": return "%pos%. %user% (%points% %unit%)";
            case "mrMsgPointsUnit": return "pkt";
            case "mrMsgPermissionDenied": return "❌ %user%, nie masz uprawnień do użycia tej komendy! (Tylko Moderatorzy/Streamer)";
            case "mrMsgSystemInitialized": return "✅ System rang \"%system%\" został zainicjalizowany.";
            case "mrMsgSystemReset": return "✅ System rang \"%system%\" został zresetowany (wyczyszczono %count% użytk.).";
            case "mrMsgSystemResetConfirm": return "⚠️ @%user%: Czy na pewno całkowicie zresetować system \"%system%\" (%count% użytk.)? Potwierdź w ciągu %seconds%s wpisując \"!resetRank confirm\" lub anuluj przez \"!resetRank cancel\".";
            case "mrMsgSystemResetFailed": return "❌ Nie udało się zresetować systemu rang \"%system%\". Sprawdź logi Streamer.bot.";
            case "mrMsgSystemResetCancelled": return "ℹ️ Resetowanie systemu rang \"%system%\" zostało anulowane.";
            case "mrMsgSystemResetNoPending": return "ℹ️ Brak oczekującego żądania resetu lub czas potwierdzenia wygasł.";
            case "mrMsgSystemResetUsage": return "ℹ️ Użycie: !resetRank <System> | Potwierdź: !resetRank confirm | Anuluj: !resetRank cancel";
            case "mrMsgExportSuccess": return "✅ Eksport dla \"%system%\" zapisany (%filePath%).";
            case "mrMsgImportSuccess": return "✅ Import dla \"%system%\" zakończony.";
            case "mrMsgUpdateAvailable": return "🔔 Dostępna aktualizacja Multirank! Obecna: v%currentVersion% → Nowa: v%latestVersion% | %url%";
            case "mrMsgUpdateUpToDate": return "✅ Multirank jest aktualny (v%currentVersion%).";
            case "mrMsgUpdateCheckFailed": return "⚠️ Sprawdzanie aktualizacji nie powiodło się (obecna: v%currentVersion%). Sprawdź logi Streamer.bot.";
            case "mrMsgUpdateDenied": return "❌ %user%, tylko streamer może sprawdzać aktualizacje!";
            case "mrMsgUpdateDownloadSuccess": return "📦 Aktualizacja v%latestVersion% zapisana (%filePath%) i skopiowana do schowka! Streamer.bot: Import → Ctrl+V → Import.";
            case "mrMsgUpdateDownloadFileOnly": return "📦 Aktualizacja v%latestVersion% zapisana w: %filePath% (skopiuj zawartość → Streamer.bot → Import).";
            case "mrMsgUpdateDownloadFailed": return "❌ Pobieranie aktualizacji v%latestVersion% nie powiodło się. Sprawdź logi Streamer.bot.";
            case "mrMsgUpdateDownloadDenied": return "❌ %user%, tylko streamer może pobierać aktualizacje!";
            default: return GetMessagesEn(key);
        }
    }

    // =========================================================================
    // NATIVE WPF + XAML DARK-MODE SETTINGS GUI
    // =========================================================================
    public bool OpenSettingsGui()
    {
        try
        {
            lock (GuiLock)
            {
                if (ActiveSettingsWindow != null)
                {
                    try
                    {
                        Window existing = ActiveSettingsWindow;
                        existing.Dispatcher.Invoke(new Action(delegate
                        {
                            if (existing.WindowState == WindowState.Minimized)
                                existing.WindowState = WindowState.Normal;
                            existing.Activate();
                            existing.Topmost = true;
                            existing.Topmost = false;
                            existing.Focus();
                        }));
                        return true;
                    }
                    catch
                    {
                        ActiveSettingsWindow = null;
                    }
                }
            }

            Thread guiThread = new Thread(RunSettingsGuiThread);
            guiThread.SetApartmentState(ApartmentState.STA);
            guiThread.IsBackground = true;
            guiThread.Start();
            return true;
        }
        catch (Exception ex)
        {
            CPH.LogError(LogTag + " Error in OpenSettingsGui: " + SanitizeLogText(ex.Message));
            return false;
        }
    }

    private static void EnableDarkTitleBar(Window win)
    {
        try
        {
            IntPtr hwnd = new WindowInteropHelper(win).Handle;
            if (hwnd == IntPtr.Zero) return;
            int useDark = 1;
            if (DwmSetWindowAttribute(hwnd, 20, ref useDark, sizeof(int)) != 0)
                DwmSetWindowAttribute(hwnd, 19, ref useDark, sizeof(int));
        }
        catch { }
    }

    private static ImageSource CreatePluginIcon()
    {
        try
        {
            DrawingVisual dv = new DrawingVisual();
            using (DrawingContext dc = dv.RenderOpen())
            {
                LinearGradientBrush bg = new LinearGradientBrush(
                    (Color)ColorConverter.ConvertFromString("#772CE8"),
                    (Color)ColorConverter.ConvertFromString("#A970FF"),
                    45.0);
                dc.DrawRoundedRectangle(bg, null, new Rect(1, 1, 30, 30), 7, 7);

                // Stylized Rank Crown / Trophy bars
                SolidColorBrush gold = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FBBF24"));
                dc.DrawRoundedRectangle(gold, null, new Rect(7, 17, 4, 8), 1.5, 1.5);
                dc.DrawRoundedRectangle(gold, null, new Rect(14, 11, 4, 14), 1.5, 1.5);
                dc.DrawRoundedRectangle(gold, null, new Rect(21, 14, 4, 11), 1.5, 1.5);
                dc.DrawEllipse(Brushes.White, null, new Point(16, 7.5), 2.2, 2.2);
            }
            RenderTargetBitmap rtb = new RenderTargetBitmap(32, 32, 96, 96, PixelFormats.Pbgra32);
            rtb.Render(dv);
            rtb.Freeze();
            return rtb;
        }
        catch
        {
            return null;
        }
    }

    private static SolidColorBrush BrushFromHex(string hex)
    {
        try
        {
            var b = new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));
            b.Freeze();
            return b;
        }
        catch
        {
            return Brushes.White;
        }
    }

    private void RunSettingsGuiThread()
    {
        Window win = null;
        DispatcherTimer liveTimer = null;
        bool isWindowClosed = false;

        try
        {
            EnsurePluginDirectoryAndReadmeLink();
            MultirankSettings current = GetSettings();
            MultirankSettings working = JsonConvert.DeserializeObject<MultirankSettings>(JsonConvert.SerializeObject(current)) ?? new MultirankSettings();
            NormalizeSettings(working);

            win = (Window)XamlReader.Parse(SETTINGS_XAML);
            win.Icon = CreatePluginIcon();
            win.SourceInitialized += delegate { EnableDarkTitleBar(win); };
            string currentUiLang = ResolveGuiLanguage(working.Language);
            Action<string> applyGuiLanguage = null;

            lock (GuiLock) { ActiveSettingsWindow = win; }

            // Header badges
            var txtVerBadge = (TextBlock)win.FindName("TxtVerBadge");
            var bdChanBadge = (Border)win.FindName("BdChanBadge");
            var txtChanBadge = (TextBlock)win.FindName("TxtChanBadge");
            txtVerBadge.Text = "v" + ScriptVersion;

            // Nav buttons & Tab panels (6-Tab Schema)
            var navBtns = new Button[]
            {
                (Button)win.FindName("NavBtn0"),
                (Button)win.FindName("NavBtn1"),
                (Button)win.FindName("NavBtn2"),
                (Button)win.FindName("NavBtn3"),
                (Button)win.FindName("NavBtn4"),
                (Button)win.FindName("NavBtn5")
            };
            var tabPanels = new UIElement[]
            {
                (UIElement)win.FindName("TabPanel0"),
                (UIElement)win.FindName("TabPanel1"),
                (UIElement)win.FindName("TabPanel2"),
                (UIElement)win.FindName("TabPanel3"),
                (UIElement)win.FindName("TabPanel4"),
                (UIElement)win.FindName("TabPanel5")
            };

            Action onChangelogTabSelected = null;

            Action<int> selectTab = delegate (int idx)
            {
                for (int i = 0; i < tabPanels.Length; i++)
                {
                    tabPanels[i].Visibility = (i == idx) ? Visibility.Visible : Visibility.Collapsed;
                    navBtns[i].Foreground = (i == idx) ? BrushFromHex("#FFFFFF") : BrushFromHex("#9A9AB0");
                    navBtns[i].BorderBrush = (i == idx) ? BrushFromHex("#9146FF") : Brushes.Transparent;
                }
                if (idx == 5 && onChangelogTabSelected != null)
                    onChangelogTabSelected();
            };

            for (int i = 0; i < navBtns.Length; i++)
            {
                int capturedIdx = i;
                navBtns[i].Click += delegate { selectTab(capturedIdx); };
            }

            // Footer controls
            var txtFooterStatus = (TextBlock)win.FindName("TxtFooterStatus");
            var btnDefaults = (Button)win.FindName("BtnDefaults");
            var btnSave = (Button)win.FindName("BtnSave");
            var btnCancel = (Button)win.FindName("BtnCancel");

            // Tab 1: Allgemein
            var chkSendChat = (CheckBox)win.FindName("ChkSendChat");
            var txtBotGroup = (TextBox)win.FindName("TxtBotGroup");
            var txtBackupFolder = (TextBox)win.FindName("TxtBackupFolder");
            var chkDebug = (CheckBox)win.FindName("ChkDebug");

            chkSendChat.IsChecked = working.SendChatResponses;
            txtBotGroup.Text = working.BotGroupName ?? "";
            txtBackupFolder.Text = working.BackupFolder ?? "";
            chkDebug.IsChecked = working.Debug;

            // Tab 2: Multi-Abfragen
            var lstMultiPresets = (ListBox)win.FindName("LstMultiPresets");
            var btnMultiAdd = (Button)win.FindName("BtnMultiAdd");
            var btnMultiDelete = (Button)win.FindName("BtnMultiDelete");
            var txtMultiDefaultDelay = (TextBox)win.FindName("TxtMultiDefaultDelay");
            var chkMultiDefaultSkipEmpty = (CheckBox)win.FindName("ChkMultiDefaultSkipEmpty");
            var txtMultiName = (TextBox)win.FindName("TxtMultiName");
            var txtMultiSystems = (TextBox)win.FindName("TxtMultiSystems");
            var txtMultiTopPlaces = (TextBox)win.FindName("TxtMultiTopPlaces");
            var txtMultiDelayMs = (TextBox)win.FindName("TxtMultiDelayMs");
            var chkMultiSkipEmpty = (CheckBox)win.FindName("ChkMultiSkipEmpty");
            var chkMultiSendChat = (CheckBox)win.FindName("ChkMultiSendChat");
            var txtMultiUsageHint = (TextBlock)win.FindName("TxtMultiUsageHint");

            txtMultiDefaultDelay.Text = working.MultiDefaultDelayMs.ToString(CultureInfo.InvariantCulture);
            chkMultiDefaultSkipEmpty.IsChecked = working.MultiDefaultSkipEmpty;

            bool suppressMultiChange = false;

            Action updateMultiUsageHint = delegate
            {
                int idx = lstMultiPresets.SelectedIndex;
                if (idx < 0 || idx >= working.MultiPresets.Count)
                {
                    txtMultiUsageHint.Text = "Kein Preset ausgewählt.";
                    return;
                }
                MultiQueryPreset p = working.MultiPresets[idx];
                List<string> parsed = ParseSystemNames(p.Systems);
                string firstSuffix = SanitizeArgKeySuffix(parsed[0]);
                string pName = string.IsNullOrWhiteSpace(p.Name) ? "default" : p.Name.Trim();
                txtMultiUsageHint.Text =
                    "Streamer.bot Action-Argument:  multiPreset = " + pName + "\n" +
                    "Methoden:  getMultiLeaderboard  |  GetMultiUserRank  |  GetMultiUserRankSilent\n" +
                    "Aktive Systeme (" + parsed.Count + "):  " + string.Join(" → ", parsed.ToArray()) + "\n" +
                    "Beispiel-Variablen:  %leaderboardOutput_" + firstSuffix + "%  |  %currentRank_" + firstSuffix + "%";
            };

            Action<int> refreshMultiPresetList = delegate (int selectIndex)
            {
                suppressMultiChange = true;
                lstMultiPresets.Items.Clear();
                for (int i = 0; i < working.MultiPresets.Count; i++)
                {
                    MultiQueryPreset p = working.MultiPresets[i];
                    string label = string.IsNullOrWhiteSpace(p.Name) ? ("preset_" + (i + 1)) : p.Name.Trim();
                    lstMultiPresets.Items.Add(label);
                }
                if (lstMultiPresets.Items.Count > 0)
                {
                    if (selectIndex < 0) selectIndex = 0;
                    if (selectIndex >= lstMultiPresets.Items.Count) selectIndex = lstMultiPresets.Items.Count - 1;
                    lstMultiPresets.SelectedIndex = selectIndex;
                }
                suppressMultiChange = false;
            };

            Action loadSelectedMultiPreset = delegate
            {
                int idx = lstMultiPresets.SelectedIndex;
                if (idx < 0 || idx >= working.MultiPresets.Count) return;
                MultiQueryPreset p = working.MultiPresets[idx];
                suppressMultiChange = true;
                txtMultiName.Text = p.Name ?? "";
                txtMultiSystems.Text = p.Systems ?? "";
                txtMultiTopPlaces.Text = p.TopPlaces.ToString(CultureInfo.InvariantCulture);
                txtMultiDelayMs.Text = p.DelayMs.ToString(CultureInfo.InvariantCulture);
                chkMultiSkipEmpty.IsChecked = p.SkipEmpty;
                chkMultiSendChat.IsChecked = p.SendChat;
                btnMultiDelete.IsEnabled = working.MultiPresets.Count > 1;
                suppressMultiChange = false;
                updateMultiUsageHint();
            };

            Action saveCurrentMultiPresetFields = delegate
            {
                if (suppressMultiChange) return;
                int idx = lstMultiPresets.SelectedIndex;
                if (idx < 0 || idx >= working.MultiPresets.Count) return;
                MultiQueryPreset p = working.MultiPresets[idx];
                p.Name = (txtMultiName.Text ?? "").Trim();
                p.Systems = txtMultiSystems.Text ?? "";
                if (int.TryParse((txtMultiTopPlaces.Text ?? "").Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsedTop))
                {
                    if (parsedTop < 1) parsedTop = 1;
                    if (parsedTop > MaxTopPlaces) parsedTop = MaxTopPlaces;
                    p.TopPlaces = parsedTop;
                }
                if (int.TryParse((txtMultiDelayMs.Text ?? "").Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsedDelay))
                {
                    if (parsedDelay < 0) parsedDelay = 0;
                    if (parsedDelay > MaxMultiDelayMs) parsedDelay = MaxMultiDelayMs;
                    p.DelayMs = parsedDelay;
                }
                p.SkipEmpty = chkMultiSkipEmpty.IsChecked == true;
                p.SendChat = chkMultiSendChat.IsChecked == true;

                string displayName = string.IsNullOrWhiteSpace(p.Name) ? ("preset_" + (idx + 1)) : p.Name;
                if (idx < lstMultiPresets.Items.Count && !string.Equals(lstMultiPresets.Items[idx] as string, displayName, StringComparison.Ordinal))
                {
                    suppressMultiChange = true;
                    lstMultiPresets.Items[idx] = displayName;
                    lstMultiPresets.SelectedIndex = idx;
                    suppressMultiChange = false;
                }
                updateMultiUsageHint();
            };

            lstMultiPresets.SelectionChanged += delegate
            {
                if (!suppressMultiChange)
                    loadSelectedMultiPreset();
            };
            txtMultiName.TextChanged += delegate { saveCurrentMultiPresetFields(); };
            txtMultiSystems.TextChanged += delegate { saveCurrentMultiPresetFields(); };
            txtMultiTopPlaces.TextChanged += delegate { saveCurrentMultiPresetFields(); };
            txtMultiDelayMs.TextChanged += delegate { saveCurrentMultiPresetFields(); };
            chkMultiSkipEmpty.Checked += delegate { saveCurrentMultiPresetFields(); };
            chkMultiSkipEmpty.Unchecked += delegate { saveCurrentMultiPresetFields(); };
            chkMultiSendChat.Checked += delegate { saveCurrentMultiPresetFields(); };
            chkMultiSendChat.Unchecked += delegate { saveCurrentMultiPresetFields(); };

            btnMultiAdd.Click += delegate
            {
                int num = working.MultiPresets.Count + 1;
                string newName = "preset_" + num.ToString(CultureInfo.InvariantCulture);
                var existing = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                for (int i = 0; i < working.MultiPresets.Count; i++)
                    existing.Add(working.MultiPresets[i].Name ?? "");
                while (existing.Contains(newName))
                {
                    num++;
                    newName = "preset_" + num.ToString(CultureInfo.InvariantCulture);
                }

                int defDelay = working.MultiDefaultDelayMs;
                if (int.TryParse((txtMultiDefaultDelay.Text ?? "").Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsedDefDelay))
                {
                    if (parsedDefDelay < 0) parsedDefDelay = 0;
                    if (parsedDefDelay > MaxMultiDelayMs) parsedDefDelay = MaxMultiDelayMs;
                    defDelay = parsedDefDelay;
                }

                working.MultiPresets.Add(new MultiQueryPreset
                {
                    Name = newName,
                    Systems = "Zelda, Giveaway",
                    TopPlaces = 10,
                    DelayMs = defDelay,
                    SkipEmpty = chkMultiDefaultSkipEmpty.IsChecked == true,
                    SendChat = true
                });
                refreshMultiPresetList(working.MultiPresets.Count - 1);
                loadSelectedMultiPreset();
                txtFooterStatus.Text = "Neues Multi-Abfrage-Preset '" + newName + "' hinzugefügt (noch nicht gespeichert).";
            };

            btnMultiDelete.Click += delegate
            {
                if (working.MultiPresets.Count <= 1) return;
                int idx = lstMultiPresets.SelectedIndex;
                if (idx < 0 || idx >= working.MultiPresets.Count) return;
                string removedName = working.MultiPresets[idx].Name;
                working.MultiPresets.RemoveAt(idx);
                refreshMultiPresetList(idx > 0 ? idx - 1 : 0);
                loadSelectedMultiPreset();
                txtFooterStatus.Text = "Preset '" + removedName + "' entfernt (Änderungen mit Speichern übernehmen).";
            };

            refreshMultiPresetList(0);
            loadSelectedMultiPreset();

            // Tab 2 Sub-Navigation (Rangsysteme / Multi-Abfragen) & Rangsystem-Manager
            var tab2SubBtns = new Button[]
            {
                (Button)win.FindName("Tab2SubBtn0"),
                (Button)win.FindName("Tab2SubBtn1")
            };
            var tab2SubPanels = new UIElement[]
            {
                (UIElement)win.FindName("Tab2SubPanel0"),
                (UIElement)win.FindName("Tab2SubPanel1")
            };

            Action<int> selectTab2Sub = delegate (int subIdx)
            {
                for (int i = 0; i < tab2SubPanels.Length; i++)
                {
                    if (tab2SubPanels[i] != null)
                        tab2SubPanels[i].Visibility = (i == subIdx) ? Visibility.Visible : Visibility.Collapsed;
                    if (tab2SubBtns[i] != null)
                    {
                        tab2SubBtns[i].Background = (i == subIdx)
                            ? new SolidColorBrush(Color.FromRgb(145, 70, 255))
                            : new SolidColorBrush(Color.FromRgb(39, 39, 51));
                        tab2SubBtns[i].BorderBrush = (i == subIdx)
                            ? new SolidColorBrush(Color.FromRgb(169, 112, 255))
                            : new SolidColorBrush(Color.FromRgb(60, 60, 78));
                        tab2SubBtns[i].Foreground = (i == subIdx)
                            ? Brushes.White
                            : new SolidColorBrush(Color.FromRgb(232, 232, 244));
                    }
                }
            };
            for (int i = 0; i < tab2SubBtns.Length; i++)
            {
                int capturedSub = i;
                if (tab2SubBtns[i] != null)
                    tab2SubBtns[i].Click += delegate { selectTab2Sub(capturedSub); };
            }
            selectTab2Sub(0);

            var btnRankSysNew = (Button)win.FindName("BtnRankSysNew");
            var btnRankSysScan = (Button)win.FindName("BtnRankSysScan");
            var txtRankDiscover = (TextBox)win.FindName("TxtRankDiscover");
            var btnRankDiscover = (Button)win.FindName("BtnRankDiscover");
            var lstRankSystems = (ListBox)win.FindName("LstRankSystems");
            var txtRankSysStats = (TextBlock)win.FindName("TxtRankSysStats");
            var txtRankSysName = (TextBox)win.FindName("TxtRankSysName");
            var txtRankTimerPts = (TextBox)win.FindName("TxtRankTimerPts");
            var txtRankCmdRank = (TextBox)win.FindName("TxtRankCmdRank");
            var txtRankCmdLb = (TextBox)win.FindName("TxtRankCmdLb");
            var txtRankCmdAdd = (TextBox)win.FindName("TxtRankCmdAdd");
            var txtRankCmdSet = (TextBox)win.FindName("TxtRankCmdSet");
            var chkRankCmdsEnabled = (CheckBox)win.FindName("ChkRankCmdsEnabled");
            var chkRankIncludeTimer = (CheckBox)win.FindName("ChkRankIncludeTimer");
            var txtRankDefs = (TextBox)win.FindName("TxtRankDefs");
            var txtRankActionStatus = (TextBlock)win.FindName("TxtRankActionStatus");
            var btnRankSaveLive = (Button)win.FindName("BtnRankSaveLive");
            var btnRankExportSb = (Button)win.FindName("BtnRankExportSb");
            var btnRankOpenExports = (Button)win.FindName("BtnRankOpenExports");
            var btnRankDelete = (Button)win.FindName("BtnRankDelete");

            List<string> discoveredRankSystems = new List<string>();
            bool suppressRankSysEvents = false;
            bool autoFillRankCmds = false;

            Func<string, string> makeCmdSlug = delegate (string rawName)
            {
                var sbSlug = new StringBuilder();
                string s = (rawName ?? "").Trim();
                for (int i = 0; i < s.Length; i++)
                {
                    char c = s[i];
                    if ((c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9'))
                        sbSlug.Append(char.ToLowerInvariant(c));
                }
                return sbSlug.Length > 0 ? sbSlug.ToString() : "rank";
            };

            Action<string> fillDefaultRankCommands = delegate (string sysName)
            {
                string slug = makeCmdSlug(sysName);
                string capSlug = slug.Length > 0 ? char.ToUpperInvariant(slug[0]) + slug.Substring(1) : "Rank";
                suppressRankSysEvents = true;
                txtRankCmdRank.Text = "!" + slug;
                txtRankCmdLb.Text = "!top10" + slug;
                txtRankCmdAdd.Text = "!add" + capSlug;
                txtRankCmdSet.Text = "!set" + capSlug;
                suppressRankSysEvents = false;
            };

            Action<string> loadRankSystemIntoEditor = delegate (string sysName)
            {
                suppressRankSysEvents = true;
                autoFillRankCmds = false;
                txtRankSysName.Text = sysName ?? "";
                int rCount, lbCount;
                bool existsLive = TryProbeRankSystem(sysName, out rCount, out lbCount);
                List<RankData> ranks = LoadRankDefinitionsForSystem(sysName);
                txtRankDefs.Text = FormatRankDefinitionsText(ranks);
                txtRankTimerPts.Text = "1";
                chkRankCmdsEnabled.IsChecked = true;
                chkRankIncludeTimer.IsChecked = false;
                txtRankSysStats.Text = existsLive
                    ? (rCount + " Ränge • " + lbCount + " Leaderboard-Einträge (live)")
                    : "Noch nicht in Streamer.bot initialisiert";
                suppressRankSysEvents = false;
                fillDefaultRankCommands(sysName);
            };

            Action<string> refreshRankSystemsList = delegate (string selectName)
            {
                suppressRankSysEvents = true;
                discoveredRankSystems = GetKnownSystems(working);
                lstRankSystems.Items.Clear();
                int selectIdx = -1;
                for (int i = 0; i < discoveredRankSystems.Count; i++)
                {
                    string sys = discoveredRankSystems[i];
                    int rCount, lbCount;
                    bool existsLive = TryProbeRankSystem(sys, out rCount, out lbCount);
                    string badge = existsLive
                        ? (" [" + rCount + " Ränge, " + lbCount + " LB]")
                        : " [neu]";
                    lstRankSystems.Items.Add(sys + badge);
                    if (!string.IsNullOrEmpty(selectName) && string.Equals(sys, selectName, StringComparison.OrdinalIgnoreCase))
                        selectIdx = i;
                }
                if (selectIdx < 0 && discoveredRankSystems.Count > 0)
                    selectIdx = 0;
                if (selectIdx >= 0)
                    lstRankSystems.SelectedIndex = selectIdx;
                suppressRankSysEvents = false;

                if (selectIdx >= 0 && selectIdx < discoveredRankSystems.Count)
                {
                    loadRankSystemIntoEditor(discoveredRankSystems[selectIdx]);
                }
                else
                {
                    suppressRankSysEvents = true;
                    txtRankSysName.Text = "";
                    txtRankDefs.Text = "";
                    txtRankSysStats.Text = "Kein Rangsystem vorhanden — klicke auf '➕ Neu' oder importiere ein System.";
                    suppressRankSysEvents = false;
                }
            };

            lstRankSystems.SelectionChanged += delegate
            {
                if (suppressRankSysEvents) return;
                int idx = lstRankSystems.SelectedIndex;
                if (idx >= 0 && idx < discoveredRankSystems.Count)
                    loadRankSystemIntoEditor(discoveredRankSystems[idx]);
            };

            txtRankSysName.TextChanged += delegate
            {
                if (suppressRankSysEvents || !autoFillRankCmds) return;
                fillDefaultRankCommands(txtRankSysName.Text);
            };
            txtRankCmdRank.TextChanged += delegate { if (!suppressRankSysEvents) autoFillRankCmds = false; };
            txtRankCmdLb.TextChanged += delegate { if (!suppressRankSysEvents) autoFillRankCmds = false; };
            txtRankCmdAdd.TextChanged += delegate { if (!suppressRankSysEvents) autoFillRankCmds = false; };
            txtRankCmdSet.TextChanged += delegate { if (!suppressRankSysEvents) autoFillRankCmds = false; };

            btnRankSysNew.Click += delegate
            {
                suppressRankSysEvents = true;
                lstRankSystems.SelectedIndex = -1;
                txtRankSysName.Text = "NeuesSystem";
                txtRankDefs.Text = "Einsteiger;0\r\nFortgeschritten;10\r\nProfi;50";
                txtRankTimerPts.Text = "1";
                chkRankCmdsEnabled.IsChecked = true;
                chkRankIncludeTimer.IsChecked = false;
                txtRankSysStats.Text = "Neues Rangsystem (noch nicht gespeichert)";
                suppressRankSysEvents = false;
                autoFillRankCmds = true;
                fillDefaultRankCommands("NeuesSystem");
                txtRankActionStatus.Text = "Name, Commands und Ränge anpassen → dann 'Ränge live speichern' oder '.sb-Paket erstellen & kopieren'.";
                txtRankSysName.Focus();
                txtRankSysName.SelectAll();
            };

            btnRankSysScan.Click += delegate
            {
                string currentName = (txtRankSysName.Text ?? "").Trim();
                refreshRankSystemsList(currentName);
                txtFooterStatus.Text = "🔄 " + discoveredRankSystems.Count + " Rangsystem(e) erkannt.";
            };

            btnRankDiscover.Click += delegate
            {
                string probeName = (txtRankDiscover.Text ?? "").Trim();
                if (!IsValidRankSystemName(probeName))
                {
                    txtRankActionStatus.Text = "⚠️ Ungültiger Systemname (nur Buchstaben, Ziffern, Leerzeichen, _ und -).";
                    return;
                }
                int rCount, lbCount;
                bool exists = TryProbeRankSystem(probeName, out rCount, out lbCount);
                if (exists)
                {
                    lock (StateLock) { RegisterKnownSystemUnsafe(probeName); }
                    txtRankDiscover.Text = "";
                    refreshRankSystemsList(probeName);
                    txtRankActionStatus.Text = "✅ System '" + probeName + "' gefunden (" + rCount + " Ränge, " + lbCount + " LB-Einträge) & aufgenommen!";
                    txtFooterStatus.Text = "✅ Rangsystem '" + probeName + "' erkannt und hinzugefügt.";
                }
                else
                {
                    txtRankActionStatus.Text = "ℹ️ Kein bestehendes System '" + probeName + "' in Streamer.bot gefunden. Klicke auf '➕ Neu', um es anzulegen.";
                }
            };

            btnRankSaveLive.Click += delegate
            {
                string sysName = (txtRankSysName.Text ?? "").Trim();
                if (!IsValidRankSystemName(sysName))
                {
                    txtRankActionStatus.Text = "⚠️ Ungültiger Rangsystem-Name (max. 48 Zeichen: A-Z, 0-9, _, -, Leerzeichen).";
                    return;
                }
                List<RankData> parsedRanks;
                string parseErr;
                if (!ParseRankDefinitionsText(txtRankDefs.Text, out parsedRanks, out parseErr))
                {
                    txtRankActionStatus.Text = "⚠️ " + parseErr;
                    return;
                }
                SaveRankDefinitionsForSystem(sysName, parsedRanks);
                refreshRankSystemsList(sysName);
                txtRankActionStatus.Text = "✅ Rangsystem '" + sysName + "' mit " + parsedRanks.Count + " Rang/Rängen live in Streamer.bot gespeichert!";
                txtFooterStatus.Text = "✅ Live gespeichert: " + sysName + " (" + parsedRanks.Count + " Ränge)";
            };

            if (btnRankDelete != null)
            {
                btnRankDelete.Click += delegate
                {
                    string sysName = (txtRankSysName.Text ?? "").Trim();
                    if (!IsValidRankSystemName(sysName))
                    {
                        txtRankActionStatus.Text = "⚠️ Bitte zuerst ein gültiges Rangsystem auswählen oder eingeben.";
                        return;
                    }

                    bool isInit;
                    int rCount, uCount;
                    InspectRankSystem(sysName, out isInit, out rCount, out uCount);

                    MessageBoxResult confirm = MessageBox.Show(
                        win,
                        "Rangsystem '" + sysName + "' wirklich aus Streamer.bot löschen?\r\n\r\n" +
                        "Gefunden: " + rCount + " Rang/Ränge, " + uCount + " User mit Punkten/Leaderboard-Eintrag.\r\n\r\n" +
                        "• JA = Rangsystem KOMPLETT löschen (inkl. aller User-Punkte & Leaderboard)\r\n" +
                        "• NEIN = Nur Rang-Definitionen & Leaderboard löschen (User-Punkte behalten)\r\n" +
                        "• ABBRECHEN = Nichts löschen\r\n\r\n" +
                        "Hinweis: Zugehörige Actions/Commands in Streamer.bot bleiben unberührt und können dort bei Bedarf entfernt werden.",
                        "Rangsystem löschen — " + sysName,
                        MessageBoxButton.YesNoCancel,
                        MessageBoxImage.Warning);

                    if (confirm == MessageBoxResult.Cancel)
                        return;

                    bool deletePoints = (confirm == MessageBoxResult.Yes);
                    int clearedUsers;
                    string delErr;
                    if (DeleteRankSystem(sysName, deletePoints, out clearedUsers, out delErr))
                    {
                        refreshRankSystemsList("");
                        txtRankActionStatus.Text = deletePoints
                            ? "🗑️ Rangsystem '" + sysName + "' inkl. " + clearedUsers + " User-Punkteeinträgen gelöscht."
                            : "🗑️ Rang-Definitionen & Leaderboard von '" + sysName + "' gelöscht (User-Punkte behalten).";
                        txtFooterStatus.Text = "🗑️ Rangsystem '" + sysName + "' gelöscht.";
                    }
                    else
                    {
                        txtRankActionStatus.Text = "❌ Löschen fehlgeschlagen: " + delErr;
                    }
                };
            }

            btnRankExportSb.Click += delegate
            {
                string sysName = (txtRankSysName.Text ?? "").Trim();
                if (!IsValidRankSystemName(sysName))
                {
                    txtRankActionStatus.Text = "⚠️ Ungültiger Rangsystem-Name (max. 48 Zeichen: A-Z, 0-9, _, -, Leerzeichen).";
                    return;
                }
                List<RankData> parsedRanks;
                string parseErr;
                if (!ParseRankDefinitionsText(txtRankDefs.Text, out parsedRanks, out parseErr))
                {
                    txtRankActionStatus.Text = "⚠️ " + parseErr;
                    return;
                }
                int timerPts = 1;
                if (!int.TryParse((txtRankTimerPts.Text ?? "").Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out timerPts) || timerPts < 1)
                    timerPts = 1;

                try
                {
                    SaveRankDefinitionsForSystem(sysName, parsedRanks);

                    var cfg = new RankSystemExportConfig
                    {
                        SystemName = sysName,
                        Ranks = parsedRanks,
                        CmdUserRank = (txtRankCmdRank.Text ?? "").Trim(),
                        CmdLeaderboard = (txtRankCmdLb.Text ?? "").Trim(),
                        CmdAddPoints = (txtRankCmdAdd.Text ?? "").Trim(),
                        CmdSetPoints = (txtRankCmdSet.Text ?? "").Trim(),
                        CommandsEnabled = chkRankCmdsEnabled.IsChecked == true,
                        IncludeTimer = chkRankIncludeTimer.IsChecked == true,
                        TimerPointsPerTick = timerPts,
                        TopPlaces = 10
                    };

                    string sbString = BuildRankSystemSbExport(cfg);
                    string exportDir = GetExportsDirectory();
                    Directory.CreateDirectory(exportDir);
                    string exportFile = Path.Combine(exportDir, sysName + ".sb");
                    File.WriteAllText(exportFile, sbString, Encoding.ASCII);

                    bool copied = TryCopyToClipboard(sbString);
                    refreshRankSystemsList(sysName);

                    string clipNote = copied
                        ? " & in die Zwischenablage kopiert! Jetzt in Streamer.bot: Import → Strg+V → Import."
                        : " (Datei öffnen & Inhalt in Streamer.bot → Import einfügen).";
                    txtRankActionStatus.Text = "📦 Paket für '[sbot_multirank] Multirank - " + sysName + "' gespeichert (" + exportFile + ")" + clipNote;
                    txtFooterStatus.Text = "📦 .sb-Paket erstellt: " + sysName + ".sb" + (copied ? " (Zwischenablage bereit!)" : "");
                }
                catch (Exception ex)
                {
                    txtRankActionStatus.Text = "❌ Export fehlgeschlagen: " + SanitizeLogText(ex.Message);
                }
            };

            btnRankOpenExports.Click += delegate
            {
                try
                {
                    string exportDir = GetExportsDirectory();
                    Directory.CreateDirectory(exportDir);
                    Process.Start("explorer.exe", exportDir);
                }
                catch (Exception ex)
                {
                    txtFooterStatus.Text = "⚠️ Ordner konnte nicht geöffnet werden: " + SanitizeLogText(ex.Message);
                }
            };

            refreshRankSystemsList(null);

            // Tab 3: Sprache & Texte
            var cmbLang = (ComboBox)win.FindName("CmbLang");
            var btnCopyTemplate = (Button)win.FindName("BtnCopyTemplate");
            var lstMsgKeys = (ListBox)win.FindName("LstMsgKeys");
            var txtMsgEditor = (TextBox)win.FindName("TxtMsgEditor");
            var txtMsgPreview = (TextBlock)win.FindName("TxtMsgPreview");
            var pnlTokens = (WrapPanel)win.FindName("PnlTokens");

            string[] langCodes = new string[] { "de", "en", "es", "fr", "pt-br", "tr", "nl", "pl", "custom" };
            string[] langLabels = new string[]
            {
                "🇩🇪 Deutsch (de)",
                "🇬🇧 English (en)",
                "🇪🇸 Español (es)",
                "🇫🇷 Français (fr)",
                "🇧🇷 Português (pt-br)",
                "🇹🇷 Türkçe (tr)",
                "🇳🇱 Nederlands (nl)",
                "🇵🇱 Polski (pl)",
                "✏️ Benutzerdefiniert (custom)"
            };
            for (int i = 0; i < langCodes.Length; i++)
            {
                cmbLang.Items.Add(new ComboBoxItem { Content = langLabels[i], Tag = langCodes[i] });
                if (string.Equals(langCodes[i], working.Language, StringComparison.OrdinalIgnoreCase))
                    cmbLang.SelectedIndex = i;
            }
            if (cmbLang.SelectedIndex < 0) cmbLang.SelectedIndex = 0;

            for (int i = 0; i < CustomMessageKeys.Length; i++)
                lstMsgKeys.Items.Add(CustomMessageKeys[i]);

            Func<string> getSelectedLangCode = delegate
            {
                var item = cmbLang.SelectedItem as ComboBoxItem;
                return item != null && item.Tag != null ? item.Tag.ToString() : "de";
            };

            bool suppressEditorChange = false;
            Action updatePreview = delegate
            {
                string raw = txtMsgEditor.Text ?? "";
                string preview = raw
                    .Replace("%user%", "NEoShadow02")
                    .Replace("%rank%", "Gold III")
                    .Replace("%points%", "1250")
                    .Replace("%nextRank%", "Platin I")
                    .Replace("%pointsNeeded%", "250")
                    .Replace("%system%", "Giveaway")
                    .Replace("%unit%", "Punkte")
                    .Replace("%place%", "1")
                    .Replace("%count%", "42")
                    .Replace("%seconds%", ResetConfirmTimeoutSeconds.ToString(CultureInfo.InvariantCulture))
                    .Replace("%currentVersion%", ScriptVersion)
                    .Replace("%latestVersion%", "2.1.0")
                    .Replace("%filePath%", "plugins\\sbot_multirank\\updates\\2.1.0\\update.sb")
                    .Replace("%url%", GitHubReleasesFallbackUrl);
                txtMsgPreview.Text = preview;
            };

            Action loadSelectedMessage = delegate
            {
                string key = lstMsgKeys.SelectedItem as string;
                if (string.IsNullOrEmpty(key)) return;
                string langCode = getSelectedLangCode();
                bool isCustom = string.Equals(langCode, "custom", StringComparison.OrdinalIgnoreCase);

                suppressEditorChange = true;
                if (isCustom)
                {
                    if (working.CustomMessages.TryGetValue(key, out string val) && !string.IsNullOrEmpty(val))
                        txtMsgEditor.Text = val;
                    else
                        txtMsgEditor.Text = GetBuiltInMessage(key, "en");
                    txtMsgEditor.IsReadOnly = false;
                }
                else
                {
                    txtMsgEditor.Text = GetBuiltInMessage(key, langCode);
                    txtMsgEditor.IsReadOnly = true;
                }
                suppressEditorChange = false;
                updatePreview();
            };

            cmbLang.SelectionChanged += delegate
            {
                working.Language = getSelectedLangCode();
                if (applyGuiLanguage != null) applyGuiLanguage(working.Language);
                loadSelectedMessage();
            };

            lstMsgKeys.SelectionChanged += delegate { loadSelectedMessage(); };

            txtMsgEditor.TextChanged += delegate
            {
                if (suppressEditorChange) return;
                string key = lstMsgKeys.SelectedItem as string;
                if (!string.IsNullOrEmpty(key) && string.Equals(getSelectedLangCode(), "custom", StringComparison.OrdinalIgnoreCase))
                    working.CustomMessages[key] = txtMsgEditor.Text ?? "";
                updatePreview();
            };

            btnCopyTemplate.Click += delegate
            {
                string srcLang = getSelectedLangCode();
                if (string.Equals(srcLang, "custom", StringComparison.OrdinalIgnoreCase)) srcLang = "en";
                for (int i = 0; i < CustomMessageKeys.Length; i++)
                    working.CustomMessages[CustomMessageKeys[i]] = GetBuiltInMessage(CustomMessageKeys[i], srcLang);
                cmbLang.SelectedIndex = langCodes.Length - 1; // custom
                loadSelectedMessage();
                txtFooterStatus.Text = UiTextFmt("lang_tpl_copied", currentUiLang, srcLang);
            };

            string[] tokens = new string[]
            {
                "%user%", "%rank%", "%points%", "%nextRank%", "%pointsNeeded%",
                "%system%", "%unit%", "%place%", "%count%", "%seconds%", "%currentVersion%", "%latestVersion%"
            };
            for (int i = 0; i < tokens.Length; i++)
            {
                string tok = tokens[i];
                var chip = new Button
                {
                    Content = tok,
                    Margin = new Thickness(0, 0, 6, 6),
                    Padding = new Thickness(8, 3, 8, 3),
                    Background = BrushFromHex("#282838"),
                    Foreground = BrushFromHex("#C49BFF"),
                    BorderBrush = BrushFromHex("#453566"),
                    BorderThickness = new Thickness(1),
                    FontFamily = new FontFamily("Consolas"),
                    FontSize = 11.5,
                    Cursor = System.Windows.Input.Cursors.Hand
                };
                chip.Click += delegate
                {
                    if (txtMsgEditor.IsReadOnly) return;
                    int caret = txtMsgEditor.CaretIndex;
                    string cur = txtMsgEditor.Text ?? "";
                    txtMsgEditor.Text = cur.Insert(caret, tok);
                    txtMsgEditor.CaretIndex = caret + tok.Length;
                    txtMsgEditor.Focus();
                };
                pnlTokens.Children.Add(chip);
            }

            if (lstMsgKeys.Items.Count > 0) lstMsgKeys.SelectedIndex = 0;

            // Tab 3: Update & Kanal (EXACT canonical 2-column layout)
            var bdChanStable = (Border)win.FindName("BdChanStable");
            var bdChanDev = (Border)win.FindName("BdChanDev");
            var rbChanStable = (RadioButton)win.FindName("RbChanStable");
            var rbChanDev = (RadioButton)win.FindName("RbChanDev");
            var chkAutoUpd = (CheckBox)win.FindName("ChkAutoUpd");
            var chkNotifyChat = (CheckBox)win.FindName("ChkNotifyChat");
            var txtTokenStatus = (TextBlock)win.FindName("TxtTokenStatus");
            var pwdGitHubToken = (PasswordBox)win.FindName("PwdGitHubToken");
            var btnSaveToken = (Button)win.FindName("BtnSaveToken");
            var btnClearToken = (Button)win.FindName("BtnClearToken");
            var bdUpdBanner = (Border)win.FindName("BdUpdBanner");
            var txtUpdBannerVer = (TextBlock)win.FindName("TxtUpdBannerVer");
            var txtUpdBannerRemote = (TextBlock)win.FindName("TxtUpdBannerRemote");
            var txtUpdBannerStatus = (TextBlock)win.FindName("TxtUpdBannerStatus");
            var btnCheckNow = (Button)win.FindName("BtnCheckNow");
            var btnDlUpdate = (Button)win.FindName("BtnDlUpdate");
            var btnRollback = (Button)win.FindName("BtnRollback");
            var btnOpenUpdDir = (Button)win.FindName("BtnOpenUpdDir");

            chkAutoUpd.IsChecked = working.CheckForUpdates;
            chkNotifyChat.IsChecked = working.UpdateNotifyChat;

            Action updateChannelUi = delegate
            {
                bool isDev = string.Equals(working.UpdateChannel, "dev", StringComparison.OrdinalIgnoreCase);
                bdChanStable.BorderBrush = isDev ? BrushFromHex("#323242") : BrushFromHex("#9146FF");
                bdChanDev.BorderBrush = isDev ? BrushFromHex("#9146FF") : BrushFromHex("#323242");
                txtChanBadge.Text = UiText(isDev ? "hdr_chan_dev" : "hdr_chan_stable", currentUiLang);
                win.Title = UiText("hdr_title", currentUiLang) + " — v" + ScriptVersion + (isDev ? " (DEV)" : " (STABLE)");
                txtChanBadge.Foreground = isDev ? BrushFromHex("#FBBF24") : BrushFromHex("#4ADE80");
                bdChanBadge.Background = isDev ? BrushFromHex("#3A2B12") : BrushFromHex("#142B20");
                bdChanBadge.BorderBrush = isDev ? BrushFromHex("#B47409") : BrushFromHex("#22C55E");
                txtUpdBannerVer.Text = "v" + ScriptVersion + (isDev ? " (DEV)" : " (STABLE)");
            };

            Action<string> styleUpdateBanner = delegate (string state)
            {
                if (state == "ok")
                {
                    bdUpdBanner.Background = BrushFromHex("#142B20");
                    bdUpdBanner.BorderBrush = BrushFromHex("#22C55E");
                    txtUpdBannerVer.Foreground = BrushFromHex("#4ADE80");
                    txtUpdBannerRemote.Foreground = BrushFromHex("#86EFAC");
                    txtUpdBannerStatus.Foreground = BrushFromHex("#D0F5E0");
                }
                else if (state == "outdated")
                {
                    bdUpdBanner.Background = BrushFromHex("#2E161B");
                    bdUpdBanner.BorderBrush = BrushFromHex("#EF4444");
                    txtUpdBannerVer.Foreground = BrushFromHex("#F87171");
                    txtUpdBannerRemote.Foreground = BrushFromHex("#FCA5A5");
                    txtUpdBannerStatus.Foreground = BrushFromHex("#FECACA");
                }
                else
                {
                    bdUpdBanner.Background = BrushFromHex("#2E2414");
                    bdUpdBanner.BorderBrush = BrushFromHex("#F59E0B");
                    txtUpdBannerVer.Foreground = BrushFromHex("#FCD34D");
                    txtUpdBannerRemote.Foreground = BrushFromHex("#FCD34D");
                    txtUpdBannerStatus.Foreground = BrushFromHex("#FDE68A");
                }
            };

            int updateCheckSeq = 0;

            Action<string, bool> runAsyncUpdateCheck = delegate (string selChan, bool showFooterStatus)
            {
                string normChan = string.Equals(selChan, "dev", StringComparison.OrdinalIgnoreCase) ? "dev" : "stable";
                int mySeq = ++updateCheckSeq;

                styleUpdateBanner("unknown");
                txtUpdBannerVer.Text = "v" + ScriptVersion + " (" + normChan.ToUpperInvariant() + ")";
                txtUpdBannerRemote.Text = UiText("upd_remote_checking", currentUiLang);
                txtUpdBannerStatus.Text = UiText("upd_status_checking", currentUiLang);
                btnCheckNow.IsEnabled = false;
                if (showFooterStatus)
                    txtFooterStatus.Text = UiText("upd_status_checking", currentUiLang);

                ThreadPool.QueueUserWorkItem(delegate
                {
                    UpdateCheckResult res;
                    try
                    {
                        res = CheckForUpdateInternal(normChan);
                    }
                    catch (Exception ex)
                    {
                        res = new UpdateCheckResult
                        {
                            Success = false,
                            Channel = normChan,
                            ErrorMessage = SanitizeLogText(ex.Message)
                        };
                    }

                    if (isWindowClosed) return;
                    try
                    {
                        win.Dispatcher.Invoke(new Action(delegate
                        {
                            if (isWindowClosed || mySeq != updateCheckSeq) return;
                            btnCheckNow.IsEnabled = true;
                            txtUpdBannerVer.Text = "v" + ScriptVersion + " (" + normChan.ToUpperInvariant() + ")";

                            if (res == null || !res.Success)
                            {
                                string errMsg = SanitizeLogText(res != null && !string.IsNullOrWhiteSpace(res.ErrorMessage) ? res.ErrorMessage : "Network/GitHub error");
                                styleUpdateBanner("unknown");
                                txtUpdBannerRemote.Text = UiText("upd_remote_unknown", currentUiLang);
                                txtUpdBannerStatus.Text = UiTextFmt("upd_status_unknown", currentUiLang, errMsg);
                                if (showFooterStatus)
                                    txtFooterStatus.Text = UiTextFmt("upd_status_unknown", currentUiLang, errMsg);
                                return;
                            }

                            string remoteRaw = (res.LatestLabel ?? "").Trim();
                            string remoteFmt = string.IsNullOrEmpty(remoteRaw)
                                ? "unbekannt"
                                : (remoteRaw.StartsWith("v", StringComparison.OrdinalIgnoreCase) || remoteRaw.StartsWith("dev-", StringComparison.OrdinalIgnoreCase)
                                    ? remoteRaw
                                    : "v" + remoteRaw);
                            string _uRemClean = (remoteFmt ?? "").Trim();
                            if (_uRemClean.StartsWith("vdev-", StringComparison.OrdinalIgnoreCase)) _uRemClean = _uRemClean.Substring(1);
                            bool _uIsDev = (rbChanDev != null && rbChanDev.IsChecked == true) || _uRemClean.StartsWith("dev-", StringComparison.OrdinalIgnoreCase);
                            if (_uIsDev)
                            {
                                string _uRemSha = _uRemClean.StartsWith("dev-", StringComparison.OrdinalIgnoreCase) ? _uRemClean.Substring(4).Trim() : ((_uRemClean.LastIndexOf('(') >= 0 && _uRemClean.LastIndexOf(')') > _uRemClean.LastIndexOf('(') + 1) ? _uRemClean.Substring(_uRemClean.LastIndexOf('(') + 1, _uRemClean.LastIndexOf(')') - _uRemClean.LastIndexOf('(') - 1).Trim() : _uRemClean); if (_uRemSha.Length > 7) _uRemSha = _uRemSha.Substring(0, 7);
                                string _uLocSha = GetGlobalStringRaw(VarInstalledDevSha);
                                if (string.IsNullOrEmpty(_uLocSha))
                                    _uLocSha = GetGlobalStringRaw(VarLastDevSha);
                                _uLocSha = ResolveInstalledDevShaWithFolderFallback(_uLocSha); string _uLocShort = _uLocSha.Length >= 7 ? _uLocSha.Substring(0, 7).ToLowerInvariant() : (_uLocSha.Length > 0 ? _uLocSha.ToLowerInvariant() : "unbekannt");
                                txtUpdBannerVer.Text = "v" + ScriptVersion + " • Commit " + _uLocShort + " (DEV)";
                                txtUpdBannerRemote.Text = "Remote-Version: v" + ScriptVersion + " • Commit " + _uRemSha + " (DEV)";
                            }
                            else
                            {
                                txtUpdBannerVer.Text = "v" + ScriptVersion + " (STABLE)";
                                txtUpdBannerRemote.Text = "Remote-Version: " + (_uRemClean == "unbekannt" || _uRemClean.StartsWith("v", StringComparison.OrdinalIgnoreCase) ? _uRemClean : ("v" + _uRemClean));
                            }

                            if (res.UpdateAvailable)
                            {
                                styleUpdateBanner("outdated");
                                txtUpdBannerStatus.Text = UiText("upd_status_outdated", currentUiLang);
                                if (showFooterStatus)
                                    txtFooterStatus.Text = UiText("upd_status_outdated", currentUiLang) + " (" + remoteFmt + ")";
                            }
                            else
                            {
                                styleUpdateBanner("ok");
                                txtUpdBannerStatus.Text = UiText("upd_status_ok", currentUiLang);
                                if (showFooterStatus)
                                    txtFooterStatus.Text = UiText("upd_status_ok", currentUiLang) + " (" + remoteFmt + ")";
                            }
                        }));
                    }
                    catch { }
                });
            };

            if (string.Equals(working.UpdateChannel, "dev", StringComparison.OrdinalIgnoreCase))
                rbChanDev.IsChecked = true;
            else
                rbChanStable.IsChecked = true;
            updateChannelUi();

            rbChanStable.Checked += delegate
            {
                working.UpdateChannel = "stable";
                updateChannelUi();
                runAsyncUpdateCheck("stable", false);
            };
            rbChanDev.Checked += delegate
            {
                working.UpdateChannel = "dev";
                updateChannelUi();
                runAsyncUpdateCheck("dev", false);
            };

            // Automatically check GitHub remote version on GUI startup (async, non-blocking)
            runAsyncUpdateCheck(working.UpdateChannel, false);

            Action refreshTokenStatus = delegate
            {
                try
                {
                    string tokenPath = Path.Combine(GetDataDirectory(), GitHubTokenFileName);
                    if (File.Exists(tokenPath))
                    {
                        string raw = File.ReadAllText(tokenPath, Encoding.UTF8).Trim();
                        if (raw.StartsWith(DpapiSecretPrefix, StringComparison.Ordinal))
                        {
                            txtTokenStatus.Text = "🔒 Gespeichert in data\\github_token.txt (Windows DPAPI verschlüsselt)";
                            txtTokenStatus.Foreground = BrushFromHex("#4ADE80");
                            return;
                        }
                        if (!string.IsNullOrEmpty(raw))
                        {
                            txtTokenStatus.Text = "⚠️ Klartext in data\\github_token.txt gefunden (wird beim Prüfen migriert)";
                            txtTokenStatus.Foreground = BrushFromHex("#FCD34D");
                            return;
                        }
                    }
                    string envTok = Environment.GetEnvironmentVariable(GitHubTokenEnvVar);
                    if (!string.IsNullOrWhiteSpace(envTok))
                    {
                        txtTokenStatus.Text = "🌐 Aktiv über Umgebungsvariable " + GitHubTokenEnvVar;
                        txtTokenStatus.Foreground = BrushFromHex("#86EFAC");
                        return;
                    }
                    txtTokenStatus.Text = "Kein Token hinterlegt (nur für private Repos oder höhere API-Limits nötig)";
                    txtTokenStatus.Foreground = BrushFromHex("#9A9AB0");
                }
                catch { }
            };
            try { GetOptionalGitHubToken(); } catch { }
            refreshTokenStatus();

            btnSaveToken.Click += delegate
            {
                string entered = StripControlChars(pwdGitHubToken.Password ?? "").Trim();
                if (string.IsNullOrEmpty(entered))
                {
                    MessageBox.Show(win, "Bitte einen gültigen GitHub-Token eingeben (oder 'Entfernen' klicken).", "GitHub-Token", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                if (SaveSecretFile(GitHubTokenFileName, entered))
                {
                    pwdGitHubToken.Password = "";
                    refreshTokenStatus();
                    txtFooterStatus.Text = "🔒 GitHub-Token DPAPI-verschlüsselt gespeichert.";
                }
                else
                {
                    MessageBox.Show(win, "Token konnte nicht gespeichert werden. Details siehe Streamer.bot-Log.", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            };

            btnClearToken.Click += delegate
            {
                if (SaveSecretFile(GitHubTokenFileName, ""))
                {
                    pwdGitHubToken.Password = "";
                    refreshTokenStatus();
                    txtFooterStatus.Text = "🗑️ GitHub-Token entfernt.";
                }
            };

            btnCheckNow.Click += delegate
            {
                runAsyncUpdateCheck(working.UpdateChannel, true);
            };

            Action saveGuiSettingsSilent = null;

            btnDlUpdate.Click += delegate
            {
                string chan = working.UpdateChannel;
                btnDlUpdate.IsEnabled = false;
                txtUpdBannerStatus.Text = "Lade update.sb (" + chan + ") herunter...";
                ThreadPool.QueueUserWorkItem(delegate
                {
                    UpdateDownloadResult res = DownloadUpdateInternal(true, false, chan, false);
                    if (isWindowClosed) return;
                    try
                    {
                        win.Dispatcher.Invoke(new Action(delegate
                        {
                            if (isWindowClosed) return;
                            btnDlUpdate.IsEnabled = true;
                            if (!res.Success)
                            {
                                styleUpdateBanner("outdated");
                                txtUpdBannerVer.Text = "v" + ScriptVersion + " (" + chan.ToUpperInvariant() + ")";
                                txtUpdBannerStatus.Text = "Download fehlgeschlagen: " + res.ErrorMessage;
                                MessageBox.Show(win, "Update-Download fehlgeschlagen:\n" + res.ErrorMessage, "Update fehlgeschlagen", MessageBoxButton.OK, MessageBoxImage.Warning);
                            }
                            else
                            {
                                if (!res.CopiedToClipboard && !string.IsNullOrEmpty(res.FilePath) && File.Exists(res.FilePath))
                                {
                                    try { Clipboard.SetText(File.ReadAllText(res.FilePath, Encoding.UTF8)); } catch { }
                                }
                                if (saveGuiSettingsSilent != null) saveGuiSettingsSilent();
                                styleUpdateBanner("ok");
                                string version = "v" + res.TargetLabel;
                                string msg = UiTextFmt("upd_dl_ready_msg", currentUiLang, version, FormatChatSafePath(res.FilePath, false));
                                txtUpdBannerVer.Text = version;
                                txtUpdBannerStatus.Text = FormatChatSafePath(res.FilePath, false);
                                MessageBox.Show(win, msg, UiText("upd_dl_ready_title", currentUiLang), MessageBoxButton.OK, MessageBoxImage.Information);
                                win.Close();
                            }
                        }));
                    }
                    catch { }
                });
            };

            btnRollback.Click += delegate
            {
                rbChanStable.IsChecked = true;
                working.UpdateChannel = "stable";
                btnRollback.IsEnabled = false;
                txtUpdBannerStatus.Text = "Lade letztes Stable-Release herunter...";
                ThreadPool.QueueUserWorkItem(delegate
                {
                    UpdateDownloadResult res = DownloadUpdateInternal(true, false, "stable", true);
                    if (isWindowClosed) return;
                    try
                    {
                        win.Dispatcher.Invoke(new Action(delegate
                        {
                            if (isWindowClosed) return;
                            btnRollback.IsEnabled = true;
                            if (!res.Success)
                            {
                                styleUpdateBanner("outdated");
                                txtUpdBannerVer.Text = "v" + ScriptVersion + " (STABLE)";
                                txtUpdBannerStatus.Text = "Rollback fehlgeschlagen: " + res.ErrorMessage;
                                MessageBox.Show(win, "Rollback fehlgeschlagen:\n" + res.ErrorMessage, "Rollback fehlgeschlagen", MessageBoxButton.OK, MessageBoxImage.Warning);
                            }
                            else
                            {
                                if (!res.CopiedToClipboard && !string.IsNullOrEmpty(res.FilePath) && File.Exists(res.FilePath))
                                {
                                    try { Clipboard.SetText(File.ReadAllText(res.FilePath, Encoding.UTF8)); } catch { }
                                }
                                if (saveGuiSettingsSilent != null) saveGuiSettingsSilent();
                                styleUpdateBanner("ok");
                                string version = "v" + res.TargetLabel;
                                string msg = UiTextFmt("upd_dl_ready_msg", currentUiLang, version, FormatChatSafePath(res.FilePath, false));
                                txtUpdBannerVer.Text = "Rollback: " + version;
                                txtUpdBannerStatus.Text = FormatChatSafePath(res.FilePath, false);
                                MessageBox.Show(win, msg, UiText("upd_rb_ready_title", currentUiLang), MessageBoxButton.OK, MessageBoxImage.Information);
                                win.Close();
                            }
                        }));
                    }
                    catch { }
                });
            };

            btnOpenUpdDir.Click += delegate
            {
                try
                {
                    string dir = GetUpdateOutputDirectory();
                    Directory.CreateDirectory(dir);
                    Process.Start(new ProcessStartInfo("explorer.exe", dir) { UseShellExecute = true });
                }
                catch { }
            };

            // Tab 4: System & Status
            var btnOpenPluginDir = (Button)win.FindName("BtnOpenPluginDir");
            var btnOpenDataDir = (Button)win.FindName("BtnOpenDataDir");
            var btnMigrate = (Button)win.FindName("BtnMigrate");
            var ellLiveDot = (System.Windows.Shapes.Ellipse)win.FindName("EllLiveDot");
            var txtLiveBadge = (TextBlock)win.FindName("TxtLiveBadge");
            var txtLiveBox = (TextBlock)win.FindName("TxtLiveBox");

            btnOpenPluginDir.Click += delegate
            {
                try
                {
                    string dir = GetPluginRootDirectory();
                    Directory.CreateDirectory(dir);
                    Process.Start(new ProcessStartInfo("explorer.exe", dir) { UseShellExecute = true });
                }
                catch { }
            };

            btnOpenDataDir.Click += delegate
            {
                try
                {
                    string dir = GetDataDirectory();
                    Directory.CreateDirectory(dir);
                    Process.Start(new ProcessStartInfo("explorer.exe", dir) { UseShellExecute = true });
                }
                catch { }
            };

            var btnOpenBackupsDir = (Button)win.FindName("BtnOpenBackupsDir");
            btnOpenBackupsDir.Click += delegate
            {
                try
                {
                    string dir = GetDefaultBackupDirectory();
                    Directory.CreateDirectory(dir);
                    Process.Start(new ProcessStartInfo("explorer.exe", dir) { UseShellExecute = true });
                }
                catch { }
            };

            btnMigrate.Click += delegate
            {
                if (!HasLegacySettings())
                {
                    MessageBox.Show(win, "Es wurden keine alten v1.0.0 Global-Variable-Einstellungen gefunden.\nDeine settings.json wurde nicht verändert.",
                        "Multirank Migration", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                MultirankSettings migrated = ReadLegacySettings();
                SaveSettingsWithBackup(migrated);
                working = migrated;
                chkSendChat.IsChecked = working.SendChatResponses;
                txtBotGroup.Text = working.BotGroupName ?? "";
                txtBackupFolder.Text = working.BackupFolder ?? "";
                chkDebug.IsChecked = working.Debug;
                chkAutoUpd.IsChecked = working.CheckForUpdates;
                chkNotifyChat.IsChecked = working.UpdateNotifyChat;
                txtFooterStatus.Text = "Legacy-Einstellungen erfolgreich in settings.json migriert!";
            };

            Action refreshLiveStatus = delegate
            {
                if (isWindowClosed) return;
                bool updAvail = string.Equals(GetGlobalStringRaw(VarUpdateAvailable), "true", StringComparison.OrdinalIgnoreCase);
                string lastChk = GetGlobalStringRaw(VarLastUpdateCheckIso);
                string latestVer = GetGlobalStringRaw(VarLatestVersion);
                ellLiveDot.Fill = updAvail ? BrushFromHex("#F59E0B") : BrushFromHex("#22C55E");
                txtLiveBadge.Text = UiText(updAvail ? "sys_badge_upd" : "sys_badge_ready", currentUiLang);
                txtLiveBadge.Foreground = updAvail ? BrushFromHex("#FBBF24") : BrushFromHex("#4ADE80");

                txtLiveBox.Text =
                    "Plugin-Version:   v" + ScriptVersion + "\n" +
                    "Update-Kanal:     " + working.UpdateChannel.ToUpperInvariant() + "\n" +
                    "Aktive Sprache:   " + working.Language + "\n" +
                    "Bot-Gruppe:       " + (string.IsNullOrEmpty(working.BotGroupName) ? "(keine)" : working.BotGroupName) + "\n" +
                    "Letzter Check:    " + (string.IsNullOrEmpty(lastChk) ? "noch nie" : lastChk) + "\n" +
                    "Neueste Version:  " + (string.IsNullOrEmpty(latestVer) ? "-" : latestVer);
            };
            refreshLiveStatus();

            liveTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            liveTimer.Tick += delegate { refreshLiveStatus(); };
            liveTimer.Start();

            // Tab 5 (Left Bottom): Rangsystem zurücksetzen (Danger Zone)
            var cmbResetSystem = (ComboBox)win.FindName("CmbResetSystem");
            var txtResetCustomSystem = (TextBox)win.FindName("TxtResetCustomSystem");
            var btnResetRefresh = (Button)win.FindName("BtnResetRefresh");
            var bdResetInfo = (Border)win.FindName("BdResetInfo");
            var txtResetInfo = (TextBlock)win.FindName("TxtResetInfo");
            var btnResetSystem = (Button)win.FindName("BtnResetSystem");

            const string CustomSystemTag = "__CUSTOM__";
            bool resetBusy = false;

            Func<string> getSelectedResetSystem = delegate
            {
                var item = cmbResetSystem.SelectedItem as ComboBoxItem;
                string tag = item != null && item.Tag != null ? item.Tag.ToString() : "";
                if (string.Equals(tag, CustomSystemTag, StringComparison.Ordinal))
                    return (txtResetCustomSystem.Text ?? "").Trim();
                return tag.Trim();
            };

            Action refreshResetInfoAsync = delegate
            {
                string target = getSelectedResetSystem();
                if (string.IsNullOrEmpty(target))
                {
                    bdResetInfo.Background = BrushFromHex("#17171E");
                    bdResetInfo.BorderBrush = BrushFromHex("#3E3E54");
                    txtResetInfo.Foreground = BrushFromHex("#9A9AB0");
                    txtResetInfo.Text = "Bitte ein Rangsystem auswählen oder eingeben.";
                    return;
                }

                txtResetInfo.Foreground = BrushFromHex("#9A9AB0");
                txtResetInfo.Text = "Prüfe System \"" + target + "\"...";

                ThreadPool.QueueUserWorkItem(delegate
                {
                    InspectRankSystem(target, out bool isInit, out int rankCount, out int userCount);
                    if (isWindowClosed) return;
                    try
                    {
                        win.Dispatcher.Invoke(new Action(delegate
                        {
                            if (isWindowClosed) return;
                            if (!string.Equals(getSelectedResetSystem(), target, StringComparison.OrdinalIgnoreCase))
                                return;

                            if (isInit)
                            {
                                bdResetInfo.Background = BrushFromHex("#142B20");
                                bdResetInfo.BorderBrush = BrushFromHex("#22C55E");
                                txtResetInfo.Foreground = BrushFromHex("#86EFAC");
                                txtResetInfo.Text = "Initialisiert (" + rankCount + " Ränge)  •  " + userCount + " User mit Punkten";
                            }
                            else if (userCount > 0)
                            {
                                bdResetInfo.Background = BrushFromHex("#2B2114");
                                bdResetInfo.BorderBrush = BrushFromHex("#F59E0B");
                                txtResetInfo.Foreground = BrushFromHex("#FCD34D");
                                txtResetInfo.Text = "Nicht initialisiert  •  " + userCount + " User mit Punkten";
                            }
                            else
                            {
                                bdResetInfo.Background = BrushFromHex("#17171E");
                                bdResetInfo.BorderBrush = BrushFromHex("#3E3E54");
                                txtResetInfo.Foreground = BrushFromHex("#9A9AB0");
                                txtResetInfo.Text = "Nicht initialisiert  •  0 User mit Punkten";
                            }
                        }));
                    }
                    catch { }
                });
            };

            Action populateResetSystems = delegate
            {
                string prev = getSelectedResetSystem();
                cmbResetSystem.Items.Clear();
                List<string> known = GetKnownSystems(working);
                int selectIdx = 0;
                for (int i = 0; i < known.Count; i++)
                {
                    cmbResetSystem.Items.Add(new ComboBoxItem { Content = known[i], Tag = known[i] });
                    if (!string.IsNullOrEmpty(prev) && string.Equals(known[i], prev, StringComparison.OrdinalIgnoreCase))
                        selectIdx = i;
                }
                cmbResetSystem.Items.Add(new ComboBoxItem { Content = "✏️ Benutzerdefiniert...", Tag = CustomSystemTag });
                cmbResetSystem.SelectedIndex = cmbResetSystem.Items.Count > 0 ? selectIdx : -1;
            };

            cmbResetSystem.SelectionChanged += delegate
            {
                var item = cmbResetSystem.SelectedItem as ComboBoxItem;
                string tag = item != null && item.Tag != null ? item.Tag.ToString() : "";
                bool isCustom = string.Equals(tag, CustomSystemTag, StringComparison.Ordinal);
                txtResetCustomSystem.Visibility = isCustom ? Visibility.Visible : Visibility.Collapsed;
                refreshResetInfoAsync();
            };

            txtResetCustomSystem.TextChanged += delegate
            {
                if (txtResetCustomSystem.Visibility == Visibility.Visible)
                    refreshResetInfoAsync();
            };

            btnResetRefresh.Click += delegate
            {
                populateResetSystems();
                refreshResetInfoAsync();
                txtFooterStatus.Text = "Rangsystem-Liste aktualisiert.";
            };

            btnResetSystem.Click += delegate
            {
                if (resetBusy) return;
                string target = getSelectedResetSystem();
                if (string.IsNullOrEmpty(target))
                {
                    MessageBox.Show(win, "Bitte wähle zuerst ein Rangsystem aus oder gib einen Systemnamen ein.",
                        "Rangsystem zurücksetzen", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                string canonical = ResolveCanonicalSystemName(target, working);
                InspectRankSystem(canonical, out bool isInit, out int rankCount, out int userCount);
                if (!isInit && userCount == 0)
                {
                    MessageBox.Show(win, "Das Rangsystem \"" + canonical + "\" ist nicht initialisiert und enthält keine gespeicherten Benutzerpunkte.",
                        "Rangsystem zurücksetzen", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                MessageBoxResult confirm = MessageBox.Show(
                    win,
                    "Möchtest du das Rangsystem \"" + canonical + "\" (" + userCount + " User mit Punkten) wirklich komplett zurücksetzen?\n\n"
                    + "Alle gespeicherten Punkte und das Leaderboard dieses Systems werden unwiderruflich gelöscht.\n"
                    + "(Die Rang-Definitionen selbst bleiben erhalten.)",
                    "Rangsystem zurücksetzen — Bestätigung",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (confirm != MessageBoxResult.Yes)
                {
                    txtFooterStatus.Text = "Reset für \"" + canonical + "\" abgebrochen.";
                    return;
                }

                resetBusy = true;
                btnResetSystem.IsEnabled = false;
                btnResetRefresh.IsEnabled = false;
                txtFooterStatus.Text = "Setze Rangsystem \"" + canonical + "\" zurück...";
                string activeLang = NormalizeLanguage(working.Language);
                bool sendChat = working.SendChatResponses;

                ThreadPool.QueueUserWorkItem(delegate
                {
                    bool ok = ResetSystemCore(canonical, out int clearedCount, out string errMsg);

                    if (sendChat)
                    {
                        if (ok)
                        {
                            SafeSendMessage(Msg("mrMsgSystemReset", activeLang)
                                .Replace("%system%", SanitizeUserName(canonical))
                                .Replace("%count%", clearedCount.ToString(CultureInfo.InvariantCulture)));
                        }
                        else
                        {
                            SafeSendMessage(Msg("mrMsgSystemResetFailed", activeLang)
                                .Replace("%system%", SanitizeUserName(canonical)));
                        }
                    }

                    if (isWindowClosed) return;
                    try
                    {
                        win.Dispatcher.Invoke(new Action(delegate
                        {
                            if (isWindowClosed) return;
                            resetBusy = false;
                            btnResetSystem.IsEnabled = true;
                            btnResetRefresh.IsEnabled = true;
                            refreshResetInfoAsync();

                            if (ok)
                            {
                                txtFooterStatus.Text = "✅ Rangsystem \"" + canonical + "\" zurückgesetzt (" + clearedCount + " User geleert).";
                                MessageBox.Show(win,
                                    "Rangsystem \"" + canonical + "\" wurde erfolgreich zurückgesetzt.\nGeleerte User: " + clearedCount,
                                    "Rangsystem zurückgesetzt", MessageBoxButton.OK, MessageBoxImage.Information);
                            }
                            else
                            {
                                txtFooterStatus.Text = "❌ Reset für \"" + canonical + "\" fehlgeschlagen.";
                                MessageBox.Show(win,
                                    "Fehler beim Zurücksetzen von \"" + canonical + "\":\n" + errMsg,
                                    "Reset fehlgeschlagen", MessageBoxButton.OK, MessageBoxImage.Error);
                            }
                        }));
                    }
                    catch { }
                });
            };

            populateResetSystems();
            refreshResetInfoAsync();

            // Tab 5: Changelog (async GitHub loader)
            var btnClDev = (Button)win.FindName("BtnClDev");
            var btnClRel = (Button)win.FindName("BtnClRel");
            var btnClRefresh = (Button)win.FindName("BtnClRefresh");
            var btnClOpenGitHub = (Button)win.FindName("BtnClOpenGitHub");
            var txtChangelogMeta = (TextBlock)win.FindName("TxtChangelogMeta");
            var pnlChangelogList = (StackPanel)win.FindName("PnlChangelogList");

            string activeClMode = string.Equals(working.UpdateChannel, "dev", StringComparison.OrdinalIgnoreCase) ? "dev" : "releases";
            var changelogCache = new Dictionary<string, List<ChangelogEntry>>(StringComparer.OrdinalIgnoreCase);
            bool clLoadedOnce = false;

            Action<string, List<ChangelogEntry>, string> renderChangelog = delegate (string mode, List<ChangelogEntry> entries, string err)
            {
                pnlChangelogList.Children.Clear();
                bool isDevMode = !string.Equals(mode, "releases", StringComparison.OrdinalIgnoreCase);
                string srcLabel = isDevMode
                    ? (GitHubRepoOwner + "/" + GitHubRepoName + " (Branch: dev)")
                    : (GitHubRepoOwner + "/" + GitHubRepoName + " (Releases)");
                if (!string.IsNullOrEmpty(err))
                {
                    txtChangelogMeta.Text = "Quelle: " + srcLabel + "  •  Fehler beim Laden";
                    pnlChangelogList.Children.Add(new Border
                    {
                        Background = BrushFromHex("#36191F"),
                        BorderBrush = BrushFromHex("#8E2A36"),
                        BorderThickness = new Thickness(1),
                        CornerRadius = new CornerRadius(6),
                        Padding = new Thickness(12, 10, 12, 10),
                        Child = new TextBlock
                        {
                            Text = "Changelog konnte nicht geladen werden: " + err,
                            Foreground = BrushFromHex("#FFB4B4"),
                            TextWrapping = TextWrapping.Wrap,
                            FontSize = 12.5
                        }
                    });
                    return;
                }
                if (entries == null || entries.Count == 0)
                {
                    txtChangelogMeta.Text = "Quelle: " + srcLabel + "  •  Keine Einträge";
                    return;
                }

                txtChangelogMeta.Text = "Quelle: " + srcLabel + "  •  " + entries.Count + " Einträge  •  Stand: " + DateTime.Now.ToString("HH:mm:ss", CultureInfo.InvariantCulture);
                for (int i = 0; i < entries.Count; i++)
                {
                    ChangelogEntry e = entries[i];
                    string entryUrl = e.Url;
                    string badgeText = (e.TypeBadge ?? "COMMIT").ToUpperInvariant();
                    Brush bBg = BrushFromHex("#2A2A38");
                    Brush bBd = BrushFromHex("#4E4E66");
                    Brush bFg = BrushFromHex("#C8C8DA");
                    if (badgeText == "FIX")
                    {
                        bBg = BrushFromHex("#143222");
                        bBd = BrushFromHex("#22C55E");
                        bFg = BrushFromHex("#4ADE80");
                    }
                    else if (badgeText == "FEAT")
                    {
                        bBg = BrushFromHex("#2E2248");
                        bBd = BrushFromHex("#9146FF");
                        bFg = BrushFromHex("#C49BFF");
                    }
                    else if (badgeText == "RELEASE")
                    {
                        bBg = BrushFromHex("#3A2B12");
                        bBd = BrushFromHex("#B47409");
                        bFg = BrushFromHex("#FBBF24");
                    }
                    else if (badgeText == "IMPROVE")
                    {
                        bBg = BrushFromHex("#122E38");
                        bBd = BrushFromHex("#38BDF8");
                        bFg = BrushFromHex("#7DD3FC");
                    }

                    var headerDock = new DockPanel { LastChildFill = true };
                    var openBtn = new Button
                    {
                        Content = "↗ GitHub",
                        Background = BrushFromHex("#22222E"),
                        Foreground = BrushFromHex("#B9B9D2"),
                        BorderBrush = BrushFromHex("#3E3E54"),
                        BorderThickness = new Thickness(1),
                        Padding = new Thickness(8, 2, 8, 2),
                        FontSize = 11,
                        Cursor = System.Windows.Input.Cursors.Hand,
                        VerticalAlignment = VerticalAlignment.Center
                    };
                    openBtn.Click += delegate
                    {
                        try { Process.Start(new ProcessStartInfo(entryUrl) { UseShellExecute = true }); } catch { }
                    };
                    DockPanel.SetDock(openBtn, Dock.Right);
                    headerDock.Children.Add(openBtn);

                    var leftMeta = new StackPanel
                    {
                        Orientation = Orientation.Horizontal,
                        VerticalAlignment = VerticalAlignment.Center
                    };
                    leftMeta.Children.Add(new Border
                    {
                        Background = bBg,
                        BorderBrush = bBd,
                        BorderThickness = new Thickness(1),
                        CornerRadius = new CornerRadius(4),
                        Padding = new Thickness(6, 1, 6, 1),
                        Margin = new Thickness(0, 0, 8, 0),
                        Child = new TextBlock { Text = badgeText, Foreground = bFg, FontSize = 10.5, FontWeight = FontWeights.Bold }
                    });
                    if (!string.IsNullOrEmpty(e.TagOrSha))
                    {
                        leftMeta.Children.Add(new TextBlock
                        {
                            Text = e.TagOrSha,
                            Foreground = BrushFromHex("#A970FF"),
                            FontFamily = new FontFamily("Consolas"),
                            FontSize = 11.5,
                            FontWeight = FontWeights.Bold,
                            VerticalAlignment = VerticalAlignment.Center,
                            Margin = new Thickness(0, 0, 10, 0)
                        });
                    }
                    if (!string.IsNullOrEmpty(e.DateText))
                    {
                        leftMeta.Children.Add(new TextBlock
                        {
                            Text = e.DateText,
                            Foreground = BrushFromHex("#8C8CA5"),
                            FontSize = 11,
                            VerticalAlignment = VerticalAlignment.Center
                        });
                    }
                    headerDock.Children.Add(leftMeta);

                    var cardStack = new StackPanel();
                    cardStack.Children.Add(headerDock);
                    cardStack.Children.Add(new TextBlock
                    {
                        Text = e.Title,
                        Foreground = BrushFromHex("#F0F0F8"),
                        FontSize = 13,
                        FontWeight = FontWeights.SemiBold,
                        TextWrapping = TextWrapping.Wrap,
                        Margin = new Thickness(0, 6, 0, 0)
                    });

                    var card = new Border
                    {
                        Background = BrushFromHex("#17171E"),
                        BorderBrush = BrushFromHex("#343444"),
                        BorderThickness = new Thickness(1),
                        CornerRadius = new CornerRadius(6),
                        Padding = new Thickness(12, 9, 12, 9),
                        Margin = new Thickness(0, 0, 0, 8),
                        Child = cardStack
                    };
                    pnlChangelogList.Children.Add(card);
                }
            };

            Action<string, bool> loadChangelogAsync = delegate (string mode, bool forceReload)
            {
                activeClMode = mode;
                btnClDev.BorderBrush = (mode == "dev") ? BrushFromHex("#9146FF") : BrushFromHex("#3A3A4C");
                btnClRel.BorderBrush = (mode == "releases") ? BrushFromHex("#9146FF") : BrushFromHex("#3A3A4C");

                if (!forceReload && changelogCache.TryGetValue(mode, out List<ChangelogEntry> cached))
                {
                    renderChangelog(mode, cached, "");
                    return;
                }

                txtChangelogMeta.Text = "Lade Changelog von GitHub...";
                ThreadPool.QueueUserWorkItem(delegate
                {
                    List<ChangelogEntry> list = FetchRepositoryChangelog(mode, out string err);
                    if (isWindowClosed) return;
                    try
                    {
                        win.Dispatcher.Invoke(new Action(delegate
                        {
                            if (isWindowClosed) return;
                            if (string.IsNullOrEmpty(err))
                                changelogCache[mode] = list;
                            renderChangelog(mode, list, err);
                        }));
                    }
                    catch { }
                });
            };

            onChangelogTabSelected = delegate
            {
                if (!clLoadedOnce)
                {
                    clLoadedOnce = true;
                    loadChangelogAsync(activeClMode, false);
                }
            };

            btnClDev.Click += delegate { loadChangelogAsync("dev", false); };
            btnClRel.Click += delegate { loadChangelogAsync("releases", false); };
            btnClRefresh.Click += delegate { loadChangelogAsync(activeClMode, true); };
            btnClOpenGitHub.Click += delegate
            {
                try { Process.Start(new ProcessStartInfo(GitHubRepoUrl) { UseShellExecute = true }); } catch { }
            };

            saveGuiSettingsSilent = delegate
            {
                saveCurrentMultiPresetFields();
                working.SendChatResponses = chkSendChat.IsChecked == true;
                working.BotGroupName = (txtBotGroup.Text ?? "").Trim();
                working.BackupFolder = (txtBackupFolder.Text ?? "").Trim();
                working.Debug = chkDebug.IsChecked == true;
                working.CheckForUpdates = chkAutoUpd.IsChecked == true;
                working.UpdateNotifyChat = chkNotifyChat.IsChecked == true;
                working.Language = getSelectedLangCode();
                working.UpdateChannel = (rbChanDev.IsChecked == true) ? "dev" : "stable";
                if (int.TryParse((txtMultiDefaultDelay.Text ?? "").Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int defDelay))
                    working.MultiDefaultDelayMs = defDelay;
                working.MultiDefaultSkipEmpty = chkMultiDefaultSkipEmpty.IsChecked == true;
                SaveSettingsWithBackup(working);
            };

            if (btnDefaults != null)
            {
                btnDefaults.Click += delegate
                {
                    if (MessageBox.Show(
                        win,
                        UiText("msg_defaults_confirm", currentUiLang),
                        UiText("msg_defaults_title", currentUiLang),
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question) != MessageBoxResult.Yes)
                        return;

                    working = new MultirankSettings();
                    NormalizeSettings(working);
                    SaveSettingsWithBackup(working);

                    chkSendChat.IsChecked = working.SendChatResponses;
                    txtBotGroup.Text = working.BotGroupName ?? "Bots";
                    txtBackupFolder.Text = working.BackupFolder ?? "";
                    chkDebug.IsChecked = working.Debug;
                    chkAutoUpd.IsChecked = working.CheckForUpdates;
                    chkNotifyChat.IsChecked = working.UpdateNotifyChat;
                    rbChanDev.IsChecked = string.Equals(working.UpdateChannel, "dev", StringComparison.OrdinalIgnoreCase);
                    rbChanStable.IsChecked = rbChanDev.IsChecked != true;
                    txtMultiDefaultDelay.Text = working.MultiDefaultDelayMs.ToString(CultureInfo.InvariantCulture);
                    chkMultiDefaultSkipEmpty.IsChecked = working.MultiDefaultSkipEmpty;
                    for (int li = 0; li < langCodes.Length; li++)
                    {
                        if (string.Equals(langCodes[li], working.Language, StringComparison.OrdinalIgnoreCase))
                        {
                            cmbLang.SelectedIndex = li;
                            break;
                        }
                    }
                    if (applyGuiLanguage != null) applyGuiLanguage(working.Language);
                    refreshMultiPresetList(0);
                    loadSelectedMultiPreset();
                    txtFooterStatus.Text = UiText("status_defaults_saved", currentUiLang);
                    refreshLiveStatus();
                };
            }

            // Save & Cancel
            btnSave.Click += delegate
            {
                saveCurrentMultiPresetFields();
                working.SendChatResponses = chkSendChat.IsChecked == true;
                working.BotGroupName = (txtBotGroup.Text ?? "").Trim();
                working.BackupFolder = (txtBackupFolder.Text ?? "").Trim();
                working.Debug = chkDebug.IsChecked == true;
                working.CheckForUpdates = chkAutoUpd.IsChecked == true;
                working.UpdateNotifyChat = chkNotifyChat.IsChecked == true;
                working.Language = getSelectedLangCode();
                working.UpdateChannel = (rbChanDev.IsChecked == true) ? "dev" : "stable";
                if (int.TryParse((txtMultiDefaultDelay.Text ?? "").Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int defDelay))
                    working.MultiDefaultDelayMs = defDelay;
                working.MultiDefaultSkipEmpty = chkMultiDefaultSkipEmpty.IsChecked == true;

                int prevMultiIdx = lstMultiPresets.SelectedIndex;
                SaveSettingsWithBackup(working);
                if (applyGuiLanguage != null) applyGuiLanguage(working.Language);
                txtMultiDefaultDelay.Text = working.MultiDefaultDelayMs.ToString(CultureInfo.InvariantCulture);
                refreshMultiPresetList(prevMultiIdx);
                loadSelectedMultiPreset();
                txtFooterStatus.Text = UiTextFmt("status_saved", currentUiLang, "plugins\\" + GitHubRepoName + "\\data\\settings.json");
                refreshLiveStatus();
            };

            btnCancel.Click += delegate { win.Close(); };

            win.Closed += delegate
            {
                isWindowClosed = true;
                if (liveTimer != null)
                {
                    try { liveTimer.Stop(); } catch { }
                }
                lock (GuiLock)
                {
                    if (ActiveSettingsWindow == win)
                        ActiveSettingsWindow = null;
                }
                Dispatcher.CurrentDispatcher.InvokeShutdown();
            };

            selectTab(0);

            // Tab 1 Sub-Navigation (Allgemein / Erweitert - Live-Variablen-Editor)
            var tab1SubBtns = new Button[]
            {
                (Button)win.FindName("Tab1SubBtn0"),
                (Button)win.FindName("Tab1SubBtn1")
            };
            var tab1SubPanels = new UIElement[]
            {
                (UIElement)win.FindName("Tab1SubPanel0"),
                (UIElement)win.FindName("Tab1SubPanel1")
            };
            ConvertContainerToMasonry(tab1SubPanels[0] as FrameworkElement, 340.0, 3, 14.0);

            var cmbVarCat = (ComboBox)win.FindName("CmbVarCat");
            var txtVarSearch = (TextBox)win.FindName("TxtVarSearch");
            var btnVarReload = (Button)win.FindName("BtnVarReload");
            var listPluginVars = (ListBox)win.FindName("ListPluginVars");
            var txtVarSelKey = (TextBlock)win.FindName("TxtVarSelKey");
            var txtVarSelDesc = (TextBlock)win.FindName("TxtVarSelDesc");
            var pnlVarEditInt = (StackPanel)win.FindName("PnlVarEditInt");
            var txtVarIntVal = (TextBox)win.FindName("TxtVarIntVal");
            var btnVarMinus10 = (Button)win.FindName("BtnVarMinus10");
            var btnVarMinus1 = (Button)win.FindName("BtnVarMinus1");
            var btnVarPlus1 = (Button)win.FindName("BtnVarPlus1");
            var btnVarPlus10 = (Button)win.FindName("BtnVarPlus10");
            var btnVarZero = (Button)win.FindName("BtnVarZero");
            var pnlVarEditBool = (StackPanel)win.FindName("PnlVarEditBool");
            var btnVarBoolTrue = (Button)win.FindName("BtnVarBoolTrue");
            var btnVarBoolFalse = (Button)win.FindName("BtnVarBoolFalse");
            var pnlVarEditStr = (StackPanel)win.FindName("PnlVarEditStr");
            var txtVarStrVal = (TextBox)win.FindName("TxtVarStrVal");
            var btnVarApply = (Button)win.FindName("BtnVarApply");
            var btnVarReset = (Button)win.FindName("BtnVarReset");
            var btnVarUnset = (Button)win.FindName("BtnVarUnset");
            var txtCustomVarKey = (TextBox)win.FindName("TxtCustomVarKey");
            var cmbCustomVarType = (ComboBox)win.FindName("CmbCustomVarType");
            var txtCustomVarVal = (TextBox)win.FindName("TxtCustomVarVal");
            var btnCustomVarApply = (Button)win.FindName("BtnCustomVarApply");

            cmbCustomVarType.Items.Add("string");
            cmbCustomVarType.Items.Add("int");
            cmbCustomVarType.Items.Add("long");
            cmbCustomVarType.Items.Add("bool");
            cmbCustomVarType.SelectedIndex = 0;

            PluginVarDescriptor[] allPluginVars = GetKnownPluginVariables();
            List<PluginVarDescriptor> filteredPluginVars = new List<PluginVarDescriptor>();
            bool pluginVarBoolDraft = false;
            bool suppressPluginVarCatChange = false;

            Func<byte, byte, byte, SolidColorBrush> tab1Brush = delegate (byte r, byte g, byte b)
            {
                return new SolidColorBrush(Color.FromRgb(r, g, b));
            };

            Action rebuildPluginVarCategories = delegate
            {
                suppressPluginVarCatChange = true;
                string allCatsLbl = UiText("var_all_cats", currentUiLang);
                int prevIdx = cmbVarCat.SelectedIndex;
                string prevCat = (prevIdx > 0 && cmbVarCat.SelectedItem != null) ? cmbVarCat.SelectedItem.ToString() : allCatsLbl;
                cmbVarCat.Items.Clear();
                cmbVarCat.Items.Add(allCatsLbl);
                var seenCats = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
                for (int i = 0; i < allPluginVars.Length; i++)
                {
                    string c = allPluginVars[i].Category;
                    if (!string.IsNullOrEmpty(c) && !seenCats.ContainsKey(c)) { seenCats[c] = true; cmbVarCat.Items.Add(c); }
                }
                int catIdx = 0;
                for (int i = 1; i < cmbVarCat.Items.Count; i++)
                {
                    if (string.Equals(cmbVarCat.Items[i].ToString(), prevCat, StringComparison.OrdinalIgnoreCase))
                    {
                        catIdx = i;
                        break;
                    }
                }
                cmbVarCat.SelectedIndex = catIdx;
                suppressPluginVarCatChange = false;
            };
            rebuildPluginVarCategories();

            Action<bool> updatePluginVarBoolDraftUi = delegate (bool val)
            {
                pluginVarBoolDraft = val;
                btnVarBoolTrue.Opacity = val ? 1.0 : 0.45;
                btnVarBoolFalse.Opacity = val ? 0.45 : 1.0;
            };

            Action loadSelectedPluginVarIntoEditor = delegate
            {
                int idx = listPluginVars.SelectedIndex;
                if (idx < 0 || idx >= filteredPluginVars.Count) return;
                PluginVarDescriptor d = filteredPluginVars[idx];
                string curVal = ReadLivePluginVariable(d.Key, d.Type, d.Persisted);
                string persistTag = d.Persisted ? "" : "  [TEMP]";
                txtVarSelKey.Text = d.Key + "  [" + d.Type.ToUpperInvariant() + "]" + persistTag;
                txtVarSelDesc.Text = d.Description;
                bool isNum = d.Type == "int" || d.Type == "long";
                pnlVarEditInt.Visibility = isNum ? Visibility.Visible : Visibility.Collapsed;
                pnlVarEditBool.Visibility = d.Type == "bool" ? Visibility.Visible : Visibility.Collapsed;
                pnlVarEditStr.Visibility = (!isNum && d.Type != "bool") ? Visibility.Visible : Visibility.Collapsed;
                if (isNum) txtVarIntVal.Text = string.IsNullOrEmpty(curVal) ? "0" : curVal;
                else if (d.Type == "bool") updatePluginVarBoolDraftUi(string.Equals(curVal, "true", StringComparison.OrdinalIgnoreCase));
                else txtVarStrVal.Text = curVal;
            };

            Action<bool> refreshPluginVarsList = delegate (bool reloadDescriptors)
            {
                if (reloadDescriptors)
                {
                    allPluginVars = GetKnownPluginVariables();
                    rebuildPluginVarCategories();
                }
                string prevKey = (listPluginVars.SelectedIndex >= 0 && listPluginVars.SelectedIndex < filteredPluginVars.Count)
                    ? filteredPluginVars[listPluginVars.SelectedIndex].Key : null;
                string allCatsLbl = UiText("var_all_cats", currentUiLang);
                string cat = cmbVarCat.SelectedItem != null ? cmbVarCat.SelectedItem.ToString() : allCatsLbl;
                string q = (txtVarSearch.Text ?? "").Trim().ToLowerInvariant();
                filteredPluginVars.Clear();
                listPluginVars.Items.Clear();
                int selIdx = -1;
                for (int i = 0; i < allPluginVars.Length; i++)
                {
                    PluginVarDescriptor d = allPluginVars[i];
                    if (cmbVarCat.SelectedIndex > 0 && cat != allCatsLbl && !string.Equals(d.Category, cat, StringComparison.OrdinalIgnoreCase)) continue;
                    if (!string.IsNullOrEmpty(q) &&
                        d.Key.ToLowerInvariant().IndexOf(q, StringComparison.Ordinal) < 0 &&
                        d.Description.ToLowerInvariant().IndexOf(q, StringComparison.Ordinal) < 0) continue;
                    filteredPluginVars.Add(d);
                    string liveVal = ReadLivePluginVariable(d.Key, d.Type, d.Persisted);
                    string shortVal = liveVal.Length > 28 ? (liveVal.Substring(0, 25) + "...") : liveVal;
                    string tag = d.Type == "int" ? "[INT] " : (d.Type == "long" ? "[LONG]" : (d.Type == "bool" ? "[BOOL]" : "[STR] "));
                    string tempTag = d.Persisted ? "" : "[TEMP] ";
                    listPluginVars.Items.Add(tag + " " + tempTag + d.Key + "  =  " + (string.IsNullOrEmpty(shortVal) ? "\"\"" : shortVal));
                    if (prevKey != null && string.Equals(prevKey, d.Key, StringComparison.OrdinalIgnoreCase))
                        selIdx = filteredPluginVars.Count - 1;
                }
                if (selIdx >= 0) listPluginVars.SelectedIndex = selIdx;
                else if (listPluginVars.Items.Count > 0) listPluginVars.SelectedIndex = 0;
                loadSelectedPluginVarIntoEditor();
            };

            Action<int> selectTab1Sub = delegate (int idx)
            {
                for (int i = 0; i < tab1SubPanels.Length; i++)
                {
                    bool active = (i == idx);
                    tab1SubPanels[i].Visibility = active ? Visibility.Visible : Visibility.Collapsed;
                    tab1SubBtns[i].Background = active ? tab1Brush(46, 34, 72) : tab1Brush(42, 42, 56);
                    tab1SubBtns[i].BorderBrush = active ? tab1Brush(145, 70, 255) : tab1Brush(66, 66, 86);
                    tab1SubBtns[i].Foreground = active ? tab1Brush(215, 194, 255) : tab1Brush(220, 220, 235);
                }
                if (idx == 1) refreshPluginVarsList(true);
            };
            tab1SubBtns[0].Click += delegate { selectTab1Sub(0); };
            tab1SubBtns[1].Click += delegate { selectTab1Sub(1); };
            selectTab1Sub(0);

            cmbVarCat.SelectionChanged += delegate { if (!suppressPluginVarCatChange) refreshPluginVarsList(false); };
            txtVarSearch.TextChanged += delegate { refreshPluginVarsList(false); };
            btnVarReload.Click += delegate { refreshPluginVarsList(true); txtFooterStatus.Text = UiText("var_status_reloaded", currentUiLang); };
            listPluginVars.SelectionChanged += delegate { loadSelectedPluginVarIntoEditor(); };

            Action<long> stepPluginVarNum = delegate (long delta)
            {
                long cur;
                long.TryParse((txtVarIntVal.Text ?? "").Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out cur);
                txtVarIntVal.Text = (cur + delta).ToString(CultureInfo.InvariantCulture);
            };
            btnVarMinus10.Click += delegate { stepPluginVarNum(-10); };
            btnVarMinus1.Click += delegate { stepPluginVarNum(-1); };
            btnVarPlus1.Click += delegate { stepPluginVarNum(1); };
            btnVarPlus10.Click += delegate { stepPluginVarNum(10); };
            btnVarZero.Click += delegate { txtVarIntVal.Text = "0"; };
            btnVarBoolTrue.Click += delegate { updatePluginVarBoolDraftUi(true); };
            btnVarBoolFalse.Click += delegate { updatePluginVarBoolDraftUi(false); };

            btnVarApply.Click += delegate
            {
                int idx = listPluginVars.SelectedIndex;
                if (idx < 0 || idx >= filteredPluginVars.Count) return;
                PluginVarDescriptor d = filteredPluginVars[idx];
                bool isNum = d.Type == "int" || d.Type == "long";
                string raw = isNum ? txtVarIntVal.Text : (d.Type == "bool" ? (pluginVarBoolDraft ? "true" : "false") : txtVarStrVal.Text);
                string err;
                if (WriteLivePluginVariable(d.Key, d.Type, raw, d.Persisted, out err))
                {
                    refreshPluginVarsList(false);
                    txtFooterStatus.Text = UiTextFmt("var_status_applied", currentUiLang, d.Key, raw);
                }
                else
                {
                    txtFooterStatus.Text = "⚠️ " + err;
                }
            };
            btnVarReset.Click += delegate
            {
                int idx = listPluginVars.SelectedIndex;
                if (idx < 0 || idx >= filteredPluginVars.Count) return;
                PluginVarDescriptor d = filteredPluginVars[idx];
                string err;
                if (WriteLivePluginVariable(d.Key, d.Type, d.DefaultValue, d.Persisted, out err))
                {
                    refreshPluginVarsList(false);
                    txtFooterStatus.Text = UiTextFmt("var_status_reset", currentUiLang, d.Key, d.DefaultValue);
                }
            };
            btnVarUnset.Click += delegate
            {
                int idx = listPluginVars.SelectedIndex;
                if (idx < 0 || idx >= filteredPluginVars.Count) return;
                PluginVarDescriptor d = filteredPluginVars[idx];
                try
                {
                    CPH.UnsetGlobalVar(d.Key, d.Persisted);
                    refreshPluginVarsList(false);
                    txtFooterStatus.Text = UiTextFmt("var_status_unset", currentUiLang, d.Key);
                }
                catch (Exception ex) { txtFooterStatus.Text = UiTextFmt("var_status_unset_err", currentUiLang, SanitizeLogText(ex.Message)); }
            };
            btnCustomVarApply.Click += delegate
            {
                string k = (txtCustomVarKey.Text ?? "").Trim();
                string t = cmbCustomVarType.SelectedItem != null ? cmbCustomVarType.SelectedItem.ToString() : "string";
                string v = txtCustomVarVal.Text ?? "";
                string err;
                if (WriteLivePluginVariable(k, t, v, true, out err))
                {
                    refreshPluginVarsList(true);
                    txtFooterStatus.Text = UiTextFmt("var_status_custom_ok", currentUiLang, k, t, v);
                }
                else
                {
                    txtFooterStatus.Text = "⚠️ " + err;
                }
            };

            applyGuiLanguage = delegate (string lang)
            {
                currentUiLang = ResolveGuiLanguage(lang);
                ApplyGuiLanguageToTree(win, currentUiLang);
                updateChannelUi();
                rebuildPluginVarCategories();
                refreshLiveStatus();
            };
            applyGuiLanguage(working.Language);
            txtFooterStatus.Text = UiText("status_ready", currentUiLang);

            win.Show();
            Dispatcher.Run();
        }
        catch (Exception ex)
        {
            CPH.LogError(LogTag + " WPF Settings GUI error: " + SanitizeLogText(ex.Message));
            lock (GuiLock) { ActiveSettingsWindow = null; }
        }
    }

    private class PluginVarDescriptor
    {
        public string Key { get; set; }
        public string Category { get; set; }
        public string Type { get; set; } // "int", "long", "bool", "string"
        public string DefaultValue { get; set; }
        public string Description { get; set; }
        public bool Persisted { get; set; }

        public PluginVarDescriptor(string key, string category, string type, string defaultValue, string description, bool persisted = true)
        {
            Key = key;
            Category = category;
            Type = type;
            DefaultValue = defaultValue;
            Description = description;
            Persisted = persisted;
        }
    }

    private PluginVarDescriptor[] GetKnownPluginVariables()
    {
        var list = new List<PluginVarDescriptor>
        {
            new PluginVarDescriptor(VarKnownSystems, "Rank-Systeme & Leaderboards", "string", "[]", "Liste aller bekannten Rank-Systeme (JSON-Array)"),
            new PluginVarDescriptor(VarLanguage, "Konfiguration", "string", "de", "Gespeicherte Sprache (Legacy / Sync)"),
            new PluginVarDescriptor(VarDebug, "Konfiguration", "bool", "true", "Erweitertes Debug-Logging aktiv"),
            new PluginVarDescriptor(VarBotGroupName, "Konfiguration", "string", "", "Bot-Filter-Gruppe (ausgeschlossene Bots)"),
            new PluginVarDescriptor(VarBackupFolder, "Konfiguration", "string", "", "Legacy-Backup-Ordnerpfad"),
            new PluginVarDescriptor(VarSendChatResponses, "Konfiguration", "bool", "true", "Chat-Antworten aktivieren"),
            new PluginVarDescriptor(VarCheckForUpdates, "Updater & System", "bool", "true", "Automatische Update-Prüfung aktiv"),
            new PluginVarDescriptor(VarUpdateNotifyChat, "Updater & System", "bool", "true", "Update-Hinweis im Chat senden"),
            new PluginVarDescriptor(VarUpdateChannel, "Updater & System", "string", "dev", "Aktiver Update-Kanal (stable / dev)"),
            new PluginVarDescriptor(VarScriptVersion, "Updater & System", "string", ScriptVersion, "Installierte Script-Version"),
            new PluginVarDescriptor(VarLatestVersion, "Updater & System", "string", "", "Zuletzt ermittelte Zielversion"),
            new PluginVarDescriptor(VarLastDevSha, "Updater & System", "string", "", "Installierter Dev-Commit-SHA"),
            new PluginVarDescriptor(VarUpdateAvailable, "Updater & System", "string", "false", "Update verfügbar (true / false)"),
            new PluginVarDescriptor(VarLastUpdateCheckIso, "Updater & System", "string", "", "Letzte Update-Prüfung (ISO-8601 UTC)"),
            new PluginVarDescriptor(VarLastManualUpdateIso, "Updater & System", "string", "", "Letzte manuelle Update-Prüfung")
        };
        try
        {
            var seenSys = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
            Action<string> addSys = delegate (string rawName)
            {
                string sys = (rawName ?? "").Trim();
                if (!string.IsNullOrEmpty(sys) && !seenSys.ContainsKey(sys))
                {
                    seenSys[sys] = true;
                    list.Add(new PluginVarDescriptor(sys, "Rank-Systeme & Leaderboards", "string", "[]", "Rang-Definitionen für System '" + sys + "' (JSON)"));
                    list.Add(new PluginVarDescriptor(VarLeaderboardPrefix + sys, "Rank-Systeme & Leaderboards", "string", "[]", "Leaderboard-Cache für System '" + sys + "' (JSON)"));
                }
            };
            string rawKnown = CPH.GetGlobalVar<string>(VarKnownSystems, true);
            if (!string.IsNullOrWhiteSpace(rawKnown))
            {
                List<string> known = JsonConvert.DeserializeObject<List<string>>(rawKnown);
                if (known != null)
                {
                    for (int i = 0; i < known.Count; i++) addSys(known[i]);
                }
            }
            MultirankSettings cur = GetSettings();
            if (cur != null && cur.MultiPresets != null)
            {
                for (int i = 0; i < cur.MultiPresets.Count; i++)
                {
                    string rawSys = cur.MultiPresets[i] != null ? cur.MultiPresets[i].Systems : "";
                    if (string.IsNullOrWhiteSpace(rawSys)) continue;
                    string[] parts = rawSys.Split(new char[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
                    for (int j = 0; j < parts.Length; j++) addSys(parts[j]);
                }
            }
        }
        catch { }
        return list.ToArray();
    }

    private string ReadLivePluginVariable(string key, string type, bool persisted)
    {
        if (string.IsNullOrWhiteSpace(key)) return "";
        try
        {
            if (string.Equals(type, "int", StringComparison.OrdinalIgnoreCase))
                return CPH.GetGlobalVar<int>(key, persisted).ToString(CultureInfo.InvariantCulture);
            if (string.Equals(type, "long", StringComparison.OrdinalIgnoreCase))
                return CPH.GetGlobalVar<long>(key, persisted).ToString(CultureInfo.InvariantCulture);
            if (string.Equals(type, "bool", StringComparison.OrdinalIgnoreCase))
                return CPH.GetGlobalVar<bool>(key, persisted) ? "true" : "false";
            object rawObj = CPH.GetGlobalVar<object>(key, persisted);
            return rawObj != null ? rawObj.ToString() : "";
        }
        catch
        {
            return "";
        }
    }

    private bool WriteLivePluginVariable(string key, string type, string rawValue, bool persisted, out string error)
    {
        error = "";
        if (string.IsNullOrWhiteSpace(key))
        {
            error = "Variablenname darf nicht leer sein.";
            return false;
        }
        string cleanKey = key.Trim();
        try
        {
            if (string.Equals(type, "int", StringComparison.OrdinalIgnoreCase))
            {
                int parsedInt;
                if (!int.TryParse((rawValue ?? "").Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out parsedInt))
                {
                    error = "Ungültige Ganzzahl für '" + cleanKey + "'.";
                    return false;
                }
                CPH.SetGlobalVar(cleanKey, parsedInt, persisted);
                return true;
            }
            if (string.Equals(type, "long", StringComparison.OrdinalIgnoreCase))
            {
                long parsedLong;
                if (!long.TryParse((rawValue ?? "").Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out parsedLong))
                {
                    error = "Ungültige Ganzzahl (long) für '" + cleanKey + "'.";
                    return false;
                }
                CPH.SetGlobalVar(cleanKey, parsedLong, persisted);
                return true;
            }
            if (string.Equals(type, "bool", StringComparison.OrdinalIgnoreCase))
            {
                string trimmed = (rawValue ?? "").Trim();
                bool parsedBool = string.Equals(trimmed, "true", StringComparison.OrdinalIgnoreCase) ||
                                  trimmed == "1" ||
                                  string.Equals(trimmed, "yes", StringComparison.OrdinalIgnoreCase) ||
                                  string.Equals(trimmed, "on", StringComparison.OrdinalIgnoreCase);
                CPH.SetGlobalVar(cleanKey, parsedBool, persisted);
                return true;
            }
            CPH.SetGlobalVar(cleanKey, rawValue ?? "", persisted);
            return true;
        }
        catch (Exception ex)
        {
            error = SanitizeLogText(ex.Message);
            return false;
        }
    }

    private const string SETTINGS_XAML = @"<Window xmlns=""http://schemas.microsoft.com/winfx/2006/xaml/presentation""
        xmlns:x=""http://schemas.microsoft.com/winfx/2006/xaml""
        Title=""Multirank Settings"" Width=""860"" Height=""620"" MinWidth=""780"" MinHeight=""540""
        WindowStartupLocation=""CenterScreen"" Background=""#1C1C23"" Foreground=""#F0F0F8"" FontFamily=""Segoe UI"" FontSize=""13"">
  <Window.Resources>
    <SolidColorBrush x:Key=""BgBar"" Color=""#16161C""/>
    <SolidColorBrush x:Key=""BgNav"" Color=""#191920""/>
    <SolidColorBrush x:Key=""BorderSubtle"" Color=""#2C2C3A""/>

    <Style x:Key=""CardStyle"" TargetType=""Border"">
      <Setter Property=""Background"" Value=""#23232D""/>
      <Setter Property=""BorderBrush"" Value=""#323242""/>
      <Setter Property=""BorderThickness"" Value=""1""/>
      <Setter Property=""CornerRadius"" Value=""8""/>
      <Setter Property=""Padding"" Value=""16""/>
    </Style>

    <Style x:Key=""CardTitleStyle"" TargetType=""TextBlock"">
      <Setter Property=""Foreground"" Value=""#D7C2FF""/>
      <Setter Property=""FontWeight"" Value=""Bold""/>
      <Setter Property=""FontSize"" Value=""12.5""/>
      <Setter Property=""Margin"" Value=""0,0,0,8""/>
    </Style>

    <Style x:Key=""HintStyle"" TargetType=""TextBlock"">
      <Setter Property=""Foreground"" Value=""#9A9AB0""/>
      <Setter Property=""FontSize"" Value=""11.5""/>
      <Setter Property=""TextWrapping"" Value=""Wrap""/>
    </Style>

    <Style x:Key=""NavButton"" TargetType=""Button"">
      <Setter Property=""Background"" Value=""Transparent""/>
      <Setter Property=""Foreground"" Value=""#9A9AB0""/>
      <Setter Property=""BorderBrush"" Value=""Transparent""/>
      <Setter Property=""BorderThickness"" Value=""0,0,0,2.5""/>
      <Setter Property=""Padding"" Value=""14,10""/>
      <Setter Property=""FontSize"" Value=""12.5""/>
      <Setter Property=""FontWeight"" Value=""SemiBold""/>
      <Setter Property=""Cursor"" Value=""Hand""/>
      <Setter Property=""Template"">
        <Setter.Value>
          <ControlTemplate TargetType=""Button"">
            <Border Background=""{TemplateBinding Background}"" BorderBrush=""{TemplateBinding BorderBrush}"" BorderThickness=""{TemplateBinding BorderThickness}"" Padding=""{TemplateBinding Padding}"">
              <ContentPresenter HorizontalAlignment=""Center"" VerticalAlignment=""Center""/>
            </Border>
          </ControlTemplate>
        </Setter.Value>
      </Setter>
    </Style>

    <Style x:Key=""DarkTextBox"" TargetType=""TextBox"">
      <Setter Property=""Background"" Value=""#17171E""/>
      <Setter Property=""Foreground"" Value=""#F0F0F8""/>
      <Setter Property=""CaretBrush"" Value=""#A970FF""/>
      <Setter Property=""BorderBrush"" Value=""#3A3A4C""/>
      <Setter Property=""BorderThickness"" Value=""1""/>
      <Setter Property=""Padding"" Value=""9,6""/>
      <Setter Property=""Template"">
        <Setter.Value>
          <ControlTemplate TargetType=""TextBox"">
            <Border x:Name=""bd"" Background=""{TemplateBinding Background}"" BorderBrush=""{TemplateBinding BorderBrush}"" BorderThickness=""{TemplateBinding BorderThickness}"" CornerRadius=""5"">
              <ScrollViewer x:Name=""PART_ContentHost"" Margin=""2""/>
            </Border>
            <ControlTemplate.Triggers>
              <Trigger Property=""IsKeyboardFocused"" Value=""True"">
                <Setter TargetName=""bd"" Property=""BorderBrush"" Value=""#9146FF""/>
              </Trigger>
            </ControlTemplate.Triggers>
          </ControlTemplate>
        </Setter.Value>
      </Setter>
    </Style>

    <Style x:Key=""PrimaryButton"" TargetType=""Button"">
      <Setter Property=""Background"" Value=""#9146FF""/>
      <Setter Property=""Foreground"" Value=""#FFFFFF""/>
      <Setter Property=""FontWeight"" Value=""SemiBold""/>
      <Setter Property=""Padding"" Value=""14,8""/>
      <Setter Property=""Cursor"" Value=""Hand""/>
      <Setter Property=""Template"">
        <Setter.Value>
          <ControlTemplate TargetType=""Button"">
            <Border x:Name=""bd"" Background=""{TemplateBinding Background}"" CornerRadius=""6"" Padding=""{TemplateBinding Padding}"">
              <ContentPresenter HorizontalAlignment=""Center"" VerticalAlignment=""Center""/>
            </Border>
            <ControlTemplate.Triggers>
              <Trigger Property=""IsMouseOver"" Value=""True"">
                <Setter TargetName=""bd"" Property=""Background"" Value=""#A970FF""/>
              </Trigger>
              <Trigger Property=""IsEnabled"" Value=""False"">
                <Setter TargetName=""bd"" Property=""Opacity"" Value=""0.5""/>
              </Trigger>
            </ControlTemplate.Triggers>
          </ControlTemplate>
        </Setter.Value>
      </Setter>
    </Style>

    <Style x:Key=""DarkButton"" TargetType=""Button"">
      <Setter Property=""Background"" Value=""#2A2A38""/>
      <Setter Property=""Foreground"" Value=""#E8E8F4""/>
      <Setter Property=""BorderBrush"" Value=""#3E3E52""/>
      <Setter Property=""BorderThickness"" Value=""1""/>
      <Setter Property=""FontWeight"" Value=""SemiBold""/>
      <Setter Property=""Padding"" Value=""14,8""/>
      <Setter Property=""Cursor"" Value=""Hand""/>
      <Setter Property=""Template"">
        <Setter.Value>
          <ControlTemplate TargetType=""Button"">
            <Border x:Name=""bd"" Background=""{TemplateBinding Background}"" BorderBrush=""{TemplateBinding BorderBrush}"" BorderThickness=""{TemplateBinding BorderThickness}"" CornerRadius=""6"" Padding=""{TemplateBinding Padding}"">
              <ContentPresenter HorizontalAlignment=""Center"" VerticalAlignment=""Center""/>
            </Border>
            <ControlTemplate.Triggers>
              <Trigger Property=""IsMouseOver"" Value=""True"">
                <Setter TargetName=""bd"" Property=""Background"" Value=""#353548""/>
                <Setter TargetName=""bd"" Property=""BorderBrush"" Value=""#9146FF""/>
              </Trigger>
              <Trigger Property=""IsEnabled"" Value=""False"">
                <Setter TargetName=""bd"" Property=""Opacity"" Value=""0.5""/>
              </Trigger>
            </ControlTemplate.Triggers>
          </ControlTemplate>
        </Setter.Value>
      </Setter>
    </Style>

    <Style x:Key=""AmberButton"" TargetType=""Button"">
      <Setter Property=""Background"" Value=""#2E2414""/>
      <Setter Property=""Foreground"" Value=""#FCD34D""/>
      <Setter Property=""BorderBrush"" Value=""#F59E0B""/>
      <Setter Property=""BorderThickness"" Value=""1""/>
      <Setter Property=""FontWeight"" Value=""SemiBold""/>
      <Setter Property=""Padding"" Value=""14,8""/>
      <Setter Property=""Cursor"" Value=""Hand""/>
      <Setter Property=""Template"">
        <Setter.Value>
          <ControlTemplate TargetType=""Button"">
            <Border x:Name=""bd"" Background=""{TemplateBinding Background}"" BorderBrush=""{TemplateBinding BorderBrush}"" BorderThickness=""{TemplateBinding BorderThickness}"" CornerRadius=""6"" Padding=""{TemplateBinding Padding}"">
              <ContentPresenter HorizontalAlignment=""Center"" VerticalAlignment=""Center""/>
            </Border>
            <ControlTemplate.Triggers>
              <Trigger Property=""IsMouseOver"" Value=""True"">
                <Setter TargetName=""bd"" Property=""Background"" Value=""#4D3816""/>
              </Trigger>
              <Trigger Property=""IsEnabled"" Value=""False"">
                <Setter TargetName=""bd"" Property=""Opacity"" Value=""0.5""/>
              </Trigger>
            </ControlTemplate.Triggers>
          </ControlTemplate>
        </Setter.Value>
      </Setter>
    </Style>

    <Style x:Key=""DangerButton"" TargetType=""Button"">
      <Setter Property=""Background"" Value=""#3B181E""/>
      <Setter Property=""Foreground"" Value=""#F87171""/>
      <Setter Property=""BorderBrush"" Value=""#B91C1C""/>
      <Setter Property=""BorderThickness"" Value=""1""/>
      <Setter Property=""FontWeight"" Value=""SemiBold""/>
      <Setter Property=""Padding"" Value=""12,7""/>
      <Setter Property=""Cursor"" Value=""Hand""/>
      <Setter Property=""Template"">
        <Setter.Value>
          <ControlTemplate TargetType=""Button"">
            <Border x:Name=""bd"" Background=""{TemplateBinding Background}"" BorderBrush=""{TemplateBinding BorderBrush}"" BorderThickness=""{TemplateBinding BorderThickness}"" CornerRadius=""6"" Padding=""{TemplateBinding Padding}"">
              <ContentPresenter HorizontalAlignment=""Center"" VerticalAlignment=""Center""/>
            </Border>
            <ControlTemplate.Triggers>
              <Trigger Property=""IsMouseOver"" Value=""True"">
                <Setter TargetName=""bd"" Property=""Background"" Value=""#522028""/>
              </Trigger>
              <Trigger Property=""IsEnabled"" Value=""False"">
                <Setter TargetName=""bd"" Property=""Opacity"" Value=""0.45""/>
              </Trigger>
            </ControlTemplate.Triggers>
          </ControlTemplate>
        </Setter.Value>
      </Setter>
    </Style>

    <Style x:Key=""DarkCheckBox"" TargetType=""CheckBox"">
      <Setter Property=""Foreground"" Value=""#E8E8F4""/>
      <Setter Property=""Cursor"" Value=""Hand""/>
      <Setter Property=""Template"">
        <Setter.Value>
          <ControlTemplate TargetType=""CheckBox"">
            <StackPanel Orientation=""Horizontal"" VerticalAlignment=""Center"">
              <Border x:Name=""box"" Width=""17"" Height=""17"" Background=""#17171E"" BorderBrush=""#4A4A60"" BorderThickness=""1.5"" CornerRadius=""4"" Margin=""0,0,9,0"">
                <TextBlock x:Name=""chk"" Text=""✓"" Foreground=""#FFFFFF"" FontSize=""11"" FontWeight=""Bold"" HorizontalAlignment=""Center"" VerticalAlignment=""Center"" Visibility=""Collapsed""/>
              </Border>
              <ContentPresenter VerticalAlignment=""Center""/>
            </StackPanel>
            <ControlTemplate.Triggers>
              <Trigger Property=""IsChecked"" Value=""True"">
                <Setter TargetName=""box"" Property=""Background"" Value=""#9146FF""/>
                <Setter TargetName=""box"" Property=""BorderBrush"" Value=""#A970FF""/>
                <Setter TargetName=""chk"" Property=""Visibility"" Value=""Visible""/>
              </Trigger>
            </ControlTemplate.Triggers>
          </ControlTemplate>
        </Setter.Value>
      </Setter>
    </Style>

    <Style x:Key=""DarkRadio"" TargetType=""RadioButton"">
      <Setter Property=""Foreground"" Value=""#F0F0F8""/>
      <Setter Property=""FontWeight"" Value=""SemiBold""/>
      <Setter Property=""Cursor"" Value=""Hand""/>
      <Setter Property=""Template"">
        <Setter.Value>
          <ControlTemplate TargetType=""RadioButton"">
            <StackPanel Orientation=""Horizontal"" VerticalAlignment=""Center"">
              <Border x:Name=""outer"" Width=""17"" Height=""17"" Background=""#17171E"" BorderBrush=""#4A4A60"" BorderThickness=""1.5"" CornerRadius=""9"" Margin=""0,0,8,0"">
                <Ellipse x:Name=""dot"" Width=""8"" Height=""8"" Fill=""#FFFFFF"" Visibility=""Collapsed""/>
              </Border>
              <ContentPresenter VerticalAlignment=""Center""/>
            </StackPanel>
            <ControlTemplate.Triggers>
              <Trigger Property=""IsChecked"" Value=""True"">
                <Setter TargetName=""outer"" Property=""Background"" Value=""#9146FF""/>
                <Setter TargetName=""outer"" Property=""BorderBrush"" Value=""#A970FF""/>
                <Setter TargetName=""dot"" Property=""Visibility"" Value=""Visible""/>
              </Trigger>
            </ControlTemplate.Triggers>
          </ControlTemplate>
        </Setter.Value>
      </Setter>
    </Style>

    <Style TargetType=""ComboBoxItem"">
      <Setter Property=""Foreground"" Value=""#E8E8F4""/>
      <Setter Property=""Background"" Value=""#1C1C23""/>
      <Setter Property=""Padding"" Value=""10,6""/>
      <Setter Property=""Cursor"" Value=""Hand""/>
      <Setter Property=""Template"">
        <Setter.Value>
          <ControlTemplate TargetType=""ComboBoxItem"">
            <Border x:Name=""bd"" Background=""{TemplateBinding Background}"" Padding=""{TemplateBinding Padding}"" CornerRadius=""4"">
              <ContentPresenter/>
            </Border>
            <ControlTemplate.Triggers>
              <Trigger Property=""IsHighlighted"" Value=""True"">
                <Setter TargetName=""bd"" Property=""Background"" Value=""#3A285C""/>
              </Trigger>
            </ControlTemplate.Triggers>
          </ControlTemplate>
        </Setter.Value>
      </Setter>
    </Style>

    <Style TargetType=""ComboBox"">
      <Setter Property=""Foreground"" Value=""#F0F0F8""/>
      <Setter Property=""Height"" Value=""34""/>
      <Setter Property=""Cursor"" Value=""Hand""/>
      <Setter Property=""Template"">
        <Setter.Value>
          <ControlTemplate TargetType=""ComboBox"">
            <Grid>
              <ToggleButton x:Name=""ToggleButton"" Focusable=""False"" IsChecked=""{Binding IsDropDownOpen, Mode=TwoWay, RelativeSource={RelativeSource TemplatedParent}}"" ClickMode=""Press"">
                <ToggleButton.Template>
                  <ControlTemplate TargetType=""ToggleButton"">
                    <Border x:Name=""bd"" Background=""#17171E"" BorderBrush=""#3A3A4C"" BorderThickness=""1"" CornerRadius=""5"">
                      <Grid>
                        <Grid.ColumnDefinitions><ColumnDefinition Width=""*""/><ColumnDefinition Width=""28""/></Grid.ColumnDefinitions>
                        <TextBlock Grid.Column=""1"" Text=""▾"" Foreground=""#A8A8C0"" HorizontalAlignment=""Center"" VerticalAlignment=""Center"" FontSize=""12""/>
                      </Grid>
                    </Border>
                    <ControlTemplate.Triggers>
                      <Trigger Property=""IsMouseOver"" Value=""True"">
                        <Setter TargetName=""bd"" Property=""BorderBrush"" Value=""#9146FF""/>
                      </Trigger>
                    </ControlTemplate.Triggers>
                  </ControlTemplate>
                </ToggleButton.Template>
              </ToggleButton>
              <ContentPresenter IsHitTestVisible=""False"" Content=""{TemplateBinding SelectionBoxItem}"" ContentTemplate=""{TemplateBinding SelectionBoxItemTemplate}"" Margin=""10,0,28,0"" VerticalAlignment=""Center"" HorizontalAlignment=""Left""/>
              <Popup IsOpen=""{TemplateBinding IsDropDownOpen}"" Placement=""Bottom"" AllowsTransparency=""True"" Focusable=""False"" PopupAnimation=""Slide"">
                <Border MinWidth=""{TemplateBinding ActualWidth}"" MaxHeight=""240"" Background=""#1C1C23"" BorderBrush=""#52526B"" BorderThickness=""1"" CornerRadius=""6"" Margin=""0,2,0,0"" Padding=""2"">
                  <ScrollViewer VerticalScrollBarVisibility=""Auto"">
                    <ItemsPresenter/>
                  </ScrollViewer>
                </Border>
              </Popup>
            </Grid>
          </ControlTemplate>
        </Setter.Value>
      </Setter>
    </Style>

    <Style TargetType=""ListBoxItem"">
      <Setter Property=""Foreground"" Value=""#D4D4E4""/>
      <Setter Property=""Padding"" Value=""8,5""/>
      <Setter Property=""Cursor"" Value=""Hand""/>
      <Setter Property=""Template"">
        <Setter.Value>
          <ControlTemplate TargetType=""ListBoxItem"">
            <Border x:Name=""bd"" Background=""Transparent"" CornerRadius=""4"" Padding=""{TemplateBinding Padding}"" Margin=""0,1"">
              <ContentPresenter/>
            </Border>
            <ControlTemplate.Triggers>
              <Trigger Property=""IsMouseOver"" Value=""True"">
                <Setter TargetName=""bd"" Property=""Background"" Value=""#282836""/>
              </Trigger>
              <Trigger Property=""IsSelected"" Value=""True"">
                <Setter TargetName=""bd"" Property=""Background"" Value=""#3A285C""/>
                <Setter Property=""Foreground"" Value=""#FFFFFF""/>
                <Setter Property=""FontWeight"" Value=""SemiBold""/>
              </Trigger>
            </ControlTemplate.Triggers>
          </ControlTemplate>
        </Setter.Value>
      </Setter>
    </Style>

    <Style TargetType=""ScrollBar"">
      <Setter Property=""Width"" Value=""8""/>
      <Setter Property=""MinWidth"" Value=""8""/>
      <Setter Property=""Background"" Value=""#15151C""/>
      <Setter Property=""Template"">
        <Setter.Value>
          <ControlTemplate TargetType=""ScrollBar"">
            <Border Background=""#15151C"" CornerRadius=""4"" Margin=""2,0,0,0"">
              <Track x:Name=""PART_Track"" IsDirectionReversed=""True"">
                <Track.Thumb>
                  <Thumb>
                    <Thumb.Template>
                      <ControlTemplate TargetType=""Thumb"">
                        <Border x:Name=""thumbBd"" Background=""#3A3A4E"" CornerRadius=""4""/>
                        <ControlTemplate.Triggers>
                          <Trigger Property=""IsMouseOver"" Value=""True"">
                            <Setter TargetName=""thumbBd"" Property=""Background"" Value=""#9146FF""/>
                          </Trigger>
                        </ControlTemplate.Triggers>
                      </ControlTemplate>
                    </Thumb.Template>
                  </Thumb>
                </Track.Thumb>
              </Track>
            </Border>
          </ControlTemplate>
        </Setter.Value>
      </Setter>
    </Style>

    <Style x:Key=""GreenButton"" TargetType=""Button"" BasedOn=""{StaticResource DarkButton}"">
      <Setter Property=""Background"" Value=""#143222""/>
      <Setter Property=""BorderBrush"" Value=""#22C55E""/>
      <Setter Property=""Foreground"" Value=""#86EFAC""/>
    </Style>
  </Window.Resources>

  <DockPanel LastChildFill=""True"">
    <!-- HEADER -->
    <Border DockPanel.Dock=""Top"" Background=""{StaticResource BgBar}"" BorderBrush=""{StaticResource BorderSubtle}"" BorderThickness=""0,0,0,1"" Padding=""18,10"">
      <StackPanel Orientation=""Horizontal"" VerticalAlignment=""Center"">
        <TextBlock Text=""🏆 Multirank Settings"" Tag=""i18n:hdr_title"" FontSize=""15"" FontWeight=""Bold"" Foreground=""#F5F5FF"" VerticalAlignment=""Center""/>
        <Border Background=""#2E2248"" BorderBrush=""#6B3FA0"" BorderThickness=""1"" CornerRadius=""10"" Padding=""9,2"" Margin=""12,0,0,0"" VerticalAlignment=""Center"">
          <TextBlock x:Name=""TxtVerBadge"" Text=""v2.0.0-dev"" Foreground=""#C49BFF"" FontSize=""11"" FontWeight=""Bold""/>
        </Border>
        <Border x:Name=""BdChanBadge"" Background=""#142B20"" BorderBrush=""#22C55E"" BorderThickness=""1"" CornerRadius=""10"" Padding=""9,2"" Margin=""8,0,0,0"" VerticalAlignment=""Center"">
          <TextBlock x:Name=""TxtChanBadge"" Text=""CHANNEL: STABLE"" Foreground=""#4ADE80"" FontSize=""11"" FontWeight=""Bold""/>
        </Border>
      </StackPanel>
    </Border>

    <!-- NAV TABS -->
    <Border DockPanel.Dock=""Top"" Background=""{StaticResource BgNav}"" BorderBrush=""{StaticResource BorderSubtle}"" BorderThickness=""0,0,0,1"" Padding=""12,0"">
      <StackPanel Orientation=""Horizontal"">
        <Button x:Name=""NavBtn0"" Content=""1. Allgemein"" Tag=""i18n:nav_0"" Style=""{StaticResource NavButton}""/>
        <Button x:Name=""NavBtn1"" Content=""2. Rangsysteme"" Tag=""i18n:nav_1"" Style=""{StaticResource NavButton}""/>
        <Button x:Name=""NavBtn2"" Content=""3. Sprache &amp; Texte"" Tag=""i18n:nav_2"" Style=""{StaticResource NavButton}""/>
        <Button x:Name=""NavBtn3"" Content=""4. Update &amp; Kanal"" Tag=""i18n:nav_3"" Style=""{StaticResource NavButton}""/>
        <Button x:Name=""NavBtn4"" Content=""5. System &amp; Status"" Tag=""i18n:nav_4"" Style=""{StaticResource NavButton}""/>
        <Button x:Name=""NavBtn5"" Content=""6. Changelog"" Tag=""i18n:nav_5"" Style=""{StaticResource NavButton}""/>
      </StackPanel>
    </Border>

    <!-- FOOTER -->
    <Border DockPanel.Dock=""Bottom"" Background=""{StaticResource BgBar}"" BorderBrush=""{StaticResource BorderSubtle}"" BorderThickness=""0,1,0,0"" Padding=""18,10"">
      <Grid>
        <Grid.ColumnDefinitions>
          <ColumnDefinition Width=""*""/>
          <ColumnDefinition Width=""Auto""/>
        </Grid.ColumnDefinitions>
        <TextBlock x:Name=""TxtFooterStatus"" Text=""Bereit."" Foreground=""#9A9AB0"" VerticalAlignment=""Center"" FontSize=""12""/>
        <StackPanel Grid.Column=""1"" Orientation=""Horizontal"">
          <Button x:Name=""BtnDefaults"" Content=""↺ Standardwerte"" Tag=""i18n:btn_defaults"" Style=""{StaticResource DarkButton}"" Margin=""0,0,8,0"" MinWidth=""125""/>
          <Button x:Name=""BtnCancel"" Content=""Schließen"" Tag=""i18n:btn_close"" Style=""{StaticResource DarkButton}"" Margin=""0,0,8,0""/>
          <Button x:Name=""BtnSave"" Content=""💾 Speichern"" Tag=""i18n:btn_save"" Style=""{StaticResource PrimaryButton}"" MinWidth=""125""/>
        </StackPanel>
      </Grid>
    </Border>

    <!-- CONTENT AREA -->
    <Grid Margin=""18,16"">
      <!-- TAB 1: ALLGEMEIN -->
      <Grid x:Name=""TabPanel0"" Visibility=""Visible"">
        <Grid.RowDefinitions>
          <RowDefinition Height=""Auto""/>
          <RowDefinition Height=""12""/>
          <RowDefinition Height=""*""/>
        </Grid.RowDefinitions>

        <Border Grid.Row=""0"" Style=""{StaticResource CardStyle}"" Padding=""12,8"">
          <StackPanel Orientation=""Horizontal"">
            <Button x:Name=""Tab1SubBtn0"" Content=""⚙️ Allgemein"" Tag=""i18n:subtab_general"" Style=""{StaticResource DarkButton}"" Margin=""0,0,8,0"" Padding=""14,6""/>
            <Button x:Name=""Tab1SubBtn1"" Content=""🔧 Erweitert (Variablen)"" Tag=""i18n:subtab_vars"" Style=""{StaticResource DarkButton}"" Padding=""14,6""/>
          </StackPanel>
        </Border>

        <!-- TAB 1 SUBMENÜ 0: ALLGEMEIN -->
        <Grid x:Name=""Tab1SubPanel0"" Grid.Row=""2"" Visibility=""Visible"">
        <Grid.ColumnDefinitions>
          <ColumnDefinition Width=""*""/>
          <ColumnDefinition Width=""16""/>
          <ColumnDefinition Width=""*""/>
        </Grid.ColumnDefinitions>

        <Border Grid.Column=""0"" Style=""{StaticResource CardStyle}"">
          <StackPanel>
            <TextBlock Text=""⚙️ MULTIRANK GRUNDEINSTELLUNGEN"" Tag=""i18n:t1_base_title"" Style=""{StaticResource CardTitleStyle}""/>
            <Border Height=""1"" Background=""#30303E"" Margin=""0,0,0,12""/>

            <CheckBox x:Name=""ChkSendChat"" Content=""Chat-Antworten aktivieren (multirankSendChatResponses)"" Tag=""i18n:t1_chk_chat"" Style=""{StaticResource DarkCheckBox}"" Margin=""0,0,0,14""/>

            <TextBlock Text=""Bot-Gruppe zum Ignorieren (multirankBotGroupName)"" Tag=""i18n:t1_bot_lbl"" Margin=""0,0,0,4""/>
            <TextBox x:Name=""TxtBotGroup"" Style=""{StaticResource DarkTextBox}"" Margin=""0,0,0,4""/>
            <TextBlock Text=""Streamer.bot User-Gruppe (z. B. Bots), deren Accounts keine WatchPoints erhalten und nicht im Leaderboard erscheinen."" Tag=""i18n:t1_bot_hint"" Style=""{StaticResource HintStyle}"" Margin=""0,0,0,14""/>

            <TextBlock Text=""Benutzerdefinierter Export-/Backup-Ordner (optional)"" Tag=""i18n:t1_bkp_lbl"" Margin=""0,0,0,4""/>
            <TextBox x:Name=""TxtBackupFolder"" Style=""{StaticResource DarkTextBox}"" Margin=""0,0,0,4""/>
            <TextBlock Text=""Leer lassen für Standard: plugins\sbot_multirank\data\backups"" Tag=""i18n:t1_bkp_hint"" Style=""{StaticResource HintStyle}""/>
          </StackPanel>
        </Border>

        <Border Grid.Column=""2"" Style=""{StaticResource CardStyle}"">
          <StackPanel>
            <TextBlock Text=""🏆 RANGSYSTEME &amp; BEFEHLE"" Tag=""i18n:t1_info_title"" Style=""{StaticResource CardTitleStyle}""/>
            <Border Height=""1"" Background=""#30303E"" Margin=""0,0,0,12""/>
            <Border Background=""#17171E"" BorderBrush=""#3E3E54"" BorderThickness=""1"" CornerRadius=""6"" Padding=""12,10"" Margin=""0,0,0,12"">
              <TextBlock Text=""Multirank unterstützt beliebig viele parallele Rang- &amp; Punktesysteme (z. B. Giveaway, Zelda).&#10;&#10;Mit Multi-Abfragen (!top10 / !rank) lassen sich mehrere Systeme gleichzeitig über benannte Presets (Tab 2) oder das Argument rankSystemNames abfragen."" Tag=""i18n:t1_info_body"" Style=""{StaticResource HintStyle}"" LineHeight=""18""/>
            </Border>
            <Border Background=""#17171E"" BorderBrush=""#3E3E54"" BorderThickness=""1"" CornerRadius=""6"" Padding=""12,10"">
              <TextBlock Text=""Broadcaster-Update-Befehle:&#10;• !multirankUpdate — Prüft auf neue Version&#10;• !multirankGetUpdate [full] [stable|dev] — Lädt update.sb / import.sb herunter"" Tag=""i18n:t1_upd_hint"" Style=""{StaticResource HintStyle}"" LineHeight=""18""/>
            </Border>
          </StackPanel>
        </Border>
      </Grid>
        <!-- TAB 1 SUBMENÜ 1: ERWEITERT (LIVE-VARIABLEN-EDITOR) -->
        <Grid x:Name=""Tab1SubPanel1"" Grid.Row=""2"" Visibility=""Collapsed"">
          <Grid.RowDefinitions>
            <RowDefinition Height=""Auto""/>
            <RowDefinition Height=""10""/>
            <RowDefinition Height=""*""/>
          </Grid.RowDefinitions>

          <Border Grid.Row=""0"" Style=""{StaticResource CardStyle}"" Padding=""12,8"">
            <Grid>
              <Grid.ColumnDefinitions>
                <ColumnDefinition Width=""185""/>
                <ColumnDefinition Width=""8""/>
                <ColumnDefinition Width=""*""/>
                <ColumnDefinition Width=""8""/>
                <ColumnDefinition Width=""Auto""/>
              </Grid.ColumnDefinitions>
              <ComboBox x:Name=""CmbVarCat"" Grid.Column=""0""/>
              <TextBox x:Name=""TxtVarSearch"" Grid.Column=""2"" Style=""{StaticResource DarkTextBox}"" Tag=""i18n:|tip:var_search_tip"" ToolTip=""Nach Variablenname oder Beschreibung filtern""/>
              <Button x:Name=""BtnVarReload"" Grid.Column=""4"" Content=""🔄 Live laden"" Tag=""i18n:var_btn_reload"" Style=""{StaticResource PrimaryButton}"" Padding=""12,5""/>
            </Grid>
          </Border>

          <Grid Grid.Row=""2"">
            <Grid.ColumnDefinitions>
              <ColumnDefinition Width=""*""/>
              <ColumnDefinition Width=""14""/>
              <ColumnDefinition Width=""380""/>
            </Grid.ColumnDefinitions>

            <Border Grid.Column=""0"" Style=""{StaticResource CardStyle}"" Padding=""12,10"">
              <DockPanel LastChildFill=""True"">
                <TextBlock DockPanel.Dock=""Top"" Text=""📋 STREAMER.BOT GLOBAL VARIABLES (LIVE)"" Tag=""i18n:var_list_title"" Style=""{StaticResource CardTitleStyle}""/>
                <ListBox x:Name=""ListPluginVars"" Background=""#16161D"" BorderBrush=""#323242"" Foreground=""#ECECF4"" FontFamily=""Consolas"" FontSize=""12""/>
              </DockPanel>
            </Border>

            <Border Grid.Column=""2"" Style=""{StaticResource CardStyle}"" Padding=""12,10"">
              <DockPanel LastChildFill=""False"">
                <StackPanel DockPanel.Dock=""Top"">
                  <TextBlock Text=""✏️ WERT KORRIGIEREN / LIVE SETZEN"" Tag=""i18n:var_edit_title"" Style=""{StaticResource CardTitleStyle}""/>
                  <Border Height=""1"" Background=""#30303E"" Margin=""0,0,0,10""/>

                  <TextBlock x:Name=""TxtVarSelKey"" Text=""—"" FontFamily=""Consolas"" FontSize=""13.5"" FontWeight=""Bold"" Foreground=""#C49BFF""/>
                  <TextBlock x:Name=""TxtVarSelDesc"" Text=""Wähle links eine Variable aus."" Tag=""i18n:var_select_hint"" Style=""{StaticResource HintStyle}"" Margin=""0,2,0,10""/>

                  <!-- INT / LONG EDITOR -->
                  <StackPanel x:Name=""PnlVarEditInt"" Visibility=""Collapsed"" Margin=""0,0,0,10"">
                    <TextBlock Text=""Ganzzahl-Wert:"" Tag=""i18n:var_int_lbl"" Style=""{StaticResource HintStyle}"" Margin=""0,0,0,4""/>
                    <TextBox x:Name=""TxtVarIntVal"" Style=""{StaticResource DarkTextBox}"" FontFamily=""Consolas"" FontSize=""13""/>
                    <WrapPanel Margin=""0,6,0,0"">
                      <Button x:Name=""BtnVarMinus10"" Content=""-10"" Style=""{StaticResource DarkButton}"" Padding=""8,3"" Margin=""0,0,5,0""/>
                      <Button x:Name=""BtnVarMinus1"" Content=""-1"" Style=""{StaticResource DarkButton}"" Padding=""8,3"" Margin=""0,0,5,0""/>
                      <Button x:Name=""BtnVarPlus1"" Content=""+1"" Style=""{StaticResource DarkButton}"" Padding=""8,3"" Margin=""0,0,5,0""/>
                      <Button x:Name=""BtnVarPlus10"" Content=""+10"" Style=""{StaticResource DarkButton}"" Padding=""8,3"" Margin=""0,0,5,0""/>
                      <Button x:Name=""BtnVarZero"" Content=""= 0"" Style=""{StaticResource DarkButton}"" Padding=""8,3""/>
                    </WrapPanel>
                  </StackPanel>

                  <!-- BOOL EDITOR -->
                  <StackPanel x:Name=""PnlVarEditBool"" Visibility=""Collapsed"" Margin=""0,0,0,10"">
                    <TextBlock Text=""Status (Boolean):"" Tag=""i18n:var_bool_lbl"" Style=""{StaticResource HintStyle}"" Margin=""0,0,0,6""/>
                    <Grid>
                      <Grid.ColumnDefinitions><ColumnDefinition Width=""*""/><ColumnDefinition Width=""8""/><ColumnDefinition Width=""*""/></Grid.ColumnDefinitions>
                      <Button x:Name=""BtnVarBoolTrue"" Grid.Column=""0"" Content=""🟢 true"" Style=""{StaticResource GreenButton}"" Padding=""8,6""/>
                      <Button x:Name=""BtnVarBoolFalse"" Grid.Column=""2"" Content=""🔴 false"" Style=""{StaticResource DangerButton}"" Padding=""8,6""/>
                    </Grid>
                  </StackPanel>

                  <!-- STRING EDITOR -->
                  <StackPanel x:Name=""PnlVarEditStr"" Visibility=""Visible"" Margin=""0,0,0,10"">
                    <TextBlock Text=""Text-Wert:"" Tag=""i18n:var_str_lbl"" Style=""{StaticResource HintStyle}"" Margin=""0,0,0,4""/>
                    <TextBox x:Name=""TxtVarStrVal"" Style=""{StaticResource DarkTextBox}"" FontFamily=""Consolas"" AcceptsReturn=""True"" TextWrapping=""Wrap"" Height=""66"" VerticalContentAlignment=""Top""/>
                  </StackPanel>

                  <Grid Margin=""0,2,0,0"">
                    <Grid.ColumnDefinitions><ColumnDefinition Width=""*""/><ColumnDefinition Width=""6""/><ColumnDefinition Width=""Auto""/><ColumnDefinition Width=""6""/><ColumnDefinition Width=""Auto""/></Grid.ColumnDefinitions>
                    <Button x:Name=""BtnVarApply"" Grid.Column=""0"" Content=""✅ Live setzen"" Tag=""i18n:var_btn_apply"" Style=""{StaticResource GreenButton}"" Padding=""10,6""/>
                    <Button x:Name=""BtnVarReset"" Grid.Column=""2"" Content=""↺ Standard"" Tag=""i18n:var_btn_reset"" Style=""{StaticResource DarkButton}"" Padding=""10,6""/>
                    <Button x:Name=""BtnVarUnset"" Grid.Column=""4"" Content=""🗑️"" Tag=""i18n:|tip:var_unset_tip"" Style=""{StaticResource DangerButton}"" Padding=""10,6"" ToolTip=""Variable in Streamer.bot löschen (Unset)""/>
                  </Grid>
                </StackPanel>

                <!-- FREIE VARIABLE -->
                <Border DockPanel.Dock=""Bottom"" Background=""#17171E"" BorderBrush=""#323242"" BorderThickness=""1"" CornerRadius=""6"" Padding=""10,8"">
                  <StackPanel>
                    <TextBlock Text=""➕ Freie Global-Variable setzen"" Tag=""i18n:var_custom_title"" FontWeight=""Bold"" FontSize=""11.5"" Foreground=""#C4C4DC"" Margin=""0,0,0,6""/>
                    <Grid Margin=""0,0,0,6"">
                      <Grid.ColumnDefinitions><ColumnDefinition Width=""*""/><ColumnDefinition Width=""6""/><ColumnDefinition Width=""82""/></Grid.ColumnDefinitions>
                      <TextBox x:Name=""TxtCustomVarKey"" Grid.Column=""0"" Style=""{StaticResource DarkTextBox}"" FontFamily=""Consolas"" ToolTip=""Variablenname (z. B. sbot_multirank_custom)""/>
                      <ComboBox x:Name=""CmbCustomVarType"" Grid.Column=""2""/>
                    </Grid>
                    <Grid>
                      <Grid.ColumnDefinitions><ColumnDefinition Width=""*""/><ColumnDefinition Width=""6""/><ColumnDefinition Width=""Auto""/></Grid.ColumnDefinitions>
                      <TextBox x:Name=""TxtCustomVarVal"" Grid.Column=""0"" Style=""{StaticResource DarkTextBox}"" FontFamily=""Consolas""/>
                      <Button x:Name=""BtnCustomVarApply"" Grid.Column=""2"" Content=""Setzen"" Tag=""i18n:var_custom_apply"" Style=""{StaticResource PrimaryButton}"" Padding=""10,4""/>
                    </Grid>
                  </StackPanel>
                </Border>
              </DockPanel>
            </Border>
          </Grid>
        </Grid>
      </Grid>

      <!-- TAB 2: RANGSYSTEME & MULTI-ABFRAGEN -->
      <Grid x:Name=""TabPanel1"" Visibility=""Collapsed"">
        <Grid.RowDefinitions>
          <RowDefinition Height=""Auto""/>
          <RowDefinition Height=""12""/>
          <RowDefinition Height=""*""/>
        </Grid.RowDefinitions>

        <Border Grid.Row=""0"" Background=""#191920"" BorderBrush=""#323242"" BorderThickness=""1"" CornerRadius=""8"" Padding=""8,6"">
          <StackPanel Orientation=""Horizontal"">
            <Button x:Name=""Tab2SubBtn0"" Content=""🏆 Rangsysteme"" Tag=""i18n:t2_sub_ranks"" Style=""{StaticResource DarkButton}"" Margin=""0,0,8,0"" Padding=""14,6""/>
            <Button x:Name=""Tab2SubBtn1"" Content=""📋 Multi-Abfragen (!top10 / !rank)"" Tag=""i18n:t2_sub_multi"" Style=""{StaticResource DarkButton}"" Padding=""14,6""/>
          </StackPanel>
        </Border>

        <!-- SUB-TAB 2.1: RANGSYSTEME FINDEN, VERWALTEN & ERSTELLEN -->
        <Grid x:Name=""Tab2SubPanel0"" Grid.Row=""2"" Visibility=""Visible"">
          <Grid.ColumnDefinitions>
            <ColumnDefinition Width=""260""/>
            <ColumnDefinition Width=""14""/>
            <ColumnDefinition Width=""*""/>
          </Grid.ColumnDefinitions>

          <Border Grid.Column=""0"" Style=""{StaticResource CardStyle}"">
            <DockPanel LastChildFill=""True"">
              <StackPanel DockPanel.Dock=""Top"">
                <TextBlock Text=""🏆 ERKANNTE RANGSYSTEME"" Tag=""i18n:t2_detected_title"" Style=""{StaticResource CardTitleStyle}""/>
                <Border Height=""1"" Background=""#30303E"" Margin=""0,0,0,10""/>
                <Grid Margin=""0,0,0,8"">
                  <Grid.ColumnDefinitions>
                    <ColumnDefinition Width=""*""/>
                    <ColumnDefinition Width=""8""/>
                    <ColumnDefinition Width=""*""/>
                  </Grid.ColumnDefinitions>
                  <Button x:Name=""BtnRankSysNew"" Grid.Column=""0"" Content=""➕ Neu"" Tag=""i18n:t2_btn_new"" Style=""{StaticResource PrimaryButton}"" Padding=""8,6""/>
                  <Button x:Name=""BtnRankSysScan"" Grid.Column=""2"" Content=""🔄 Scannen"" Tag=""i18n:t2_btn_scan"" Style=""{StaticResource DarkButton}"" Padding=""8,6""/>
                </Grid>
              </StackPanel>

              <StackPanel DockPanel.Dock=""Bottom"" Margin=""0,10,0,0"">
                <Border Height=""1"" Background=""#30303E"" Margin=""0,0,0,8""/>
                <TextBlock Text=""🔍 SYSTEM SUCHEN / AUFNEHMEN"" Tag=""i18n:t2_discover_title"" Style=""{StaticResource CardTitleStyle}"" Margin=""0,0,0,4""/>
                <TextBlock Text=""Prüft, ob ein System bereits in Streamer.bot existiert, und nimmt es in die Liste auf."" Tag=""i18n:t2_discover_hint"" Style=""{StaticResource HintStyle}"" Margin=""0,0,0,6""/>
                <Grid>
                  <Grid.ColumnDefinitions>
                    <ColumnDefinition Width=""*""/>
                    <ColumnDefinition Width=""6""/>
                    <ColumnDefinition Width=""Auto""/>
                  </Grid.ColumnDefinitions>
                  <TextBox x:Name=""TxtRankDiscover"" Grid.Column=""0"" Style=""{StaticResource DarkTextBox}""/>
                  <Button x:Name=""BtnRankDiscover"" Grid.Column=""2"" Content=""Prüfen"" Tag=""i18n:t2_btn_check"" Style=""{StaticResource DarkButton}"" Padding=""10,6""/>
                </Grid>
              </StackPanel>

              <ListBox x:Name=""LstRankSystems"" Background=""#17171E"" BorderBrush=""#323242"" BorderThickness=""1"" Padding=""4""/>
            </DockPanel>
          </Border>

          <Border Grid.Column=""2"" Style=""{StaticResource CardStyle}"">
            <DockPanel LastChildFill=""True"">
              <StackPanel DockPanel.Dock=""Top"">
                <Grid Margin=""0,0,0,6"">
                  <Grid.ColumnDefinitions>
                    <ColumnDefinition Width=""*""/>
                    <ColumnDefinition Width=""Auto""/>
                  </Grid.ColumnDefinitions>
                  <TextBlock Grid.Column=""0"" Text=""✨ RANGSYSTEM BEARBEITEN / NEU ERSTELLEN"" Tag=""i18n:t2_edit_title"" Style=""{StaticResource CardTitleStyle}"" Margin=""0""/>
                  <TextBlock x:Name=""TxtRankSysStats"" Grid.Column=""1"" Text="""" Foreground=""#9A9AB0"" FontSize=""11.5"" VerticalAlignment=""Center""/>
                </Grid>
                <Border Height=""1"" Background=""#30303E"" Margin=""0,0,0,10""/>

                <Grid Margin=""0,0,0,8"">
                  <Grid.ColumnDefinitions>
                    <ColumnDefinition Width=""*""/>
                    <ColumnDefinition Width=""12""/>
                    <ColumnDefinition Width=""110""/>
                  </Grid.ColumnDefinitions>
                  <StackPanel Grid.Column=""0"">
                    <TextBlock Text=""Rangsystem-Name (z. B. Potsgeworfen, Zelda, Saison1)"" Tag=""i18n:t2_sys_name_lbl"" FontSize=""12"" Margin=""0,0,0,4""/>
                    <TextBox x:Name=""TxtRankSysName"" Style=""{StaticResource DarkTextBox}""/>
                  </StackPanel>
                  <StackPanel Grid.Column=""2"">
                    <TextBlock Text=""Punkte/Tick"" Tag=""i18n:t2_pts_tick_lbl"" FontSize=""12"" Margin=""0,0,0,4""/>
                    <TextBox x:Name=""TxtRankTimerPts"" Style=""{StaticResource DarkTextBox}"" Text=""1""/>
                  </StackPanel>
                </Grid>

                <Grid Margin=""0,0,0,8"">
                  <Grid.ColumnDefinitions>
                    <ColumnDefinition Width=""*""/>
                    <ColumnDefinition Width=""10""/>
                    <ColumnDefinition Width=""*""/>
                    <ColumnDefinition Width=""10""/>
                    <ColumnDefinition Width=""*""/>
                    <ColumnDefinition Width=""10""/>
                    <ColumnDefinition Width=""*""/>
                  </Grid.ColumnDefinitions>
                  <StackPanel Grid.Column=""0"">
                    <TextBlock Text=""Rank-Command"" Tag=""i18n:t2_cmd_rank"" FontSize=""11.5"" Foreground=""#B8B8CE"" Margin=""0,0,0,3""/>
                    <TextBox x:Name=""TxtRankCmdRank"" Style=""{StaticResource DarkTextBox}""/>
                  </StackPanel>
                  <StackPanel Grid.Column=""2"">
                    <TextBlock Text=""Top10-Command"" Tag=""i18n:t2_cmd_lb"" FontSize=""11.5"" Foreground=""#B8B8CE"" Margin=""0,0,0,3""/>
                    <TextBox x:Name=""TxtRankCmdLb"" Style=""{StaticResource DarkTextBox}""/>
                  </StackPanel>
                  <StackPanel Grid.Column=""4"">
                    <TextBlock Text=""Add-Command (Mod)"" Tag=""i18n:t2_cmd_add"" FontSize=""11.5"" Foreground=""#B8B8CE"" Margin=""0,0,0,3""/>
                    <TextBox x:Name=""TxtRankCmdAdd"" Style=""{StaticResource DarkTextBox}""/>
                  </StackPanel>
                  <StackPanel Grid.Column=""6"">
                    <TextBlock Text=""Set-Command (Mod)"" Tag=""i18n:t2_cmd_set"" FontSize=""11.5"" Foreground=""#B8B8CE"" Margin=""0,0,0,3""/>
                    <TextBox x:Name=""TxtRankCmdSet"" Style=""{StaticResource DarkTextBox}""/>
                  </StackPanel>
                </Grid>

                <StackPanel Orientation=""Horizontal"" Margin=""0,0,0,8"">
                  <CheckBox x:Name=""ChkRankCmdsEnabled"" Content=""Commands beim Import aktivieren"" Tag=""i18n:t2_chk_cmds_en"" IsChecked=""True"" Style=""{StaticResource DarkCheckBox}"" FontSize=""12"" Margin=""0,0,18,0""/>
                  <CheckBox x:Name=""ChkRankIncludeTimer"" Content=""Watchtime-Timer-Action (Present Viewers) mit erzeugen"" Tag=""i18n:t2_chk_timer"" IsChecked=""False"" Style=""{StaticResource DarkCheckBox}"" FontSize=""12""/>
                </StackPanel>

                <TextBlock Text=""Rang-Definitionen (eine Zeile pro Rang: Rangname;Punkte)"" Tag=""i18n:t2_defs_lbl"" FontSize=""12"" Margin=""0,0,0,4""/>
              </StackPanel>

              <StackPanel DockPanel.Dock=""Bottom"" Margin=""0,10,0,0"">
                <TextBlock x:Name=""TxtRankActionStatus"" Text=""Erstellt die Gruppe [sbot_multirank] Multirank - &lt;Name&gt; inkl. addPoints(), setWatchPoints(), User-Rank, Leaderboard &amp; Admin-Actions als .sb-Paket."" Tag=""i18n:t2_action_hint"" Style=""{StaticResource HintStyle}"" Margin=""0,0,0,8""/>
                <WrapPanel Orientation=""Horizontal"">
                  <Button x:Name=""BtnRankSaveLive"" Content=""💾 Ränge live speichern"" Tag=""i18n:t2_btn_save_live"" Style=""{StaticResource GreenButton}"" Margin=""0,0,8,0"" Padding=""12,7""/>
                  <Button x:Name=""BtnRankExportSb"" Content=""📦 .sb-Paket erstellen &amp; kopieren"" Tag=""i18n:t2_btn_export_sb"" Style=""{StaticResource PrimaryButton}"" Margin=""0,0,8,0"" Padding=""12,7""/>
                  <Button x:Name=""BtnRankOpenExports"" Content=""📂 Exports-Ordner"" Tag=""i18n:t2_btn_exports_dir"" Style=""{StaticResource DarkButton}"" Margin=""0,0,8,0"" Padding=""12,7""/>
                  <Button x:Name=""BtnRankDelete"" Content=""🗑️ System löschen"" Tag=""i18n:t2_btn_delete_sys"" Style=""{StaticResource DangerButton}"" Padding=""12,7""/>
                </WrapPanel>
              </StackPanel>

              <TextBox x:Name=""TxtRankDefs"" Style=""{StaticResource DarkTextBox}"" AcceptsReturn=""True"" VerticalScrollBarVisibility=""Auto"" FontFamily=""Consolas"" FontSize=""12"" VerticalContentAlignment=""Top""/>
            </DockPanel>
          </Border>
        </Grid>

        <!-- SUB-TAB 2.2: MULTI-ABFRAGEN (!top10 / !rank) -->
        <Grid x:Name=""Tab2SubPanel1"" Grid.Row=""2"" Visibility=""Collapsed"">
          <Grid.ColumnDefinitions>
            <ColumnDefinition Width=""260""/>
            <ColumnDefinition Width=""14""/>
            <ColumnDefinition Width=""*""/>
          </Grid.ColumnDefinitions>

          <Border Grid.Column=""0"" Style=""{StaticResource CardStyle}"">
            <DockPanel LastChildFill=""True"">
              <StackPanel DockPanel.Dock=""Top"">
                <TextBlock Text=""📋 MULTI-ABFRAGE-PRESETS"" Tag=""i18n:t2_multi_title"" Style=""{StaticResource CardTitleStyle}""/>
                <Border Height=""1"" Background=""#30303E"" Margin=""0,0,0,10""/>
                <Grid Margin=""0,0,0,10"">
                  <Grid.ColumnDefinitions>
                    <ColumnDefinition Width=""*""/>
                    <ColumnDefinition Width=""8""/>
                    <ColumnDefinition Width=""*""/>
                  </Grid.ColumnDefinitions>
                  <Button x:Name=""BtnMultiAdd"" Grid.Column=""0"" Content=""➕ Neu"" Tag=""i18n:t2_btn_new"" Style=""{StaticResource PrimaryButton}"" Padding=""8,6""/>
                  <Button x:Name=""BtnMultiDelete"" Grid.Column=""2"" Content=""🗑️ Löschen"" Tag=""i18n:t2_btn_del"" Style=""{StaticResource DangerButton}"" Padding=""8,6""/>
                </Grid>
              </StackPanel>

              <StackPanel DockPanel.Dock=""Bottom"" Margin=""0,12,0,0"">
                <Border Height=""1"" Background=""#30303E"" Margin=""0,0,0,10""/>
                <TextBlock Text=""⚙️ GLOBALE MULTI-DEFAULTS"" Tag=""i18n:t2_multi_def_title"" Style=""{StaticResource CardTitleStyle}""/>
                <TextBlock Text=""Standard-Pause zwischen Nachrichten (ms)"" Tag=""i18n:t2_multi_def_delay"" FontSize=""12"" Margin=""0,0,0,4""/>
                <TextBox x:Name=""TxtMultiDefaultDelay"" Style=""{StaticResource DarkTextBox}"" Margin=""0,0,0,8""/>
                <CheckBox x:Name=""ChkMultiDefaultSkipEmpty"" Content=""Leere Systeme standardmäßig überspringen"" Tag=""i18n:t2_multi_def_skip"" Style=""{StaticResource DarkCheckBox}"" FontSize=""12""/>
              </StackPanel>

              <ListBox x:Name=""LstMultiPresets"" Background=""#17171E"" BorderBrush=""#323242"" BorderThickness=""1"" Padding=""4""/>
            </DockPanel>
          </Border>

          <Border Grid.Column=""2"" Style=""{StaticResource CardStyle}"">
            <DockPanel LastChildFill=""False"">
              <StackPanel DockPanel.Dock=""Top"">
                <TextBlock Text=""✏️ PRESET-KONFIGURATION (!top10 / !rank)"" Tag=""i18n:t2_preset_title"" Style=""{StaticResource CardTitleStyle}""/>
                <Border Height=""1"" Background=""#30303E"" Margin=""0,0,0,12""/>

                <TextBlock Text=""Preset-Name (für Action-Argument multiPreset)"" Tag=""i18n:t2_preset_name"" Margin=""0,0,0,4""/>
                <TextBox x:Name=""TxtMultiName"" Style=""{StaticResource DarkTextBox}"" Margin=""0,0,0,10""/>

                <TextBlock Text=""Rangsysteme (kommagetrennt, in Ausgabereihenfolge, max. 10)"" Tag=""i18n:t2_preset_sys"" Margin=""0,0,0,4""/>
                <TextBox x:Name=""TxtMultiSystems"" Style=""{StaticResource DarkTextBox}"" Margin=""0,0,0,4""/>
                <TextBlock Text=""Beispiel: Zelda, Giveaway — gibt nacheinander erst Zelda, dann Giveaway aus."" Tag=""i18n:t2_preset_sys_hint"" Style=""{StaticResource HintStyle}"" Margin=""0,0,0,12""/>

                <Grid Margin=""0,0,0,12"">
                  <Grid.ColumnDefinitions>
                    <ColumnDefinition Width=""*""/>
                    <ColumnDefinition Width=""14""/>
                    <ColumnDefinition Width=""*""/>
                  </Grid.ColumnDefinitions>
                  <StackPanel Grid.Column=""0"">
                    <TextBlock Text=""Top-Plätze für Leaderboard (1–25)"" Tag=""i18n:t2_preset_top"" Margin=""0,0,0,4""/>
                    <TextBox x:Name=""TxtMultiTopPlaces"" Style=""{StaticResource DarkTextBox}""/>
                  </StackPanel>
                  <StackPanel Grid.Column=""2"">
                    <TextBlock Text=""Pause zwischen Chat-Nachrichten (0–5000 ms)"" Tag=""i18n:t2_preset_delay"" Margin=""0,0,0,4""/>
                    <TextBox x:Name=""TxtMultiDelayMs"" Style=""{StaticResource DarkTextBox}""/>
                  </StackPanel>
                </Grid>

                <CheckBox x:Name=""ChkMultiSkipEmpty"" Content=""Leere / nicht initialisierte Systeme im Chat überspringen"" Tag=""i18n:t2_preset_skip"" Style=""{StaticResource DarkCheckBox}"" Margin=""0,0,0,8""/>
                <CheckBox x:Name=""ChkMultiSendChat"" Content=""Chat-Ausgabe für dieses Preset aktivieren"" Tag=""i18n:t2_preset_chat"" Style=""{StaticResource DarkCheckBox}""/>
              </StackPanel>

              <Border DockPanel.Dock=""Bottom"" Background=""#17171E"" BorderBrush=""#3E3E54"" BorderThickness=""1"" CornerRadius=""6"" Padding=""12,10"">
                <TextBlock x:Name=""TxtMultiUsageHint"" Foreground=""#D0D0E4"" FontFamily=""Consolas"" FontSize=""11.5"" TextWrapping=""Wrap"" LineHeight=""18""/>
              </Border>
            </DockPanel>
          </Border>
        </Grid>
      </Grid>

      <!-- TAB 3: SPRACHE & TEXTE -->
      <Grid x:Name=""TabPanel2"" Visibility=""Collapsed"">
        <Grid.ColumnDefinitions>
          <ColumnDefinition Width=""240""/>
          <ColumnDefinition Width=""14""/>
          <ColumnDefinition Width=""*""/>
        </Grid.ColumnDefinitions>

        <Border Grid.Column=""0"" Style=""{StaticResource CardStyle}"">
          <DockPanel LastChildFill=""True"">
            <StackPanel DockPanel.Dock=""Top"">
              <TextBlock Text=""🌍 SPRACHE"" Tag=""i18n:lang_title"" Style=""{StaticResource CardTitleStyle}""/>
              <ComboBox x:Name=""CmbLang"" Margin=""0,0,0,8""/>
              <Button x:Name=""BtnCopyTemplate"" Content=""📋 Vorlage in Custom kopieren"" Tag=""i18n:lang_btn_tpl"" Style=""{StaticResource DarkButton}"" Margin=""0,0,0,12""/>
              <TextBlock Text=""NACHRICHTEN-SCHLÜSSEL"" Tag=""i18n:lang_keys_title"" Style=""{StaticResource CardTitleStyle}""/>
            </StackPanel>
            <ListBox x:Name=""LstMsgKeys"" Background=""#17171E"" BorderBrush=""#323242"" BorderThickness=""1"" Padding=""4""/>
          </DockPanel>
        </Border>

        <Border Grid.Column=""2"" Style=""{StaticResource CardStyle}"">
          <DockPanel LastChildFill=""True"">
            <StackPanel DockPanel.Dock=""Top"">
              <TextBlock Text=""✏️ TEXT-EDITOR &amp; PLATZHALTER"" Tag=""i18n:lang_editor_title"" Style=""{StaticResource CardTitleStyle}""/>
              <Border Height=""1"" Background=""#30303E"" Margin=""0,0,0,10""/>
              <TextBox x:Name=""TxtMsgEditor"" Style=""{StaticResource DarkTextBox}"" Height=""80"" TextWrapping=""Wrap"" AcceptsReturn=""False"" VerticalContentAlignment=""Top"" Margin=""0,0,0,10""/>
              <TextBlock Text=""Klicke auf einen Platzhalter zum Einfügen (im custom-Modus):"" Tag=""i18n:lang_tokens_hint"" Style=""{StaticResource HintStyle}"" Margin=""0,0,0,6""/>
              <WrapPanel x:Name=""PnlTokens"" Margin=""0,0,0,12""/>
              <TextBlock Text=""💬 LIVE-CHAT-VORSCHAU"" Tag=""i18n:lang_preview_title"" Style=""{StaticResource CardTitleStyle}""/>
            </StackPanel>
            <Border Background=""#17171E"" BorderBrush=""#3E3E54"" BorderThickness=""1"" CornerRadius=""6"" Padding=""12,10"" VerticalAlignment=""Top"">
              <TextBlock x:Name=""TxtMsgPreview"" Foreground=""#F0F0F8"" FontSize=""12.5"" TextWrapping=""Wrap""/>
            </Border>
          </DockPanel>
        </Border>
      </Grid>

      <!-- TAB 4: UPDATE & KANAL (CANONICAL 2-COLUMN LAYOUT) -->
      <Grid x:Name=""TabPanel3"" Visibility=""Collapsed"">
        <Grid.ColumnDefinitions>
          <ColumnDefinition Width=""*""/>
          <ColumnDefinition Width=""16""/>
          <ColumnDefinition Width=""*""/>
        </Grid.ColumnDefinitions>

        <Border Grid.Column=""0"" Style=""{StaticResource CardStyle}"">
          <StackPanel>
            <TextBlock Text=""📡 UPDATE-KANAL &amp; AUTOMATIK"" Tag=""i18n:upd_chan_title"" Style=""{StaticResource CardTitleStyle}""/>
            <Border Height=""1"" Background=""#30303E"" Margin=""0,0,0,12""/>

            <Border x:Name=""BdChanStable"" Background=""#17171E"" BorderBrush=""#9146FF"" BorderThickness=""1.5"" CornerRadius=""6"" Padding=""12,10"" Margin=""0,0,0,10"">
              <StackPanel>
                <RadioButton x:Name=""RbChanStable"" GroupName=""UpdChan"" Content=""📦 Stable (GitHub-Releases)"" Tag=""i18n:upd_stable_radio"" Style=""{StaticResource DarkRadio}""/>
                <TextBlock Text=""Stabile Releases von main."" Tag=""i18n:upd_stable_hint"" Style=""{StaticResource HintStyle}"" Margin=""24,4,0,0""/>
              </StackPanel>
            </Border>

            <Border x:Name=""BdChanDev"" Background=""#17171E"" BorderBrush=""#323242"" BorderThickness=""1.5"" CornerRadius=""6"" Padding=""12,10"" Margin=""0,0,0,14"">
              <StackPanel>
                <RadioButton x:Name=""RbChanDev"" GroupName=""UpdChan"" Content=""🧪 Dev / Beta (dev-Branch)"" Tag=""i18n:upd_dev_radio"" Style=""{StaticResource DarkRadio}""/>
                <TextBlock Text=""Neueste Builds direkt vom dev-Branch."" Tag=""i18n:upd_dev_hint"" Style=""{StaticResource HintStyle}"" Margin=""24,4,0,0""/>
              </StackPanel>
            </Border>

            <CheckBox x:Name=""ChkAutoUpd"" Content=""Automatisch auf Updates prüfen (alle 24h)"" Tag=""i18n:upd_auto_chk"" Style=""{StaticResource DarkCheckBox}"" Margin=""0,0,0,10""/>
            <CheckBox x:Name=""ChkNotifyChat"" Content=""Bei neuem Update im Twitch-Chat benachrichtigen"" Tag=""i18n:upd_notify_chk"" Style=""{StaticResource DarkCheckBox}"" Margin=""0,0,0,14""/>

            <Border Height=""1"" Background=""#30303E"" Margin=""0,0,0,12""/>
            <TextBlock Text=""🔑 GITHUB-TOKEN (OPTIONAL, DPAPI-VERSCHLÜSSELT)"" Tag=""i18n:upd_tok_title"" Style=""{StaticResource CardTitleStyle}""/>
            <TextBlock x:Name=""TxtTokenStatus"" Text=""Status: wird geprüft..."" Style=""{StaticResource HintStyle}"" Margin=""0,0,0,6""/>
            <PasswordBox x:Name=""PwdGitHubToken"" Background=""#17171E"" Foreground=""#F0F0F8"" BorderBrush=""#3A3A4C"" BorderThickness=""1"" Padding=""8,5"" CaretBrush=""#F0F0F8"" Margin=""0,0,0,8""/>
            <Grid>
              <Grid.ColumnDefinitions><ColumnDefinition Width=""*""/><ColumnDefinition Width=""8""/><ColumnDefinition Width=""Auto""/></Grid.ColumnDefinitions>
              <Button x:Name=""BtnSaveToken"" Grid.Column=""0"" Content=""🔒 Token verschlüsselt speichern"" Tag=""i18n:upd_tok_save"" Style=""{StaticResource DarkButton}""/>
              <Button x:Name=""BtnClearToken"" Grid.Column=""2"" Content=""🗑️ Entfernen"" Tag=""i18n:upd_tok_clear"" Style=""{StaticResource DangerButton}""/>
            </Grid>
          </StackPanel>
        </Border>

        <Border Grid.Column=""2"" Style=""{StaticResource CardStyle}"">
          <DockPanel LastChildFill=""False"">
            <StackPanel DockPanel.Dock=""Top"">
              <TextBlock Text=""🚀 UPDATE-STEUERUNG"" Tag=""i18n:upd_ctrl_title"" Style=""{StaticResource CardTitleStyle}""/>
              <Border Height=""1"" Background=""#30303E"" Margin=""0,0,0,12""/>

              <Border x:Name=""BdUpdBanner"" Background=""#2E2414"" BorderBrush=""#F59E0B"" BorderThickness=""1.5"" CornerRadius=""6"" Padding=""12,10"" Margin=""0,0,0,12"">
                <StackPanel>
                  <TextBlock Text=""Installierte Version:"" Tag=""i18n:upd_installed_lbl"" Style=""{StaticResource HintStyle}""/>
                  <TextBlock x:Name=""TxtUpdBannerVer"" Text=""v2.0.0-dev (STABLE)"" FontSize=""15"" FontWeight=""Bold"" Foreground=""#FCD34D"" Margin=""0,2,0,2""/>
                  <TextBlock x:Name=""TxtUpdBannerRemote"" Text=""Remote-Version: wird geprüft..."" Foreground=""#FCD34D"" FontSize=""12"" Margin=""0,0,0,2""/>
                  <TextBlock x:Name=""TxtUpdBannerStatus"" Text=""Automatischer Abgleich mit GitHub läuft..."" Foreground=""#FDE68A"" FontSize=""12"" TextWrapping=""Wrap""/>
                </StackPanel>
              </Border>

              <Button x:Name=""BtnCheckNow"" Content=""🔍 Jetzt auf Updates prüfen"" Tag=""i18n:upd_btn_check"" Style=""{StaticResource DarkButton}"" Margin=""0,0,0,8""/>
              <Button x:Name=""BtnDlUpdate"" Content=""⬇️ Update herunterladen (update.sb)"" Tag=""i18n:upd_btn_dl"" Style=""{StaticResource PrimaryButton}"" Margin=""0,0,0,8""/>
              <Button x:Name=""BtnRollback"" Content=""⏪ Rollback auf letztes Stable-Release"" Tag=""i18n:upd_btn_rb"" Style=""{StaticResource AmberButton}"" Margin=""0,0,0,8""/>
              <Button x:Name=""BtnOpenUpdDir"" Content=""📂 Update-Ordner öffnen"" Tag=""i18n:upd_btn_open"" Style=""{StaticResource DarkButton}""/>
            </StackPanel>

            <TextBlock DockPanel.Dock=""Bottom"" Text=""Ablage: plugins\sbot_multirank\updates\&lt;ver|dev-sha&gt;\update.sb"" Style=""{StaticResource HintStyle}""/>
          </DockPanel>
        </Border>
      </Grid>

      <!-- TAB 5: SYSTEM & STATUS -->
      <Grid x:Name=""TabPanel4"" Visibility=""Collapsed"">
        <Grid.ColumnDefinitions>
          <ColumnDefinition Width=""*""/>
          <ColumnDefinition Width=""16""/>
          <ColumnDefinition Width=""*""/>
        </Grid.ColumnDefinitions>

        <Grid Grid.Column=""0"">
          <Grid.RowDefinitions>
            <RowDefinition Height=""Auto""/>
            <RowDefinition Height=""12""/>
            <RowDefinition Height=""*""/>
          </Grid.RowDefinitions>

          <Border Grid.Row=""0"" Style=""{StaticResource CardStyle}"">
            <StackPanel>
              <DockPanel Margin=""0,0,0,8"">
                <TextBlock Text=""📡 LIVE-STATUS"" Tag=""i18n:sys_live_title"" Foreground=""#D7C2FF"" FontWeight=""Bold"" FontSize=""12.5"" VerticalAlignment=""Center""/>
                <StackPanel DockPanel.Dock=""Right"" Orientation=""Horizontal"" HorizontalAlignment=""Right"" VerticalAlignment=""Center"">
                  <Ellipse x:Name=""EllLiveDot"" Width=""8"" Height=""8"" Fill=""#22C55E"" Margin=""0,0,6,0""/>
                  <TextBlock x:Name=""TxtLiveBadge"" Text=""BEREIT"" Foreground=""#4ADE80"" FontSize=""11.5"" FontWeight=""Bold""/>
                </StackPanel>
              </DockPanel>
              <Border Height=""1"" Background=""#30303E"" Margin=""0,0,0,10""/>
              <Border Background=""#17171E"" BorderBrush=""#3E3E54"" BorderThickness=""1"" CornerRadius=""6"" Padding=""12,8"">
                <TextBlock x:Name=""TxtLiveBox"" Foreground=""#E8E8F4"" FontFamily=""Consolas"" FontSize=""11.5"" TextWrapping=""Wrap"" LineHeight=""19""/>
              </Border>
            </StackPanel>
          </Border>

          <Border Grid.Row=""2"" Background=""#23232D"" BorderBrush=""#6B2A34"" BorderThickness=""1"" CornerRadius=""8"" Padding=""16,14"">
            <DockPanel LastChildFill=""False"">
              <StackPanel DockPanel.Dock=""Top"">
                <TextBlock Text=""⚠️ RANGSYSTEM ZURÜCKSETZEN"" Tag=""i18n:sys_reset_title"" Foreground=""#F87171"" FontWeight=""Bold"" FontSize=""12.5"" Margin=""0,0,0,8""/>
                <TextBlock Text=""Rangsystem auswählen oder eingeben:"" Tag=""i18n:sys_reset_lbl"" FontSize=""12"" Margin=""0,0,0,6""/>
                <Grid Margin=""0,0,0,8"">
                  <Grid.ColumnDefinitions>
                    <ColumnDefinition Width=""*""/>
                    <ColumnDefinition Width=""8""/>
                    <ColumnDefinition Width=""Auto""/>
                  </Grid.ColumnDefinitions>
                  <ComboBox x:Name=""CmbResetSystem"" Grid.Column=""0""/>
                  <Button x:Name=""BtnResetRefresh"" Grid.Column=""2"" Content=""🔄"" Tag=""i18n:|tip:sys_reset_tip"" Style=""{StaticResource DarkButton}"" Padding=""10,6"" ToolTip=""Rangsystem-Liste aktualisieren""/>
                </Grid>
                <TextBox x:Name=""TxtResetCustomSystem"" Style=""{StaticResource DarkTextBox}"" Visibility=""Collapsed"" Margin=""0,0,0,8""/>
                <Border x:Name=""BdResetInfo"" Background=""#17171E"" BorderBrush=""#3E3E54"" BorderThickness=""1"" CornerRadius=""6"" Padding=""10,6"" Margin=""0,0,0,6"">
                  <TextBlock x:Name=""TxtResetInfo"" Text=""Prüfe System..."" Foreground=""#9A9AB0"" FontSize=""11.5"" TextAlignment=""Center"" TextWrapping=""Wrap""/>
                </Border>
                <TextBlock Text=""Chat: !resetRank &lt;System&gt; → !resetRank confirm"" Style=""{StaticResource HintStyle}"" TextAlignment=""Center""/>
              </StackPanel>
              <Button x:Name=""BtnResetSystem"" DockPanel.Dock=""Bottom"" Content=""🗑️ Rangsystem zurücksetzen"" Tag=""i18n:sys_reset_btn"" Style=""{StaticResource DangerButton}"" Margin=""0,8,0,0""/>
            </DockPanel>
          </Border>
        </Grid>

        <Border Grid.Column=""2"" Style=""{StaticResource CardStyle}"">
          <DockPanel LastChildFill=""False"">
            <StackPanel DockPanel.Dock=""Top"">
              <TextBlock Text=""🛠️ DIAGNOSE, DEBUG &amp; ABLAGE"" Tag=""i18n:sys_diag_title"" Style=""{StaticResource CardTitleStyle}""/>
              <Border Height=""1"" Background=""#30303E"" Margin=""0,0,0,12""/>

              <CheckBox x:Name=""ChkDebug"" Content=""Erweitertes Debug-Logging im Streamer.bot-Log aktivieren"" Tag=""i18n:sys_debug_chk"" Style=""{StaticResource DarkCheckBox}"" Margin=""0,0,0,14""/>

              <Border Background=""#17171E"" BorderBrush=""#3E3E54"" BorderThickness=""1"" CornerRadius=""6"" Padding=""12,10"" Margin=""0,0,0,14"">
                <TextBlock Text=""💾 Einheitliche Plugin-Ablagestruktur:&#10;• settings.json: plugins\sbot_multirank\data\settings.json&#10;• Auto-Backups: plugins\sbot_multirank\data\backups\ (letzte 10)&#10;• GitHub Token: plugins\sbot_multirank\data\github_token.txt&#10;• Updates: plugins\sbot_multirank\updates\&lt;ver|dev-sha&gt;\"" Style=""{StaticResource HintStyle}"" LineHeight=""18""/>
              </Border>
            </StackPanel>

            <StackPanel DockPanel.Dock=""Bottom"">
              <Grid Margin=""0,0,0,8"">
                <Grid.ColumnDefinitions><ColumnDefinition Width=""*""/> <ColumnDefinition Width=""10""/> <ColumnDefinition Width=""*""/></Grid.ColumnDefinitions>
                <Button x:Name=""BtnOpenPluginDir"" Grid.Column=""0"" Content=""📂 Plugin-Ordner"" Tag=""i18n:sys_btn_plugin_dir"" Style=""{StaticResource DarkButton}""/>
                <Button x:Name=""BtnOpenDataDir"" Grid.Column=""2"" Content=""📁 Data-Ordner"" Tag=""i18n:sys_btn_data_dir"" Style=""{StaticResource DarkButton}""/>
              </Grid>
              <Grid>
                <Grid.ColumnDefinitions><ColumnDefinition Width=""*""/> <ColumnDefinition Width=""10""/> <ColumnDefinition Width=""*""/></Grid.ColumnDefinitions>
                <Button x:Name=""BtnOpenBackupsDir"" Grid.Column=""0"" Content=""🗂️ Backups-Ordner"" Tag=""i18n:sys_btn_backups_dir"" Style=""{StaticResource DarkButton}""/>
                <Button x:Name=""BtnMigrate"" Grid.Column=""2"" Content=""📋 Legacy-Migration"" Tag=""i18n:sys_btn_migrate"" Style=""{StaticResource AmberButton}""/>
              </Grid>
            </StackPanel>
          </DockPanel>
        </Border>
      </Grid>

      <!-- TAB 6: CHANGELOG -->
      <Border x:Name=""TabPanel5"" Visibility=""Collapsed"" Style=""{StaticResource CardStyle}"">
        <DockPanel LastChildFill=""True"">
          <DockPanel DockPanel.Dock=""Top"" Margin=""0,0,0,8"">
            <TextBlock Text=""📜 LETZTE FIXES &amp; ÄNDERUNGEN (GITHUB)"" Foreground=""#D7C2FF"" FontWeight=""Bold"" FontSize=""12.5"" VerticalAlignment=""Center""/>
            <StackPanel DockPanel.Dock=""Right"" Orientation=""Horizontal"" HorizontalAlignment=""Right"">
              <Button x:Name=""BtnClDev"" Content=""🧪 Dev-Commits"" Tag=""i18n:chg_btn_dev"" Style=""{StaticResource DarkButton}"" Padding=""10,5"" Margin=""0,0,6,0""/>
              <Button x:Name=""BtnClRel"" Content=""📦 Releases"" Tag=""i18n:chg_btn_stable"" Style=""{StaticResource DarkButton}"" Padding=""10,5"" Margin=""0,0,10,0""/>
              <Button x:Name=""BtnClRefresh"" Content=""🔄 Aktualisieren"" Tag=""i18n:chg_btn_refresh"" Style=""{StaticResource DarkButton}"" Padding=""10,5"" Margin=""0,0,6,0""/>
              <Button x:Name=""BtnClOpenGitHub"" Content=""🌐 Auf GitHub öffnen"" Tag=""i18n:chg_btn_github"" Style=""{StaticResource DarkButton}"" Padding=""10,5""/>
            </StackPanel>
          </DockPanel>
          <Border DockPanel.Dock=""Top"" Height=""1"" Background=""#30303E"" Margin=""0,0,0,10""/>
          <TextBlock x:Name=""TxtChangelogMeta"" DockPanel.Dock=""Top"" Text=""Klicke auf „Aktualisieren“, um den Verlauf von GitHub zu laden."" Tag=""i18n:chg_meta_init"" Style=""{StaticResource HintStyle}"" Margin=""0,0,0,10""/>
          <ScrollViewer VerticalScrollBarVisibility=""Auto"" HorizontalScrollBarVisibility=""Disabled"">
            <StackPanel x:Name=""PnlChangelogList"" Margin=""0,0,4,0""/>
          </ScrollViewer>
        </DockPanel>
      </Border>
    </Grid>
  </DockPanel>
</Window>";

    private string ResolveInstalledDevShaWithFolderFallback(string rawSha)
    {
        string s = (rawSha ?? "").Trim().ToLowerInvariant();
        if (s.StartsWith("dev-", StringComparison.Ordinal)) s = s.Substring(4).Trim();
        if (string.IsNullOrEmpty(s))
        {
            try
            {
                string updDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "plugins", GitHubRepoName, "updates");
                if (Directory.Exists(updDir))
                {
                    string latestDir = null;
                    DateTime latestWt = DateTime.MinValue;
                    string[] dirs = Directory.GetDirectories(updDir, "dev-*");
                    for (int di = 0; di < dirs.Length; di++)
                    {
                        DateTime wt = Directory.GetLastWriteTimeUtc(dirs[di]);
                        if (wt > latestWt) { latestWt = wt; latestDir = Path.GetFileName(dirs[di]); }
                    }
                    if (!string.IsNullOrEmpty(latestDir) && latestDir.Length > 4)
                        s = latestDir.Substring(4).Trim().ToLowerInvariant();
                }
            }
            catch { }
        }
        return s.Length > 7 ? s.Substring(0, 7) : s;
    }

    // -------------------------------------------------------------------------
    // Responsives Masonry-Kachel-Panel (3 -> 2 -> 1 Spalte, 100% Height)
    // -------------------------------------------------------------------------
    private sealed class MasonryPanel : Panel
    {
        public double MinColumnWidth { get; set; }
        public int MaxColumns { get; set; }
        public double Spacing { get; set; }

        public MasonryPanel()
        {
            MinColumnWidth = 340.0;
            MaxColumns = 3;
            Spacing = 14.0;
        }

        private int GetColumnCount(double availableWidth, int visibleCount)
        {
            int maxAllowed = MaxColumns < 1 ? 1 : MaxColumns;
            if (visibleCount > 0 && visibleCount < maxAllowed)
                maxAllowed = visibleCount;
            if (double.IsInfinity(availableWidth) || double.IsNaN(availableWidth) || availableWidth <= 0)
                return maxAllowed;
            double step = (MinColumnWidth > 1.0 ? MinColumnWidth : 340.0) + Spacing;
            int cols = (int)Math.Floor((availableWidth + Spacing) / step);
            if (cols < 1) cols = 1;
            if (cols > maxAllowed) cols = maxAllowed;
            return cols;
        }

        private static int FindShortestColumn(double[] heights)
        {
            int best = 0;
            double bestVal = heights[0];
            for (int i = 1; i < heights.Length; i++)
            {
                if (heights[i] < bestVal) { bestVal = heights[i]; best = i; }
            }
            return best;
        }

        private static double FindMaxHeight(double[] heights)
        {
            double maxVal = 0.0;
            for (int i = 0; i < heights.Length; i++)
                if (heights[i] > maxVal) maxVal = heights[i];
            return maxVal;
        }

        protected override Size MeasureOverride(Size availableSize)
        {
            int visibleCount = 0;
            for (int i = 0; i < InternalChildren.Count; i++)
                if (InternalChildren[i].Visibility != Visibility.Collapsed) visibleCount++;

            int cols = GetColumnCount(availableSize.Width, visibleCount);
            bool infW = double.IsInfinity(availableSize.Width) || double.IsNaN(availableSize.Width);
            double colWidth = infW ? MinColumnWidth : Math.Floor((availableSize.Width - Spacing * (cols - 1)) / cols);
            if (colWidth < 120.0) colWidth = 120.0;

            double[] colHeights = new double[cols];
            for (int i = 0; i < InternalChildren.Count; i++)
            {
                UIElement child = InternalChildren[i];
                if (child.Visibility == Visibility.Collapsed) continue;
                child.Measure(new Size(colWidth, double.PositiveInfinity));
                int shortest = FindShortestColumn(colHeights);
                if (colHeights[shortest] > 0.0) colHeights[shortest] += Spacing;
                colHeights[shortest] += child.DesiredSize.Height;
            }

            double totalW = infW ? cols * colWidth + Spacing * (cols - 1) : availableSize.Width;
            return new Size(totalW, FindMaxHeight(colHeights));
        }

        protected override Size ArrangeOverride(Size finalSize)
        {
            int visibleCount = 0;
            for (int i = 0; i < InternalChildren.Count; i++)
                if (InternalChildren[i].Visibility != Visibility.Collapsed) visibleCount++;

            int cols = GetColumnCount(finalSize.Width, visibleCount);
            double colWidth = Math.Floor((finalSize.Width - Spacing * (cols - 1)) / cols);
            if (colWidth < 120.0) colWidth = 120.0;

            var colItems = new List<UIElement>[cols];
            for (int c = 0; c < cols; c++) colItems[c] = new List<UIElement>();

            double[] colHeights = new double[cols];
            for (int i = 0; i < InternalChildren.Count; i++)
            {
                UIElement child = InternalChildren[i];
                if (child.Visibility == Visibility.Collapsed) continue;
                int shortest = FindShortestColumn(colHeights);
                if (colHeights[shortest] > 0.0) colHeights[shortest] += Spacing;
                colHeights[shortest] += child.DesiredSize.Height;
                colItems[shortest].Add(child);
            }

            double maxColHeight = FindMaxHeight(colHeights);
            double targetHeight = maxColHeight;
            if (!double.IsInfinity(finalSize.Height) && !double.IsNaN(finalSize.Height) && finalSize.Height > targetHeight)
                targetHeight = finalSize.Height;

            for (int c = 0; c < cols; c++)
            {
                List<UIElement> list = colItems[c];
                if (list.Count == 0) continue;
                double x = c * (colWidth + Spacing);
                double y = 0.0;
                double extra = targetHeight - colHeights[c];
                if (extra < 0.0) extra = 0.0;

                for (int k = 0; k < list.Count; k++)
                {
                    UIElement child = list[k];
                    double h = child.DesiredSize.Height;
                    if (k == list.Count - 1) h += extra;
                    child.Arrange(new Rect(x, y, colWidth, h));
                    y += h + Spacing;
                }
            }

            return new Size(finalSize.Width, targetHeight);
        }
    }

    private static MasonryPanel ConvertContainerToMasonry(FrameworkElement container, double minColumnWidth = 340.0, int maxColumns = 3, double spacing = 14.0)
    {
        if (container == null) return null;
        Panel sourcePanel = container as Panel;
        ScrollViewer targetSv = container as ScrollViewer;
        if (targetSv != null)
            sourcePanel = targetSv.Content as Panel;
        if (sourcePanel == null) return null;

        var rawItems = new List<UIElement>();
        for (int i = 0; i < sourcePanel.Children.Count; i++)
            rawItems.Add(sourcePanel.Children[i]);
        sourcePanel.Children.Clear();

        var cards = new List<UIElement>();
        for (int i = 0; i < rawItems.Count; i++)
        {
            StackPanel sp = rawItems[i] as StackPanel;
            if (sp != null && sp.Children.Count > 0)
            {
                bool allBorders = true;
                for (int j = 0; j < sp.Children.Count; j++)
                    if (!(sp.Children[j] is Border)) { allBorders = false; break; }
                if (allBorders)
                {
                    var sub = new List<UIElement>();
                    for (int j = 0; j < sp.Children.Count; j++) sub.Add(sp.Children[j]);
                    sp.Children.Clear();
                    cards.AddRange(sub);
                    continue;
                }
            }
            cards.Add(rawItems[i]);
        }

        var masonry = new MasonryPanel
        {
            MinColumnWidth = minColumnWidth,
            MaxColumns = maxColumns,
            Spacing = spacing,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            VerticalAlignment = VerticalAlignment.Stretch,
            Margin = new Thickness(0, 0, 4, 8)
        };

        for (int i = 0; i < cards.Count; i++)
        {
            FrameworkElement fe = cards[i] as FrameworkElement;
            if (fe != null)
            {
                fe.Width = double.NaN;
                fe.VerticalAlignment = VerticalAlignment.Stretch;
                fe.Margin = new Thickness(0);
            }
            masonry.Children.Add(cards[i]);
        }

        if (targetSv != null)
        {
            targetSv.VerticalScrollBarVisibility = ScrollBarVisibility.Auto;
            targetSv.HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled;
            targetSv.Content = masonry;
            return masonry;
        }

        Grid hostGrid = container as Grid;
        if (hostGrid != null)
        {
            hostGrid.ColumnDefinitions.Clear();
            hostGrid.RowDefinitions.Clear();
            var sv = new ScrollViewer
            {
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                Content = masonry
            };
            hostGrid.Children.Add(sv);
        }
        return masonry;
    }
}

