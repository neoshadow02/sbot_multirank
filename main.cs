// =============================================================================
// Streamer.bot Multirank System (sbot_multirank)
// Version: 1.0.0
// Author:  NEoShadow02
// Repo:    https://github.com/neoshadow02/sbot_multirank
//
// Compatible with: C# 7.3 / .NET Framework 4.8 (Streamer.bot v0.2.4+ / v1.0+)
// Required References:
//   - C:\Windows\Microsoft.NET\Framework64\v4.0.30319\mscorlib.dll
//   - C:\Windows\Microsoft.NET\Framework64\v4.0.30319\System.dll
//   - C:\Windows\Microsoft.NET\Framework64\v4.0.30319\System.Core.dll
//   - .\Newtonsoft.Json.dll
// =============================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

public class CPHInline
{
    // =========================================================================
    // CONSTANTS & CONFIGURATION KEYS
    // =========================================================================
    private const string ScriptVersion = "1.0.0";
    private const string GitHubRepoOwner = "neoshadow02";
    private const string GitHubRepoName = "sbot_multirank";
    private const string GitHubRepoUrl = "https://github.com/" + GitHubRepoOwner + "/" + GitHubRepoName;
    private const string GitHubLatestReleaseUrl = "https://api.github.com/repos/" + GitHubRepoOwner + "/" + GitHubRepoName + "/releases/latest";
    private const string GitHubReleasesFallbackUrl = "https://github.com/" + GitHubRepoOwner + "/" + GitHubRepoName + "/releases/latest";
    private const string GitHubReleaseUrlPrefix = "https://github.com/" + GitHubRepoOwner + "/" + GitHubRepoName + "/";
    private const string GitHubRawFileUrlTemplate = "https://raw.githubusercontent.com/" + GitHubRepoOwner + "/" + GitHubRepoName + "/{0}/{1}";
    private const string PluginsRootFolderName = "plugins";
    private const string PluginUpdatesFolderName = "updates";
    private const string PluginUpdatesVersionFolderName = "version";
    private const string PluginDataFolderName = "data";
    private const string DefaultBackupFolderName = "backups";
    private const string PluginReadmeLinkFileName = "readme.lnk";
    private const string PluginReadmeUrlFallbackFileName = "readme.url";
    private const string GitHubTokenFileName = "github_token.txt";
    private const string GitHubTokenEnvVar = "SBOT_MULTIRANK_GITHUB_TOKEN";
    private const string LogTag = "[Multirank]";
    private const string GlobalPrefix = "MULTIRANK_";

    private const int UpdateCheckIntervalHours = 24;
    private const int ManualUpdateCooldownSeconds = 15;
    private const int UpdateCheckTimeoutMs = 3000;
    private const int UpdateDownloadTimeoutMs = 10000;
    private const int MaxChatMessageLength = 490;
    private const int MaxLeaderboardEntries = 100;
    private const int MaxTopPlaces = 25;
    private const int MaxRankDefinitions = 200;
    private const int MaxReleaseJsonBytes = 512 * 1024;             // 512 KB
    private const int MaxImportDownloadBytes = 2 * 1024 * 1024;     // 2 MB
    private const int MaxImportDecompressedBytes = 4 * 1024 * 1024; // 4 MB (zip-bomb protection)

    private const string VarLanguage = GlobalPrefix + "multirankLanguage";
    private const string VarDebug = GlobalPrefix + "multirankDebug";
    private const string VarBotGroupName = GlobalPrefix + "multirankBotGroupName";
    private const string VarBackupFolder = GlobalPrefix + "multirankBackupFolder";
    private const string VarSendChatResponses = GlobalPrefix + "multirankSendChatResponses";
    private const string VarCheckForUpdates = GlobalPrefix + "multirankCheckForUpdates";
    private const string VarUpdateNotifyChat = GlobalPrefix + "multirankUpdateNotifyChat";
    private const string VarScriptVersion = GlobalPrefix + "script_version";
    private const string VarLatestVersion = GlobalPrefix + "latest_version";
    private const string VarUpdateAvailable = GlobalPrefix + "update_available";
    private const string VarLastUpdateCheckIso = GlobalPrefix + "last_update_check_iso";
    private const string VarLastManualUpdateIso = GlobalPrefix + "last_manual_update_iso";

    private static readonly object StateLock = new object();
    private static readonly TimeSpan RegexTimeout = TimeSpan.FromMilliseconds(200);

    private static readonly Regex StrictTagNameRegex = new Regex(
        @"^[vV]?\d+\.\d+(?:\.\d+){0,2}(?:-[0-9A-Za-z.-]+)?$",
        RegexOptions.Compiled,
        RegexTimeout);

    private static readonly Regex StrictCleanVersionRegex = new Regex(
        @"^\d+\.\d+(?:\.\d+){0,2}$",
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
        "mrMsgInvalidPoints",
        "mrMsgLeaderboardHeader",
        "mrMsgLeaderboardEmpty",
        "mrMsgLeaderboardEntry",
        "mrMsgPointsUnit",
        "mrMsgPermissionDenied",
        "mrMsgSystemInitialized",
        "mrMsgSystemReset",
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
                if (ShouldSendChatResponses())
                    SafeSendMessage(Msg("mrMsgPermissionDenied", lang).Replace("%user%", SanitizeUserName(callerName)));
                return true;
            }

            EnsurePluginDirectoryAndReadmeLink();

