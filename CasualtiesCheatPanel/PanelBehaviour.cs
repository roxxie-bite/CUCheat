using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace CasualtiesCheatPanel
{
	// Token: 0x0200000B RID: 11
	public class PanelBehaviour : MonoBehaviour
	{
		// Token: 0x06000048 RID: 72 RVA: 0x000041DC File Offset: 0x000023DC
		private void Awake()
		{
			Object.DontDestroyOnLoad(base.gameObject);
			CheatPanelPlugin.Log.LogInfo("Panel host created and marked DontDestroyOnLoad");
		}

		// Token: 0x06000049 RID: 73 RVA: 0x000041F8 File Offset: 0x000023F8
		private void OnEnable()
		{
			SceneManager.sceneLoaded += new UnityAction<Scene, LoadSceneMode>(this.OnSceneLoaded);
		}

		// Token: 0x0600004A RID: 74 RVA: 0x0000420B File Offset: 0x0000240B
		private void OnDisable()
		{
			SceneManager.sceneLoaded -= new UnityAction<Scene, LoadSceneMode>(this.OnSceneLoaded);
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00004220 File Offset: 0x00002420
		private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
		{
			GameApi.ResetNoclip();
			CheatState.Reset();
			WorldSnapshot.Data pendingSnapshot = SaveSlots.PendingSnapshot;
			SaveSlots.PendingSnapshot = null;
			if (pendingSnapshot == null)
			{
				return;
			}
			base.StartCoroutine(this.WaitAndRestore(pendingSnapshot));
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00004255 File Offset: 0x00002455
		private IEnumerator WaitAndRestore(WorldSnapshot.Data data)
		{
			PanelBehaviour.<WaitAndRestore>d__65 <WaitAndRestore>d__ = new PanelBehaviour.<WaitAndRestore>d__65(0);
			<WaitAndRestore>d__.<>4__this = this;
			<WaitAndRestore>d__.data = data;
			return <WaitAndRestore>d__;
		}

		// Token: 0x0600004D RID: 77 RVA: 0x0000426C File Offset: 0x0000246C
		private void DrawLoadingScreen()
		{
			this.EnsureStyles();
			GUI.skin.font = this._font;
			Color color = GUI.color;
			GUI.color = Color.black;
			GUI.DrawTexture(new Rect(0f, 0f, (float)Screen.width, (float)Screen.height), Texture2D.whiteTexture);
			GUI.color = color;
			float num = (float)Screen.height * 0.5f;
			GUI.Label(new Rect(0f, num - this.S(80f), (float)Screen.width, this.S(60f)), L.T("正在读取存档", "Loading save"), this._loadingTitleStyle);
			string text = (string.IsNullOrEmpty(this._restoreMessage) ? L.T("请稍候…", "Please wait…") : this._restoreMessage);
			GUI.Label(new Rect(0f, num + this.S(10f), (float)Screen.width, this.S(40f)), text, this._loadingSubStyle);
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00004370 File Offset: 0x00002570
		private void Update()
		{
			if (SaveSlots.PendingSceneLoad)
			{
				SaveSlots.PendingSceneLoad = false;
				SceneManager.LoadScene("SampleScene");
				return;
			}
			GameApi.UpdateNoclip();
			if (this._rebindIndex >= 0 || Time.unscaledTime < this._hotkeyBlockUntil)
			{
				return;
			}
			if (Input.GetKeyDown(HotkeySettings.Panel))
			{
				this.TogglePanel();
			}
			if (Input.GetKeyDown(HotkeySettings.QuickSave))
			{
				this.QuickSave();
			}
			if (Input.GetKeyDown(HotkeySettings.QuickLoad))
			{
				this.QuickLoad();
			}
			if (Input.GetKeyDown(HotkeySettings.Teleport))
			{
				this.TeleportToMouse();
			}
			this.TickPendingSpawn();
			if (this._visible && Time.unscaledTime >= this._listRefreshAt)
			{
				this.RefreshLists();
			}
		}

		// Token: 0x0600004F RID: 79 RVA: 0x0000441A File Offset: 0x0000261A
		private void LateUpdate()
		{
			if (this._restoring)
			{
				return;
			}
			CheatState.Tick();
		}

		// Token: 0x06000050 RID: 80 RVA: 0x0000442C File Offset: 0x0000262C
		private void TeleportToMouse()
		{
			string text;
			bool flag = GameApi.TeleportToMouse(out text);
			this.SetStatus(text, flag);
		}

		// Token: 0x06000051 RID: 81 RVA: 0x0000444C File Offset: 0x0000264C
		private void TogglePanel()
		{
			this._visible = !this._visible;
			this._pendingLoad = -1;
			if (this._visible)
			{
				this.RefreshLists();
				Cursor.visible = true;
				Cursor.lockState = 0;
			}
			this.SetPaused(this._visible);
			CheatPanelPlugin.Log.LogInfo("Panel " + (this._visible ? "opened" : "closed"));
		}

		// Token: 0x06000052 RID: 82 RVA: 0x000044C0 File Offset: 0x000026C0
		private void QueueSpawn(string id, bool isItem)
		{
			if (string.IsNullOrEmpty(id))
			{
				this.SetStatus(L.T("请先选择或输入一个 ID", "Pick or type an ID first"), false);
				return;
			}
			this._pendingSpawn = id;
			this._pendingSpawnIsItem = isItem;
			this._pendingSpawnAt = Time.unscaledTime + 3f;
			this.SetStatus(string.Format(L.T("{0:0} 秒后在鼠标位置生成 {1}，现在把鼠标移到目标处", "Spawning {1} at the cursor in {0:0}s — move the cursor to the target now"), 3f, id), true);
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00004531 File Offset: 0x00002731
		private void CancelPendingSpawn()
		{
			this._pendingSpawn = string.Empty;
			this.SetStatus(L.T("已取消本次生成", "Spawn cancelled"), true);
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00004554 File Offset: 0x00002754
		private void TickPendingSpawn()
		{
			if (string.IsNullOrEmpty(this._pendingSpawn) || Time.unscaledTime < this._pendingSpawnAt)
			{
				return;
			}
			string pendingSpawn = this._pendingSpawn;
			bool pendingSpawnIsItem = this._pendingSpawnIsItem;
			this._pendingSpawn = string.Empty;
			if (Camera.main == null)
			{
				this.SetStatus(L.T("尚未进入游戏", "Not in game"), false);
				return;
			}
			Vector2 vector = Camera.main.ScreenToWorldPoint(Input.mousePosition);
			string text;
			bool flag = (pendingSpawnIsItem ? GameApi.SpawnItemAtCursor(pendingSpawn, vector, out text) : GameApi.SpawnPrefabAtCursor(pendingSpawn, vector, out text));
			this.SetStatus(text, flag);
		}

		// Token: 0x06000055 RID: 85 RVA: 0x000045F0 File Offset: 0x000027F0
		private void DrawPendingSpawn()
		{
			if (string.IsNullOrEmpty(this._pendingSpawn))
			{
				return;
			}
			float num = Mathf.Max(0f, this._pendingSpawnAt - Time.unscaledTime);
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.Label(string.Format(L.T("正在等待生成 {0}：{1:0.0} 秒后按鼠标位置生成", "Pending {0}: spawning at the cursor in {1:0.0}s"), this._pendingSpawn, num), this._labelStyle, Array.Empty<GUILayoutOption>());
			if (GUILayout.Button(L.T("取消", "Cancel"), this._buttonStyle, new GUILayoutOption[] { GUILayout.Width(this.S(80f)) }))
			{
				this.CancelPendingSpawn();
			}
			GUILayout.EndHorizontal();
		}

		// Token: 0x06000056 RID: 86 RVA: 0x0000469C File Offset: 0x0000289C
		private void SetPaused(bool paused)
		{
			if (paused == this._paused)
			{
				return;
			}
			this._paused = paused;
			if (paused)
			{
				this._savedTimeScale = Time.timeScale;
				Time.timeScale = 0f;
				return;
			}
			Time.timeScale = ((this._savedTimeScale <= 0f) ? 1f : this._savedTimeScale);
			if (this._applySpeedOnResume)
			{
				this._applySpeedOnResume = false;
				CheatState.ApplySpeed();
			}
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00004708 File Offset: 0x00002908
		private void RefreshLists()
		{
			this._listRefreshAt = Time.unscaledTime + 2f;
			this._gunIds.Clear();
			this._gunIds.AddRange(GameApi.GunIds());
			this._drugIds.Clear();
			this._drugIds.AddRange(GameApi.ItemIdsByCategory(new string[] { "medical", "drug" }));
			this._armorIds.Clear();
			this._armorIds.AddRange(GameApi.ArmorIds());
			this._foodIds.Clear();
			this._foodIds.AddRange(GameApi.ItemIdsByCategory(new string[] { "food" }));
			this._toolIds.Clear();
			this._toolIds.AddRange(GameApi.ToolIds());
			this._bagIds.Clear();
			this._bagIds.AddRange(GameApi.ItemIdsByCategory(new string[] { "container" }));
		}

		// Token: 0x06000058 RID: 88 RVA: 0x000047FC File Offset: 0x000029FC
		private void QuickSave()
		{
			string text;
			bool flag = SaveSlots.SaveToSlot(0, out text);
			this.SetStatus(text, flag);
		}

		// Token: 0x06000059 RID: 89 RVA: 0x0000481C File Offset: 0x00002A1C
		private void QuickLoad()
		{
			if (!SaveSlots.HasSlot(0))
			{
				this.SetStatus(L.T("快速存档槽位是空的", "Quick save slot is empty"), false);
				return;
			}
			if (Time.unscaledTime - this._lastQuickLoadRequest > 3f)
			{
				this._lastQuickLoadRequest = Time.unscaledTime;
				this.SetStatus(string.Format(L.T("三秒内再按一次 {0} 确认读档（当前未保存进度会丢失）", "Press {0} again within 3 seconds to confirm (unsaved progress will be lost)"), HotkeySettings.QuickLoad), false);
				return;
			}
			this._lastQuickLoadRequest = 0f;
			string text;
			bool flag = SaveSlots.LoadFromSlot(0, out text);
			if (flag)
			{
				this._visible = false;
				this._restoring = true;
				this._restoreMessage = L.T("正在加载场景…", "Loading scene…");
				this.SetPaused(false);
			}
			this.SetStatus(text, flag);
		}

		// Token: 0x0600005A RID: 90 RVA: 0x000048D5 File Offset: 0x00002AD5
		private void SetStatus(string message, bool success)
		{
			this._status = message;
			this._statusUntil = Time.unscaledTime + 5f;
			if (success)
			{
				CheatPanelPlugin.Log.LogInfo(message);
				return;
			}
			CheatPanelPlugin.Log.LogWarning(message);
		}

		// Token: 0x0600005B RID: 91 RVA: 0x0000490C File Offset: 0x00002B0C
		private void EnsureStyles()
		{
			if (this._stylesReady)
			{
				return;
			}
			this._uiScale = Mathf.Clamp((float)Screen.height / 1440f, 1f, 1.75f);
			this._font = Font.CreateDynamicFontFromOSFont(new string[] { "Microsoft YaHei", "SimHei", "SimSun", "Arial" }, Mathf.RoundToInt(16f * this._uiScale));
			if (this._font == null)
			{
				this._font = GUI.skin.font;
			}
			this._windowStyle = new GUIStyle(GUI.skin.box);
			this._windowStyle.normal.background = PanelBehaviour.MakeTexture(new Color(0.07f, 0.07f, 0.09f, 0.95f));
			this._titleStyle = new GUIStyle(GUI.skin.label);
			this._titleStyle.font = this._font;
			this._titleStyle.fontSize = Mathf.RoundToInt(20f * this._uiScale);
			this._titleStyle.fontStyle = 1;
			this._titleStyle.normal.textColor = new Color(0.96f, 0.85f, 0.52f);
			this._labelStyle = new GUIStyle(GUI.skin.label);
			this._labelStyle.font = this._font;
			this._labelStyle.fontSize = Mathf.RoundToInt(15f * this._uiScale);
			this._labelStyle.normal.textColor = Color.white;
			this._smallStyle = new GUIStyle(GUI.skin.label);
			this._smallStyle.font = this._font;
			this._smallStyle.fontSize = Mathf.RoundToInt(14f * this._uiScale);
			this._smallStyle.normal.textColor = new Color(0.72f, 0.92f, 0.72f);
			this._smallStyle.wordWrap = true;
			this._buttonStyle = new GUIStyle(GUI.skin.button);
			this._buttonStyle.font = this._font;
			this._buttonStyle.fontSize = Mathf.RoundToInt(15f * this._uiScale);
			this._loadingTitleStyle = new GUIStyle(GUI.skin.label);
			this._loadingTitleStyle.font = this._font;
			this._loadingTitleStyle.fontSize = Mathf.RoundToInt(34f * this._uiScale);
			this._loadingTitleStyle.fontStyle = 1;
			this._loadingTitleStyle.alignment = 4;
			this._loadingTitleStyle.normal.textColor = new Color(0.96f, 0.85f, 0.52f);
			this._loadingSubStyle = new GUIStyle(GUI.skin.label);
			this._loadingSubStyle.font = this._font;
			this._loadingSubStyle.fontSize = Mathf.RoundToInt(20f * this._uiScale);
			this._loadingSubStyle.alignment = 4;
			this._loadingSubStyle.normal.textColor = new Color(0.78f, 0.8f, 0.84f);
			this._warnStyle = new GUIStyle(GUI.skin.label);
			this._warnStyle.font = this._font;
			this._warnStyle.fontSize = Mathf.RoundToInt(14f * this._uiScale);
			this._warnStyle.wordWrap = true;
			this._warnStyle.normal.textColor = new Color(0.95f, 0.72f, 0.35f);
			this._textStyle = new GUIStyle(GUI.skin.textField);
			this._textStyle.font = this._font;
			this._textStyle.fontSize = Mathf.RoundToInt(15f * this._uiScale);
			this._textStyle.padding = new RectOffset(6, 6, 4, 4);
			this._toggleOnStyle = new GUIStyle(GUI.skin.button);
			this._toggleOnStyle.font = this._font;
			this._toggleOnStyle.fontSize = Mathf.RoundToInt(15f * this._uiScale);
			this._toggleOnStyle.normal.textColor = new Color(0.55f, 0.95f, 0.58f);
			this._toggleOffStyle = new GUIStyle(GUI.skin.button);
			this._toggleOffStyle.font = this._font;
			this._toggleOffStyle.fontSize = Mathf.RoundToInt(15f * this._uiScale);
			this._toggleOffStyle.normal.textColor = new Color(0.8f, 0.8f, 0.84f);
			this._stylesReady = true;
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00004DEE File Offset: 0x00002FEE
		private float S(float value)
		{
			return value * this._uiScale;
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00004DF8 File Offset: 0x00002FF8
		private static Texture2D MakeTexture(Color color)
		{
			Texture2D texture2D = new Texture2D(2, 2);
			texture2D.SetPixels(new Color[] { color, color, color, color });
			texture2D.Apply();
			return texture2D;
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00004E40 File Offset: 0x00003040
		private void OnGUI()
		{
			if (this._restoring)
			{
				this.DrawLoadingScreen();
				return;
			}
			if (!this._visible)
			{
				return;
			}
			this.EnsureStyles();
			GUI.skin.font = this._font;
			if (this._rebindIndex >= 0)
			{
				Event current = Event.current;
				if (current != null && current.type == 4 && current.keyCode != null)
				{
					if (current.keyCode == 27)
					{
						this._rebindIndex = -1;
						this._hotkeyBlockUntil = Time.unscaledTime + 0.4f;
						this.SetStatus(L.T("已取消重绑", "Rebind cancelled"), false);
					}
					else
					{
						string text = HotkeySettings.NameOf(this._rebindIndex);
						HotkeySettings.Set(this._rebindIndex, current.keyCode);
						this._rebindIndex = -1;
						this._hotkeyBlockUntil = Time.unscaledTime + 0.4f;
						this.SetStatus(L.T("快捷键已绑定：", "Hotkey bound: ") + text + " = " + current.keyCode.ToString(), true);
					}
					current.Use();
				}
			}
			if (!this._guiRenderLogged)
			{
				this._guiRenderLogged = true;
				CheatPanelPlugin.Log.LogInfo("GUI first render OK (font=" + ((this._font != null) ? this._font.name : "null") + ")");
			}
			float num = Mathf.Min(this.S(1000f), (float)Screen.width - this.S(40f));
			float num2 = Mathf.Min(this.S(1040f), (float)Screen.height - this.S(40f));
			Rect rect;
			rect..ctor(this.S(20f), this.S(20f), num, num2);
			GUI.Box(rect, GUIContent.none, this._windowStyle);
			GUILayout.BeginArea(new Rect(rect.x + this.S(14f), rect.y + this.S(10f), rect.width - this.S(28f), rect.height - this.S(20f)));
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.Label(L.T("未知伤亡 · 控制面板", "Casualties: Unknown · Cheat Panel"), this._titleStyle, Array.Empty<GUILayoutOption>());
			GUILayout.FlexibleSpace();
			if (GUILayout.Button(L.English ? "中文" : "English", this._buttonStyle, new GUILayoutOption[]
			{
				GUILayout.Width(this.S(110f)),
				GUILayout.Height(this.S(28f))
			}))
			{
				L.Toggle();
				this._status = string.Empty;
			}
			GUILayout.EndHorizontal();
			GUILayout.Label(GameApi.DescribeStatus(), this._labelStyle, Array.Empty<GUILayoutOption>());
			GUILayout.Space(4f);
			if (!string.IsNullOrEmpty(this._status) && Time.unscaledTime < this._statusUntil)
			{
				GUILayout.Label(this._status, this._smallStyle, Array.Empty<GUILayoutOption>());
			}
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			if (GUILayout.Button(L.T("一键自愈", "Heal All"), this._buttonStyle, Array.Empty<GUILayoutOption>()))
			{
				string text2;
				bool flag = GameApi.Heal(out text2);
				this.SetStatus(text2, flag);
			}
			if (GUILayout.Button(L.T("补满状态", "Refill Needs"), this._buttonStyle, Array.Empty<GUILayoutOption>()))
			{
				string text3;
				bool flag2 = GameApi.RefillNeeds(out text3);
				this.SetStatus(text3, flag2);
			}
			if (GUILayout.Button(L.T("满心情", "Max Mood"), this._buttonStyle, Array.Empty<GUILayoutOption>()))
			{
				string text4;
				bool flag3 = GameApi.MaxMood(out text4);
				this.SetStatus(text4, flag3);
			}
			if (GUILayout.Button(this._paused ? L.T("继续游戏", "Resume") : L.T("暂停游戏", "Pause"), this._buttonStyle, Array.Empty<GUILayoutOption>()))
			{
				this.SetPaused(!this._paused);
			}
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			if (GUILayout.Button(GameApi.NoclipEnabled ? L.T("关闭穿墙", "Noclip OFF") : L.T("开启穿墙", "Noclip ON"), this._buttonStyle, Array.Empty<GUILayoutOption>()))
			{
				string text5;
				GameApi.ToggleNoclip(out text5);
				this.SetStatus(text5, true);
			}
			if (GUILayout.Button(GameApi.CraftFreeEnabled ? L.T("无条件制作：开", "Free Crafting: ON") : L.T("无条件制作：关", "Free Crafting: OFF"), this._buttonStyle, Array.Empty<GUILayoutOption>()))
			{
				string text6;
				GameApi.ToggleCraftFree(out text6);
				this.SetStatus(text6, true);
			}
			if (GUILayout.Button(L.T("全解锁", "Unlock All"), this._buttonStyle, Array.Empty<GUILayoutOption>()))
			{
				string text7;
				bool flag4 = GameApi.UnlockAll(out text7);
				this.SetStatus(text7, flag4);
			}
			if (GUILayout.Button(L.T("退出到主菜单", "Exit to Main Menu"), this._buttonStyle, Array.Empty<GUILayoutOption>()))
			{
				this._confirmQuit = true;
			}
			GUILayout.EndHorizontal();
			if (this._confirmQuit)
			{
				GUILayout.BeginVertical(GUI.skin.box, Array.Empty<GUILayoutOption>());
				GUILayout.Label(L.T("返回主菜单？未保存的进度会丢失。", "Return to the main menu? Unsaved progress will be lost."), this._smallStyle, Array.Empty<GUILayoutOption>());
				GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
				if (GUILayout.Button(L.T("确认返回", "Return"), this._buttonStyle, Array.Empty<GUILayoutOption>()))
				{
					CheatPanelPlugin.Log.LogInfo("Return to main menu requested");
					this._confirmQuit = false;
					this._visible = false;
					this.SetPaused(false);
					string text8;
					bool flag5 = GameApi.ToMainMenu(out text8);
					this.SetStatus(text8, flag5);
				}
				if (GUILayout.Button(L.T("取消", "Cancel"), this._buttonStyle, Array.Empty<GUILayoutOption>()))
				{
					this._confirmQuit = false;
				}
				GUILayout.EndHorizontal();
				GUILayout.EndVertical();
			}
			GUILayout.Space(6f);
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			string[] array = new string[]
			{
				L.T("枪械", "Weapons"),
				L.T("医疗", "Medical"),
				L.T("护甲", "Armor"),
				L.T("食物", "Food"),
				L.T("工具", "Tools"),
				L.T("蓝图", "Blueprints"),
				L.T("背包", "Bags")
			};
			for (int i = 0; i < array.Length; i++)
			{
				if (GUILayout.Button((this._tab == i) ? ("▸ " + array[i]) : array[i], this._buttonStyle, Array.Empty<GUILayoutOption>()))
				{
					this._tab = i;
				}
			}
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			string[] array2 = new string[]
			{
				L.T("角色", "Character"),
				L.T("作弊", "Cheats"),
				L.T("存档", "Saves"),
				L.T("设置", "Settings"),
				L.T("生成", "Spawn")
			};
			for (int j = 0; j < array2.Length; j++)
			{
				int num3 = 7 + j;
				if (GUILayout.Button((this._tab == num3) ? ("▸ " + array2[j]) : array2[j], this._buttonStyle, Array.Empty<GUILayoutOption>()))
				{
					this._tab = num3;
				}
			}
			GUILayout.EndHorizontal();
			GUILayout.Space(6f);
			switch (this._tab)
			{
			case 0:
				this.DrawGunTab();
				break;
			case 1:
				this.DrawItemTab(this._drugIds, ref this._drugScroll, L.T("医疗用品（medical + drug）", "Medical (medical + drug)"));
				break;
			case 2:
				this.DrawItemTab(this._armorIds, ref this._armorScroll, L.T("护甲与防具（wearableArmor > 0）", "Armor (wearableArmor > 0)"));
				break;
			case 3:
				this.DrawItemTab(this._foodIds, ref this._foodScroll, L.T("食物（food）", "Food (food)"));
				break;
			case 4:
				this.DrawItemTab(this._toolIds, ref this._toolScroll, L.T("基本工具（tool）", "Tools (tool)"));
				break;
			case 5:
				this.DrawBlueprintTab();
				break;
			case 6:
				this.DrawItemTab(this._bagIds, ref this._bagScroll, L.T("背包与容器", "Bags & containers"));
				break;
			case 7:
				this.DrawCharacterTab();
				break;
			case 8:
				this.DrawCheatTab();
				break;
			case 9:
				this.DrawSaveTab();
				break;
			case 10:
				this.DrawSettingsTab();
				break;
			case 11:
				this.DrawSpawnTab();
				break;
			default:
				this.DrawSettingsTab();
				break;
			}
			GUILayout.EndArea();
		}

		// Token: 0x0600005F RID: 95 RVA: 0x0000570C File Offset: 0x0000390C
		private void DrawCharacterTab()
		{
			Body playerBody = GameApi.PlayerBody;
			Skills skills = ((playerBody != null) ? playerBody.skills : null);
			if (skills == null)
			{
				GUILayout.Label(L.T("未进入游戏", "Not in game"), this._smallStyle, Array.Empty<GUILayoutOption>());
				return;
			}
			GUILayout.Label(L.T("角色属性（范围 0 - 50）", "Character skills (0 - 50)"), this._labelStyle, Array.Empty<GUILayoutOption>());
			GUILayout.Space(10f);
			this.DrawSkillRow(L.T("力量 STR", "STR"), skills.STR, 0);
			this.DrawSkillRow(L.T("耐力 RES", "RES"), skills.RES, 1);
			this.DrawSkillRow(L.T("智力 INT", "INT"), skills.INT, 2);
			GUILayout.Space(18f);
			GUILayout.Label(L.T("力量影响近战与负重，耐力影响体力与抗性，智力影响制作品质。", "STR affects melee damage and carry weight, RES affects stamina and resistance, INT affects crafting quality."), this._smallStyle, Array.Empty<GUILayoutOption>());
			GUILayout.Space(16f);
			GUILayout.Label(L.T("一键设置", "Presets"), this._labelStyle, Array.Empty<GUILayoutOption>());
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			if (GUILayout.Button(L.T("全部 10", "All 10"), this._buttonStyle, Array.Empty<GUILayoutOption>()))
			{
				this.SetAllSkills(10);
			}
			if (GUILayout.Button(L.T("全部 20", "All 20"), this._buttonStyle, Array.Empty<GUILayoutOption>()))
			{
				this.SetAllSkills(20);
			}
			GUILayout.EndHorizontal();
			GUILayout.Space(14f);
			GUILayout.Label(L.T("注意：请勿快速、大量修改属性。游戏内部会按属性值做连锁计算，短时间内大幅跳变可能导致卡死。建议逐级小幅调整，确认画面稳定后再继续。", "Warning: do not change skills rapidly in large steps. The game chains calculations off skill values, and a big jump in a short time can freeze it. Raise them one step at a time."), this._warnStyle, Array.Empty<GUILayoutOption>());
			GUILayout.Space(20f);
			GUILayout.Label(L.T("无条件制作：" + (GameApi.CraftFreeEnabled ? "已开启" : "已关闭"), "Free crafting: " + (GameApi.CraftFreeEnabled ? "ON" : "OFF")), this._labelStyle, Array.Empty<GUILayoutOption>());
			GUILayout.Label(L.T("开启后制作台不再扣除材料，但产量与品质仍按正常公式计算。", "When enabled, crafting consumes no materials, but output count and quality still follow the normal formulas."), this._smallStyle, Array.Empty<GUILayoutOption>());
			if (GUILayout.Button(GameApi.CraftFreeEnabled ? L.T("关闭无条件制作", "Turn free crafting OFF") : L.T("开启无条件制作", "Turn free crafting ON"), this._buttonStyle, Array.Empty<GUILayoutOption>()))
			{
				string text;
				GameApi.ToggleCraftFree(out text);
				this.SetStatus(text, true);
			}
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00005970 File Offset: 0x00003B70
		private void DrawSkillRow(string label, int value, int index)
		{
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.Label(label, this._labelStyle, new GUILayoutOption[] { GUILayout.Width(this.S(110f)) });
			GUILayout.Label(value.ToString(), this._titleStyle, new GUILayoutOption[] { GUILayout.Width(this.S(60f)) });
			if (GUILayout.Button("-1", this._buttonStyle, new GUILayoutOption[] { GUILayout.Width(this.S(52f)) }))
			{
				this.ChangeSkill(index, value - 1);
			}
			if (GUILayout.Button("+1", this._buttonStyle, new GUILayoutOption[] { GUILayout.Width(this.S(52f)) }))
			{
				this.ChangeSkill(index, value + 1);
			}
			if (GUILayout.Button("+5", this._buttonStyle, new GUILayoutOption[] { GUILayout.Width(this.S(52f)) }))
			{
				this.ChangeSkill(index, value + 5);
			}
			if (GUILayout.Button("+10", this._buttonStyle, new GUILayoutOption[] { GUILayout.Width(this.S(52f)) }))
			{
				this.ChangeSkill(index, value + 10);
			}
			GUILayout.EndHorizontal();
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00005AB4 File Offset: 0x00003CB4
		private void ChangeSkill(int index, int value)
		{
			string text;
			bool flag = GameApi.SetSkill(index, value, out text);
			this.SetStatus(text, flag);
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00005AD4 File Offset: 0x00003CD4
		private void SetAllSkills(int value)
		{
			string text;
			bool flag = GameApi.MaxAllSkills(value, out text);
			this.SetStatus(text, flag);
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00005AF4 File Offset: 0x00003CF4
		private void DrawGunTab()
		{
			GUILayout.Label(L.T("获取枪械（自动装填 + 附 30 发弹药）", "Weapons (auto-loaded + 30 rounds)"), this._labelStyle, Array.Empty<GUILayoutOption>());
			this.DrawSearchBox();
			List<string> list = this.FilterIds(this._gunIds);
			this._gunScroll = GUILayout.BeginScrollView(this._gunScroll, new GUILayoutOption[] { GUILayout.Height(this.S(460f)) });
			if (list.Count == 0)
			{
				GUILayout.Label((this._gunIds.Count == 0) ? L.T("未进入游戏，或没有找到枪械数据", "Not in game, or no weapon data found") : L.T("没有匹配的物品", "No matching items"), this._smallStyle, Array.Empty<GUILayoutOption>());
			}
			else
			{
				for (int i = 0; i < list.Count; i++)
				{
					string text = list[i];
					if (GUILayout.Button(GameApi.ItemDisplayName(text), this._buttonStyle, Array.Empty<GUILayoutOption>()))
					{
						string text2;
						bool flag = GameApi.GiveGun(text, out text2);
						this.SetStatus(text2, flag);
					}
				}
			}
			GUILayout.EndScrollView();
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00005BF0 File Offset: 0x00003DF0
		private void DrawItemTab(List<string> ids, ref Vector2 scroll, string title)
		{
			GUILayout.Label(string.Format(L.T("{0}（点击直接获取，共 {1} 种）", "{0} (click to acquire, {1} types)"), title, ids.Count), this._labelStyle, Array.Empty<GUILayoutOption>());
			this.DrawSearchBox();
			List<string> list = this.FilterIds(ids);
			scroll = GUILayout.BeginScrollView(scroll, new GUILayoutOption[] { GUILayout.Height(this.S(460f)) });
			if (list.Count == 0)
			{
				GUILayout.Label((ids.Count == 0) ? L.T("未进入游戏，或没有找到该类物品", "Not in game, or no items of this type") : L.T("没有匹配的物品", "No matching items"), this._smallStyle, Array.Empty<GUILayoutOption>());
			}
			else
			{
				for (int i = 0; i < list.Count; i++)
				{
					string text = list[i];
					if (GUILayout.Button(GameApi.ItemDisplayName(text), this._buttonStyle, Array.Empty<GUILayoutOption>()))
					{
						string text2;
						bool flag = GameApi.GiveItem(text, out text2);
						this.SetStatus(text2, flag);
					}
				}
			}
			GUILayout.EndScrollView();
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00005CF0 File Offset: 0x00003EF0
		private void DrawSearchBox()
		{
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.Label(L.T("搜索", "Search"), this._labelStyle, new GUILayoutOption[] { GUILayout.Width(this.S(72f)) });
			this._search = GUILayout.TextField(this._search ?? string.Empty, this._textStyle, new GUILayoutOption[] { GUILayout.Height(this.S(26f)) });
			if (GUILayout.Button(L.T("清空", "Clear"), this._buttonStyle, new GUILayoutOption[] { GUILayout.Width(this.S(64f)) }))
			{
				this._search = string.Empty;
			}
			GUILayout.EndHorizontal();
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00005DB8 File Offset: 0x00003FB8
		private List<string> FilterIds(List<string> ids)
		{
			return this.FilterIds(ids, this._search);
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00005DC8 File Offset: 0x00003FC8
		private List<string> FilterIds(List<string> ids, string search)
		{
			if (ids == null || ids.Count == 0)
			{
				return new List<string>();
			}
			string text = (search ?? string.Empty).Trim();
			if (text.Length == 0)
			{
				return ids;
			}
			List<string> list = new List<string>();
			for (int i = 0; i < ids.Count; i++)
			{
				string text2 = ids[i];
				if (text2.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0)
				{
					list.Add(text2);
				}
				else
				{
					string text3 = GameApi.ItemDisplayName(text2);
					if (!string.IsNullOrEmpty(text3) && text3.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0)
					{
						list.Add(text2);
					}
				}
			}
			return list;
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00005E58 File Offset: 0x00004058
		private void DrawBlueprintTab()
		{
			List<int> list = GameApi.BlueprintRecipeIndices();
			GUILayout.Label(string.Format(L.T("获取蓝图（共 {0} 种配方）", "Blueprints ({0} recipes)"), list.Count), this._labelStyle, Array.Empty<GUILayoutOption>());
			this.DrawSearchBox();
			string text = (this._search ?? string.Empty).Trim();
			this._blueprintScroll = GUILayout.BeginScrollView(this._blueprintScroll, new GUILayoutOption[] { GUILayout.Height(this.S(460f)) });
			if (list.Count == 0)
			{
				GUILayout.Label(L.T("没有找到配方数据", "No recipe data found"), this._smallStyle, Array.Empty<GUILayoutOption>());
			}
			else
			{
				int num = 0;
				for (int i = 0; i < list.Count; i++)
				{
					int num2 = list[i];
					Recipe recipe = GameApi.GetRecipe(num2);
					if (recipe != null && recipe.result != null)
					{
						string id = recipe.result.id;
						string text2 = GameApi.ItemDisplayName(id);
						if (text.Length <= 0 || id.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0 || text2.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0)
						{
							num++;
							if (GUILayout.Button(text2, this._buttonStyle, Array.Empty<GUILayoutOption>()))
							{
								string text3;
								bool flag = GameApi.GiveBlueprint(num2, out text3);
								if (flag)
								{
									text3 = L.T("已获得蓝图：", "Blueprint acquired: ") + text2;
								}
								this.SetStatus(text3, flag);
							}
						}
					}
				}
				if (num == 0)
				{
					GUILayout.Label(L.T("没有匹配的配方", "No matching recipes"), this._smallStyle, Array.Empty<GUILayoutOption>());
				}
			}
			GUILayout.EndScrollView();
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00005FF4 File Offset: 0x000041F4
		private void DrawCheatTab()
		{
			this._cheatScroll = GUILayout.BeginScrollView(this._cheatScroll, new GUILayoutOption[] { GUILayout.Height(this.S(520f)) });
			GUILayout.Label(L.T("战斗", "Combat"), this._labelStyle, Array.Empty<GUILayoutOption>());
			this.DrawToggle(L.T("无敌模式", "God Mode"), CheatState.GodMode, L.T("免疫子弹与摔伤；每帧把血量、脑部、意识、体温、内出血、感染等拉回安全值。已经断掉的肢体不会自动接回，需要接回请用顶部的「一键自愈」。", "Immune to bullets and fall damage; every frame it restores health, brain, consciousness, temperature, internal bleeding and infection. Dismembered limbs are NOT reattached — use \"Heal All\" for that."), delegate
			{
				CheatState.GodMode = !CheatState.GodMode;
				this.SetStatus(CheatState.GodMode ? L.T("无敌模式已开启", "God Mode ON") : L.T("无敌模式已关闭", "God Mode OFF"), true);
			});
			this.DrawToggle(L.T("无摔伤", "No Fall Damage"), CheatState.NoFallDamage, L.T("只跳过 Limb.ImpactDamage（坠落与撞击伤害），其他伤害照常结算。开启后摔落也不再砸坏脚下的方块。", "Only skips Limb.ImpactDamage (falling and impact damage); everything else still applies. Falling also stops breaking the blocks under you."), delegate
			{
				CheatState.NoFallDamage = !CheatState.NoFallDamage;
				this.SetStatus(CheatState.NoFallDamage ? L.T("无摔伤已开启", "No Fall Damage ON") : L.T("无摔伤已关闭", "No Fall Damage OFF"), true);
			});
			this.DrawToggle(L.T("一击必杀", "One-Hit Kill"), CheatState.OneHitKill, L.T("敌人受到任意一点伤害即死亡，玩家近战和枪械都生效。商人不在此范围内，避免误杀。", "Any damage kills an enemy instantly, with both melee and guns. Traders are excluded to prevent accidents."), delegate
			{
				CheatState.OneHitKill = !CheatState.OneHitKill;
				this.SetStatus(CheatState.OneHitKill ? L.T("一击必杀已开启", "One-Hit Kill ON") : L.T("一击必杀已关闭", "One-Hit Kill OFF"), true);
			});
			this.DrawToggle(L.T("冻结敌人", "Freeze Enemies"), CheatState.FreezeEnemies, L.T("关闭敌人身上的 AI 组件并每帧清零速度。敌人仍然可以被攻击、被拾取掉落。切换场景后会自动关闭。", "Disables enemy AI components and zeroes their velocity every frame. Enemies can still be shot and drop loot. Automatically turns off when the scene changes."), delegate
			{
				CheatState.SetFreezeEnemies(!CheatState.FreezeEnemies);
				this.SetStatus(CheatState.FreezeEnemies ? L.T("敌人已冻结", "Enemies frozen") : L.T("敌人已解冻", "Enemies unfrozen"), true);
			});
			GUILayout.Space(10f);
			GUILayout.Label(L.T("生存", "Survival"), this._labelStyle, Array.Empty<GUILayoutOption>());
			this.DrawToggle(L.T("生存需求锁定", "Survival Lock"), CheatState.SurvivalLock, L.T("饥饿、口渴、体力、精力每帧回满，等同于无限体力且不饿不渴不困。", "Hunger, thirst, stamina and energy refill every frame — effectively infinite stamina and no hunger, thirst or drowsiness."), delegate
			{
				CheatState.SurvivalLock = !CheatState.SurvivalLock;
				this.SetStatus(CheatState.SurvivalLock ? L.T("生存需求已锁定", "Survival lock ON") : L.T("生存需求已恢复", "Survival lock OFF"), true);
			});
			GUILayout.Space(12f);
			GUILayout.Label(L.T("传送", "Teleport"), this._labelStyle, Array.Empty<GUILayoutOption>());
			GUILayout.Label(string.Format(L.T("把鼠标指向目标位置，按 {0} 传送。目标点在实心方块内时会自动向上找到最近的空格。", "Point the cursor at the destination and press {0}. If the target is inside solid blocks, it will search upward for the nearest empty space."), HotkeySettings.Teleport), this._smallStyle, Array.Empty<GUILayoutOption>());
			if (GUILayout.Button(L.T("传送到当前鼠标位置", "Teleport to cursor"), this._buttonStyle, Array.Empty<GUILayoutOption>()))
			{
				this.TeleportToMouse();
			}
			GUILayout.Label(L.T("面板打开时游戏会暂停，鼠标通常停在面板上；远程传送建议先关闭面板，再用快捷键。", "The game pauses while the panel is open, so the cursor is usually over the panel. For long-range teleports, close the panel first and use the hotkey."), this._warnStyle, Array.Empty<GUILayoutOption>());
			GUILayout.Space(12f);
			GUILayout.Label(L.T("时间与节奏", "Time & Pace"), this._labelStyle, Array.Empty<GUILayoutOption>());
			GUILayout.Label(L.T("使用游戏自己的速度档位。面板打开时游戏是暂停的，选中的速度会在恢复游戏后生效。", "Uses the game's own speed presets. The panel pauses the game, so the chosen speed applies once the game resumes."), this._smallStyle, Array.Empty<GUILayoutOption>());
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			this.DrawSpeedButton(L.T("慢动作 0.16×", "Slowmo 0.16x"), 5);
			this.DrawSpeedButton(L.T("正常 1×", "Normal 1x"), 0);
			this.DrawSpeedButton(L.T("快 5×", "Fast 5x"), 1);
			this.DrawSpeedButton(L.T("极快 20×", "Super Fast 20x"), 2);
			GUILayout.EndHorizontal();
			GUILayout.Space(6f);
			this.DrawToggle(L.T("锁定速度", "Lock Speed"), CheatState.SpeedLock, L.T("开启后，游戏把速度重置回普通时会自动恢复成上面选定的档位。昏迷、濒死、死亡画面和 Milky 的慢动作不会被覆盖。", "When ON, the chosen speed is restored if the game resets back to Normal. Unconscious, dying, death screen and Milky's slow-mo are never overridden."), delegate
			{
				CheatState.SpeedLock = !CheatState.SpeedLock;
				if (CheatState.SpeedLock && !this._paused)
				{
					CheatState.ApplySpeed();
				}
				this.SetStatus(CheatState.SpeedLock ? L.T("速度锁定已开启", "Speed lock ON") : L.T("速度锁定已关闭", "Speed lock OFF"), true);
			});
			GUILayout.EndScrollView();
		}

		// Token: 0x0600006A RID: 106 RVA: 0x0000630C File Offset: 0x0000450C
		private void DrawSpeedButton(string label, PlayerCamera.SpeedType speed)
		{
			bool flag = CheatState.Speed == speed;
			if (GUILayout.Button((flag ? "● " : "○ ") + label, flag ? this._toggleOnStyle : this._toggleOffStyle, new GUILayoutOption[] { GUILayout.Height(this.S(30f)) }))
			{
				CheatState.Speed = speed;
				if (this._paused)
				{
					this._applySpeedOnResume = true;
				}
				else
				{
					CheatState.ApplySpeed();
				}
				this.SetStatus(L.T("游戏速度：", "Game speed: ") + label, true);
			}
		}

		// Token: 0x0600006B RID: 107 RVA: 0x000063A0 File Offset: 0x000045A0
		private void DrawToggle(string label, bool value, string description, Action toggle)
		{
			if (GUILayout.Button((value ? "● " : "○ ") + label + (value ? L.T("：开", ": ON") : L.T("：关", ": OFF")), value ? this._toggleOnStyle : this._toggleOffStyle, new GUILayoutOption[] { GUILayout.Height(this.S(30f)) }))
			{
				toggle();
			}
			GUILayout.Label(description, this._warnStyle, Array.Empty<GUILayoutOption>());
			GUILayout.Space(6f);
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00006438 File Offset: 0x00004638
		private void DrawSpawnTab()
		{
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			if (GUILayout.Button((this._spawnMode == 0) ? ("▸ " + L.T("物品", "Items")) : L.T("物品", "Items"), this._buttonStyle, Array.Empty<GUILayoutOption>()))
			{
				this._spawnMode = 0;
			}
			if (GUILayout.Button((this._spawnMode == 1) ? ("▸ " + L.T("敌人与商人", "Enemies & Traders")) : L.T("敌人与商人", "Enemies & Traders"), this._buttonStyle, Array.Empty<GUILayoutOption>()))
			{
				this._spawnMode = 1;
			}
			GUILayout.EndHorizontal();
			GUILayout.Space(8f);
			if (this._spawnMode == 0)
			{
				this.DrawSpawnItems();
				return;
			}
			this.DrawSpawnEntities();
		}

		// Token: 0x0600006D RID: 109 RVA: 0x0000650C File Offset: 0x0000470C
		private void DrawSpawnItems()
		{
			List<string> list = GameApi.AllItemIds();
			GUILayout.Label(string.Format(L.T("全部物品（共 {0} 种）：点击放入背包", "All items ({0}): click to put in inventory"), list.Count), this._labelStyle, Array.Empty<GUILayoutOption>());
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.Label(L.T("搜索", "Search"), this._labelStyle, new GUILayoutOption[] { GUILayout.Width(this.S(72f)) });
			this._spawnSearch = GUILayout.TextField(this._spawnSearch ?? string.Empty, this._textStyle, new GUILayoutOption[] { GUILayout.Height(this.S(26f)) });
			if (GUILayout.Button(L.T("清空", "Clear"), this._buttonStyle, new GUILayoutOption[] { GUILayout.Width(this.S(64f)) }))
			{
				this._spawnSearch = string.Empty;
			}
			GUILayout.EndHorizontal();
			List<string> list2 = this.FilterIds(list, this._spawnSearch);
			this._spawnScroll = GUILayout.BeginScrollView(this._spawnScroll, new GUILayoutOption[] { GUILayout.Height(this.S(330f)) });
			if (list2.Count == 0)
			{
				GUILayout.Label((list.Count == 0) ? L.T("未进入游戏，或没有找到物品数据", "Not in game, or no item data found") : L.T("没有匹配的物品", "No matching items"), this._smallStyle, Array.Empty<GUILayoutOption>());
			}
			else
			{
				for (int i = 0; i < list2.Count; i++)
				{
					string text = list2[i];
					string text2 = GameApi.ItemDisplayName(text);
					if (GUILayout.Button(string.Equals(text2, text, StringComparison.OrdinalIgnoreCase) ? text : (text2 + "  (" + text + ")"), this._buttonStyle, Array.Empty<GUILayoutOption>()))
					{
						string text3;
						bool flag = GameApi.GiveItem(text, out text3);
						this.SetStatus(text3, flag);
					}
				}
			}
			GUILayout.EndScrollView();
			GUILayout.Space(10f);
			GUILayout.Label(L.T("自定义物品 ID", "Custom item ID"), this._labelStyle, Array.Empty<GUILayoutOption>());
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			this._customItemId = GUILayout.TextField(this._customItemId ?? string.Empty, this._textStyle, new GUILayoutOption[] { GUILayout.Height(this.S(26f)) });
			if (GUILayout.Button(L.T("放入背包", "To inventory"), this._buttonStyle, new GUILayoutOption[] { GUILayout.Width(this.S(130f)) }))
			{
				string text4;
				bool flag2 = GameApi.GiveItem((this._customItemId ?? string.Empty).Trim(), out text4);
				this.SetStatus(text4, flag2);
			}
			if (GUILayout.Button(L.T("生成在鼠标处", "Spawn at cursor"), this._buttonStyle, new GUILayoutOption[] { GUILayout.Width(this.S(150f)) }))
			{
				this.QueueSpawn((this._customItemId ?? string.Empty).Trim(), true);
			}
			GUILayout.EndHorizontal();
			GUILayout.Label(L.T("点「生成在鼠标处」后有 3 秒时间把鼠标移到目标处，到点在当前鼠标位置生成。", "After clicking \"Spawn at cursor\" you have 3 seconds to move the cursor to the target; it spawns where the cursor is at that moment."), this._warnStyle, Array.Empty<GUILayoutOption>());
			this.DrawPendingSpawn();
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00006834 File Offset: 0x00004A34
		private void DrawSpawnEntities()
		{
			GUILayout.Label(L.T("点任意一项后有 3 秒时间把鼠标移到目标处，到点在当前鼠标位置生成；落在实心方块里会自动向上找空格。", "After clicking an entry you have 3 seconds to move the cursor to the target; it spawns there, searching upward if inside blocks."), this._smallStyle, Array.Empty<GUILayoutOption>());
			this.DrawPendingSpawn();
			GUILayout.Label(L.T("商人", "Traders"), this._labelStyle, Array.Empty<GUILayoutOption>());
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			for (int i = 1; i <= 3; i++)
			{
				int num = i;
				if (GUILayout.Button(L.T("商人 ", "Trader ") + i.ToString(), this._buttonStyle, Array.Empty<GUILayoutOption>()))
				{
					this.QueueSpawn("trader" + num.ToString(), false);
				}
			}
			GUILayout.EndHorizontal();
			this._entityScroll = GUILayout.BeginScrollView(this._entityScroll, new GUILayoutOption[] { GUILayout.Height(this.S(330f)) });
			GUILayout.Label(L.T("生物", "Creatures"), this._labelStyle, Array.Empty<GUILayoutOption>());
			for (int j = 0; j < PanelBehaviour.CreatureEntries.Length; j++)
			{
				PanelBehaviour.SpawnEntry spawnEntry = PanelBehaviour.CreatureEntries[j];
				if (GUILayout.Button(spawnEntry.Label(), this._buttonStyle, Array.Empty<GUILayoutOption>()))
				{
					this.QueueSpawn(spawnEntry.Id, false);
				}
			}
			GUILayout.Space(8f);
			GUILayout.Label(L.T("装置与陷阱", "Devices & traps"), this._labelStyle, Array.Empty<GUILayoutOption>());
			for (int k = 0; k < PanelBehaviour.DeviceEntries.Length; k++)
			{
				PanelBehaviour.SpawnEntry spawnEntry2 = PanelBehaviour.DeviceEntries[k];
				if (GUILayout.Button(spawnEntry2.Label(), this._buttonStyle, Array.Empty<GUILayoutOption>()))
				{
					this.QueueSpawn(spawnEntry2.Id, false);
				}
			}
			GUILayout.EndScrollView();
			GUILayout.Space(8f);
			GUILayout.Label(L.T("自定义预设 ID（Resources 里的名字）", "Custom prefab ID (name inside Resources)"), this._labelStyle, Array.Empty<GUILayoutOption>());
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			this._customPrefabId = GUILayout.TextField(this._customPrefabId ?? string.Empty, this._textStyle, new GUILayoutOption[] { GUILayout.Height(this.S(26f)) });
			if (GUILayout.Button(L.T("生成在鼠标处", "Spawn at cursor"), this._buttonStyle, new GUILayoutOption[] { GUILayout.Width(this.S(150f)) }))
			{
				this.QueueSpawn((this._customPrefabId ?? string.Empty).Trim(), false);
			}
			GUILayout.EndHorizontal();
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00006AA8 File Offset: 0x00004CA8
		private void DrawSettingsTab()
		{
			this._settingsScroll = GUILayout.BeginScrollView(this._settingsScroll, new GUILayoutOption[] { GUILayout.Height(this.S(520f)) });
			GUILayout.Label(L.T("快捷键", "Hotkeys"), this._labelStyle, Array.Empty<GUILayoutOption>());
			GUILayout.Label(L.T("点击「修改」后按下新按键，按 Esc 取消。修改会立即写入 BepInEx\\config\\CasualtiesCheatPanel.cfg，重启后依然生效。", "Click \"Change\", then press the new key. Press Esc to cancel. Changes are written to BepInEx\\config\\CasualtiesCheatPanel.cfg immediately and persist across restarts."), this._smallStyle, Array.Empty<GUILayoutOption>());
			GUILayout.Space(8f);
			for (int i = 0; i < 4; i++)
			{
				GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
				GUILayout.Label(HotkeySettings.NameOf(i), this._labelStyle, new GUILayoutOption[] { GUILayout.Width(this.S(150f)) });
				GUILayout.Label((this._rebindIndex == i) ? L.T("等待按键…", "Press a key…") : HotkeySettings.KeyOf(i).ToString(), this._labelStyle, new GUILayoutOption[] { GUILayout.Width(this.S(130f)) });
				if (GUILayout.Button((this._rebindIndex == i) ? L.T("取消", "Cancel") : L.T("修改", "Change"), this._buttonStyle, new GUILayoutOption[] { GUILayout.Width(this.S(96f)) }))
				{
					this._rebindIndex = ((this._rebindIndex == i) ? (-1) : i);
				}
				GUILayout.EndHorizontal();
			}
			GUILayout.Space(10f);
			if (GUILayout.Button(L.T("恢复默认快捷键", "Reset hotkeys to defaults"), this._buttonStyle, Array.Empty<GUILayoutOption>()))
			{
				HotkeySettings.ResetToDefaults();
				this.SetStatus(L.T("快捷键已恢复默认", "Hotkeys reset to defaults"), true);
			}
			GUILayout.Space(16f);
			GUILayout.Label(L.T("界面语言", "Language"), this._labelStyle, Array.Empty<GUILayoutOption>());
			GUILayout.Label(L.T("当前：中文。点击标题栏右侧的 English 切换到英文。", "Current: English. Click 中文 in the title bar to switch to Chinese."), this._smallStyle, Array.Empty<GUILayoutOption>());
			GUILayout.Space(18f);
			GUILayout.Label(L.T("信息", "Info"), this._labelStyle, Array.Empty<GUILayoutOption>());
			GUILayout.Label(string.Format(L.T("控制面板 {0}（BepInEx 5 / Unity 2022）", "Panel {0} (BepInEx 5 / Unity 2022)"), "1.2.0"), this._smallStyle, Array.Empty<GUILayoutOption>());
			GUILayout.Label(L.T("存档目录：BepInEx\\plugins\\CasualtiesCheatPanel\\saves\\", "Save folder: BepInEx\\plugins\\CasualtiesCheatPanel\\saves\\"), this._smallStyle, Array.Empty<GUILayoutOption>());
			GUILayout.Label(L.T("配置文件：BepInEx\\config\\CasualtiesCheatPanel.cfg", "Config file: BepInEx\\config\\CasualtiesCheatPanel.cfg"), this._smallStyle, Array.Empty<GUILayoutOption>());
			GUILayout.Space(10f);
			GUILayout.Label(L.T("注意：多个存档类 mod（如 Save Anywhere）会同时改写原生存档，请只保留一套存档系统，否则读档可能错层。", "Note: other save mods (e.g. Save Anywhere) also rewrite the native save file. Keep only one save system, or loading may land on the wrong layer."), this._warnStyle, Array.Empty<GUILayoutOption>());
			GUILayout.EndScrollView();
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00006D74 File Offset: 0x00004F74
		private void DrawSaveTab()
		{
			GUILayout.Label(string.Format(L.T("存档槽位（{0} 快速存到槽位 1 / {1} 连按两次读档）", "Save slots ({0} quick-saves to slot 1 / press {1} twice to load)"), HotkeySettings.QuickSave, HotkeySettings.QuickLoad), this._labelStyle, Array.Empty<GUILayoutOption>());
			this._saveScroll = GUILayout.BeginScrollView(this._saveScroll, new GUILayoutOption[] { GUILayout.Height(this.S(520f)) });
			for (int i = 0; i < 5; i++)
			{
				this.DrawSlot(i);
			}
			GUILayout.EndScrollView();
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00006DFC File Offset: 0x00004FFC
		private void DrawSlot(int index)
		{
			GUILayout.BeginVertical(GUI.skin.box, Array.Empty<GUILayoutOption>());
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.Label(string.Format(L.T("槽位 {0}", "Slot {0}"), index + 1), this._labelStyle, new GUILayoutOption[] { GUILayout.Width(this.S(84f)) });
			if (GUILayout.Button(L.T("保存", "Save"), this._buttonStyle, new GUILayoutOption[] { GUILayout.Width(this.S(64f)) }))
			{
				string text;
				bool flag = SaveSlots.SaveToSlot(index, out text);
				this.SetStatus(text, flag);
			}
			bool flag2 = SaveSlots.HasSlot(index);
			bool enabled = GUI.enabled;
			GUI.enabled = flag2;
			if (GUILayout.Button(L.T("读取", "Load"), this._buttonStyle, new GUILayoutOption[] { GUILayout.Width(this.S(64f)) }))
			{
				this._pendingLoad = index;
			}
			if (GUILayout.Button(L.T("删除", "Delete"), this._buttonStyle, new GUILayoutOption[] { GUILayout.Width(this.S(72f)) }))
			{
				string text2;
				bool flag3 = SaveSlots.DeleteSlot(index, out text2);
				this.SetStatus(text2, flag3);
				if (this._pendingLoad == index)
				{
					this._pendingLoad = -1;
				}
			}
			GUI.enabled = enabled;
			GUILayout.EndHorizontal();
			if (flag2)
			{
				GUILayout.Label(PanelBehaviour.FirstLine(SaveSlots.ReadMeta(index)), this._smallStyle, Array.Empty<GUILayoutOption>());
			}
			if (this._pendingLoad == index)
			{
				GUILayout.Label(L.T("读取会丢弃当前未保存的进度，确认吗？", "Loading discards unsaved progress. Continue?"), this._smallStyle, Array.Empty<GUILayoutOption>());
				GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
				if (GUILayout.Button(L.T("确认读取", "Confirm"), this._buttonStyle, Array.Empty<GUILayoutOption>()))
				{
					string text3;
					bool flag4 = SaveSlots.LoadFromSlot(index, out text3);
					this._pendingLoad = -1;
					if (flag4)
					{
						this._visible = false;
						this._restoring = true;
						this._restoreMessage = L.T("正在加载场景…", "Loading scene…");
						this.SetPaused(false);
					}
					this.SetStatus(text3, flag4);
				}
				if (GUILayout.Button(L.T("取消", "Cancel"), this._buttonStyle, Array.Empty<GUILayoutOption>()))
				{
					this._pendingLoad = -1;
				}
				GUILayout.EndHorizontal();
			}
			GUILayout.EndVertical();
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00007050 File Offset: 0x00005250
		private static string FirstLine(string text)
		{
			if (string.IsNullOrEmpty(text))
			{
				return L.T("（无信息）", "(no info)");
			}
			int num = text.IndexOfAny(new char[] { '\r', '\n' });
			if (num >= 0)
			{
				return text.Substring(0, num);
			}
			return text;
		}

		// Token: 0x04000025 RID: 37
		private bool _visible;

		// Token: 0x04000026 RID: 38
		private bool _paused;

		// Token: 0x04000027 RID: 39
		private float _savedTimeScale = 1f;

		// Token: 0x04000028 RID: 40
		private Font _font;

		// Token: 0x04000029 RID: 41
		private GUIStyle _windowStyle;

		// Token: 0x0400002A RID: 42
		private GUIStyle _titleStyle;

		// Token: 0x0400002B RID: 43
		private GUIStyle _labelStyle;

		// Token: 0x0400002C RID: 44
		private GUIStyle _smallStyle;

		// Token: 0x0400002D RID: 45
		private GUIStyle _buttonStyle;

		// Token: 0x0400002E RID: 46
		private GUIStyle _loadingTitleStyle;

		// Token: 0x0400002F RID: 47
		private GUIStyle _loadingSubStyle;

		// Token: 0x04000030 RID: 48
		private GUIStyle _warnStyle;

		// Token: 0x04000031 RID: 49
		private GUIStyle _textStyle;

		// Token: 0x04000032 RID: 50
		private GUIStyle _toggleOnStyle;

		// Token: 0x04000033 RID: 51
		private GUIStyle _toggleOffStyle;

		// Token: 0x04000034 RID: 52
		private bool _stylesReady;

		// Token: 0x04000035 RID: 53
		private float _uiScale = 1f;

		// Token: 0x04000036 RID: 54
		private bool _restoring;

		// Token: 0x04000037 RID: 55
		private string _restoreMessage = string.Empty;

		// Token: 0x04000038 RID: 56
		private readonly List<string> _gunIds = new List<string>();

		// Token: 0x04000039 RID: 57
		private readonly List<string> _drugIds = new List<string>();

		// Token: 0x0400003A RID: 58
		private readonly List<string> _armorIds = new List<string>();

		// Token: 0x0400003B RID: 59
		private readonly List<string> _foodIds = new List<string>();

		// Token: 0x0400003C RID: 60
		private readonly List<string> _toolIds = new List<string>();

		// Token: 0x0400003D RID: 61
		private readonly List<string> _bagIds = new List<string>();

		// Token: 0x0400003E RID: 62
		private Vector2 _gunScroll;

		// Token: 0x0400003F RID: 63
		private Vector2 _drugScroll;

		// Token: 0x04000040 RID: 64
		private Vector2 _armorScroll;

		// Token: 0x04000041 RID: 65
		private Vector2 _foodScroll;

		// Token: 0x04000042 RID: 66
		private Vector2 _toolScroll;

		// Token: 0x04000043 RID: 67
		private Vector2 _blueprintScroll;

		// Token: 0x04000044 RID: 68
		private Vector2 _bagScroll;

		// Token: 0x04000045 RID: 69
		private Vector2 _saveScroll;

		// Token: 0x04000046 RID: 70
		private Vector2 _cheatScroll;

		// Token: 0x04000047 RID: 71
		private Vector2 _settingsScroll;

		// Token: 0x04000048 RID: 72
		private Vector2 _spawnScroll;

		// Token: 0x04000049 RID: 73
		private Vector2 _entityScroll;

		// Token: 0x0400004A RID: 74
		private int _spawnMode;

		// Token: 0x0400004B RID: 75
		private string _spawnSearch = string.Empty;

		// Token: 0x0400004C RID: 76
		private string _customItemId = string.Empty;

		// Token: 0x0400004D RID: 77
		private string _customPrefabId = string.Empty;

		// Token: 0x0400004E RID: 78
		private bool _applySpeedOnResume;

		// Token: 0x0400004F RID: 79
		private const float SpawnDelay = 3f;

		// Token: 0x04000050 RID: 80
		private string _pendingSpawn = string.Empty;

		// Token: 0x04000051 RID: 81
		private bool _pendingSpawnIsItem;

		// Token: 0x04000052 RID: 82
		private float _pendingSpawnAt;

		// Token: 0x04000053 RID: 83
		private float _listRefreshAt;

		// Token: 0x04000054 RID: 84
		private int _tab;

		// Token: 0x04000055 RID: 85
		private bool _confirmQuit;

		// Token: 0x04000056 RID: 86
		private string _search = string.Empty;

		// Token: 0x04000057 RID: 87
		private int _rebindIndex = -1;

		// Token: 0x04000058 RID: 88
		private float _hotkeyBlockUntil;

		// Token: 0x04000059 RID: 89
		private string _status = string.Empty;

		// Token: 0x0400005A RID: 90
		private float _statusUntil;

		// Token: 0x0400005B RID: 91
		private int _pendingLoad = -1;

		// Token: 0x0400005C RID: 92
		private const int QuickSlot = 0;

		// Token: 0x0400005D RID: 93
		private float _lastQuickLoadRequest;

		// Token: 0x0400005E RID: 94
		private bool _guiRenderLogged;

		// Token: 0x0400005F RID: 95
		private static readonly PanelBehaviour.SpawnEntry[] CreatureEntries = new PanelBehaviour.SpawnEntry[]
		{
			new PanelBehaviour.SpawnEntry("shadecrawler", "穴居爬行者", "Shade Crawler"),
			new PanelBehaviour.SpawnEntry("wallbiter", "壁咬者", "Wall Biter"),
			new PanelBehaviour.SpawnEntry("thornbackyoung", "幼年刺背", "Young Thornback"),
			new PanelBehaviour.SpawnEntry("thornbackelder", "成年刺背", "Elder Thornback"),
			new PanelBehaviour.SpawnEntry("overgrowntick", "过度生长蜱", "Overgrown Tick"),
			new PanelBehaviour.SpawnEntry("caveticks", "洞穴蜱", "Cave Ticks"),
			new PanelBehaviour.SpawnEntry("snowstrider", "雪行者", "Snow Strider")
		};

		// Token: 0x04000060 RID: 96
		private static readonly PanelBehaviour.SpawnEntry[] DeviceEntries = new PanelBehaviour.SpawnEntry[]
		{
			new PanelBehaviour.SpawnEntry("turret", "炮塔", "Turret"),
			new PanelBehaviour.SpawnEntry("sidestabber", "侧刺装置", "Side Stabber"),
			new PanelBehaviour.SpawnEntry("spikestabber", "尖刺陷阱", "Spike Stabber"),
			new PanelBehaviour.SpawnEntry("beartrap", "捕熊夹", "Bear Trap"),
			new PanelBehaviour.SpawnEntry("landmine", "地雷", "Landmine"),
			new PanelBehaviour.SpawnEntry("gunmine", "枪雷", "Gun Mine"),
			new PanelBehaviour.SpawnEntry("geyser", "喷气口", "Geyser"),
			new PanelBehaviour.SpawnEntry("fan", "风扇", "Fan"),
			new PanelBehaviour.SpawnEntry("sawblade", "锯片", "Sawblade"),
			new PanelBehaviour.SpawnEntry("coil", "线圈", "Coil")
		};

		// Token: 0x02000012 RID: 18
		private sealed class SpawnEntry
		{
			// Token: 0x060000B2 RID: 178 RVA: 0x00008DAD File Offset: 0x00006FAD
			internal SpawnEntry(string id, string zh, string en)
			{
				this.Id = id;
				this.Zh = zh;
				this.En = en;
			}

			// Token: 0x060000B3 RID: 179 RVA: 0x00008DCA File Offset: 0x00006FCA
			internal string Label()
			{
				return L.T(this.Zh, this.En) + "  (" + this.Id + ")";
			}

			// Token: 0x0400007B RID: 123
			internal readonly string Id;

			// Token: 0x0400007C RID: 124
			internal readonly string Zh;

			// Token: 0x0400007D RID: 125
			internal readonly string En;
		}
	}
}
