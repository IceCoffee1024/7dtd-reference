using System;
using SandboxOptions;
using UnityEngine.Scripting;

// Token: 0x02000E5F RID: 3679
[Preserve]
public class XUiC_SandboxSettingsSaveAsPreset : XUiController
{
	// Token: 0x17000CD3 RID: 3283
	// (get) Token: 0x0600708D RID: 28813 RVA: 0x002B9711 File Offset: 0x002B7911
	// (set) Token: 0x0600708E RID: 28814 RVA: 0x002B9722 File Offset: 0x002B7922
	[XuiXmlAttribute("sandboxcode", false)]
	[XuiXmlBinding("sandboxcode")]
	public string SandboxCode
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.sandboxCode ?? "";
		}
		[PublicizedFrom(EAccessModifier.Private)]
		set
		{
			if (string.Equals(value, this.sandboxCode))
			{
				return;
			}
			this.sandboxCode = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000CD4 RID: 3284
	// (get) Token: 0x0600708F RID: 28815 RVA: 0x002B9741 File Offset: 0x002B7941
	// (set) Token: 0x06007090 RID: 28816 RVA: 0x002B9749 File Offset: 0x002B7949
	[XuiXmlBinding("name_valid")]
	public bool NameValid
	{
		get
		{
			return this.nameValid;
		}
		[PublicizedFrom(EAccessModifier.Private)]
		set
		{
			if (this.nameValid == value)
			{
				return;
			}
			this.nameValid = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000CD5 RID: 3285
	// (get) Token: 0x06007091 RID: 28817 RVA: 0x002B9763 File Offset: 0x002B7963
	// (set) Token: 0x06007092 RID: 28818 RVA: 0x002B9774 File Offset: 0x002B7974
	public string Description
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.description ?? "";
		}
		[PublicizedFrom(EAccessModifier.Private)]
		set
		{
			if (string.Equals(value, this.description))
			{
				return;
			}
			this.description = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x06007093 RID: 28819 RVA: 0x002B9793 File Offset: 0x002B7993
	public override void Init()
	{
		base.Init();
		this.txtPresetName.UIInput.onValidate = new UIInput.OnValidate(GameUtils.ValidateGameNameInput);
	}

	// Token: 0x06007094 RID: 28820 RVA: 0x002B97B7 File Offset: 0x002B79B7
	[XuiBindEvent("OnPress", "btnCancel")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnCancelCreate_OnPressed(XUiController _sender, int _mouseButton)
	{
		this.xui.playerUI.windowManager.Close(this.windowGroup, false);
		this.onConfirm = null;
	}

	// Token: 0x06007095 RID: 28821 RVA: 0x002B97DC File Offset: 0x002B79DC
	[XuiBindEvent("OnPress", "btnConfirm")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnConfirmCreate_OnPressed(XUiController _sender, int _mouseButton)
	{
		if (!this.NameValid)
		{
			return;
		}
		this.xui.playerUI.windowManager.Close(this.windowGroup, false);
		SandboxOptionPreset sandboxOptionPreset = new SandboxOptionPreset
		{
			Name = this.txtPresetName.Text,
			Description = this.txtDescription.Text,
			IsUserPreset = true,
			Group = "User",
			Icon = "Data/Sandbox/icons/user_custom"
		};
		this.sandboxManager.LoadOptionsFromCode(this.SandboxCode, sandboxOptionPreset);
		this.sandboxManager.SavePreset(sandboxOptionPreset, true, true);
		Action<string> action = this.onConfirm;
		if (action != null)
		{
			action(sandboxOptionPreset.Name);
		}
		this.onConfirm = null;
	}

	// Token: 0x06007096 RID: 28822 RVA: 0x002B9892 File Offset: 0x002B7A92
	[XuiBindEvent("OnSubmitHandler", "txtPresetName")]
	[XuiBindEvent("OnSubmitHandler", "txtDescription")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void CreateProfileName_OnSubmitHandler(XUiController _sender, string _text)
	{
		this.BtnConfirmCreate_OnPressed(this, -1);
	}

	// Token: 0x06007097 RID: 28823 RVA: 0x002B989C File Offset: 0x002B7A9C
	[XuiBindEvent("OnChangeHandler", "txtPresetName")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void CreateProfileName_OnChangeHandler(XUiController _sender, string _text, bool _changeFromCode)
	{
		string text = _text.Trim();
		this.NameValid = text.Length > 0 && text.IndexOf('.') < 0 && this.sandboxManager.GetPreset(text) == null;
	}

	// Token: 0x06007098 RID: 28824 RVA: 0x002B98DC File Offset: 0x002B7ADC
	public override void Update(float _dt)
	{
		base.Update(_dt);
		if (XUiUtils.HotkeysAllowedFor(this.viewComponent, false))
		{
			if (this.xui.playerUI.playerInput.PermanentActions.Cancel.WasReleased)
			{
				this.BtnCancelCreate_OnPressed(this, -1);
			}
			if (this.xui.playerUI.playerInput.GUIActions.Apply.WasReleased)
			{
				this.BtnConfirmCreate_OnPressed(null, 0);
			}
		}
		if (this.IsDirty)
		{
			this.IsDirty = false;
			base.RefreshBindings();
		}
	}

	// Token: 0x06007099 RID: 28825 RVA: 0x002B9968 File Offset: 0x002B7B68
	public override void OnOpen()
	{
		base.OnOpen();
		this.NameValid = false;
		this.txtPresetName.Text = "";
		this.txtDescription.Text = this.Description ?? "";
		this.txtPresetName.SelectOrVirtualKeyboard(true);
	}

	// Token: 0x0600709A RID: 28826 RVA: 0x002B99B8 File Offset: 0x002B7BB8
	public override void OnClose()
	{
		base.OnClose();
		this.Description = "";
	}

	// Token: 0x0600709B RID: 28827 RVA: 0x002B99CC File Offset: 0x002B7BCC
	public static void Open(XUi _xui, string _sandboxCode, string _description, Action<string> _onConfirm = null)
	{
		XUiC_SandboxSettingsSaveAsPreset childByType = _xui.GetChildByType<XUiC_SandboxSettingsSaveAsPreset>();
		childByType.SandboxCode = _sandboxCode;
		childByType.Description = _description;
		childByType.onConfirm = _onConfirm;
		_xui.playerUI.windowManager.Open(childByType.windowGroup, false);
	}

	// Token: 0x04005544 RID: 21828
	[XuiBindComponent("presetName", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_TextInput txtPresetName;

	// Token: 0x04005545 RID: 21829
	[XuiBindComponent("description", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_TextInput txtDescription;

	// Token: 0x04005546 RID: 21830
	[XuiBindComponent("btnConfirm", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_Button btnConfirm;

	// Token: 0x04005547 RID: 21831
	[XuiBindComponent("btnCancel", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_Button btnCancel;

	// Token: 0x04005548 RID: 21832
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly SandboxOptionManager sandboxManager = SandboxOptionManager.Current;

	// Token: 0x04005549 RID: 21833
	[PublicizedFrom(EAccessModifier.Private)]
	public Action<string> onConfirm;

	// Token: 0x0400554A RID: 21834
	[PublicizedFrom(EAccessModifier.Private)]
	public string sandboxCode;

	// Token: 0x0400554B RID: 21835
	[PublicizedFrom(EAccessModifier.Private)]
	public bool nameValid;

	// Token: 0x0400554C RID: 21836
	[PublicizedFrom(EAccessModifier.Private)]
	public string description;
}
