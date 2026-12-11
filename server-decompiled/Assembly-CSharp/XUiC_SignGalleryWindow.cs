using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Platform;
using UnityEngine.Scripting;

// Token: 0x02001053 RID: 4179
[Preserve]
public class XUiC_SignGalleryWindow : XUiController
{
	// Token: 0x17000F80 RID: 3968
	// (get) Token: 0x060083D5 RID: 33749 RVA: 0x00325F78 File Offset: 0x00324178
	// (set) Token: 0x060083D6 RID: 33750 RVA: 0x00325F80 File Offset: 0x00324180
	public bool openedInEditMode
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000F81 RID: 3969
	// (get) Token: 0x060083D7 RID: 33751 RVA: 0x00325F89 File Offset: 0x00324189
	// (set) Token: 0x060083D8 RID: 33752 RVA: 0x00325F91 File Offset: 0x00324191
	public SignCanvas targetCanvas
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000F82 RID: 3970
	// (get) Token: 0x060083D9 RID: 33753 RVA: 0x00325F9A File Offset: 0x0032419A
	// (set) Token: 0x060083DA RID: 33754 RVA: 0x00325FA2 File Offset: 0x003241A2
	public TEFeatureCanvas targetEntity
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000F83 RID: 3971
	// (get) Token: 0x060083DB RID: 33755 RVA: 0x00325FAB File Offset: 0x003241AB
	// (set) Token: 0x060083DC RID: 33756 RVA: 0x00325FB3 File Offset: 0x003241B3
	public int Page
	{
		get
		{
			return this.page;
		}
		set
		{
			if (this.page != value)
			{
				this.page = value;
				this.signGrid.Page = this.page;
				XUiC_Paging xuiC_Paging = this.pager;
				if (xuiC_Paging == null)
				{
					return;
				}
				xuiC_Paging.SetPage(this.page);
			}
		}
	}

	// Token: 0x060083DD RID: 33757 RVA: 0x00325FEC File Offset: 0x003241EC
	public override void Init()
	{
		base.Init();
		XUiC_SignGalleryWindow.ID = base.WindowGroup.Id;
		this.resultCount = (XUiV_Label)base.GetChildById("resultCount").ViewComponent;
		this.pager = base.GetChildByType<XUiC_Paging>();
		if (this.pager != null)
		{
			this.pager.OnPageChanged += delegate
			{
				this.Page = this.pager.CurrentPageNumber;
			};
		}
		for (int i = 0; i < this.children.Count; i++)
		{
			this.children[i].OnScroll += this.HandleOnScroll;
		}
		base.OnScroll += this.HandleOnScroll;
		this.signGrid = base.Parent.GetChildByType<XUiC_SignStackGrid>();
		XUiC_SignStack[] childrenByType = this.signGrid.GetChildrenByType<XUiC_SignStack>(null);
		for (int j = 0; j < childrenByType.Length; j++)
		{
			childrenByType[j].OnScroll += this.HandleOnScroll;
			XUiC_SignStack xuiC_SignStack = childrenByType[j];
			xuiC_SignStack.OnBecameSelected = (Action<XUiC_SignStack>)Delegate.Combine(xuiC_SignStack.OnBecameSelected, new Action<XUiC_SignStack>(this.HandleOnSelect));
		}
		this.length = childrenByType.Length;
		this.txtInput = (XUiC_TextInput)this.windowGroup.Controller.GetChildById("searchInput");
		if (this.txtInput != null)
		{
			this.txtInput.OnChangeHandler += this.HandleOnChangedHandler;
			this.txtInput.Text = "";
		}
		this.btnNew = (XUiC_SimpleButton)base.GetChildById("btnNew");
		this.btnNew.OnPressed += this.BtnNew_OnPressed;
		this.infoWindow = this.windowGroup.Controller.GetChildByType<XUiC_SignInfoWindow>();
		this.instanceWindow = this.windowGroup.Controller.GetChildByType<XUiC_SignInstanceWindow>();
		this.confirmationPrompt = base.GetChildById("confirmation_prompt_controller") as XUiC_ConfirmationPrompt;
		XUiC_SignInfoWindow xuiC_SignInfoWindow = this.infoWindow;
		xuiC_SignInfoWindow.OnSignAddOrRemove = (Action)Delegate.Combine(xuiC_SignInfoWindow.OnSignAddOrRemove, new Action(this.MarkPrefabNeedsSaving));
		XUiC_SignInstanceWindow xuiC_SignInstanceWindow = this.instanceWindow;
		xuiC_SignInstanceWindow.OnSettingsChanged = (Action)Delegate.Combine(xuiC_SignInstanceWindow.OnSettingsChanged, new Action(this.HandleInstanceSettingsChanged));
		this.lblTotal = Localization.Get("lblTotalItems", false, null);
		XUiController childById = base.GetChildById("filterDefault");
		this.filterDefaultButton = childById.ViewComponent as XUiV_Button;
		childById.OnPress += this.BtnFilterDefault_OnPressed;
		XUiController childById2 = base.GetChildById("filterOwn");
		this.filterOwnButton = childById2.ViewComponent as XUiV_Button;
		childById2.OnPress += this.BtnFilterOwn_OnPressed;
		XUiController childById3 = base.GetChildById("filterAllies");
		this.filterAlliesButton = childById3.ViewComponent as XUiV_Button;
		childById3.OnPress += this.BtnFilterAllies_OnPressed;
		XUiController childById4 = base.GetChildById("filterPrefab");
		this.filterPrefabButton = childById4.ViewComponent as XUiV_Button;
		childById4.OnPress += this.BtnFilterPrefab_OnPressed;
		XUiController childById5 = base.GetChildById("filterAllPrefabs");
		this.filterAllPrefabsButton = childById5.ViewComponent as XUiV_Button;
		childById5.OnPress += this.BtnFilterAllPrefabs_OnPressed;
	}

