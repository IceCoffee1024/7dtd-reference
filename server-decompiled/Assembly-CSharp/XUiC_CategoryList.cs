using System;
using System.Collections.Generic;
using Challenges;
using Twitch;
using UnityEngine.Scripting;

// Token: 0x02000EF1 RID: 3825
[Preserve]
public class XUiC_CategoryList : XUiController
{
	// Token: 0x140000CD RID: 205
	// (add) Token: 0x0600773E RID: 30526 RVA: 0x002D0228 File Offset: 0x002CE428
	// (remove) Token: 0x0600773F RID: 30527 RVA: 0x002D0260 File Offset: 0x002CE460
	public event XUiEvent_CategoryChangedEventHandler CategoryChanged;

	// Token: 0x140000CE RID: 206
	// (add) Token: 0x06007740 RID: 30528 RVA: 0x002D0298 File Offset: 0x002CE498
	// (remove) Token: 0x06007741 RID: 30529 RVA: 0x002D02D0 File Offset: 0x002CE4D0
	public event XUiEvent_CategoryChangedEventHandler CategoryClickChanged;

	// Token: 0x17000E24 RID: 3620
	// (get) Token: 0x06007742 RID: 30530 RVA: 0x002D0305 File Offset: 0x002CE505
	// (set) Token: 0x06007743 RID: 30531 RVA: 0x002D0310 File Offset: 0x002CE510
	public XUiC_CategoryEntry CurrentCategory
	{
		get
		{
			return this.currentCategory;
		}
		set
		{
			if (this.currentCategory != null)
			{
				this.currentCategory.Selected = false;
			}
			this.currentCategory = value;
			if (this.currentCategory != null)
			{
				this.currentCategory.Selected = true;
				this.currentIndex = this.CategoryButtons.IndexOf(this.currentCategory);
			}
			this.IsDirty = true;
		}
	}

	// Token: 0x17000E25 RID: 3621
	// (get) Token: 0x06007744 RID: 30532 RVA: 0x002D036A File Offset: 0x002CE56A
	public int MaxCategories
	{
		get
		{
			return this.CategoryButtons.Count;
		}
	}

	// Token: 0x06007745 RID: 30533 RVA: 0x002D0378 File Offset: 0x002CE578
	public override void Init()
	{
		base.Init();
		base.GetChildrenByType<XUiC_CategoryEntry>(this.CategoryButtons);
		for (int i = 0; i < this.CategoryButtons.Count; i++)
		{
			this.CategoryButtons[i].CategoryList = this;
		}
	}

	// Token: 0x06007746 RID: 30534 RVA: 0x002D03C0 File Offset: 0x002CE5C0
	public override void Update(float _dt)
	{
		base.Update(_dt);
		if (this.IsDirty)
		{
			base.RefreshBindings();
			this.IsDirty = false;
		}
		if (!this.AllowKeyPaging || !this.xui.playerUI.windowManager.IsKeyShortcutsAllowed())
		{
			return;
		}
		PlayerActionsGUI guiactions = this.xui.playerUI.playerInput.GUIActions;
		if (guiactions.PageUp.WasReleased)
		{
			this.IncrementCategory(1);
			return;
		}
		if (guiactions.PageDown.WasReleased)
		{
			this.IncrementCategory(-1);
		}
	}

	// Token: 0x06007747 RID: 30535 RVA: 0x002D0448 File Offset: 0x002CE648
	[PublicizedFrom(EAccessModifier.Internal)]
	public void HandleCategoryChanged()
	{
		XUiEvent_CategoryChangedEventHandler categoryChanged = this.CategoryChanged;
		if (categoryChanged != null)
		{
			categoryChanged(this.CurrentCategory);
		}
		XUiEvent_CategoryChangedEventHandler categoryClickChanged = this.CategoryClickChanged;
		if (categoryClickChanged == null)
		{
			return;
		}
		categoryClickChanged(this.CurrentCategory);
	}

	// Token: 0x06007748 RID: 30536 RVA: 0x002D0478 File Offset: 0x002CE678
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_CategoryEntry GetCategoryByName(string _category, out int _index)
	{
		_index = 0;
		for (int i = 0; i < this.CategoryButtons.Count; i++)
		{
			if (this.CategoryButtons[i].CategoryName == _category)
			{
				_index = i;
				return this.CategoryButtons[i];
			}
		}
		return null;
	}