            bool debug = GetArgBool("debug", IsConfigBoolTrue("multirankDebug", VarDebug, true));
            string systemName = GetSystemName();

            List<RankData> rankList = new List<RankData>();
            for (int i = 1; i <= MaxRankDefinitions; i++)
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
    // ENTRY POINT 2: QUERY USER RANK & POINTS (e.g. !gs [@user])
    // =========================================================================
    public bool Execute()
    {
        return QueryUserRankInternal(true);
    }

    // =========================================================================
    // ENTRY POINT 2b: QUERY USER RANK & POINTS SILENTLY (SUBACTION ARGUMENTS ONLY)
    // =========================================================================
    public bool GetUserRankSilent()
    {
        return QueryUserRankInternal(false);
    }

    private bool QueryUserRankInternal(bool sendChatMessage)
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

            string systemName = GetSystemName();
            string varName = "watchtimePoints_" + systemName;

            List<RankData> ranks = LoadRanksDescending(systemName);
            if (ranks == null || ranks.Count == 0)
            {
                CPH.LogWarn(LogTag + " Rank system '" + SanitizeLogText(systemName) + "' is not initialized.");
                string notFoundMsg = Msg("mrMsgSystemNotFound", lang).Replace("%system%", SanitizeUserName(systemName));
                CPH.SetArgument("targetUser", targetUser);
                CPH.SetArgument("currentRank", Msg("mrMsgNoRank", lang));
                CPH.SetArgument("currentPoints", 0);
                CPH.SetArgument("nextRank", "");
                CPH.SetArgument("pointsNeeded", 0);
                CPH.SetArgument("nextRankPoints", 0);
                CPH.SetArgument("maxRankPoints", 0);
                CPH.SetArgument("isMaxRank", false);
                CPH.SetArgument("rankOutput", notFoundMsg);
                if (sendChatMessage && ShouldSendChatResponses())
                    SafeSendMessage(notFoundMsg);
                if (sendChatMessage)
                    TryRunScheduledUpdateCheck(lang);
                return true;
            }

            int currentPoints = GetUserPointsSafe(targetUser, varName);
            string currentRank = Msg("mrMsgNoRank", lang);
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

            bool isMaxRank = nextRankData == null;
            string nextRankName = nextRankData != null ? nextRankData.Rank : Msg("mrMsgMaxRank", lang);
            int pointsNeeded = nextRankData != null ? (nextRankData.Points - currentPoints) : 0;
            int nextRankPoints = nextRankData != null ? nextRankData.Points : 0;
            int maxRankPoints = ranks[0].Points;

            string templateKey = nextRankData != null ? "mrMsgUserRank" : "mrMsgUserRankMax";
            string chatMessage = Msg(templateKey, lang)
                .Replace("%user%", SanitizeUserName(targetUser))
                .Replace("%targetUser%", SanitizeUserName(targetUser))
                .Replace("%system%", SanitizeUserName(systemName))
                .Replace("%points%", currentPoints.ToString(CultureInfo.InvariantCulture))
                .Replace("%currentPoints%", currentPoints.ToString(CultureInfo.InvariantCulture))
                .Replace("%rank%", currentRank)
                .Replace("%currentRank%", currentRank)
                .Replace("%nextRank%", nextRankName)
                .Replace("%pointsNeeded%", pointsNeeded.ToString(CultureInfo.InvariantCulture));

            CPH.SetArgument("targetUser", targetUser);
            CPH.SetArgument("currentRank", currentRank);
            CPH.SetArgument("currentPoints", currentPoints);
            CPH.SetArgument("nextRank", nextRankName);
            CPH.SetArgument("pointsNeeded", pointsNeeded);
            CPH.SetArgument("nextRankPoints", nextRankPoints);
            CPH.SetArgument("maxRankPoints", maxRankPoints);
            CPH.SetArgument("isMaxRank", isMaxRank);
            CPH.SetArgument("rankOutput", chatMessage);

            if (sendChatMessage && ShouldSendChatResponses())
                SafeSendMessage(chatMessage);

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
        try
        {
            string lang = GetLanguage();
            SyncSettingsFromArgs(lang);

            string systemName = GetSystemName();
            int topPlaces = GetArgInt("topPlaces", 10);
            if (topPlaces < 1) topPlaces = 1;
            if (topPlaces > MaxTopPlaces) topPlaces = MaxTopPlaces;

            List<LeaderboardEntry> lb;
            lock (StateLock)
            {
                lb = LoadLeaderboardUnsafe(systemName);
            }

            string leaderboardOutput;
            string chatMessage;
            if (lb == null || lb.Count == 0)
            {
                leaderboardOutput = Msg("mrMsgLeaderboardEmpty", lang).Replace("%system%", SanitizeUserName(systemName));
                chatMessage = leaderboardOutput;
            }
            else
            {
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
            }

            CPH.SetArgument("leaderboardOutput", leaderboardOutput);
            CPH.SetArgument("leaderboardMessage", chatMessage);

            if (ShouldSendChatResponses())
                SafeSendMessage(chatMessage);

            TryRunScheduledUpdateCheck(lang);
            return true;
        }
        catch (Exception ex)
        {
            CPH.LogError(LogTag + " Error in getLeaderboard: " + SanitizeLogText(ex.Message));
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

            Dictionary<string, bool> ignoredUsers = LoadIgnoredUsers(botGroupName);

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

                    UpsertLeaderboardEntryInMemory(lb, userName, newPoints, userId);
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
            string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);
            int importedCount = 0;

