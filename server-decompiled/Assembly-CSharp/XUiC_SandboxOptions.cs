using System;
using System.Collections.Generic;
using SandboxOptions;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000E55 RID: 3669
[Preserve]
public class XUiC_SandboxOptions : XUiController
{
	// Token: 0x17000CBE RID: 3262
	// (get) Token: 0x06007027 RID: 28711 RVA: 0x002B819A File Offset: 0x002B639A
	[XuiXmlBinding("gamename")]
	public string GameName
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			SandboxOptionManager sandboxOptionManager = this.sandboxManager;
			if (!string.IsNullOrEmpty((sandboxOptionManager != null) ? sandboxOptionManager.GameName : null))
			{
				return this.sandboxManager.GameName;
			}
			return "New World";
		}
	}

	// Token: 0x17000CBF RID: 3263
	// (get) Token: 0x06007028 RID: 28712 RVA: 0x002B81C6 File Offset: 0x002B63C6
	[XuiXmlBinding("worldname")]
	public string WorldName
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			SandboxOptionManager sandboxOptionManager = this.sandboxManager;
			return ((sandboxOptionManager != null) ? sandboxOptionManager.WorldName : null) ?? "";
		}
	}

	// Token: 0x17000CC0 RID: 3264
	// (get) Token: 0x06007029 RID: 28713 RVA: 0x002B81E3 File Offset: 0x002B63E3
	[XuiXmlBinding("is_custom")]
	public bool CurrentIsCustom
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.currentPreset.IsCustomPreset;
		}
	}

	// Token: 0x17000CC1 RID: 3265
	// (get) Token: 0x0600702A RID: 28714 RVA: 0x002B81F0 File Offset: 0x002B63F0
	[XuiXmlBinding("is_userpreset")]
	public bool CurrentIsUserPreset
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.currentPreset.IsUserPreset;
		}
	}

	// Token: 0x17000CC2 RID: 3266
	// (get) Token: 0x0600702B RID: 28715 RVA: 0x002B8200 File Offset: 0x002B6400
	[XuiXmlBinding("has_changes")]
	public bool HasChanges
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			foreach (KeyValuePair<global::SandboxOptions.SandboxOptions, XUiC_SandBoxOptionEntry> keyValuePair in this.sandboxOptionDict)
			{
				global::SandboxOptions.SandboxOptions sandboxOptions;
				XUiC_SandBoxOptionEntry xuiC_SandBoxOptionEntry;
				keyValuePair.Deconstruct(out sandboxOptions, out xuiC_SandBoxOptionEntry);
				if (xuiC_SandBoxOptionEntry.IsChanged)
				{
					return true;
				}
			}
			return false;
		}
	}

	// Token: 0x17000CC3 RID: 3267
	// (get) Token: 0x0600702C RID: 28716 RVA: 0x002B8268 File Offset: 0x002B6468
	[XuiXmlBinding("sandboxcode")]
	public string SandBoxCode
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			if (string.IsNullOrEmpty(this.currentPreset.SandboxCode))
			{
				return "";
			}
			return this.currentPreset.SandboxCode;
		}
	}

	// Token: 0x0600702D RID: 28717 RVA: 0x002B828D File Offset: 0x002B648D
	public override void Init()
	{
		base.Init();
		this.setupOptions();
	}

	// Token: 0x0600702E RID: 28718 RVA: 0x002B829B File Offset: 0x002B649B
	[XuiBindEvent("OnTabChanged", "tabSelector")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void TabSelector_OnTabChanged(int _tabIndex, XUiC_TabSelectorTab _tab)
	{
		this.resetTabHeaders();
	}

	// Token: 0x0600702F RID: 28719 RVA: 0x002B82A3 File Offset: 0x002B64A3
	[XuiBindEvent("OnPress", "btnCopyCode")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnCopyCode_OnPressed(XUiController _sender, int _mouseButton)
	{
		this.updateCode();
		GUIUtility.systemCopyBuffer = this.currentPreset.SandboxCode;
	}

	// Token: 0x06007030 RID: 28720 RVA: 0x002B82BB File Offset: 0x002B64BB
	[XuiBindEvent("OnPress", "btnPasteCode")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnPasteCode_OnPressed(XUiController _sender, int _mouseButton)
	{
		if (!this.sandboxManager.LoadOptionsFromCode(GUIUtility.systemCopyBuffer, SandboxOptionManager.CustomPreset))
		{
			return;
		}
		this.presetSelector.SelectPresetByName("Custom", null, true);
		this.IsDirty = true;
	}

	// Token: 0x06007031 RID: 28721 RVA: 0x002B82EE File Offset: 0x002B64EE
	[XuiBindEvent("OnPress", "btnCopy")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnCopy_OnPressed(XUiController _sender, int _mouseButton)
	{
		this.duplicateCurrentSettingsToCustomPreset();
		this.IsDirty = true;
	}

	// Token: 0x06007032 RID: 28722 RVA: 0x002B82FD File Offset: 0x002B64FD
	[XuiBindEvent("OnPress", "btnCreatePreset")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnCreatePreset_OnPressed(XUiController _sender, int _mouseButton)
	{
		this.sandboxManager.ResetAllToDefault();
		this.sandboxManager.SaveCurrentToPreset(SandboxOptionManager.CustomPreset);
		this.presetSelector.SelectPresetByName("Custom", null, false);
		this.IsDirty = true;
	}

	// Token: 0x06007033 RID: 28723 RVA: 0x002B8334 File Offset: 0x002B6534
	[XuiBindEvent("OnPress", "btnSavePreset")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnSave_OnPressed(XUiController _sender, int _mouseButton)
	{
		if (!this.btnSavePreset.ViewComponent.Enabled)
		{
			return;
		}
		this.applyEntryChanges(true);
		if (this.currentPreset.IsCustomPreset)
		{
			SandboxOptionPreset sandboxOptionPreset = this.sandboxManager.SaveCurrentToNewPreset("tempPreset", "", true);
			XUiC_SandboxSettingsSaveAsPreset.Open(this.xui, sandboxOptionPreset.SandboxCode, "", delegate(string _presetName)
			{
				this.presetSelector.SelectPresetByName(_presetName, null, false);
				this.IsDirty = true;
			});
			return;
		}
		SandboxOptionPreset preset = this.sandboxManager.GetPreset(this.currentPreset.InternalName);
		this.sandboxManager.SaveCurrentToPreset(preset);
		this.sandboxManager.SavePreset(preset, true, true);
		this.updateOptionsToPreset(preset);
		this.currentPreset.SandboxCode = preset.SandboxCode;
		this.applyPresetSettings();
		this.IsDirty = true;
	}

	// Token: 0x06007034 RID: 28724 RVA: 0x002B83F8 File Offset: 0x002B65F8
	[PublicizedFrom(EAccessModifier.Private)]
	public void applyPresetSettings()
	{
		GamePrefs.Set(EnumGamePrefs.SandboxPreset, this.currentPreset.InternalName);
		GamePrefs.Set(EnumGamePrefs.SandboxCode, this.currentPreset.IsCustomPreset ? this.currentPreset.SandboxCode : "");
	}

	// Token: 0x06007035 RID: 28725 RVA: 0x002B8438 File Offset: 0x002B6638
	[XuiBindEvent("OnPress", "btnDelete")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnDelete_OnPressed(XUiController _sender, int _mouseButton)
	{
		XUiC_MessageBoxWindowGroup.ShowCustom(this.xui, Localization.Get("xuiDeleteSandboxPreset", false, null), string.Format(Localization.Get("xuiDeleteSandboxConfirmation", false, null), this.currentPreset.FormattedName), "", delegate(XUiC_MessageBoxWindowGroup _box)
		{
			_box.Buttons[0].DefaultConfirm("btnConfirm", delegate
			{
				this.sandboxManager.DeletePreset(this.currentPreset.InternalName);
				this.presetSelector.SelectPresetByName("", "User", false);
				this.IsDirty = true;
			}, true, 0f, 1.5f, false);
			_box.Buttons[2].DefaultCancel("xuiCancel", delegate
			{
			}, true, 0f, 0f, false);
		}, false, false, -1, -1);
	}

	// Token: 0x06007036 RID: 28726 RVA: 0x002B8490 File Offset: 0x002B6690
	[XuiBindEvent("OnPress", "btnDefaults")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnDefaults_OnOnPressed(XUiController _sender, int _mouseButton)
	{
		foreach (KeyValuePair<global::SandboxOptions.SandboxOptions, XUiC_SandBoxOptionEntry> keyValuePair in this.sandboxOptionDict)
		{
			global::SandboxOptions.SandboxOptions sandboxOptions;
			XUiC_SandBoxOptionEntry xuiC_SandBoxOptionEntry;
			keyValuePair.Deconstruct(out sandboxOptions, out xuiC_SandBoxOptionEntry);
			XUiC_SandBoxOptionEntry xuiC_SandBoxOptionEntry2 = xuiC_SandBoxOptionEntry;
			if (!(xuiC_SandBoxOptionEntry2.Option.CategoryName != this.tabSelector.SelectedTab.TabKey))
			{
				xuiC_SandBoxOptionEntry2.ResetToDefault(false);
			}
		}
		this.IsDirty = true;
	}

	// Token: 0x06007037 RID: 28727 RVA: 0x00089A5D File Offset: 0x00087C5D
	[XuiBindEvent("OnPress", "btnBack")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnBack_OnPressed(XUiController _sender, int _mouseButton)
	{
		this.xui.playerUI.windowManager.Close(this.windowGroup, false);
	}

	// Token: 0x06007038 RID: 28728 RVA: 0x002B851C File Offset: 0x002B671C
	[XuiBindEvent("SandboxPresetSelectionChanged", "presetSelector")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void Presets_OnValueChanged(SandboxPresetInfo _oldValue, SandboxPresetInfo _newValue)
	{
		SandboxOptionPreset preset = this.sandboxManager.GetPreset(_newValue.InternalName);
		if (_oldValue.IsCustomPreset && !_newValue.IsCustomPreset)
		{
			this.applyEntryChanges(false);
			this.sandboxManager.SaveCurrentToPreset(SandboxOptionManager.CustomPreset);
		}
		this.updateOptionsToPreset(preset);
		this.currentPreset = _newValue;
		this.updateCode();
		this.applyPresetSettings();
		this.IsDirty = true;
	}

	// Token: 0x06007039 RID: 28729 RVA: 0x002B8584 File Offset: 0x002B6784
	[PublicizedFrom(EAccessModifier.Private)]
	public void SandboxOptionEntry_OnChangeHandler(XUiC_SandBoxOptionEntry _entry, global::SandboxOptions.SandboxOptions _option)
	{
		if (!this.currentPreset.IsUserPreset && !this.currentPreset.IsCustomPreset)
		{
			XUiC_SandBoxOptionEntry.SandboxOptionValue originalValue = _entry.OriginalValue;
			this.duplicateCurrentSettingsToCustomPreset();
			_entry.ForceOriginalValue(originalValue);
		}
		this.setEntriesDirty();
		this.IsDirty = true;
		this.resetTabHeaders();
	}

	// Token: 0x0600703A RID: 28730 RVA: 0x002B85D2 File Offset: 0x002B67D2
	[PublicizedFrom(EAccessModifier.Private)]
	public void duplicateCurrentSettingsToCustomPreset()
	{
		this.applyEntryChanges(true);
		this.sandboxManager.SaveCurrentToPreset(SandboxOptionManager.CustomPreset);
		this.presetSelector.SelectPresetByName("Custom", null, false);
	}

	// Token: 0x0600703B RID: 28731 RVA: 0x002B8600 File Offset: 0x002B6800
	[PublicizedFrom(EAccessModifier.Private)]
	public void updateCode()
	{
		this.applyEntryChanges(true);
		SandboxOptionPreset sandboxOptionPreset = this.sandboxManager.SaveCurrentToNewPreset("temppreset", "temp", false);
		this.currentPreset.SandboxCode = sandboxOptionPreset.SandboxCode;
		if (this.currentPreset.IsCustomPreset)
		{
			this.applyPresetSettings();
		}
	}

	// Token: 0x0600703C RID: 28732 RVA: 0x002B8650 File Offset: 0x002B6850
	[PublicizedFrom(EAccessModifier.Private)]
	public void setupOptions()
	{
		DictionaryList<string, List<BaseSandboxOption>> optionsByCategory = this.sandboxManager.OptionsByCategory;
		for (int i = 0; i < this.tabs.Length; i++)
		{
			XUiC_TabSelectorTab xuiC_TabSelectorTab = this.tabs[i];
			if (i >= optionsByCategory.Count)
			{
				xuiC_TabSelectorTab.TabVisible = false;
			}
			else
			{
				List<BaseSandboxOption> list = optionsByCategory.list[i];
				if (list.Count != 0)
				{
					string categoryName = list[0].CategoryName;
					xuiC_TabSelectorTab.TabKey = categoryName;
					XUiC_SandBoxOptionEntry[] childControllers = xuiC_TabSelectorTab.GetChildControllers<XUiC_SandBoxOptionEntry>("", null);
					this.tabHelpers.Add(categoryName, new XUiC_SandboxOptions.TabChangeHelper(xuiC_TabSelectorTab, childControllers, "sandboxOptionCategory" + categoryName));
					int num = -1;
					XUiV_Grid xuiV_Grid;
					if (xuiC_TabSelectorTab.TryGetChildView<XUiV_Grid>("", out xuiV_Grid) && xuiV_Grid.Arrangement == UIGrid.Arrangement.Horizontal)
					{
						num = xuiV_Grid.Columns;
					}
					int j = 0;
					for (int k = 0; k < list.Count; k++)
					{
						if (j >= childControllers.Length)
						{
							Log.Error(string.Format("[XUi] More sandbox options ({0}) + separators in category '{1}' than XUiC_SandBoxOptionEntries in respective tab ({2})!", list.Count, categoryName, childControllers.Length));
							IL_020E:
							while (j < childControllers.Length)
							{
								childControllers[j].setupOption(null);
								j++;
							}
							goto IL_0216;
						}
						BaseSandboxOption baseSandboxOption = list[k];
						if (baseSandboxOption.NewUISection)
						{
							if (num <= 0)
							{
								childControllers[j++].setupSeparator();
							}
							else
							{
								int num2 = j % num;
								if (num2 > 0)
								{
									int num3 = num - num2;
									for (int l = 0; l < num3; l++)
									{
										childControllers[j++].setupSeparator();
									}
								}
								for (int m = 0; m < num; m++)
								{
									childControllers[j++].setupSeparator();
								}
							}
						}
						XUiC_SandBoxOptionEntry xuiC_SandBoxOptionEntry = childControllers[j++];
						XUiC_SandBoxOptionEntry xuiC_SandBoxOptionEntry2 = xuiC_SandBoxOptionEntry;
						xuiC_SandBoxOptionEntry2.OnValueChanged = (Action<XUiC_SandBoxOptionEntry, global::SandboxOptions.SandboxOptions>)Delegate.Remove(xuiC_SandBoxOptionEntry2.OnValueChanged, new Action<XUiC_SandBoxOptionEntry, global::SandboxOptions.SandboxOptions>(this.SandboxOptionEntry_OnChangeHandler));
						xuiC_SandBoxOptionEntry.setupOption(baseSandboxOption);
						XUiC_SandBoxOptionEntry xuiC_SandBoxOptionEntry3 = xuiC_SandBoxOptionEntry;
						xuiC_SandBoxOptionEntry3.OnValueChanged = (Action<XUiC_SandBoxOptionEntry, global::SandboxOptions.SandboxOptions>)Delegate.Combine(xuiC_SandBoxOptionEntry3.OnValueChanged, new Action<XUiC_SandBoxOptionEntry, global::SandboxOptions.SandboxOptions>(this.SandboxOptionEntry_OnChangeHandler));
						this.sandboxOptionDict.Add(xuiC_SandBoxOptionEntry.Option.Option, xuiC_SandBoxOptionEntry);
					}
					goto IL_020E;
				}
				xuiC_TabSelectorTab.TabVisible = false;
			}
			IL_0216:;
		}
		this.resetTabHeaders();
	}

	// Token: 0x0600703D RID: 28733 RVA: 0x002B888C File Offset: 0x002B6A8C
	[PublicizedFrom(EAccessModifier.Private)]
	public void applyEntryChanges(bool _forceChange)
	{
		foreach (XUiC_SandBoxOptionEntry xuiC_SandBoxOptionEntry in this.sandboxOptionDict.Values)
		{
			xuiC_SandBoxOptionEntry.ApplyChange(_forceChange);
		}
	}

	// Token: 0x0600703E RID: 28734 RVA: 0x002B88E4 File Offset: 0x002B6AE4
	[PublicizedFrom(EAccessModifier.Private)]
	public void setEntriesDirty()
	{
		foreach (XUiC_SandBoxOptionEntry xuiC_SandBoxOptionEntry in this.sandboxOptionDict.Values)
		{
			xuiC_SandBoxOptionEntry.IsDirty = true;
		}
	}

	// Token: 0x0600703F RID: 28735 RVA: 0x002B893C File Offset: 0x002B6B3C
	[PublicizedFrom(EAccessModifier.Private)]
	public void updateOptionsToPreset(SandboxOptionPreset _preset)
	{
		foreach (XUiC_SandBoxOptionEntry xuiC_SandBoxOptionEntry in this.sandboxOptionDict.Values)
		{
			xuiC_SandBoxOptionEntry.OnValueChanged = (Action<XUiC_SandBoxOptionEntry, global::SandboxOptions.SandboxOptions>)Delegate.Remove(xuiC_SandBoxOptionEntry.OnValueChanged, new Action<XUiC_SandBoxOptionEntry, global::SandboxOptions.SandboxOptions>(this.SandboxOptionEntry_OnChangeHandler));
			xuiC_SandBoxOptionEntry.ResetToDefault(true);
			xuiC_SandBoxOptionEntry.OnValueChanged = (Action<XUiC_SandBoxOptionEntry, global::SandboxOptions.SandboxOptions>)Delegate.Combine(xuiC_SandBoxOptionEntry.OnValueChanged, new Action<XUiC_SandBoxOptionEntry, global::SandboxOptions.SandboxOptions>(this.SandboxOptionEntry_OnChangeHandler));
		}
		foreach (global::SandboxOptions.SandboxOptions sandboxOptions in _preset.PresetValues.Keys)
		{
			XUiC_SandBoxOptionEntry xuiC_SandBoxOptionEntry2 = this.sandboxOptionDict[sandboxOptions];
			xuiC_SandBoxOptionEntry2.OnValueChanged = (Action<XUiC_SandBoxOptionEntry, global::SandboxOptions.SandboxOptions>)Delegate.Remove(xuiC_SandBoxOptionEntry2.OnValueChanged, new Action<XUiC_SandBoxOptionEntry, global::SandboxOptions.SandboxOptions>(this.SandboxOptionEntry_OnChangeHandler));
			xuiC_SandBoxOptionEntry2.SetComboBoxIndex(_preset.PresetValues[sandboxOptions]);
			xuiC_SandBoxOptionEntry2.ApplyChange(true);
			xuiC_SandBoxOptionEntry2.OnValueChanged = (Action<XUiC_SandBoxOptionEntry, global::SandboxOptions.SandboxOptions>)Delegate.Combine(xuiC_SandBoxOptionEntry2.OnValueChanged, new Action<XUiC_SandBoxOptionEntry, global::SandboxOptions.SandboxOptions>(this.SandboxOptionEntry_OnChangeHandler));
		}
		this.resetTabHeaders();
		this.IsDirty = true;
	}

	// Token: 0x06007040 RID: 28736 RVA: 0x002B8A8C File Offset: 0x002B6C8C
	[PublicizedFrom(EAccessModifier.Private)]
	public void resetTabHeaders()
	{
		foreach (XUiC_SandboxOptions.TabChangeHelper tabChangeHelper in this.tabHelpers.Values)
		{
			tabChangeHelper.UpdateTab();
		}
	}

	// Token: 0x06007041 RID: 28737 RVA: 0x002B8AE4 File Offset: 0x002B6CE4
	public override void OnOpen()
	{
		this.windowGroup.isEscClosable = false;
		string @string = GamePrefs.GetString(EnumGamePrefs.SandboxPreset);
		base.OnOpen();
		this.presetSelector.SelectPresetByName(@string, null, true);
		this.resetTabHeaders();
		this.tabSelector.SelectedTabIndex = 0;
	}

	// Token: 0x06007042 RID: 28738 RVA: 0x002B8B2E File Offset: 0x002B6D2E
	public override void OnClose()
	{
		base.OnClose();
		Action action = this.onClose;
		if (action != null)
		{
			action();
		}
		this.onClose = null;
	}

	// Token: 0x06007043 RID: 28739 RVA: 0x002B8B50 File Offset: 0x002B6D50
	public override void Update(float _dt)
	{
		base.Update(_dt);
		if (XUiUtils.HotkeysAllowedFor(this.viewComponent, false))
		{
			if (this.xui.playerUI.playerInput.PermanentActions.Cancel.WasReleased)
			{
				this.BtnBack_OnPressed(this, -1);
			}
			if (this.xui.playerUI.playerInput.GUIActions.Apply.WasReleased)
			{
				this.BtnSave_OnPressed(null, 0);
			}
		}
		if (this.IsDirty)
		{
			this.updateCode();
		}
		base.handleDirtyUpdateDefault();
	}

	// Token: 0x06007044 RID: 28740 RVA: 0x002B8BDC File Offset: 0x002B6DDC
	public static void Open(XUi _xui, Action _onClose)
	{
		XUiC_SandboxOptions childByType = _xui.GetChildByType<XUiC_SandboxOptions>();
		childByType.onClose = _onClose;
		_xui.playerUI.windowManager.Open(childByType.windowGroup, false);
	}

	// Token: 0x0400550E RID: 21774
	[XuiBindComponent(true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_TabSelector tabSelector;

	// Token: 0x0400550F RID: 21775
	[XuiBindComponent(true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_TabSelectorTab[] tabs;

	// Token: 0x04005510 RID: 21776
	[XuiBindComponent(true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_SandboxPresetSelector presetSelector;

	// Token: 0x04005511 RID: 21777
	[XuiBindComponent("btnSave", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_Button btnSavePreset;

	// Token: 0x04005512 RID: 21778
	[XuiBindComponent("btnCopyCode", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_Button btnCopyCode;

	// Token: 0x04005513 RID: 21779
	[XuiBindComponent("btnCopy", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_Button btnCopy;

	// Token: 0x04005514 RID: 21780
	[XuiBindComponent("btnCreatePreset", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_Button btnCreatePreset;

	// Token: 0x04005515 RID: 21781
	[XuiBindComponent("btnDelete", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_Button btnDelete;

	// Token: 0x04005516 RID: 21782
	[XuiBindComponent("btnPasteCode", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_Button btnPasteCode;

	// Token: 0x04005517 RID: 21783
	[XuiBindComponent("btnBack", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_Button btnBack;

	// Token: 0x04005518 RID: 21784
	[XuiBindComponent("btnDefaults", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_Button btnDefaults;

	// Token: 0x04005519 RID: 21785
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly Dictionary<global::SandboxOptions.SandboxOptions, XUiC_SandBoxOptionEntry> sandboxOptionDict = new Dictionary<global::SandboxOptions.SandboxOptions, XUiC_SandBoxOptionEntry>();

	// Token: 0x0400551A RID: 21786
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly SandboxOptionManager sandboxManager = SandboxOptionManager.Current;

	// Token: 0x0400551B RID: 21787
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly Dictionary<string, XUiC_SandboxOptions.TabChangeHelper> tabHelpers = new Dictionary<string, XUiC_SandboxOptions.TabChangeHelper>();

	// Token: 0x0400551C RID: 21788
	[PublicizedFrom(EAccessModifier.Private)]
	public SandboxPresetInfo currentPreset;

	// Token: 0x0400551D RID: 21789
	[PublicizedFrom(EAccessModifier.Private)]
	public Action onClose;

	// Token: 0x02000E56 RID: 3670
	[PublicizedFrom(EAccessModifier.Private)]
	public class TabChangeHelper
	{
		// Token: 0x06007049 RID: 28745 RVA: 0x002B8CF9 File Offset: 0x002B6EF9
		public TabChangeHelper(XUiC_TabSelectorTab _tab, XUiC_SandBoxOptionEntry[] _tabOptions, string _localizationKey)
		{
			this.tab = _tab;
			this.tabOptions = _tabOptions;
			this.localizationKey = _localizationKey;
		}

		// Token: 0x0600704A RID: 28746 RVA: 0x002B8D18 File Offset: 0x002B6F18
		[PublicizedFrom(EAccessModifier.Private)]
		public bool hasAnyNonDefault()
		{
			for (int i = 0; i < this.tabOptions.Length; i++)
			{
				if (!this.tabOptions[i].IsDefaultValue())
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600704B RID: 28747 RVA: 0x002B8D4C File Offset: 0x002B6F4C
		[PublicizedFrom(EAccessModifier.Private)]
		public bool hasAnyUnsavedChange()
		{
			for (int i = 0; i < this.tabOptions.Length; i++)
			{
				if (this.tabOptions[i].IsChanged)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600704C RID: 28748 RVA: 0x002B8D80 File Offset: 0x002B6F80
		public void UpdateTab()
		{
			this.tab.TabHighlight = this.hasAnyNonDefault();
			this.tab.TabHeaderText = Localization.Get(this.localizationKey, false, null) + (this.hasAnyUnsavedChange() ? "[FF]" : "[00]") + "*[FF]";
		}

		// Token: 0x0400551E RID: 21790
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly XUiC_TabSelectorTab tab;

		// Token: 0x0400551F RID: 21791
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly XUiC_SandBoxOptionEntry[] tabOptions;

		// Token: 0x04005520 RID: 21792
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly string localizationKey;
	}
}
