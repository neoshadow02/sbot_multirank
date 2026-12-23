#!/usr/bin/env python3
"""
Builds and verifies Streamer.bot dual-package exports for sbot_multirank:
  - import.sb  (Full Initial Setup: all actions, settings, commands, examples)
  - update.sb  (Safe Core-Update: ONLY the central C# Core Engine action with identical GUIDs)

Conforms to Streamer.bot v1.0.7+ schema (version: 24, mtime=0 -> U0JBRR+LCAAAAAAA).
"""

import base64
import gzip
import hashlib
import json
import os
import re
import sys
import uuid

REPO_ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
MAIN_CS_PATH = os.path.join(REPO_ROOT, "main.cs")
IMPORT_SB_PATH = os.path.join(REPO_ROOT, "import.sb")
UPDATE_SB_PATH = os.path.join(REPO_ROOT, "update.sb")
SHA256SUMS_PATH = os.path.join(REPO_ROOT, "SHA256SUMS")
README_PATH = os.path.join(REPO_ROOT, "README.md")
CATALOG_JSON_PATH = os.path.join(REPO_ROOT, "plugin.catalog.json")

VERSION = "2.1.1"
DEFAULT_QUEUE = "00000000-0000-0000-0000-000000000000"
NS_UUID = uuid.UUID("7d7730ce-ff4c-44d0-80a4-ae9015357e59")

# Preserved GUIDs from original sbot_multirank export (prevents duplicates on re-import)
CORE_ACTION_ID = "7d7730ce-ff4c-44d0-80a4-ae9015357e59"
CORE_CSHARP_SA_ID = "90af9575-aa1c-4402-8697-8fe24bd61c0f"

ACT_TWITCH_LIVE_ID = "0ec77c9f-bf2a-49df-8104-c021aca860c7"
ACT_TWITCH_OFF_ID = "f1e583af-9240-4fc8-a99f-b0775e7e2a60"

ACT_INIT_GIVEAWAY_ID = "3f6c80a1-36f2-4557-8ae4-6b0c4888b3e7"
ACT_TIMER_GIVEAWAY_ID = "807e5080-6553-4a85-b054-030e3282f2f1"
ACT_RANK_GIVEAWAY_ID = "e925a4e0-f1ed-42cd-9d8a-ae39a670e3fe"
ACT_LB_GIVEAWAY_ID = "e48ac6a0-0a72-48f9-890d-a39fed420212"
ACT_SET_GIVEAWAY_ID = "b990ce25-15f1-47cf-ac54-28cf4d80e9f4"
ACT_RESET_GIVEAWAY_ID = "b8542f13-37c9-449b-a8e4-331a9aaac958"
ACT_EXPORT_GIVEAWAY_ID = "dcc76ba8-a346-45ca-802d-958352d43304"
ACT_IMPORT_GIVEAWAY_ID = "4a46a99a-8fff-40b2-a16c-817ddb43c7f3"
ACT_REBUILD_GIVEAWAY_ID = "b682f1f7-cf73-4121-93d9-7d67ea842e44"

ACT_INIT_ZELDA_ID = "3477e0c7-f080-4b5f-bed9-e63c2f637f7f"
ACT_TIMER_ZELDA_ID = "67d43931-6a51-48c0-8a8c-c4c5cb3739cb"
ACT_LB_ZELDA_ID = "169260e2-af23-444a-a24e-d95630e3bd97"
ACT_EXPORT_ZELDA_ID = "c2768501-35f5-41be-8a2d-d49ef4f5a6f5"
ACT_IMPORT_ZELDA_ID = "8b5c2f19-6cb1-4932-af03-4762954ab975"
ACT_REBUILD_ZELDA_ID = "236b28cf-dce8-4026-98e0-f9da2dd55ca4"

CMD_RANK_GIVEAWAY_ID = "af5736ee-ef7e-4edb-ae8a-2c57bc36fb21"
CMD_SET_GIVEAWAY_ID = "18824585-08be-4d8b-bf73-2042096e20ed"
CMD_LB_GIVEAWAY_ID = "083b9b3f-a933-43da-861f-0cc9b6bf3acb"
CMD_LB_ZELDA_ID = "c2e6c05b-ff8b-4dec-a1d1-94dd1bd05395"

PORTABLE_REFERENCES = [
    r"C:\Windows\Microsoft.NET\Framework64\v4.0.30319\mscorlib.dll",
    r"C:\Windows\Microsoft.NET\Framework64\v4.0.30319\System.dll",
    r"C:\Windows\Microsoft.NET\Framework64\v4.0.30319\System.Core.dll",
    r".\Newtonsoft.Json.dll",
    r"C:\Windows\Microsoft.NET\Framework64\v4.0.30319\WPF\PresentationFramework.dll",
    r"C:\Windows\Microsoft.NET\Framework64\v4.0.30319\WPF\PresentationCore.dll",
    r"C:\Windows\Microsoft.NET\Framework64\v4.0.30319\WPF\WindowsBase.dll",
    r"C:\Windows\Microsoft.NET\Framework64\v4.0.30319\System.Xaml.dll",
]

ZELDA_RANKS = [
    ("Schleim", 0),
    ("Flederbeißer", 120),
    ("Oktorok", 240),
    ("Pyromagnus", 480),
    ("Fluch-Bokblin", 960),
    ("Bokblin", 1920),
    ("Blauer Bokblin", 3840),
    ("Schwarzer Bokblin", 7680),
    ("Silberner Bokblin", 11520),
    ("Fluch-Moblin", 14400),
    ("Moblin", 18000),
    ("Blauer Moblin", 22500),
    ("Schwarzer Moblin", 28125),
    ("Silberner Moblin", 35156),
    ("Fluch-Echsalfos", 43945),
    ("Echsalfos", 50537),
    ("Blauer Echsalfos", 58117),
    ("Schwarzer Echsalfos", 66835),
    ("Silberner Echsalfos", 75523),
    ("Hinox", 85342),
    ("Blauer Hinox", 96436),
    ("Schwarzer Hinox", 108973),
    ("Nano Wächter", 123139),
    ("Nano Wächter 2.0", 136685),
    ("Nano Wächter 3.0", 151720),
    ("Nano Wächter 4.0", 165375),
    ("Wächter", 180259),
    ("Moldora", 196482),
    ("Königsmoldora", 214165),
    ("Leune", 233440),
    ("Blauer Leune", 254450),
    ("Weißer Leune", 277351),
    ("Silberner Leune", 302312),
    ("Ganons Donnerfluch", 329520),
    ("Ganons Feuerfluch", 359177),
    ("Ganons Wasserfluch", 391503),
    ("Ganons Windfluch", 426738),
    ("Verheerung Ganon", 465145),
    ("Dämonenbestie Ganon", 507008),
    ("Eldra", 552639),
    ("Naydra", 602376),
    ("Farodra", 656590),
]


