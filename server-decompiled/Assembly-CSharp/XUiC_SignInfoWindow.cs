using System;
using Platform;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02001054 RID: 4180
[Preserve]
public class XUiC_SignInfoWindow : XUiController
{
	// Token: 0x060083FE RID: 33790 RVA: 0x00326F64 File Offset: 0x00325164
	public override void Init()
	{
		base.Init();
		this.signMaterial = base.GetChildById("signMaterial").ViewComponent as XUiV_Texture;
		this.signMaterial.CreateMaterial("Game/SignTech/UI");
		XUiV_Texture xuiV_Texture = this.signMaterial;
		xuiV_Texture.OnRenderTexture = (UIDrawCall.OnRenderCallback)Delegate.Combine(xuiV_Texture.OnRenderTexture, new UIDrawCall.OnRenderCallback(this.OnWillRender));
		this.signMaterial.Texture = Texture2D.whiteTexture;
		this.btnEdit = (XUiC_SimpleButton)base.GetChildById("btnEdit");
		this.btnDuplicate = (XUiC_SimpleButton)base.GetChildById("btnDuplicate");
		this.btnDelete = (XUiC_SimpleButton)base.GetChildById("btnDelete");
		this.btnExport = (XUiC_SimpleButton)base.GetChildById("btnExport");
		this.btnEdit.OnPressed += this.BtnEdit_OnPressed;
		this.btnDuplicate.OnPressed += delegate(XUiController _, int _)
		{
			this.DuplicateSign();
		};
		this.btnDelete.OnPressed += delegate(XUiController _, int _)
		{
			this.DeleteSign();
		};
		this.btnExport.OnPressed += this.BtnExport_OnPressed;
		this.btnSharing = (XUiC_SimpleButton)base.GetChildById("btnSharing");
		this.btnSharing.OnPressed += this.BtnSharing_OnPressed;
		this.confirmationPrompt = base.GetChildById("confirmation_prompt_controller") as XUiC_ConfirmationPrompt;
		this.sharingPrompt = base.GetChildByType<XUiC_SignSharingPrompt>();
		this.galleryWindow = this.windowGroup.Controller.GetChildByType<XUiC_SignGalleryWindow>();
	}

	// Token: 0x060083FF RID: 33791 RVA: 0x003270F4 File Offset: 0x003252F4
	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnExport_OnPressed(XUiController _sender, int _mouseButton)
	{
		if (!this.signId.IsValid || this.signData == null || !XUiC_SignInfoWindow.CheckCopyAllowed(this.signId))
		{
			return;
		}
		string text = SignTextureExporter.Instance.ExportSignToTexture(this.signData.name, this.signId);
		Log.Out("Sign png saved to: " + text);
	}

	// Token: 0x06008400 RID: 33792 RVA: 0x00327150 File Offset: 0x00325350
	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnEdit_OnPressed(XUiController _sender, int _mouseButton)
	{
		if (!XUiC_SignInfoWindow.CheckEditsAllowed(this.signId))
		{
			Log.Error(string.Format("Failed to edit sign with ID: {0}. Local user does not have permission over this sign.", this.signId));
			return;
		}
		this.galleryWindow.LaunchEditor();
	}

	// Token: 0x06008401 RID: 33793 RVA: 0x00327188 File Offset: 0x00325388
	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnSharing_OnPressed(XUiController _sender, int _mouseButton)
	{
		if (this.signData == null || !XUiC_SignInfoWindow.CheckEditsAllowed(this.signId) || !SignDataManager.IsPlayerLibraryId(this.signId.libraryId))
		{
			return;
		}
		this.sharingPrompt.ShowPrompt(SignDataManager.Instance.GetEffectiveSharing(this.signId), new Action<XUiC_SignSharingPrompt.Result, SignData.SignSharing>(this.OnSharingPromptResult));
	}

	// Token: 0x06008402 RID: 33794 RVA: 0x003271E4 File Offset: 0x003253E4
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnSharingPromptResult(XUiC_SignSharingPrompt.Result _result, SignData.SignSharing _sharing)
	{
		if (_result != XUiC_SignSharingPrompt.Result.Saved || this.signData.sharing == _sharing)
		{
			return;
		}
		this.signData.sharing = _sharing;
		this.signData.lastModified = DateTime.Now;
		SignDataManager.Instance.MarkSignDirty(this.signId);
		base.RefreshBindings();
	}

