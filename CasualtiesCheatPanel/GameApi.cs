using System;
using System.Collections.Generic;
using System.Linq;
using BepInEx.Logging;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CasualtiesCheatPanel
{
	// Token: 0x02000003 RID: 3
	internal static class GameApi
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600000C RID: 12 RVA: 0x000026B8 File Offset: 0x000008B8
		internal static Body PlayerBody
		{
			get
			{
				PlayerCamera main = PlayerCamera.main;
				if (!(main != null))
				{
					return null;
				}
				return main.body;
			}
		}

		// Token: 0x0600000D RID: 13 RVA: 0x000026DC File Offset: 0x000008DC
		internal static bool InRun()
		{
			return GameApi.PlayerBody != null && WorldGeneration.world != null;
		}

		// Token: 0x0600000E RID: 14 RVA: 0x000026F8 File Offset: 0x000008F8
		internal static bool Heal(out string message)
		{
			Body playerBody = GameApi.PlayerBody;
			if (playerBody == null)
			{
				message = L.T("尚未进入游戏", "Not in game");
				return false;
			}
			playerBody.Heal(false);
			GameApi.Coagulate();
			message = L.T("已完全治愈（肢体已重接）", "Fully healed (limbs reattached)");
			return true;
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002748 File Offset: 0x00000948
		internal static void Coagulate()
		{
			Body playerBody = GameApi.PlayerBody;
			if (playerBody == null)
			{
				return;
			}
			Limb[] limbs = playerBody.limbs;
			if (limbs != null)
			{
				for (int i = 0; i < limbs.Length; i++)
				{
					if (limbs[i] != null)
					{
						limbs[i].bleedAmount = 0f;
					}
				}
			}
			playerBody.internalBleeding = 0f;
		}

		// Token: 0x06000010 RID: 16 RVA: 0x000027A0 File Offset: 0x000009A0
		internal static bool RefillNeeds(out string message)
		{
			Body playerBody = GameApi.PlayerBody;
			if (playerBody == null)
			{
				message = L.T("尚未进入游戏", "Not in game");
				return false;
			}
			playerBody.hunger = 100f;
			playerBody.thirst = 100f;
			playerBody.stamina = 100f;
			playerBody.energy = 100f;
			playerBody.bloodVolume = 100f;
			playerBody.consciousness = 100f;
			message = L.T("饥饿/口渴/体力/血液已补满", "Hunger, thirst, stamina and blood refilled");
			return true;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002824 File Offset: 0x00000A24
		internal static List<string> GunIds()
		{
			Dictionary<string, ItemInfo> globalItems = Item.GlobalItems;
			if (globalItems == null)
			{
				return new List<string>();
			}
			return (from kv in globalItems
				where GameApi.HasTag(kv.Value, "gun")
				select kv.Key).OrderBy<string, string>((string k) => k, StringComparer.OrdinalIgnoreCase).ToList<string>();
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000012 RID: 18 RVA: 0x000028B8 File Offset: 0x00000AB8
		internal static Skills PlayerSkills
		{
			get
			{
				Body playerBody = GameApi.PlayerBody;
				if (!(playerBody != null))
				{
					return null;
				}
				return playerBody.skills;
			}
		}

		// Token: 0x06000013 RID: 19 RVA: 0x000028DC File Offset: 0x00000ADC
		internal static bool SetSkill(int index, int value, out string message)
		{
			Body playerBody = GameApi.PlayerBody;
			if (playerBody == null || playerBody.skills == null)
			{
				message = L.T("尚未进入游戏", "Not in game");
				return false;
			}
			value = Mathf.Clamp(value, 0, 50);
			string text;
			switch (index)
			{
			case 0:
				playerBody.skills.STR = value;
				text = L.T("力量", "STR");
				break;
			case 1:
				playerBody.skills.RES = value;
				text = L.T("耐力", "RES");
				break;
			case 2:
				playerBody.skills.INT = value;
				text = L.T("智力", "INT");
				break;
			default:
				message = L.T("无效的属性编号", "Invalid skill index");
				return false;
			}
			playerBody.skills.UpdateExpBoundaries();
			message = string.Format(L.T("{0} 已设为 {1}", "{0} set to {1}"), text, value);
			return true;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000029C8 File Offset: 0x00000BC8
		internal static bool MaxAllSkills(int value, out string message)
		{
			Body playerBody = GameApi.PlayerBody;
			if (playerBody == null || playerBody.skills == null)
			{
				message = L.T("尚未进入游戏", "Not in game");
				return false;
			}
			value = Mathf.Clamp(value, 0, 50);
			playerBody.skills.STR = value;
			playerBody.skills.RES = value;
			playerBody.skills.INT = value;
			playerBody.skills.UpdateExpBoundaries();
			message = string.Format(L.T("力量 / 耐力 / 智力 全部设为 {0}", "STR / RES / INT all set to {0}"), value);
			return true;
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000015 RID: 21 RVA: 0x00002A56 File Offset: 0x00000C56
		internal static bool CraftFreeEnabled
		{
			get
			{
				return CraftPatch.Enabled;
			}
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002A5D File Offset: 0x00000C5D
		internal static bool ToggleCraftFree(out string message)
		{
			CraftPatch.Enabled = !CraftPatch.Enabled;
			message = (CraftPatch.Enabled ? L.T("无条件制作已开启（不需要材料，也不消耗材料）", "Free crafting ON (no materials needed, none consumed)") : L.T("无条件制作已关闭", "Free crafting OFF"));
			return true;
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002A98 File Offset: 0x00000C98
		internal static void FreezeBody()
		{
			Body playerBody = GameApi.PlayerBody;
			if (playerBody == null || playerBody.rb == null)
			{
				return;
			}
			GameApi._frozenBody = playerBody.rb;
			GameApi._frozenBody.velocity = Vector2.zero;
			GameApi._frozenBody.simulated = false;
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002AE8 File Offset: 0x00000CE8
		internal static void UnfreezeBody()
		{
			if (GameApi._frozenBody == null)
			{
				return;
			}
			try
			{
				GameApi._frozenBody.velocity = Vector2.zero;
				GameApi._frozenBody.simulated = true;
			}
			catch
			{
			}
			GameApi._frozenBody = null;
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000019 RID: 25 RVA: 0x00002B3C File Offset: 0x00000D3C
		internal static bool IsFrozen
		{
			get
			{
				return GameApi._frozenBody != null;
			}
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002B4C File Offset: 0x00000D4C
		internal static List<string> ArmorIds()
		{
			Dictionary<string, ItemInfo> globalItems = Item.GlobalItems;
			if (globalItems == null)
			{
				return new List<string>();
			}
			return (from kv in globalItems
				where kv.Value != null && kv.Value.wearable && kv.Value.wearableArmor > 0f
				select kv.Key).OrderBy<string, string>((string k) => k, StringComparer.OrdinalIgnoreCase).ToList<string>();
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002BE0 File Offset: 0x00000DE0
		internal static bool UnlockAll(out string message)
		{
			int num = 0;
			int num2 = 0;
			bool flag;
			try
			{
				List<Recipe> recipes = Recipes.recipes;
				if (recipes != null)
				{
					for (int i = 0; i < recipes.Count; i++)
					{
						Recipe recipe = recipes[i];
						if (recipe != null)
						{
							if (!recipe.hasMadeBefore)
							{
								recipe.hasMadeBefore = true;
								num++;
							}
							recipe.specialKnown = true;
						}
					}
				}
				for (int j = 0; j < 10; j++)
				{
					string text = "wonchar" + j.ToString();
					if (PlayerPrefs.GetInt(text, 0) == 0)
					{
						num2++;
					}
					PlayerPrefs.SetInt(text, 1);
				}
				PlayerPrefs.SetInt("didbasiccourse", 1);
				PlayerPrefs.Save();
				message = string.Format(L.T("配方解锁 {0} 条，角色解锁 {1} 个（角色需回主菜单生效）", "Unlocked {0} recipes and {1} characters (characters appear after returning to the main menu)"), num, num2);
				flag = true;
			}
			catch (Exception ex)
			{
				message = L.T("解锁失败：", "Unlock failed: ") + ex.Message;
				flag = false;
			}
			return flag;
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00002CD8 File Offset: 0x00000ED8
		internal static bool NoclipEnabled
		{
			get
			{
				return GameApi._noclip;
			}
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002CE0 File Offset: 0x00000EE0
		internal static bool ToggleNoclip(out string message)
		{
			Body playerBody = GameApi.PlayerBody;
			if (playerBody == null)
			{
				message = L.T("尚未进入游戏", "Not in game");
				return false;
			}
			GameApi._noclip = !GameApi._noclip;
			GameApi._noclipPosition = playerBody.transform.position;
			if (playerBody.rb != null)
			{
				playerBody.rb.simulated = !GameApi._noclip;
				if (GameApi._noclip)
				{
					playerBody.rb.velocity = Vector2.zero;
				}
			}
			message = (GameApi._noclip ? L.T("穿墙已开启（Shift 加速）", "Noclip ON (hold Shift to speed up)") : L.T("穿墙已关闭", "Noclip OFF"));
			return true;
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002D90 File Offset: 0x00000F90
		internal static void ResetNoclip()
		{
			if (!GameApi._noclip)
			{
				return;
			}
			GameApi._noclip = false;
			Body playerBody = GameApi.PlayerBody;
			if (playerBody != null && playerBody.rb != null)
			{
				playerBody.rb.simulated = true;
			}
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002DD4 File Offset: 0x00000FD4
		internal static void UpdateNoclip()
		{
			if (!GameApi._noclip)
			{
				return;
			}
			Body playerBody = GameApi.PlayerBody;
			if (playerBody == null)
			{
				return;
			}
			GameApi._noclipPosition += playerBody.moveDir * Time.deltaTime * 20f * (Input.GetKey(304) ? 4f : 1f);
			playerBody.transform.position = GameApi._noclipPosition;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002E54 File Offset: 0x00001054
		internal static bool TeleportToMouse(out string message)
		{
			Body playerBody = GameApi.PlayerBody;
			if (playerBody == null || Camera.main == null)
			{
				message = L.T("尚未进入游戏", "Not in game");
				return false;
			}
			if (WorldGeneration.world == null)
			{
				message = L.T("世界尚未生成", "World is not generated yet");
				return false;
			}
			Vector2 vector = Camera.main.ScreenToWorldPoint(Input.mousePosition);
			vector = GameApi.FindFreeSpot(vector);
			Vector3 position = playerBody.transform.position;
			Vector3 vector2;
			vector2 = new Vector3(vector.x, vector.y, position.z);
			Vector3 vector3 = vector2 - position;
			playerBody.transform.position = vector2;
			Limb[] limbs = playerBody.limbs;
			if (limbs != null)
			{
				foreach (Limb limb in limbs)
				{
					if (limb != null)
					{
						limb.transform.position += vector3;
					}
				}
			}
			if (playerBody.rb != null)
			{
				playerBody.rb.velocity = Vector2.zero;
			}
			message = string.Format(L.T("已传送到 ({0:0.0}, {1:0.0})", "Teleported to ({0:0.0}, {1:0.0})"), vector2.x, vector2.y);
			return true;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002F9C File Offset: 0x0000119C
		private static Vector2 FindFreeSpot(Vector2 point)
		{
			try
			{
				Vector2Int vector2Int = WorldGeneration.world.WorldToBlockPos(point);
				for (int i = 0; i < 24; i++)
				{
					Vector2Int vector2Int2;
					vector2Int2 = new Vector2Int(vector2Int.x, vector2Int.y + i);
					if (WorldGeneration.world.GetBlock(vector2Int2) == 0)
					{
						return WorldGeneration.world.BlockToWorldPos(vector2Int2);
					}
				}
			}
			catch
			{
			}
			return point;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x0000300C File Offset: 0x0000120C
		internal static string ItemDisplayName(string id)
		{
			if (string.IsNullOrEmpty(id))
			{
				return string.Empty;
			}
			string item = Locale.GetItem(id);
			if (!string.IsNullOrEmpty(item))
			{
				return item;
			}
			return id;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00003039 File Offset: 0x00001239
		internal static List<string> ToolIds()
		{
			return GameApi.ItemIdsByCategory(new string[] { "tool" });
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00003050 File Offset: 0x00001250
		internal static List<int> BlueprintRecipeIndices()
		{
			List<int> list = new List<int>();
			if (Recipes.recipes == null)
			{
				return list;
			}
			for (int i = 0; i < Recipes.recipes.Count; i++)
			{
				Recipe recipe = Recipes.recipes[i];
				if (recipe != null && recipe.result != null)
				{
					list.Add(i);
				}
			}
			return list;
		}

		// Token: 0x06000025 RID: 37 RVA: 0x000030A0 File Offset: 0x000012A0
		internal static Recipe GetRecipe(int index)
		{
			if (Recipes.recipes == null || index < 0 || index >= Recipes.recipes.Count)
			{
				return null;
			}
			return Recipes.recipes[index];
		}

		// Token: 0x06000026 RID: 38 RVA: 0x000030C8 File Offset: 0x000012C8
		internal static bool GiveBlueprint(int recipeIndex, out string message)
		{
			Body playerBody = GameApi.PlayerBody;
			if (playerBody == null)
			{
				message = L.T("尚未进入游戏", "Not in game");
				return false;
			}
			GameObject gameObject;
			try
			{
				gameObject = Utils.Create("blueprint", playerBody.transform.position, 0f);
			}
			catch (Exception ex)
			{
				message = L.T("生成蓝图失败：", "Failed to spawn blueprint: ") + ex.Message;
				return false;
			}
			if (gameObject == null)
			{
				message = L.T("找不到蓝图资源", "Blueprint prefab not found");
				return false;
			}
			BlueprintScript component = gameObject.GetComponent<BlueprintScript>();
			if (component != null)
			{
				component.recipeIndex = recipeIndex;
			}
			Item component2 = gameObject.GetComponent<Item>();
			if (component2 != null)
			{
				component2.SetCondition(1f);
				playerBody.AutoPickUpItem(component2);
			}
			message = L.T("已获得蓝图", "Blueprint acquired");
			return true;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x000031B8 File Offset: 0x000013B8
		internal static List<string> ItemIdsByCategory(params string[] categories)
		{
			Dictionary<string, ItemInfo> globalItems = Item.GlobalItems;
			if (globalItems == null || categories == null || categories.Length == 0)
			{
				return new List<string>();
			}
			HashSet<string> wanted = new HashSet<string>(categories, StringComparer.OrdinalIgnoreCase);
			return (from kv in globalItems
				where kv.Value != null && !string.IsNullOrEmpty(kv.Value.category) && wanted.Contains(kv.Value.category)
				select kv.Key).OrderBy<string, string>((string k) => k, StringComparer.OrdinalIgnoreCase).ToList<string>();
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00003258 File Offset: 0x00001458
		internal static bool GiveItem(string itemId, out string message)
		{
			Body playerBody = GameApi.PlayerBody;
			if (playerBody == null)
			{
				message = L.T("尚未进入游戏", "Not in game");
				return false;
			}
			if (string.IsNullOrEmpty(itemId))
			{
				message = L.T("无效的物品 ID", "Invalid item ID");
				return false;
			}
			GameObject gameObject;
			try
			{
				gameObject = Utils.Create(itemId, playerBody.transform.position, 0f);
			}
			catch (Exception ex)
			{
				message = L.T("生成失败：", "Spawn failed: ") + ex.Message;
				return false;
			}
			if (gameObject == null)
			{
				message = L.T("找不到物品资源：", "Item prefab not found: ") + itemId;
				return false;
			}
			Item component = gameObject.GetComponent<Item>();
			if (component == null)
			{
				Object.Destroy(gameObject);
				message = itemId + L.T(" 不是可拾取物品", " is not a pickable item");
				return false;
			}
			component.SetCondition(1f);
			playerBody.AutoPickUpItem(component);
			message = L.T("已获得 ", "Acquired ") + itemId;
			return true;
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00003374 File Offset: 0x00001574
		private static bool HasTag(ItemInfo info, string tag)
		{
			if (info == null || string.IsNullOrEmpty(info.tags))
			{
				return false;
			}
			string[] array = info.tags.Split(new char[] { ',' });
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].Trim().Equals(tag, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600002A RID: 42 RVA: 0x000033CC File Offset: 0x000015CC
		internal static bool GiveGun(string itemId, out string message)
		{
			Body playerBody = GameApi.PlayerBody;
			if (playerBody == null)
			{
				message = L.T("尚未进入游戏", "Not in game");
				return false;
			}
			if (string.IsNullOrEmpty(itemId))
			{
				message = L.T("无效的物品 ID", "Invalid item ID");
				return false;
			}
			GameObject gameObject;
			try
			{
				gameObject = Utils.Create(itemId, playerBody.transform.position, 0f);
			}
			catch (Exception ex)
			{
				message = L.T("生成失败：", "Spawn failed: ") + ex.Message;
				return false;
			}
			if (gameObject == null)
			{
				message = L.T("找不到物品资源：", "Item prefab not found: ") + itemId;
				return false;
			}
			Item component = gameObject.GetComponent<Item>();
			if (component == null)
			{
				Object.Destroy(gameObject);
				message = itemId + L.T(" 不是可拾取物品", " is not a pickable item");
				return false;
			}
			component.SetCondition(1f);
			GunScript component2 = gameObject.GetComponent<GunScript>();
			if (component2 != null)
			{
				component2.hasMag = true;
				component2.roundsInMag = Mathf.Max(1, component2.magCapacity);
				component2.roundInChamber = 0;
				component2.racked = true;
			}
			playerBody.AutoPickUpItem(component);
			int num = 0;
			if (component2 != null)
			{
				num = GameApi.SupplyAmmo(playerBody, component2.ammoType, 30);
			}
			message = ((component2 != null) ? string.Concat(new string[]
			{
				L.T("已获得 ", "Acquired "),
				itemId,
				L.T("（弹匣已装满，另附 ", " (mag loaded, plus "),
				num.ToString(),
				L.T(" 发弹药）", " rounds)")
			}) : (L.T("已获得 ", "Acquired ") + itemId));
			return true;
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00003598 File Offset: 0x00001798
		internal static int SupplyAmmo(Body body, GunScript.AmmoType ammoType, int count)
		{
			string text;
			try
			{
				text = AmmoScript.AmmoTypeToItem(ammoType);
			}
			catch
			{
				return 0;
			}
			int num = 0;
			for (int i = 0; i < count; i++)
			{
				GameObject gameObject = Utils.Create(text, body.transform.position, 0f);
				if (gameObject == null)
				{
					break;
				}
				Item component = gameObject.GetComponent<Item>();
				if (component == null)
				{
					break;
				}
				component.SetCondition(1f);
				body.AutoPickUpItem(component);
				num++;
			}
			return num;
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00003628 File Offset: 0x00001828
		internal static bool MaxMood(out string message)
		{
			Body playerBody = GameApi.PlayerBody;
			if (playerBody == null)
			{
				message = L.T("尚未进入游戏", "Not in game");
				return false;
			}
			playerBody.happiness = 100f;
			playerBody.traumaAmount = 0f;
			playerBody.horrifiedLevel = 0f;
			playerBody.wetness = 0f;
			message = L.T("心情已拉满", "Mood maxed");
			return true;
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00003698 File Offset: 0x00001898
		internal static List<string> AllItemIds()
		{
			Dictionary<string, ItemInfo> globalItems = Item.GlobalItems;
			if (globalItems == null)
			{
				return new List<string>();
			}
			return globalItems.Keys.OrderBy<string, string>((string k) => k, StringComparer.OrdinalIgnoreCase).ToList<string>();
		}

		// Token: 0x0600002E RID: 46 RVA: 0x000036E8 File Offset: 0x000018E8
		internal static bool TryGetSpawnSpot(Vector2 worldPoint, out Vector2 spot, out string message)
		{
			spot = Vector2.zero;
			if (GameApi.PlayerBody == null || Camera.main == null)
			{
				message = L.T("尚未进入游戏", "Not in game");
				return false;
			}
			if (WorldGeneration.world == null)
			{
				message = L.T("世界尚未生成", "World is not generated yet");
				return false;
			}
			spot = GameApi.FindFreeSpot(worldPoint);
			message = string.Empty;
			return true;
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00003764 File Offset: 0x00001964
		internal static bool SpawnItemAtCursor(string itemId, Vector2 worldPoint, out string message)
		{
			if (string.IsNullOrEmpty(itemId))
			{
				message = L.T("请输入物品 ID", "Enter an item ID");
				return false;
			}
			Vector2 vector;
			if (!GameApi.TryGetSpawnSpot(worldPoint, out vector, out message))
			{
				return false;
			}
			if (Resources.Load<GameObject>(itemId) == null)
			{
				message = L.T("找不到物品：", "No such item: ") + itemId;
				return false;
			}
			bool flag;
			try
			{
				GameObject gameObject = Utils.Create(itemId, vector, 0f);
				Item item = ((gameObject != null) ? gameObject.GetComponent<Item>() : null);
				if (item == null)
				{
					if (gameObject != null)
					{
						Object.Destroy(gameObject);
					}
					message = itemId + L.T(" 不是可拾取物品，请改用实体生成", " is not a pickable item — use the entity spawner");
					flag = false;
				}
				else
				{
					item.SetCondition(1f);
					ManualLogSource log = CheatPanelPlugin.Log;
					string text = "Spawned item ";
					string text2 = " at ";
					Vector2 vector2 = vector;
					log.LogInfo(text + itemId + text2 + vector2.ToString());
					message = L.T("已在鼠标处生成 ", "Spawned ") + itemId;
					flag = true;
				}
			}
			catch (Exception ex)
			{
				message = L.T("生成失败：", "Spawn failed: ") + ex.Message;
				flag = false;
			}
			return flag;
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00003898 File Offset: 0x00001A98
		internal static bool SpawnPrefabAtCursor(string prefabId, Vector2 worldPoint, out string message)
		{
			if (string.IsNullOrEmpty(prefabId))
			{
				message = L.T("请输入预设 ID", "Enter a prefab ID");
				return false;
			}
			Vector2 vector;
			if (!GameApi.TryGetSpawnSpot(worldPoint, out vector, out message))
			{
				return false;
			}
			if (Resources.Load<GameObject>(prefabId) == null)
			{
				message = L.T("找不到预设：", "No such prefab: ") + prefabId;
				return false;
			}
			bool flag;
			try
			{
				if (Utils.Create(prefabId, vector, 0f) == null)
				{
					message = L.T("生成失败：", "Spawn failed: ") + prefabId;
					flag = false;
				}
				else
				{
					ManualLogSource log = CheatPanelPlugin.Log;
					string text = "Spawned prefab ";
					string text2 = " at ";
					Vector2 vector2 = vector;
					log.LogInfo(text + prefabId + text2 + vector2.ToString());
					message = L.T("已在鼠标处生成 ", "Spawned ") + prefabId;
					flag = true;
				}
			}
			catch (Exception ex)
			{
				message = L.T("生成失败：", "Spawn failed: ") + ex.Message;
				flag = false;
			}
			return flag;
		}

		// Token: 0x06000031 RID: 49 RVA: 0x0000399C File Offset: 0x00001B9C
		internal static bool SpawnTrader(int index, Vector2 worldPoint, out string message)
		{
			int num = Mathf.Clamp(index, 1, 3);
			bool flag = GameApi.SpawnPrefabAtCursor("trader" + num.ToString(), worldPoint, out message);
			if (flag)
			{
				message = L.T("已在鼠标处生成商人 trader", "Spawned trader ") + num.ToString();
			}
			return flag;
		}

		// Token: 0x06000032 RID: 50 RVA: 0x000039EC File Offset: 0x00001BEC
		internal static bool ToMainMenu(out string message)
		{
			bool flag;
			try
			{
				PlayerCamera main = PlayerCamera.main;
				if (main != null)
				{
					try
					{
						main.ToMainMenu();
						goto IL_002E;
					}
					catch
					{
						SceneManager.LoadScene("PreGen");
						goto IL_002E;
					}
				}
				SceneManager.LoadScene("PreGen");
				IL_002E:
				message = L.T("正在返回主菜单…", "Returning to main menu…");
				flag = true;
			}
			catch (Exception ex)
			{
				message = L.T("返回主菜单失败：", "Failed to return to main menu: ") + ex.Message;
				flag = false;
			}
			return flag;
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00003A7C File Offset: 0x00001C7C
		internal static string DescribeStatus()
		{
			Body playerBody = GameApi.PlayerBody;
			if (playerBody == null)
			{
				return L.T("未进入游戏", "Not in game");
			}
			int num = ((WorldGeneration.world != null) ? (WorldGeneration.world.biomeDepth + 1) : (-1));
			return string.Format(L.T("层数 {0}   血 {1:0}   脑 {2:0}   氧 {3:0}   意识 {4:0}   体温 {5:0.0}", "Layer {0}   Blood {1:0}   Brain {2:0}   O2 {3:0}   Conscious {4:0}   Temp {5:0.0}"), new object[] { num, playerBody.bloodVolume, playerBody.brainHealth, playerBody.bloodOxygen, playerBody.consciousness, playerBody.temperature });
		}

		// Token: 0x0400000C RID: 12
		private static Rigidbody2D _frozenBody;

		// Token: 0x0400000D RID: 13
		private static bool _noclip;

		// Token: 0x0400000E RID: 14
		private static Vector3 _noclipPosition;
	}
}
