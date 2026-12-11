using System;
using UnityEngine.Scripting;

// Token: 0x02000E01 RID: 3585
[Preserve]
public class XUiC_ServerPasswordWindow : XUiController
{
	// Token: 0x17000C2A RID: 3114
	// (get) Token: 0x06006D23 RID: 27939 RVA: 0x002ABE15 File Offset: 0x002AA015
	// (set) Token: 0x06006D24 RID: 27940 RVA: 0x002ABE1D File Offset: 0x002AA01D
	[XuiXmlBinding("isinvalidpassword")]
	public bool IsInvalidPassword
	{
		get
		{
			return this.isInvalidPassword;
		}
		set
		{
			this.isInvalidPassword = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x06006D25 RID: 27941 RVA: 0x002ABE2D File Offset: 0x002AA02D
	[XuiBindEvent("OnSubmitHandler", "txtPassword")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void TxtPassword_OnSubmitHandler(XUiController _sender, string _text)
	{
		this.BtnSubmit_OnPressed(_sender, -1);
	}

	// Token: 0x06006D26 RID: 27942 RVA: 0x002ABE38 File Offset: 0x002AA038
	[XuiBindEvent("OnPress", "btnSubmit")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnSubmit_OnPressed(XUiController _sender, int _mouseButton)
	{
		Action<string> action = this.onSubmit;
		string text = this.txtPassword.Text;
		this.xui.playerUI.windowManager.Close(base.WindowGroup, false);
		if (action == null)
		{
			return;
		}
		action(text);
	}

	// Token: 0x06006D27 RID: 27943 RVA: 0x002ABE7E File Offset: 0x002AA07E
	[XuiBindEvent("OnPress", "btnCancel")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnCancel_OnPressed(XUiController _sender, int _mouseButton)
	{
		Action action = this.onCancel;
		this.xui.playerUI.windowManager.Close(base.WindowGroup, false);
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x06006D28 RID: 27944 RVA: 0x002ABEAC File Offset: 0x002AA0AC
	public override void Update(float _dt)
	{
		base.Update(_dt);
		base.handleDirtyUpdateDefault();
		if (XUiUtils.HotkeysAllowedFor(this.viewComponent, false))
		{
			if (this.xui.playerUI.playerInput.PermanentActions.Cancel.WasReleased)
			{
				this.BtnCancel_OnPressed(this, -1);
			}
			if (this.xui.playerUI.playerInput.GUIActions.Apply.WasReleased)
			{
				this.BtnSubmit_OnPressed(this, -1);
			}
		}
	}

	// Token: 0x06006D29 RID: 27945 RVA: 0x002ABF27 File Offset: 0x002AA127
	public override void OnOpen()
	{
		base.OnOpen();
		this.txtPassword.SetSelected(true, true);
	}

	// Token: 0x06006D2A RID: 27946 RVA: 0x002ABF3C File Offset: 0x002AA13C
	public override void OnClose()
	{
		base.OnClose();
		this.onCancel = null;
		this.onSubmit = null;
		this.txtPassword.Text = "";
	}

	// Token: 0x06006D2B RID: 27947 RVA: 0x002ABF64 File Offset: 0x002AA164
	public static void OpenPasswordWindow(XUi _xuiInstance, bool _badPassword, string _currentPwd, bool _modal, Action<string> _onSubmitDelegate, Action _onCancelDelegate)
	{
		XUiC_ServerPasswordWindow childByType = _xuiInstance.GetChildByType<XUiC_ServerPasswordWindow>();
		childByType.txtPassword.Text = _currentPwd;
		childByType.onSubmit = _onSubmitDelegate;
		childByType.onCancel = _onCancelDelegate;
		childByType.IsInvalidPassword = _badPassword;
		_xuiInstance.playerUI.windowManager.Open(childByType.windowGroup, _modal, true);
	}

	// Token: 0x04005376 RID: 21366
	[XuiBindComponent("txtPassword", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_TextInput txtPassword;

	// Token: 0x04005377 RID: 21367
	[XuiBindComponent("btnSubmit", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_Button btnSubmit;

	// Token: 0x04005378 RID: 21368
	[XuiBindComponent("btnCancel", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_Button btnCancel;

	// Token: 0x04005379 RID: 21369
	[PublicizedFrom(EAccessModifier.Private)]
	public Action<string> onSubmit;

	// Token: 0x0400537A RID: 21370
	[PublicizedFrom(EAccessModifier.Private)]
	public Action onCancel;

	// Token: 0x0400537B RID: 21371
	[PublicizedFrom(EAccessModifier.Private)]
	public bool isInvalidPassword;
}
