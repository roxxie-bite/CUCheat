using System;
using BepInEx.Configuration;

namespace CasualtiesCheatPanel
{
        // Token: 0x02000009 RID: 9
        internal static class L
        {
                // Token: 0x06000042 RID: 66 RVA: 0x00003F90 File Offset: 0x00002190
                internal static void Initialize()
                {
                        try
                        {
                                L._config = HotkeySettings.Config;
                                if (L._config == null)
                                {
                                        L.ApplyCode("zh");
                                }
                                else
                                {
                                        L._entry = L._config.Bind<string>("General", "Language", "zh", "UI language: zh (Chinese) / en (English) / ru (Russian). 界面语言：zh 中文 / en 英文 / ru 俄语");
                                        L.ApplyCode((L._entry.Value ?? "zh").Trim().ToLowerInvariant());
                                }
                        }
                        catch (Exception ex)
                        {
                                L.ApplyCode("zh");
                                CheatPanelPlugin.Log.LogWarning("语言配置读取失败，使用中文：" + ex.Message);
                        }
                }

                // Token: 0x06000043 RID: 67 RVA: 0x0000403C File Offset: 0x0000223C
                internal static string T(string zh, string en)
                {
                        if (L.Russian)
                        {
                                string ru;
                                if (Ru.TryGet(en, out ru))
                                {
                                        return ru;
                                }
                                return en;
                        }
                        if (!L.English)
                        {
                                return zh;
                        }
                        return en;
                }

                // Token: 0x06000044 RID: 68 RVA: 0x00004048 File Offset: 0x00002248
                internal static void Toggle()
                {
                        // zh -> en -> ru -> zh
                        if (!L.English && !L.Russian)
                        {
                                L.SetCode("en");
                        }
                        else if (L.English)
                        {
                                L.SetCode("ru");
                        }
                        else
                        {
                                L.SetCode("zh");
                        }
                }

                // Label for the language button in the title bar (shows the NEXT language).
                internal static string NextLanguageName()
                {
                        if (!L.English && !L.Russian)
                        {
                                return "English";
                        }
                        if (L.English)
                        {
                                return "Русский";
                        }
                        return "中文";
                }

                // Hint line in the Settings tab.
                internal static string LanguageHint()
                {
                        if (L.Russian)
                        {
                                return "Текущий язык: русский. Нажмите кнопку справа в заголовке, чтобы переключить язык (中文 / English / Русский).";
                        }
                        if (L.English)
                        {
                                return "Current: English. Click the button in the title bar to switch language (中文 / Русский).";
                        }
                        return "当前：中文。点击标题栏右侧的按钮切换语言（English / Русский）。";
                }

                private static void ApplyCode(string code)
                {
                        if (code == "en")
                        {
                                L.Code = "en";
                                L.English = true;
                                L.Russian = false;
                        }
                        else if (code == "ru")
                        {
                                L.Code = "ru";
                                L.English = false;
                                L.Russian = true;
                        }
                        else
                        {
                                L.Code = "zh";
                                L.English = false;
                                L.Russian = false;
                        }
                }

                private static void SetCode(string code)
                {
                        L.ApplyCode(code);
                        try
                        {
                                if (L._entry != null)
                                {
                                        L._entry.Value = code;
                                        if (L._config != null)
                                        {
                                                L._config.Save();
                                        }
                                }
                        }
                        catch (Exception ex)
                        {
                                CheatPanelPlugin.Log.LogWarning("语言配置保存失败：" + ex.Message);
                        }
                }

                // Token: 0x0400001E RID: 30
                internal static bool English;

                internal static bool Russian;

                internal static string Code = "zh";

                // Token: 0x0400001F RID: 31
                private static ConfigFile _config;

                // Token: 0x04000020 RID: 32
                private static ConfigEntry<string> _entry;
        }
}
