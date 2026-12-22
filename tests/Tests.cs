using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;

public class MockUserVarValue<T>
{
    public string UserId { get; set; }
    public string UserName { get; set; }
    public string VariableName { get; set; }
    public T Value { get; set; }
}

public class MockGroupUser
{
    public string Id { get; set; }
    public string UserId { get; set; }
    public string Username { get; set; }
    public string UserName { get; set; }
    public string Name { get; set; }
}

public class MockTwitchUserInfo
{
    public string UserId { get; set; }
    public string UserLogin { get; set; }
    public string UserName { get; set; }
}

public class MockTwitchReward
{
    public string Id { get; set; }
    public string Title { get; set; }
    public int Cost { get; set; }
    public bool Enabled { get; set; }
    public bool Paused { get; set; }
}

public class MockCPH
{
    public Dictionary<string, object> Globals = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, object> Args = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, object> UserVars = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
    public List<string> Broadcasts = new List<string>();
    public List<string> RunActions = new List<string>();
    public List<string> Logs = new List<string>();

    private static string UserVarKey(string userName, string varName)
    {
        return (userName ?? "").ToLowerInvariant() + "|" + (varName ?? "").ToLowerInvariant();
    }

    public bool TryGetArg(string key, out object value) { return Args.TryGetValue(key, out value); }
    public bool TryGetArg<T>(string key, out T value)
    {
        if (Args.TryGetValue(key, out object v) && v is T) { value = (T)v; return true; }
        value = default(T);
        return false;
    }
    public void SetArgument(string key, object value) { Args[key] = value; }
    public T GetGlobalVar<T>(string key, bool persisted = true)
    {
        if (Globals.TryGetValue(key, out object v) && v is T) return (T)v;
        return default(T);
    }
    public void SetGlobalVar(string key, object value, bool persisted = true) { Globals[key] = value; }
    public void UnsetGlobalVar(string key, bool persisted = true) { Globals.Remove(key); }
    public T GetTwitchUserVar<T>(string userName, string varName, bool persisted = true)
    {
        if (UserVars.TryGetValue(UserVarKey(userName, varName), out object v) && v is T) return (T)v;
        return default(T);
    }
    public T GetTwitchUserVarById<T>(string userId, string varName, bool persisted = true) { return default(T); }
    public List<MockUserVarValue<T>> GetTwitchUsersVar<T>(string varName, bool persisted = true) { return new List<MockUserVarValue<T>>(); }
    public void SetTwitchUserVar(string userName, string varName, object value, bool persisted = true)
    {
        UserVars[UserVarKey(userName, varName)] = value;
    }
    public void SetTwitchUserVarById(string userId, string varName, object value, bool persisted = true) { }
    public void UnsetTwitchUserVar(string userName, string varName, bool persisted = true)
    {
        UserVars.Remove(UserVarKey(userName, varName));
    }
    public void UnsetTwitchUserVarById(string userId, string varName, bool persisted = true) { }
    public List<MockGroupUser> UsersInGroup(string groupName) { return new List<MockGroupUser>(); }
    public MockTwitchUserInfo TwitchGetBroadcaster() { return new MockTwitchUserInfo { UserId = "0", UserLogin = "broadcaster", UserName = "Broadcaster" }; }
    public MockTwitchUserInfo TwitchGetExtendedUserInfoByLogin(string userLogin) { return null; }
    public MockTwitchUserInfo TwitchGetExtendedUserInfoById(string userId) { return null; }
    public void WebsocketBroadcastJson(string json) { Broadcasts.Add(json); }
    public void WebsocketBroadcastString(string data) { Broadcasts.Add(data); }
    public bool RunAction(string actionName, bool runImmediately = true) { RunActions.Add(actionName); return true; }
    public bool RunActionById(string actionId, bool runImmediately = true) { RunActions.Add(actionId); return true; }
    public void SendMessage(string msg, bool bot = true, bool fallback = true) { Logs.Add("CHAT: " + msg); }
    public void SendAction(string action, bool bot = true, bool fallback = true) { Logs.Add("ACTION: " + action); }
    public void SendWhisper(string userName, string message, bool bot = true) { Logs.Add("WHISPER: " + message); }
    public void TwitchReplyToMessage(string message, string replyId, bool bot = true, bool fallback = true) { Logs.Add("REPLY: " + message); }
    public void LogInfo(string msg) { Logs.Add("INFO: " + msg); }
    public void LogWarn(string msg) { Logs.Add("WARN: " + msg); }
    public void LogError(string msg) { Logs.Add("ERROR: " + msg); }
    public void LogDebug(string msg) { Logs.Add("DEBUG: " + msg); }
    public void LogVerbose(string msg) { Logs.Add("VERBOSE: " + msg); }
    public void Wait(int milliseconds) { }
    public void EnableTimer(string timerName) { }
    public void DisableTimer(string timerName) { }
    public void EnableAction(string actionName) { }
    public void DisableAction(string actionName) { }
    public void EnableCommand(string id) { }
    public void DisableCommand(string id) { }
    public void PlaySound(string fileName, float volume = 1.0f, bool finishBeforeContinuing = false) { }
    public void ObsSetGdiText(string scene, string source, string text, int connection = 0) { }
    public void ObsSetSourceVisibility(string scene, string source, bool visible, int connection = 0) { }
    public bool ObsIsConnected(int connection = 0) { return false; }
    public bool ActionExists(string actionName) { return false; }
    public void EnableTimerById(string timerId) { }
    public void DisableTimerById(string timerId) { }
    public void SetTimerInterval(string timerId, int interval) { }
    public T GetYouTubeUserVar<T>(string userName, string varName, bool persisted = true) { return default(T); }
    public void SetYouTubeUserVar(string userName, string varName, object value, bool persisted = true) { }
    public List<MockTwitchReward> TwitchGetRewards() { return new List<MockTwitchReward>(); }
    public void EnableReward(string rewardId) { }
    public void DisableReward(string rewardId) { }
    public bool UpdateRewardTitle(string rewardId, string title) { return true; }
    public void TwitchRedemptionCancel(string rewardId, string redemptionId) { }
    public void ObsSetFilterState(string scene, string source, string filter, int state, int connection = 0) { }
    public void ObsSetFilterState(string scene, string filter, int state, int connection = 0) { }
    public object GetInfo() { return null; }
}

