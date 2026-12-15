using System;
using HarmonyLib;

namespace CasualtiesCheatPanel
{
	// Token: 0x02000006 RID: 6
	[HarmonyPatch]
	internal static class BulletDamagePatch
	{
		// Token: 0x06000037 RID: 55 RVA: 0x00003BA1 File Offset: 0x00001DA1
		[HarmonyPatch(typeof(TurretScript), "Shoot")]
		[HarmonyPrefix]
		private static void ShootPrefix(FireInfo info)
		{
			if (!CheatState.GodMode || info == null)
			{
				return;
			}
			info.playerDamageMultiplier = 0f;
		}
	}
}
