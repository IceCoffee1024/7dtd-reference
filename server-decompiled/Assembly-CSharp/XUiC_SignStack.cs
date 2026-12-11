using System;
using InControl;
using Platform;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02001070 RID: 4208
[global::UnityEngine.Scripting.Preserve]
public class XUiC_SignStack : XUiC_SelectableEntry
{
	// Token: 0x17000FA4 RID: 4004
	// (get) Token: 0x06008530 RID: 34096 RVA: 0x0032DB2F File Offset: 0x0032BD2F
	// (set) Token: 0x06008531 RID: 34097 RVA: 0x0032DB37 File Offset: 0x0032BD37
	[XuiXmlAttribute("select_color", false)]
	public Color32 SelectColor
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	} = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);

	// Token: 0x17000FA5 RID: 4005
	// (get) Token: 0x06008532 RID: 34098 RVA: 0x0032DB40 File Offset: 0x0032BD40
	// (set) Token: 0x06008533 RID: 34099 RVA: 0x0032DB48 File Offset: 0x0032BD48
	[XuiXmlAttribute("background_color", false)]
	public Color32 BackgroundColor
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	} = new Color32(96, 96, 96, byte.MaxValue);

	// Token: 0x17000FA6 RID: 4006
	// (get) Token: 0x06008534 RID: 34100 RVA: 0x0032DB51 File Offset: 0x0032BD51
	// (set) Token: 0x06008535 RID: 34101 RVA: 0x0032DB59 File Offset: 0x0032BD59
	[XuiXmlAttribute("highlight_color", false)]
	public Color32 HighlightColor
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	} = new Color32(222, 206, 163, byte.MaxValue);

	// Token: 0x17000FA7 RID: 4007
	// (get) Token: 0x06008536 RID: 34102 RVA: 0x0032DB62 File Offset: 0x0032BD62
	// (set) Token: 0x06008537 RID: 34103 RVA: 0x0032DB6A File Offset: 0x0032BD6A
	[XuiXmlAttribute("lib_marker_color_default", false)]
	public Color32 LibraryMarkerColorDefault
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000FA8 RID: 4008
	// (get) Token: 0x06008538 RID: 34104 RVA: 0x0032DB73 File Offset: 0x0032BD73
	// (set) Token: 0x06008539 RID: 34105 RVA: 0x0032DB7B File Offset: 0x0032BD7B
	[XuiXmlAttribute("lib_marker_color_own", false)]
	public Color32 LibraryMarkerColorOwn
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000FA9 RID: 4009
	// (get) Token: 0x0600853A RID: 34106 RVA: 0x0032DB84 File Offset: 0x0032BD84
	// (set) Token: 0x0600853B RID: 34107 RVA: 0x0032DB8C File Offset: 0x0032BD8C
	[XuiXmlAttribute("lib_marker_color_allies", false)]
	public Color32 LibraryMarkerColorAllies
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000FAA RID: 4010
	// (get) Token: 0x0600853C RID: 34108 RVA: 0x0032DB95 File Offset: 0x0032BD95
	// (set) Token: 0x0600853D RID: 34109 RVA: 0x0032DB9D File Offset: 0x0032BD9D
	[XuiXmlAttribute("lib_marker_color_prefab", false)]
	public Color32 LibraryMarkerColorPrefab
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000FAB RID: 4011
	// (get) Token: 0x0600853E RID: 34110 RVA: 0x0032DBA6 File Offset: 0x0032BDA6
	// (set) Token: 0x0600853F RID: 34111 RVA: 0x0032DBAE File Offset: 0x0032BDAE
	[XuiXmlAttribute("lib_marker_color_all_prefabs", false)]
	public Color32 LibraryMarkerColorAllPrefabs
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000FAC RID: 4012
	// (get) Token: 0x06008540 RID: 34112 RVA: 0x0032DBB7 File Offset: 0x0032BDB7
	public SignData SignData
	{
		get
		{
			return this.signData;
		}
	}

	// Token: 0x17000FAD RID: 4013
	// (get) Token: 0x06008541 RID: 34113 RVA: 0x0032DBBF File Offset: 0x0032BDBF
	public string LibraryName
	{
		get
		{
			return this.libraryName;
		}
	}

	// Token: 0x06008542 RID: 34114 RVA: 0x0032DBC8 File Offset: 0x0032BDC8
	public XUiC_SignStack()
	{
		this.IsDirty = true;
	}

	// Token: 0x17000FAE RID: 4014
	// (get) Token: 0x06008543 RID: 34115 RVA: 0x0032DC36 File Offset: 0x0032BE36
	// (set) Token: 0x06008544 RID: 34116 RVA: 0x0032DC40 File Offset: 0x0032BE40
	public GlobalSignId SignId
	{
		get
		{
			return this.signId;
		}
		set
		{
			if (this.signId != value)
			{
				this.signId = value;
				this.IsDirty = true;
				if (!this.signId.IsValid)
				{
					this.SetItemNameText("");
					this.libraryColor = this.BackgroundColor;
				}
				else
				{
					this.libraryName = SignDataManager.GetLibraryNiceName(this.signId);
					if (!SignDataManager.Instance.TryGetSignData(this.signId, out this.signData))
					{
						this.SetItemNameText("");
						this.libraryColor = this.BackgroundColor;
						Log.Error("Failed to retrieve sign data for global id: '" + this.signId.ToString() + "'.");
					}
					else
					{
						this.SetItemNameText(this.signData.name + " (" + this.libraryName + ")");
						this.libraryColor = this.GetLibraryMarkerColor(this.signId.libraryId);
					}
				}
			}
			this.signMaterial.IsVisible = this.signId.IsValid;
			base.ViewComponent.Enabled = this.signId.IsValid;
			this.SetColor(this.libraryColor);
			base.RefreshBindings();
		}
	}

	// Token: 0x06008545 RID: 34117 RVA: 0x0032DD78 File Offset: 0x0032BF78
	[PublicizedFrom(EAccessModifier.Private)]
	public Color32 GetLibraryMarkerColor(string libraryId)
	{
		if (libraryId == "[D]")
		{
			return this.LibraryMarkerColorDefault;
		}
		if (libraryId == "[U]" || libraryId == PlatformManager.InternalLocalUserIdentifier.CombinedString)
		{
			return this.LibraryMarkerColorOwn;
		}
		if (SignDataManager.IsPlayerLibraryId(libraryId))
		{
			return this.LibraryMarkerColorAllies;
		}
		if (!(libraryId == XUiC_SignStack.GetCurrentPrefabName()))
		{
			return this.LibraryMarkerColorAllPrefabs;
		}
		return this.LibraryMarkerColorPrefab;
	}

	// Token: 0x06008546 RID: 34118 RVA: 0x0032DDE8 File Offset: 0x0032BFE8
	[PublicizedFrom(EAccessModifier.Private)]
	public static string GetCurrentPrefabName()
	{
		if (PrefabEditModeManager.Instance.IsActive())
		{
			return PrefabEditModeManager.Instance.LoadedPrefab.FileNameNoExtension;
		}
		World world = GameManager.Instance.World;
		if (world == null)
		{
			return null;
		}
		EntityPlayerLocal primaryPlayer = world.GetPrimaryPlayer();
		if (primaryPlayer == null)
		{
			return null;
		}
		PrefabInstance prefab = primaryPlayer.prefab;
		if (prefab == null)
		{
			return null;
		}
		return prefab.location.FileNameNoExtension;
	}

	// Token: 0x06008547 RID: 34119 RVA: 0x0032DE41 File Offset: 0x0032C041
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void SelectedChanged(bool isSelected)
	{
		if (!isSelected)
		{
			this.SetColor(this.libraryColor);
			return;
		}
		this.SetColor(this.SelectColor);
		Action<XUiC_SignStack> onBecameSelected = this.OnBecameSelected;
		if (onBecameSelected == null)
		{
			return;
		}
		onBecameSelected(this);
	}

	// Token: 0x06008548 RID: 34120 RVA: 0x0032DE70 File Offset: 0x0032C070
	[PublicizedFrom(EAccessModifier.Private)]
	public void SetColor(Color32 color)
	{
		this.background.Color = color;
	}

	// Token: 0x06008549 RID: 34121 RVA: 0x0032DE84 File Offset: 0x0032C084
	public override void Init()
	{
		base.Init();
		this.highlightOverlay = base.GetChildById("highlightOverlay").ViewComponent as XUiV_Sprite;
		this.background = base.GetChildById("background").ViewComponent as XUiV_Sprite;
		this.signMaterial = base.GetChildById("signMaterial").ViewComponent as XUiV_Texture;
		this.signMaterial.CreateMaterial("Game/SignTech/UI");
		XUiV_Texture xuiV_Texture = this.signMaterial;
		xuiV_Texture.OnRenderTexture = (UIDrawCall.OnRenderCallback)Delegate.Combine(xuiV_Texture.OnRenderTexture, new UIDrawCall.OnRenderCallback(this.OnWillRender));
		this.signMaterial.Texture = Texture2D.whiteTexture;
	}

	// Token: 0x0600854A RID: 34122 RVA: 0x0032DF2F File Offset: 0x0032C12F
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnWillRender(Material mat)
	{
		SignDataManager.Instance.TryApplyRenderingData(this.signId, 1f, mat, null, SignUIStyle.Standard);
	}

	// Token: 0x0600854B RID: 34123 RVA: 0x0032DF4C File Offset: 0x0032C14C
	public override void Update(float _dt)
	{
		base.Update(_dt);
		PlayerActionsGUI guiactions = this.xui.playerUI.playerInput.GUIActions;
		if (base.WindowGroup.isShowing)
		{
			CursorControllerAbs cursorController = this.xui.playerUI.CursorController;
			cursorController.GetScreenPosition();
			bool mouseButtonUp = cursorController.GetMouseButtonUp(UICamera.MouseButton.LeftButton);
			cursorController.GetMouseButtonDown(UICamera.MouseButton.LeftButton);
			cursorController.GetMouseButton(UICamera.MouseButton.LeftButton);
			cursorController.GetMouseButtonUp(UICamera.MouseButton.RightButton);
			cursorController.GetMouseButtonDown(UICamera.MouseButton.RightButton);
			cursorController.GetMouseButton(UICamera.MouseButton.RightButton);
			if (this.isOver && base.ViewComponent.UiTransformIsHovered && base.ViewComponent.EventOnPress)
			{
				if (guiactions.LastInputType == BindingSourceType.DeviceBindingSource)
				{
					if (guiactions.Submit.WasReleased)
					{
						GlobalSignId globalSignId = this.signId;
						base.IsSelected = true;
					}
				}
				else if (mouseButtonUp)
				{
					GlobalSignId globalSignId2 = this.signId;
					base.IsSelected = true;
				}
			}
			else
			{
				this.currentColor = this.libraryColor;
				if (this.highlightOverlay != null)
				{
					this.highlightOverlay.Color = this.BackgroundColor;
				}
				if (!base.IsSelected)
				{
					this.background.Color = this.currentColor;
				}
				if (this.isOver)
				{
					this.isOver = false;
				}
			}
		}
		if (this.IsDirty)
		{
			this.IsDirty = false;
		}
	}

	// Token: 0x0600854C RID: 34124 RVA: 0x0032E092 File Offset: 0x0032C292
	[PublicizedFrom(EAccessModifier.Private)]
	public void SetItemNameText(string name)
	{
		XUiView viewComponent = this.viewComponent;
		GlobalSignId globalSignId = this.signId;
		viewComponent.ToolTip = name;
	}

	// Token: 0x0600854D RID: 34125 RVA: 0x0032E0A8 File Offset: 0x0032C2A8
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void OnHovered(bool _isOver)
	{
		this.isOver = _isOver;
		if (!base.IsSelected)
		{
			if (_isOver)
			{
				this.background.Color = this.HighlightColor;
			}
			else
			{
				this.background.Color = this.libraryColor;
			}
		}
		base.OnHovered(_isOver);
	}

	// Token: 0x0600854E RID: 34126 RVA: 0x0008BC64 File Offset: 0x00089E64
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool GetBindingValueInternal(ref string value, string bindingName)
	{
		return base.GetBindingValueInternal(ref value, bindingName);
	}

	// Token: 0x040062CF RID: 25295
	[PublicizedFrom(EAccessModifier.Private)]
	public bool isOver;

	// Token: 0x040062D0 RID: 25296
	[PublicizedFrom(EAccessModifier.Private)]
	public Color32 currentColor;

	// Token: 0x040062D9 RID: 25305
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiV_Sprite highlightOverlay;

	// Token: 0x040062DA RID: 25306
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiV_Sprite background;

	// Token: 0x040062DB RID: 25307
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiV_Texture signMaterial;

	// Token: 0x040062DC RID: 25308
	[PublicizedFrom(EAccessModifier.Private)]
	public Color32 libraryColor;

	// Token: 0x040062DD RID: 25309
	public SignData signData;

	// Token: 0x040062DE RID: 25310
	public string libraryName;

	// Token: 0x040062DF RID: 25311
	public Action<XUiC_SignStack> OnBecameSelected;

	// Token: 0x040062E0 RID: 25312
	[PublicizedFrom(EAccessModifier.Private)]
	public GlobalSignId signId;
}
