using System;
using UnityEngine;

// Token: 0x020012D2 RID: 4818
public class NGuiWdwInGameHUD : MonoBehaviour
{
	// Token: 0x1700124C RID: 4684
	// (get) Token: 0x06009881 RID: 39041 RVA: 0x00399921 File Offset: 0x00397B21
	public GameManager gameManager
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return GameManager.Instance;
		}
	}

	// Token: 0x06009882 RID: 39042 RVA: 0x00399928 File Offset: 0x00397B28
	[PublicizedFrom(EAccessModifier.Protected)]
	public void Awake()
	{
		this.playerUI = base.GetComponentInParent<LocalPlayerUI>();
	}

	// Token: 0x06009883 RID: 39043 RVA: 0x00399938 File Offset: 0x00397B38
	[PublicizedFrom(EAccessModifier.Protected)]
	public void Start()
	{
		NGuiAction nguiAction = new NGuiAction("DebugSpawn", PlayerActionsGlobal.Instance.DebugSpawn);
		nguiAction.SetClickActionDelegate(delegate
		{
			this.playerUI.windowManager.SwitchVisible(XUiC_SpawnMenu.ID, true);
		});
		nguiAction.SetIsEnabledDelegate(() => GamePrefs.GetBool(EnumGamePrefs.DebugMenuEnabled));
		NGuiAction nguiAction2 = new NGuiAction("DebugGameEvent", PlayerActionsGlobal.Instance.DebugGameEvent);
		nguiAction2.SetClickActionDelegate(delegate
		{
			this.playerUI.windowManager.SwitchVisible(XUiC_GameEventMenu.ID, true);
		});
		nguiAction2.SetIsEnabledDelegate(() => GamePrefs.GetBool(EnumGamePrefs.DebugMenuEnabled));
		NGuiAction nguiAction3 = new NGuiAction("SwitchHUD", PlayerActionsGlobal.Instance.SwitchHUD);
		nguiAction3.SetClickActionDelegate(delegate
		{
			this.playerUI.windowManager.ToggleHUDEnabled();
		});
		this.playerUI.windowManager.AddGlobalAction(nguiAction);
		this.playerUI.windowManager.AddGlobalAction(nguiAction2);
		this.playerUI.windowManager.AddGlobalAction(nguiAction3);
	}

	// Token: 0x06009884 RID: 39044 RVA: 0x00399A3C File Offset: 0x00397C3C
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnEnable()
	{
		this.playerEntity = this.playerUI.entityPlayer;
		this.playerUI.OnEntityPlayerLocalAssigned += this.HandleEntityPlayerLocalAssigned;
	}

	// Token: 0x06009885 RID: 39045 RVA: 0x00399A66 File Offset: 0x00397C66
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnDisable()
	{
		this.playerUI.OnEntityPlayerLocalAssigned -= this.HandleEntityPlayerLocalAssigned;
	}

	// Token: 0x06009886 RID: 39046 RVA: 0x00399A7F File Offset: 0x00397C7F
	[PublicizedFrom(EAccessModifier.Private)]
	public void HandleEntityPlayerLocalAssigned(EntityPlayerLocal _entity)
	{
		this.playerEntity = _entity;
	}

	// Token: 0x06009887 RID: 39047 RVA: 0x00399A88 File Offset: 0x00397C88
	[PublicizedFrom(EAccessModifier.Protected)]
	public void OnGUI()
	{
		if (!this.gameManager.gameStateManager.IsGameStarted())
		{
			return;
		}
		string @string = GameStats.GetString(EnumGameStats.ShowWindow);
		if (!string.IsNullOrEmpty(@string))
		{
			if (!this.playerUI.windowManager.IsWindowOpen(@string))
			{
				this.playerUI.windowManager.Open(@string, false);
				this.wdwOpenedOnGameStatsShowWindow = @string;
			}
		}
		else if (this.wdwOpenedOnGameStatsShowWindow != null)
		{
			this.playerUI.windowManager.Close(this.wdwOpenedOnGameStatsShowWindow);
			this.wdwOpenedOnGameStatsShowWindow = null;
		}
		if (this.playerEntity != null)
		{
			this.playerEntity.OnHUD();
		}
		if (!this.playerUI.windowManager.IsHUDEnabled())
		{
			return;
		}
		int @int = GameStats.GetInt(EnumGameStats.GameState);
		if (@int != 1)
		{
		}
	}

	// Token: 0x04007232 RID: 29234
	public Texture2D[] overlayDamageTextures = new Texture2D[8];

	// Token: 0x04007233 RID: 29235
	public Texture2D[] overlayDamageBloodDrops = new Texture2D[3];

	// Token: 0x04007234 RID: 29236
	public Texture2D CrosshairTexture;

	// Token: 0x04007235 RID: 29237
	public Texture2D CrosshairDamage;

	// Token: 0x04007236 RID: 29238
	public Texture2D CrosshairUpgrade;

	// Token: 0x04007237 RID: 29239
	public Texture2D CrosshairRepair;

	// Token: 0x04007238 RID: 29240
	public Texture2D CrosshairAiming;

	// Token: 0x04007239 RID: 29241
	public Texture2D CrosshairPowerSource;

	// Token: 0x0400723A RID: 29242
	public Texture2D CrosshairPowerItem;

	// Token: 0x0400723B RID: 29243
	public Texture2D[] StealthIcons = new Texture2D[5];

	// Token: 0x0400723C RID: 29244
	public Texture2D[] StealthOverlays = new Texture2D[2];

	// Token: 0x0400723D RID: 29245
	public Texture2D CrosshairBlocked;

	// Token: 0x0400723E RID: 29246
	public Texture2D CrosshairDot;

	// Token: 0x0400723F RID: 29247
	public Texture2D CrosshairSquare;

	// Token: 0x04007240 RID: 29248
	public Transform FocusCube;

	// Token: 0x04007241 RID: 29249
	public float crosshairAlpha = 1f;

	// Token: 0x04007242 RID: 29250
	public bool showCrosshair = true;

	// Token: 0x04007243 RID: 29251
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public string wdwOpenedOnGameStatsShowWindow;

	// Token: 0x04007244 RID: 29252
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public EntityPlayerLocal playerEntity;

	// Token: 0x04007245 RID: 29253
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public LocalPlayerUI playerUI;
}
