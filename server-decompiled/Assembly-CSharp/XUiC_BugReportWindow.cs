using System;
using System.Collections;
using System.Runtime.CompilerServices;
using Backtrace.Unity.Model;
using Platform;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000E0F RID: 3599
[Preserve]
public class XUiC_BugReportWindow : XUiController
{
	// Token: 0x17000C3E RID: 3134
	// (get) Token: 0x06006D89 RID: 28041 RVA: 0x002AD519 File Offset: 0x002AB719
	[XuiXmlBinding("intimeout")]
	public bool InTimeout
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return XUiC_BugReportWindow.lastSubmissionTime >= 0f && Time.time - XUiC_BugReportWindow.lastSubmissionTime < 600f;
		}
	}

	// Token: 0x17000C3F RID: 3135
	// (get) Token: 0x06006D8A RID: 28042 RVA: 0x002AD53B File Offset: 0x002AB73B
	// (set) Token: 0x06006D8B RID: 28043 RVA: 0x002AD55D File Offset: 0x002AB75D
	[XuiXmlBinding("description")]
	public string Description
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			XUiC_TextInput xuiC_TextInput = this.txtDescription;
			return ((xuiC_TextInput != null) ? xuiC_TextInput.Text.Trim() : null) ?? "";
		}
		[PublicizedFrom(EAccessModifier.Private)]
		set
		{
			this.txtDescription.Text = value ?? "";
			this.IsDirty = true;
		}
	}

	// Token: 0x17000C40 RID: 3136
	// (get) Token: 0x06006D8C RID: 28044 RVA: 0x002AD57B File Offset: 0x002AB77B
	[XuiXmlBinding("attach_saves_enabled")]
	public bool AttachSavesEnabled
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return BacktraceUtils.BugReportAttachSaveFeature;
		}
	}

	// Token: 0x17000C41 RID: 3137
	// (get) Token: 0x06006D8D RID: 28045 RVA: 0x002AD582 File Offset: 0x002AB782
	[XuiXmlBinding("game_running")]
	public bool GameRunningBinding
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return XUiC_BugReportWindow.GameRunning;
		}
	}

	// Token: 0x17000C42 RID: 3138
	// (get) Token: 0x06006D8E RID: 28046 RVA: 0x002AD589 File Offset: 0x002AB789
	public static bool GameRunning
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return GameManager.Instance.gameStateManager.IsGameStarted();
		}
	}

	// Token: 0x06006D8F RID: 28047 RVA: 0x002AD59A File Offset: 0x002AB79A
	public override void Init()
	{
		base.Init();
		this.windowGroup.isEscClosable = false;
		this.saveSelectWindow.GetChildByType<XUiC_BugReportSavesList>().SelectionChanged += this.List_SelectionChanged;
	}

	// Token: 0x06006D90 RID: 28048 RVA: 0x002AD5CA File Offset: 0x002AB7CA
	[PublicizedFrom(EAccessModifier.Private)]
	public void List_SelectionChanged(XUiC_List<XUiC_BugReportSavesList.ListEntry> _list, XUiC_BugReportSavesList.ListEntry _previousEntry, XUiC_BugReportSavesList.ListEntry _newEntry)
	{
		this.selectedSaveInfo = ((_newEntry != null) ? _newEntry.SaveEntryInfo : null);
		this.IsDirty = true;
	}

	// Token: 0x06006D91 RID: 28049 RVA: 0x002AD5E8 File Offset: 0x002AB7E8
	[XuiBindEvent("OnValueChanged", "comboAttachSave")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void ComboAttachSave_OnValueChanged(XUiController _sender, bool _oldValue, bool _newValue)
	{
		if (!XUiC_BugReportWindow.GameRunning)
		{
			this.saveSelectWindow.ViewComponent.IsVisible = _newValue;
			if (!_newValue)
			{
				this.selectedSaveInfo = null;
				XUiC_BugReportSaveSelect xuiC_BugReportSaveSelect = this.saveSelectWindow;
				if (xuiC_BugReportSaveSelect != null)
				{
					xuiC_BugReportSaveSelect.List.ClearSelection();
				}
			}
		}
		this.IsDirty = true;
	}

	// Token: 0x06006D92 RID: 28050 RVA: 0x002AD634 File Offset: 0x002AB834
	public static void Open()
	{
		LocalPlayerUI primaryUI = LocalPlayerUI.primaryUI;
		XUiC_BugReportWindow childByType = primaryUI.xui.GetChildByType<XUiC_BugReportWindow>();
		primaryUI.windowManager.Open(childByType.windowGroup, XUiC_BugReportWindow.GameRunning);
	}

	// Token: 0x06006D93 RID: 28051 RVA: 0x002AD668 File Offset: 0x002AB868
	public override void OnOpen()
	{
		base.OnOpen();
		this.Description = "";
		this.selectedSaveInfo = null;
		this.uploading = false;
		this.comboAttachSave.Value = false;
		this.comboAttachScreenshot.Value = false;
		if (XUiC_BugReportWindow.GameRunning)
		{
			GameManager.Instance.Pause(true);
		}
		this.IsDirty = true;
	}

	// Token: 0x06006D94 RID: 28052 RVA: 0x002AD6C5 File Offset: 0x002AB8C5
	public override void OnClose()
	{
		base.OnClose();
		this.uploading = false;
		if (XUiC_BugReportWindow.GameRunning)
		{
			GameManager.Instance.Pause(false);
		}
	}

	// Token: 0x06006D95 RID: 28053 RVA: 0x002AD6E8 File Offset: 0x002AB8E8
	public override void Update(float _dt)
	{
		base.Update(_dt);
		if (!XUiC_BugReportWindow.GameRunning && this.saveSelectWindow != null && this.saveSelectWindow.ViewComponent.IsVisible != this.comboAttachSave.Value)
		{
			this.saveSelectWindow.ViewComponent.IsVisible = this.comboAttachSave.Value;
		}
		else if (XUiC_BugReportWindow.GameRunning && this.saveSelectWindow != null && this.saveSelectWindow.ViewComponent.IsVisible)
		{
			this.saveSelectWindow.ViewComponent.IsVisible = false;
		}
		if (!this.uploading && (this.xui.playerUI.playerInput.PermanentActions.Cancel.WasReleased || this.xui.playerUI.playerInput.GUIActions.Cancel.WasReleased))
		{
			this.xui.playerUI.windowManager.Close(this.windowGroup, false);
		}
		base.handleDirtyUpdateDefault();
	}

	// Token: 0x06006D96 RID: 28054 RVA: 0x0008ACDD File Offset: 0x00088EDD
	[XuiBindEvent("OnChangeHandler", "txtDescription")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void TxtDescriptionOnChanged(XUiController _sender, string _text, bool _changeFromCode)
	{
		this.IsDirty = true;
	}

	// Token: 0x06006D97 RID: 28055 RVA: 0x002AD7E4 File Offset: 0x002AB9E4
	[XuiBindEvent("OnPress", "btnSubmit")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnSubmitOnPressed(XUiController _sender, int _mouseButton)
	{
		if (!this.btnSubmit.ViewComponent.Enabled)
		{
			return;
		}
		XUiC_BugReportWindow.lastSubmissionTime = Time.time;
		ThreadManager.StartCoroutine(this.submitRoutine());
	}

	// Token: 0x06006D98 RID: 28056 RVA: 0x002AD80F File Offset: 0x002ABA0F
	[PublicizedFrom(EAccessModifier.Private)]
	public IEnumerator submitRoutine()
	{
		string saveName = "";
		string saveDir = "";
		string worldName = "";
		PathAbstractions.AbstractedLocation abstractedLocation = PathAbstractions.AbstractedLocation.None;
		if (this.comboAttachSave.Value)
		{
			if (XUiC_BugReportWindow.GameRunning)
			{
				saveName = GamePrefs.GetString(EnumGamePrefs.GameName);
				worldName = GamePrefs.GetString(EnumGamePrefs.GameWorld);
				if (GameManager.Instance.World.IsRemote())
				{
					saveDir = GameIO.GetSaveGameLocalDir();
				}
				else
				{
					saveDir = GameIO.GetSaveGameDir();
				}
				abstractedLocation = PathAbstractions.Contextual.FindActiveWorldLocation();
			}
			else
			{
				saveName = this.selectedSaveInfo.Name;
				saveDir = this.selectedSaveInfo.SaveDir;
				worldName = this.selectedSaveInfo.WorldEntry.Name;
				if (this.selectedSaveInfo.WorldEntry.Location.Type == PathAbstractions.EAbstractedLocationType.None && !this.selectedSaveInfo.WorldEntry.Type.Equals(SaveInfoProvider.DeletedWorldsType))
				{
					XUiC_BugReportWindow.<>c__DisplayClass29_0 CS$<>8__locals1 = new XUiC_BugReportWindow.<>c__DisplayClass29_0();
					CS$<>8__locals1.userWorldSelection = null;
					XUiC_WorldSelectionPopup.Open(this.xui, "xuiWorldConflictBugReport", worldName, delegate
					{
						CS$<>8__locals1.userWorldSelection = new PathAbstractions.AbstractedLocation?(PathAbstractions.AbstractedLocation.None);
					}, delegate(PathAbstractions.AbstractedLocation _location)
					{
						CS$<>8__locals1.userWorldSelection = new PathAbstractions.AbstractedLocation?(_location);
					});
					while (CS$<>8__locals1.userWorldSelection == null)
					{
						yield return null;
					}
					if (CS$<>8__locals1.userWorldSelection.Value.Type == PathAbstractions.EAbstractedLocationType.None)
					{
						yield break;
					}
					abstractedLocation = CS$<>8__locals1.userWorldSelection.Value;
					CS$<>8__locals1 = null;
				}
				else
				{
					abstractedLocation = this.selectedSaveInfo.WorldEntry.Location;
				}
			}
			PathAbstractions.EAbstractedLocationType type = abstractedLocation.Type;
			if (type - PathAbstractions.EAbstractedLocationType.LocalSave > 1)
			{
				abstractedLocation = PathAbstractions.AbstractedLocation.None;
			}
		}
		string worldDir = ((abstractedLocation.Type != PathAbstractions.EAbstractedLocationType.None) ? abstractedLocation.FullPath : null);
		this.uploading = true;
		string screenshotPath = null;
		if (this.comboAttachScreenshot.Value)
		{
			base.ViewComponent.IsVisible = false;
			GameManager.Instance.Pause(false);
			int num;
			for (int i = 0; i < 10; i = num + 1)
			{
				yield return null;
				num = i;
			}
			yield return ThreadManager.CoroutineWrapperWithExceptionCallback(GameUtils.TakeScreenshotEnum(GameUtils.EScreenshotMode.File, PlatformApplicationManager.Application.temporaryCachePath + "/" + Application.productName, 0f, false, 0, 0, false), delegate(Exception exception)
			{
				Log.Exception(exception, "Failed to take screenshot", "Engine.XUi", new SdtdErrorCodes?(SdtdErrorCodes.FileWriteError));
			});
			GameManager.Instance.Pause(true);
			yield return null;
			base.ViewComponent.IsVisible = true;
			screenshotPath = GameUtils.lastSavedScreenshotFilename;
		}
		yield return null;
		XUiC_ProgressWindow.Open(this.xui.playerUI, Localization.Get("xuiBugReportUploading", false, null), null, false, true, true);
		yield return new WaitForSecondsRealtime(0.5f);
		BacktraceUtils.SendBugReport(this.Description, worldName, saveName, worldDir, saveDir, this.comboAttachSave.Value, screenshotPath, new Action<BacktraceResult>(this.<submitRoutine>g__BugReportCallBack|29_1));
		yield break;
	}

	// Token: 0x06006D99 RID: 28057 RVA: 0x002AD820 File Offset: 0x002ABA20
	[PublicizedFrom(EAccessModifier.Private)]
	public void handlePostSubmissionClose()
	{
		XUiC_ProgressWindow.Close(this.xui.playerUI);
		this.xui.playerUI.windowManager.Close(base.WindowGroup, false);
		XUiC_MessageBoxWindowGroup.ShowOk(this.xui, Localization.Get("xuiBugReportHeader", false, null), Localization.Get("xuiBugReportSubmitted", false, null), "", null, false, XUiC_BugReportWindow.GameRunning, false);
	}

	// Token: 0x06006D9A RID: 28058 RVA: 0x002AD889 File Offset: 0x002ABA89
	[XuiBindEvent("OnPress", "btnCancel")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnCancelOnPressed(XUiController _sender, int _mouseButton)
	{
		this.xui.playerUI.windowManager.Close(base.WindowGroup, false);
	}

	// Token: 0x06006D9D RID: 28061 RVA: 0x002AD8B3 File Offset: 0x002ABAB3
	[CompilerGenerated]
	[PublicizedFrom(EAccessModifier.Private)]
	public void <submitRoutine>g__BugReportCallBack|29_1(BacktraceResult _result)
	{
		Log.Out("Bug Report Send callback: {0}", new object[] { (_result == null) ? "null" : _result.message });
		this.handlePostSubmissionClose();
	}

	// Token: 0x040053BD RID: 21437
	[PublicizedFrom(EAccessModifier.Private)]
	public static float lastSubmissionTime = -1f;

	// Token: 0x040053BE RID: 21438
	[XuiBindComponent("txtDescription", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_TextInput txtDescription;

	// Token: 0x040053BF RID: 21439
	[XuiBindComponent("btnSubmit", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_Button btnSubmit;

	// Token: 0x040053C0 RID: 21440
	[XuiBindComponent("btnCancel", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_Button btnCancel;

	// Token: 0x040053C1 RID: 21441
	[XuiBindComponent("comboAttachScreenshot", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_ComboBoxBool comboAttachScreenshot;

	// Token: 0x040053C2 RID: 21442
	[XuiBindComponent("comboAttachSave", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_ComboBoxBool comboAttachSave;

	// Token: 0x040053C3 RID: 21443
	[XuiBindComponent(true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_BugReportSaveSelect saveSelectWindow;

	// Token: 0x040053C4 RID: 21444
	[PublicizedFrom(EAccessModifier.Private)]
	public SaveInfoProvider.SaveEntryInfo selectedSaveInfo;

	// Token: 0x040053C5 RID: 21445
	[PublicizedFrom(EAccessModifier.Private)]
	public bool uploading;
}