            lock (StateLock)
            {
                List<LeaderboardEntry> lb = LoadLeaderboardUnsafe(systemName);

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
                        long sum = (long)currentPoints + importedPoints;
                        int newPoints = sum > int.MaxValue ? int.MaxValue : (int)sum;

                        CPH.SetTwitchUserVar(username, varName, newPoints, true);
                        UpsertLeaderboardEntryInMemory(lb, username, newPoints, userId);
                        importedCount++;
                    }
                }

                SaveLeaderboardUnsafe(systemName, lb);
            }

            CPH.LogInfo(LogTag + " Imported " + importedCount + " user(s) into '" + SanitizeLogText(systemName) + "' from '" + SanitizeLogText(filePath) + "'.");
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
            string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);
            int importedCount = 0;

            lock (StateLock)
            {
                List<LeaderboardEntry> lb = LoadLeaderboardUnsafe(systemName);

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
                        long sum = (long)currentPoints + importedPoints;
                        int newPoints = sum > int.MaxValue ? int.MaxValue : (int)sum;

                        CPH.SetTwitchUserVar(username, varName, newPoints, true);
                        UpsertLeaderboardEntryInMemory(lb, username, newPoints, userId);
                        importedCount++;
                    }
                }

                SaveLeaderboardUnsafe(systemName, lb);
            }

            CPH.LogInfo(LogTag + " MixItUp import: " + importedCount + " user(s) into '" + SanitizeLogText(systemName) + "' from '" + SanitizeLogText(filePath) + "'.");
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
                if (ShouldSendChatResponses())
                    SafeSendMessage(Msg("mrMsgPermissionDenied", lang).Replace("%user%", SanitizeUserName(callerName)));
                return true;
            }

            string systemName = GetSystemName();
            string rawPath = GetArgString("filePath");
            string filePath = !string.IsNullOrEmpty(rawPath) ? ResolveInputFilePath(rawPath, systemName + ".txt") : "";

            if (!string.IsNullOrEmpty(filePath) && File.Exists(filePath))
            {
                string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);
                int count = 0;

                lock (StateLock)
                {
                    List<LeaderboardEntry> lb = new List<LeaderboardEntry>();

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
                            UpsertLeaderboardEntryInMemory(lb, username, pts, userId);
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
                if (userVarList != null)
                {
                    for (int i = 0; i < userVarList.Count; i++)
                    {
                        var uv = userVarList[i];
                        if (uv == null || string.IsNullOrEmpty(uv.UserName) || uv.Value <= 0)
                            continue;

                        UpsertLeaderboardEntryInMemory(lb, uv.UserName, uv.Value, uv.UserId);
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
                if (ShouldSendChatResponses())
                    SafeSendMessage(Msg("mrMsgPermissionDenied", lang).Replace("%user%", SanitizeUserName(callerName)));
                return true;
            }

            string systemName = GetSystemName();
            EnsurePluginDirectoryAndReadmeLink();
            string exportDir = ResolveExportDirectory(GetArgString("exportPath"));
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
        try
        {
            string lang = GetLanguage();
            SyncSettingsFromArgs(lang);

            if (!HasBroadcasterPermission(out string callerName))
            {
                if (ShouldSendChatResponses())
                    SafeSendMessage(Msg("mrMsgPermissionDenied", lang).Replace("%user%", SanitizeUserName(callerName)));
                return true;
            }

            string systemName = GetSystemName();
            bool confirmReset = GetArgBool("confirmReset", false);
            if (!confirmReset)
            {
                CPH.LogWarn(LogTag + " Reset for '" + SanitizeLogText(systemName) + "' aborted: 'confirmReset' is not 'true'.");
                return false;
            }

            string lbVarName = "leaderboard_" + systemName;
            string varName = "watchtimePoints_" + systemName;
            int clearedCount = 0;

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
            CPH.SetArgument("clearedCount", clearedCount);
            return true;
        }
        catch (Exception ex)
        {
            CPH.LogError(LogTag + " Error in resetSystem: " + SanitizeLogText(ex.Message));
            return false;
        }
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
            if (!IsConfigBoolTrue("multirankCheckForUpdates", VarCheckForUpdates, true))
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
                ParseUpdateDownloadFlags(rawInput, out bool forceDownload, out bool fullImport);
                HandleGetUpdateCommand(lang, forceDownload, fullImport);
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
            ParseUpdateDownloadFlags(GetArgString("rawInput"), out bool forceDownload, out bool fullImport);
            HandleGetUpdateCommand(lang, forceDownload, fullImport);
        }
        catch (Exception ex)
        {
            CPH.LogError(LogTag + " Error in DownloadUpdate: " + SanitizeLogText(ex.Message));
        }
        return true;
    }

    private void ParseUpdateDownloadFlags(string rawInput, out bool forceDownload, out bool fullImport)
    {
        forceDownload = false;
        fullImport = false;
        if (string.IsNullOrWhiteSpace(rawInput)) return;
        string[] parts = rawInput.ToLowerInvariant().Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
        for (int i = 0; i < parts.Length; i++)
        {
            string p = parts[i];
            if (p == "force") forceDownload = true;
            else if (p == "full" || p == "all" || p == "init" || p == "initial") fullImport = true;
        }
    }

    private void HandleGetUpdateCommand(string lang, bool forceDownload, bool fullImport = false)
    {
        if (!HasBroadcasterPermission(out string userName))
        {
            SafeSendMessage(Msg("mrMsgUpdateDownloadDenied", lang).Replace("%user%", SanitizeUserName(userName)));
            return;
        }

        string cleanLatest = ScriptVersion;
        try
        {
            string json = FetchLatestReleaseJson(GitHubLatestReleaseUrl, UpdateCheckTimeoutMs);
            if (string.IsNullOrEmpty(json))
            {
                CPH.LogWarn(LogTag + " Update download aborted: could not query GitHub latest release.");
                SafeSendMessage(Msg("mrMsgUpdateCheckFailed", lang).Replace("%currentVersion%", ScriptVersion));
                return;
            }

            JObject obj = JObject.Parse(json);
            string tagName = obj["tag_name"] != null ? obj["tag_name"].ToString().Trim() : "";
            string releaseUrl = ValidateReleaseUrl(obj["html_url"] != null ? obj["html_url"].ToString().Trim() : "");

            cleanLatest = NormalizeVersionString(tagName);
            if (!IsSafeTagName(tagName) || !IsSafeCleanVersion(cleanLatest))
            {
                CPH.LogWarn(LogTag + " Update download aborted: invalid tag_name '" + SanitizeLogText(tagName) + "'.");
                SafeSendMessage(Msg("mrMsgUpdateDownloadFailed", lang)
                    .Replace("%latestVersion%", ScriptVersion)
                    .Replace("%currentVersion%", ScriptVersion));
                return;
            }

            bool updateAvailable = IsNewerVersion(ScriptVersion, cleanLatest);
            SetVar(VarScriptVersion, ScriptVersion);
            SetVar(VarLatestVersion, cleanLatest);
            SetVar(VarUpdateAvailable, updateAvailable ? "true" : "false");
            SetVar(VarLastUpdateCheckIso, GetUtcNow().ToString("o", CultureInfo.InvariantCulture));

            if (!updateAvailable && !forceDownload)
            {
                SafeSendMessage(Msg("mrMsgUpdateUpToDate", lang)
                    .Replace("%currentVersion%", ScriptVersion)
                    .Replace("%latestVersion%", cleanLatest)
                    .Replace("%url%", releaseUrl));
                return;
            }

            string targetFileKind = fullImport ? "import" : "update";
            string rawUrl = string.Format(CultureInfo.InvariantCulture, GitHubRawFileUrlTemplate, Uri.EscapeDataString(tagName), targetFileKind + ".sb");
            string importContent = DownloadImportString(rawUrl, UpdateDownloadTimeoutMs);

            if (string.IsNullOrEmpty(importContent) && !fullImport)
            {
                CPH.LogInfo(LogTag + " No update.sb found for " + SanitizeLogText(tagName) + ", falling back to full import.sb.");
                targetFileKind = "import";
                rawUrl = string.Format(CultureInfo.InvariantCulture, GitHubRawFileUrlTemplate, Uri.EscapeDataString(tagName), "import.sb");
                importContent = DownloadImportString(rawUrl, UpdateDownloadTimeoutMs);
            }

            if (string.IsNullOrEmpty(importContent))
            {
                CPH.LogError(LogTag + " Failed to download " + targetFileKind + ".sb from " + SanitizeLogText(rawUrl));
                SafeSendMessage(Msg("mrMsgUpdateDownloadFailed", lang)
                    .Replace("%latestVersion%", cleanLatest)
                    .Replace("%currentVersion%", ScriptVersion));
                return;
            }

            importContent = importContent.Trim();
            if (!ValidateStreamerBotImportPayload(importContent, out string validationError))
            {
                CPH.LogError(LogTag + " Downloaded " + targetFileKind + ".sb failed integrity check: " + SanitizeLogText(validationError));
                SafeSendMessage(Msg("mrMsgUpdateDownloadFailed", lang)
                    .Replace("%latestVersion%", cleanLatest)
                    .Replace("%currentVersion%", ScriptVersion));
                return;
            }

            EnsurePluginDirectoryAndReadmeLink();

            string updatesBaseDir = Path.GetFullPath(GetUpdateOutputDirectory());
            string versionDir = Path.GetFullPath(GetUpdateVersionDirectory(cleanLatest));
            string updatesBasePrefix = updatesBaseDir.EndsWith(Path.DirectorySeparatorChar.ToString(), StringComparison.Ordinal)
                ? updatesBaseDir
                : updatesBaseDir + Path.DirectorySeparatorChar;
            if (!versionDir.StartsWith(updatesBasePrefix, StringComparison.OrdinalIgnoreCase))
            {
                CPH.LogError(LogTag + " Update download aborted: resolved version directory escaped updates directory.");
                SafeSendMessage(Msg("mrMsgUpdateDownloadFailed", lang)
                    .Replace("%latestVersion%", cleanLatest)
                    .Replace("%currentVersion%", ScriptVersion));
                return;
            }

            Directory.CreateDirectory(versionDir);
            string fileName = targetFileKind == "update" ? "update.sb" : "import.sb";
            string filePath = Path.GetFullPath(Path.Combine(versionDir, fileName));

            string expectedPrefix = versionDir.EndsWith(Path.DirectorySeparatorChar.ToString(), StringComparison.Ordinal)
                ? versionDir
                : versionDir + Path.DirectorySeparatorChar;
            if (!filePath.StartsWith(expectedPrefix, StringComparison.OrdinalIgnoreCase))
            {
                CPH.LogError(LogTag + " Update download aborted: resolved path escaped version directory.");
                SafeSendMessage(Msg("mrMsgUpdateDownloadFailed", lang)
                    .Replace("%latestVersion%", cleanLatest)
                    .Replace("%currentVersion%", ScriptVersion));
                return;
            }

            File.WriteAllText(filePath, importContent, Encoding.ASCII);

            bool copiedToClipboard = TryCopyToClipboard(importContent);
            CPH.LogInfo(LogTag + " Downloaded v" + cleanLatest + " " + targetFileKind + ".sb to '" + SanitizeLogText(filePath) + "' (clipboard: " + copiedToClipboard + ").");

            string templateKey = copiedToClipboard ? "mrMsgUpdateDownloadSuccess" : "mrMsgUpdateDownloadFileOnly";
            SafeSendMessage(Msg(templateKey, lang)
                .Replace("%latestVersion%", cleanLatest)
                .Replace("%currentVersion%", ScriptVersion)
                .Replace("%filePath%", FormatChatSafePath(filePath, false))
                .Replace("%url%", releaseUrl));
        }
        catch (Exception ex)
        {
            CPH.LogError(LogTag + " Update download error: " + SanitizeLogText(ex.Message));
            SafeSendMessage(Msg("mrMsgUpdateDownloadFailed", lang)
                .Replace("%latestVersion%", cleanLatest)
                .Replace("%currentVersion%", ScriptVersion));
        }
    }

    private void TryRunScheduledUpdateCheck(string lang)
    {
        try
        {
            if (!IsConfigBoolTrue("multirankCheckForUpdates", VarCheckForUpdates, true))
                return;

            string rawLastCheck = GetGlobalStringRaw(VarLastUpdateCheckIso);
            if (TryParseIsoUtc(rawLastCheck, out DateTime lastCheckUtc))
            {
                if ((GetUtcNow() - lastCheckUtc).TotalHours < UpdateCheckIntervalHours)
                    return;
            }

            RunUpdateCheck(lang, false);
        }
        catch (Exception ex)
        {
            CPH.LogWarn(LogTag + " Scheduled update check skipped: " + SanitizeLogText(ex.Message));
        }
    }

    private void RunUpdateCheck(string lang, bool isManualCommand)
    {
        SetVar(VarScriptVersion, ScriptVersion);
        SetVar(VarLastUpdateCheckIso, GetUtcNow().ToString("o", CultureInfo.InvariantCulture));

        try
        {
            string json = FetchLatestReleaseJson(GitHubLatestReleaseUrl, UpdateCheckTimeoutMs);
            if (string.IsNullOrEmpty(json))
            {
                CPH.LogWarn(LogTag + " Update check failed (no response). Current: v" + ScriptVersion);
                if (isManualCommand)
                    SafeSendMessage(Msg("mrMsgUpdateCheckFailed", lang).Replace("%currentVersion%", ScriptVersion));
                return;
            }

            JObject obj = JObject.Parse(json);
            string tagName = obj["tag_name"] != null ? obj["tag_name"].ToString().Trim() : "";
            string releaseUrl = ValidateReleaseUrl(obj["html_url"] != null ? obj["html_url"].ToString().Trim() : "");
            string cleanLatest = NormalizeVersionString(tagName);

            if (!IsSafeCleanVersion(cleanLatest))
            {
                CPH.LogWarn(LogTag + " Invalid tag_name '" + SanitizeLogText(tagName) + "'.");
                if (isManualCommand)
                    SafeSendMessage(Msg("mrMsgUpdateCheckFailed", lang).Replace("%currentVersion%", ScriptVersion));
                return;
            }

            bool updateAvailable = IsNewerVersion(ScriptVersion, cleanLatest);
            SetVar(VarLatestVersion, cleanLatest);
            SetVar(VarUpdateAvailable, updateAvailable ? "true" : "false");

            if (updateAvailable)
            {
                CPH.LogWarn(LogTag + " Update available! Current: v" + ScriptVersion + " -> Latest: v" + cleanLatest + " | " + releaseUrl);
                if (isManualCommand || IsConfigBoolTrue("multirankUpdateNotifyChat", VarUpdateNotifyChat, true))
                {
                    SafeSendMessage(Msg("mrMsgUpdateAvailable", lang)
                        .Replace("%currentVersion%", ScriptVersion)
                        .Replace("%latestVersion%", cleanLatest)
                        .Replace("%url%", releaseUrl));
                }
            }
            else
            {
                CPH.LogInfo(LogTag + " Up to date (v" + ScriptVersion + ", latest: v" + cleanLatest + ").");
                if (isManualCommand)
                {
                    SafeSendMessage(Msg("mrMsgUpdateUpToDate", lang)
                        .Replace("%currentVersion%", ScriptVersion)
                        .Replace("%latestVersion%", cleanLatest)
                        .Replace("%url%", releaseUrl));
                }
            }
        }
        catch (Exception ex)
        {
            CPH.LogWarn(LogTag + " Update check failed: " + SanitizeLogText(ex.Message));
            if (isManualCommand)
                SafeSendMessage(Msg("mrMsgUpdateCheckFailed", lang).Replace("%currentVersion%", ScriptVersion));
        }
    }

    // =========================================================================
    // LEADERBOARD & RANK HELPERS
    // =========================================================================
    private string GetSystemName()
    {
        string name = GetArgString("rankSystemName");
        return !string.IsNullOrEmpty(name) ? name : "Rank_Giveaway";
    }

    private List<RankData> LoadRanksDescending(string systemName)
    {
        string jsonArray = CPH.GetGlobalVar<string>(systemName, true);
        if (string.IsNullOrEmpty(jsonArray))
            return null;

        try
        {
            List<RankData> ranks = JsonConvert.DeserializeObject<List<RankData>>(jsonArray);
            if (ranks == null || ranks.Count == 0)
                return null;
            ranks.Sort(CompareRankDescending);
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
        string lbVarName = "leaderboard_" + systemName;
        string json = CPH.GetGlobalVar<string>(lbVarName, true);
        if (string.IsNullOrEmpty(json))
            return new List<LeaderboardEntry>();

        try
        {
            List<LeaderboardEntry> lb = JsonConvert.DeserializeObject<List<LeaderboardEntry>>(json);
            return lb != null ? lb : new List<LeaderboardEntry>();
        }
        catch (Exception ex)
        {
            CPH.LogWarn(LogTag + " Corrupted leaderboard cache for '" + SanitizeLogText(systemName) + "', resetting cache: " + SanitizeLogText(ex.Message));
            return new List<LeaderboardEntry>();
        }
    }

    private void UpsertLeaderboardEntryInMemory(List<LeaderboardEntry> lb, string username, int points, string userId)
    {
        if (string.IsNullOrEmpty(username)) return;

        if (string.IsNullOrEmpty(userId) || userId == "0")
        {
            string storedId = CPH.GetTwitchUserVar<string>(username, "twitchUserId", true);
            userId = !string.IsNullOrEmpty(storedId) ? storedId : "0";
        }
        else
        {
            CPH.SetTwitchUserVar(username, "twitchUserId", userId, true);
        }

        LeaderboardEntry existing = null;
        for (int i = 0; i < lb.Count; i++)
        {
            if (lb[i] != null && string.Equals(lb[i].Username, username, StringComparison.OrdinalIgnoreCase))
            {
                existing = lb[i];
                break;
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
            lb.Add(new LeaderboardEntry { Username = username, UserId = userId, Points = points });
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

        string lbVarName = "leaderboard_" + systemName;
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

    private string ResolveExportDirectory(string rawPath)
    {
        if (!string.IsNullOrWhiteSpace(rawPath))
        {
            string trimmed = rawPath.Trim();
            if (Path.IsPathRooted(trimmed))
                return trimmed;
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, trimmed);
        }

        string configured = GetGlobalStringRaw(VarBackupFolder);
        if (!string.IsNullOrWhiteSpace(configured))
        {
            string trimmed = configured.Trim();
            if (Path.IsPathRooted(trimmed))
                return trimmed;
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, trimmed);
        }

        return GetDefaultBackupDirectory();
    }

    private string ResolveInputFilePath(string rawPath, string defaultFileName)
    {
        if (string.IsNullOrWhiteSpace(rawPath))
            return Path.Combine(ResolveExportDirectory(""), defaultFileName);

        string trimmed = rawPath.Trim();
        if (Path.IsPathRooted(trimmed))
            return trimmed;

        string relativeToBase = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, trimmed);
        if (File.Exists(relativeToBase))
            return relativeToBase;

        return Path.Combine(ResolveExportDirectory(""), trimmed);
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
    // PERMISSION HELPERS (Defense-in-Depth + Streamer.bot Twitch Broadcaster Fix)
    // =========================================================================
    private bool IsCurrentUserBroadcaster()
    {
        if (IsArgTrue("isFromSharedChatGuest"))
            return false;

        if (IsArgTrue("isBroadcaster") || IsArgTrue("isOwner") || IsArgTrue("isChannelOwner"))
            return true;

        string role = GetArgString("role");
        if (role == "4" || string.Equals(role, "broadcaster", StringComparison.OrdinalIgnoreCase))
            return true;

        string userId = GetArgString("userId");
        string userLogin = GetArgString("userName");
        string userDisplay = GetArgString("user");
        string effectiveLogin = !string.IsNullOrEmpty(userLogin) ? userLogin : userDisplay;

        string bcId = GetArgString("broadcastUserId");
        string bcLogin = GetArgString("broadcastUserName");
        string bcDisplay = GetArgString("broadcastUser");

        if (!string.IsNullOrEmpty(userId) && !string.IsNullOrEmpty(bcId))
            return string.Equals(userId, bcId, StringComparison.OrdinalIgnoreCase);

        if (!string.IsNullOrEmpty(effectiveLogin) && !string.IsNullOrEmpty(bcLogin))
            return string.Equals(effectiveLogin, bcLogin, StringComparison.OrdinalIgnoreCase);

        if (!string.IsNullOrEmpty(userDisplay) && !string.IsNullOrEmpty(bcDisplay))
            return string.Equals(userDisplay, bcDisplay, StringComparison.OrdinalIgnoreCase);

        return IsConnectedTwitchBroadcaster(userId, effectiveLogin, userDisplay);
    }

    protected virtual bool IsConnectedTwitchBroadcaster(string userId, string userLogin, string userDisplay)
    {
        try
        {
            string source = GetArgString("commandSource").ToLowerInvariant();
            if (!string.IsNullOrEmpty(source) && source != "twitch")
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
        if (IsArgTrue("isFromSharedChatGuest"))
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
        string userId = GetArgString("userId");
        userName = GetArgString("user");
        if (string.IsNullOrEmpty(userName))
            userName = GetArgString("userName");
        bool isDirectEditorTest = string.IsNullOrEmpty(userId) && string.IsNullOrEmpty(userName);
        return IsCurrentUserBroadcaster() || isDirectEditorTest;
    }

    private bool HasAdminPermission(out string userName)
    {
        string userId = GetArgString("userId");
        userName = GetArgString("user");
        if (string.IsNullOrEmpty(userName))
            userName = GetArgString("userName");
        bool isDirectEditorTest = string.IsNullOrEmpty(userId) && string.IsNullOrEmpty(userName);
        return IsCurrentUserBroadcaster() || IsCurrentUserMod() || isDirectEditorTest;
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
        return IsConfigBoolTrue("multirankSendChatResponses", VarSendChatResponses, true);
    }

    private bool TryGetRawArg(string key, out object value)
    {
        value = null;
        if (args != null && args.TryGetValue(key, out value))
            return true;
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

    protected virtual string GetUpdateVersionDirectory(string cleanVersion)
    {
        return Path.Combine(Path.Combine(GetUpdateOutputDirectory(), PluginUpdatesVersionFolderName), cleanVersion);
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
            string systemDir = Environment.GetFolderPath(Environment.SpecialFolder.System);
            if (string.IsNullOrEmpty(systemDir))
                return false;

            string psPath = Path.Combine(Path.Combine(Path.Combine(systemDir, "WindowsPowerShell"), "v1.0"), "powershell.exe");
            if (!File.Exists(psPath))
                return false;

            var startInfo = new ProcessStartInfo
            {
                FileName = psPath,
                Arguments = "-NoProfile -NonInteractive -ExecutionPolicy Bypass -Command \"$w = New-Object -ComObject WScript.Shell; $s = $w.CreateShortcut($env:SBOT_LNK_PATH); $s.TargetPath = Join-Path $env:SystemRoot 'explorer.exe'; $s.Arguments = $env:SBOT_LNK_URL; $s.Description = $env:SBOT_LNK_URL; $s.Save()\"",
                UseShellExecute = false,
                CreateNoWindow = true
            };
            startInfo.EnvironmentVariables["SBOT_LNK_PATH"] = lnkPath;
            startInfo.EnvironmentVariables["SBOT_LNK_URL"] = repoUrl;

            using (var process = Process.Start(startInfo))
            {
                if (process == null)
                    return false;
                if (!process.WaitForExit(3000))
                {
                    try { process.Kill(); } catch { }
                    return false;
                }
                return process.ExitCode == 0 && File.Exists(lnkPath);
            }
        }
        catch
        {
            return false;
        }
    }

    protected virtual string GetOptionalGitHubToken()
    {
        try
        {
            string dataDir = GetDataDirectory();
            if (!string.IsNullOrEmpty(dataDir))
            {
                string tokenPath = Path.Combine(dataDir, GitHubTokenFileName);
                if (File.Exists(tokenPath))
                {
                    string cleaned = StripControlChars(File.ReadAllText(tokenPath, Encoding.UTF8)).Trim();
                    if (!string.IsNullOrEmpty(cleaned)) return cleaned;
                }
            }
        }
        catch { }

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
    // MULTILINGUAL SYSTEM (8 Built-in Languages + custom)
    // =========================================================================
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
        string globalLang = GetGlobalStringRaw(VarLanguage);
        return !string.IsNullOrEmpty(globalLang) ? NormalizeLanguage(globalLang) : "de";
    }

    private string NormalizeLanguage(string raw)
    {
        if (string.IsNullOrEmpty(raw)) return "de";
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
            default: return "de";
        }
    }

    private string Msg(string key, string lang)
    {
        string normalized = NormalizeLanguage(lang);
        if (normalized == "custom")
        {
            string argVal = GetArgStringRaw(key);
            if (!string.IsNullOrEmpty(argVal))
            {
                SetVar(GlobalPrefix + key, argVal);
                return argVal;
            }
            string savedVal = GetGlobalStringPreserveSpaces(GlobalPrefix + key);
            if (!string.IsNullOrEmpty(savedVal))
                return savedVal;

            return GetBuiltInMessage(key, "de");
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
            case "mrMsgInvalidPoints": return "❌ %user%, bitte gib eine gültige Punktezahl an!";
            case "mrMsgLeaderboardHeader": return "🏆 Top %top% (%system%): %entries%";
            case "mrMsgLeaderboardEmpty": return "ℹ️ Für \"%system%\" sind noch keine Leaderboard-Daten vorhanden.";
            case "mrMsgLeaderboardEntry": return "%pos%. %user% (%points% %unit%)";
            case "mrMsgPointsUnit": return "Pkt";
            case "mrMsgPermissionDenied": return "❌ %user%, du hast keine Berechtigung für diesen Befehl! (Nur Moderatoren/Broadcaster)";
            case "mrMsgSystemInitialized": return "✅ Rangsystem \"%system%\" initialisiert.";
            case "mrMsgSystemReset": return "✅ Rangsystem \"%system%\" wurde zurückgesetzt.";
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
            case "mrMsgInvalidPoints": return "❌ %user%, please provide a valid number of points!";
            case "mrMsgLeaderboardHeader": return "🏆 Top %top% (%system%): %entries%";
            case "mrMsgLeaderboardEmpty": return "ℹ️ No leaderboard data available for \"%system%\" yet.";
            case "mrMsgLeaderboardEntry": return "%pos%. %user% (%points% %unit%)";
            case "mrMsgPointsUnit": return "pts";
            case "mrMsgPermissionDenied": return "❌ %user%, you don't have permission to use this command! (Moderators/Broadcaster only)";
            case "mrMsgSystemInitialized": return "✅ Rank system \"%system%\" initialized.";
            case "mrMsgSystemReset": return "✅ Rank system \"%system%\" has been reset.";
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
            case "mrMsgInvalidPoints": return "❌ %user%, ¡por favor indica una cantidad válida de puntos!";
            case "mrMsgLeaderboardHeader": return "🏆 Top %top% (%system%): %entries%";
            case "mrMsgLeaderboardEmpty": return "ℹ️ Aún no hay datos de clasificación para \"%system%\".";
            case "mrMsgLeaderboardEntry": return "%pos%. %user% (%points% %unit%)";
            case "mrMsgPointsUnit": return "pts";
            case "mrMsgPermissionDenied": return "❌ %user%, no tienes permiso para usar este comando. (Solo Moderadores/Broadcaster)";
            case "mrMsgSystemInitialized": return "✅ Sistema de rangos \"%system%\" inicializado.";
            case "mrMsgSystemReset": return "✅ El sistema de rangos \"%system%\" ha sido restablecido.";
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
            case "mrMsgInvalidPoints": return "❌ %user%, veuillez indiquer un nombre de points valide !";
            case "mrMsgLeaderboardHeader": return "🏆 Top %top% (%system%) : %entries%";
            case "mrMsgLeaderboardEmpty": return "ℹ️ Aucune donnée de classement disponible pour \"%system%\" pour le moment.";
            case "mrMsgLeaderboardEntry": return "%pos%. %user% (%points% %unit%)";
            case "mrMsgPointsUnit": return "pts";
            case "mrMsgPermissionDenied": return "❌ %user%, vous n'avez pas la permission d'utiliser cette commande ! (Modérateurs/Broadcaster uniquement)";
            case "mrMsgSystemInitialized": return "✅ Système de rangs \"%system%\" initialisé.";
            case "mrMsgSystemReset": return "✅ Le système de rangs \"%system%\" a été réinitialisé.";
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
            case "mrMsgInvalidPoints": return "❌ %user%, informe uma quantidade válida de pontos!";
            case "mrMsgLeaderboardHeader": return "🏆 Top %top% (%system%): %entries%";
            case "mrMsgLeaderboardEmpty": return "ℹ️ Ainda não há dados de ranking para \"%system%\".";
            case "mrMsgLeaderboardEntry": return "%pos%. %user% (%points% %unit%)";
            case "mrMsgPointsUnit": return "pts";
            case "mrMsgPermissionDenied": return "❌ %user%, você não tem permissão para usar este comando! (Apenas Moderadores/Broadcaster)";
            case "mrMsgSystemInitialized": return "✅ Sistema de ranques \"%system%\" inicializado.";
            case "mrMsgSystemReset": return "✅ O sistema de ranques \"%system%\" foi redefinido.";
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
            case "mrMsgInvalidPoints": return "❌ %user%, lütfen geçerli bir puan sayısı girin!";
            case "mrMsgLeaderboardHeader": return "🏆 İlk %top% (%system%): %entries%";
            case "mrMsgLeaderboardEmpty": return "ℹ️ \"%system%\" için henüz liderlik tablosu verisi yok.";
            case "mrMsgLeaderboardEntry": return "%pos%. %user% (%points% %unit%)";
            case "mrMsgPointsUnit": return "puan";
            case "mrMsgPermissionDenied": return "❌ %user%, bu komutu kullanma yetkiniz yok! (Sadece Moderatörler/Yayıncı)";
            case "mrMsgSystemInitialized": return "✅ \"%system%\" rütbe sistemi başlatıldı.";
            case "mrMsgSystemReset": return "✅ \"%system%\" rütbe sistemi sıfırlandı.";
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
            case "mrMsgInvalidPoints": return "❌ %user%, geef een geldig aantal punten op!";
            case "mrMsgLeaderboardHeader": return "🏆 Top %top% (%system%): %entries%";
            case "mrMsgLeaderboardEmpty": return "ℹ️ Nog geen ranglijstgegevens beschikbaar voor \"%system%\".";
            case "mrMsgLeaderboardEntry": return "%pos%. %user% (%points% %unit%)";
            case "mrMsgPointsUnit": return "ptn";
            case "mrMsgPermissionDenied": return "❌ %user%, je hebt geen rechten voor dit commando! (Alleen Moderators/Broadcaster)";
            case "mrMsgSystemInitialized": return "✅ Rangsysteem \"%system%\" geïnitialiseerd.";
            case "mrMsgSystemReset": return "✅ Rangsysteem \"%system%\" is gereset.";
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
            case "mrMsgInvalidPoints": return "❌ %user%, podaj prawidłową liczbę punktów!";
            case "mrMsgLeaderboardHeader": return "🏆 Top %top% (%system%): %entries%";
            case "mrMsgLeaderboardEmpty": return "ℹ️ Brak jeszcze danych rankingu dla \"%system%\".";
            case "mrMsgLeaderboardEntry": return "%pos%. %user% (%points% %unit%)";
            case "mrMsgPointsUnit": return "pkt";
            case "mrMsgPermissionDenied": return "❌ %user%, nie masz uprawnień do użycia tej komendy! (Tylko Moderatorzy/Streamer)";
            case "mrMsgSystemInitialized": return "✅ System rang \"%system%\" został zainicjalizowany.";
            case "mrMsgSystemReset": return "✅ System rang \"%system%\" został zresetowany.";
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
}
