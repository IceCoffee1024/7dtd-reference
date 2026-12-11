using System;
using Platform;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000DA7 RID: 3495
[Preserve]
public class XUiC_SaveManagementPrompt : XUiController
{
	// Token: 0x17000B56 RID: 2902
	// (get) Token: 0x06006989 RID: 27017 RVA: 0x0029D989 File Offset: 0x0029BB89
	// (set) Token: 0x0600698A RID: 27018 RVA: 0x0029D991 File Offset: 0x0029BB91
	[XuiXmlBinding("showStorageType")]
	public bool ShowStorageType
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000B57 RID: 2903
	// (get) Token: 0x0600698B RID: 27019 RVA: 0x0029D99A File Offset: 0x0029BB9A
	// (set) Token: 0x0600698C RID: 27020 RVA: 0x0029D9A2 File Offset: 0x0029BBA2
	[XuiXmlBinding("canChangeStorageType")]
	public bool CanChangeStorageType
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000B58 RID: 2904
	// (get) Token: 0x0600698D RID: 27021 RVA: 0x0029D9AB File Offset: 0x0029BBAB
	// (set) Token: 0x0600698E RID: 27022 RVA: 0x0029D9B3 File Offset: 0x0029BBB3
	[XuiXmlBinding("applyValid")]
	public bool ActionIsValid
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000B59 RID: 2905
	// (get) Token: 0x0600698F RID: 27023 RVA: 0x0029D9BC File Offset: 0x0029BBBC
	[XuiXmlBinding("canCopy")]
	public bool CanCopy
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return !this.isRemoteSave;
		}
	}

	// Token: 0x17000B5A RID: 2906
	// (get) Token: 0x06006990 RID: 27024 RVA: 0x0029D9BC File Offset: 0x0029BBBC
	[XuiXmlBinding("showNameInput")]
	public bool ShowNameInput
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return !this.isRemoteSave;
		}
	}

	// Token: 0x17000B5B RID: 2907
	// (get) Token: 0x06006991 RID: 27025 RVA: 0x0029D9C7 File Offset: 0x0029BBC7
	[XuiXmlBinding("showSaveDataLimit")]
	public bool ShowSaveDataLimit
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			SaveInfoProvider.WorldEntryInfo worldEntryInfo = this.worldInfo;
			return worldEntryInfo != null && worldEntryInfo.WorldSize != null;
		}
	}

	// Token: 0x17000B5C RID: 2908
	// (get) Token: 0x06006992 RID: 27026 RVA: 0x0029D9DF File Offset: 0x0029BBDF
	[XuiXmlBinding("showIsArchived")]
	public bool ShowIsArchived
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return PlatformManager.MultiPlatform.UserDataRoaming.IsSupported;
		}
	}

	// Token: 0x17000B5D RID: 2909
	// (get) Token: 0x06006993 RID: 27027 RVA: 0x0029D9F0 File Offset: 0x0029BBF0
	[XuiXmlBinding("canChangeIsArchived")]
	public bool CanChangeIsArchived
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			XUiC_ComboBoxEnum<UserDataStorageType> xuiC_ComboBoxEnum = this.cbxStorageType;
			return xuiC_ComboBoxEnum != null && xuiC_ComboBoxEnum.Value.UsesDataLimit();
		}
	}

	// Token: 0x17000B5E RID: 2910
	// (get) Token: 0x06006994 RID: 27028 RVA: 0x0029DA08 File Offset: 0x0029BC08
	[XuiXmlBinding("confirmTextKey")]
	public string ConfirmTextKey
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			XUiC_SaveManagementPrompt.SaveManagementMode saveManagementMode = this.mode;
			string text;
			if (saveManagementMode != XUiC_SaveManagementPrompt.SaveManagementMode.Copy)
			{
				if (saveManagementMode != XUiC_SaveManagementPrompt.SaveManagementMode.Manage)
				{
					throw new Exception("Unhandled SaveManagementMode");
				}
				text = (this.isMove ? "xuiDmMoveSave" : "btnApply");
			}
			else
			{
				text = "xuiDmCopySave";
			}
			return text;
		}
	}

	// Token: 0x17000B5F RID: 2911
	// (get) Token: 0x06006995 RID: 27029 RVA: 0x0029DA50 File Offset: 0x0029BC50
	[XuiXmlBinding("titleTextKey")]
	public string TitleTextKey
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			XUiC_SaveManagementPrompt.SaveManagementMode saveManagementMode = this.mode;
			string text;
			if (saveManagementMode != XUiC_SaveManagementPrompt.SaveManagementMode.Copy)
			{
				if (saveManagementMode != XUiC_SaveManagementPrompt.SaveManagementMode.Manage)
				{
					throw new Exception("Unhandled SaveManagementMode");
				}
				text = "xuiDmManageSave";
			}
			else
			{
				text = "xuiDmCopySave";
			}
			return text;
		}
	}

	// Token: 0x1400008F RID: 143
	// (add) Token: 0x06006996 RID: 27030 RVA: 0x0029DA88 File Offset: 0x0029BC88
	// (remove) Token: 0x06006997 RID: 27031 RVA: 0x0029DAC0 File Offset: 0x0029BCC0
	public event XUiC_SaveManagementPrompt.SaveManagementActionCopy OnCopyConfirmed;

	// Token: 0x14000090 RID: 144
	// (add) Token: 0x06006998 RID: 27032 RVA: 0x0029DAF8 File Offset: 0x0029BCF8
	// (remove) Token: 0x06006999 RID: 27033 RVA: 0x0029DB30 File Offset: 0x0029BD30
	public event XUiC_SaveManagementPrompt.SaveManagementActionMove OnMoveConfirmed;

	// Token: 0x14000091 RID: 145
	// (add) Token: 0x0600699A RID: 27034 RVA: 0x0029DB68 File Offset: 0x0029BD68
	// (remove) Token: 0x0600699B RID: 27035 RVA: 0x0029DBA0 File Offset: 0x0029BDA0
	public event XUiC_SaveManagementPrompt.SaveManagementActionApply OnApplyConfirmed;

	// Token: 0x0600699C RID: 27036 RVA: 0x0029DBD5 File Offset: 0x0029BDD5
	public override void Init()
	{
		base.Init();
		this.txtSaveName.UIInput.onValidate = new UIInput.OnValidate(GameUtils.ValidateGameNameInput);
	}

	// Token: 0x0600699D RID: 27037 RVA: 0x0029DBFC File Offset: 0x0029BDFC
	public override void OnClose()
	{
		base.OnClose();
		if (this.dataManagementBar == null)
		{
			return;
		}
		this.dataManagementBar.SetDeleteHovered(false);
		this.dataManagementBar.SetArchivePreviewRegion(XUiC_DataManagementBar.BarRegion.None);
		this.dataManagementBar.SetPendingBytes(0L);
		this.dataManagementBar.SetDisplayMode(XUiC_DataManagementBar.DisplayMode.Selection);
	}

	// Token: 0x0600699E RID: 27038 RVA: 0x0029DC4D File Offset: 0x0029BE4D
	[PublicizedFrom(EAccessModifier.Private)]
	public void cleanLinks()
	{
		this.saveInfo = null;
		this.worldInfo = null;
		this.dataManagementBar = null;
		this.OnCopyConfirmed = null;
		this.OnMoveConfirmed = null;
		this.OnApplyConfirmed = null;
	}

	// Token: 0x0600699F RID: 27039 RVA: 0x0029DC7C File Offset: 0x0029BE7C
	public override void Update(float _dt)
	{
		base.Update(_dt);
		if (XUiUtils.HotkeysAllowedFor(this.viewComponent, false) && this.xui.playerUI.playerInput.PermanentActions.Cancel.WasReleased)
		{
			ThreadManager.RunTaskAfterFrames(new Action(this.Cancel), 1);
		}
		base.handleDirtyUpdateDefault();
	}

	// Token: 0x060069A0 RID: 27040 RVA: 0x0029DCD8 File Offset: 0x0029BED8
	[PublicizedFrom(EAccessModifier.Private)]
	public void configureSaveDataLimitAllowedValues(UserDataStorageType _storageType)
	{
		SaveDataLimitType value = this.cbxSaveDataLimit.Value;
		this.cbxSaveDataLimit.Min = null;
		if (_storageType.UsesDataLimit())
		{
			if (value == SaveDataLimitType.Unlimited)
			{
				this.cbxSaveDataLimit.Value = SaveDataLimitType.VeryLong;
			}
			this.cbxSaveDataLimit.Min = new SaveDataLimitType?(SaveDataLimitType.Short);
		}
	}

	// Token: 0x060069A1 RID: 27041 RVA: 0x0029DD30 File Offset: 0x0029BF30
	[PublicizedFrom(EAccessModifier.Private)]
	public bool validateSizeLimit(out long _pendingSaveBytes)
	{
		if (this.worldInfo.WorldSize == null)
		{
			_pendingSaveBytes = Math.Max(this.saveInfo.SizeInfo.BytesOnDisk, this.saveInfo.SizeInfo.BytesReserved);
			return true;
		}
		SaveDataLimitType value = this.cbxSaveDataLimit.Value;
		if (value == SaveDataLimitType.Unlimited)
		{
			_pendingSaveBytes = this.saveInfo.SizeInfo.BytesOnDisk;
			return true;
		}
		long num = value.CalculateTotalSize(this.worldInfo.WorldSize.Value);
		if (this.saveInfo.SizeInfo.BytesOnDisk > num)
		{
			_pendingSaveBytes = this.saveInfo.SizeInfo.BytesOnDisk;
			return false;
		}
		_pendingSaveBytes = num;
		return true;
	}

	// Token: 0x060069A2 RID: 27042 RVA: 0x0029DDE0 File Offset: 0x0029BFE0
	[PublicizedFrom(EAccessModifier.Private)]
	public void validate()
	{
		long num;
		bool flag = this.validateSizeLimit(out num);
		long num2 = (this.cbxIsArchived.Value ? this.saveInfo.SizeInfo.BytesOnDisk : num);
		if (this.worldInfo.ShouldBeMovedWithSave(this.cbxStorageType.Value))
		{
			num2 += this.worldInfo.WorldDataSize;
		}
		bool flag2 = !this.cbxStorageType.Value.UsesDataLimit() || num2 <= SaveInfoProvider.Instance.TotalAvailableBytes;
		this.cbxSaveDataLimit.TextColor = (flag ? Color.white : Color.red);
		bool flag3 = this.isRemoteSave || this.validateNameAvailable(this.txtSaveName.Text, this.cbxStorageType.Value);
		bool flag4 = !this.isRemoteSave && !string.Equals(this.txtSaveName.Text, this.saveInfo.Name, StringComparison.Ordinal);
		bool flag5 = this.cbxStorageType.Value != this.saveInfo.StorageType;
		this.isMove = flag4 || flag5;
		bool flag6 = flag3 || (this.mode == XUiC_SaveManagementPrompt.SaveManagementMode.Manage && !this.isMove);
		this.txtSaveName.ActiveTextColor = (flag6 ? Color.white : Color.red);
		this.ActionIsValid = flag && flag2 && flag6;
		this.updateDataBarPreview(num2, flag5);
		base.RefreshBindings();
	}

	// Token: 0x060069A3 RID: 27043 RVA: 0x0029DF4C File Offset: 0x0029C14C
	[PublicizedFrom(EAccessModifier.Private)]
	public void updateDataBarPreview(long _pendingBytes, bool _storageChanged)
	{
		if (this.dataManagementBar == null)
		{
			return;
		}
		bool flag = this.cbxStorageType.Value.UsesDataLimit();
		bool flag2 = this.saveInfo.StorageType.UsesDataLimit();
		if (flag && (this.mode == XUiC_SaveManagementPrompt.SaveManagementMode.Copy || !flag2))
		{
			this.dataManagementBar.SetDeleteHovered(false);
			this.dataManagementBar.SetArchivePreviewRegion(XUiC_DataManagementBar.BarRegion.None);
			this.dataManagementBar.SetDisplayMode(XUiC_DataManagementBar.DisplayMode.Preview);
			this.dataManagementBar.SetPendingBytes(_pendingBytes);
			return;
		}
		if (this.mode == XUiC_SaveManagementPrompt.SaveManagementMode.Manage && flag2 && _storageChanged && !flag)
		{
			this.dataManagementBar.SetPendingBytes(0L);
			this.dataManagementBar.SetArchivePreviewRegion(XUiC_DataManagementBar.BarRegion.None);
			this.dataManagementBar.SetDisplayMode(XUiC_DataManagementBar.DisplayMode.Selection);
			this.dataManagementBar.SetSelectionDepth(XUiC_DataManagementBar.SelectionDepth.Secondary);
			this.dataManagementBar.SetDeleteHovered(true);
			return;
		}
		if (!flag || !flag2 || _storageChanged)
		{
			this.dataManagementBar.SetDeleteHovered(false);
			this.dataManagementBar.SetArchivePreviewRegion(XUiC_DataManagementBar.BarRegion.None);
			this.dataManagementBar.SetPendingBytes(0L);
			this.dataManagementBar.SetDisplayMode(XUiC_DataManagementBar.DisplayMode.Selection);
			return;
		}
		long num = _pendingBytes - this.saveInfo.SizeInfo.ReportedSize;
		this.dataManagementBar.SetDeleteHovered(false);
		if (num < 0L)
		{
			long num2 = this.saveInfo.BarStartOffset + _pendingBytes;
			XUiC_DataManagementBar.BarRegion barRegion = new XUiC_DataManagementBar.BarRegion(num2, -num);
			this.dataManagementBar.SetDisplayMode(XUiC_DataManagementBar.DisplayMode.Selection);
			this.dataManagementBar.SetSelectionDepth(XUiC_DataManagementBar.SelectionDepth.Secondary);
			this.dataManagementBar.SetArchivePreviewRegion(barRegion);
			return;
		}
		if (num > 0L)
		{
			this.dataManagementBar.SetArchivePreviewRegion(XUiC_DataManagementBar.BarRegion.None);
			this.dataManagementBar.SetDisplayMode(XUiC_DataManagementBar.DisplayMode.Preview);
			this.dataManagementBar.SetPendingBytes(num);
			return;
		}
		this.dataManagementBar.SetArchivePreviewRegion(XUiC_DataManagementBar.BarRegion.None);
		this.dataManagementBar.SetPendingBytes(0L);
		this.dataManagementBar.SetDisplayMode(XUiC_DataManagementBar.DisplayMode.Selection);
	}

	// Token: 0x060069A4 RID: 27044 RVA: 0x0029E118 File Offset: 0x0029C318
	[PublicizedFrom(EAccessModifier.Private)]
	public bool validateNameAvailable(string _name, UserDataStorageType _storageType)
	{
		return !string.IsNullOrEmpty(_name) && !SdDirectory.Exists(GameIO.GetSaveGameDir(this.worldInfo.Name, _name, _storageType));
	}

	// Token: 0x060069A5 RID: 27045 RVA: 0x0029E13E File Offset: 0x0029C33E
	[XuiBindEvent("OnChangeHandler", "txtSaveName")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void TxtSaveName_OnChanged(XUiController _sender, string _text, bool _changeFromCode)
	{
		this.validate();
	}

	// Token: 0x060069A6 RID: 27046 RVA: 0x0029E146 File Offset: 0x0029C346
	[XuiBindEvent("OnValueChanged", "cbxStorageType")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void CbxStorageType_OnValueChanged(XUiController _sender, UserDataStorageType _oldValue, UserDataStorageType _newValue)
	{
		this.configureSaveDataLimitAllowedValues(_newValue);
		this.cbxIsArchived.Value = _newValue.UsesDataLimit() && this.cbxIsArchived.Value;
		this.validate();
	}

	// Token: 0x060069A7 RID: 27047 RVA: 0x0029E13E File Offset: 0x0029C33E
	[XuiBindEvent("OnValueChanged", "cbxIsArchived")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void CbxIsArchived_OnValueChanged(XUiController _sender, bool _oldValue, bool _newValue)
	{
		this.validate();
	}

	// Token: 0x060069A8 RID: 27048 RVA: 0x0029E13E File Offset: 0x0029C33E
	[XuiBindEvent("OnValueChanged", "cbxSaveDataLimit")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void CbxSaveDataLimit_OnValueChanged(XUiController _sender, SaveDataLimitType _oldValue, SaveDataLimitType _newValue)
	{
		this.validate();
	}

	// Token: 0x060069A9 RID: 27049 RVA: 0x0029E176 File Offset: 0x0029C376
	public void Cancel()
	{
		this.xui.playerUI.windowManager.Close(this.windowGroup, false);
		this.cleanLinks();
	}

	// Token: 0x060069AA RID: 27050 RVA: 0x0029E19A File Offset: 0x0029C39A
	[XuiBindEvent("OnPress", "btnCancel")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnCancel_OnPressed(XUiController _sender, int _mouseButton)
	{
		this.Cancel();
	}

	// Token: 0x060069AB RID: 27051 RVA: 0x0029E1A4 File Offset: 0x0029C3A4
	[XuiBindEvent("OnPress", "btnConfirm")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnConfirm_OnPressed(XUiController _sender, int _mouseButton)
	{
		this.xui.playerUI.windowManager.Close(this.windowGroup, false);
		bool value = this.cbxIsArchived.Value;
		long num = ((this.worldInfo.WorldSize != null) ? this.cbxSaveDataLimit.Value.CalculateTotalSize(this.worldInfo.WorldSize.Value) : this.saveInfo.SizeInfo.BytesReserved);
		XUiC_SaveManagementPrompt.SaveManagementMode saveManagementMode = this.mode;
		if (saveManagementMode != XUiC_SaveManagementPrompt.SaveManagementMode.Copy)
		{
			if (saveManagementMode == XUiC_SaveManagementPrompt.SaveManagementMode.Manage)
			{
				if (this.isMove)
				{
					this.performMove(this.txtSaveName.Text, this.cbxStorageType.Value, value, num);
				}
				else
				{
					this.performApply(value, num);
				}
			}
		}
		else
		{
			this.performCopy(this.txtSaveName.Text, this.cbxStorageType.Value, value, num);
		}
		this.cleanLinks();
	}

	// Token: 0x060069AC RID: 27052 RVA: 0x0029E284 File Offset: 0x0029C484
	[PublicizedFrom(EAccessModifier.Private)]
	public void performCopy(string _targetName, UserDataStorageType _storageType, bool _isArchived, long _reservedBytes)
	{
		UserDataManagement.GameSaveCopy gameSaveCopy;
		try
		{
			gameSaveCopy = new UserDataManagement.GameSaveCopy(this.saveInfo, _targetName, _storageType);
		}
		catch (Exception ex)
		{
			Log.Error("Failed to create save copy operation: " + ex.Message);
			return;
		}
		UserDataManagement.SaveCopyResultInfo saveCopyResultInfo = gameSaveCopy.PerformCopy();
		if (saveCopyResultInfo.Result == UserDataManagement.Result.Success)
		{
			UserDataManagement.SetSaveArchived(saveCopyResultInfo.NewSaveDir, _isArchived);
			if (!this.isRemoteSave)
			{
				UserDataManagement.SetSaveDataLimit(saveCopyResultInfo.NewSaveDir, _reservedBytes);
			}
		}
		UserDataStorageType userDataStorageType = (gameSaveCopy.WorldRequiresMoving ? _storageType : this.worldInfo.Location.StorageType);
		XUiC_SaveManagementPrompt.SaveManagementActionCopy onCopyConfirmed = this.OnCopyConfirmed;
		if (onCopyConfirmed == null)
		{
			return;
		}
		onCopyConfirmed(saveCopyResultInfo.Result, _targetName, this.worldInfo.Name, userDataStorageType);
	}

	// Token: 0x060069AD RID: 27053 RVA: 0x0029E33C File Offset: 0x0029C53C
	[PublicizedFrom(EAccessModifier.Private)]
	public void performMove(string _targetName, UserDataStorageType _storageType, bool _isArchived, long _reservedBytes)
	{
		UserDataManagement.GameSaveMove gameSaveMove;
		try
		{
			gameSaveMove = new UserDataManagement.GameSaveMove(this.saveInfo, _targetName, _storageType);
		}
		catch (Exception ex)
		{
			Log.Error("Failed to create save move operation: " + ex.Message);
			return;
		}
		UserDataManagement.SaveMoveResultInfo saveMoveResultInfo = gameSaveMove.PerformMove();
		if (saveMoveResultInfo.Result == UserDataManagement.Result.Success)
		{
			UserDataManagement.SetSaveArchived(saveMoveResultInfo.NewSaveDir, _isArchived);
			if (!this.isRemoteSave)
			{
				UserDataManagement.SetSaveDataLimit(saveMoveResultInfo.NewSaveDir, _reservedBytes);
			}
		}
		UserDataStorageType userDataStorageType = (gameSaveMove.WorldRequiresMoving ? _storageType : this.worldInfo.Location.StorageType);
		XUiC_SaveManagementPrompt.SaveManagementActionMove onMoveConfirmed = this.OnMoveConfirmed;
		if (onMoveConfirmed == null)
		{
			return;
		}
		onMoveConfirmed(saveMoveResultInfo.Result, _targetName, this.worldInfo.Name, userDataStorageType);
	}

	// Token: 0x060069AE RID: 27054 RVA: 0x0029E3F4 File Offset: 0x0029C5F4
	[PublicizedFrom(EAccessModifier.Private)]
	public void performApply(bool _isArchived, long _reservedBytes)
	{
		UserDataManagement.SetSaveArchived(this.saveInfo.SaveDir, _isArchived);
		if (!this.isRemoteSave)
		{
			UserDataManagement.SetSaveDataLimit(this.saveInfo.SaveDir, _reservedBytes);
		}
		SaveInfoProvider.Instance.SetDirty();
		XUiC_SaveManagementPrompt.SaveManagementActionApply onApplyConfirmed = this.OnApplyConfirmed;
		if (onApplyConfirmed == null)
		{
			return;
		}
		onApplyConfirmed();
	}

	// Token: 0x060069AF RID: 27055 RVA: 0x0029E448 File Offset: 0x0029C648
	[PublicizedFrom(EAccessModifier.Private)]
	public void setValues(XUiC_SaveManagementPrompt.SaveManagementMode _mode, SaveInfoProvider.SaveEntryInfo _saveInfo, SaveInfoProvider.WorldEntryInfo _worldInfo)
	{
		this.mode = _mode;
		this.saveInfo = _saveInfo;
		this.worldInfo = _worldInfo;
		this.isRemoteSave = _worldInfo.Type == SaveInfoProvider.RemoteWorldsType;
		this.ShowStorageType = PlatformManager.MultiPlatform.UserDataRoaming.IsRoamingOptional;
		this.CanChangeStorageType = true;
		this.txtSaveName.Text = ((_mode == XUiC_SaveManagementPrompt.SaveManagementMode.Copy) ? (_saveInfo.Name + " - Copy") : (_saveInfo.Name ?? ""));
		this.cbxIsArchived.Value = _saveInfo.StorageType.UsesDataLimit() && _saveInfo.SizeInfo.IsArchived;
		this.cbxSaveDataLimit.Min = null;
		if (_worldInfo.WorldSize != null)
		{
			SaveDataLimitType saveDataLimitType;
			if (!_saveInfo.StorageType.UsesDataLimit() && _saveInfo.SizeInfo.BytesReserved <= 0L)
			{
				this.cbxSaveDataLimit.Value = SaveDataLimitType.Unlimited;
			}
			else if (SaveDataLimitExtensions.TryCalculateSaveDataLimitType(_saveInfo.SizeInfo.BytesReserved, _worldInfo.WorldSize.Value, out saveDataLimitType))
			{
				this.cbxSaveDataLimit.Value = saveDataLimitType;
			}
			else
			{
				this.cbxSaveDataLimit.Value = SaveDataLimitType.VeryLong;
			}
			this.cbxStorageType.Value = _saveInfo.StorageType;
		}
		else if (_saveInfo.SizeInfo.BytesReserved > 0L)
		{
			this.cbxStorageType.Value = _saveInfo.StorageType;
			this.CanChangeStorageType = true;
		}
		else
		{
			this.cbxStorageType.Value = UserDataStorageType.DeviceLocal;
			this.CanChangeStorageType = false;
		}
		this.configureSaveDataLimitAllowedValues(this.cbxStorageType.Value);
		this.validate();
	}

	// Token: 0x060069B0 RID: 27056 RVA: 0x0029E5DC File Offset: 0x0029C7DC
	public static void Show(XUi _xui, XUiC_DataManagementBar _dataManagementBar, XUiC_SaveManagementPrompt.SaveManagementMode _mode, SaveInfoProvider.SaveEntryInfo _saveInfo, SaveInfoProvider.WorldEntryInfo _worldInfo, XUiC_SaveManagementPrompt.SaveManagementActionCopy _onCopied, XUiC_SaveManagementPrompt.SaveManagementActionMove _onMoved, XUiC_SaveManagementPrompt.SaveManagementActionApply _onApplied)
	{
		XUiC_SaveManagementPrompt childByType = _xui.GetChildByType<XUiC_SaveManagementPrompt>();
		childByType.dataManagementBar = _dataManagementBar;
		childByType.OnCopyConfirmed = _onCopied;
		childByType.OnMoveConfirmed = _onMoved;
		childByType.OnApplyConfirmed = _onApplied;
		childByType.setValues(_mode, _saveInfo, _worldInfo);
		_xui.playerUI.windowManager.Open(childByType.windowGroup, false);
	}

	// Token: 0x0400514D RID: 20813
	[XuiBindComponent("btnCancel", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_Button btnCancel;

	// Token: 0x0400514E RID: 20814
	[XuiBindComponent("btnConfirm", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_Button btnConfirm;

	// Token: 0x0400514F RID: 20815
	[XuiBindComponent("txtSaveName", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_TextInput txtSaveName;

	// Token: 0x04005150 RID: 20816
	[XuiBindComponent("cbxStorageType", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_ComboBoxEnum<UserDataStorageType> cbxStorageType;

	// Token: 0x04005151 RID: 20817
	[XuiBindComponent("cbxIsArchived", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_ComboBoxBool cbxIsArchived;

	// Token: 0x04005152 RID: 20818
	[XuiBindComponent("cbxSaveDataLimit", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_ComboBoxEnum<SaveDataLimitType> cbxSaveDataLimit;

	// Token: 0x04005153 RID: 20819
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_DataManagementBar dataManagementBar;

	// Token: 0x04005154 RID: 20820
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_SaveManagementPrompt.SaveManagementMode mode;

	// Token: 0x04005157 RID: 20823
	[PublicizedFrom(EAccessModifier.Private)]
	public bool isRemoteSave;

	// Token: 0x04005159 RID: 20825
	[PublicizedFrom(EAccessModifier.Private)]
	public bool isMove;

	// Token: 0x0400515A RID: 20826
	[PublicizedFrom(EAccessModifier.Private)]
	public SaveInfoProvider.SaveEntryInfo saveInfo;

	// Token: 0x0400515B RID: 20827
	[PublicizedFrom(EAccessModifier.Private)]
	public SaveInfoProvider.WorldEntryInfo worldInfo;

	// Token: 0x02000DA8 RID: 3496
	public enum SaveManagementMode
	{
		// Token: 0x04005160 RID: 20832
		Copy,
		// Token: 0x04005161 RID: 20833
		Manage
	}

	// Token: 0x02000DA9 RID: 3497
	// (Invoke) Token: 0x060069B3 RID: 27059
	public delegate void SaveManagementActionCopy(UserDataManagement.Result _result, string _targetSaveName, string _worldName, UserDataStorageType _expectedWorldStorage);

	// Token: 0x02000DAA RID: 3498
	// (Invoke) Token: 0x060069B7 RID: 27063
	public delegate void SaveManagementActionMove(UserDataManagement.Result _result, string _targetSaveName, string _worldName, UserDataStorageType _expectedWorldStorage);

	// Token: 0x02000DAB RID: 3499
	// (Invoke) Token: 0x060069BB RID: 27067
	public delegate void SaveManagementActionApply();
}
