using System;
using Audio;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000FD9 RID: 4057
[Preserve]
public class XUiC_PowerRangedTrapWindowGroup : XUiController
{
	// Token: 0x06007FAD RID: 32685 RVA: 0x00309BF4 File Offset: 0x00307DF4
	public override void Init()
	{
		base.Init();
		XUiController xuiController = base.GetChildByType<XUiC_WindowNonPagingHeader>();
		if (xuiController != null)
		{
			this.nonPagingHeader = (XUiC_WindowNonPagingHeader)xuiController;
		}
		xuiController = base.GetChildByType<XUiC_PowerRangedAmmoSlots>();
		if (xuiController != null)
		{
			this.ammoWindow = (XUiC_PowerRangedAmmoSlots)xuiController;
			this.ammoWindow.Owner = this;
		}
		xuiController = base.GetChildByType<XUiC_PowerRangedTrapOptions>();
		if (xuiController != null)
		{
			this.optionsWindow = (XUiC_PowerRangedTrapOptions)xuiController;
			this.optionsWindow.Owner = this;
		}
		xuiController = base.GetChildById("windowPowerCameraControlPreview");
		if (xuiController != null)
		{
			this.cameraWindowPreview = (XUiC_CameraWindow)xuiController;
			this.cameraWindowPreview.Owner = this;
		}
	}

	// Token: 0x17000F0D RID: 3853
	// (get) Token: 0x06007FAE RID: 32686 RVA: 0x00309C88 File Offset: 0x00307E88
	// (set) Token: 0x06007FAF RID: 32687 RVA: 0x00309C90 File Offset: 0x00307E90
	public TileEntityPoweredRangedTrap TileEntity
	{
		get
		{
			return this.tileEntity;
		}
		set
		{
			this.tileEntity = value;
			this.ammoWindow.TileEntity = this.tileEntity;
			if (this.tileEntity.PowerItemType == PowerItem.PowerItemTypes.RangedTrap)
			{
				this.optionsWindow.TileEntity = this.tileEntity;
			}
			this.cameraWindowPreview.TileEntity = this.tileEntity;
		}
	}

	// Token: 0x06007FB0 RID: 32688 RVA: 0x00309CE8 File Offset: 0x00307EE8
	public override void Update(float _dt)
	{
		base.Update(_dt);
		if (this.windowGroup.isShowing)
		{
			if (!this.xui.playerUI.playerInput.PermanentActions.Activate.IsPressed)
			{
				this.wasReleased = true;
			}
			if (this.wasReleased)
			{
				if (this.xui.playerUI.playerInput.PermanentActions.Activate.IsPressed)
				{
					this.activeKeyDown = true;
				}
				if (this.xui.playerUI.playerInput.PermanentActions.Activate.WasReleased && this.activeKeyDown)
				{
					this.activeKeyDown = false;
					if (!this.xui.playerUI.windowManager.IsInputActive())
					{
						this.xui.playerUI.windowManager.CloseAllOpenModalWindows(null, false);
					}
				}
			}
		}
	}

	// Token: 0x06007FB1 RID: 32689 RVA: 0x00309DC8 File Offset: 0x00307FC8
	public override void OnOpen()
	{
		if (base.ViewComponent != null && !base.ViewComponent.IsVisible)
		{
			base.ViewComponent.OnOpen();
			base.ViewComponent.IsVisible = true;
		}
		if (this.nonPagingHeader != null)
		{
			World world = GameManager.Instance.World;
			string localizedBlockName = this.tileEntity.GetChunk().GetBlock(this.tileEntity.localChunkPos).Block.GetLocalizedBlockName();
			this.nonPagingHeader.SetHeader(localizedBlockName);
		}
		this.xui.RecenterWindowGroup(this.windowGroup, false);
		for (int i = 0; i < this.children.Count; i++)
		{
			this.children[i].OnOpen();
		}
		if (!this.tileEntity.ShowTargeting)
		{
			this.optionsWindow.ViewComponent.IsVisible = false;
		}
		Manager.BroadcastPlayByLocalPlayer(this.TileEntity.ToWorldPos().ToVector3() + Vector3.one * 0.5f, "open_vending");
		this.IsDirty = true;
		this.TileEntity.Destroyed += this.TileEntity_Destroyed;
	}

	// Token: 0x06007FB2 RID: 32690 RVA: 0x00309EF8 File Offset: 0x003080F8
	public override void OnClose()
	{
		base.OnClose();
		this.wasReleased = false;
		this.activeKeyDown = false;
		Vector3 vector = this.TileEntity.ToWorldPos().ToVector3() + Vector3.one * 0.5f;
		if (!XUiC_CameraWindow.hackyIsOpeningMaximizedWindow)
		{
			Manager.BroadcastPlayByLocalPlayer(vector, "close_vending");
		}
		this.TileEntity.Destroyed -= this.TileEntity_Destroyed;
	}

	// Token: 0x06007FB3 RID: 32691 RVA: 0x00309F6C File Offset: 0x0030816C
	[PublicizedFrom(EAccessModifier.Private)]
	public void TileEntity_Destroyed(ITileEntity te)
	{
		if (this.TileEntity == te)
		{
			if (GameManager.Instance != null)
			{
				this.xui.playerUI.windowManager.Close("powerrangedtrap");
				this.xui.playerUI.windowManager.Close("powercamera");
				return;
			}
		}
		else
		{
			te.Destroyed -= this.TileEntity_Destroyed;
		}
	}

	// Token: 0x04005EC6 RID: 24262
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_WindowNonPagingHeader nonPagingHeader;

	// Token: 0x04005EC7 RID: 24263
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_PowerRangedTrapOptions optionsWindow;

	// Token: 0x04005EC8 RID: 24264
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_PowerRangedAmmoSlots ammoWindow;

	// Token: 0x04005EC9 RID: 24265
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_CameraWindow cameraWindowPreview;

	// Token: 0x04005ECA RID: 24266
	public static string ID = "powerrangedtrap";

	// Token: 0x04005ECB RID: 24267
	[PublicizedFrom(EAccessModifier.Private)]
	public bool activeKeyDown;

	// Token: 0x04005ECC RID: 24268
	[PublicizedFrom(EAccessModifier.Private)]
	public bool wasReleased;

	// Token: 0x04005ECD RID: 24269
	[PublicizedFrom(EAccessModifier.Private)]
	public TileEntityPoweredRangedTrap tileEntity;
}