	// Token: 0x060083DE RID: 33758 RVA: 0x00326321 File Offset: 0x00324521
	[PublicizedFrom(EAccessModifier.Private)]
	public void HandleInstanceSettingsChanged()
	{
		this.MarkPrefabNeedsSaving();
		TEFeatureCanvas targetEntity = this.targetEntity;
		if (targetEntity == null)
		{
			return;
		}
		targetEntity.SetModified();
	}

	// Token: 0x060083DF RID: 33759 RVA: 0x00326339 File Offset: 0x00324539
	public static string GetCurrentSaveTargetLibraryName(bool openedInEditMode)
	{
		if (openedInEditMode)
		{
			return PrefabEditModeManager.Instance.LoadedPrefab.FileNameNoExtension;
		}
		return PlatformManager.InternalLocalUserIdentifier.CombinedString;
	}

	// Token: 0x060083E0 RID: 33760 RVA: 0x00326358 File Offset: 0x00324558
	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnNew_OnPressed(XUiController _sender, int _mouseButton)
	{
		if (this.overwriteWarningPending)
		{
			this.confirmationPrompt.ShowPrompt(Localization.Get("lblSignOverwriteTitle", false, null), Localization.Get("lblSignOverwriteMessage", false, null), Localization.Get("xuiCancel", false, null), Localization.Get("xuiConfirm", false, null), new Action<XUiC_ConfirmationPrompt.Result>(this.OnNewSignOverwritePromptResult));
			return;
		}
		this.CreateNewSign();
	}

	// Token: 0x060083E1 RID: 33761 RVA: 0x003263BB File Offset: 0x003245BB
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnNewSignOverwritePromptResult(XUiC_ConfirmationPrompt.Result result)
	{
		if (result == XUiC_ConfirmationPrompt.Result.Confirmed)
		{
			this.overwriteWarningPending = false;
			this.CreateNewSign();
		}
	}

	// Token: 0x060083E2 RID: 33762 RVA: 0x003263D0 File Offset: 0x003245D0
	[PublicizedFrom(EAccessModifier.Private)]
	public void CreateNewSign()
	{
		string currentSaveTargetLibraryName = XUiC_SignGalleryWindow.GetCurrentSaveTargetLibraryName(this.openedInEditMode);
		SignData newSignData = SignData.GetNewSignData(Localization.Get("lblSignNewSign", false, null));
		GlobalSignId globalSignId = SignDataManager.Instance.AddSignToLibrary(currentSaveTargetLibraryName, newSignData);
		this.RefreshAndSelect(globalSignId);
		this.MarkPrefabNeedsSaving();
		this.LaunchEditor();
	}