	// Token: 0x06007749 RID: 30537 RVA: 0x002D04C8 File Offset: 0x002CE6C8
	public XUiC_CategoryEntry GetCategoryByIndex(int _index)
	{
		if (_index >= this.CategoryButtons.Count)
		{
			return null;
		}
		return this.CategoryButtons[_index];
	}

	// Token: 0x0600774A RID: 30538 RVA: 0x002D04E6 File Offset: 0x002CE6E6
	public void SetCategoryToFirst()
	{
		this.CurrentCategory = this.CategoryButtons[0];
		XUiEvent_CategoryChangedEventHandler categoryChanged = this.CategoryChanged;
		if (categoryChanged == null)
		{
			return;
		}
		categoryChanged(this.CurrentCategory);
	}

	// Token: 0x0600774B RID: 30539 RVA: 0x002D0510 File Offset: 0x002CE710
	public void SetCategory(string _category)
	{
		int num;
		XUiC_CategoryEntry categoryByName = this.GetCategoryByName(_category, out num);
		if (categoryByName == null && !this.AllowUnselect)
		{
			return;
		}
		this.CurrentCategory = categoryByName;
		XUiEvent_CategoryChangedEventHandler categoryChanged = this.CategoryChanged;
		if (categoryChanged == null)
		{
			return;
		}
		categoryChanged(this.CurrentCategory);
	}

	// Token: 0x0600774C RID: 30540 RVA: 0x002D0550 File Offset: 0x002CE750
	public bool TrySetCategory(string _category)
	{
		int num;
		XUiC_CategoryEntry categoryByName = this.GetCategoryByName(_category, out num);
		if (categoryByName == null)
		{
			return false;
		}
		this.CurrentCategory = categoryByName;
		XUiEvent_CategoryChangedEventHandler categoryChanged = this.CategoryChanged;
		if (categoryChanged != null)
		{
			categoryChanged(this.CurrentCategory);
		}
		return true;
	}

	// Token: 0x0600774D RID: 30541 RVA: 0x002D058C File Offset: 0x002CE78C
	[PublicizedFrom(EAccessModifier.Private)]
	public void IncrementCategory(int _offset)
	{
		if (_offset == 0)
		{
			return;
		}
		int num = 0;
		int num2 = NGUIMath.RepeatIndex(this.currentIndex + _offset, this.CategoryButtons.Count);
		XUiC_CategoryEntry xuiC_CategoryEntry = this.CategoryButtons[num2];
		while (num < this.CategoryButtons.Count && (xuiC_CategoryEntry == null || xuiC_CategoryEntry.SpriteName == ""))
		{
			num2 = NGUIMath.RepeatIndex((_offset > 0) ? (num2 + 1) : (num2 - 1), this.CategoryButtons.Count);
			xuiC_CategoryEntry = this.CategoryButtons[num2];
			num++;
		}
		if (xuiC_CategoryEntry != null && xuiC_CategoryEntry.SpriteName != "" && xuiC_CategoryEntry.ViewComponent.Enabled)
		{
			this.CurrentCategory = xuiC_CategoryEntry;
			xuiC_CategoryEntry.PlayButtonClickSound();
			this.HandleCategoryChanged();
		}
	}

	// Token: 0x0600774E RID: 30542 RVA: 0x002D0650 File Offset: 0x002CE850
	public void SetCategoryEmpty(int _index)
	{
		XUiC_CategoryEntry xuiC_CategoryEntry = this.CategoryButtons[_index];
		xuiC_CategoryEntry.CategoryDisplayName = (xuiC_CategoryEntry.CategoryName = (xuiC_CategoryEntry.SpriteName = ""));
		xuiC_CategoryEntry.ViewComponent.IsVisible = false;
		xuiC_CategoryEntry.ViewComponent.IsNavigatable = false;
	}

	// Token: 0x0600774F RID: 30543 RVA: 0x002D06A0 File Offset: 0x002CE8A0
	public void SetCategoryEntry(int _index, string _categoryName, string _spriteName, string _displayName = null)
	{
		XUiC_CategoryEntry xuiC_CategoryEntry = this.CategoryButtons[_index];
		xuiC_CategoryEntry.CategoryDisplayName = _displayName ?? _categoryName;
		xuiC_CategoryEntry.CategoryName = _categoryName;
		xuiC_CategoryEntry.SpriteName = _spriteName ?? "";
		xuiC_CategoryEntry.ViewComponent.IsVisible = true;
		xuiC_CategoryEntry.ViewComponent.IsNavigatable = true;
		xuiC_CategoryEntry.ViewComponent.Enabled = true;
		xuiC_CategoryEntry.ViewComponent.DisabledToolTip = null;
	}

