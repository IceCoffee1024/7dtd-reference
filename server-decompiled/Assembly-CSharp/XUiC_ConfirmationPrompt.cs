using System;
using UnityEngine.Scripting;

// Token: 0x02000F1D RID: 3869
[Preserve]
public class XUiC_ConfirmationPrompt : XUiController
{
	// Token: 0x17000E39 RID: 3641
	// (get) Token: 0x060078B4 RID: 30900 RVA: 0x002DDD0F File Offset: 0x002DBF0F
	// (set) Token: 0x060078B5 RID: 30901 RVA: 0x002DDD17 File Offset: 0x002DBF17
	[XuiXmlBinding("headertext")]
	public string HeaderText
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	} = "";

	// Token: 0x17000E3A RID: 3642
	// (get) Token: 0x060078B6 RID: 30902 RVA: 0x002DDD20 File Offset: 0x002DBF20
	// (set) Token: 0x060078B7 RID: 30903 RVA: 0x002DDD28 File Offset: 0x002DBF28
	[XuiXmlBinding("bodytext")]
	public string BodyText
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	} = "";

	// Token: 0x17000E3B RID: 3643
	// (get) Token: 0x060078B8 RID: 30904 RVA: 0x002DDD31 File Offset: 0x002DBF31
	// (set) Token: 0x060078B9 RID: 30905 RVA: 0x002DDD39 File Offset: 0x002DBF39
	[XuiXmlBinding("canceltext")]
	public string CancelText
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	} = "";

	// Token: 0x17000E3C RID: 3644
	// (get) Token: 0x060078BA RID: 30906 RVA: 0x002DDD42 File Offset: 0x002DBF42
	// (set) Token: 0x060078BB RID: 30907 RVA: 0x002DDD4A File Offset: 0x002DBF4A
	[XuiXmlBinding("confirmtext")]
	public string ConfirmText
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	} = "";

	// Token: 0x17000E3D RID: 3645
	// (get) Token: 0x060078BC RID: 30908 RVA: 0x002DDD53 File Offset: 0x002DBF53
	[XuiXmlBinding("cancelvisible")]
	public bool CancelVisible
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return !string.IsNullOrWhiteSpace(this.CancelText);
		}
	}

	// Token: 0x17000E3E RID: 3646
	// (get) Token: 0x060078BD RID: 30909 RVA: 0x002DDD63 File Offset: 0x002DBF63
	[XuiXmlBinding("confirmvisible")]
	public bool ConfirmVisible
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return !string.IsNullOrWhiteSpace(this.ConfirmText);
		}
	}

	// Token: 0x17000E3F RID: 3647
	// (get) Token: 0x060078BE RID: 30910 RVA: 0x002DDD73 File Offset: 0x002DBF73
	public bool IsVisible
	{
		get
		{
			return this.viewComponent.IsVisible;
		}
	}

	// Token: 0x060078BF RID: 30911 RVA: 0x002DDD80 File Offset: 0x002DBF80
	public override void Init()
	{
		base.Init();
		this.viewComponent.IsVisible = false;
	}

	// Token: 0x060078C0 RID: 30912 RVA: 0x002DDD94 File Offset: 0x002DBF94
	public override void OnOpen()
	{
		base.OnOpen();
		this.viewComponent.IsVisible = false;
	}

	// Token: 0x060078C1 RID: 30913 RVA: 0x002DDDA8 File Offset: 0x002DBFA8
	[XuiBindEvent("OnPress", "btnConfirm")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnConfirm_OnPress(XUiController _sender, int _mouseButton)
	{
		this.Confirm();
	}

	// Token: 0x060078C2 RID: 30914 RVA: 0x002DDDB0 File Offset: 0x002DBFB0
	[XuiBindEvent("OnPress", "btnCancel")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnCancel_OnPress(XUiController _sender, int _mouseButton)
	{
		this.Cancel();
	}

	// Token: 0x060078C3 RID: 30915 RVA: 0x002DDDB8 File Offset: 0x002DBFB8
	public override void Update(float _dt)
	{
		base.Update(_dt);
		if (XUiUtils.HotkeysAllowedFor(this.viewComponent, false) && this.xui.playerUI.playerInput.PermanentActions.Cancel.WasReleased)
		{
			ThreadManager.RunTaskAfterFrames(new Action(this.Cancel), 1);
		}
		base.handleDirtyUpdateDefault();
	}

	// Token: 0x060078C4 RID: 30916 RVA: 0x002DDE14 File Offset: 0x002DC014
	public void ShowPrompt(string _headerText, string _bodyText, string _cancelText, string _confirmText, Action<XUiC_ConfirmationPrompt.Result> _callback)
	{
		this.HeaderText = _headerText;
		this.BodyText = _bodyText;
		this.CancelText = _cancelText;
		this.ConfirmText = _confirmText;
		this.resultHandler = _callback;
		this.viewComponent.IsVisible = true;
		XUiView xuiView = ((!string.IsNullOrWhiteSpace(_cancelText)) ? this.btnCancel.ViewComponent : ((!string.IsNullOrWhiteSpace(_confirmText)) ? this.btnConfirm.ViewComponent : null));
		this.xui.playerUI.CursorController.SetNavigationLockView(this.viewComponent, xuiView);
		this.IsDirty = true;
	}

	// Token: 0x060078C5 RID: 30917 RVA: 0x002DDEA2 File Offset: 0x002DC0A2
	[PublicizedFrom(EAccessModifier.Private)]
	public void closePrompt()
	{
		this.xui.playerUI.CursorController.SetNavigationLockView(null, null);
		this.viewComponent.IsVisible = false;
	}

	// Token: 0x060078C6 RID: 30918 RVA: 0x002DDEC7 File Offset: 0x002DC0C7
	public void Confirm()
	{
		if (!this.IsVisible)
		{
			return;
		}
		this.closePrompt();
		Action<XUiC_ConfirmationPrompt.Result> action = this.resultHandler;
		if (action == null)
		{
			return;
		}
		action(XUiC_ConfirmationPrompt.Result.Confirmed);
	}

	// Token: 0x060078C7 RID: 30919 RVA: 0x002DDEE9 File Offset: 0x002DC0E9
	public void Cancel()
	{
		if (!this.IsVisible)
		{
			return;
		}
		this.closePrompt();
		Action<XUiC_ConfirmationPrompt.Result> action = this.resultHandler;
		if (action == null)
		{
			return;
		}
		action(XUiC_ConfirmationPrompt.Result.Cancelled);
	}

	// Token: 0x04005988 RID: 22920
	[XuiBindComponent("btnPromptCancel", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_Button btnCancel;

	// Token: 0x04005989 RID: 22921
	[XuiBindComponent("btnPromptConfirm", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_Button btnConfirm;

	// Token: 0x0400598A RID: 22922
	[PublicizedFrom(EAccessModifier.Private)]
	public Action<XUiC_ConfirmationPrompt.Result> resultHandler;

	// Token: 0x02000F1E RID: 3870
	public enum Result
	{
		// Token: 0x04005990 RID: 22928
		Cancelled,
		// Token: 0x04005991 RID: 22929
		Confirmed
	}
}