	// Token: 0x06008403 RID: 33795 RVA: 0x00327238 File Offset: 0x00325438
	[PublicizedFrom(EAccessModifier.Private)]
	public void DuplicateSign()
	{
		if (!XUiC_SignInfoWindow.CheckCopyAllowed(this.signId))
		{
			Log.Error(string.Format("Failed to duplicate sign with ID: {0}. Local user does not have permission to copy this sign.", this.signId));
			return;
		}
		string currentSaveTargetLibraryName = XUiC_SignGalleryWindow.GetCurrentSaveTargetLibraryName(this.galleryWindow.openedInEditMode);
		GlobalSignId globalSignId;
		SignDataManager.Instance.CopySignToLibrary(this.signData, currentSaveTargetLibraryName, out globalSignId);
		Action onSignAddOrRemove = this.OnSignAddOrRemove;
		if (onSignAddOrRemove != null)
		{
			onSignAddOrRemove();
		}
		this.galleryWindow.RefreshAndSelect(globalSignId);
	}

	// Token: 0x06008404 RID: 33796 RVA: 0x003272B0 File Offset: 0x003254B0
	[PublicizedFrom(EAccessModifier.Private)]
	public void DeleteSign()
	{
		if (!XUiC_SignInfoWindow.CheckEditsAllowed(this.signId))
		{
			Log.Error(string.Format("Failed to delete sign with ID: {0}. Local user does not have permission over this sign.", this.signId));
			return;
		}
		this.confirmationPrompt.ShowPrompt(Localization.Get("lblSignDeleteTitle", false, null), Localization.Get("lblSignDeleteMessage", false, null), Localization.Get("xuiCancel", false, null), Localization.Get("xuiConfirm", false, null), new Action<XUiC_ConfirmationPrompt.Result>(this.OnDeletionPromptResult));
	}

	// Token: 0x06008405 RID: 33797 RVA: 0x0032732C File Offset: 0x0032552C
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnDeletionPromptResult(XUiC_ConfirmationPrompt.Result result)
	{
		if (result != XUiC_ConfirmationPrompt.Result.Cancelled && result == XUiC_ConfirmationPrompt.Result.Confirmed)
		{
			if (!SignDataManager.Instance.TryDeleteSign(this.signId))
			{
				Log.Error(string.Format("Failed to delete sign with ID: {0}", this.signId));
				return;
			}
			Action onSignAddOrRemove = this.OnSignAddOrRemove;
			if (onSignAddOrRemove != null)
			{
				onSignAddOrRemove();
			}
			this.galleryWindow.RefreshAndSelect(SignData.defaultSignDataID);
		}
	}

	// Token: 0x06008406 RID: 33798 RVA: 0x0032738E File Offset: 0x0032558E
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnWillRender(Material mat)
	{
		SignDataManager.Instance.TryApplyRenderingData(this.signId, 1f, mat, null, SignUIStyle.Standard);
	}

	// Token: 0x06008407 RID: 33799 RVA: 0x003273A9 File Offset: 0x003255A9
	public override void Update(float _dt)
	{
		base.Update(_dt);
		this.UpdateInputs();
		if (this.IsDirty && base.ViewComponent.IsVisible)
		{
			this.IsDirty = false;
		}
	}

	// Token: 0x06008408 RID: 33800 RVA: 0x003273D4 File Offset: 0x003255D4
	[PublicizedFrom(EAccessModifier.Private)]
	public void UpdateInputs()
	{
		if (this.confirmationPrompt.IsVisible || this.sharingPrompt.IsVisible || this.signData == null)
		{
			return;
		}
		if (InputUtils.ControlKeyPressed && Input.GetKeyDown(KeyCode.D))
		{
			this.DuplicateSign();
		}
		if (Input.GetKeyDown(KeyCode.Delete))
		{
			this.DeleteSign();
		}
	}