def gid(key: str) -> str:
    return str(uuid.uuid5(NS_UUID, key))


def make_action(act_id: str, name: str, group: str, sub_actions: list, triggers: list = None,
                enabled: bool = True, collapsed: list = None, queue_id: str = None) -> dict:
    return {
        "id": act_id,
        "queue": queue_id or DEFAULT_QUEUE,
        "enabled": enabled,
        "excludeFromHistory": False,
        "excludeFromPending": False,
        "name": name,
        "group": group,
        "alwaysRun": False,
        "randomAction": False,
        "concurrent": False,
        "triggers": triggers or [],
        "subActions": sub_actions,
        "collapsedGroups": collapsed or [],
    }


def make_command(cmd_id: str, name: str, command: str, group: str, enabled: bool = True) -> dict:
    return {
        "id": cmd_id,
        "name": name,
        "enabled": enabled,
        "include": False,
        "mode": 0,
        "command": command,
        "regexExplicitCapture": False,
        "location": 0,
        "ignoreBotAccount": True,
        "ignoreInternal": True,
        "sources": 3,
        "persistCounter": False,
        "persistUserCounter": False,
        "caseSensitive": False,
        "globalCooldown": 0,
        "userCooldown": 0,
        "group": group,
        "grantType": 0,
        "permittedUsers": [],
        "permittedGroups": [],
        "_uiIwwMNAAL8h4D3YWTFGiJcGDYdb": command,
    }


def sa_comment(key: str, text: str, index: int, color: str = "#80FF00", parent_id=None) -> dict:
    return {
        "value": text,
        "color": color,
        "id": gid(key),
        "weight": 0.0,
        "type": 1009,
        "parentId": parent_id,
        "enabled": True,
        "index": index,
    }


def sa_set_arg(key: str, var_name: str, value, index: int, parent_id=None, auto_type: bool = True) -> dict:
    return {
        "variableName": var_name,
        "value": value,
        "autoType": auto_type,
        "id": gid(key),
        "weight": 0.0,
        "type": 123,
        "parentId": parent_id,
        "enabled": True,
        "index": index,
    }


def sa_group(key: str, name: str, index: int, children: list, color: str = "#00FFFF", parent_id=None) -> dict:
    group_id = gid(key)
    for idx, ch in enumerate(children):
        ch["parentId"] = group_id
        ch["index"] = idx
    return {
        "name": name,
        "color": color,
        "random": False,
        "subActions": children,
        "id": group_id,
        "weight": 0.0,
        "type": 99900,
        "parentId": parent_id,
        "enabled": True,
        "index": index,
    }


def sa_run_action(key: str, target_action_id: str, index: int, parent_id=None) -> dict:
    return {
        "actionId": target_action_id,
        "runImmedately": True,
        "id": gid(key),
        "weight": 0.0,
        "type": 4,
        "parentId": parent_id,
        "enabled": True,
        "index": index,
    }


def sa_exec_method(key: str, method: str, index: int, parent_id=None) -> dict:
    return {
        "executeCodeId": CORE_CSHARP_SA_ID,
        "method": method,
        "runOnUiThread": False,
        "saveResultToVariable": False,
        "saveToVariable": None,
        "id": gid(key),
        "weight": 0.0,
        "type": 99998,
        "parentId": parent_id,
        "enabled": True,
        "index": index,
    }


def trig_cmd(key: str, cmd_id: str) -> dict:
    return {
        "commandId": cmd_id,
        "id": gid(key),
        "type": 401,
        "enabled": True,
        "exclusions": [],
    }


def trig_simple(key: str, trig_type: int, enabled: bool = True) -> dict:
    return {
        "id": gid(key),
        "type": trig_type,
        "enabled": enabled,
        "exclusions": [],
    }


def build_core_action(main_cs_bytes: bytes) -> dict:
    byte_code = base64.b64encode(main_cs_bytes).decode("ascii")
    csharp_sa = {
        "name": "[Multirank] Core Engine",
        "description": "Multirank System v" + VERSION + " (i18n + GitHub Update Checker)",
        "byteCode": byte_code,
        "precompile": True,
        "delayStart": False,
        "saveResultToVariable": False,
        "saveToVariable": None,
        "references": PORTABLE_REFERENCES,
        "id": CORE_CSHARP_SA_ID,
        "weight": 0.0,
        "type": 99999,
        "parentId": None,
        "enabled": True,
        "index": 0,
    }
    return make_action(
        CORE_ACTION_ID,
        "[Multirank] - Core - Main Engine",
        "[sbot_multirank] Multirank - Core",
        [csharp_sa],
        triggers=[],
    )


def build_settings_gui_action() -> dict:
    act_id = gid("action:settings:gui")
    return make_action(
        act_id,
        "[Multirank] - Settings GUI - Open GUI",
        "[sbot_multirank] Multirank - Settings GUI",
        [
            sa_comment("gui:comment", "Opens the native WPF Dark-Mode Settings GUI (click Test on the Test trigger)", 0, "#9146FF"),
            sa_exec_method("gui:exec", "OpenSettingsGui", 1),
        ],
        triggers=[{
            "variables": {},
            "id": gid("trig:settings:gui:test"),
            "type": 702,
            "enabled": True,
            "exclusions": [],
        }],
    )


def build_settings_config_action() -> tuple:
    act_id = gid("action:settings:config")
    sub_actions = [
        sa_comment("cfg:comment", "Multirank Global Configuration (applied automatically by commands)", 0, "#80FF00"),
        sa_set_arg("cfg:debug", "multirankDebug", False, 1),
        sa_set_arg("cfg:botGroup", "multirankBotGroupName", "Bots", 2),
        sa_set_arg("cfg:backupFolder", "multirankBackupFolder", r"plugins\sbot_multirank\data\backups", 3),
        sa_set_arg("cfg:sendChat", "multirankSendChatResponses", True, 4),
        sa_set_arg("cfg:checkUpdates", "multirankCheckForUpdates", True, 5),
        sa_set_arg("cfg:notifyUpdates", "multirankUpdateNotifyChat", True, 6),
    ]
    return act_id, make_action(act_id, "[Multirank] - Settings GUI - Legacy Config", "[sbot_multirank] Multirank - Settings GUI", sub_actions)