	// Token: 0x060083E3 RID: 33763 RVA: 0x0032641C File Offset: 0x0032461C
	public void LaunchEditor()
	{
		if (this.targetEntity != null)
		{
			this.releaseLockOnClose = false;
			XUiC_SignEditorWindow.Open(this.xui.playerUI, this.targetEntity);
			return;
		}
		SignData signData;
		if (SignDataManager.Instance.TryGetSignData(this.currentSignId, out signData))
		{
			this.releaseLockOnClose = false;
			XUiC_SignEditorWindow.Open(this.xui.playerUI, signData, this.currentSignId);
			return;
		}
		Log.Error("Failed to launch Sign Editor; block entity reference is null and the debug fallback path failed to retrieve valid sign data.");
	}

	// Token: 0x060083E4 RID: 33764 RVA: 0x0032648C File Offset: 0x0032468C
	[PublicizedFrom(EAccessModifier.Private)]
	public void HandleOnSelect(XUiC_SignStack _sender)
	{
		if (this.currentSignId != _sender.SignId)
		{
			if (this.overwriteWarningPending)
			{
				this.pendingSelectSignId = _sender.SignId;
				this.confirmationPrompt.ShowPrompt(Localization.Get("lblSignOverwriteTitle", false, null), Localization.Get("lblSignOverwriteMessage", false, null), Localization.Get("xuiCancel", false, null), Localization.Get("xuiConfirm", false, null), new Action<XUiC_ConfirmationPrompt.Result>(this.OnOverwritePromptResult));
				return;
			}
			this.ApplySelection(_sender.SignId);
		}
		this.infoWindow.SetSignInfo(_sender.SignId);
	}

	// Token: 0x060083E5 RID: 33765 RVA: 0x00326528 File Offset: 0x00324728
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnOverwritePromptResult(XUiC_ConfirmationPrompt.Result result)
	{
		GlobalSignId globalSignId = this.pendingSelectSignId;
		this.pendingSelectSignId = GlobalSignId.InvalidId;
		if (result != XUiC_ConfirmationPrompt.Result.Cancelled)
		{
			if (result == XUiC_ConfirmationPrompt.Result.Confirmed)
			{
				this.overwriteWarningPending = false;
				this.ApplySelection(globalSignId);
				this.infoWindow.SetSignInfo(globalSignId);
				return;
			}
		}
		else
		{
			this.UpdateGrid(true);
		}
	}

	// Token: 0x060083E6 RID: 33766 RVA: 0x00326570 File Offset: 0x00324770
	[PublicizedFrom(EAccessModifier.Private)]
	public void ApplySelection(GlobalSignId signId)
	{
		this.currentSignId = signId;
		if (this.targetCanvas != null)
		{
			this.targetCanvas.SignId = this.currentSignId;
			this.HandleInstanceSettingsChanged();
		}
		this.instanceWindow.RefreshPreviewRenderers();
	}

	// Token: 0x060083E7 RID: 33767 RVA: 0x003265AC File Offset: 0x003247AC
	[PublicizedFrom(EAccessModifier.Private)]
	public bool ShouldWarnBeforeOverwrite()
	{
		return !(this.targetCanvas == null) && this.currentSignId.IsValid && SignDataManager.IsPlayerLibraryId(this.currentSignId.libraryId) && !(this.currentSignId.libraryId == PlatformManager.InternalLocalUserIdentifier.CombinedString) && (!SignDataManager.IsLocalPlayerAlliedWith(this.currentSignId.libraryId) || SignDataManager.Instance.GetEffectiveSharing(this.currentSignId) == SignData.SignSharing.Private);
	}

	// Token: 0x060083E8 RID: 33768 RVA: 0x0032662D File Offset: 0x0032482D
	[PublicizedFrom(EAccessModifier.Private)]
	public void HandleOnChangedHandler(XUiController _sender, string _text, bool _changeFromCode)
	{
		this.Page = 0;
		this.RefreshItems(this.txtInput.Text);
		this.UpdateGrid(false);
	}

