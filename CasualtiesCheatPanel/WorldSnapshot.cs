using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using UnityEngine;

namespace CasualtiesCheatPanel
{
	// Token: 0x0200000D RID: 13
	internal static class WorldSnapshot
	{
		// Token: 0x06000088 RID: 136 RVA: 0x00007987 File Offset: 0x00005B87
		internal static string SnapshotPath(int slotIndex)
		{
			return Path.Combine(SaveSlots.Directory, "slot" + slotIndex.ToString() + ".world");
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000089 RID: 137 RVA: 0x000079A9 File Offset: 0x00005BA9
		internal static bool IsSupported
		{
			get
			{
				return WorldSnapshot.BlocksField != null;
			}
		}

		// Token: 0x0600008A RID: 138 RVA: 0x000079B8 File Offset: 0x00005BB8
		internal static bool TrySave(string path, out string message)
		{
			message = null;
			if (!WorldSnapshot.IsSupported)
			{
				message = L.T("无法访问 worldBlocks（游戏版本可能已变化）", "Cannot access worldBlocks (game version may have changed)");
				return false;
			}
			WorldGeneration world = WorldGeneration.world;
			Body playerBody = GameApi.PlayerBody;
			if (world == null || playerBody == null)
			{
				message = L.T("世界尚未加载", "World not loaded");
				return false;
			}
			bool flag;
			try
			{
				ushort[,] array = (ushort[,])WorldSnapshot.BlocksField.GetValue(world);
				if (array == null)
				{
					message = L.T("地形数据为空", "Terrain data is empty");
					flag = false;
				}
				else
				{
					int length = array.GetLength(0);
					int length2 = array.GetLength(1);
					if (length <= 0 || length2 <= 0)
					{
						message = L.T("地形尺寸异常", "Unexpected terrain size");
						flag = false;
					}
					else
					{
						ushort[] array2 = new ushort[length * length2];
						for (int i = 0; i < length; i++)
						{
							for (int j = 0; j < length2; j++)
							{
								array2[i * length2 + j] = array[i, j];
							}
						}
						byte[] array3 = new byte[array2.Length * 2];
						Buffer.BlockCopy(array2, 0, array3, 0, array3.Length);
						byte[] array4 = WorldSnapshot.Compress(array3);
						List<WorldSnapshot.Entity> list = WorldSnapshot.CollectGroundItems();
						List<WorldSnapshot.Entity> list2 = WorldSnapshot.CollectBuildings();
						List<WorldSnapshot.Entity> list3 = WorldSnapshot.CollectEnemies(playerBody);
						Vector2 vector = playerBody.transform.position;
						using (FileStream fileStream = File.Create(path))
						{
							using (BinaryWriter binaryWriter = new BinaryWriter(fileStream))
							{
								binaryWriter.Write(861165379U);
								binaryWriter.Write(3);
								binaryWriter.Write(length);
								binaryWriter.Write(length2);
								binaryWriter.Write(world.biomeDepth);
								binaryWriter.Write(vector.x);
								binaryWriter.Write(vector.y);
								WorldSnapshot.WriteEntities(binaryWriter, list);
								WorldSnapshot.WriteEntities(binaryWriter, list2);
								WorldSnapshot.WriteEntities(binaryWriter, list3);
								binaryWriter.Write(array3.Length);
								binaryWriter.Write(array4);
							}
						}
						message = string.Format(L.T("地形 {0}×{1}，物品 {2}，建筑 {3}，敌人 {4}（{5:0.0} KB）", "Terrain {0}x{1}, items {2}, buildings {3}, enemies {4} ({5:0.0} KB)"), new object[]
						{
							length,
							length2,
							list.Count,
							list2.Count,
							list3.Count,
							(float)array4.Length / 1024f
						});
						flag = true;
					}
				}
			}
			catch (Exception ex)
			{
				message = L.T("世界快照保存失败：", "World snapshot save failed: ") + ex.Message;
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00007C94 File Offset: 0x00005E94
		private static List<WorldSnapshot.Entity> CollectGroundItems()
		{
			List<WorldSnapshot.Entity> list = new List<WorldSnapshot.Entity>();
			foreach (Item item in Item.allItems.ToArray())
			{
				if (!(item == null) && !(item.transform.parent != null))
				{
					list.Add(new WorldSnapshot.Entity
					{
						Id = item.id,
						X = item.transform.position.x,
						Y = item.transform.position.y,
						Rot = item.transform.eulerAngles.z,
						Condition = item.condition,
						Contents = WorldSnapshot.CollectContents(item)
					});
				}
			}
			return list;
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00007D5C File Offset: 0x00005F5C
		private static List<WorldSnapshot.Entity> CollectContents(Item item)
		{
			if (item.GetComponent<Container>() == null)
			{
				return null;
			}
			List<WorldSnapshot.Entity> list = new List<WorldSnapshot.Entity>();
			for (int i = 0; i < item.transform.childCount; i++)
			{
				Item component = item.transform.GetChild(i).GetComponent<Item>();
				if (!(component == null))
				{
					list.Add(new WorldSnapshot.Entity
					{
						Id = component.id,
						Condition = component.condition,
						Contents = WorldSnapshot.CollectContents(component)
					});
				}
			}
			if (list.Count <= 0)
			{
				return null;
			}
			return list;
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00007DEC File Offset: 0x00005FEC
		private static List<WorldSnapshot.Entity> CollectBuildings()
		{
			List<WorldSnapshot.Entity> list = new List<WorldSnapshot.Entity>();
			foreach (BuildingEntity buildingEntity in Object.FindObjectsOfType<BuildingEntity>())
			{
				if (!(buildingEntity == null))
				{
					list.Add(new WorldSnapshot.Entity
					{
						Id = WorldSnapshot.StripClone(buildingEntity.gameObject.name),
						X = buildingEntity.transform.position.x,
						Y = buildingEntity.transform.position.y,
						Rot = buildingEntity.transform.eulerAngles.z,
						ScaleX = buildingEntity.transform.localScale.x
					});
				}
			}
			return list;
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00007EA0 File Offset: 0x000060A0
		private static List<WorldSnapshot.Entity> CollectEnemies(Body player)
		{
			List<WorldSnapshot.Entity> list = new List<WorldSnapshot.Entity>();
			foreach (Body body in Object.FindObjectsOfType<Body>())
			{
				if (!(body == null) && !(body == player) && !(body.GetComponent<BuildingEntity>() != null))
				{
					list.Add(new WorldSnapshot.Entity
					{
						Id = WorldSnapshot.StripClone(body.gameObject.name),
						X = body.transform.position.x,
						Y = body.transform.position.y,
						Blood = body.bloodVolume,
						Brain = body.brainHealth
					});
				}
			}
			return list;
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00007F58 File Offset: 0x00006158
		internal static WorldSnapshot.Data Read(int slotIndex)
		{
			string text = WorldSnapshot.SnapshotPath(slotIndex);
			if (!File.Exists(text))
			{
				return null;
			}
			WorldSnapshot.Data data;
			try
			{
				using (FileStream fileStream = File.OpenRead(text))
				{
					using (BinaryReader binaryReader = new BinaryReader(fileStream))
					{
						uint num = binaryReader.ReadUInt32();
						if (num != 827610947U && num != 844388163U && num != 861165379U)
						{
							data = null;
						}
						else
						{
							int num2 = binaryReader.ReadInt32();
							if (num2 < 1 || num2 > 3)
							{
								data = null;
							}
							else
							{
								WorldSnapshot.Data data2 = new WorldSnapshot.Data();
								data2.Width = binaryReader.ReadInt32();
								data2.Height = binaryReader.ReadInt32();
								data2.BiomeDepth = binaryReader.ReadInt32();
								float num3 = binaryReader.ReadSingle();
								float num4 = binaryReader.ReadSingle();
								data2.PlayerPosition = new Vector2(num3, num4);
								if (num2 >= 2)
								{
									data2.Items = WorldSnapshot.ReadEntities(binaryReader, num2);
									data2.Buildings = WorldSnapshot.ReadEntities(binaryReader, num2);
									data2.Enemies = WorldSnapshot.ReadEntities(binaryReader, num2);
									data2.HasEntityData = true;
								}
								int num5 = binaryReader.ReadInt32();
								if (data2.Width <= 0 || data2.Height <= 0 || num5 != data2.Width * data2.Height * 2)
								{
									data = null;
								}
								else
								{
									byte[] array = WorldSnapshot.Decompress(binaryReader.ReadBytes((int)(fileStream.Length - fileStream.Position)), num5);
									data2.Blocks = new ushort[data2.Width * data2.Height];
									Buffer.BlockCopy(array, 0, data2.Blocks, 0, array.Length);
									data = data2;
								}
							}
						}
					}
				}
			}
			catch
			{
				data = null;
			}
			return data;
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00008140 File Offset: 0x00006340
		internal static bool Delete(int slotIndex)
		{
			string text = WorldSnapshot.SnapshotPath(slotIndex);
			bool flag;
			try
			{
				if (File.Exists(text))
				{
					File.Delete(text);
				}
				flag = true;
			}
			catch
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x06000091 RID: 145 RVA: 0x0000817C File Offset: 0x0000637C
		internal static bool CanApplyTerrain(WorldSnapshot.Data data, out string message)
		{
			message = null;
			if (!WorldSnapshot.IsSupported)
			{
				message = L.T("无法访问 worldBlocks", "Cannot access worldBlocks");
				return false;
			}
			if (WorldSnapshot.ChunksField == null)
			{
				message = L.T("无法访问 chunks", "Cannot access chunks");
				return false;
			}
			WorldGeneration world = WorldGeneration.world;
			if (world == null)
			{
				message = L.T("世界尚未加载", "World not loaded");
				return false;
			}
			if (world.biomeDepth != data.BiomeDepth)
			{
				message = string.Format(L.T("层数不匹配（当前 {0}，存档 {1}）", "Layer mismatch (current {0}, save {1})"), world.biomeDepth, data.BiomeDepth);
				return false;
			}
			ushort[,] array = (ushort[,])WorldSnapshot.BlocksField.GetValue(world);
			if (array == null)
			{
				message = L.T("当前地形数据为空", "Current terrain data is empty");
				return false;
			}
			if (array.GetLength(0) != data.Width || array.GetLength(1) != data.Height)
			{
				message = L.T("地形尺寸不匹配", "Terrain size mismatch");
				return false;
			}
			if (WorldSnapshot.ChunksField.GetValue(world) == null)
			{
				message = L.T("chunk 数据为空", "Chunk data is empty");
				return false;
			}
			if (world.tiles == null)
			{
				message = L.T("tile 资源为空", "Tile assets are missing");
				return false;
			}
			return true;
		}

		// Token: 0x06000092 RID: 146 RVA: 0x000082B8 File Offset: 0x000064B8
		internal static IEnumerator ApplyTerrainChunked(WorldSnapshot.Data data, Action<int, int> onProgress)
		{
			WorldSnapshot.<ApplyTerrainChunked>d__19 <ApplyTerrainChunked>d__ = new WorldSnapshot.<ApplyTerrainChunked>d__19(0);
			<ApplyTerrainChunked>d__.data = data;
			<ApplyTerrainChunked>d__.onProgress = onProgress;
			return <ApplyTerrainChunked>d__;
		}

		// Token: 0x06000093 RID: 147 RVA: 0x000082D0 File Offset: 0x000064D0
		internal static bool ApplyPlayerPosition(WorldSnapshot.Data data)
		{
			Body playerBody = GameApi.PlayerBody;
			if (playerBody == null)
			{
				return false;
			}
			playerBody.transform.position = new Vector3(data.PlayerPosition.x, data.PlayerPosition.y, playerBody.transform.position.z);
			if (playerBody.rb != null)
			{
				playerBody.rb.velocity = Vector2.zero;
			}
			return true;
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00008344 File Offset: 0x00006544
		internal static string ClearEntities()
		{
			int num = 0;
			int num2 = 0;
			try
			{
				foreach (Item item in Item.allItems.ToArray())
				{
					if (item != null && item.transform.parent == null)
					{
						Object.Destroy(item.gameObject);
						num++;
					}
				}
				BuildingEntity[] array2 = Object.FindObjectsOfType<BuildingEntity>();
				for (int j = 0; j < array2.Length; j++)
				{
					if (array2[j] != null)
					{
						Object.Destroy(array2[j].gameObject);
						num2++;
					}
				}
			}
			catch (Exception ex)
			{
				return L.T("清理实体失败：", "Failed to clear entities: ") + ex.Message;
			}
			return string.Format(L.T("清理物品 {0}，建筑 {1}", "Cleared {0} items, {1} buildings"), num, num2);
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00008434 File Offset: 0x00006634
		internal static string RebuildEntities(WorldSnapshot.Data data)
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			for (int i = 0; i < data.Items.Count; i++)
			{
				if (WorldSnapshot.Spawn(data.Items[i], false))
				{
					num++;
				}
				else
				{
					num3++;
				}
			}
			for (int j = 0; j < data.Buildings.Count; j++)
			{
				if (WorldSnapshot.Spawn(data.Buildings[j], true))
				{
					num2++;
				}
				else
				{
					num4++;
				}
			}
			string text = string.Format(L.T("重建物品 {0}，建筑 {1}", "Restored {0} items, {1} buildings"), num, num2);
			if (num3 > 0 || num4 > 0)
			{
				text += string.Format(L.T("（失败 {0}/{1}）", " (failed {0}/{1})"), num3, num4);
			}
			return text;
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00008510 File Offset: 0x00006710
		internal static string RestoreEnemies(WorldSnapshot.Data data)
		{
			if (data == null || data.Enemies == null || data.Enemies.Count == 0)
			{
				return L.T("无敌人数据", "No enemy data");
			}
			Body playerBody = GameApi.PlayerBody;
			Body[] array = Object.FindObjectsOfType<Body>();
			List<Body> list = new List<Body>();
			foreach (Body body in array)
			{
				if (!(body == null) && !(body == playerBody) && !(body.GetComponent<BuildingEntity>() != null))
				{
					list.Add(body);
				}
			}
			HashSet<Body> hashSet = new HashSet<Body>();
			int num = 0;
			for (int j = 0; j < data.Enemies.Count; j++)
			{
				WorldSnapshot.Entity entity = data.Enemies[j];
				Body body2 = null;
				float num2 = float.MaxValue;
				for (int k = 0; k < list.Count; k++)
				{
					Body body3 = list[k];
					if (!hashSet.Contains(body3) && !(WorldSnapshot.StripClone(body3.gameObject.name) != entity.Id))
					{
						float num3 = body3.transform.position.x - entity.X;
						float num4 = body3.transform.position.y - entity.Y;
						float num5 = num3 * num3 + num4 * num4;
						if (num5 < num2)
						{
							num2 = num5;
							body2 = body3;
						}
					}
				}
				if (!(body2 == null))
				{
					hashSet.Add(body2);
					body2.transform.position = new Vector3(entity.X, entity.Y, body2.transform.position.z);
					body2.bloodVolume = entity.Blood;
					body2.brainHealth = entity.Brain;
					if (body2.rb != null)
					{
						body2.rb.velocity = Vector2.zero;
					}
					num++;
				}
			}
			return string.Format(L.T("敌人匹配 {0}/{1}", "Enemies matched {0}/{1}"), num, data.Enemies.Count);
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00008728 File Offset: 0x00006928
		private static bool Spawn(WorldSnapshot.Entity entity, bool isBuilding)
		{
			if (entity == null || string.IsNullOrEmpty(entity.Id))
			{
				return false;
			}
			GameObject gameObject;
			try
			{
				gameObject = Utils.Create(entity.Id, new Vector2(entity.X, entity.Y), entity.Rot);
			}
			catch
			{
				return false;
			}
			if (gameObject == null)
			{
				return false;
			}
			gameObject.transform.position = new Vector3(entity.X, entity.Y, gameObject.transform.position.z);
			if (Math.Abs(entity.ScaleX - 1f) > 0.001f)
			{
				Vector3 localScale = gameObject.transform.localScale;
				gameObject.transform.localScale = new Vector3(entity.ScaleX, localScale.y, localScale.z);
			}
			if (!isBuilding)
			{
				Item component = gameObject.GetComponent<Item>();
				if (component != null)
				{
					component.condition = entity.Condition;
					WorldSnapshot.RestoreContents(component, entity.Contents);
				}
			}
			return true;
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00008830 File Offset: 0x00006A30
		private static void RestoreContents(Item item, List<WorldSnapshot.Entity> contents)
		{
			if (contents == null || contents.Count == 0)
			{
				return;
			}
			Container component = item.GetComponent<Container>();
			if (component == null)
			{
				return;
			}
			for (int i = 0; i < contents.Count; i++)
			{
				WorldSnapshot.Entity entity = contents[i];
				if (entity != null && !string.IsNullOrEmpty(entity.Id))
				{
					GameObject gameObject;
					try
					{
						gameObject = Utils.Create(entity.Id, item.transform.position, 0f);
					}
					catch
					{
						goto IL_00BC;
					}
					if (!(gameObject == null))
					{
						Item component2 = gameObject.GetComponent<Item>();
						if (!(component2 == null))
						{
							component2.condition = entity.Condition;
							component.LoadItem(component2);
							if (component2.transform.parent == component.transform)
							{
								WorldSnapshot.RestoreContents(component2, entity.Contents);
							}
						}
					}
				}
				IL_00BC:;
			}
		}

		// Token: 0x06000099 RID: 153 RVA: 0x0000891C File Offset: 0x00006B1C
		private static void WriteEntities(BinaryWriter bw, List<WorldSnapshot.Entity> list)
		{
			bw.Write(list.Count);
			for (int i = 0; i < list.Count; i++)
			{
				WorldSnapshot.Entity entity = list[i];
				bw.Write(entity.Id ?? string.Empty);
				bw.Write(entity.X);
				bw.Write(entity.Y);
				bw.Write(entity.Rot);
				bw.Write(entity.ScaleX);
				bw.Write(entity.Condition);
				bw.Write(entity.Blood);
				bw.Write(entity.Brain);
				WorldSnapshot.WriteContents(bw, entity.Contents);
			}
		}

		// Token: 0x0600009A RID: 154 RVA: 0x000089CC File Offset: 0x00006BCC
		private static void WriteContents(BinaryWriter bw, List<WorldSnapshot.Entity> contents)
		{
			if (contents == null || contents.Count == 0)
			{
				bw.Write(0);
				return;
			}
			bw.Write(contents.Count);
			for (int i = 0; i < contents.Count; i++)
			{
				WorldSnapshot.Entity entity = contents[i];
				bw.Write(entity.Id ?? string.Empty);
				bw.Write(entity.Condition);
				WorldSnapshot.WriteContents(bw, entity.Contents);
			}
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00008A40 File Offset: 0x00006C40
		private static List<WorldSnapshot.Entity> ReadEntities(BinaryReader br, int version)
		{
			int num = br.ReadInt32();
			List<WorldSnapshot.Entity> list = new List<WorldSnapshot.Entity>(Math.Max(0, num));
			for (int i = 0; i < num; i++)
			{
				WorldSnapshot.Entity entity = new WorldSnapshot.Entity
				{
					Id = br.ReadString(),
					X = br.ReadSingle(),
					Y = br.ReadSingle(),
					Rot = br.ReadSingle(),
					ScaleX = br.ReadSingle(),
					Condition = br.ReadSingle(),
					Blood = br.ReadSingle(),
					Brain = br.ReadSingle()
				};
				if (version >= 3)
				{
					entity.Contents = WorldSnapshot.ReadContents(br);
				}
				list.Add(entity);
			}
			return list;
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00008AF4 File Offset: 0x00006CF4
		private static List<WorldSnapshot.Entity> ReadContents(BinaryReader br)
		{
			int num = br.ReadInt32();
			if (num <= 0)
			{
				return null;
			}
			List<WorldSnapshot.Entity> list = new List<WorldSnapshot.Entity>(num);
			for (int i = 0; i < num; i++)
			{
				WorldSnapshot.Entity entity = new WorldSnapshot.Entity
				{
					Id = br.ReadString(),
					Condition = br.ReadSingle()
				};
				entity.Contents = WorldSnapshot.ReadContents(br);
				list.Add(entity);
			}
			return list;
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00008B53 File Offset: 0x00006D53
		private static string StripClone(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				return string.Empty;
			}
			if (name.EndsWith("(Clone)", StringComparison.Ordinal))
			{
				return name.Substring(0, name.Length - "(Clone)".Length).Trim();
			}
			return name;
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00008B90 File Offset: 0x00006D90
		private static byte[] Compress(byte[] data)
		{
			byte[] array;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				using (GZipStream gzipStream = new GZipStream(memoryStream, CompressionMode.Compress, true))
				{
					gzipStream.Write(data, 0, data.Length);
				}
				array = memoryStream.ToArray();
			}
			return array;
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00008BF4 File Offset: 0x00006DF4
		private static byte[] Decompress(byte[] data, int expectedLength)
		{
			byte[] array2;
			using (MemoryStream memoryStream = new MemoryStream(data))
			{
				using (GZipStream gzipStream = new GZipStream(memoryStream, CompressionMode.Decompress))
				{
					using (MemoryStream memoryStream2 = new MemoryStream(expectedLength))
					{
						byte[] array = new byte[81920];
						int num;
						while ((num = gzipStream.Read(array, 0, array.Length)) > 0)
						{
							memoryStream2.Write(array, 0, num);
						}
						array2 = memoryStream2.ToArray();
					}
				}
			}
			return array2;
		}

		// Token: 0x04000066 RID: 102
		private const uint MagicV1 = 827610947U;

		// Token: 0x04000067 RID: 103
		private const uint MagicV2 = 844388163U;

		// Token: 0x04000068 RID: 104
		private const uint MagicV3 = 861165379U;

		// Token: 0x04000069 RID: 105
		private const int Version = 3;

		// Token: 0x0400006A RID: 106
		private static readonly FieldInfo BlocksField = typeof(WorldGeneration).GetField("worldBlocks", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x0400006B RID: 107
		private static readonly FieldInfo ChunksField = typeof(WorldGeneration).GetField("chunks", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x02000014 RID: 20
		internal sealed class Entity
		{
			// Token: 0x04000089 RID: 137
			internal string Id;

			// Token: 0x0400008A RID: 138
			internal float X;

			// Token: 0x0400008B RID: 139
			internal float Y;

			// Token: 0x0400008C RID: 140
			internal float Rot;

			// Token: 0x0400008D RID: 141
			internal float ScaleX = 1f;

			// Token: 0x0400008E RID: 142
			internal float Condition;

			// Token: 0x0400008F RID: 143
			internal float Blood;

			// Token: 0x04000090 RID: 144
			internal float Brain;

			// Token: 0x04000091 RID: 145
			internal List<WorldSnapshot.Entity> Contents;
		}

		// Token: 0x02000015 RID: 21
		internal sealed class Data
		{
			// Token: 0x04000092 RID: 146
			internal int Width;

			// Token: 0x04000093 RID: 147
			internal int Height;

			// Token: 0x04000094 RID: 148
			internal int BiomeDepth;

			// Token: 0x04000095 RID: 149
			internal Vector2 PlayerPosition;

			// Token: 0x04000096 RID: 150
			internal ushort[] Blocks;

			// Token: 0x04000097 RID: 151
			internal List<WorldSnapshot.Entity> Items = new List<WorldSnapshot.Entity>();

			// Token: 0x04000098 RID: 152
			internal List<WorldSnapshot.Entity> Buildings = new List<WorldSnapshot.Entity>();

			// Token: 0x04000099 RID: 153
			internal List<WorldSnapshot.Entity> Enemies = new List<WorldSnapshot.Entity>();

			// Token: 0x0400009A RID: 154
			internal bool HasEntityData;
		}
	}
}
