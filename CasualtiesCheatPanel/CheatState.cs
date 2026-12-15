using System;
using System.Collections.Generic;
using UnityEngine;

namespace CasualtiesCheatPanel
{
	// Token: 0x02000002 RID: 2
	internal static class CheatState
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		internal static bool IsEnemy(BuildingEntity entity)
		{
			if (entity == null)
			{
				return false;
			}
			if (entity.GetComponent<TraderScript>() != null)
			{
				return false;
			}
			if (entity.animal)
			{
				return true;
			}
			foreach (MonoBehaviour monoBehaviour in entity.GetComponents<MonoBehaviour>())
			{
				if (monoBehaviour != null && CheatState.AiTypeNames.Contains(monoBehaviour.GetType().Name))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000020C0 File Offset: 0x000002C0
		internal static void Tick()
		{
			Body playerBody = GameApi.PlayerBody;
			if (playerBody == null)
			{
				return;
			}
			try
			{
				if (CheatState.GodMode)
				{
					CheatState.ApplyGodMode(playerBody);
				}
				if (CheatState.SurvivalLock)
				{
					playerBody.hunger = 100f;
					playerBody.thirst = 100f;
					playerBody.stamina = 100f;
					playerBody.energy = 100f;
				}
				if (CheatState.FreezeEnemies)
				{
					CheatState.ZeroFrozenVelocities();
					if (Time.unscaledTime >= CheatState._nextScan)
					{
						CheatState._nextScan = Time.unscaledTime + 0.5f;
						CheatState.ScanAndFreeze();
					}
				}
				if (CheatState.SpeedLock)
				{
					CheatState.KeepSpeed();
				}
			}
			catch (Exception ex)
			{
				CheatPanelPlugin.Log.LogWarning("CheatState.Tick 异常：" + ex.Message);
			}
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002188 File Offset: 0x00000388
		internal static void ApplySpeed()
		{
			PlayerCamera main = PlayerCamera.main;
			if (main == null)
			{
				return;
			}
			try
			{
				main.SetTimeScale(CheatState.Speed, false, true);
				CheatPanelPlugin.Log.LogInfo(string.Concat(new string[]
				{
					"Game speed set to ",
					CheatState.Speed.ToString(),
					" (timeScale=",
					Time.timeScale.ToString(),
					")"
				}));
			}
			catch (Exception ex)
			{
				CheatPanelPlugin.Log.LogWarning("切换游戏速度失败：" + ex.Message);
			}
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002234 File Offset: 0x00000434
		private static void KeepSpeed()
		{
			PlayerCamera main = PlayerCamera.main;
			if (main == null || CheatState.Speed == null)
			{
				return;
			}
			if (main.didDeathScreen || main.selfDestructActive)
			{
				return;
			}
			if (main.curTimeScale != null)
			{
				return;
			}
			main.SetTimeScale(CheatState.Speed, false, true);
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002280 File Offset: 0x00000480
		private static void ApplyGodMode(Body body)
		{
			Limb[] limbs = body.limbs;
			if (limbs != null)
			{
				foreach (Limb limb in limbs)
				{
					if (!(limb == null) && !limb.dismembered)
					{
						limb.Heal();
						limb.broken = false;
						limb.dislocated = false;
					}
				}
			}
			body.brainHealth = 100f;
			body.bloodVolume = 100f;
			body.bloodOxygen = 100f;
			body.bloodPressure = 120f;
			body.heartRate = 70f;
			body.respiratoryRate = 100f;
			body.bloodVesselSize = 1f;
			body.bloodViscosity = 0f;
			body.consciousness = 100f;
			body.internalBleeding = 0f;
			body.shock = 0f;
			body.septicShock = 0f;
			body.painShock = 0f;
			body.averagePain = 0f;
			body.temperature = 37f;
			body.sicknessAmount = 0f;
			body.radiationSickness = 0f;
			body.strokeAmount = 0f;
			body.hemothorax = 0f;
			body.barotrauma = 0f;
			body.venomCurrent = 0f;
			body.venomTotal = 0f;
			body.traumaAmount = 0f;
			body.hearingLoss = 0f;
			body.hasPulmonaryEmbolism = false;
			body.fibrillationProgress = 0f;
			body.fibrillationForced = false;
			body.breathing = true;
			body.eyePanicTime = 0f;
			body.eyeScareTime = 0f;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x0000240C File Offset: 0x0000060C
		internal static void SetFreezeEnemies(bool enabled)
		{
			CheatState.FreezeEnemies = enabled;
			if (enabled)
			{
				CheatState.ScanAndFreeze();
				return;
			}
			CheatState.RestoreFrozen();
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002424 File Offset: 0x00000624
		private static void ScanAndFreeze()
		{
			foreach (BuildingEntity buildingEntity in Object.FindObjectsOfType<BuildingEntity>())
			{
				if (CheatState.IsEnemy(buildingEntity))
				{
					foreach (MonoBehaviour monoBehaviour in buildingEntity.GetComponents<MonoBehaviour>())
					{
						if (!(monoBehaviour == null) && !(monoBehaviour == buildingEntity) && CheatState.AiTypeNames.Contains(monoBehaviour.GetType().Name) && monoBehaviour.enabled)
						{
							monoBehaviour.enabled = false;
							CheatState.FrozenScripts.Add(monoBehaviour);
						}
					}
					Rigidbody2D component = buildingEntity.GetComponent<Rigidbody2D>();
					if (component != null && component.bodyType == null && !CheatState.FrozenBodies.Contains(component))
					{
						CheatState.FrozenBodies.Add(component);
					}
				}
			}
			CheatState.FrozenScripts.RemoveAll((MonoBehaviour s) => s == null);
			CheatState.FrozenBodies.RemoveAll((Rigidbody2D b) => b == null);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x0000254C File Offset: 0x0000074C
		private static void ZeroFrozenVelocities()
		{
			for (int i = 0; i < CheatState.FrozenBodies.Count; i++)
			{
				Rigidbody2D rigidbody2D = CheatState.FrozenBodies[i];
				if (!(rigidbody2D == null))
				{
					rigidbody2D.velocity = Vector2.zero;
					rigidbody2D.angularVelocity = 0f;
				}
			}
		}

		// Token: 0x06000009 RID: 9 RVA: 0x0000259C File Offset: 0x0000079C
		private static void RestoreFrozen()
		{
			for (int i = 0; i < CheatState.FrozenScripts.Count; i++)
			{
				MonoBehaviour monoBehaviour = CheatState.FrozenScripts[i];
				if (monoBehaviour != null)
				{
					monoBehaviour.enabled = true;
				}
			}
			CheatState.FrozenScripts.Clear();
			CheatState.FrozenBodies.Clear();
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000025EE File Offset: 0x000007EE
		internal static void Reset()
		{
			CheatState.RestoreFrozen();
			CheatState.FreezeEnemies = false;
		}

		// Token: 0x04000001 RID: 1
		internal static bool GodMode;

		// Token: 0x04000002 RID: 2
		internal static bool NoFallDamage;

		// Token: 0x04000003 RID: 3
		internal static bool SurvivalLock;

		// Token: 0x04000004 RID: 4
		internal static bool FreezeEnemies;

		// Token: 0x04000005 RID: 5
		internal static bool OneHitKill;

		// Token: 0x04000006 RID: 6
		internal static PlayerCamera.SpeedType Speed = 0;

		// Token: 0x04000007 RID: 7
		internal static bool SpeedLock;

		// Token: 0x04000008 RID: 8
		private static readonly HashSet<string> AiTypeNames = new HashSet<string>(StringComparer.Ordinal)
		{
			"GuardScript", "CrystalEnemy", "TurretScript", "CeilingTurret", "SpiderHandler", "ElderThornbackBehaviour", "LaserDroneScript", "ScrapEaterScript", "PusSackScript", "BloodSuckerScript",
			"XalorisScript"
		};

		// Token: 0x04000009 RID: 9
		private static readonly List<MonoBehaviour> FrozenScripts = new List<MonoBehaviour>();

		// Token: 0x0400000A RID: 10
		private static readonly List<Rigidbody2D> FrozenBodies = new List<Rigidbody2D>();

		// Token: 0x0400000B RID: 11
		private static float _nextScan;
	}
}
