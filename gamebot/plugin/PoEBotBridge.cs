// PoE Bot Bridge - BepInEx 5 plugin for Pillars of Eternity (Unity 2019.4 Mono)
//
// Runs inside the game process, exposes a tiny file-based control channel
// (BepInEx/plugins/PoEBotBridge/bridge/command.txt -> result.json) and can:
//   - report live game state (screen/UI state, party, stored companions, stats)
//   - load the latest save ("Continue") and write new saves
//   - level characters up and set attributes / skills / abilities / talents
//     directly through the game's own APIs (no mouse clicking, no iroll20s,
//     achievements stay enabled)
//   - dump the class progression tables so ideal builds can be planned
//
// Compile with build.ps1 (C# 5 / .NET Framework csc.exe).

using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using BepInEx;
using HarmonyLib;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PoEBot
{
    [BepInPlugin("poebot.bridge", "PoE Bot Bridge", "1.0.0")]
    public class BridgePlugin : BaseUnityPlugin
    {
        private string _dir;
        private string _cmdFile;
        private string _resFile;
        private float _nextPoll;

        private static string _bridgeDir;
        private static Dictionary<string, int[]> _idealAttrs;
        private static DateTime _idealAttrsStamp = DateTime.MinValue;

        private void Awake()
        {
            _dir = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "bridge");
            _bridgeDir = _dir;
            Directory.CreateDirectory(_dir);
            _cmdFile = Path.Combine(_dir, "command.txt");
            _resFile = Path.Combine(_dir, "result.json");
            Logger.LogInfo("PoE Bot Bridge ready: " + _dir);
            try { File.WriteAllText(Path.Combine(_dir, "ready.txt"), DateTime.Now.ToString("o")); } catch { }

            // Companion attributes are reset from the prefab by CharacterStats.Restored()
            // on every load. A postfix re-applies the ideal attributes from attributes.txt.
            try
            {
                Harmony harmony = new Harmony("poebot.bridge");
                harmony.PatchAll(Assembly.GetExecutingAssembly());
                Logger.LogInfo("Harmony patch applied (CharacterStats.Restored postfix).");
            }
            catch (Exception ex)
            {
                Logger.LogError("Harmony patch failed: " + ex);
            }
        }

        // Called by the Harmony postfix after CharacterStats.Restored().
        public static void ApplyIdealAttributes(CharacterStats st)
        {
            if (st == null) return;
            try
            {
                LoadIdealAttributes();
                if (_idealAttrs == null || _idealAttrs.Count == 0) return;
                string name = SafeName(st);
                int[] v;
                if (!_idealAttrs.TryGetValue(name, out v)) return;
                st.BaseMight = v[0];
                st.BaseConstitution = v[1];
                st.BaseDexterity = v[2];
                st.BasePerception = v[3];
                st.BaseResolve = v[4];
                st.BaseIntellect = v[5];
            }
            catch { }
        }

        private static void LoadIdealAttributes()
        {
            if (string.IsNullOrEmpty(_bridgeDir)) return;
            string path = Path.Combine(_bridgeDir, "attributes.txt");
            if (!File.Exists(path)) { _idealAttrs = null; return; }
            DateTime stamp = File.GetLastWriteTimeUtc(path);
            if (_idealAttrs != null && stamp == _idealAttrsStamp) return;
            Dictionary<string, int[]> map = new Dictionary<string, int[]>(StringComparer.OrdinalIgnoreCase);
            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            for (int i = 0; i < lines.Length; i++)
            {
                string line = (lines[i] ?? "").Trim();
                if (line.Length == 0 || line.StartsWith("#")) continue;
                string[] p = line.Split('|');
                if (p.Length < 7) continue;
                try
                {
                    int[] v = new int[6];
                    for (int k = 0; k < 6; k++) v[k] = int.Parse(p[k + 1].Trim(), CultureInfo.InvariantCulture);
                    map[p[0].Trim()] = v;
                }
                catch { }
            }
            _idealAttrs = map;
            _idealAttrsStamp = stamp;
        }

        private void Update()
        {
            if (Time.unscaledTime < _nextPoll) return;
            _nextPoll = Time.unscaledTime + 0.15f;
            if (!File.Exists(_cmdFile)) return;
            string cmd = "";
            try { cmd = File.ReadAllText(_cmdFile, Encoding.UTF8).Trim(); } catch { return; }
            try { File.Delete(_cmdFile); } catch { }
            if (cmd.Length == 0) return;

            string result;
            try { result = Execute(cmd); }
            catch (Exception ex)
            {
                result = "{\"ok\":false,\"error\":" + Json.Str(ex.ToString()) + "}";
            }
            try
            {
                string tmp = _resFile + ".tmp";
                File.WriteAllText(tmp, result, new UTF8Encoding(false));
                if (File.Exists(_resFile)) File.Delete(_resFile);
                File.Move(tmp, _resFile);
            }
            catch (Exception ex)
            {
                Logger.LogError("write result: " + ex);
            }
        }

        // ------------------------------------------------------------------ commands

        private string Execute(string command)
        {
            string[] a = SplitArgs(command);
            if (a.Length == 0) throw new Exception("empty command");
            string op = a[0].ToLowerInvariant();

            switch (op)
            {
                case "ping":
                    return "{\"ok\":true,\"pong\":true,\"scene\":" + Json.Str(CurrentScene()) + "}";

                case "state":
                    return BuildState();

                case "dump_progression":
                    return DumpProgression();

                case "load_last":
                {
                    bool menu = UIMainMenuManager.Instance != null && UIMainMenuManager.Instance.MenuActive;
                    if (!menu && GameState.s_playerCharacter != null)
                        return "{\"ok\":true,\"alreadyInGame\":true}";
                    GameResources.LoadLastGame(true);
                    return "{\"ok\":true,\"loading\":true}";
                }

                case "save_new":
                {
                    string user = a.Length > 1 ? a[1] : "PoE Bot Save";
                    string fn = SaveGameInfo.GetSaveFileName();
                    bool ok = GameResources.SaveGame(fn, user);
                    return "{\"ok\":" + Json.Bool(ok) + ",\"fileName\":" + Json.Str(fn) + ",\"userSaveName\":" + Json.Str(user) + "}";
                }

                case "save_as":
                {
                    if (a.Length < 2) throw new Exception("usage: save_as <fileName> [userSaveName]");
                    string fn = a[1];
                    string user = a.Length > 2 ? a[2] : "PoE Bot Save";
                    bool ok = GameResources.SaveGame(fn, user);
                    return "{\"ok\":" + Json.Bool(ok) + ",\"fileName\":" + Json.Str(fn) + ",\"userSaveName\":" + Json.Str(user) + "}";
                }

                case "load_save":
                {
                    if (a.Length < 2) throw new Exception("usage: load_save <fileName>");
                    string fn = a[1];
                    if (!GameResources.SaveGameExists(fn)) throw new Exception("save not found: " + fn);
                    bool ok = GameResources.LoadGame(fn);
                    return "{\"ok\":" + Json.Bool(ok) + ",\"fileName\":" + Json.Str(fn) + "}";
                }

                case "levelup_to":
                {
                    if (a.Length < 3) throw new Exception("usage: levelup_to <character> <level>");
                    string target = a[1];
                    int level = int.Parse(a[2], CultureInfo.InvariantCulture);
                    return WithCharacter(target, delegate(CharacterStats st)
                    {
                        int before = st.Level;
                        st.LevelUpToLevel(level);
                        LevelAnimalCompanion(st);
                        Heal(st);
                        return "{\"ok\":true,\"character\":" + Json.Str(st.Name()) + ",\"levelBefore\":" + before + ",\"levelAfter\":" + st.Level + "}";
                    });
                }

                case "add_ability":
                case "add_talent":
                {
                    if (a.Length < 3) throw new Exception("usage: " + op + " <character> <prefab>");
                    string target = a[1];
                    string prefab = a[2];
                    return WithCharacter(target, delegate(CharacterStats st)
                    {
                        AbilityProgressionTable.AddAbilityToCharacter(prefab, st, false);
                        return "{\"ok\":true,\"character\":" + Json.Str(st.Name()) + ",\"added\":" + Json.Str(prefab) + "}";
                    });
                }

                case "set_attr":
                {
                    if (a.Length < 4) throw new Exception("usage: set_attr <character> <might|constitution|dexterity|perception|resolve|intellect> <value>");
                    string target = a[1];
                    string attr = a[2].ToLowerInvariant();
                    int val = int.Parse(a[3], CultureInfo.InvariantCulture);
                    return WithCharacter(target, delegate(CharacterStats st)
                    {
                        switch (attr)
                        {
                            case "might": st.BaseMight = val; break;
                            case "constitution": st.BaseConstitution = val; break;
                            case "dexterity": st.BaseDexterity = val; break;
                            case "perception": st.BasePerception = val; break;
                            case "resolve": st.BaseResolve = val; break;
                            case "intellect": st.BaseIntellect = val; break;
                            default: throw new Exception("unknown attribute: " + attr);
                        }
                        return "{\"ok\":true,\"character\":" + Json.Str(st.Name()) + ",\"attribute\":" + Json.Str(attr) + ",\"value\":" + val + "}";
                    });
                }

                case "set_skill":
                {
                    if (a.Length < 4) throw new Exception("usage: set_skill <character> <stealth|athletics|lore|mechanics|survival> <value>");
                    string target = a[1];
                    string skill = a[2].ToLowerInvariant();
                    int val = int.Parse(a[3], CultureInfo.InvariantCulture);
                    return WithCharacter(target, delegate(CharacterStats st)
                    {
                        switch (skill)
                        {
                            case "stealth": st.StealthSkill = val; break;
                            case "athletics": st.AthleticsSkill = val; break;
                            case "lore": st.LoreSkill = val; break;
                            case "mechanics": st.MechanicsSkill = val; break;
                            case "survival": st.SurvivalSkill = val; break;
                            default: throw new Exception("unknown skill: " + skill);
                        }
                        return "{\"ok\":true,\"character\":" + Json.Str(st.Name()) + ",\"skill\":" + Json.Str(skill) + ",\"value\":" + val + "}";
                    });
                }

                case "set_remaining_skill_points":
                {
                    if (a.Length < 3) throw new Exception("usage: set_remaining_skill_points <character> <value>");
                    string target = a[1];
                    int val = int.Parse(a[2], CultureInfo.InvariantCulture);
                    return WithCharacter(target, delegate(CharacterStats st)
                    {
                        st.RemainingSkillPoints = val;
                        return "{\"ok\":true,\"character\":" + Json.Str(st.Name()) + ",\"remainingSkillPoints\":" + val + "}";
                    });
                }

                case "set_level":
                {
                    if (a.Length < 3) throw new Exception("usage: set_level <character> <level>");
                    string target = a[1];
                    int val = int.Parse(a[2], CultureInfo.InvariantCulture);
                    return WithCharacter(target, delegate(CharacterStats st)
                    {
                        st.Level = val;
                        return "{\"ok\":true,\"character\":" + Json.Str(st.Name()) + ",\"level\":" + st.Level + "}";
                    });
                }

                case "set_xp":
                {
                    if (a.Length < 3) throw new Exception("usage: set_xp <character> <xp>");
                    string target = a[1];
                    int val = int.Parse(a[2], CultureInfo.InvariantCulture);
                    return WithCharacter(target, delegate(CharacterStats st)
                    {
                        st.Experience = val;
                        return "{\"ok\":true,\"character\":" + Json.Str(st.Name()) + ",\"experience\":" + st.Experience + "}";
                    });
                }

                case "heal":
                {
                    if (a.Length < 2) throw new Exception("usage: heal <character>");
                    return WithCharacter(a[1], delegate(CharacterStats st)
                    {
                        Heal(st);
                        return "{\"ok\":true,\"character\":" + Json.Str(st.Name()) + "}";
                    });
                }

                case "heal_party":
                case "revive_party":
                {
                    int healed = 0, revived = 0;
                    StringBuilder names = new StringBuilder();
                    if (PartyMemberAI.PartyMembers != null)
                    {
                        for (int i = 0; i < PartyMemberAI.PartyMembers.Length; i++)
                        {
                            PartyMemberAI pm = PartyMemberAI.PartyMembers[i];
                            if (pm == null) continue;
                            Health h = pm.GetComponent<Health>();
                            if (h == null) continue;
                            if (h.CurrentStamina <= 0 || h.Unconscious)
                            {
                                try { h.OnRevive(); revived++; } catch { }
                            }
                            try { h.CurrentHealth = h.MaxHealth; h.CurrentStamina = h.MaxStamina; healed++; } catch { }
                            if (names.Length > 0) names.Append(",");
                            names.Append(Json.Str(SafeName(pm.GetComponent<CharacterStats>())));
                        }
                    }
                    return "{\"ok\":true,\"healed\":" + healed + ",\"revived\":" + revived + ",\"party\":[" + names.ToString() + "]}";
                }

                case "kill_hostiles":
                {
                    List<Faction> list = new List<Faction>();
                    GameState.GetAllActiveCombatants(list);
                    int killed = 0;
                    for (int i = 0; i < list.Count; i++)
                    {
                        Faction f = list[i];
                        if (f == null) continue;
                        PartyMemberAI pm = f.GetComponent<PartyMemberAI>();
                        if (pm != null && pm.AssignedSlot >= 0) continue;
                        Health h = f.GetComponent<Health>();
                        if (h == null || h.Dead) continue;
                        try { h.ApplyDamageDirectly(99999f, false); killed++; } catch { }
                    }
                    return "{\"ok\":true,\"killed\":" + killed + "}";
                }

                case "sync_grimoire":
                {
                    if (a.Length < 2) throw new Exception("usage: sync_grimoire <character>");
                    return WithCharacter(a[1], delegate(CharacterStats st)
                    {
                        int n = SyncGrimoire(st);
                        return "{\"ok\":true,\"character\":" + Json.Str(st.Name()) + ",\"spellsAdded\":" + n + "}";
                    });
                }

                case "restore_stored":
                {
                    // debug helper: restore a stored companion into the active party
                    if (a.Length < 2) throw new Exception("usage: restore_stored <character>");
                    StoredCharacterInfo s = FindStored(a[1]);
                    if (s == null) throw new Exception("stored companion not found: " + a[1]);
                    GameObject go = GameState.Stronghold.RestoreCompanion(s.GUID);
                    return "{\"ok\":" + Json.Bool(go != null) + ",\"object\":" + Json.Str(go != null ? go.name : "") + "}";
                }

                case "inspect":
                {
                    if (a.Length < 2) throw new Exception("usage: inspect <character>");
                    return WithCharacter(a[1], delegate(CharacterStats st)
                    {
                        PartyMemberAI pm = st.GetComponent<PartyMemberAI>();
                        return CharJson(st, pm);
                    });
                }

                case "add_to_party":
                {
                    if (a.Length < 2) throw new Exception("usage: add_to_party <character>");
                    GameObject go = FindLiveCharacterObject(a[1]);
                    if (go == null) throw new Exception("live character not found: " + a[1]);
                    PartyMemberAI pm = go.GetComponent<PartyMemberAI>();
                    if (pm != null)
                    {
                        for (int i = 0; i < PartyMemberAI.PartyMembers.Length; i++)
                        {
                            if (PartyMemberAI.PartyMembers[i] == pm)
                                return "{\"ok\":true,\"alreadyInParty\":true,\"slot\":" + pm.AssignedSlot + "}";
                        }
                        pm.AssignedSlot = -1;
                        pm.Secondary = false;
                    }
                    PartyMemberAI added = PartyMemberAI.AddToActiveParty(go, true);
                    int slot = -1;
                    pm = go.GetComponent<PartyMemberAI>();
                    if (pm != null) slot = pm.AssignedSlot;
                    return "{\"ok\":true,\"added\":" + Json.Bool(added != null) + ",\"slot\":" + slot + "}";
                }

                case "swap_slot":
                {
                    if (a.Length < 3) throw new Exception("usage: swap_slot <character> <slot>");
                    GameObject go = FindLiveCharacterObject(a[1]);
                    if (go == null) throw new Exception("live character not found: " + a[1]);
                    PartyMemberAI pm = go.GetComponent<PartyMemberAI>();
                    if (pm == null) throw new Exception("character has no PartyMemberAI: " + a[1]);
                    int slot = int.Parse(a[2], CultureInfo.InvariantCulture);
                    pm.SwapWith(slot);
                    return "{\"ok\":true,\"character\":" + Json.Str(SafeName(go.GetComponent<CharacterStats>())) + ",\"slot\":" + pm.AssignedSlot + "}";
                }

                case "store_companion":
                {
                    if (a.Length < 2) throw new Exception("usage: store_companion <character>");
                    GameObject go = FindLiveCharacterObject(a[1]);
                    if (go == null) throw new Exception("live character not found: " + a[1]);
                    StoredCharacterInfo info = GameState.Stronghold.StoreCompanion(go);
                    return "{\"ok\":" + Json.Bool(info != null) + ",\"stored\":" + Json.Str(info != null ? info.DisplayName : "") + "}";
                }

                case "restore_companion":
                {
                    if (a.Length < 2) throw new Exception("usage: restore_companion <character>");
                    StoredCharacterInfo s = FindStored(a[1]);
                    if (s == null) throw new Exception("stored companion not found: " + a[1]);
                    GameObject go = GameState.Stronghold.RestoreCompanion(s.GUID);
                    return "{\"ok\":" + Json.Bool(go != null) + ",\"restored\":" + Json.Str(go != null ? SafeName(go.GetComponent<CharacterStats>()) : "") + "}";
                }

                case "set_party":
                {
                    // usage: set_party Kusanagi, Aloth, Durance, Grieving Mother, Sagani, Pallegina
                    int sp = command.IndexOf(' ');
                    if (sp < 0) throw new Exception("usage: set_party <name>,<name>,...");
                    string rest = command.Substring(sp + 1).Trim();
                    string[] raw = rest.Split(',');
                    List<string> desired = new List<string>();
                    for (int i = 0; i < raw.Length; i++)
                    {
                        string nm = raw[i].Trim().Trim('"');
                        if (nm.Length > 0) desired.Add(nm);
                    }
                    if (desired.Count == 0) throw new Exception("set_party: no names");
                    return SetParty(desired);
                }

                case "apply_build":
                {
                    if (a.Length < 2) throw new Exception("usage: apply_build <character> [planFile]");
                    string target = a[1];
                    string planPath = a.Length > 2 ? a[2] : Path.Combine(_dir, "plan-" + SanitizeFileName(target) + ".txt");
                    if (!Path.IsPathRooted(planPath)) planPath = Path.Combine(_dir, planPath);
                    if (!File.Exists(planPath)) throw new Exception("plan file not found: " + planPath);
                    string[] lines = File.ReadAllLines(planPath, Encoding.UTF8);
                    return WithCharacter(target, delegate(CharacterStats st)
                    {
                        return ApplyPlan(st, lines);
                    });
                }

                case "difficulty":
                {
                    if (GameState.Instance == null) throw new Exception("not in game");
                    if (a.Length < 2)
                    {
                        string cur = GameState.Instance.Difficulty.ToString();
                        return "{\"ok\":true,\"difficulty\":" + Json.Str(cur) + "}";
                    }
                    string ds = a[1].ToLowerInvariant();
                    GameDifficulty d;
                    switch (ds)
                    {
                        case "easy": d = GameDifficulty.Easy; break;
                        case "normal": d = GameDifficulty.Normal; break;
                        case "hard": d = GameDifficulty.Hard; break;
                        case "potd":
                        case "pathofthedamned": d = GameDifficulty.PathOfTheDamned; break;
                        case "storytime": d = GameDifficulty.StoryTime; break;
                        default: throw new Exception("difficulty must be easy|normal|hard|potd|storytime");
                    }
                    GameState.Instance.Difficulty = d;
                    try { GameState.Option.SaveToPrefs(); } catch { }
                    return "{\"ok\":true,\"difficulty\":" + Json.Str(GameState.Instance.Difficulty.ToString()) + "}";
                }

                case "globals":
                {
                    string filter = a.Length > 1 ? a[1] : "";
                    StringBuilder sb = new StringBuilder();
                    sb.Append("{\"ok\":true,\"globals\":{");
                    bool first = true;
                    Hashtable data = null;
                    if (GlobalVariables.Instance != null)
                    {
                        FieldInfo df = typeof(GlobalVariables).GetField("m_data", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                        if (df != null) data = df.GetValue(GlobalVariables.Instance) as Hashtable;
                    }
                    if (data != null)
                    {
                        ArrayList keys = new ArrayList();
                        foreach (object k in data.Keys) keys.Add(k);
                        keys.Sort();
                        for (int i = 0; i < keys.Count; i++)
                        {
                            string name = Convert.ToString(keys[i], CultureInfo.InvariantCulture);
                            if (filter.Length > 0 && name.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0) continue;
                            object val = data[keys[i]];
                            if (!first) sb.Append(",");
                            first = false;
                            sb.Append(Json.Str(name)).Append(":").Append(Json.Str(Convert.ToString(val, CultureInfo.InvariantCulture)));
                        }
                    }
                    sb.Append("}}");
                    return sb.ToString();
                }

                case "quests":
                {
                    string filter = a.Length > 1 ? a[1] : "";
                    StringBuilder sb = new StringBuilder();
                    sb.Append("{\"ok\":true,\"quests\":[");
                    bool first = true;
                    QuestManager qm = QuestManager.Instance;
                    IDictionary loaded = null;
                    if (qm != null)
                    {
                        PropertyInfo lp = typeof(QuestManager).GetProperty("LoadedQuests", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                        if (lp != null) loaded = lp.GetValue(qm, null) as IDictionary;
                    }
                    if (loaded != null)
                    {
                        foreach (DictionaryEntry kv in loaded)
                        {
                            Quest q = kv.Value as Quest;
                            if (q == null) continue;
                            string title = "";
                            try { title = q.GetQuestTitle() ?? ""; } catch { }
                            string path = Convert.ToString(kv.Key, CultureInfo.InvariantCulture) ?? "";
                            if (filter.Length > 0 &&
                                path.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0 &&
                                title.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0) continue;
                            if (!first) sb.Append(",");
                            first = false;
                            bool active = false, complete = false, failed = false;
                            try { active = q.IsActive(); } catch { }
                            try { complete = q.IsComplete(); } catch { }
                            try { failed = qm.IsQuestFailed(path); } catch { }
                            sb.Append("{\"path\":").Append(Json.Str(path));
                            sb.Append(",\"title\":").Append(Json.Str(title));
                            sb.Append(",\"active\":").Append(Json.Bool(active));
                            sb.Append(",\"complete\":").Append(Json.Bool(complete));
                            sb.Append(",\"failed\":").Append(Json.Bool(failed));
                            sb.Append(",\"states\":[");
                            bool firstState = true;
                            if (q.ActiveStates != null)
                            {
                                for (int si = 0; si < q.ActiveStates.Count; si++)
                                {
                                    if (!firstState) sb.Append(",");
                                    firstState = false;
                                    sb.Append(q.ActiveStates[si].ToString(CultureInfo.InvariantCulture));
                                }
                            }
                            sb.Append("]");
                            int endId = -1;
                            try { endId = qm.GetEndStateID(path); } catch { }
                            sb.Append(",\"endStateId\":").Append(endId.ToString(CultureInfo.InvariantCulture));
                            string desc = "";
                            try { desc = q.GetQuestDescription() ?? ""; } catch { }
                            sb.Append(",\"description\":").Append(Json.Str(desc));
                            sb.Append("}");
                        }
                    }
                    sb.Append("]}");
                    return sb.ToString();
                }

                case "maps":
                {
                    string filter = a.Length > 1 ? a[1] : "";
                    StringBuilder sb = new StringBuilder();
                    sb.Append("{\"ok\":true,\"maps\":[");
                    bool first = true;
                    if (WorldMap.Maps != null)
                    {
                        foreach (MapData m in WorldMap.Maps)
                        {
                            if (m == null) continue;
                            string scene = m.SceneName ?? "";
                            string path = m.Path ?? "";
                            string tag = m.MapTag ?? "";
                            string disp = "";
                            try { disp = m.DisplayName.GetText() ?? ""; } catch { }
                            if (filter.Length > 0 &&
                                scene.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0 &&
                                path.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0 &&
                                tag.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0 &&
                                disp.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0) continue;
                            if (!first) sb.Append(",");
                            first = false;
                            sb.Append("{\"scene\":").Append(Json.Str(scene));
                            sb.Append(",\"path\":").Append(Json.Str(path));
                            sb.Append(",\"tag\":").Append(Json.Str(tag));
                            sb.Append(",\"name\":").Append(Json.Str(disp));
                            sb.Append(",\"visited\":").Append(Json.Bool(m.HasBeenVisited));
                            string vis = "";
                            try { vis = m.Visibility.ToString(); } catch { }
                            sb.Append(",\"visibility\":").Append(Json.Str(vis));
                            sb.Append("}");
                        }
                    }
                    sb.Append("]}");
                    return sb.ToString();
                }

                case "travel":
                {
                    if (a.Length < 2) throw new Exception("usage: travel <sceneName|path|displayName>");
                    if (GameState.Instance == null) throw new Exception("not in game");
                    if (GameState.InCombat) throw new Exception("cannot travel while in combat");
                    MapData map = FindMap(a[1]);
                    if (map == null) throw new Exception("map not found: " + a[1]);
                    string targetScene = map.SceneName ?? "";
                    string targetName = "";
                    try { targetName = map.DisplayName.GetText() ?? ""; } catch { }
                    if (GameState.Instance.CurrentMap == map)
                        return "{\"ok\":true,\"alreadyThere\":true,\"scene\":" + Json.Str(targetScene) + ",\"area\":" + Json.Str(targetName) + "}";
                    GameState.ChangeLevel(map);
                    return "{\"ok\":true,\"traveling\":true,\"scene\":" + Json.Str(targetScene) + ",\"area\":" + Json.Str(targetName) + "}";
                }

                case "components":
                {
                    if (a.Length < 2) throw new Exception("usage: components <character>");
                    string target = a[1];
                    StringBuilder sb = new StringBuilder();
                    sb.Append("{\"ok\":true,\"components\":[");
                    bool first = true;
                    UnityEngine.Object[] all = Resources.FindObjectsOfTypeAll(typeof(CharacterStats));
                    for (int i = 0; i < all.Length; i++)
                    {
                        CharacterStats st = all[i] as CharacterStats;
                        if (st == null || !st.gameObject.scene.IsValid()) continue;
                        if (PE_Paperdoll.IsObjectPaperdoll(st.gameObject)) continue;
                        string name = SafeName(st);
                        if (name.IndexOf(target, StringComparison.OrdinalIgnoreCase) < 0 &&
                            st.gameObject.name.IndexOf(target, StringComparison.OrdinalIgnoreCase) < 0) continue;
                        Component[] comps = st.gameObject.GetComponentsInChildren<Component>(true);
                        for (int ci = 0; ci < comps.Length; ci++)
                        {
                            Component c = comps[ci];
                            if (c == null) continue;
                            if (!first) sb.Append(",");
                            first = false;
                            sb.Append("{\"object\":").Append(Json.Str(st.gameObject.name));
                            sb.Append(",\"owner\":").Append(Json.Str(name));
                            sb.Append(",\"component\":").Append(Json.Str(c.GetType().FullName));
                            sb.Append(",\"child\":").Append(Json.Bool(c.gameObject != st.gameObject));
                            sb.Append(",\"enabled\":").Append(Json.Bool(c.gameObject.activeInHierarchy));
                            sb.Append("}");
                        }
                    }
                    sb.Append("]}");
                    return sb.ToString();
                }

                case "use":
                {
                    if (a.Length < 2) throw new Exception("usage: use <character>");
                    string target = a[1];
                    CharacterStats found = null;
                    UnityEngine.Object[] all = Resources.FindObjectsOfTypeAll(typeof(CharacterStats));
                    for (int i = 0; i < all.Length; i++)
                    {
                        CharacterStats st = all[i] as CharacterStats;
                        if (st == null || !st.gameObject.scene.IsValid()) continue;
                        if (PE_Paperdoll.IsObjectPaperdoll(st.gameObject)) continue;
                        if (string.Equals(SafeName(st), target, StringComparison.OrdinalIgnoreCase) ||
                            st.gameObject.name.IndexOf(target, StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            if (st.gameObject.activeInHierarchy) { found = st; break; }
                            if (found == null) found = st;
                        }
                    }
                    if (found == null) throw new Exception("character not found: " + target);
                    GameObject user = GameState.s_playerCharacter.gameObject;
                    bool ok = false;
                    string via = "";
                    Usable usable = found.GetComponentInChildren<Usable>(true);
                    if (usable != null)
                    {
                        ok = usable.Use(user);
                        via = "Usable";
                    }
                    else
                    {
                        NPCDialogue npc = found.GetComponentInChildren<NPCDialogue>(true);
                        if (npc == null) throw new Exception("no Usable/NPCDialogue component on " + SafeName(found));
                        ok = npc.Use(user);
                        via = "NPCDialogue";
                    }
                    return "{\"ok\":" + Json.Bool(ok) + ",\"via\":" + Json.Str(via) + ",\"character\":" + Json.Str(SafeName(found)) + ",\"active\":" + Json.Bool(found.gameObject.activeInHierarchy) + "}";
                }

                case "talk":
                {
                    if (a.Length < 2) throw new Exception("usage: talk <character>");
                    string target = a[1];
                    CharacterStats found = null;
                    UnityEngine.Object[] all = Resources.FindObjectsOfTypeAll(typeof(CharacterStats));
                    for (int i = 0; i < all.Length; i++)
                    {
                        CharacterStats st = all[i] as CharacterStats;
                        if (st == null || !st.gameObject.scene.IsValid()) continue;
                        if (PE_Paperdoll.IsObjectPaperdoll(st.gameObject)) continue;
                        if (st.gameObject.activeInHierarchy &&
                            (string.Equals(SafeName(st), target, StringComparison.OrdinalIgnoreCase) ||
                             st.gameObject.name.IndexOf(target, StringComparison.OrdinalIgnoreCase) >= 0))
                        { found = st; break; }
                    }
                    if (found == null) throw new Exception("active character not found: " + target);
                    NPCDialogue npc = found.GetComponentInChildren<NPCDialogue>(true);
                    if (npc == null) throw new Exception("no NPCDialogue component on " + SafeName(found));
                    GameObject user = GameState.s_playerCharacter.gameObject;
                    bool ok = npc.Use(user);
                    if (!ok)
                    {
                        MethodInfo mi = typeof(NPCDialogue).GetMethod("StartConversation", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                        if (mi != null) { mi.Invoke(npc, new object[] { user }); ok = true; }
                    }
                    return "{\"ok\":" + Json.Bool(ok) + ",\"character\":" + Json.Str(SafeName(found)) + "}";
                }

                case "teleport_party":
                {
                    if (GameState.s_playerCharacter == null) throw new Exception("not in game");
                    if (a.Length < 2) throw new Exception("usage: teleport_party <x,z>");
                    string[] parts = a[1].Split(',');
                    if (parts.Length < 2) throw new Exception("usage: teleport_party <x,z>");
                    float px = float.Parse(parts[0], CultureInfo.InvariantCulture);
                    float pz = float.Parse(parts[1], CultureInfo.InvariantCulture);
                    Vector3 dest = new Vector3(px, GameState.s_playerCharacter.transform.position.y, pz);
                    try
                    {
                        GameState.s_playerCharacter.transform.position = dest;
                        Mover pmv = GameState.s_playerCharacter.GetComponent<Mover>();
                        if (pmv != null) pmv.MoveToGround();
                    }
                    catch { }
                    int moved = 0;
                    Vector3 p = GameState.s_playerCharacter.transform.position;
                    if (PartyMemberAI.PartyMembers != null)
                    {
                        for (int i = 0; i < PartyMemberAI.PartyMembers.Length; i++)
                        {
                            PartyMemberAI pm = PartyMemberAI.PartyMembers[i];
                            if (pm == null) continue;
                            if (pm.gameObject == GameState.s_playerCharacter.gameObject) continue;
                            CharacterStats st = pm.GetComponent<CharacterStats>();
                            if (st == null) continue;
                            float ang = (float)i * 0.9f;
                            Vector3 d = p + new Vector3((float)Math.Cos(ang) * 2.0f, 0f, (float)Math.Sin(ang) * 2.0f);
                            try
                            {
                                pm.transform.position = d;
                                Mover m = pm.GetComponent<Mover>();
                                if (m != null) m.MoveToGround();
                                moved++;
                            }
                            catch { }
                        }
                    }
                    return "{\"ok\":true,\"moved\":" + moved + ",\"x\":" + Json.Num(p.x) + ",\"z\":" + Json.Num(p.z) + "}";
                }

                case "gather_party":
                {
                    if (GameState.s_playerCharacter == null) throw new Exception("not in game");
                    Vector3 p = GameState.s_playerCharacter.transform.position;
                    float radius = a.Length > 1 ? float.Parse(a[1], CultureInfo.InvariantCulture) : 2.0f;
                    int moved = 0;
                    if (PartyMemberAI.PartyMembers != null)
                    {
                        for (int i = 0; i < PartyMemberAI.PartyMembers.Length; i++)
                        {
                            PartyMemberAI pm = PartyMemberAI.PartyMembers[i];
                            if (pm == null) continue;
                            if (pm.gameObject == GameState.s_playerCharacter.gameObject) continue;
                            CharacterStats st = pm.GetComponent<CharacterStats>();
                            if (st == null) continue;
                            float ang = (float)i * 0.9f;
                            Vector3 dest = p + new Vector3((float)Math.Cos(ang) * radius, 0f, (float)Math.Sin(ang) * radius);
                            try
                            {
                                pm.transform.position = dest;
                                Mover m = pm.GetComponent<Mover>();
                                if (m != null) m.MoveToGround();
                                moved++;
                            }
                            catch { }
                        }
                    }
                    return "{\"ok\":true,\"moved\":" + moved + ",\"x\":" + Json.Num(p.x) + ",\"z\":" + Json.Num(p.z) + "}";
                }

                case "walkto":
                {
                    if (a.Length < 2) throw new Exception("usage: walkto <character|x,z>");
                    if (GameState.s_playerCharacter == null) throw new Exception("not in game");
                    Vector3 dest = Vector3.zero;
                    string targetName = a[1];
                    CharacterStats found = null;
                    UnityEngine.Object[] all = Resources.FindObjectsOfTypeAll(typeof(CharacterStats));
                    for (int i = 0; i < all.Length; i++)
                    {
                        CharacterStats st = all[i] as CharacterStats;
                        if (st == null || !st.gameObject.scene.IsValid()) continue;
                        if (PE_Paperdoll.IsObjectPaperdoll(st.gameObject)) continue;
                        if (st.gameObject.activeInHierarchy &&
                            (string.Equals(SafeName(st), targetName, StringComparison.OrdinalIgnoreCase) ||
                             st.gameObject.name.IndexOf(targetName, StringComparison.OrdinalIgnoreCase) >= 0))
                        { found = st; break; }
                    }
                    if (found != null) { dest = found.transform.position; targetName = SafeName(found); }
                    else
                    {
                        string[] parts = a[1].Split(',');
                        if (parts.Length < 2) throw new Exception("character not found: " + a[1]);
                        dest = new Vector3(float.Parse(parts[0], CultureInfo.InvariantCulture), GameState.s_playerCharacter.transform.position.y, float.Parse(parts[1], CultureInfo.InvariantCulture));
                    }
                    Mover mover = GameState.s_playerCharacter.GetComponent<Mover>();
                    if (mover == null) throw new Exception("player has no Mover");
                    bool ok = mover.PathToDestination(dest, 1000f, 1.5f);
                    if (!ok) { mover.PathToDestination(dest); ok = true; }
                    return "{\"ok\":" + Json.Bool(ok) + ",\"target\":" + Json.Str(targetName) + ",\"x\":" + Json.Num(dest.x) + ",\"z\":" + Json.Num(dest.z) + "}";
                }

                case "worldtoscreen":
                {
                    if (a.Length < 2) throw new Exception("usage: worldtoscreen <x,z>");
                    string[] parts = a[1].Split(',');
                    if (parts.Length < 2) throw new Exception("usage: worldtoscreen <x,z>");
                    float wx = float.Parse(parts[0], CultureInfo.InvariantCulture);
                    float wz = float.Parse(parts[1], CultureInfo.InvariantCulture);
                    float wy = GameState.s_playerCharacter != null ? GameState.s_playerCharacter.transform.position.y : 0f;
                    Camera cam = Camera.main;
                    if (cam == null)
                    {
                        Camera[] cams = Camera.allCameras;
                        if (cams != null && cams.Length > 0) cam = cams[0];
                    }
                    if (cam == null) throw new Exception("no camera");
                    Vector3 sp = cam.WorldToScreenPoint(new Vector3(wx, wy, wz));
                    return "{\"ok\":true,\"x\":" + Json.Num(sp.x) + ",\"y\":" + Json.Num(sp.y) + ",\"screenX\":" + Json.Num(sp.x) + ",\"screenY\":" + Json.Num((float)Screen.height - sp.y) + ",\"depth\":" + Json.Num(sp.z) + ",\"screenHeight\":" + Screen.height + "}";
                }

                case "select_all":
                {
                    try { PartyMemberAI.SelectAll(); return "{\"ok\":true}"; }
                    catch (Exception ex) { return "{\"ok\":false,\"error\":" + Json.Str(ex.Message) + "}"; }
                }

                case "world_travel":
                {
                    if (a.Length < 2) throw new Exception("usage: world_travel <scene|path|name>");
                    if (UIWorldMapManager.Instance == null) throw new Exception("world map manager not available");
                    MapData map = FindMap(a[1]);
                    if (map == null) throw new Exception("map not found: " + a[1]);
                    string targetScene = map.SceneName ?? "";
                    string targetName = "";
                    try { targetName = map.DisplayName.GetText() ?? ""; } catch { }
                    UIWorldMapManager.Instance.DoTransition(targetScene, map.MapTag ?? "world");
                    return "{\"ok\":true,\"traveling\":true,\"scene\":" + Json.Str(targetScene) + ",\"area\":" + Json.Str(targetName) + "}";
                }

                case "start_conversation":
                {
                    if (a.Length < 2) throw new Exception("usage: start_conversation <file> [node]");
                    if (ConversationManager.Instance == null) throw new Exception("conversation manager not available");
                    string file = a[1];
                    int node = a.Length > 2 ? int.Parse(a[2], CultureInfo.InvariantCulture) : 0;
                    FlowChartPlayer p = ConversationManager.Instance.StartConversation(file, node, GameState.s_playerCharacter.gameObject, FlowChartPlayer.DisplayMode.Standard, false);
                    return "{\"ok\":" + Json.Bool(p != null) + ",\"file\":" + Json.Str(file) + ",\"node\":" + node + "}";
                }

                case "focus_camera":
                {
                    try
                    {
                        Player p = GameState.s_playerCharacter.GetComponent<Player>();
                        if (p == null) throw new Exception("no Player component");
                        p.ResetCameraFollow();
                        return "{\"ok\":true}";
                    }
                    catch (Exception ex) { return "{\"ok\":false,\"error\":" + Json.Str(ex.Message) + "}"; }
                }

                case "scriptevents":
                {
                    string filter = a.Length > 1 ? a[1] : "";
                    StringBuilder sb = new StringBuilder();
                    sb.Append("{\"ok\":true,\"scriptevents\":[");
                    bool first = true;
                    Vector3 playerPos = Vector3.zero;
                    if (GameState.s_playerCharacter != null) playerPos = GameState.s_playerCharacter.transform.position;
                    UnityEngine.Object[] all = Resources.FindObjectsOfTypeAll(typeof(ScriptEvent));
                    for (int i = 0; i < all.Length; i++)
                    {
                        ScriptEvent se = all[i] as ScriptEvent;
                        if (se == null || !se.gameObject.scene.IsValid()) continue;
                        if (se.Scripts == null) continue;
                        for (int si = 0; si < se.Scripts.Count; si++)
                        {
                            ActionScript sc = se.Scripts[si];
                            if (sc == null) continue;
                            List<string> fns = new List<string>();
                            List<string> parsList = new List<string>();
                            if (sc.ScriptCalls != null && sc.ScriptCalls.Count > 0)
                            {
                                for (int ci = 0; ci < sc.ScriptCalls.Count; ci++)
                                {
                                    OEIScriptCallData call = sc.ScriptCalls[ci];
                                    if (call == null) continue;
                                    fns.Add(call.FullName ?? "");
                                    StringBuilder cp = new StringBuilder();
                                    if (call.Parameters != null)
                                    {
                                        for (int pi = 0; pi < call.Parameters.Count; pi++)
                                        {
                                            if (pi > 0) cp.Append("|");
                                            cp.Append(call.Parameters[pi]);
                                        }
                                    }
                                    parsList.Add(cp.ToString());
                                }
                            }
                            else
                            {
                                fns.Add(sc.Function ?? "");
                                StringBuilder par = new StringBuilder();
                                if (sc.Parameters != null)
                                {
                                    for (int pi = 0; pi < sc.Parameters.Count; pi++)
                                    {
                                        if (pi > 0) par.Append("|");
                                        par.Append(sc.Parameters[pi]);
                                    }
                                }
                                parsList.Add(par.ToString());
                            }
                            for (int fi = 0; fi < fns.Count; fi++)
                            {
                                string fn = fns[fi];
                                string pars = parsList[fi];
                                string objName = se.gameObject.name;
                                if (filter.Length > 0 &&
                                    objName.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0 &&
                                    fn.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0 &&
                                    pars.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0) continue;
                                if (!first) sb.Append(",");
                                first = false;
                                Vector3 pos = se.transform.position;
                                sb.Append("{\"objectName\":").Append(Json.Str(objName));
                                sb.Append(",\"active\":").Append(Json.Bool(se.gameObject.activeInHierarchy));
                                sb.Append(",\"eventType\":").Append(Json.Str(sc.eventType.ToString()));
                                sb.Append(",\"function\":").Append(Json.Str(fn));
                                sb.Append(",\"params\":").Append(Json.Str(pars));
                                sb.Append(",\"x\":").Append(Json.Num(pos.x));
                                sb.Append(",\"y\":").Append(Json.Num(pos.y));
                                sb.Append(",\"z\":").Append(Json.Num(pos.z));
                                sb.Append(",\"distance\":").Append(Json.Num(Vector3.Distance(playerPos, pos)));
                                sb.Append("}");
                            }
                        }
                    }
                    sb.Append("]}");
                    return sb.ToString();
                }

                case "usables":
                {
                    string filter = a.Length > 1 ? a[1] : "";
                    StringBuilder sb = new StringBuilder();
                    sb.Append("{\"ok\":true,\"usables\":[");
                    bool first = true;
                    Vector3 playerPos = Vector3.zero;
                    if (GameState.s_playerCharacter != null) playerPos = GameState.s_playerCharacter.transform.position;
                    UnityEngine.Object[] all = Resources.FindObjectsOfTypeAll(typeof(Usable));
                    for (int i = 0; i < all.Length; i++)
                    {
                        Usable u = all[i] as Usable;
                        if (u == null || !u.gameObject.scene.IsValid() || !u.gameObject.activeInHierarchy) continue;
                        string n = u.gameObject.name;
                        string pn = u.transform.parent != null ? u.transform.parent.name : "";
                        if (filter.Length > 0 &&
                            n.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0 &&
                            pn.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0) continue;
                        if (!first) sb.Append(",");
                        first = false;
                        Vector3 pos = u.transform.position;
                        sb.Append("{\"name\":").Append(Json.Str(n));
                        sb.Append(",\"parent\":").Append(Json.Str(pn));
                        sb.Append(",\"x\":").Append(Json.Num(pos.x));
                        sb.Append(",\"y\":").Append(Json.Num(pos.y));
                        sb.Append(",\"z\":").Append(Json.Num(pos.z));
                        sb.Append(",\"distance\":").Append(Json.Num(Vector3.Distance(playerPos, pos)));
                        sb.Append("}");
                    }
                    sb.Append("]}");
                    return sb.ToString();
                }

                case "use_object":
                {
                    if (a.Length < 2) throw new Exception("usage: use_object <name>");
                    string filter = a[1];
                    Usable found = null;
                    UnityEngine.Object[] all = Resources.FindObjectsOfTypeAll(typeof(Usable));
                    for (int i = 0; i < all.Length; i++)
                    {
                        Usable u = all[i] as Usable;
                        if (u == null || !u.gameObject.scene.IsValid() || !u.gameObject.activeInHierarchy) continue;
                        string n = u.gameObject.name;
                        string pn = u.transform.parent != null ? u.transform.parent.name : "";
                        if (string.Equals(n, filter, StringComparison.OrdinalIgnoreCase) ||
                            n.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0 ||
                            pn.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0)
                        { found = u; break; }
                    }
                    if (found == null) throw new Exception("usable object not found: " + filter);
                    bool ok = found.Use(GameState.s_playerCharacter.gameObject);
                    return "{\"ok\":" + Json.Bool(ok) + ",\"name\":" + Json.Str(found.gameObject.name) + "}";
                }

                case "screenpos":
                {
                    if (a.Length < 2) throw new Exception("usage: screenpos <character>");
                    string target = a[1];
                    CharacterStats found = null;
                    UnityEngine.Object[] all = Resources.FindObjectsOfTypeAll(typeof(CharacterStats));
                    for (int i = 0; i < all.Length; i++)
                    {
                        CharacterStats st = all[i] as CharacterStats;
                        if (st == null || !st.gameObject.scene.IsValid()) continue;
                        if (PE_Paperdoll.IsObjectPaperdoll(st.gameObject)) continue;
                        if (st.gameObject.activeInHierarchy &&
                            (string.Equals(SafeName(st), target, StringComparison.OrdinalIgnoreCase) ||
                             st.gameObject.name.IndexOf(target, StringComparison.OrdinalIgnoreCase) >= 0))
                        { found = st; break; }
                    }
                    if (found == null) throw new Exception("character not found: " + target);
                    Camera cam = Camera.main;
                    if (cam == null)
                    {
                        Camera[] cams = Camera.allCameras;
                        if (cams != null && cams.Length > 0) cam = cams[0];
                    }
                    if (cam == null) throw new Exception("no camera");
                    Vector3 sp = cam.WorldToScreenPoint(found.transform.position);
                    return "{\"ok\":true,\"character\":" + Json.Str(SafeName(found)) + ",\"x\":" + Json.Num(sp.x) + ",\"y\":" + Json.Num(sp.y) + ",\"screenX\":" + Json.Num(sp.x) + ",\"screenY\":" + Json.Num((float)Screen.height - sp.y) + ",\"depth\":" + Json.Num(sp.z) + ",\"screenHeight\":" + Screen.height + "}";
                }

                case "npcs":
                {
                    string filter = a.Length > 1 ? a[1] : "";
                    StringBuilder sb = new StringBuilder();
                    sb.Append("{\"ok\":true,\"npcs\":[");
                    bool first = true;
                    Vector3 playerPos = Vector3.zero;
                    if (GameState.s_playerCharacter != null) playerPos = GameState.s_playerCharacter.transform.position;
                    UnityEngine.Object[] all = Resources.FindObjectsOfTypeAll(typeof(CharacterStats));
                    for (int i = 0; i < all.Length; i++)
                    {
                        CharacterStats st = all[i] as CharacterStats;
                        if (st == null) continue;
                        if (!st.gameObject.scene.IsValid()) continue;
                        if (PE_Paperdoll.IsObjectPaperdoll(st.gameObject)) continue;
                        string name = SafeName(st);
                        string objName = st.gameObject.name;
                        if (filter.Length > 0 &&
                            name.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0 &&
                            objName.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0) continue;
                        if (!first) sb.Append(",");
                        first = false;
                        Faction f = st.GetComponent<Faction>();
                        bool hostile = false;
                        try { hostile = f != null && f.UnitHostileToPlayer; } catch { }
                        PartyMemberAI pm = st.GetComponent<PartyMemberAI>();
                        bool inParty = false;
                        if (pm != null)
                        {
                            try { inParty = pm.AssignedSlot >= 0; } catch { }
                        }
                        Vector3 pos = st.transform.position;
                        sb.Append("{\"name\":").Append(Json.Str(name));
                        sb.Append(",\"objectName\":").Append(Json.Str(objName));
                        sb.Append(",\"class\":").Append(Json.Str(st.CharacterClass.ToString()));
                        sb.Append(",\"level\":").Append(st.Level.ToString(CultureInfo.InvariantCulture));
                        sb.Append(",\"active\":").Append(Json.Bool(st.gameObject.activeInHierarchy));
                        sb.Append(",\"hostile\":").Append(Json.Bool(hostile));
                        sb.Append(",\"inParty\":").Append(Json.Bool(inParty));
                        sb.Append(",\"x\":").Append(Json.Num(pos.x));
                        sb.Append(",\"y\":").Append(Json.Num(pos.y));
                        sb.Append(",\"z\":").Append(Json.Num(pos.z));
                        sb.Append(",\"distance\":").Append(Json.Num(Vector3.Distance(playerPos, pos)));
                        sb.Append("}");
                    }
                    sb.Append("]}");
                    return sb.ToString();
                }

                case "combatants":
                {
                    List<Faction> list = new List<Faction>();
                    GameState.GetAllActiveCombatants(list);
                    StringBuilder sb = new StringBuilder();
                    sb.Append("{\"ok\":true,\"inCombat\":").Append(Json.Bool(GameState.InCombat));
                    sb.Append(",\"combatants\":[");
                    bool first = true;
                    Vector3 playerPos = Vector3.zero;
                    if (GameState.s_playerCharacter != null) playerPos = GameState.s_playerCharacter.transform.position;
                    for (int i = 0; i < list.Count; i++)
                    {
                        Faction f = list[i];
                        if (f == null) continue;
                        AIController ai = f.GetComponent<AIController>();
                        CharacterStats st = f.GetComponent<CharacterStats>();
                        if (st == null && ai != null) st = ai.CharacterStats;
                        if (st == null) continue;
                        if (!first) sb.Append(",");
                        first = false;
                        Health h = f.GetComponent<Health>();
                        if (h == null) h = st.GetComponent<Health>();
                        bool hostile = false;
                        try { hostile = f.UnitHostileToPlayer; } catch { }
                        bool dead = false, unc = false, inCombat = false;
                        try { dead = f.IsDead; } catch { }
                        if (ai != null)
                        {
                            try { unc = ai.IsUnconscious; } catch { }
                            try { inCombat = ai.InCombat; } catch { }
                        }
                        sb.Append("{\"name\":").Append(Json.Str(SafeName(st)));
                        sb.Append(",\"objectName\":").Append(Json.Str(st.gameObject.name));
                        sb.Append(",\"class\":").Append(Json.Str(st.CharacterClass.ToString()));
                        sb.Append(",\"level\":").Append(st.Level.ToString(CultureInfo.InvariantCulture));
                        sb.Append(",\"hostile\":").Append(Json.Bool(hostile));
                        sb.Append(",\"dead\":").Append(Json.Bool(dead));
                        sb.Append(",\"unconscious\":").Append(Json.Bool(unc));
                        sb.Append(",\"inCombat\":").Append(Json.Bool(inCombat));
                        if (h != null)
                        {
                            sb.Append(",\"health\":").Append(Json.Num(h.CurrentHealth));
                            sb.Append(",\"maxHealth\":").Append(Json.Num(h.MaxHealth));
                            sb.Append(",\"stamina\":").Append(Json.Num(h.CurrentStamina));
                            sb.Append(",\"maxStamina\":").Append(Json.Num(h.MaxStamina));
                        }
                        sb.Append(",\"distance\":").Append(Json.Num(Vector3.Distance(playerPos, st.transform.position)));
                        sb.Append("}");
                    }
                    sb.Append("]}");
                    return sb.ToString();
                }

                default:
                    throw new Exception("unknown command: " + op);
            }
        }

        private static MapData FindMap(string query)
        {
            if (WorldMap.Maps == null) return null;
            MapData partial = null;
            foreach (MapData m in WorldMap.Maps)
            {
                if (m == null) continue;
                string scene = m.SceneName ?? "";
                string path = m.Path ?? "";
                string tag = m.MapTag ?? "";
                string disp = "";
                try { disp = m.DisplayName.GetText() ?? ""; } catch { }
                if (string.Equals(scene, query, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(path, query, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(tag, query, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(disp, query, StringComparison.OrdinalIgnoreCase))
                    return m;
                if (partial == null &&
                    (scene.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                     path.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                     tag.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                     disp.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0))
                    partial = m;
            }
            return partial;
        }

        // ------------------------------------------------------------------ party management

        private static bool NameInList(string name, List<string> list)
        {
            for (int i = 0; i < list.Count; i++)
                if (string.Equals(name, list[i], StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }

        private static PartyMemberAI FindPartyMemberByName(string name)
        {
            for (int i = 0; i < PartyMemberAI.PartyMembers.Length; i++)
            {
                PartyMemberAI pm = PartyMemberAI.PartyMembers[i];
                if (pm == null || pm.Secondary || pm.Summoner != null) continue;
                CharacterStats st = pm.GetComponent<CharacterStats>();
                if (st != null && string.Equals(SafeName(st), name, StringComparison.OrdinalIgnoreCase)) return pm;
            }
            return null;
        }

        private string SetParty(List<string> desired)
        {
            Stronghold sh = GameState.Stronghold;
            if (sh == null) throw new Exception("stronghold is not available (cannot store companions)");
            if (desired.Count > 6) throw new Exception("set_party: at most 6 primary party members");

            // 1. store active primary members that are not desired
            List<PartyMemberAI> toStore = new List<PartyMemberAI>();
            for (int i = 0; i < PartyMemberAI.PartyMembers.Length; i++)
            {
                PartyMemberAI pm = PartyMemberAI.PartyMembers[i];
                if (pm == null || pm.Secondary || pm.Summoner != null) continue;
                CharacterStats st = pm.GetComponent<CharacterStats>();
                if (st == null) continue;
                if (!NameInList(SafeName(st), desired)) toStore.Add(pm);
            }
            for (int i = 0; i < toStore.Count; i++)
            {
                if (toStore[i] != null)
                {
                    try { sh.StoreCompanion(toStore[i].gameObject); }
                    catch (Exception ex) { Logger.LogError("set_party store " + toStore[i].name + ": " + ex); }
                }
            }

            // 2. restore desired members that are currently stored
            for (int i = 0; i < desired.Count; i++)
            {
                if (FindPartyMemberByName(desired[i]) != null) continue;
                StoredCharacterInfo s = FindStored(desired[i]);
                if (s == null) throw new Exception("set_party: not active and not stored: " + desired[i]);
                GameObject go = sh.RestoreCompanion(s.GUID);
                if (go == null) throw new Exception("set_party: failed to restore " + desired[i]);
            }

            // 3. reorder slots to match desired order (0..n-1)
            for (int i = 0; i < desired.Count; i++)
            {
                PartyMemberAI pm = FindPartyMemberByName(desired[i]);
                if (pm == null) throw new Exception("set_party: desired member missing after restore: " + desired[i]);
                if (pm.AssignedSlot != i)
                {
                    if (PartyMemberAI.PartyMembers[i] == null) { pm.Slot = i; }
                    else pm.SwapWith(i);
                }
            }

            // report
            StringBuilder sb = new StringBuilder();
            sb.Append("{\"ok\":true,\"party\":[");
            bool first = true;
            for (int i = 0; i < PartyMemberAI.PartyMembers.Length; i++)
            {
                PartyMemberAI pm = PartyMemberAI.PartyMembers[i];
                if (pm == null || pm.Secondary || pm.Summoner != null) continue;
                CharacterStats st = pm.GetComponent<CharacterStats>();
                if (st == null) continue;
                if (!first) sb.Append(",");
                first = false;
                sb.Append("{\"name\":").Append(Json.Str(SafeName(st)));
                sb.Append(",\"slot\":").Append(pm.AssignedSlot);
                sb.Append(",\"level\":").Append(st.Level);
                sb.Append("}");
            }
            sb.Append("],\"stored\":[");
            first = true;
            List<StoredCharacterInfo> stored = sh.GetCompanions();
            if (stored != null)
            {
                for (int i = 0; i < stored.Count; i++)
                {
                    if (stored[i] == null) continue;
                    if (!first) sb.Append(",");
                    first = false;
                    sb.Append(Json.Str(stored[i].DisplayName ?? ""));
                }
            }
            sb.Append("]}");
            return sb.ToString();
        }

        // ------------------------------------------------------------------ character lookup

        private CharacterStats FindActive(string target)
        {
            if (PartyMemberAI.PartyMembers != null)
            {
                for (int i = 0; i < PartyMemberAI.PartyMembers.Length; i++)
                {
                    PartyMemberAI pm = PartyMemberAI.PartyMembers[i];
                    if (pm == null) continue;
                    CharacterStats st = pm.GetComponent<CharacterStats>();
                    if (st != null && Matches(st, target)) return st;
                }
            }
            UnityEngine.Object[] all = Resources.FindObjectsOfTypeAll(typeof(CharacterStats));
            for (int i = 0; i < all.Length; i++)
            {
                CharacterStats st = all[i] as CharacterStats;
                if (st == null) continue;
                if (!IsLiveSceneCharacter(st)) continue; // skip prefab assets and disabled leftovers
                if (PE_Paperdoll.IsObjectPaperdoll(st.gameObject)) continue;
                string n = st.gameObject.name;
                if (n.StartsWith("Player_") || n.StartsWith("Companion_") || st.GetComponent<PartyMemberAI>() != null)
                {
                    if (Matches(st, target)) return st;
                }
            }
            return null;
        }

        private static bool IsLiveSceneCharacter(CharacterStats st)
        {
            if (st == null) return false;
            GameObject go = st.gameObject;
            if (go == null) return false;
            if (!go.scene.IsValid()) return false;   // prefab asset loaded in memory, not in a scene
            return go.activeInHierarchy;
        }

        private GameObject FindLiveCharacterObject(string target)
        {
            UnityEngine.Object[] all = Resources.FindObjectsOfTypeAll(typeof(CharacterStats));
            for (int i = 0; i < all.Length; i++)
            {
                CharacterStats st = all[i] as CharacterStats;
                if (st == null) continue;
                if (!st.gameObject.scene.IsValid()) continue; // skip prefab assets
                if (PE_Paperdoll.IsObjectPaperdoll(st.gameObject)) continue;
                if (Matches(st, target)) return st.gameObject;
            }
            return null;
        }

        private static bool Matches(CharacterStats st, string target)
        {
            if (st == null || string.IsNullOrEmpty(target)) return false;
            string nm = "";
            try { nm = st.Name(); } catch { }
            if (string.Equals(nm, target, StringComparison.OrdinalIgnoreCase)) return true;
            if (string.Equals(st.gameObject.name, target, StringComparison.OrdinalIgnoreCase)) return true;
            InstanceID id = st.GetComponent<InstanceID>();
            if (id != null && string.Equals(id.Guid.ToString(), target, StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }

        private StoredCharacterInfo FindStored(string target)
        {
            Stronghold sh = GameState.Stronghold;
            if (sh == null) return null;
            List<StoredCharacterInfo> list = sh.GetCompanions();
            if (list == null) return null;
            for (int i = 0; i < list.Count; i++)
            {
                StoredCharacterInfo s = list[i];
                if (s == null) continue;
                if (string.Equals(s.DisplayName, target, StringComparison.OrdinalIgnoreCase)) return s;
                if (string.Equals(s.GUID.ToString(), target, StringComparison.OrdinalIgnoreCase)) return s;
            }
            return null;
        }

        private string WithCharacter(string target, Func<CharacterStats, string> action)
        {
            CharacterStats active = FindActive(target);
            if (active != null) return action(active);

            StoredCharacterInfo stored = FindStored(target);
            if (stored == null) throw new Exception("character not found: " + target);

            Stronghold sh = GameState.Stronghold;
            FieldInfo f = typeof(Stronghold).GetField("m_storedCompanions", BindingFlags.Instance | BindingFlags.NonPublic);
            Dictionary<Guid, StoredCharacterInfo> dict = f != null ? f.GetValue(sh) as Dictionary<Guid, StoredCharacterInfo> : null;

            GameObject go = stored.RestoreCharacter(false);
            if (go == null) throw new Exception("failed to restore stored companion: " + target);
            CharacterStats st = go.GetComponent<CharacterStats>();
            if (st == null) throw new Exception("restored companion has no CharacterStats: " + target);

            string result = action(st);

            // Store the character again and replace the old stored entry.
            // We must NOT call PartyMemberAI.RemoveFromActiveParty on the restored copy:
            // the restored prefab has a default PartyMemberAI slot that can collide with an
            // active party member and remove them from the party. We detach the component safely.
            try
            {
                StoreRestoredCompanion(sh, dict, stored, go);
            }
            catch (Exception ex)
            {
                Logger.LogError("re-store failed for " + target + ": " + ex);
                throw new Exception("leveled but failed to re-store " + target + ": " + ex.Message);
            }
            return result;
        }

        private void StoreRestoredCompanion(Stronghold sh, Dictionary<Guid, StoredCharacterInfo> dict, StoredCharacterInfo oldStored, GameObject go)
        {
            // 1. animal companion (if any): restore it as a secondary party member, then store it
            try
            {
                if (oldStored.AnimalCompanionGUID != Guid.Empty)
                {
                    GameObject animal = InstanceID.GetObjectByID(oldStored.AnimalCompanionGUID);
                    if (animal != null)
                    {
                        PartyMemberAI apm = animal.GetComponent<PartyMemberAI>();
                        if (apm != null) apm.AssignedSlot = -1;
                        PartyMemberAI.AddSummonToActiveParty(animal, go, AIController.AISummonType.AnimalCompanion, true);
                        StoredCharacterInfo animalStored = StoredCharacterInfo.ConvertCharacterToStored(animal);
                        if (animalStored != null) GameState.Stronghold.StoreAnimalCompanion(animalStored);
                    }
                }
            }
            catch (Exception ex) { Logger.LogError("animal companion re-store: " + ex); }

            // 2. detach the restored copy's PartyMemberAI without touching active party slots
            PartyMemberAI pm = go.GetComponent<PartyMemberAI>();
            if (pm != null)
            {
                for (int i = 0; i < PartyMemberAI.PartyMembers.Length; i++)
                {
                    if (PartyMemberAI.PartyMembers[i] == pm) PartyMemberAI.PartyMembers[i] = null;
                }
                try { PersistenceManager.ClearComponentPacket(go, typeof(PartyMemberAI)); } catch { }
                UnityEngine.Object.DestroyImmediate(pm);
            }

            // 3. remove old stored entry + object, then store the updated character (no RemoveFromActiveParty call now)
            if (dict != null) dict.Remove(oldStored.GUID);
            Persistence oldP = oldStored.GetComponent<Persistence>();
            if (oldP != null) PersistenceManager.RemoveObject(oldP);
            UnityEngine.Object.Destroy(oldStored.gameObject);
            sh.StoreCompanion(go);
        }

        private static void LevelAnimalCompanion(CharacterStats st)
        {
            try
            {
                GameObject animal = GameUtilities.FindAnimalCompanion(st.gameObject);
                if (animal == null) return;
                CharacterStats a = animal.GetComponent<CharacterStats>();
                if (a != null && a.Level < st.Level) a.LevelUpToLevel(st.Level);
            }
            catch { }
        }

        private static void Heal(CharacterStats st)
        {
            Health h = st.GetComponent<Health>();
            if (h == null) return;
            try
            {
                h.CurrentHealth = h.MaxHealth;
                h.CurrentStamina = h.MaxStamina;
            }
            catch { }
        }

        private static int SyncGrimoire(CharacterStats st)
        {
            if (st.CharacterClass != CharacterStats.Class.Wizard) return 0;
            Equipment eq = st.GetComponent<Equipment>();
            if (eq == null || eq.CurrentItems == null || eq.CurrentItems.Grimoire == null) return 0;
            Grimoire g = eq.CurrentItems.Grimoire.GetComponent<Grimoire>();
            if (g == null) return 0;

            List<string> names = new List<string>(g.SerializedSpellNames);
            HashSet<string> have = new HashSet<string>(names, StringComparer.OrdinalIgnoreCase);
            int added = 0;
            for (int i = 0; i < st.ActiveAbilities.Count; i++)
            {
                GenericSpell sp = st.ActiveAbilities[i] as GenericSpell;
                if (sp == null || sp.ProhibitFromGrimoire) continue;
                if (sp.SpellClass != CharacterStats.Class.Wizard) continue;
                string prefab = sp.gameObject.name.Replace("(Clone)", "");
                if (have.Contains(prefab)) continue;
                if (GameResources.LoadPrefab<GenericSpell>(prefab, false) == null) continue;
                names.Add(prefab);
                have.Add(prefab);
                added++;
            }
            if (added > 0) g.SerializedSpellNames = names;
            return added;
        }

        // ------------------------------------------------------------------ build plan

        private static string SanitizeFileName(string s)
        {
            char[] invalid = Path.GetInvalidFileNameChars();
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (Array.IndexOf(invalid, c) >= 0 || c == ' ') sb.Append('_'); else sb.Append(c);
            }
            return sb.ToString();
        }

        private static string ApplyPlan(CharacterStats st, string[] lines)
        {
            int levelBefore = st.Level;
            int levelTarget = levelBefore;
            List<string> added = new List<string>();
            List<string> actions = new List<string>();
            for (int i = 0; i < lines.Length; i++)
            {
                string line = (lines[i] ?? "").Trim();
                if (line.Length == 0 || line.StartsWith("#")) continue;
                string[] a = SplitArgs(line);
                if (a.Length == 0) continue;
                string op = a[0].ToLowerInvariant();
                switch (op)
                {
                    case "levelup_to":
                        if (a.Length < 2) throw new Exception("plan: levelup_to <level>");
                        levelTarget = int.Parse(a[1], CultureInfo.InvariantCulture);
                        st.LevelUpToLevel(levelTarget);
                        LevelAnimalCompanion(st);
                        actions.Add("levelup_to " + levelTarget);
                        break;
                    case "level":
                        st.Level = int.Parse(a[1], CultureInfo.InvariantCulture);
                        actions.Add("level " + st.Level);
                        break;
                    case "xp":
                        st.Experience = int.Parse(a[1], CultureInfo.InvariantCulture);
                        actions.Add("xp " + st.Experience);
                        break;
                    case "add":
                        if (a.Length < 2) throw new Exception("plan: add <prefab>");
                        if (HasOwnedPrefab(st, a[1]))
                        {
                            actions.Add("skip(already owned) " + a[1]);
                        }
                        else
                        {
                            AbilityProgressionTable.AddAbilityToCharacter(a[1], st, false);
                            added.Add(a[1]);
                            actions.Add("add " + a[1]);
                        }
                        break;
                    case "attr":
                        if (a.Length < 3) throw new Exception("plan: attr <name> <value>");
                        SetAttr(st, a[1], int.Parse(a[2], CultureInfo.InvariantCulture));
                        actions.Add("attr " + a[1] + " " + a[2]);
                        break;
                    case "skill":
                        if (a.Length < 3) throw new Exception("plan: skill <name> <value>");
                        SetSkill(st, a[1], int.Parse(a[2], CultureInfo.InvariantCulture));
                        actions.Add("skill " + a[1] + " " + a[2]);
                        break;
                    case "remaining":
                        st.RemainingSkillPoints = int.Parse(a[1], CultureInfo.InvariantCulture);
                        actions.Add("remaining " + st.RemainingSkillPoints);
                        break;
                    case "master":
                        if (a.Length < 2) throw new Exception("plan: master <prefab>");
                        actions.Add("master " + a[1] + " " + MasterSpell(st, a[1]));
                        break;
                    case "unmaster":
                        if (a.Length < 2) throw new Exception("plan: unmaster <prefab>");
                        actions.Add("unmaster " + a[1] + " " + UnmasterSpell(st, a[1]));
                        break;
                    case "sync_grimoire":
                        actions.Add("sync_grimoire +" + SyncGrimoire(st));
                        break;
                    case "heal":
                        Heal(st);
                        actions.Add("heal");
                        break;
                    default:
                        throw new Exception("plan: unknown action '" + op + "'");
                }
            }
            Heal(st);
            StringBuilder sb = new StringBuilder();
            sb.Append("{\"ok\":true,\"character\":").Append(Json.Str(SafeName(st)));
            sb.Append(",\"levelBefore\":").Append(levelBefore);
            sb.Append(",\"levelAfter\":").Append(st.Level);
            sb.Append(",\"experience\":").Append(st.Experience);
            sb.Append(",\"actions\":").Append(actions.Count);
            sb.Append(",\"added\":[");
            for (int i = 0; i < added.Count; i++) { if (i > 0) sb.Append(","); sb.Append(Json.Str(added[i])); }
            sb.Append("],\"characterState\":").Append(CharJson(st, st.GetComponent<PartyMemberAI>()));
            sb.Append("}");
            return sb.ToString();
        }

        private static string MasterSpell(CharacterStats st, string prefab)
        {
            GenericAbility target = null;
            for (int i = 0; i < st.ActiveAbilities.Count; i++)
            {
                GenericAbility ab = st.ActiveAbilities[i];
                if (ab == null) continue;
                string p = ab.gameObject.name.Replace("(Clone)", "");
                if (!string.Equals(p, prefab, StringComparison.OrdinalIgnoreCase)) continue;
                if (ab.MasteryLevel > 0) return "already";
                if (target == null) target = ab;
            }
            if (target == null) throw new Exception("master: ability not found on " + SafeName(st) + ": " + prefab);
            GenericAbility.MasterAbility(st, target);
            return "ok";
        }

        private static string UnmasterSpell(CharacterStats st, string prefab)
        {
            bool removed = false;
            for (int i = st.ActiveAbilities.Count - 1; i >= 0; i--)
            {
                GenericAbility ab = st.ActiveAbilities[i];
                if (ab == null || ab.MasteryLevel <= 0) continue;
                string p = ab.gameObject.name.Replace("(Clone)", "");
                if (!string.Equals(p, prefab, StringComparison.OrdinalIgnoreCase)) continue;
                try { if (ab.Activated) ab.ForceDeactivate(ab.Owner); } catch { }
                st.ActiveAbilities.Remove(ab);
                try { ab.HandleStatsOnRemoved(); } catch { }
                Persistence per = ab.gameObject.GetComponent<Persistence>();
                if (per != null) PersistenceManager.RemoveObject(per);
                UnityEngine.Object.DestroyImmediate(ab.gameObject);
                removed = true;
            }
            return removed ? "removed" : "none";
        }

        private static bool HasOwnedPrefab(CharacterStats st, string prefab)
        {
            for (int i = 0; i < st.ActiveAbilities.Count; i++)
            {
                GenericAbility ab = st.ActiveAbilities[i];
                if (ab != null && string.Equals(ab.gameObject.name.Replace("(Clone)", ""), prefab, StringComparison.OrdinalIgnoreCase)) return true;
            }
            for (int i = 0; i < st.ActiveTalents.Count; i++)
            {
                GenericTalent t = st.ActiveTalents[i];
                if (t != null && string.Equals(t.gameObject.name.Replace("(Clone)", ""), prefab, StringComparison.OrdinalIgnoreCase)) return true;
            }
            try
            {
                ChanterTrait ct = st.GetChanterTrait();
                if (ct != null)
                {
                    Phrase[] phrases = ct.GetKnownPhrases();
                    if (phrases != null)
                    {
                        for (int i = 0; i < phrases.Length; i++)
                        {
                            Phrase ph = phrases[i];
                            if (ph != null && string.Equals(ph.gameObject.name.Replace("(Clone)", ""), prefab, StringComparison.OrdinalIgnoreCase)) return true;
                        }
                    }
                }
            }
            catch { }
            return false;
        }

        private static void SetAttr(CharacterStats st, string attr, int val)
        {
            switch (attr.ToLowerInvariant())
            {
                case "might": st.BaseMight = val; break;
                case "constitution": st.BaseConstitution = val; break;
                case "dexterity": st.BaseDexterity = val; break;
                case "perception": st.BasePerception = val; break;
                case "resolve": st.BaseResolve = val; break;
                case "intellect": st.BaseIntellect = val; break;
                default: throw new Exception("unknown attribute: " + attr);
            }
        }

        private static void SetSkill(CharacterStats st, string skill, int val)
        {
            switch (skill.ToLowerInvariant())
            {
                case "stealth": st.StealthSkill = val; break;
                case "athletics": st.AthleticsSkill = val; break;
                case "lore": st.LoreSkill = val; break;
                case "mechanics": st.MechanicsSkill = val; break;
                case "survival": st.SurvivalSkill = val; break;
                default: throw new Exception("unknown skill: " + skill);
            }
        }

        // ------------------------------------------------------------------ state

        private static string CurrentScene()
        {
            try { return SceneManager.GetActiveScene().name; } catch { return ""; }
        }

        private string BuildState()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("{\"ok\":true");

            sb.Append(",\"scene\":").Append(Json.Str(CurrentScene()));
            sb.Append(",\"inGame\":").Append(Json.Bool(GameState.s_playerCharacter != null && !GameState.IsLoading));
            sb.Append(",\"isLoading\":").Append(Json.Bool(GameState.IsLoading));
            sb.Append(",\"inCombat\":").Append(Json.Bool(GameState.InCombat));
            sb.Append(",\"paused\":").Append(Json.Bool(GameState.Paused));
            sb.Append(",\"isInCharacterCreation\":").Append(Json.Bool(GameState.IsInCharacterCreation));
            sb.Append(",\"loadedFileName\":").Append(Json.Str(GameState.LoadedFileName ?? ""));

            bool menuActive = UIMainMenuManager.Instance != null && UIMainMenuManager.Instance.MenuActive;
            sb.Append(",\"mainMenuActive\":").Append(Json.Bool(menuActive));

            UICharacterCreationManager ccm = UICharacterCreationManager.Instance;
            bool ccVisible = ccm != null && ccm.IsVisible;
            sb.Append(",\"characterCreationVisible\":").Append(Json.Bool(ccVisible));
            if (ccm != null)
            {
                sb.Append(",\"characterCreationType\":").Append(Json.Str(ccm.CreationType.ToString()));
                sb.Append(",\"characterCreationTarget\":").Append(Json.Str(ccm.TargetCharacter != null ? ccm.TargetCharacter.name : ""));
            }

            UISaveLoadManager slm = UISaveLoadManager.Instance;
            sb.Append(",\"saveLoadVisible\":").Append(Json.Bool(slm != null && slm.IsVisible));

            if (GameState.s_playerCharacter != null)
            {
                CharacterStats ps = GameState.s_playerCharacter.GetComponent<CharacterStats>();
                if (ps != null) sb.Append(",\"player\":").Append(Json.Str(ps.Name()));
            }
            if (GameState.Instance != null && GameState.Instance.CurrentMap != null)
            {
                try { sb.Append(",\"area\":").Append(Json.Str(GameState.Instance.CurrentMap.DisplayName.GetText())); } catch { }
            }

            // active party
            sb.Append(",\"party\":[");
            bool first = true;
            if (PartyMemberAI.PartyMembers != null)
            {
                for (int i = 0; i < PartyMemberAI.PartyMembers.Length; i++)
                {
                    PartyMemberAI pm = PartyMemberAI.PartyMembers[i];
                    if (pm == null) continue;
                    CharacterStats st = pm.GetComponent<CharacterStats>();
                    if (st == null) continue;
                    if (!first) sb.Append(",");
                    first = false;
                    sb.Append(CharJson(st, pm));
                }
            }
            sb.Append("]");

            // stored companions (stronghold)
            sb.Append(",\"stored\":[");
            Stronghold sh = GameState.Stronghold;
            if (sh != null)
            {
                List<StoredCharacterInfo> list = sh.GetCompanions();
                if (list != null)
                {
                    for (int i = 0; i < list.Count; i++)
                    {
                        StoredCharacterInfo s = list[i];
                        if (s == null) continue;
                        if (i > 0) sb.Append(",");
                        sb.Append("{\"name\":").Append(Json.Str(s.DisplayName ?? ""));
                        sb.Append(",\"guid\":").Append(Json.Str(s.GUID.ToString()));
                        sb.Append(",\"level\":").Append(s.Level.ToString(CultureInfo.InvariantCulture));
                        sb.Append(",\"class\":").Append(s.Class.ToString(CultureInfo.InvariantCulture));
                        sb.Append(",\"experience\":").Append(s.Experience.ToString(CultureInfo.InvariantCulture));
                        sb.Append("}");
                    }
                }
            }
            sb.Append("]");

            // live character objects (Player_/Companion_) - useful to discover object names/guids
            sb.Append(",\"liveCharacters\":[");
            bool firstLive = true;
            UnityEngine.Object[] all = Resources.FindObjectsOfTypeAll(typeof(CharacterStats));
            for (int i = 0; i < all.Length; i++)
            {
                CharacterStats st = all[i] as CharacterStats;
                if (st == null) continue;
                string n = st.gameObject.name;
                if (!(n.StartsWith("Player_") || n.StartsWith("Companion_"))) continue;
                if (!st.gameObject.scene.IsValid()) continue; // prefab asset
                if (PE_Paperdoll.IsObjectPaperdoll(st.gameObject)) continue;
                if (!firstLive) sb.Append(",");
                firstLive = false;
                sb.Append("{\"objectName\":").Append(Json.Str(n));
                sb.Append(",\"name\":").Append(Json.Str(SafeName(st)));
                sb.Append(",\"active\":").Append(Json.Bool(st.gameObject.activeInHierarchy));
                InstanceID id = st.GetComponent<InstanceID>();
                sb.Append(",\"guid\":").Append(Json.Str(id != null ? id.Guid.ToString() : ""));
                sb.Append("}");
            }
            sb.Append("]");

            sb.Append("}");
            return sb.ToString();
        }

        private static string SafeName(CharacterStats st)
        {
            try { return st.Name(); } catch { return ""; }
        }

        private static string CharJson(CharacterStats st, PartyMemberAI pm)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("{\"name\":").Append(Json.Str(SafeName(st)));
            sb.Append(",\"objectName\":").Append(Json.Str(st.gameObject.name));
            InstanceID id = st.GetComponent<InstanceID>();
            sb.Append(",\"guid\":").Append(Json.Str(id != null ? id.Guid.ToString() : ""));
            sb.Append(",\"class\":").Append(Json.Str(st.CharacterClass.ToString()));
            sb.Append(",\"race\":").Append(Json.Str(st.CharacterRace.ToString()));
            sb.Append(",\"subrace\":").Append(Json.Str(st.CharacterSubrace.ToString()));
            sb.Append(",\"culture\":").Append(Json.Str(st.CharacterCulture.ToString()));
            sb.Append(",\"background\":").Append(Json.Str(st.CharacterBackground.ToString()));
            sb.Append(",\"deity\":").Append(Json.Str(st.Deity.ToString()));
            sb.Append(",\"paladinOrder\":").Append(Json.Str(st.PaladinOrder.ToString()));
            sb.Append(",\"level\":").Append(st.Level.ToString(CultureInfo.InvariantCulture));
            sb.Append(",\"experience\":").Append(st.Experience.ToString(CultureInfo.InvariantCulture));
            int maxLv = 0;
            try { maxLv = st.GetMaxLevelCanLevelUpTo(); } catch { }
            sb.Append(",\"maxLevel\":").Append(maxLv.ToString(CultureInfo.InvariantCulture));
            sb.Append(",\"levelUpAvailable\":").Append(Json.Bool(maxLv > st.Level));
            sb.Append(",\"slot\":").Append(pm != null ? pm.Slot.ToString(CultureInfo.InvariantCulture) : "-1");
            sb.Append(",\"secondary\":").Append(Json.Bool(pm != null && pm.Secondary));

            sb.Append(",\"attributes\":{\"might\":").Append(st.BaseMight)
              .Append(",\"constitution\":").Append(st.BaseConstitution)
              .Append(",\"dexterity\":").Append(st.BaseDexterity)
              .Append(",\"perception\":").Append(st.BasePerception)
              .Append(",\"resolve\":").Append(st.BaseResolve)
              .Append(",\"intellect\":").Append(st.BaseIntellect).Append("}");

            sb.Append(",\"skills\":{\"stealth\":").Append(st.StealthSkill)
              .Append(",\"athletics\":").Append(st.AthleticsSkill)
              .Append(",\"lore\":").Append(st.LoreSkill)
              .Append(",\"mechanics\":").Append(st.MechanicsSkill)
              .Append(",\"survival\":").Append(st.SurvivalSkill).Append("}");
            sb.Append(",\"remainingSkillPoints\":").Append(st.RemainingSkillPoints);

            Health h = st.GetComponent<Health>();
            if (h != null)
            {
                sb.Append(",\"health\":").Append(Json.Num(h.CurrentHealth));
                sb.Append(",\"maxHealth\":").Append(Json.Num(h.MaxHealth));
                sb.Append(",\"stamina\":").Append(Json.Num(h.CurrentStamina));
                sb.Append(",\"maxStamina\":").Append(Json.Num(h.MaxStamina));
            }

            sb.Append(",\"abilities\":[");
            bool first = true;
            for (int i = 0; i < st.ActiveAbilities.Count; i++)
            {
                GenericAbility ab = st.ActiveAbilities[i];
                if (ab == null) continue;
                if (!first) sb.Append(",");
                first = false;
                string prefab = ab.gameObject.name.Replace("(Clone)", "");
                string dn = "";
                try { dn = AbilityProgressionTable.GetAbilityName(ab); } catch { }
                sb.Append("{\"prefab\":").Append(Json.Str(prefab));
                sb.Append(",\"name\":").Append(Json.Str(dn ?? ""));
                sb.Append(",\"type\":").Append(Json.Str(ab.GetType().Name));
                sb.Append(",\"effectType\":").Append(Json.Str(ab.EffectType.ToString()));
                sb.Append(",\"mastery\":").Append(ab.MasteryLevel);
                sb.Append("}");
            }
            sb.Append("]");

            sb.Append(",\"talents\":[");
            first = true;
            for (int i = 0; i < st.ActiveTalents.Count; i++)
            {
                GenericTalent t = st.ActiveTalents[i];
                if (t == null) continue;
                if (!first) sb.Append(",");
                first = false;
                string prefab = t.gameObject.name.Replace("(Clone)", "");
                string dn = "";
                try { dn = AbilityProgressionTable.GetAbilityName(t); } catch { }
                sb.Append("{\"prefab\":").Append(Json.Str(prefab));
                sb.Append(",\"name\":").Append(Json.Str(dn ?? ""));
                sb.Append("}");
            }
            sb.Append("]");

            // chanter phrases
            sb.Append(",\"phrases\":[");
            first = true;
            try
            {
                ChanterTrait ct = st.GetChanterTrait();
                if (ct != null)
                {
                    Phrase[] phrases = ct.GetKnownPhrases();
                    if (phrases != null)
                    {
                        for (int i = 0; i < phrases.Length; i++)
                        {
                            Phrase ph = phrases[i];
                            if (ph == null) continue;
                            if (!first) sb.Append(",");
                            first = false;
                            string prefab = ph.gameObject.name.Replace("(Clone)", "");
                            string dn = "";
                            try { dn = AbilityProgressionTable.GetAbilityName(ph); } catch { }
                            sb.Append("{\"prefab\":").Append(Json.Str(prefab));
                            sb.Append(",\"name\":").Append(Json.Str(dn ?? ""));
                            sb.Append("}");
                        }
                    }
                }
            }
            catch { }
            sb.Append("]");

            // spell mastery (wizard / druid / priest, 1 at level 9, 2 at level 11+)
            int numMastered = st.GetNumMasteredAbilities();
            int maxMastered = st.MaxMasteredAbilitiesAllowed();
            sb.Append(",\"numMastered\":").Append(numMastered);
            sb.Append(",\"maxMastered\":").Append(maxMastered);
            sb.Append(",\"mastered\":[");
            first = true;
            for (int i = 0; i < st.ActiveAbilities.Count; i++)
            {
                GenericAbility ab = st.ActiveAbilities[i];
                if (ab == null || ab.MasteryLevel <= 0) continue;
                if (!first) sb.Append(",");
                first = false;
                sb.Append(Json.Str(ab.gameObject.name.Replace("(Clone)", "")));
            }
            sb.Append("]");

            // animal companion
            try
            {
                GameObject animal = GameUtilities.FindAnimalCompanion(st.gameObject);
                if (animal != null)
                {
                    CharacterStats a = animal.GetComponent<CharacterStats>();
                    if (a != null)
                    {
                        sb.Append(",\"animalCompanion\":{\"name\":").Append(Json.Str(SafeName(a)));
                        sb.Append(",\"class\":").Append(Json.Str(a.CharacterClass.ToString()));
                        sb.Append(",\"level\":").Append(a.Level.ToString(CultureInfo.InvariantCulture));
                        sb.Append(",\"experience\":").Append(a.Experience.ToString(CultureInfo.InvariantCulture));
                        sb.Append("}");
                    }
                }
            }
            catch { }

            sb.Append("}");
            return sb.ToString();
        }

        // ------------------------------------------------------------------ progression dump

        private string DumpProgression()
        {
            string[] tables = new string[] {
                "Fighter", "Rogue", "Ranger", "Monk", "Paladin", "Priest", "Wizard", "Druid",
                "Chanter", "Cipher", "Barbarian", "Talents"
            };
            StringBuilder sb = new StringBuilder();
            sb.Append("{\"ok\":true,\"tables\":{");
            bool firstTable = true;
            for (int ti = 0; ti < tables.Length; ti++)
            {
                string tname = tables[ti];
                AbilityProgressionTable table = null;
                try { table = AbilityProgressionTable.LoadAbilityProgressionTable(tname); } catch { }
                if (table == null) continue;
                CharacterStats template = FindTemplateForTable(tname);
                if (template == null) continue;
                if (!firstTable) sb.Append(",");
                firstTable = false;
                sb.Append(Json.Str(tname)).Append(":{\"levels\":{");

                bool firstLevel = true;
                for (int lv = 1; lv <= 12; lv++)
                {
                    List<AbilityProgressionTable.AbilityPointUnlock> points = table.GetLevelAbilityPoints(lv);
                    if (points == null || points.Count == 0) continue;
                    if (!firstLevel) sb.Append(",");
                    firstLevel = false;
                    sb.Append("\"").Append(lv).Append("\":{\"points\":[");

                    bool firstPoint = true;
                    for (int pi = 0; pi < points.Count; pi++)
                    {
                        AbilityProgressionTable.AbilityPointUnlock pu = points[pi];
                        if (pu == null || pu.CategoryPointPairs == null) continue;
                        for (int ci = 0; ci < pu.CategoryPointPairs.Length; ci++)
                        {
                            AbilityProgressionTable.AbilityPointUnlock.CategoryPointPair cp = pu.CategoryPointPairs[ci];
                            if (!firstPoint) sb.Append(",");
                            firstPoint = false;
                            sb.Append("{\"category\":").Append(Json.Str(cp.Category.ToString()));
                            sb.Append(",\"categoryName\":").Append(Json.Str(SafeCategoryName(table, cp.Category)));
                            sb.Append(",\"points\":").Append(cp.PointsGranted.ToString(CultureInfo.InvariantCulture));
                            sb.Append("}");
                        }
                    }
                    sb.Append("],\"abilities\":[");

                    // all unlockables for the categories granted at this level
                    CharacterStats.CoreData core = template.GetCopyOfCoreData();
                    core.Level = lv;
                    bool firstAb = true;
                    HashSet<string> seen = new HashSet<string>();
                    for (int pi = 0; pi < points.Count; pi++)
                    {
                        AbilityProgressionTable.AbilityPointUnlock pu = points[pi];
                        if (pu == null || pu.CategoryPointPairs == null) continue;
                        for (int ci = 0; ci < pu.CategoryPointPairs.Length; ci++)
                        {
                            AbilityProgressionTable.AbilityPointUnlock.CategoryPointPair cp = pu.CategoryPointPairs[ci];
                            AbilityProgressionTable tableForCat = (cp.Category == AbilityProgressionTable.CategoryFlag.Talent)
                                ? AbilityProgressionTable.LoadAbilityProgressionTable("Talents") : table;
                            if (tableForCat == null) continue;
                            AbilityProgressionTable.UnlockableAbility[] abs = tableForCat.GetAbilities(core, cp.Category,
                                AbilityProgressionTable.AllFilterFlags);
                            if (abs == null) continue;
                            for (int ai = 0; ai < abs.Length; ai++)
                            {
                                AbilityProgressionTable.UnlockableAbility u = abs[ai];
                                if (u == null || u.Ability == null) continue;
                                string prefab = u.Ability.name;
                                if (seen.Contains(prefab)) continue;
                                seen.Add(prefab);
                                if (!firstAb) sb.Append(",");
                                firstAb = false;
                                sb.Append("{\"prefab\":").Append(Json.Str(prefab));
                                string dn = "";
                                try { dn = AbilityProgressionTable.GetAbilityName(u.Ability); } catch { }
                                sb.Append(",\"name\":").Append(Json.Str(dn ?? ""));
                                sb.Append(",\"category\":").Append(Json.Str(cp.Category.ToString()));
                                sb.Append(",\"unlockStyle\":").Append(Json.Str(u.UnlockStyle.ToString()));
                                sb.Append(",\"note\":").Append(Json.Str(u.Note ?? ""));
                                sb.Append(",\"requirements\":[");
                                if (u.RequirementSets != null)
                                {
                                    for (int ri = 0; ri < u.RequirementSets.Length; ri++)
                                    {
                                        AbilityProgressionTable.AbilityRequirements r = u.RequirementSets[ri];
                                        if (r == null) continue;
                                        if (ri > 0) sb.Append(",");
                                        sb.Append("{\"minLevel\":").Append(r.MinimumLevel.ToString(CultureInfo.InvariantCulture));
                                        sb.Append(",\"maxLevel\":").Append(r.MaximumLevel.ToString(CultureInfo.InvariantCulture));
                                        sb.Append(",\"class\":").Append(Json.Str(r.Class.ToString()));
                                        sb.Append(",\"subrace\":").Append(Json.Str(r.Subrace.ToString()));
                                        sb.Append(",\"background\":").Append(Json.Str(r.Background.ToString()));
                                        sb.Append(",\"deity\":").Append(Json.Str(r.Deity.ToString()));
                                        sb.Append(",\"paladinOrder\":").Append(Json.Str(r.PaladinOrder.ToString()));
                                        sb.Append(",\"mustBePlayer\":").Append(Json.Bool(r.MustBePlayerCharacter));
                                        sb.Append(",\"notCondition\":").Append(Json.Bool(r.NotCondition));
                                        sb.Append(",\"note\":").Append(Json.Str(r.Note ?? ""));
                                        sb.Append("}");
                                    }
                                }
                                sb.Append("]}");
                            }
                        }
                    }
                    sb.Append("]}");
                }
                sb.Append("}}");
            }
            sb.Append("}}");

            string path = Path.Combine(_dir, "progression.json");
            File.WriteAllText(path, sb.ToString(), new UTF8Encoding(false));
            return "{\"ok\":true,\"path\":" + Json.Str(path) + ",\"bytes\":" + sb.Length + "}";
        }

        private static string SafeCategoryName(AbilityProgressionTable table, AbilityProgressionTable.CategoryFlag cat)
        {
            try { return table.GetCategoryName(cat) ?? ""; } catch { return ""; }
        }

        private CharacterStats FindTemplateForTable(string tableName)
        {
            // Prefer an active party member of the class; fall back to any live character.
            CharacterStats any = null;
            UnityEngine.Object[] all = Resources.FindObjectsOfTypeAll(typeof(CharacterStats));
            for (int i = 0; i < all.Length; i++)
            {
                CharacterStats st = all[i] as CharacterStats;
                if (st == null) continue;
                if (!st.gameObject.scene.IsValid()) continue; // prefab asset
                if (PE_Paperdoll.IsObjectPaperdoll(st.gameObject)) continue;
                string n = st.gameObject.name;
                if (!(n.StartsWith("Player_") || n.StartsWith("Companion_"))) continue;
                if (any == null) any = st;
                if (string.Equals(st.CharacterClass.ToString(), tableName, StringComparison.OrdinalIgnoreCase)) return st;
            }
            return any;
        }

        // ------------------------------------------------------------------ helpers

        private static string[] SplitArgs(string s)
        {
            List<string> list = new List<string>();
            StringBuilder cur = new StringBuilder();
            bool inQuotes = false;
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (c == '"') { inQuotes = !inQuotes; continue; }
                if (!inQuotes && char.IsWhiteSpace(c))
                {
                    if (cur.Length > 0) { list.Add(cur.ToString()); cur.Length = 0; }
                    continue;
                }
                cur.Append(c);
            }
            if (cur.Length > 0) list.Add(cur.ToString());
            return list.ToArray();
        }

        // Harmony postfix: companion Base attributes are overwritten from the prefab
        // inside CharacterStats.Restored() on every load; re-apply ideal values.
        [HarmonyPatch(typeof(CharacterStats), "Restored")]
        public static class CharacterStatsRestoredPatch
        {
            private static void Postfix(CharacterStats __instance)
            {
                BridgePlugin.ApplyIdealAttributes(__instance);
            }
        }

        private static class Json
        {
            public static string Bool(bool b) { return b ? "true" : "false"; }

            public static string Num(float f)
            {
                if (float.IsNaN(f) || float.IsInfinity(f)) return "0";
                return f.ToString("0.###", CultureInfo.InvariantCulture);
            }

            public static string Str(string s)
            {
                if (s == null) return "null";
                StringBuilder sb = new StringBuilder(s.Length + 2);
                sb.Append('"');
                for (int i = 0; i < s.Length; i++)
                {
                    char c = s[i];
                    switch (c)
                    {
                        case '"': sb.Append("\\\""); break;
                        case '\\': sb.Append("\\\\"); break;
                        case '\b': sb.Append("\\b"); break;
                        case '\f': sb.Append("\\f"); break;
                        case '\n': sb.Append("\\n"); break;
                        case '\r': sb.Append("\\r"); break;
                        case '\t': sb.Append("\\t"); break;
                        default:
                            if (c < 32) sb.Append("\\u").Append(((int)c).ToString("x4", CultureInfo.InvariantCulture));
                            else sb.Append(c);
                            break;
                    }
                }
                sb.Append('"');
                return sb.ToString();
            }
        }
    }
}
