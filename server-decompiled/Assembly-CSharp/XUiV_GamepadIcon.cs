using System;
using GUI_2;
using InControl;
using Platform;

// Token: 0x02001180 RID: 4480
public class XUiV_GamepadIcon : XUiV_Sprite
{
	// Token: 0x06008E02 RID: 36354 RVA: 0x0035EA5A File Offset: 0x0035CC5A
	public XUiV_GamepadIcon(XUi _xui, string _id)
		: base(_xui, _id)
	{
	}

	// Token: 0x170010DC RID: 4316
	// (get) Token: 0x06008E03 RID: 36355 RVA: 0x0035EA74 File Offset: 0x0035CC74
	// (set) Token: 0x06008E04 RID: 36356 RVA: 0x0035EA9C File Offset: 0x0035CC9C
	[XuiXmlAttribute("button", false)]
	public UIUtils.ButtonIcon Button
	{
		get
		{
			UIUtils.ButtonIcon? buttonIcon = this.button;
			if (buttonIcon == null)
			{
				return UIUtils.ButtonIcon.None;
			}
			return buttonIcon.GetValueOrDefault();
		}
		set
		{
			UIUtils.ButtonIcon? buttonIcon = this.button;
			if ((buttonIcon.GetValueOrDefault() == value) & (buttonIcon != null))
			{
				return;
			}
			this.button = new UIUtils.ButtonIcon?(value);
			base.SetDirty();
		}
	}

	// Token: 0x170010DD RID: 4317
	// (get) Token: 0x06008E05 RID: 36357 RVA: 0x0035EAD9 File Offset: 0x0035CCD9
	// (set) Token: 0x06008E06 RID: 36358 RVA: 0x0035EAE1 File Offset: 0x0035CCE1
	[XuiXmlAttribute("actionset", false)]
	public XUiV_GamepadIcon.EActionSet ActionSet
	{
		get
		{
			return this.actionSet;
		}
		set
		{
			if (this.actionSet == value)
			{
				return;
			}
			this.actionSet = value;
			base.SetDirty();
		}
	}

	// Token: 0x170010DE RID: 4318
	// (get) Token: 0x06008E07 RID: 36359 RVA: 0x0035EAFA File Offset: 0x0035CCFA
	// (set) Token: 0x06008E08 RID: 36360 RVA: 0x0035EB02 File Offset: 0x0035CD02
	[XuiXmlAttribute("actionname", false)]
	public string ActionName
	{
		get
		{
			return this.actionName;
		}
		set
		{
			if (this.actionName == value)
			{
				return;
			}
			this.actionName = value;
			base.SetDirty();
		}
	}

	// Token: 0x170010DF RID: 4319
	// (get) Token: 0x06008E09 RID: 36361 RVA: 0x0035EB20 File Offset: 0x0035CD20
	// (set) Token: 0x06008E0A RID: 36362 RVA: 0x0035EB28 File Offset: 0x0035CD28
	[XuiXmlAttribute("action", false)]
	public PlayerAction Action
	{
		get
		{
			return this.action;
		}
		set
		{
			if (this.action == value)
			{
				return;
			}
			this.action = value;
			base.SetDirty();
		}
	}

	// Token: 0x06008E0B RID: 36363 RVA: 0x0035EB44 File Offset: 0x0035CD44
	public override void InitView()
	{
		base.UIAtlas = UIUtils.IconAtlas.Name;
		base.InitView();
		PlatformManager.NativePlatform.Input.OnLastInputStyleChanged += this.OnLastInputStyleChanged;
		this.curInput = PlatformManager.NativePlatform.Input.CurrentInputStyle;
	}

	// Token: 0x06008E0C RID: 36364 RVA: 0x0035EB97 File Offset: 0x0035CD97
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnLastInputStyleChanged(PlayerInputManager.InputStyle _style)
	{
		this.curInput = _style;
		base.SetDirty();
	}

