using System;
using System.IO;
using BepInEx;
using BepInEx.Configuration;
using UnityEngine;

namespace CasualtiesCheatPanel
{
        // Token: 0x02000008 RID: 8
        internal static class HotkeySettings
        {
                // Token: 0x17000006 RID: 6
                // (get) Token: 0x06000039 RID: 57 RVA: 0x00003BDD File Offset: 0x00001DDD
                internal static ConfigFile Config
                {
                        get
                        {
                                return HotkeySettings._config;
                        }
                }

                // Token: 0x0600003A RID: 58 RVA: 0x00003BE4 File Offset: 0x00001DE4
                internal static void Initialize()
                {
                        HotkeySettings._entries = new ConfigEntry<string>[4];
                        try
                        {
                                HotkeySettings._config = new ConfigFile(Path.Combine(Paths.ConfigPath, "CasualtiesCheatPanel.cfg"), true);
                                for (int i = 0; i < 4; i++)
                                {
                                        HotkeySettings._entries[i] = HotkeySettings._config.Bind<string>("Hotkeys", HotkeySettings.KeyFor(i), HotkeySettings.Defaults[i].ToString(), string.Concat(new string[]
                                        {
                                                HotkeySettings.NamesZh[i],
                                                " / ",
                                                HotkeySettings.NamesEn[i],
                                                "（默认 / default ",
                                                HotkeySettings.Defaults[i].ToString(),
                                                "）"
                                        }));
                                }
                                HotkeySettings.Panel = HotkeySettings.Parse(HotkeySettings._entries[0].Value, HotkeySettings.Defaults[0]);
                                HotkeySettings.QuickSave = HotkeySettings.Parse(HotkeySettings._entries[1].Value, HotkeySettings.Defaults[1]);
                                HotkeySettings.QuickLoad = HotkeySettings.Parse(HotkeySettings._entries[2].Value, HotkeySettings.Defaults[2]);
                                HotkeySettings.Teleport = HotkeySettings.Parse(HotkeySettings._entries[3].Value, HotkeySettings.Defaults[3]);
                        }
                        catch (Exception ex)
                        {
                                CheatPanelPlugin.Log.LogWarning("快捷键配置读取失败，使用默认值：" + ex.Message);
                        }
                }

                // Token: 0x0600003B RID: 59 RVA: 0x00003D5C File Offset: 0x00001F5C
                internal static string NameOf(int index)
                {
                        if (index < 0 || index >= 4)
                        {
                                return "?";
                        }
                        if (L.Russian)
                        {
                                return HotkeySettings.NamesRu[index];
                        }
                        if (!L.English)
                        {
                                return HotkeySettings.NamesZh[index];
                        }
                        return HotkeySettings.NamesEn[index];
                }

                // Token: 0x0600003C RID: 60 RVA: 0x00003D82 File Offset: 0x00001F82
                internal static KeyCode KeyOf(int index)
                {
                        switch (index)
                        {
                        case 0:
                                return HotkeySettings.Panel;
                        case 1:
                                return HotkeySettings.QuickSave;
                        case 2:
                                return HotkeySettings.QuickLoad;
                        case 3:
                                return HotkeySettings.Teleport;
                        default:
                                return 0;
                        }
                }

                // Token: 0x0600003D RID: 61 RVA: 0x00003DB8 File Offset: 0x00001FB8
                internal static void Set(int index, KeyCode key)
                {
                        switch (index)
                        {
                        case 0:
                                HotkeySettings.Panel = key;
                                break;
                        case 1:
                                HotkeySettings.QuickSave = key;
                                break;
                        case 2:
                                HotkeySettings.QuickLoad = key;
                                break;
                        case 3:
                                HotkeySettings.Teleport = key;
                                break;
                        default:
                                return;
                        }
                        try
                        {
                                if (HotkeySettings._entries != null && HotkeySettings._entries[index] != null)
                                {
                                        HotkeySettings._entries[index].Value = key.ToString();
                                        if (HotkeySettings._config != null)
                                        {
                                                HotkeySettings._config.Save();
                                        }
                                }
                        }
                        catch (Exception ex)
                        {
                                CheatPanelPlugin.Log.LogWarning("快捷键保存失败：" + ex.Message);
                        }
                }