	// Token: 0x060083E9 RID: 33769 RVA: 0x0032664E File Offset: 0x0032484E
	[PublicizedFrom(EAccessModifier.Private)]
	public void HandleOnScroll(XUiController _sender, float _delta)
	{
		if (_delta > 0f)
		{
			XUiC_Paging xuiC_Paging = this.pager;
			if (xuiC_Paging == null)
			{
				return;
			}
			xuiC_Paging.PageDown();
			return;
		}
		else
		{
			XUiC_Paging xuiC_Paging2 = this.pager;
			if (xuiC_Paging2 == null)
			{
				return;
			}
			xuiC_Paging2.PageUp();
			return;
		}
	}

	// Token: 0x060083EA RID: 33770 RVA: 0x0032667C File Offset: 0x0032487C
	[PublicizedFrom(EAccessModifier.Private)]
	public void RefreshItems(string _filter)
	{
		this.currentItems.Clear();
		this.length = this.signGrid.Length;
		this.Page = 0;
		if (this.includeDefaultLibrary)
		{
			SignDataManager.Instance.AddFilteredSignIdsToList("[D]", _filter, this.currentItems);
		}
		if (PrefabEditModeManager.Instance.IsActive())
		{
			if (this.includePrefabLibrary)
			{
				string fileNameNoExtension = PrefabEditModeManager.Instance.LoadedPrefab.FileNameNoExtension;
				if (fileNameNoExtension != null && SignDataManager.Instance.HasSignLibrary(fileNameNoExtension))
				{
					SignDataManager.Instance.AddFilteredSignIdsToList(fileNameNoExtension, _filter, this.currentItems);
				}
			}
		}
		else
		{
			HashSet<string> hashSet = new HashSet<string>();
			string combinedString = PlatformManager.InternalLocalUserIdentifier.CombinedString;
			if (this.includeOwnLibrary && combinedString != null && SignDataManager.Instance.HasSignLibrary(combinedString))
			{
				SignDataManager.Instance.AddFilteredSignIdsToList(combinedString, _filter, this.currentItems);
				hashSet.Add(combinedString);
			}
			if (this.includeAlliesLibrary)
			{
				foreach (PlatformUserIdentifierAbs platformUserIdentifierAbs in GameManager.Instance.persistentPlayers.Allies.EnumerateAllies(GameManager.Instance.persistentLocalPlayer.PrimaryId))
				{
					string combinedString2 = platformUserIdentifierAbs.CombinedString;
					if (!hashSet.Contains(combinedString2) && SignDataManager.Instance.HasSignLibrary(combinedString2))
					{
						SignDataManager.Instance.AddFilteredSignIdsToList(combinedString2, _filter, this.currentItems);
						hashSet.Add(combinedString2);
					}
				}
			}
			EntityPlayerLocal primaryPlayer = GameManager.Instance.World.GetPrimaryPlayer();
			string text;
			if (primaryPlayer == null)
			{
				text = null;
			}
			else
			{
				PrefabInstance prefab = primaryPlayer.prefab;
				text = ((prefab != null) ? prefab.location.FileNameNoExtension : null);
			}
			string text2 = text;
			if (this.includePrefabLibrary && text2 != null && SignDataManager.Instance.HasSignLibrary(text2))
			{
				SignDataManager.Instance.AddFilteredSignIdsToList(text2, _filter, this.currentItems);
				hashSet.Add(text2);
			}
			if (this.includeAllPrefabsLibrary)
			{
				World world = GameManager.Instance.World;
				DynamicPrefabDecorator dynamicPrefabDecorator = ((world != null) ? world.ChunkCache.ChunkProvider.GetDynamicPrefabDecorator() : null);
				if (dynamicPrefabDecorator != null)
				{
					List<PrefabInstance> list = new List<PrefabInstance>();
					dynamicPrefabDecorator.GetWorldPrefabs(list);
					foreach (PrefabInstance prefabInstance in list)
					{
						string fileNameNoExtension2 = prefabInstance.location.FileNameNoExtension;
						if (!hashSet.Contains(fileNameNoExtension2) && SignDataManager.Instance.HasSignLibrary(fileNameNoExtension2))
						{
							SignDataManager.Instance.AddFilteredSignIdsToList(fileNameNoExtension2, _filter, this.currentItems);
							hashSet.Add(fileNameNoExtension2);
						}
					}
				}
			}
		}
		this.signNamesById.Clear();
		foreach (GlobalSignId globalSignId in this.currentItems)
		{
			this.signNamesById[globalSignId] = XUiC_SignGalleryWindow.<RefreshItems>g__GetNiceName|57_1(globalSignId);
		}
		this.currentItems.Sort(delegate(GlobalSignId a, GlobalSignId b)
		{
			int num = a.libraryId.CompareTo(b.libraryId);
			if (num != 0)
			{
				return num;
			}
			return string.Compare(this.signNamesById[a], this.signNamesById[b]);
		});
		XUiC_Paging xuiC_Paging = this.pager;
		if (xuiC_Paging != null)
		{
			xuiC_Paging.SetLastPageByElementsAndPageLength(this.currentItems.Count, this.length);
		}
		this.resultCount.Text = string.Format(this.lblTotal, this.currentItems.Count.ToString());
	}