	// Token: 0x06007750 RID: 30544 RVA: 0x002D070C File Offset: 0x002CE90C
	public override void OnOpen()
	{
		base.OnOpen();
		if (!this.HideGamepadCallouts)
		{
			this.xui.CalloutWindow.EnableCallouts(XUiC_GamepadCalloutWindow.CalloutType.MenuCategory, 0f);
		}
	}

	// Token: 0x06007751 RID: 30545 RVA: 0x002D0732 File Offset: 0x002CE932
	public override void OnClose()
	{
		base.OnClose();
		if (!this.HideGamepadCallouts)
		{
			this.xui.CalloutWindow.DisableCallouts(XUiC_GamepadCalloutWindow.CalloutType.MenuCategory);
		}
	}

	// Token: 0x06007752 RID: 30546 RVA: 0x002D0754 File Offset: 0x002CE954
	public override bool ParseAttribute(string _name, string _value)
	{
		if (_name == "allow_unselect")
		{
			this.AllowUnselect = StringParsers.ParseBool(_value, 0, -1, true);
			return true;
		}
		if (_name == "allow_key_paging")
		{
			this.AllowKeyPaging = StringParsers.ParseBool(_value, 0, -1, true);
			return true;
		}
		if (!(_name == "hide_gamepad_callouts"))
		{
			return base.ParseAttribute(_name, _value);
		}
		this.HideGamepadCallouts = StringParsers.ParseBool(_value, 0, -1, true);
		return true;
	}

	// Token: 0x06007753 RID: 30547 RVA: 0x002D07C8 File Offset: 0x002CE9C8
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool GetBindingValueInternal(ref string _value, string _bindingName)
	{
		if (_bindingName == "currentcategoryicon")
		{
			XUiC_CategoryEntry xuiC_CategoryEntry = this.CurrentCategory;
			_value = ((xuiC_CategoryEntry != null) ? xuiC_CategoryEntry.SpriteName : null) ?? "";
			return true;
		}
		if (!(_bindingName == "currentcategorydisplayname"))
		{
			return base.GetBindingValueInternal(ref _value, _bindingName);
		}
		XUiC_CategoryEntry xuiC_CategoryEntry2 = this.CurrentCategory;
		_value = ((xuiC_CategoryEntry2 != null) ? xuiC_CategoryEntry2.CategoryDisplayName : null) ?? "";
		return true;
	}

