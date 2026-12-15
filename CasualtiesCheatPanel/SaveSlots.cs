using System;
using System.Globalization;
using System.IO;
using BepInEx;
using UnityEngine;

namespace CasualtiesCheatPanel
{
	// Token: 0x0200000C RID: 12
	internal static class SaveSlots
	{
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600007C RID: 124 RVA: 0x000074D0 File Offset: 0x000056D0
		// (set) Token: 0x0600007D RID: 125 RVA: 0x000074D7 File Offset: 0x000056D7
		internal static string Directory { get; private set; }

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600007E RID: 126 RVA: 0x000074DF File Offset: 0x000056DF
		internal static string GameSavePath
		{
			get
			{
				return Path.Combine(Application.persistentDataPath, "save.sv");
			}
		}

		// Token: 0x0600007F RID: 127 RVA: 0x000074F0 File Offset: 0x000056F0
		internal static void Initialize()
		{
			SaveSlots.Directory = Path.Combine(Paths.PluginPath, "CasualtiesCheatPanel", "saves");
			global::System.IO.Directory.CreateDirectory(SaveSlots.Directory);
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00007516 File Offset: 0x00005716
		internal static string SlotFile(int index)
		{
			return Path.Combine(SaveSlots.Directory, "slot" + index.ToString() + ".sv");
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00007538 File Offset: 0x00005738
		internal static string SlotMeta(int index)
		{
			return Path.Combine(SaveSlots.Directory, "slot" + index.ToString() + ".txt");
		}

		// Token: 0x06000082 RID: 130 RVA: 0x0000755A File Offset: 0x0000575A
		internal static bool HasSlot(int index)
		{
			return File.Exists(SaveSlots.SlotFile(index));
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00007568 File Offset: 0x00005768
		internal static string ReadMeta(int index)
		{
			string text;
			try
			{
				text = (File.Exists(SaveSlots.SlotMeta(index)) ? File.ReadAllText(SaveSlots.SlotMeta(index)).Trim() : L.T("（无信息）", "(no info)"));
			}
			catch
			{
				text = L.T("（读取失败）", "(read failed)");
			}
			return text;
		}

		// Token: 0x06000084 RID: 132 RVA: 0x000075CC File Offset: 0x000057CC
		internal static bool SaveToSlot(int index, out string message)
		{
			if (!GameApi.InRun())
			{
				message = L.T("尚未进入游戏，无法存档", "Not in game, cannot save");
				return false;
			}
			if (WorldGeneration.world.biomeDepth >= 9)
			{
				message = L.T("游戏不允许在 WHERE WE MUST REACH 及更深处存档", "The game does not allow saving at WHERE WE MUST REACH or deeper");
				return false;
			}
			bool flag;
			try
			{
				if (File.Exists(SaveSlots.GameSavePath))
				{
					File.Copy(SaveSlots.GameSavePath, SaveSlots.GameSavePath + ".bak", true);
				}
				int biomeDepth = WorldGeneration.world.biomeDepth;
				WorldGeneration.world.biomeDepth = biomeDepth - 1;
				try
				{
					SaveSystem.SaveGame();
				}
				finally
				{
					WorldGeneration.world.biomeDepth = biomeDepth;
				}
				if (!File.Exists(SaveSlots.GameSavePath))
				{
					message = L.T("存档文件未生成", "Save file was not created");
					flag = false;
				}
				else
				{
					File.Copy(SaveSlots.GameSavePath, SaveSlots.SlotFile(index), true);
					string text;
					bool flag2 = WorldSnapshot.TrySave(WorldSnapshot.SnapshotPath(index), out text);
					File.WriteAllText(SaveSlots.SlotMeta(index), SaveSlots.DescribeState());
					message = (flag2 ? string.Format(L.T("已保存到槽位 {0}，{1}", "Saved to slot {0}, {1}"), index + 1, text) : string.Format(L.T("已保存到槽位 {0}（地形未保存：{1}）", "Saved to slot {0} (terrain not saved: {1})"), index + 1, text));
					flag = true;
				}
			}
			catch (Exception ex)
			{
				message = L.T("保存失败：", "Save failed: ") + ex.Message;
				flag = false;
			}
			return flag;
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00007740 File Offset: 0x00005940
		internal static bool LoadFromSlot(int index, out string message)
		{
			if (!SaveSlots.HasSlot(index))
			{
				message = string.Format(L.T("槽位 {0} 是空的", "Slot {0} is empty"), index + 1);
				return false;
			}
			bool flag;
			try
			{
				SaveSlots.PendingSnapshot = WorldSnapshot.Read(index);
				File.Copy(SaveSlots.SlotFile(index), SaveSlots.GameSavePath, true);
				SaveSystem.loadedRun = true;
				SaveSlots.PendingSceneLoad = true;
				message = ((SaveSlots.PendingSnapshot != null) ? string.Format(L.T("正在读取槽位 {0}（含地形）…", "Loading slot {0} (with terrain)…"), index + 1) : string.Format(L.T("正在读取槽位 {0} …", "Loading slot {0}…"), index + 1));
				flag = true;
			}
			catch (Exception ex)
			{
				message = L.T("读档失败：", "Load failed: ") + ex.Message;
				SaveSlots.PendingSceneLoad = false;
				SaveSlots.PendingSnapshot = null;
				flag = false;
			}
			return flag;
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00007824 File Offset: 0x00005A24
		internal static bool DeleteSlot(int index, out string message)
		{
			bool flag;
			try
			{
				if (File.Exists(SaveSlots.SlotFile(index)))
				{
					File.Delete(SaveSlots.SlotFile(index));
				}
				if (File.Exists(SaveSlots.SlotMeta(index)))
				{
					File.Delete(SaveSlots.SlotMeta(index));
				}
				WorldSnapshot.Delete(index);
				message = string.Format(L.T("已删除槽位 {0}", "Deleted slot {0}"), index + 1);
				flag = true;
			}
			catch (Exception ex)
			{
				message = L.T("删除失败：", "Delete failed: ") + ex.Message;
				flag = false;
			}
			return flag;
		}

		// Token: 0x06000087 RID: 135 RVA: 0x000078BC File Offset: 0x00005ABC
		private static string DescribeState()
		{
			Body playerBody = GameApi.PlayerBody;
			int num = ((WorldGeneration.world != null) ? (WorldGeneration.world.biomeDepth + 1) : (-1));
			float num2 = ((WorldGeneration.world != null) ? WorldGeneration.world.realTimeElapsed : 0f);
			string text = L.T("时间={0:yyyy-MM-dd HH:mm:ss}\r\n层数={1}\r\n血量={2:0.0}\r\n脑健康={3:0.0}\r\n本局时长={4:0}秒", "Time={0:yyyy-MM-dd HH:mm:ss}\r\nLayer={1}\r\nBlood={2:0.0}\r\nBrain={3:0.0}\r\nRun time={4:0}s");
			return string.Format(CultureInfo.InvariantCulture, text, new object[]
			{
				DateTime.Now,
				num,
				(playerBody != null) ? playerBody.bloodVolume : 0f,
				(playerBody != null) ? playerBody.brainHealth : 0f,
				num2
			});
		}

		// Token: 0x04000061 RID: 97
		internal const int SlotCount = 5;

		// Token: 0x04000062 RID: 98
		private const string GameScene = "SampleScene";

		// Token: 0x04000064 RID: 100
		internal static WorldSnapshot.Data PendingSnapshot;

		// Token: 0x04000065 RID: 101
		internal static bool PendingSceneLoad;
	}
}