	// Token: 0x06008E0D RID: 36365 RVA: 0x0035EBA6 File Offset: 0x0035CDA6
	public override void Cleanup()
	{
		base.Cleanup();
		IPlatform nativePlatform = PlatformManager.NativePlatform;
		if (((nativePlatform != null) ? nativePlatform.Input : null) != null)
		{
			PlatformManager.NativePlatform.Input.OnLastInputStyleChanged -= this.OnLastInputStyleChanged;
		}
	}

	// Token: 0x06008E0E RID: 36366 RVA: 0x0035EBDC File Offset: 0x0035CDDC
	public override void Update(float _dt)
	{
		if (this.curInput != this.lastInputStyle)
		{
			this.lastInputStyle = this.curInput;
			base.SetDirty();
		}
		base.Update(_dt);
	}

	// Token: 0x06008E0F RID: 36367 RVA: 0x0035EC08 File Offset: 0x0035CE08
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void updateData()
	{
		base.UIAtlas = ((this.curInput == PlayerInputManager.InputStyle.Keyboard) ? "" : UIUtils.IconAtlas.Name);
		PlayerAction playerAction = null;
		if (!string.IsNullOrEmpty(this.ActionName))
		{
			PlayerActionSet playerActionSet;
			switch (this.ActionSet)
			{
			case XUiV_GamepadIcon.EActionSet.Global:
				playerActionSet = PlayerActionsGlobal.Instance;
				break;
			case XUiV_GamepadIcon.EActionSet.Local:
				playerActionSet = LocalPlayerUI.primaryUI.playerInput;
				break;
			case XUiV_GamepadIcon.EActionSet.Vehicle:
				playerActionSet = LocalPlayerUI.primaryUI.playerInput.VehicleActions;
				break;
			case XUiV_GamepadIcon.EActionSet.Gui:
				playerActionSet = LocalPlayerUI.primaryUI.playerInput.GUIActions;
				break;
			case XUiV_GamepadIcon.EActionSet.Permanent:
				playerActionSet = LocalPlayerUI.primaryUI.playerInput.PermanentActions;
				break;
			default:
				throw new ArgumentOutOfRangeException();
			}
			playerAction = playerActionSet.GetPlayerActionByName(this.ActionName);
		}
		else if (this.Action != null)
		{
			playerAction = this.Action;
		}
		UIUtils.ButtonIcon buttonIcon = ((playerAction != null) ? UIUtils.GetButtonIconForAction(playerAction) : this.Button);
		base.SpriteName = UIUtils.GetSpriteName(buttonIcon);
		base.updateData();
	}

	// Token: 0x06008E10 RID: 36368 RVA: 0x0035ECFD File Offset: 0x0035CEFD
	public override void SetDefaults(XUiController _parent)
	{
		base.SetDefaults(_parent);
		base.KeepSourceAspectRatio = true;
	}

	// Token: 0x04006892 RID: 26770
	[PublicizedFrom(EAccessModifier.Private)]
	public PlayerInputManager.InputStyle lastInputStyle = PlayerInputManager.InputStyle.Count;

	// Token: 0x04006893 RID: 26771
	[PublicizedFrom(EAccessModifier.Private)]
	public PlayerInputManager.InputStyle curInput;

	// Token: 0x04006894 RID: 26772
	[PublicizedFrom(EAccessModifier.Private)]
	public UIUtils.ButtonIcon? button;

	// Token: 0x04006895 RID: 26773
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiV_GamepadIcon.EActionSet actionSet = XUiV_GamepadIcon.EActionSet.Gui;

	// Token: 0x04006896 RID: 26774
	[PublicizedFrom(EAccessModifier.Private)]
	public string actionName;

	// Token: 0x04006897 RID: 26775
	[PublicizedFrom(EAccessModifier.Private)]
	public PlayerAction action;

	// Token: 0x02001181 RID: 4481
	public enum EActionSet
	{
		// Token: 0x04006899 RID: 26777
		Global,
		// Token: 0x0400689A RID: 26778
		Local,
		// Token: 0x0400689B RID: 26779
		Vehicle,
		// Token: 0x0400689C RID: 26780
		Gui,
		// Token: 0x0400689D RID: 26781
		Permanent
	}
}