def build_settings_language_action() -> tuple:
    act_id = gid("action:settings:language")

    grp_ranks = sa_group("lang:grp:ranks", "1. Rank & Points", 0, [
        sa_set_arg("lang:mrMsgNoRank", "mrMsgNoRank", "Kein Rang", 0),
        sa_set_arg("lang:mrMsgMaxRank", "mrMsgMaxRank", "Max", 1),
        sa_set_arg("lang:mrMsgUserRank", "mrMsgUserRank", '@%targetUser%, du hast %currentPoints% Punkte und den Rang "%currentRank%" (%system%). Bis zum nächsten Rang "%nextRank%" fehlen noch %pointsNeeded% Punkte.', 2),
        sa_set_arg("lang:mrMsgUserRankMax", "mrMsgUserRankMax", '@%targetUser%, du hast %currentPoints% Punkte und den höchsten Rang "%currentRank%" (%system%) erreicht!', 3),
        sa_set_arg("lang:mrMsgSystemNotFound", "mrMsgSystemNotFound", '⚠️ Das Rangsystem "%system%" wurde noch nicht initialisiert.', 4),
        sa_set_arg("lang:mrMsgPointsSet", "mrMsgPointsSet", '✅ Punkte für %targetUser% im System "%system%" wurden auf %points% gesetzt.', 5),
        sa_set_arg("lang:mrMsgPointsReset", "mrMsgPointsReset", '✅ Punkte für %targetUser% im System "%system%" wurden zurückgesetzt.', 6),
        sa_set_arg("lang:mrMsgPointsAdded", "mrMsgPointsAdded", '✅ +%amount% Punkte für %targetUser% im System "%system%" hinzugefügt! Aktuell: %points%.', 7),
        sa_set_arg("lang:mrMsgPointsRemoved", "mrMsgPointsRemoved", '✅ %amount% Punkte bei %targetUser% im System "%system%" abgezogen! Aktuell: %points%.', 8),
        sa_set_arg("lang:mrMsgPointsRemovedReset", "mrMsgPointsRemovedReset", '✅ %amount% Punkte bei %targetUser% im System "%system%" abgezogen! Aktuell: 0 (zurückgesetzt).', 9),
        sa_set_arg("lang:mrMsgMissingTargetUser", "mrMsgMissingTargetUser", "❌ %user%, bitte gib einen Ziel-User an!", 10),
        sa_set_arg("lang:mrMsgInvalidPoints", "mrMsgInvalidPoints", "❌ %user%, bitte gib eine gültige Punktezahl an!", 11),
    ], "#00BFFF")

    grp_lb = sa_group("lang:grp:lb", "2. Leaderboard", 1, [
        sa_set_arg("lang:mrMsgLeaderboardHeader", "mrMsgLeaderboardHeader", "🏆 Top %top% (%system%): %entries%", 0),
        sa_set_arg("lang:mrMsgLeaderboardEmpty", "mrMsgLeaderboardEmpty", 'ℹ️ Für "%system%" sind noch keine Leaderboard-Daten vorhanden.', 1),
        sa_set_arg("lang:mrMsgLeaderboardEntry", "mrMsgLeaderboardEntry", "%pos%. %user% (%points% %unit%)", 2),
        sa_set_arg("lang:mrMsgPointsUnit", "mrMsgPointsUnit", "Pkt", 3),
    ], "#00BFFF")

    grp_admin = sa_group("lang:grp:admin", "3. System & Admin", 2, [
        sa_set_arg("lang:mrMsgPermissionDenied", "mrMsgPermissionDenied", "❌ %user%, du hast keine Berechtigung für diesen Befehl! (Nur Moderatoren/Broadcaster)", 0),
        sa_set_arg("lang:mrMsgSystemInitialized", "mrMsgSystemInitialized", '✅ Rangsystem "%system%" initialisiert.', 1),
        sa_set_arg("lang:mrMsgSystemReset", "mrMsgSystemReset", '✅ Rangsystem "%system%" wurde zurückgesetzt (%count% User geleert).', 2),
        sa_set_arg("lang:mrMsgSystemResetConfirm", "mrMsgSystemResetConfirm", '⚠️ @%user%: Rangsystem "%system%" (%count% User) wirklich komplett zurücksetzen? Bestätige innerhalb von %seconds%s mit "!resetRank confirm" oder brich mit "!resetRank cancel" ab.', 3),
        sa_set_arg("lang:mrMsgSystemResetFailed", "mrMsgSystemResetFailed", '❌ Zurücksetzen des Rangsystems "%system%" fehlgeschlagen. Details im Streamer.bot-Log.', 4),
        sa_set_arg("lang:mrMsgSystemResetCancelled", "mrMsgSystemResetCancelled", 'ℹ️ Zurücksetzen des Rangsystems "%system%" wurde abgebrochen.', 5),
        sa_set_arg("lang:mrMsgSystemResetNoPending", "mrMsgSystemResetNoPending", "ℹ️ Keine aktive Reset-Anfrage vorhanden oder die Bestätigungszeit ist abgelaufen.", 6),
        sa_set_arg("lang:mrMsgSystemResetUsage", "mrMsgSystemResetUsage", "ℹ️ Verwendung: !resetRank <System> | Bestätigen: !resetRank confirm | Abbrechen: !resetRank cancel", 7),
        sa_set_arg("lang:mrMsgExportSuccess", "mrMsgExportSuccess", '✅ Export für "%system%" gespeichert (%filePath%).', 8),
        sa_set_arg("lang:mrMsgImportSuccess", "mrMsgImportSuccess", '✅ Import für "%system%" abgeschlossen.', 9),
    ], "#00BFFF")

    grp_update = sa_group("lang:grp:update", "4. Update System", 3, [
        sa_set_arg("lang:mrMsgUpdateAvailable", "mrMsgUpdateAvailable", "🔔 Multirank-Update verfügbar! Aktuell: v%currentVersion% → Neu: v%latestVersion% | %url%", 0),
        sa_set_arg("lang:mrMsgUpdateUpToDate", "mrMsgUpdateUpToDate", "✅ Multirank ist auf dem neuesten Stand (v%currentVersion%).", 1),
        sa_set_arg("lang:mrMsgUpdateCheckFailed", "mrMsgUpdateCheckFailed", "⚠️ Update-Prüfung fehlgeschlagen (aktuell: v%currentVersion%). Details im Streamer.bot-Log.", 2),
        sa_set_arg("lang:mrMsgUpdateDenied", "mrMsgUpdateDenied", "❌ %user%, nur der Broadcaster darf den Update-Check ausführen!", 3),
        sa_set_arg("lang:mrMsgUpdateDownloadSuccess", "mrMsgUpdateDownloadSuccess", "📦 Update v%latestVersion% gespeichert (%filePath%) & in die Zwischenablage kopiert! In Streamer.bot: Import → Strg+V → Import.", 4),
        sa_set_arg("lang:mrMsgUpdateDownloadFileOnly", "mrMsgUpdateDownloadFileOnly", "📦 Update v%latestVersion% gespeichert unter: %filePath% (Inhalt kopieren → Streamer.bot → Import).", 5),
        sa_set_arg("lang:mrMsgUpdateDownloadFailed", "mrMsgUpdateDownloadFailed", "❌ Download von Update v%latestVersion% fehlgeschlagen. Details im Streamer.bot-Log.", 6),
        sa_set_arg("lang:mrMsgUpdateDownloadDenied", "mrMsgUpdateDownloadDenied", "❌ %user%, nur der Broadcaster darf das Update herunterladen!", 7),
    ], "#00BFFF")

    custom_root = sa_group(
        "lang:grp:custom",
        "Custom Language: Only applies when %multirankLanguage% is set to 'custom'",
        2,
        [grp_ranks, grp_lb, grp_admin, grp_update],
        "#00FFFF",
    )

    sub_actions = [
        sa_comment(
            "lang:comment",
            "Available Built-in Languages: custom, de (German), en (English), es (Spanish), fr (French), pt-br (Portuguese), tr (Turkish), nl (Dutch), pl (Polish)",
            0,
            "#80FF00",
        ),
        sa_set_arg("lang:language", "multirankLanguage", "de", 1),
        custom_root,
    ]
    collapsed = [custom_root["id"], grp_ranks["id"], grp_lb["id"], grp_admin["id"], grp_update["id"]]
    return act_id, make_action(act_id, "[Multirank] - Settings GUI - Legacy Language", "[sbot_multirank] Multirank - Settings GUI", sub_actions, collapsed=collapsed)


