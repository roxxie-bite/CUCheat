using System;
using System.Collections.Generic;
using HarmonyLib;

namespace CasualtiesCheatPanel
{
	// Token: 0x02000004 RID: 4
	[HarmonyPatch]
	internal static class CraftPatch
	{
		// Token: 0x06000034 RID: 52 RVA: 0x00003B2E File Offset: 0x00001D2E
		[HarmonyPatch(typeof(RecipeItem), "UseItem")]
		[HarmonyPrefix]
		private static bool UseItemPrefix()
		{
			return !CraftPatch.Enabled;
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00003B38 File Offset: 0x00001D38
		[HarmonyPatch(typeof(Recipe), "GetItemsForRecipe")]
		[HarmonyPostfix]
		private static void GetItemsPostfix(Recipe __instance, ref List<Item> __result)
		{
			if (!CraftPatch.Enabled || __result != null)
			{
				return;
			}
			if (__instance == null || __instance.items == null)
			{
				return;
			}
			List<Item> list = new List<Item>(__instance.items.Count);
			for (int i = 0; i < __instance.items.Count; i++)
			{
				list.Add(null);
			}
			__result = list;
		}

		// Token: 0x0400000F RID: 15
		internal static bool Enabled;
	}
}