                // Token: 0x0600003E RID: 62 RVA: 0x00003E64 File Offset: 0x00002064
                internal static void ResetToDefaults()
                {
                        for (int i = 0; i < 4; i++)
                        {
                                HotkeySettings.Set(i, HotkeySettings.Defaults[i]);
                        }
                }

                // Token: 0x0600003F RID: 63 RVA: 0x00003E8A File Offset: 0x0000208A
                private static string KeyFor(int index)
                {
                        switch (index)
                        {
                        case 0:
                                return "Panel";
                        case 1:
                                return "QuickSave";
                        case 2:
                                return "QuickLoad";
                        default:
                                return "Teleport";
                        }
                }

                // Token: 0x06000040 RID: 64 RVA: 0x00003EB8 File Offset: 0x000020B8
                private static KeyCode Parse(string text, KeyCode fallback)
                {
                        KeyCode keyCode;
                        if (!string.IsNullOrEmpty(text) && Enum.TryParse<KeyCode>(text.Trim(), true, out keyCode) && keyCode != null)
                        {
                                return keyCode;
                        }
                        return fallback;
                }

                // Token: 0x06000041 RID: 65 RVA: 0x00003EE4 File Offset: 0x000020E4
                // Note: this type is marked as 'beforefieldinit'.
                static HotkeySettings()
                {
                        // NOTE: the decompiled source used a fieldof(<PrivateImplementationDetails>...) initializer
                        // that is not valid C#. The default keys below are a best guess - check the
                        // "default" text in BepInEx\config\CasualtiesCheatPanel.cfg and adjust to your original build.
                        HotkeySettings.Defaults = new KeyCode[] { KeyCode.F1, KeyCode.F5, KeyCode.F9, KeyCode.T };
                        HotkeySettings.NamesZh = new string[] { "面板开关", "快速存档", "快速读取", "传送到鼠标" };
                        HotkeySettings.NamesEn = new string[] { "Panel", "Quick Save", "Quick Load", "Teleport" };
                        HotkeySettings.NamesRu = new string[] { "Панель", "Быстрое сохранение", "Быстрая загрузка", "Телепорт к курсору" };
                        HotkeySettings.Panel = HotkeySettings.Defaults[0];
                        HotkeySettings.QuickSave = HotkeySettings.Defaults[1];
                        HotkeySettings.QuickLoad = HotkeySettings.Defaults[2];
                        HotkeySettings.Teleport = HotkeySettings.Defaults[3];
                }

                // Token: 0x04000010 RID: 16
                internal const int PanelIndex = 0;

                // Token: 0x04000011 RID: 17
                internal const int QuickSaveIndex = 1;

                // Token: 0x04000012 RID: 18
                internal const int QuickLoadIndex = 2;

                // Token: 0x04000013 RID: 19
                internal const int TeleportIndex = 3;

                // Token: 0x04000014 RID: 20
                internal const int Count = 4;

                // Token: 0x04000015 RID: 21
                private static readonly KeyCode[] Defaults;

                // Token: 0x04000016 RID: 22
                private static readonly string[] NamesZh;

                // Token: 0x04000017 RID: 23
                private static readonly string[] NamesEn;

                private static readonly string[] NamesRu;

                // Token: 0x04000018 RID: 24
                private static ConfigFile _config;

                // Token: 0x04000019 RID: 25
                private static ConfigEntry<string>[] _entries;

                // Token: 0x0400001A RID: 26
                internal static KeyCode Panel;

                // Token: 0x0400001B RID: 27
                internal static KeyCode QuickSave;

                // Token: 0x0400001C RID: 28
                internal static KeyCode QuickLoad;

                // Token: 0x0400001D RID: 29
                internal static KeyCode Teleport;
        }
}