def build_timer_action(act_id: str, system_name: str, group: str, points_per_tick: int = 1) -> dict:
    # Present Viewers trigger (type: 124), checks global var isTwitchLive == True before calling addWatchPoints
    exec_sa = sa_exec_method(f"timer:{system_name}:exec", "addWatchPoints", 0)
    true_branch = {
        "random": False,
        "subActions": [exec_sa],
        "id": gid(f"timer:{system_name}:true"),
        "weight": 0.0,
        "type": 99901,
        "parentId": gid(f"timer:{system_name}:if"),
        "enabled": True,
        "index": 0,
    }
    exec_sa["parentId"] = true_branch["id"]
    false_branch = {
        "random": False,
        "subActions": [],
        "id": gid(f"timer:{system_name}:false"),
        "weight": 0.0,
        "type": 99902,
        "parentId": gid(f"timer:{system_name}:if"),
        "enabled": True,
        "index": 1,
    }
    if_sa = {
        "input": "%isLive%",
        "operation": 0,
        "value": "True",
        "autoType": True,
        "subActions": [true_branch, false_branch],
        "id": gid(f"timer:{system_name}:if"),
        "weight": 0.0,
        "type": 120,
        "parentId": None,
        "enabled": True,
        "index": 0,
    }
    get_live = {
        "source": 0,
        "variableName": "isTwitchLive",
        "persisted": False,
        "destinationVariable": "isLive",
        "defaultValue": False,
        "id": gid(f"timer:{system_name}:getlive"),
        "weight": 0.0,
        "type": 121,
        "parentId": None,
        "enabled": True,
        "index": 0,
    }

    sub_actions = [
        sa_group(f"timer:{system_name}:grp:live", "Check if Twitch is Live", 0, [get_live], "#B31DA2FF"),
        sa_group(f"timer:{system_name}:grp:sys", "Set Rank System Name", 1, [
            sa_set_arg(f"timer:{system_name}:sys", "rankSystemName", system_name, 0),
        ], "#B31DA2FF"),
        sa_group(f"timer:{system_name}:grp:pts", "Points per Tick", 2, [
            sa_set_arg(f"timer:{system_name}:pts", "pointsToAdd", points_per_tick, 0),
        ], "#B31DA2FF"),
        sa_group(f"timer:{system_name}:grp:exec", "Execute Logic", 3, [if_sa], "#B31DA2FF"),
    ]
    return make_action(
        act_id,
        f"[Multirank] - {system_name} - Timer Add Points",
        group,
        sub_actions,
        triggers=[trig_simple(f"timer:{system_name}:trig", 124)],
    )


def build_init_rank_action(act_id: str, system_name: str, group: str, ranks: list) -> dict:
    sub_actions = [
        sa_group(f"init:{system_name}:grp:sys", "Set Rank System Name", 0, [
            sa_set_arg(f"init:{system_name}:sys", "rankSystemName", system_name, 0),
            sa_set_arg(f"init:{system_name}:allow", "allowEditorTest", True, 1),
            sa_set_arg(f"init:{system_name}:count", "rankCount", len(ranks), 2),
        ], "#B31DA2FF"),
    ]
    collapsed = []
    for idx, (r_name, r_pts) in enumerate(ranks, start=1):
        grp = sa_group(f"init:{system_name}:grp:r{idx}", f"Rank {idx}", idx, [
            sa_set_arg(f"init:{system_name}:r{idx}:name", f"rank_{idx}_name", r_name, 0),
            sa_set_arg(f"init:{system_name}:r{idx}:pts", f"rank_{idx}_points", r_pts, 1),
        ], "#B31DA2FF")
        sub_actions.append(grp)
        collapsed.append(grp["id"])

    sub_actions.append(sa_exec_method(f"init:{system_name}:exec", "InizialRankSystem", len(sub_actions)))
    return make_action(
        act_id,
        f"[Multirank] - {system_name} - Initialize Rank System",
        group,
        sub_actions,
        triggers=[trig_simple(f"init:{system_name}:trig", 706)],
        collapsed=collapsed,
    )