public class MockCPHBase
{
    public MockCPH CPH = new MockCPH();
    public Dictionary<string, object> args = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
}

public class TestableMultirank : CPHInline
{
    public string MockOsCulture = "en-US";
    protected override string GetOsCultureName() { return MockOsCulture; }
    public string CallDetectSystemLanguage() { return DetectSystemLanguage(); }
    public string CallResolveGuiLanguage(string lang) { return ResolveGuiLanguage(lang); }
}

public static class Program
{
    private static void Assert(bool cond, string msg)
    {
        if (!cond) throw new Exception("ASSERT FAILED: " + msg);
        Console.WriteLine("[PASS] " + msg);
    }

    private static CPHInline CreatePlugin()
    {
        var plugin = new CPHInline();
        plugin.CPH.Globals["sbot_multirank_multirankSendChatResponses"] = "false";
        return plugin;
    }

    private static void SetArgs(CPHInline plugin, Dictionary<string, object> values)
    {
        plugin.CPH.Args.Clear();
        plugin.args.Clear();
        foreach (var kv in values)
        {
            plugin.CPH.Args[kv.Key] = kv.Value;
            plugin.args[kv.Key] = kv.Value;
        }
    }

    public static int Main()
    {
        var plugin = CreatePlugin();
        Assert(plugin != null, "sbot_multirank CPHInline instantiated");

        var executeMethod = typeof(CPHInline).GetMethod("Execute", BindingFlags.Public | BindingFlags.Instance);
        Assert(executeMethod != null, "sbot_multirank Execute() method exists");

        var saveMethod = typeof(CPHInline).GetMethod("SaveSettingsWithBackup", BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance);
        Assert(saveMethod != null, "sbot_multirank SaveSettingsWithBackup() method exists");

        // 1. Permission tests: manual editor test vs. remote DoAction without user vs. allowEditorTest=true
        var hasBc = typeof(CPHInline).GetMethod("HasBroadcasterPermission", BindingFlags.NonPublic | BindingFlags.Instance);
        Assert(hasBc != null, "HasBroadcasterPermission exists");

        SetArgs(plugin, new Dictionary<string, object> { { "triggerName", "Test" }, { "triggerCategory", "Core" }, { "eventSource", "General" } });
        object[] outArgs = new object[] { null };
        Assert((bool)hasBc.Invoke(plugin, outArgs) == true, "Manual editor test allowed (eventSource=General)");

        SetArgs(plugin, new Dictionary<string, object> { { "triggerName", "Streamer.bot Started" }, { "triggerCategory", "Core/Application" }, { "eventSource", "Core" } });
        outArgs = new object[] { null };
        Assert((bool)hasBc.Invoke(plugin, outArgs) == true, "Streamer.bot Started core trigger allowed");

        SetArgs(plugin, new Dictionary<string, object> { { "triggerName", "Streamer.bot Started" }, { "triggerCategory", "Core" }, { "eventSource", "misc" } });
        outArgs = new object[] { null };
        Assert((bool)hasBc.Invoke(plugin, outArgs) == true, "Streamer.bot Started core trigger allowed (eventSource=misc)");

        SetArgs(plugin, new Dictionary<string, object> { { "eventSource", "misc" } });
        outArgs = new object[] { null };
        Assert((bool)hasBc.Invoke(plugin, outArgs) == false, "Unknown misc event without core trigger blocked");

        SetArgs(plugin, new Dictionary<string, object> { { "eventSource", "Websocket" } });
        outArgs = new object[] { null };
        Assert((bool)hasBc.Invoke(plugin, outArgs) == false, "Remote WebSocket call without user blocked");

        SetArgs(plugin, new Dictionary<string, object> { { "eventSource", "Timer" }, { "allowEditorTest", "true" } });
        outArgs = new object[] { null };
        Assert((bool)hasBc.Invoke(plugin, outArgs) == true, "allowEditorTest=true opt-in allowed");

        // 2. Redeem protection in addPoints:
        //    a) Viewer without allowViewerInput cannot spoof input0 or input1
        plugin = CreatePlugin();
        plugin.CPH.SetTwitchUserVar("victim", "watchtimePoints_TestSys", 100, true);
        SetArgs(plugin, new Dictionary<string, object>
        {
            { "rankSystemName", "TestSys" },
            { "user", "viewer1" },
            { "userName", "viewer1" },
            { "userId", "111" },
            { "commandSource", "twitch" },
            { "input0", "@victim" },
            { "input1", "-999" },
            { "pointsToAdd", "5" },
            { "silent", "true" }
        });
        Assert(plugin.addPoints(), "addPoints succeeds for viewer redeem");
        Assert(plugin.CPH.GetTwitchUserVar<int>("victim", "watchtimePoints_TestSys", true) == 100, "Viewer redeem could NOT alter victim points");
        Assert(plugin.CPH.GetTwitchUserVar<int>("viewer1", "watchtimePoints_TestSys", true) == 5, "Viewer redeem credited caller with pointsToAdd");

        //    b) Viewer WITH allowViewerInput=true can choose target (input0) but NOT points (input1)
        SetArgs(plugin, new Dictionary<string, object>
        {
            { "rankSystemName", "TestSys" },
            { "user", "viewer1" },
            { "userName", "viewer1" },
            { "userId", "111" },
            { "commandSource", "twitch" },
            { "allowViewerInput", "true" },
            { "input0", "@victim" },
            { "input1", "-500" },
            { "silent", "true" }
        });
        Assert(plugin.addPoints(), "addPoints succeeds with allowViewerInput=true");
        Assert(plugin.CPH.GetTwitchUserVar<int>("victim", "watchtimePoints_TestSys", true) == 101, "allowViewerInput allowed input0 target but ignored viewer input1 (used default +1)");

        //    c) Mod CAN use input0 and input1
        SetArgs(plugin, new Dictionary<string, object>
        {
            { "rankSystemName", "TestSys" },
            { "user", "mod1" },
            { "userName", "mod1" },
            { "userId", "222" },
            { "commandSource", "twitch" },
            { "isMod", "true" },
            { "input0", "@victim" },
            { "input1", "-10" },
            { "silent", "true" }
        });
        Assert(plugin.addPoints(), "addPoints succeeds for mod with input0/input1");
        Assert(plugin.CPH.GetTwitchUserVar<int>("victim", "watchtimePoints_TestSys", true) == 91, "Mod applied input1 delta (-10)");

        // 3. Corrupt leaderboard backup test
        plugin = CreatePlugin();
        plugin.CPH.Globals["sbot_multirank_leaderboard_BrokenSys"] = "{not-valid-json";
        var loadLb = typeof(CPHInline).GetMethod("LoadLeaderboardUnsafe", BindingFlags.NonPublic | BindingFlags.Instance);
        Assert(loadLb != null, "LoadLeaderboardUnsafe exists");
        loadLb.Invoke(plugin, new object[] { "BrokenSys" });
        Assert(plugin.CPH.GetGlobalVar<string>("sbot_multirank_leaderboard_BrokenSys_corrupt_backup", true) == "{not-valid-json", "Corrupt leaderboard backed up");

        // 4. Path hardening + importMode (overwrite [default] / add / max)
        plugin = CreatePlugin();
        string pluginBackupDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "plugins", "sbot_multirank", "data", "backups");
        Directory.CreateDirectory(pluginBackupDir);
        string safeImportFile = Path.Combine(pluginBackupDir, "_unit_test_import.txt");
        try
        {
            File.WriteAllText(safeImportFile, "userID;platform;username;points\r\n42;twitch;hero;50\r\n");

            // External path blocked by default
            SetArgs(plugin, new Dictionary<string, object>
            {
                { "rankSystemName", "ImpSys" },
                { "filePath", Path.Combine(Path.GetTempPath(), "outside_multirank_test.txt") },
                { "triggerName", "Test" }
            });
            Assert(plugin.importPoints() == false, "External filePath blocked without allowExternalPath=true");

            // Traversal path blocked
            SetArgs(plugin, new Dictionary<string, object>
            {
                { "rankSystemName", "ImpSys" },
                { "filePath", @"plugins\sbot_multirank\..\..\outside.txt" },
                { "triggerName", "Test" }
            });
            Assert(plugin.importPoints() == false, "Path traversal blocked");

            // Default importMode = overwrite (re-importing twice does NOT double points)
            plugin.CPH.SetTwitchUserVar("hero", "watchtimePoints_ImpSys", 80, true);
            SetArgs(plugin, new Dictionary<string, object>
            {
                { "rankSystemName", "ImpSys" },
                { "filePath", safeImportFile },
                { "triggerName", "Test" }
            });
            Assert(plugin.importPoints(), "importPoints (default overwrite) succeeded");
            Assert(plugin.CPH.GetTwitchUserVar<int>("hero", "watchtimePoints_ImpSys", true) == 50, "Default importMode='overwrite' set points to 50");

            // importMode = max keeps higher value
            plugin.CPH.SetTwitchUserVar("hero", "watchtimePoints_ImpSys", 90, true);
            SetArgs(plugin, new Dictionary<string, object>
            {
                { "rankSystemName", "ImpSys" },
                { "filePath", safeImportFile },
                { "importMode", "max" },
                { "triggerName", "Test" }
            });
            Assert(plugin.importPoints(), "importPoints (max) succeeded");
            Assert(plugin.CPH.GetTwitchUserVar<int>("hero", "watchtimePoints_ImpSys", true) == 90, "importMode='max' kept higher value 90");

            // importMode = add adds points
            SetArgs(plugin, new Dictionary<string, object>
            {
                { "rankSystemName", "ImpSys" },
                { "filePath", safeImportFile },
                { "importMode", "add" },
                { "triggerName", "Test" }
            });
            Assert(plugin.importPoints(), "importPoints (add) succeeded");
            Assert(plugin.CPH.GetTwitchUserVar<int>("hero", "watchtimePoints_ImpSys", true) == 140, "importMode='add' summed 90 + 50 = 140");
        }
        finally
        {
            try { if (File.Exists(safeImportFile)) File.Delete(safeImportFile); } catch { }
        }