	// Token: 0x060083EB RID: 33771 RVA: 0x003269D8 File Offset: 0x00324BD8
	public override void OnOpen()
	{
		base.OnOpen();
		this.releaseLockOnClose = this.targetEntity != null;
		this.openedInEditMode = PrefabEditModeManager.Instance.IsActive();
		this.RefreshItems(this.txtInput.Text);
		this.IsDirty = true;
		if (this.targetCanvas != null)
		{
			this.currentSignId = this.targetCanvas.SignId;
		}
		else
		{
			this.currentSignId = GlobalSignId.InvalidId;
		}
		this.overwriteWarningPending = this.ShouldWarnBeforeOverwrite();
		this.pendingSelectSignId = GlobalSignId.InvalidId;
		this.AutoPage();
		this.UpdateGrid(true);
		this.instanceWindow.InitialiseTo(this.targetEntity);
		this.RefreshFilterButtons();
		this.windowGroup.Controller.GetChildByType<XUiC_WindowNonPagingHeader>().SetHeader(Localization.Get("xuiSigns", false, null).ToUpper());
	}

	// Token: 0x060083EC RID: 33772 RVA: 0x00326AB0 File Offset: 0x00324CB0
	[PublicizedFrom(EAccessModifier.Private)]
	public void AutoPage()
	{
		int num = this.currentItems.IndexOf(this.currentSignId);
		if (num >= 0)
		{
			this.Page = num / this.signGrid.Length;
		}
	}

	// Token: 0x060083ED RID: 33773 RVA: 0x00326AE8 File Offset: 0x00324CE8
	public override void OnClose()
	{
		base.OnClose();
		this.openedInEditMode = false;
		if (this.xui.ToolTipWindow != null)
		{
			this.xui.ToolTipWindow.ToolTip = "";
		}
		if (this.xui.playerUI.windowManager.IsWindowOpen("windowpaging"))
		{
			this.xui.playerUI.windowManager.Close("windowpaging");
		}
		if (this.releaseLockOnClose)
		{
			this.targetEntity.ReleaseLock();
		}
		this.targetCanvas = null;
		this.targetEntity = null;
	}

	// Token: 0x060083EE RID: 33774 RVA: 0x00326B7B File Offset: 0x00324D7B
	[PublicizedFrom(EAccessModifier.Private)]
	public void MarkPrefabNeedsSaving()
	{
		if (this.openedInEditMode)
		{
			PrefabEditModeManager.Instance.NeedsSaving = true;
		}
	}

	// Token: 0x060083EF RID: 33775 RVA: 0x00326B90 File Offset: 0x00324D90
	public override void Update(float _dt)
	{
		base.Update(_dt);
		if (this.viewComponent.IsVisible && this.IsDirty)
		{
			if (this.updateFilters)
			{
				this.RefreshFilterButtons();
				this.Page = 0;
				this.RefreshItems(this.txtInput.Text);
				this.UpdateGrid(false);
				this.updateFilters = false;
			}
			base.RefreshBindings();
			this.signGrid.IsDirty = true;
			this.IsDirty = false;
		}
	}

