using System;
using HarmonyLib;

namespace CasualtiesCheatPanel
{
	// Token: 0x02000007 RID: 7
	[HarmonyPatch]
	internal static class OneHitKillPatch
	{
		// Token: 0x06000038 RID: 56 RVA: 0x00003BB9 File Offset: 0x00001DB9
		[HarmonyPatch(typeof(BuildingEntity), "set_health")]
		[HarmonyPrefix]
		private static void SetHealthPrefix(BuildingEntity __instance, ref float value)
		{
			if (!CheatState.OneHitKill || !CheatState.IsEnemy(__instance))
			{
				return;
			}
			if (value >= __instance.health)
			{
				return;
			}
			value = 0f;
		}
	}
}