        // 5. DeleteRankSystem test (keeps or clears user points and cleans globals/knownSystems)
        plugin = CreatePlugin();
        plugin.CPH.Globals["TempSys"] = "[{\"Rank\":\"Start\",\"Points\":0}]";
        plugin.CPH.Globals["sbot_multirank_leaderboard_TempSys"] = "[{\"Username\":\"hero\",\"UserId\":\"42\",\"Points\":55}]";
        plugin.CPH.Globals["sbot_multirank_knownSystems"] = "[\"Giveaway\",\"TempSys\"]";
        plugin.CPH.SetTwitchUserVar("hero", "watchtimePoints_TempSys", 55, true);
        var delSys = typeof(CPHInline).GetMethod("DeleteRankSystem", BindingFlags.NonPublic | BindingFlags.Instance);
        Assert(delSys != null, "DeleteRankSystem exists");
        object[] delArgs = new object[] { "TempSys", true, 0, "" };
        Assert((bool)delSys.Invoke(plugin, delArgs) == true, "DeleteRankSystem succeeded");
        Assert(plugin.CPH.GetGlobalVar<string>("TempSys", true) == null, "TempSys rank global removed");
        Assert(plugin.CPH.GetGlobalVar<string>("sbot_multirank_leaderboard_TempSys", true) == null, "TempSys leaderboard global removed");
        Assert(plugin.CPH.GetGlobalVar<string>("sbot_multirank_knownSystems", true) == "[\"Giveaway\"]", "TempSys removed from knownSystems");
        Assert(plugin.CPH.GetTwitchUserVar<int>("hero", "watchtimePoints_TempSys", true) == 0, "TempSys user points cleared");

        // 6. OS language auto-detection & GUI i18n fallback tests
        var langTester = new TestableMultirank();
        var osMap = new Dictionary<string, string>
        {
            { "de-DE", "de" }, { "en-US", "en" }, { "es-ES", "es" }, { "fr-FR", "fr" },
            { "pt-BR", "pt-br" }, { "tr-TR", "tr" }, { "nl-NL", "nl" }, { "pl-PL", "pl" },
            { "ja-JP", "en" }, { "", "en" }
        };
        foreach (var kv in osMap)
        {
            langTester.MockOsCulture = kv.Key;
            Assert(langTester.CallDetectSystemLanguage() == kv.Value, "OS culture '" + kv.Key + "' -> '" + kv.Value + "'");
        }
        Assert(langTester.CallResolveGuiLanguage("custom") == "en", "ResolveGuiLanguage('custom') == 'en'");

        Console.WriteLine("ALL sbot_multirank TESTS PASSED!");
        return 0;
    }
}