	// Token: 0x06007754 RID: 30548 RVA: 0x002D0838 File Offset: 0x002CEA38
	public bool SetupCategoriesByWorkstation(string _workstation)
	{
		if (this.currentWorkstation != _workstation)
		{
			this.currentWorkstation = _workstation;
			if (_workstation == "skills")
			{
				int num = 0;
				using (Dictionary<string, ProgressionClass>.Enumerator enumerator = Progression.ProgressionClasses.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						KeyValuePair<string, ProgressionClass> keyValuePair = enumerator.Current;
						if (keyValuePair.Value.IsAttribute && (XUiM_Recipes.CraftingProgression || !(keyValuePair.Value.Name == "attcrafting")))
						{
							this.SetCategoryEntry(num, keyValuePair.Value.Name, keyValuePair.Value.Icon, Localization.Get(keyValuePair.Value.Name, false, null));
							num++;
						}
					}
					return true;
				}
			}
			List<CraftingCategoryDisplayEntry> craftingCategoryDisplayList = UIDisplayInfoManager.Current.GetCraftingCategoryDisplayList(_workstation);
			if (craftingCategoryDisplayList != null)
			{
				int num2 = 0;
				int num3 = 0;
				while (num3 < craftingCategoryDisplayList.Count && num3 < this.CategoryButtons.Count)
				{
					this.SetCategoryEntry(num2, craftingCategoryDisplayList[num3].Name, craftingCategoryDisplayList[num3].Icon, craftingCategoryDisplayList[num3].DisplayName);
					num2++;
					num3++;
				}
				for (int i = num2; i < this.CategoryButtons.Count; i++)
				{
					this.SetCategoryEmpty(num2++);
				}
			}
			return true;
		}
		return false;
	}

	// Token: 0x06007755 RID: 30549 RVA: 0x002D09AC File Offset: 0x002CEBAC
	public bool SetupCategoriesBasedOnItems(List<TraderData.Entry> _entries, int _traderStage)
	{
		if (_entries == null)
		{
			return false;
		}
		List<string> list = new List<string>();
		this.SetCategoryEntry(0, "", "ui_game_symbol_shopping_cart", Localization.Get("lblAll", false, null));
		list.Add("");
		for (int i = 0; i < _entries.Count; i++)
		{
			ItemClass itemClass = _entries[i].Item.itemValue.ItemClass;
			if (itemClass == null)
			{
				Log.Error(string.Format("TraderData.Entry #{0} null", i));
			}
			else
			{
				TraderStageTemplateGroup traderStageTemplateGroup = null;
				if (itemClass.TraderStageTemplate != null && TraderManager.TraderStageTemplates.ContainsKey(itemClass.TraderStageTemplate))
				{
					traderStageTemplateGroup = TraderManager.TraderStageTemplates[itemClass.TraderStageTemplate];
				}
				if (traderStageTemplateGroup == null || traderStageTemplateGroup.IsWithin(_traderStage, (int)_entries[i].Item.itemValue.Quality) || _entries[i].AddedByPlayer)
				{
					string[] array = itemClass.Groups;
					if (itemClass.IsBlock())
					{
						array = Block.list[_entries[i].Item.itemValue.type].GroupNames;
					}
					for (int j = 0; j < array.Length; j++)
					{
						if (!list.Contains(array[j]))
						{
							CraftingCategoryDisplayEntry traderCategoryDisplay = UIDisplayInfoManager.Current.GetTraderCategoryDisplay(array[j]);
							if (traderCategoryDisplay != null)
							{
								int count = list.Count;
								this.SetCategoryEntry(count, traderCategoryDisplay.Name, traderCategoryDisplay.Icon, traderCategoryDisplay.DisplayName);
								list.Add(array[j]);
							}
						}
					}
				}
			}
		}
		for (int k = list.Count; k < this.CategoryButtons.Count; k++)
		{
			this.SetCategoryEmpty(k);
		}
		return true;
	}

	// Token: 0x06007756 RID: 30550 RVA: 0x002D0B58 File Offset: 0x002CED58
	public bool SetupCategoriesDefinedForTraders()
	{
		IEnumerable<CraftingCategoryDisplayEntry> traderCategoryDisplayList = UIDisplayInfoManager.Current.GetTraderCategoryDisplayList();
		int num = 0;
		foreach (CraftingCategoryDisplayEntry craftingCategoryDisplayEntry in traderCategoryDisplayList)
		{
			if (craftingCategoryDisplayEntry != null)
			{
				this.SetCategoryEntry(num++, craftingCategoryDisplayEntry.Name, craftingCategoryDisplayEntry.Icon, craftingCategoryDisplayEntry.DisplayName);
				if (num >= this.CategoryButtons.Count)
				{
					break;
				}
			}
		}
		for (int i = num; i < this.CategoryButtons.Count; i++)
		{
			this.SetCategoryEmpty(i);
		}
		return true;
	}

	// Token: 0x06007757 RID: 30551 RVA: 0x002D0BF4 File Offset: 0x002CEDF4
	public bool SetupCategoriesBasedOnTwitchCategories(List<TwitchActionManager.ActionCategory> _items)
	{
		List<string> list = new List<string>();
		this.SetCategoryEntry(0, "", "ui_game_symbol_twitch_actions", Localization.Get("lblAll", false, null));
		list.Add("");
		for (int i = 0; i < _items.Count; i++)
		{
			TwitchActionManager.ActionCategory actionCategory = _items[i];
			if (actionCategory.Icon != "")
			{
				this.SetCategoryEntry(list.Count, actionCategory.Name, actionCategory.Icon, actionCategory.Name);
				list.Add(actionCategory.Name);
			}
		}
		for (int j = list.Count; j < this.CategoryButtons.Count; j++)
		{
			this.SetCategoryEmpty(j);
		}
		return true;
	}

	// Token: 0x06007758 RID: 30552 RVA: 0x002D0CA8 File Offset: 0x002CEEA8
	public bool SetupCategoriesBasedOnTwitchActions(List<TwitchAction> _items)
	{
		List<string> list = new List<string>();
		this.SetCategoryEntry(0, "", "ui_game_symbol_twitch_actions", Localization.Get("lblAll", false, null));
		list.Add("");
		Dictionary<TwitchActionManager.ActionCategory, int> dictionary = new Dictionary<TwitchActionManager.ActionCategory, int>();
		List<TwitchActionManager.ActionCategory> categoryList = TwitchActionManager.Current.CategoryList;
		for (int i = 0; i < categoryList.Count; i++)
		{
			dictionary.Add(categoryList[i], 0);
		}
		for (int j = 0; j < _items.Count; j++)
		{
			TwitchAction twitchAction = _items[j];
			if (twitchAction.DisplayCategory != null)
			{
				Dictionary<TwitchActionManager.ActionCategory, int> dictionary2 = dictionary;
				TwitchActionManager.ActionCategory displayCategory = twitchAction.DisplayCategory;
				int num = dictionary2[displayCategory];
				dictionary2[displayCategory] = num + 1;
			}
		}
		foreach (TwitchActionManager.ActionCategory actionCategory in dictionary.Keys)
		{
			if (dictionary[actionCategory] > 0)
			{
				this.SetCategoryEntry(list.Count, actionCategory.Name, actionCategory.Icon, actionCategory.DisplayName);
				list.Add(actionCategory.Name);
			}
		}
		for (int k = list.Count; k < this.CategoryButtons.Count; k++)
		{
			this.SetCategoryEmpty(k);
		}
		return true;
	}

	// Token: 0x06007759 RID: 30553 RVA: 0x002D0DFC File Offset: 0x002CEFFC
	public bool SetupCategoriesBasedOnTwitchVoteCategories(List<TwitchVoteType> _items)
	{
		List<string> list = new List<string>();
		this.SetCategoryEntry(0, "", "ui_game_symbol_twitch_vote", Localization.Get("lblAll", false, null));
		list.Add("");
		for (int i = 0; i < _items.Count; i++)
		{
			TwitchVoteType twitchVoteType = _items[i];
			if (twitchVoteType.Icon != "")
			{
				this.SetCategoryEntry(list.Count, twitchVoteType.Name, twitchVoteType.Icon, twitchVoteType.Title);
				list.Add(twitchVoteType.Name);
			}
		}
		for (int j = list.Count; j < this.CategoryButtons.Count; j++)
		{
			this.SetCategoryEmpty(j);
		}
		return true;
	}

	// Token: 0x0600775A RID: 30554 RVA: 0x002D0EB0 File Offset: 0x002CF0B0
	public bool SetupCategoriesBasedOnGameEventCategories(List<GameEventManager.Category> _items)
	{
		List<string> list = new List<string>();
		this.SetCategoryEntry(0, "", "ui_game_symbol_airdrop", Localization.Get("lblAll", false, null));
		list.Add("");
		for (int i = 0; i < _items.Count; i++)
		{
			GameEventManager.Category category = _items[i];
			if (category.Icon != "")
			{
				this.SetCategoryEntry(list.Count, category.Name, category.Icon, category.Name);
				list.Add(category.Name);
			}
		}
		for (int j = list.Count; j < this.CategoryButtons.Count; j++)
		{
			this.SetCategoryEmpty(j);
		}
		return true;
	}

	// Token: 0x0600775B RID: 30555 RVA: 0x002D0F64 File Offset: 0x002CF164
	public bool SetupCategoriesBasedOnChallengeCategories(List<ChallengeCategory> _items)
	{
		List<string> list = new List<string>();
		EntityPlayerLocal entityPlayer = this.xui.playerUI.entityPlayer;
		for (int i = 0; i < _items.Count; i++)
		{
			ChallengeCategory challengeCategory = _items[i];
			if (challengeCategory.Icon != "" && challengeCategory.CanShow(entityPlayer))
			{
				this.SetCategoryEntry(list.Count, challengeCategory.Name, challengeCategory.Icon, challengeCategory.Title);
				list.Add(challengeCategory.Name);
			}
		}
		for (int j = list.Count; j < this.CategoryButtons.Count; j++)
		{
			this.SetCategoryEmpty(j);
		}
		return true;
	}

	// Token: 0x0400584E RID: 22606
	[PublicizedFrom(EAccessModifier.Private)]
	public string currentWorkstation = "*";

	// Token: 0x04005851 RID: 22609
	public readonly List<XUiC_CategoryEntry> CategoryButtons = new List<XUiC_CategoryEntry>();

	// Token: 0x04005852 RID: 22610
	[PublicizedFrom(EAccessModifier.Private)]
	public int currentIndex;

	// Token: 0x04005853 RID: 22611
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_CategoryEntry currentCategory;

	// Token: 0x04005854 RID: 22612
	public bool AllowUnselect;

	// Token: 0x04005855 RID: 22613
	public bool AllowKeyPaging = true;

	// Token: 0x04005856 RID: 22614
	[PublicizedFrom(EAccessModifier.Private)]
	public bool HideGamepadCallouts;
}
