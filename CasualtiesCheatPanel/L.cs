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
					L.English = false;
				}
				else
				{
					L._entry = L._config.Bind<string>("General", "Language", "zh", "UI language: zh (Chinese) / en (English). 界面语言：zh 中文 / en 英文");
					L.English = (L._entry.Value ?? "zh").Trim().ToLowerInvariant() == "en";
				}
			}
			catch (Exception ex)
			{
				L.English = false;
				CheatPanelPlugin.Log.LogWarning("语言配置读取失败，使用中文：" + ex.Message);
			}
		}

		// Token: 0x06000043 RID: 67 RVA: 0x0000403C File Offset: 0x0000223C
		internal static string T(string zh, string en)
		{
			if (!L.English)
			{
				return zh;
			}
			return en;
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00004048 File Offset: 0x00002248
		internal static void Toggle()
		{
			L.SetLanguage(!L.English);
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00004058 File Offset: 0x00002258
		internal static void SetLanguage(bool english)
		{
			L.English = english;
			try
			{
				if (L._entry != null)
				{
					L._entry.Value = (english ? "en" : "zh");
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

		// Token: 0x0400001F RID: 31
		private static ConfigFile _config;

		// Token: 0x04000020 RID: 32
		private static ConfigEntry<string> _entry;
	}
}