	// Token: 0x060083F0 RID: 33776 RVA: 0x00326C06 File Offset: 0x00324E06
	public static void Open(LocalPlayerUI _playerUi, TEFeatureCanvas _feature)
	{
		XUiC_SignGalleryWindow childByType = _playerUi.xui.FindWindowGroupByName(XUiC_SignGalleryWindow.ID).GetChildByType<XUiC_SignGalleryWindow>();
		childByType.targetCanvas = ((_feature != null) ? _feature.Canvas : null);
		childByType.targetEntity = _feature;
		_playerUi.windowManager.Open(XUiC_SignGalleryWindow.ID, true);
	}

	// Token: 0x060083F1 RID: 33777 RVA: 0x00326C48 File Offset: 0x00324E48
	public void RefreshAndSelect(GlobalSignId newSignId)
	{
		this.RefreshItems(this.txtInput.Text);
		this.IsDirty = true;
		this.currentSignId = newSignId;
		if (this.targetCanvas != null)
		{
			this.targetCanvas.SignId = this.currentSignId;
			this.HandleInstanceSettingsChanged();
		}
		this.AutoPage();
		this.UpdateGrid(true);
	}

	// Token: 0x060083F2 RID: 33778 RVA: 0x00326CA6 File Offset: 0x00324EA6
	[PublicizedFrom(EAccessModifier.Private)]
	public void UpdateGrid(bool forceRefreshInfoPanel)
	{
		this.signGrid.SetSignIds(this.currentItems, this.currentSignId);
		if (forceRefreshInfoPanel && !this.currentItems.Contains(this.currentSignId))
		{
			this.infoWindow.SetSignInfo(this.currentSignId);
		}
	}

	// Token: 0x060083F3 RID: 33779 RVA: 0x00326CE8 File Offset: 0x00324EE8
	[PublicizedFrom(EAccessModifier.Private)]
	public void RefreshFilterButtons()
	{
		this.filterDefaultButton.Selected = this.includeDefaultLibrary;
		this.filterOwnButton.Selected = this.includeOwnLibrary && !this.openedInEditMode;
		this.filterOwnButton.IsVisible = !this.openedInEditMode;
		this.filterAlliesButton.Selected = this.includeAlliesLibrary && !this.openedInEditMode;
		this.filterAlliesButton.IsVisible = !this.openedInEditMode;
		this.filterPrefabButton.Selected = this.includePrefabLibrary;
		this.filterAllPrefabsButton.Selected = this.includeAllPrefabsLibrary && !this.openedInEditMode;
		this.filterAllPrefabsButton.IsVisible = !this.openedInEditMode;
	}

	// Token: 0x060083F4 RID: 33780 RVA: 0x00326DB0 File Offset: 0x00324FB0
	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnFilterDefault_OnPressed(XUiController _sender, int _mouseButton)
	{
		this.includeDefaultLibrary = !this.includeDefaultLibrary;
		this.updateFilters = true;
		this.IsDirty = true;
	}

	// Token: 0x060083F5 RID: 33781 RVA: 0x00326DCF File Offset: 0x00324FCF
	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnFilterPrefab_OnPressed(XUiController _sender, int _mouseButton)
	{
		this.includePrefabLibrary = !this.includePrefabLibrary;
		this.updateFilters = true;
		this.IsDirty = true;
	}

	// Token: 0x060083F6 RID: 33782 RVA: 0x00326DEE File Offset: 0x00324FEE
	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnFilterOwn_OnPressed(XUiController _sender, int _mouseButton)
	{
		this.includeOwnLibrary = !this.includeOwnLibrary;
		this.updateFilters = true;
		this.IsDirty = true;
	}

	// Token: 0x060083F7 RID: 33783 RVA: 0x00326E0D File Offset: 0x0032500D
	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnFilterAllies_OnPressed(XUiController _sender, int _mouseButton)
	{
		this.includeAlliesLibrary = !this.includeAlliesLibrary;
		this.updateFilters = true;
		this.IsDirty = true;
	}

	// Token: 0x060083F8 RID: 33784 RVA: 0x00326E2C File Offset: 0x0032502C
	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnFilterAllPrefabs_OnPressed(XUiController _sender, int _mouseButton)
	{
		this.includeAllPrefabsLibrary = !this.includeAllPrefabsLibrary;
		this.updateFilters = true;
		this.IsDirty = true;
	}

