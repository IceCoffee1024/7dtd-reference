using System;
using UnityEngine.Scripting;

// Token: 0x0200106E RID: 4206
[Preserve]
public class XUiC_SignSharingPrompt : XUiController
{
	// Token: 0x17000FA3 RID: 4003
	// (get) Token: 0x06008523 RID: 34083 RVA: 0x002DDD73 File Offset: 0x002DBF73
	public bool IsVisible
	{
		get
		{
			return this.viewComponent.IsVisible;
		}
	}

	// Token: 0x06008524 RID: 34084 RVA: 0x0032D924 File Offset: 0x0032BB24
	public override void Init()
	{
		base.Init();
		this.cbxSharing = base.GetChildById("cbxSharing").GetChildByType<XUiC_ComboBoxEnum<SignData.SignSharing>>();
		this.cbxSharing.OnValueChanged += this.CbxSharing_OnValueChanged;
		this.btnCancel = (XUiC_Button)base.GetChildById("btnPromptCancel");
		this.btnSave = (XUiC_Button)base.GetChildById("btnPromptSave");
		this.btnCancel.OnPress += this.BtnCancel_OnPress;
		this.btnSave.OnPress += this.BtnSave_OnPress;
		this.viewComponent.IsVisible = false;
	}

	// Token: 0x06008525 RID: 34085 RVA: 0x002DDD94 File Offset: 0x002DBF94
	public override void OnOpen()
	{
		base.OnOpen();
		this.viewComponent.IsVisible = false;
	}

	// Token: 0x06008526 RID: 34086 RVA: 0x0032D9CC File Offset: 0x0032BBCC
	public override void Update(float _dt)
	{
		base.Update(_dt);
		if (XUiUtils.HotkeysAllowedFor(this.viewComponent, false) && this.xui.playerUI.playerInput.PermanentActions.Cancel.WasReleased)
		{
			ThreadManager.RunTaskAfterFrames(new Action(this.Cancel), 1);
		}
		base.handleDirtyUpdateDefault();
	}

	// Token: 0x06008527 RID: 34087 RVA: 0x0032DA28 File Offset: 0x0032BC28
	public void ShowPrompt(SignData.SignSharing _currentSharing, Action<XUiC_SignSharingPrompt.Result, SignData.SignSharing> _callback)
	{
		this.previewedSharing = _currentSharing;
		this.cbxSharing.Value = _currentSharing;
		this.resultHandler = _callback;
		this.viewComponent.IsVisible = true;
		this.xui.playerUI.CursorController.SetNavigationLockView(this.viewComponent, this.btnCancel.ViewComponent);
		this.IsDirty = true;
	}

	// Token: 0x06008528 RID: 34088 RVA: 0x0032DA88 File Offset: 0x0032BC88
	public void Save()
	{
		if (!this.IsVisible)
		{
			return;
		}
		this.ClosePrompt();
		Action<XUiC_SignSharingPrompt.Result, SignData.SignSharing> action = this.resultHandler;
		if (action == null)
		{
			return;
		}
		action(XUiC_SignSharingPrompt.Result.Saved, this.previewedSharing);
	}

	// Token: 0x06008529 RID: 34089 RVA: 0x0032DAB0 File Offset: 0x0032BCB0
	public void Cancel()
	{
		if (!this.IsVisible)
		{
			return;
		}
		this.ClosePrompt();
		Action<XUiC_SignSharingPrompt.Result, SignData.SignSharing> action = this.resultHandler;
		if (action == null)
		{
			return;
		}
		action(XUiC_SignSharingPrompt.Result.Cancelled, this.previewedSharing);
	}

	// Token: 0x0600852A RID: 34090 RVA: 0x0032DAD8 File Offset: 0x0032BCD8
	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnSave_OnPress(XUiController _sender, int _mouseButton)
	{
		this.Save();
	}

	// Token: 0x0600852B RID: 34091 RVA: 0x0032DAE0 File Offset: 0x0032BCE0
	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnCancel_OnPress(XUiController _sender, int _mouseButton)
	{
		this.Cancel();
	}

	// Token: 0x0600852C RID: 34092 RVA: 0x0032DAE8 File Offset: 0x0032BCE8
	[PublicizedFrom(EAccessModifier.Private)]
	public void CbxSharing_OnValueChanged(XUiController _sender, SignData.SignSharing _oldValue, SignData.SignSharing _newValue)
	{
		this.previewedSharing = _newValue;
		this.IsDirty = true;
	}

	// Token: 0x0600852D RID: 34093 RVA: 0x002DDEA2 File Offset: 0x002DC0A2
	[PublicizedFrom(EAccessModifier.Private)]
	public void ClosePrompt()
	{
		this.xui.playerUI.CursorController.SetNavigationLockView(null, null);
		this.viewComponent.IsVisible = false;
	}

	// Token: 0x0600852E RID: 34094 RVA: 0x0032DAF8 File Offset: 0x0032BCF8
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool GetBindingValueInternal(ref string value, string bindingName)
	{
		if (bindingName == "sharingdescription")
		{
			value = Localization.Get("lblSignSharingDesc" + this.previewedSharing.ToStringCached<SignData.SignSharing>(), false, null);
			return true;
		}
		return base.GetBindingValueInternal(ref value, bindingName);
	}

	// Token: 0x040062C7 RID: 25287
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_ComboBoxEnum<SignData.SignSharing> cbxSharing;

	// Token: 0x040062C8 RID: 25288
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_Button btnCancel;

	// Token: 0x040062C9 RID: 25289
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_Button btnSave;

	// Token: 0x040062CA RID: 25290
	[PublicizedFrom(EAccessModifier.Private)]
	public SignData.SignSharing previewedSharing;

	// Token: 0x040062CB RID: 25291
	[PublicizedFrom(EAccessModifier.Private)]
	public Action<XUiC_SignSharingPrompt.Result, SignData.SignSharing> resultHandler;

	// Token: 0x0200106F RID: 4207
	public enum Result
	{
		// Token: 0x040062CD RID: 25293
		Cancelled,
		// Token: 0x040062CE RID: 25294
		Saved
	}
}