	// Token: 0x17000F84 RID: 3972
	// (get) Token: 0x06008409 RID: 33801 RVA: 0x0032742C File Offset: 0x0032562C
	[XuiXmlBinding("signname")]
	public string SignName
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			if (!this.signId.IsValid)
			{
				return Localization.Get("lblSignNone", false, null);
			}
			if (this.signData == null)
			{
				return string.Format(Localization.Get("lblSignMissing", false, null), this.signId.signGuid.ToString());
			}
			return this.signData.name;
		}
	}

	// Token: 0x17000F85 RID: 3973
	// (get) Token: 0x0600840A RID: 33802 RVA: 0x00327491 File Offset: 0x00325691
	[XuiXmlBinding("libraryname")]
	public string LibraryName
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return SignDataManager.GetLibraryNiceName(this.signId);
		}
	}

	// Token: 0x17000F86 RID: 3974
	// (get) Token: 0x0600840B RID: 33803 RVA: 0x0032749E File Offset: 0x0032569E
	[XuiXmlBinding("lastmodified")]
	public string LastModified
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			if (!this.signId.IsValid || this.signData == null)
			{
				return "-";
			}
			return this.signData.lastModified.ToString("g");
		}
	}

	// Token: 0x17000F87 RID: 3975
	// (get) Token: 0x0600840C RID: 33804 RVA: 0x003274D0 File Offset: 0x003256D0
	[XuiXmlBinding("showsharing")]
	public bool ShowSharing
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.signId.IsValid && this.signData != null && SignDataManager.IsPlayerLibraryId(this.signId.libraryId);
		}
	}

	// Token: 0x17000F88 RID: 3976
	// (get) Token: 0x0600840D RID: 33805 RVA: 0x003274F9 File Offset: 0x003256F9
	[XuiXmlBinding("sharinglevel")]
	public string SharingLevel
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			if (!this.ShowSharing)
			{
				return "-";
			}
			return Localization.Get("lblSignSharing" + SignDataManager.Instance.GetEffectiveSharing(this.signId).ToStringCached<SignData.SignSharing>(), false, null);
		}
	}

	// Token: 0x0600840E RID: 33806 RVA: 0x00327530 File Offset: 0x00325730
	public void SetSignInfo(GlobalSignId signId)
	{
		SignData signData;
		bool flag = SignDataManager.Instance.TryGetSignData(signId, out signData);
		this.signId = signId;
		this.signData = signData;
		this.signMaterial.IsVisible = signId.IsValid && flag;
		bool flag2 = flag && XUiC_SignInfoWindow.CheckEditsAllowed(signId);
		this.btnEdit.Enabled = flag2;
		this.btnDelete.Enabled = flag2;
		bool flag3 = flag && XUiC_SignInfoWindow.CheckCopyAllowed(signId);
		this.btnDuplicate.Enabled = flag3;
		this.btnExport.Enabled = flag3;
		bool flag4 = flag && SignDataManager.IsPlayerLibraryId(signId.libraryId);
		this.btnSharing.Enabled = flag2 && flag4;
		base.RefreshBindings();
	}

	// Token: 0x0600840F RID: 33807 RVA: 0x003275E0 File Offset: 0x003257E0
	[PublicizedFrom(EAccessModifier.Private)]
	public static bool CheckEditsAllowed(GlobalSignId signId)
	{
		if (!signId.IsValid)
		{
			return false;
		}
		if (signId.libraryId == "[D]")
		{
			return false;
		}
		if (SignDataManager.localLibraryIds.Contains(signId.libraryId))
		{
			return false;
		}
		if (SignDataManager.IsPlayerLibraryId(signId.libraryId))
		{
			return XUiC_SignInfoWindow.IsLocallyOwned(signId);
		}
		return PrefabEditModeManager.Instance.IsActive();
	}

	// Token: 0x06008410 RID: 33808 RVA: 0x00327640 File Offset: 0x00325840
	[PublicizedFrom(EAccessModifier.Private)]
	public static bool CheckCopyAllowed(GlobalSignId signId)
	{
		return signId.IsValid && !SignDataManager.localLibraryIds.Contains(signId.libraryId) && (!SignDataManager.IsPlayerLibraryId(signId.libraryId) || XUiC_SignInfoWindow.IsLocallyOwned(signId) || (SignDataManager.Instance.GetEffectiveSharing(signId) == SignData.SignSharing.Copyable && SignDataManager.IsLocalPlayerAlliedWith(signId.libraryId)));
	}

	// Token: 0x06008411 RID: 33809 RVA: 0x003276A0 File Offset: 0x003258A0
	[PublicizedFrom(EAccessModifier.Private)]
	public static bool IsLocallyOwned(GlobalSignId signId)
	{
		return signId.libraryId == PlatformManager.InternalLocalUserIdentifier.CombinedString;
	}

	// Token: 0x04006209 RID: 25097
	[PublicizedFrom(EAccessModifier.Private)]
	public GlobalSignId signId = GlobalSignId.InvalidId;

	// Token: 0x0400620A RID: 25098
	[PublicizedFrom(EAccessModifier.Private)]
	public SignData signData;

	// Token: 0x0400620B RID: 25099
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiV_Texture signMaterial;

	// Token: 0x0400620C RID: 25100
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_SimpleButton btnEdit;

	// Token: 0x0400620D RID: 25101
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_SimpleButton btnDuplicate;

	// Token: 0x0400620E RID: 25102
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_SimpleButton btnDelete;

	// Token: 0x0400620F RID: 25103
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_SimpleButton btnExport;

	// Token: 0x04006210 RID: 25104
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_SimpleButton btnSharing;

	// Token: 0x04006211 RID: 25105
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_SignGalleryWindow galleryWindow;

	// Token: 0x04006212 RID: 25106
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_ConfirmationPrompt confirmationPrompt;

	// Token: 0x04006213 RID: 25107
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_SignSharingPrompt sharingPrompt;

	// Token: 0x04006214 RID: 25108
	public Action OnSignAddOrRemove;
}
