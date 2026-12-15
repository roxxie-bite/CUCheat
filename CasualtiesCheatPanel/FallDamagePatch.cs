using System;
using HarmonyLib;

namespace CasualtiesCheatPanel
{
	// Token: 0x02000005 RID: 5
	[HarmonyPatch]
	internal static class FallDamagePatch
	{
		// Token: 0x06000036 RID: 54 RVA: 0x00003B8E File Offset: 0x00001D8E
		[HarmonyPatch(typeof(Limb), "ImpactDamage")]
		[HarmonyPrefix]
		private static bool ImpactDamagePrefix()
		{
			return !CheatState.GodMode && !CheatState.NoFallDamage;
		}
	}
}