def encode_sb(obj: dict) -> str:
    json_bytes = json.dumps(obj, separators=(",", ":"), ensure_ascii=False).encode("utf-8")
    payload = b"SBAE" + gzip.compress(json_bytes, compresslevel=9, mtime=0)
    sb_string = base64.b64encode(payload).decode("ascii")
    assert sb_string.startswith("U0JBRR+LCAAAAAAA"), "Encoded .sb does not start with deterministic SBAE/GZip header!"
    return sb_string


def build_all():
    with open(MAIN_CS_PATH, "rb") as f:
        main_cs_bytes = f.read()

    core_action = build_core_action(main_cs_bytes)
    cfg_id, cfg_action = build_settings_config_action()
    lang_id, lang_action = build_settings_language_action()

    # Twitch Live / Offline tracking actions
    act_live = make_action(
        ACT_TWITCH_LIVE_ID,
        "[Multirank] - Core - Checks (Twitch Live)",
        "[sbot_multirank] Multirank - Core",
        [{
            "destination": 0,
            "variableName": "isTwitchLive",
            "persisted": False,
            "source": 0,
            "value": True,
            "autoType": True,
            "id": gid("live:setvar"),
            "weight": 0.0,
            "type": 122,
            "parentId": None,
            "enabled": True,
            "index": 0,
        }],
        triggers=[trig_simple("live:trig", 154)],
    )
    act_off = make_action(
        ACT_TWITCH_OFF_ID,
        "[Multirank] - Core - Checks (Twitch Offline)",
        "[sbot_multirank] Multirank - Core",
        [{
            "destination": 0,
            "variableName": "isTwitchLive",
            "persisted": False,
            "source": 0,
            "value": False,
            "autoType": True,
            "id": gid("off:setvar"),
            "weight": 0.0,
            "type": 122,
            "parentId": None,
            "enabled": True,
            "index": 0,
        }],
        triggers=[trig_simple("off:trig", 155)],
    )

    # Update Commands & Actions (Broadcaster-only enforced in C#)
    cmd_update_id = gid("cmd:multirankUpdate")
    cmd_getupdate_id = gid("cmd:multirankGetUpdate")
    cmd_rank_zelda_id = gid("cmd:zrank")

    act_update_startup = make_action(
        gid("action:update:startup"),
        "[Multirank] - Core - Startup Update Check",
        "[sbot_multirank] Multirank - Core",
        [
            sa_exec_method("upd:start:exec", "CheckForUpdate", 2),
        ],
        triggers=[trig_simple("upd:start:trig", 706)],
    )
    act_update_manual = make_action(
        gid("action:update:manual"),
        "[Multirank] - Core - Update Check (!multirankUpdate)",
        "[sbot_multirank] Multirank - Core",
        [
            sa_exec_method("upd:man:exec", "CheckUpdateManual", 2),
        ],
        triggers=[trig_cmd("upd:man:trig", cmd_update_id)],
    )
    act_update_download = make_action(
        gid("action:update:download"),
        "[Multirank] - Core - Update Download (!multirankGetUpdate)",
        "[sbot_multirank] Multirank - Core",
        [
            sa_exec_method("upd:dl:exec", "DownloadUpdate", 2),
        ],
        triggers=[trig_cmd("upd:dl:trig", cmd_getupdate_id)],
    )

    # Example 1: Giveaway Rank System
    grp_gw = "[sbot_multirank] Multirank - Examples (Giveaway)"
    act_init_gw = build_init_rank_action(ACT_INIT_GIVEAWAY_ID, "Giveaway", grp_gw, [
        ("nicht berechtigt", 0),
        ("berechtigt", 480),
    ])
    act_timer_gw = build_timer_action(ACT_TIMER_GIVEAWAY_ID, "Giveaway", grp_gw, 1)
    act_rank_gw = make_action(
        ACT_RANK_GIVEAWAY_ID,
        "[Multirank] - Giveaway - Command User Rank",
        grp_gw,
        [
            sa_group("gw:rank:grp", "Set Rank System Name", 2, [
                sa_set_arg("gw:rank:sys", "rankSystemName", "Giveaway", 0),
            ], "#B31DA2FF"),
            sa_exec_method("gw:rank:exec", "Execute", 3),
        ],
        triggers=[trig_cmd("gw:rank:trig", CMD_RANK_GIVEAWAY_ID)],
    )
    act_lb_gw = make_action(
        ACT_LB_GIVEAWAY_ID,
        "[Multirank] - Giveaway - Command Leaderboard",
        grp_gw,
        [
            sa_group("gw:lb:grp", "Leaderboard Settings", 2, [
                sa_set_arg("gw:lb:sys", "rankSystemName", "Giveaway", 0),
                sa_set_arg("gw:lb:top", "topPlaces", 10, 1),
            ], "#B31DA2FF"),
            sa_exec_method("gw:lb:exec", "getLeaderboard", 3),
        ],
        triggers=[trig_cmd("gw:lb:trig", CMD_LB_GIVEAWAY_ID)],
    )
    act_set_gw = make_action(
        ACT_SET_GIVEAWAY_ID,
        "[Multirank] - Giveaway - Command Set Points",
        grp_gw,
        [
            sa_group("gw:set:grp", "Set Points Arguments", 2, [
                sa_set_arg("gw:set:sys", "rankSystemName", "Giveaway", 0),
                sa_set_arg("gw:set:user", "targetUser", "%input0%", 1),
                sa_set_arg("gw:set:pts", "pointsToSet", "%input1%", 2),
            ], "#B31DA2FF"),
            sa_exec_method("gw:set:exec", "setWatchPoints", 3),
        ],
        triggers=[trig_cmd("gw:set:trig", CMD_SET_GIVEAWAY_ID)],
    )
    act_reset_gw = make_action(
        ACT_RESET_GIVEAWAY_ID,
        "[Multirank] - Giveaway - Admin Reset System",
        grp_gw,
        [
            sa_comment("gw:reset:warn", "Safety: Set confirmReset to True before running manually to wipe all Giveaway points!", 0, "#FF8000"),
            sa_group("gw:reset:grp", "Reset Settings", 1, [
                sa_set_arg("gw:reset:sys", "rankSystemName", "Giveaway", 0),
                sa_set_arg("gw:reset:confirm", "confirmReset", False, 1),
            ], "#B31DA2FF"),
            sa_exec_method("gw:reset:exec", "resetSystem", 2),
        ],
    )
    act_export_gw = make_action(
        ACT_EXPORT_GIVEAWAY_ID,
        "[Multirank] - Giveaway - Admin Export Points",
        grp_gw,
        [
            sa_group("gw:exp:grp", "Export Settings", 1, [
                sa_set_arg("gw:exp:sys", "rankSystemName", "Giveaway", 0),
                sa_set_arg("gw:exp:path", "exportPath", r"plugins\sbot_multirank\data\backups", 1),
            ], "#B31DA2FF"),
            sa_exec_method("gw:exp:exec", "exportPoints", 2),
        ],
    )
    act_import_gw = make_action(
        ACT_IMPORT_GIVEAWAY_ID,
        "[Multirank] - Giveaway - Admin Import Points",
        grp_gw,
        [
            sa_group("gw:imp:grp", "Import Settings", 1, [
                sa_set_arg("gw:imp:sys", "rankSystemName", "Giveaway", 0),
                sa_set_arg("gw:imp:path", "filePath", r"plugins\sbot_multirank\data\backups\Giveaway.txt", 1),
            ], "#B31DA2FF"),
            sa_exec_method("gw:imp:exec", "importPoints", 2),
        ],
    )
    act_rebuild_gw = make_action(
        ACT_REBUILD_GIVEAWAY_ID,
        "[Multirank] - Giveaway - Admin Rebuild Leaderboard",
        grp_gw,
        [
            sa_group("gw:reb:grp", "Rebuild Settings (leave filePath empty to rebuild from Streamer.bot DB)", 1, [
                sa_set_arg("gw:reb:sys", "rankSystemName", "Giveaway", 0),
                sa_set_arg("gw:reb:path", "filePath", "", 1),
            ], "#B31DA2FF"),
            sa_exec_method("gw:reb:exec", "initLeaderboardFromFile", 2),
        ],
    )

    # Example 2: Zelda Rank System (42 ranks)
    grp_zelda = "[sbot_multirank] Multirank - Examples (Zelda)"
    act_init_z = build_init_rank_action(ACT_INIT_ZELDA_ID, "Zelda", grp_zelda, ZELDA_RANKS)
    act_timer_z = build_timer_action(ACT_TIMER_ZELDA_ID, "Zelda", grp_zelda, 1)
    act_rank_z = make_action(
        gid("action:zelda:rank"),
        "[Multirank] - Zelda - Command User Rank",
        grp_zelda,
        [
            sa_group("z:rank:grp", "Set Rank System Name", 2, [
                sa_set_arg("z:rank:sys", "rankSystemName", "Zelda", 0),
            ], "#B31DA2FF"),
            sa_exec_method("z:rank:exec", "Execute", 3),
        ],
        triggers=[trig_cmd("z:rank:trig", cmd_rank_zelda_id)],
    )
    act_lb_z = make_action(
        ACT_LB_ZELDA_ID,
        "[Multirank] - Zelda - Command Leaderboard",
        grp_zelda,
        [
            sa_group("z:lb:grp", "Leaderboard Settings", 2, [
                sa_set_arg("z:lb:sys", "rankSystemName", "Zelda", 0),
                sa_set_arg("z:lb:top", "topPlaces", 10, 1),
            ], "#B31DA2FF"),
            sa_exec_method("z:lb:exec", "getLeaderboard", 3),
        ],
        triggers=[trig_cmd("z:lb:trig", CMD_LB_ZELDA_ID)],
    )
    act_export_z = make_action(
        ACT_EXPORT_ZELDA_ID,
        "[Multirank] - Zelda - Admin Export Points",
        grp_zelda,
        [
            sa_group("z:exp:grp", "Export Settings", 1, [
                sa_set_arg("z:exp:sys", "rankSystemName", "Zelda", 0),
                sa_set_arg("z:exp:path", "exportPath", r"plugins\sbot_multirank\data\backups", 1),
            ], "#B31DA2FF"),
            sa_exec_method("z:exp:exec", "exportPoints", 2),
        ],
    )
    act_import_z = make_action(
        ACT_IMPORT_ZELDA_ID,
        "[Multirank] - Zelda - Admin Import MixItUp",
        grp_zelda,
        [
            sa_group("z:imp:grp", "Import MixItUp Settings", 1, [
                sa_set_arg("z:imp:sys", "rankSystemName", "Zelda", 0),
                sa_set_arg("z:imp:path", "filePath", r"plugins\sbot_multirank\data\backups\Zelda_mixitup.txt", 1),
            ], "#B31DA2FF"),
            sa_exec_method("z:imp:exec", "importPointsMixItUp", 2),
        ],
    )
    act_rebuild_z = make_action(
        ACT_REBUILD_ZELDA_ID,
        "[Multirank] - Zelda - Admin Rebuild Leaderboard",
        grp_zelda,
        [
            sa_group("z:reb:grp", "Rebuild Settings (leave filePath empty to rebuild from Streamer.bot DB)", 1, [
                sa_set_arg("z:reb:sys", "rankSystemName", "Zelda", 0),
                sa_set_arg("z:reb:path", "filePath", "", 1),
            ], "#B31DA2FF"),
            sa_exec_method("z:reb:exec", "initLeaderboardFromFile", 2),
        ],
    )

    # Example 3: Multi-System Queries (!top10 & !rank — configured via GUI Tab 2 'Multi-Abfragen')
    grp_multi = "[sbot_multirank] Multirank - Examples (Multi-System)"
    cmd_multi_lb_id = gid("cmd:top10")
    cmd_multi_rank_id = gid("cmd:rank")

    act_multi_lb = make_action(
        gid("action:multi:lb"),
        "[Multirank] - Multi-System - Command Multi Leaderboard (Zelda + Giveaway)",
        grp_multi,
        [
            sa_group("multi:lb:grp", "Multi-Leaderboard Settings (configured via Settings GUI Tab 2)", 2, [
                sa_set_arg("multi:lb:preset", "multiPreset", "default", 0),
            ], "#B31DA2FF"),
            sa_exec_method("multi:lb:exec", "getMultiLeaderboard", 3),
        ],
        triggers=[trig_cmd("multi:lb:trig", cmd_multi_lb_id)],
    )
    act_multi_rank = make_action(
        gid("action:multi:rank"),
        "[Multirank] - Multi-System - Command Multi User Rank (Zelda + Giveaway)",
        grp_multi,
        [
            sa_group("multi:rank:grp", "Multi-Rank Settings (configured via Settings GUI Tab 2)", 2, [
                sa_set_arg("multi:rank:preset", "multiPreset", "default", 0),
            ], "#B31DA2FF"),
            sa_exec_method("multi:rank:exec", "GetMultiUserRank", 3),
        ],
        triggers=[trig_cmd("multi:rank:trig", cmd_multi_rank_id)],
    )

    # Admin Chat Command: 2-Step Rank System Reset (!resetRank <System> -> !resetRank confirm / cancel)
    cmd_reset_rank_id = gid("cmd:resetRank")
    act_reset_cmd = make_action(
        gid("action:admin:resetRankCmd"),
        "[Multirank] - Core - Command Reset System (!resetRank)",
        "[sbot_multirank] Multirank - Core",
        [
            sa_exec_method("resetcmd:exec", "RequestResetSystem", 2),
        ],
        triggers=[trig_cmd("resetcmd:trig", cmd_reset_rank_id)],
    )

    commands = [
        make_command(cmd_update_id, "[Multirank] Update Check", "!multirankUpdate", "[sbot_multirank] Multirank - Update", enabled=True),
        make_command(cmd_getupdate_id, "[Multirank] Get Update", "!multirankGetUpdate", "[sbot_multirank] Multirank - Update", enabled=True),
        make_command(cmd_reset_rank_id, "[Multirank] Reset Rank System (2-Step Confirm)", "!resetRank", "[sbot_multirank] Multirank - Commands", enabled=True),
        make_command(CMD_RANK_GIVEAWAY_ID, "[Multirank] Rank (Giveaway)", "!gs", "[sbot_multirank] Multirank - Commands", enabled=True),
        make_command(CMD_LB_GIVEAWAY_ID, "[Multirank] Leaderboard (Giveaway)", "!top10gs", "[sbot_multirank] Multirank - Commands", enabled=True),
        make_command(CMD_SET_GIVEAWAY_ID, "[Multirank] Set Points (Giveaway)", "!setGwPoints", "[sbot_multirank] Multirank - Commands", enabled=True),
        make_command(cmd_rank_zelda_id, "[Multirank] Rank (Zelda)", "!zrank", "[sbot_multirank] Multirank - Commands", enabled=True),
        make_command(CMD_LB_ZELDA_ID, "[Multirank] Leaderboard (Zelda)", "!top10z", "[sbot_multirank] Multirank - Commands", enabled=True),
        make_command(cmd_multi_lb_id, "[Multirank] Multi Leaderboard (Zelda + Giveaway)", "!top10", "[sbot_multirank] Multirank - Commands", enabled=True),
        make_command(cmd_multi_rank_id, "[Multirank] Multi User Rank (Zelda + Giveaway)", "!rank", "[sbot_multirank] Multirank - Commands", enabled=True),
    ]

    act_settings_gui = build_settings_gui_action()

    # Dedicated blocking queue prevents concurrent Execute C# Method calls from
    # colliding on the shared CPHInline args dictionary (e.g. parallel Startup Init / Timers).
    multirank_queue_id = gid("queue:multirank:core")
    multirank_queue = {
        "id": multirank_queue_id,
        "blocking": True,
        "name": "[Multirank] - Queue - Core",
    }

    queued_actions = [
        act_live,
        act_off,
        act_update_startup,
        act_update_manual,
        act_update_download,
        act_reset_cmd,
        act_init_gw,
        act_timer_gw,
        act_rank_gw,
        act_lb_gw,
        act_set_gw,
        act_reset_gw,
        act_export_gw,
        act_import_gw,
        act_rebuild_gw,
        act_init_z,
        act_timer_z,
        act_rank_z,
        act_lb_z,
        act_export_z,
        act_import_z,
        act_rebuild_z,
        act_multi_lb,
        act_multi_rank,
    ]
    for act in queued_actions:
        act["queue"] = multirank_queue_id

    full_export = {
        "meta": {
            "name": "sbot_multirank (Full Setup)",
            "author": "NEoShadow02",
            "version": VERSION,
            "description": "Multirank System for Streamer.bot with native WPF Dark-Mode Settings GUI, 8-language i18n, multiple independent rank systems, multi-system queries, leaderboards, backup/restore, and GitHub Dual-Channel 1-click updater.",
            "autoRunAction": None,
            "minimumVersion": None,
        },
        "data": {
            "actions": [
                core_action,
                act_settings_gui,
                act_live,
                act_off,
                act_update_startup,
                act_update_manual,
                act_update_download,
                act_reset_cmd,
                act_init_gw,
                act_timer_gw,
                act_rank_gw,
                act_lb_gw,
                act_set_gw,
                act_reset_gw,
                act_export_gw,
                act_import_gw,
                act_rebuild_gw,
                act_init_z,
                act_timer_z,
                act_rank_z,
                act_lb_z,
                act_export_z,
                act_import_z,
                act_rebuild_z,
                act_multi_lb,
                act_multi_rank,
            ],
            "queues": [multirank_queue],
            "commands": commands,
            "websocketServers": [],
            "websocketClients": [],
            "timers": [],
        },
        "version": 24,
        "exportedFrom": "1.0.7",
        "minimumVersion": "1.0.0-alpha.1",
    }

    update_export = {
        "meta": {
            "name": "sbot_multirank (Core Update)",
            "author": "NEoShadow02",
            "version": VERSION,
            "description": "Safe Core-Update for sbot_multirank: updates ONLY the central C# Core Engine without overwriting user settings, languages, or custom rank systems.",
            "autoRunAction": None,
            "minimumVersion": None,
        },
        "data": {
            "actions": [core_action],
            "queues": [],
            "commands": [],
            "websocketServers": [],
            "websocketClients": [],
            "timers": [],
        },
        "version": 24,
        "exportedFrom": "1.0.7",
        "minimumVersion": "1.0.0-alpha.1",
    }

    import_sb = encode_sb(full_export)
    update_sb = encode_sb(update_export)

    with open(IMPORT_SB_PATH, "w", encoding="ascii", newline="\n") as f:
        f.write(import_sb)
    with open(UPDATE_SB_PATH, "w", encoding="ascii", newline="\n") as f:
        f.write(update_sb)

    import_sha = hashlib.sha256(import_sb.encode("ascii")).hexdigest()
    update_sha = hashlib.sha256(update_sb.encode("ascii")).hexdigest()
    with open(SHA256SUMS_PATH, "w", encoding="ascii", newline="\n") as f:
        f.write(f"{import_sha}  import.sb\n")
        f.write(f"{update_sha}  update.sb\n")

    verify_exports(main_cs_bytes, import_sb, update_sb)
    print(f"OK: Updated SHA256SUMS (import.sb={import_sha[:12]}..., update.sb={update_sha[:12]}...)")