	// Token: 0x060083FD RID: 33789 RVA: 0x00326F18 File Offset: 0x00325118
	[CompilerGenerated]
	[PublicizedFrom(EAccessModifier.Internal)]
	public static string <RefreshItems>g__GetNiceName|57_1(GlobalSignId signId)
	{
		SignData signData;
		if (SignDataManager.Instance.TryGetSignData(signId, out signData))
		{
			return signData.name;
		}
		Log.Error("Failed to retrieve sign data for global id: '" + signId.ToString() + "'.");
		return string.Empty;
	}

	// Token: 0x040061E9 RID: 25065
	public static string ID = "";

	// Token: 0x040061EA RID: 25066
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiV_Label resultCount;

	// Token: 0x040061EB RID: 25067
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_SignStackGrid signGrid;

	// Token: 0x040061EC RID: 25068
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_Paging pager;

	// Token: 0x040061ED RID: 25069
	[PublicizedFrom(EAccessModifier.Private)]
	public int page;

	// Token: 0x040061EE RID: 25070
	[PublicizedFrom(EAccessModifier.Private)]
	public int length;

	// Token: 0x040061EF RID: 25071
	[PublicizedFrom(EAccessModifier.Private)]
	public bool updateFilters;

	// Token: 0x040061F0 RID: 25072
	[PublicizedFrom(EAccessModifier.Private)]
	public bool includeDefaultLibrary = true;

	// Token: 0x040061F1 RID: 25073
	[PublicizedFrom(EAccessModifier.Private)]
	public bool includeOwnLibrary = true;

	// Token: 0x040061F2 RID: 25074
	[PublicizedFrom(EAccessModifier.Private)]
	public bool includeAlliesLibrary = true;

	// Token: 0x040061F3 RID: 25075
	[PublicizedFrom(EAccessModifier.Private)]
	public bool includePrefabLibrary = true;

	// Token: 0x040061F4 RID: 25076
	[PublicizedFrom(EAccessModifier.Private)]
	public bool includeAllPrefabsLibrary = true;

	// Token: 0x040061F5 RID: 25077
	[PublicizedFrom(EAccessModifier.Private)]
	public bool releaseLockOnClose = true;

	// Token: 0x040061F7 RID: 25079
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_TextInput txtInput;

	// Token: 0x040061F8 RID: 25080
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_SimpleButton btnNew;

	// Token: 0x040061F9 RID: 25081
	[PublicizedFrom(EAccessModifier.Private)]
	public string lblTotal;

	// Token: 0x040061FC RID: 25084
	[PublicizedFrom(EAccessModifier.Private)]
	public GlobalSignId currentSignId = GlobalSignId.InvalidId;

	// Token: 0x040061FD RID: 25085
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_SignInfoWindow infoWindow;

	// Token: 0x040061FE RID: 25086
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_SignInstanceWindow instanceWindow;

	// Token: 0x040061FF RID: 25087
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_ConfirmationPrompt confirmationPrompt;

	// Token: 0x04006200 RID: 25088
	[PublicizedFrom(EAccessModifier.Private)]
	public bool overwriteWarningPending;

	// Token: 0x04006201 RID: 25089
	[PublicizedFrom(EAccessModifier.Private)]
	public GlobalSignId pendingSelectSignId = GlobalSignId.InvalidId;

	// Token: 0x04006202 RID: 25090
	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiV_Button filterDefaultButton;

	// Token: 0x04006203 RID: 25091
	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiV_Button filterOwnButton;

	// Token: 0x04006204 RID: 25092
	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiV_Button filterAlliesButton;

	// Token: 0x04006205 RID: 25093
	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiV_Button filterPrefabButton;

	// Token: 0x04006206 RID: 25094
	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiV_Button filterAllPrefabsButton;

	// Token: 0x04006207 RID: 25095
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly List<GlobalSignId> currentItems = new List<GlobalSignId>();

	// Token: 0x04006208 RID: 25096
	[PublicizedFrom(EAccessModifier.Private)]
	public Dictionary<GlobalSignId, string> signNamesById = new Dictionary<GlobalSignId, string>();
}
