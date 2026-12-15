using System;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace CasualtiesCheatPanel
{
	// Token: 0x0200000A RID: 10
	[BepInPlugin("el.casualties.cheatpanel", "Casualties Cheat Panel", "1.2.0")]
	public class CheatPanelPlugin : BaseUnityPlugin
	{
		// Token: 0x06000046 RID: 70 RVA: 0x000040CC File Offset: 0x000022CC
		private void Awake()
		{
			CheatPanelPlugin.Log = base.Logger;
			HotkeySettings.Initialize();
			L.Initialize();
			SaveSlots.Initialize();
			try
			{
				new Harmony("el.casualties.cheatpanel").PatchAll();
				base.Logger.LogInfo("Harmony patches applied");
			}
			catch (Exception ex)
			{
				ManualLogSource logger = base.Logger;
				string text = "Harmony patch failed: ";
				Exception ex2 = ex;
				logger.LogError(text + ((ex2 != null) ? ex2.ToString() : null));
			}
			GameObject gameObject = new GameObject("CasualtiesCheatPanelHost");
			Object.DontDestroyOnLoad(gameObject);
			gameObject.hideFlags = 61;
			gameObject.AddComponent<PanelBehaviour>();
			base.Logger.LogInfo(string.Format("Casualties Cheat Panel {0} loaded. Lang={1} Panel={2} / QuickSave={3} / QuickLoad={4} / Teleport={5}", new object[]
			{
				"1.2.0",
				L.English ? "en" : "zh",
				HotkeySettings.Panel,
				HotkeySettings.QuickSave,
				HotkeySettings.QuickLoad,
				HotkeySettings.Teleport
			}));
		}

		// Token: 0x04000021 RID: 33
		public const string Guid = "el.casualties.cheatpanel";

		// Token: 0x04000022 RID: 34
		public const string Name = "Casualties Cheat Panel";

		// Token: 0x04000023 RID: 35
		public const string Version = "1.2.0";

		// Token: 0x04000024 RID: 36
		internal static ManualLogSource Log;
	}
}