def verify_exports(main_cs_bytes: bytes, import_sb: str, update_sb: str):
    forbidden_patterns = [
        r"C:\\Users\\",
        r"D:\\",
        r"P:\\",
        r"\.\.\\\.\.\\Windows",
        r"eyJhbGci",
        r"ghp_",
        r"github_pat_",
        r"oauth:",
    ]

    def decode(sb: str) -> dict:
        assert sb.startswith("U0JBRR+LCAAAAAAA"), "Header mismatch"
        raw = base64.b64decode(sb)
        assert raw[:4] == b"SBAE"
        txt = gzip.decompress(raw[4:]).decode("utf-8")
        for pat in forbidden_patterns:
            assert not re.search(pat, txt), f"Forbidden pattern matched in export: {pat}"
        return json.loads(txt)

    imp = decode(import_sb)
    upd = decode(update_sb)

    for label, obj in [("import.sb", imp), ("update.sb", upd)]:
        assert obj["version"] == 24, f"{label}: version != 24"
        assert obj["exportedFrom"] == "1.0.7", f"{label}: exportedFrom mismatch"
        assert obj["minimumVersion"] == "1.0.0-alpha.1", f"{label}: minimumVersion mismatch"
        assert obj["meta"]["version"] == VERSION, f"{label}: meta.version mismatch"

    assert len(upd["data"]["actions"]) == 1, "update.sb must contain ONLY the Core Engine action"
    assert len(upd["data"]["commands"]) == 0, "update.sb must have 0 commands"
    assert len(upd["data"]["timers"]) == 0, "update.sb must have 0 timers"
    assert len(upd["data"]["queues"]) == 0, "update.sb must have 0 queues"

    imp_core = imp["data"]["actions"][0]
    upd_core = upd["data"]["actions"][0]
    assert imp_core["id"] == upd_core["id"] == CORE_ACTION_ID, "Core action GUID parity failed"
    assert imp_core["subActions"][0]["id"] == upd_core["subActions"][0]["id"] == CORE_CSHARP_SA_ID, "C# SubAction GUID parity failed"

    imp_cs = base64.b64decode(imp_core["subActions"][0]["byteCode"])
    upd_cs = base64.b64decode(upd_core["subActions"][0]["byteCode"])
    assert imp_cs == main_cs_bytes, "import.sb byteCode != main.cs"
    assert upd_cs == main_cs_bytes, "update.sb byteCode != main.cs"

    # Referential integrity in import.sb
    action_ids = {a["id"] for a in imp["data"]["actions"]}
    cmd_ids = {c["id"] for c in imp["data"]["commands"]}
    code_ids = set()

    def collect_code_ids(sub_actions):
        for sa in sub_actions:
            if sa.get("type") == 99999:
                code_ids.add(sa["id"])
            if "subActions" in sa:
                collect_code_ids(sa["subActions"])

    for a in imp["data"]["actions"]:
        collect_code_ids(a["subActions"])

    def check_refs(sub_actions):
        for sa in sub_actions:
            if sa.get("type") == 4:
                assert sa["actionId"] in action_ids, f"Missing RunAction target {sa['actionId']}"
            elif sa.get("type") == 99998:
                assert sa["executeCodeId"] in code_ids, f"Missing ExecuteCode target {sa['executeCodeId']}"
            if "subActions" in sa:
                check_refs(sa["subActions"])

    for a in imp["data"]["actions"]:
        for tr in a.get("triggers", []):
            if tr.get("type") == 401:
                assert tr["commandId"] in cmd_ids, f"Missing Command trigger target {tr['commandId']}"
        check_refs(a["subActions"])

    # Verify ScriptVersion in main.cs matches VERSION
    cs_text = main_cs_bytes.decode("utf-8")
    assert f'ScriptVersion = "{VERSION}"' in cs_text, "ScriptVersion in main.cs != VERSION"

    if os.path.exists(CATALOG_JSON_PATH):
        with open(CATALOG_JSON_PATH, "r", encoding="utf-8") as f:
            catalog = json.load(f)
        if catalog.get("version") != VERSION:
            catalog["version"] = VERSION
            with open(CATALOG_JSON_PATH, "w", encoding="utf-8", newline="\n") as f:
                f.write(json.dumps(catalog, indent=2, ensure_ascii=False) + "\n")
            print(f"OK: Synced plugin.catalog.json version -> {VERSION}")

    if os.path.exists(README_PATH):
        with open(README_PATH, "r", encoding="utf-8") as f:
            readme = f.read()
        marker_pat = re.compile(
            r"(<!--\s*IMPORT_SB_START\s*-->[\s\S]*?```[^\n]*\n)(.*?)(\n```[\s\S]*?<!--\s*IMPORT_SB_END\s*-->)",
            re.DOTALL,
        )
        if marker_pat.search(readme):
            updated = marker_pat.sub(lambda m: m.group(1) + import_sb + m.group(3), readme, count=1)
            if updated != readme:
                with open(README_PATH, "w", encoding="utf-8", newline="\n") as f:
                    f.write(updated)
                print(f"OK: Synced README.md inline import block (v{VERSION})")

    print(f"OK: Built & verified import.sb ({len(import_sb)} chars, {len(imp['data']['actions'])} actions, {len(imp['data']['commands'])} commands)")
    print(f"OK: Built & verified update.sb ({len(update_sb)} chars, 1 core action, GUID parity verified)")


if __name__ == "__main__":
    build_all()
