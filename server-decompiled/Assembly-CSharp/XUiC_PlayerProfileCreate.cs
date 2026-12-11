using System;
using UnityEngine.Scripting;

// Token: 0x02000E46 RID: 3654
[Preserve]
public class XUiC_PlayerProfileCreate : XUiController
{
	// Token: 0x17000CAB RID: 3243
	// (get) Token: 0x06006FC9 RID: 28617 RVA: 0x002B6E0B File Offset: 0x002B500B
	// (set) Token: 0x06006FCA RID: 28618 RVA: 0x002B6E13 File Offset: 0x002B5013
	[XuiXmlBinding("create_name_valid")]
	public bool CreateNameValid
	{
		get
		{
			return this.createNameValid;
		}
		set
		{
			if (this.createNameValid == value)
			{
				return;
			}
			this.createNameValid = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x06006FCB RID: 28619 RVA: 0x002B6E2D File Offset: 0x002B502D
	public override void OnOpen()
	{
		base.OnOpen();
		this.createProfileName.Text = "";
		this.createProfileName.SelectOrVirtualKeyboard(false);
	}

	// Token: 0x06006FCC RID: 28620 RVA: 0x002B6E54 File Offset: 0x002B5054
	public override void Update(float _dt)
	{
		base.Update(_dt);
		base.handleDirtyUpdateDefault();
		if (this.xui.playerUI.playerInput.PermanentActions.Cancel.WasReleased)
		{
			this.BtnCancelCreate_OnPressed(this, -1);
		}
		if (this.xui.playerUI.playerInput.GUIActions.Apply.WasReleased)
		{
			this.BtnConfirmCreate_OnPressed(this, -1);
		}
	}

	// Token: 0x06006FCD RID: 28621 RVA: 0x002B6EC1 File Offset: 0x002B50C1
	[XuiBindEvent("OnPress", "createProfileCancel")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnCancelCreate_OnPressed(XUiController _sender, int _mouseButton)
	{
		this.xui.playerUI.windowManager.Close(this.windowGroup, false);
		Action<string> action = this.onClosed;
		if (action == null)
		{
			return;
		}
		action(null);
	}

	// Token: 0x06006FCE RID: 28622 RVA: 0x002B6EF0 File Offset: 0x002B50F0
	[XuiBindEvent("OnPress", "createProfileConfirm")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnConfirmCreate_OnPressed(XUiController _sender, int _mouseButton)
	{
		if (!this.CreateNameValid)
		{
			return;
		}
		this.xui.playerUI.windowManager.Close(this.windowGroup, false);
		Action<string> action = this.onClosed;
		if (action == null)
		{
			return;
		}
		action(this.createProfileName.Text.Trim());
	}

	// Token: 0x06006FCF RID: 28623 RVA: 0x002B6F42 File Offset: 0x002B5142
	[XuiBindEvent("OnSubmitHandler", "createProfileName")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void CreateProfileName_OnSubmitHandler(XUiController _sender, string _text)
	{
		if (!this.CreateNameValid)
		{
			return;
		}
		this.BtnConfirmCreate_OnPressed(this, -1);
	}

	// Token: 0x06006FD0 RID: 28624 RVA: 0x002B6F58 File Offset: 0x002B5158
	[XuiBindEvent("OnChangeHandler", "createProfileName")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void CreateProfileName_OnChangeHandler(XUiController _sender, string _text, bool _changeFromCode)
	{
		string text = _text.Trim();
		this.CreateNameValid = text.Length > 0 && text.IndexOf('.') < 0 && !ProfileSDF.ProfileExists(text);
	}

	// Token: 0x06006FD1 RID: 28625 RVA: 0x002B6F94 File Offset: 0x002B5194
	public static void Open(XUi _xui, Action<string> _onClosed)
	{
		XUiC_PlayerProfileCreate childByType = _xui.GetChildByType<XUiC_PlayerProfileCreate>();
		childByType.onClosed = _onClosed;
		_xui.playerUI.windowManager.Open(childByType.windowGroup, false);
	}

	// Token: 0x040054E0 RID: 21728
	[XuiBindComponent("createProfileName", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_TextInput createProfileName;

	// Token: 0x040054E1 RID: 21729
	[XuiBindComponent("btnConfirm", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_Button createProfileConfirm;

	// Token: 0x040054E2 RID: 21730
	[XuiBindComponent("btnCancel", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_Button createProfileCancel;

	// Token: 0x040054E3 RID: 21731
	[PublicizedFrom(EAccessModifier.Private)]
	public bool createNameValid;

	// Token: 0x040054E4 RID: 21732
	[PublicizedFrom(EAccessModifier.Private)]
	public Action<string> onClosed;
}
