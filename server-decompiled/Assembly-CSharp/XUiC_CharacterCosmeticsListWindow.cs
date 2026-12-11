using System;
using System.Collections.Generic;
using System.Linq;
using BhvrAnalyticsServices.Interfaces;
using Services;
using Services.Analytics;
using Services.Analytics.Events;
using UnityEngine.Scripting;

// Token: 0x02000EFD RID: 3837
[Preserve]
public class XUiC_CharacterCosmeticsListWindow : XUiController
{
	// Token: 0x060077D3 RID: 30675 RVA: 0x002D4288 File Offset: 0x002D2488
	public override void Init()
	{
		base.Init();
		this.categoryList = base.GetChildByType<XUiC_CategoryList>();
		this.cosmeticGrid = base.GetChildByType<XUiC_CharacterCosmeticList>();
		this.cosmeticGrid.Owner = this;
		this.btnApply = base.GetChildById("btnApply").GetChildByType<XUiC_SimpleButton>();
		this.btnApply.OnPressed += this.BtnApply_OnPressed;
		base.GetChildById("btnApplySet").GetChildByType<XUiC_SimpleButton>().OnPressed += this.BtnApplySet_OnPressed;
		this.txtInput = (XUiC_TextInput)base.GetChildById("searchInput");
		if (this.txtInput != null)
		{
			this.txtInput.OnChangeHandler += this.HandleOnChangedHandler;
			this.txtInput.Text = "";
		}
		this.categoryList.CategoryChanged += this.CategoryList_CategoryChanged;
	}

	// Token: 0x060077D4 RID: 30676 RVA: 0x002D436C File Offset: 0x002D256C
	[PublicizedFrom(EAccessModifier.Private)]
	public void ApplySelected()
	{
		ValueTuple<bool, EntitlementSetEnum> valueTuple = this.cosmeticGrid.SelectedEntry.IsUnlocked();
		bool item = valueTuple.Item1;
		EntitlementSetEnum item2 = valueTuple.Item2;
		if (!item && item2 != EntitlementSetEnum.None)
		{
			EntitlementManager.Instance.OpenStore(item2, delegate(EntitlementSetEnum _)
			{
				this.IsDirty = true;
			});
		}
		if (item)
		{
			this.xui.PlayerEquipment.Equipment.ApplyTempCosmeticSlot();
			EModelSDCS emodelSDCS = this.xui.playerUI.entityPlayer.emodel as EModelSDCS;
			if (emodelSDCS != null)
			{
				emodelSDCS.GenerateMeshes();
			}
			return;
		}
	}

	// Token: 0x060077D5 RID: 30677 RVA: 0x002D43F1 File Offset: 0x002D25F1
	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnApply_OnPressed(XUiController _sender, int _mouseButton)
	{
		this.ApplySelected();
	}

	// Token: 0x060077D6 RID: 30678 RVA: 0x002D43FC File Offset: 0x002D25FC
	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnApplySet_OnPressed(XUiController _sender, int _mouseButton)
	{
		this.ApplySelected();
		if (!this.cosmeticGrid.SelectedEntry.IsUnlocked().Item1)
		{
			return;
		}
		ItemClassArmor itemClassArmor = this.xui.PlayerEquipment.Equipment.tempCosmeticSlot as ItemClassArmor;
		Equipment equipment = this.xui.PlayerEquipment.Equipment;
		if (itemClassArmor == null)
		{
			if (this.xui.PlayerEquipment.Equipment.tempCosmeticSlot == ItemClass.MissingItem)
			{
				this.xui.PlayerEquipment.Equipment.SetCosmeticSlot(0, -1);
				this.xui.PlayerEquipment.Equipment.SetCosmeticSlot(1, -1);
				this.xui.PlayerEquipment.Equipment.SetCosmeticSlot(2, -1);
				this.xui.PlayerEquipment.Equipment.SetCosmeticSlot(3, -1);
			}
			else
			{
				equipment.ClearCosmeticSlots();
			}
		}
		else
		{
			string armorGroup = itemClassArmor.ArmorGroup[0];
			List<ItemClass> list = ItemClass.list.Where<ItemClass>(delegate(ItemClass item)
			{
				ItemClassArmor itemClassArmor2 = item as ItemClassArmor;
				return itemClassArmor2 != null && itemClassArmor2.ArmorGroup[0] == armorGroup && itemClassArmor2.IsCosmetic;
			}).ToList<ItemClass>();
			for (int i = 0; i < list.Count; i++)
			{
				equipment.SetCosmeticSlot(list[i] as ItemClassArmor);
			}
		}
		((XUiC_CharacterCosmeticWindowGroup)base.WindowGroup.Controller).ResetPreview();
		EModelSDCS emodelSDCS = this.xui.playerUI.entityPlayer.emodel as EModelSDCS;
		if (emodelSDCS != null)
		{
			emodelSDCS.GenerateMeshes();
		}
	}

	// Token: 0x060077D7 RID: 30679 RVA: 0x002D4570 File Offset: 0x002D2770
	[PublicizedFrom(EAccessModifier.Private)]
	public void HandleOnChangedHandler(XUiController _sender, string _text, bool _changeFromCode)
	{
		this.filterText = _text;
		this.IsDirty = true;
	}

	// Token: 0x060077D8 RID: 30680 RVA: 0x002D4580 File Offset: 0x002D2780
	public override void OnOpen()
	{
		base.OnOpen();
		if (this.categoryList != null)
		{
			this.categoryList.SetCategoryEntry(0, "Head", "ui_game_symbol_head_shot", Localization.Get("lblHeadgear", false, null));
			this.categoryList.SetCategoryEntry(1, "Chest", "ui_game_symbol_armor_iron", Localization.Get("lblChest", false, null));
			this.categoryList.SetCategoryEntry(2, "Hands", "ui_game_symbol_hand", Localization.Get("lblHands", false, null));
			this.categoryList.SetCategoryEntry(3, "Feet", "ui_game_symbol_splint", Localization.Get("lblFeet", false, null));
			for (int i = 4; i < this.categoryList.CategoryButtons.Count; i++)
			{
				this.categoryList.SetCategoryEmpty(i);
			}
		}
		if (!string.IsNullOrEmpty(XUiC_CharacterCosmeticsListWindow.defaultSelectedElement))
		{
			base.GetChildById(XUiC_CharacterCosmeticsListWindow.defaultSelectedElement).SelectCursorElement(true, false);
			XUiC_CharacterCosmeticsListWindow.defaultSelectedElement = "";
		}
		this._cachedCosmeticSlots = this.xui.PlayerEquipment.Equipment.CosmeticSlots.Clone() as ItemClass[];
		this.IsDirty = true;
	}

	// Token: 0x060077D9 RID: 30681 RVA: 0x002D46A4 File Offset: 0x002D28A4
	public override void OnClose()
	{
		base.OnClose();
		if (Helper.IsEditingOrPlaytesting())
		{
			return;
		}
		ItemClass[] cosmeticSlots = this.xui.PlayerEquipment.Equipment.CosmeticSlots;
		for (int i = 0; i < cosmeticSlots.Length; i++)
		{
			ItemClass itemClass = cosmeticSlots[i];
			ItemClass itemClass2 = this._cachedCosmeticSlots[i];
			if (itemClass != itemClass2)
			{
				ItemClassArmor itemClassArmor = itemClass as ItemClassArmor;
				string text3;
				if (itemClassArmor == null)
				{
					string text = ((itemClass != null) ? "Hide_" : "Empty_");
					ItemStack stackFromSlot = this.xui.PlayerEquipment.GetStackFromSlot((EquipmentSlots)i);
					string text2;
					if (stackFromSlot == null)
					{
						text2 = null;
					}
					else
					{
						ItemValue itemValue = stackFromSlot.itemValue;
						if (itemValue == null)
						{
							text2 = null;
						}
						else
						{
							ItemClass itemClass3 = itemValue.ItemClass;
							text2 = ((itemClass3 != null) ? itemClass3.Name : null);
						}
					}
					text3 = text + (text2 ?? "NoArmor");
				}
				else
				{
					text3 = itemClassArmor.Name;
				}
				string text4 = text3;
				CosmeticUsageEventData cosmeticUsageEventData = new CosmeticUsageEventData();
				cosmeticUsageEventData.ServerId = Helper.GetServerId();
				cosmeticUsageEventData.SaveId = Helper.GetSaveID();
				cosmeticUsageEventData.CosmeticChangeTimestamp = DateTime.UtcNow.ToString("O");
				EquipmentSlots equipmentSlots = (EquipmentSlots)i;
				cosmeticUsageEventData.Slot = equipmentSlots.ToString();
				cosmeticUsageEventData.CosmeticName = text4;
				ItemClassArmor itemClassArmor2 = itemClass as ItemClassArmor;
				cosmeticUsageEventData.SetName = ((itemClassArmor2 != null) ? itemClassArmor2.ArmorGroup[0] : null);
				cosmeticUsageEventData.CharacterGender = (this.xui.playerUI.entityPlayer.IsMale ? Helper.GenderType.Male.ToStringCached<Helper.GenderType>() : Helper.GenderType.Female.ToStringCached<Helper.GenderType>());
				PlayerProfile playerProfile = this.xui.playerUI.entityPlayer.playerProfile;
				string text5;
				if (!(((playerProfile != null) ? playerProfile.ProfileArchetype : null) == "BaseMale"))
				{
					PlayerProfile playerProfile2 = this.xui.playerUI.entityPlayer.playerProfile;
					text5 = ((playerProfile2 != null) ? playerProfile2.ProfileArchetype : null);
				}
				else
				{
					text5 = (this.xui.playerUI.entityPlayer.IsMale ? "BaseMale" : "BaseFemale");
				}
				cosmeticUsageEventData.ModelName = text5;
				CosmeticUsageEventData cosmeticUsageEventData2 = cosmeticUsageEventData;
				ServiceProvider.Instance.Get<IAnalyticsService>().LogEvent(cosmeticUsageEventData2);
			}
		}
	}

	// Token: 0x060077DA RID: 30682 RVA: 0x002D4889 File Offset: 0x002D2A89
	[PublicizedFrom(EAccessModifier.Internal)]
	public void SetCategory(EquipmentSlots equipSlot)
	{
		this.selectedSlot = equipSlot;
		this.categoryList.SetCategory(equipSlot.ToString());
	}

	// Token: 0x060077DB RID: 30683 RVA: 0x002D48AA File Offset: 0x002D2AAA
	public void SetEmptyCosmeticForCurrentCategory()
	{
		this.cosmeticGrid.SetEmptyCosmetic();
	}

	// Token: 0x060077DC RID: 30684 RVA: 0x002D48B8 File Offset: 0x002D2AB8
	[PublicizedFrom(EAccessModifier.Private)]
	public void CategoryList_CategoryChanged(XUiC_CategoryEntry _categoryEntry)
	{
		this.selectedSlot = (EquipmentSlots)Enum.Parse(typeof(EquipmentSlots), _categoryEntry.CategoryName, true);
		if (this.xui.playerUI.entityPlayer.equipment.GetSlotItem((int)this.selectedSlot).IsEmpty())
		{
			this.btnApply.Tooltip = Localization.Get("ttCosmeticsDisabledSlot", false, null);
		}
		else
		{
			this.btnApply.Tooltip = null;
		}
		this.IsDirty = true;
		this.xui.PlayerEquipment.Equipment.ClearTempCosmeticSlot();
		((XUiC_CharacterCosmeticWindowGroup)base.WindowGroup.Controller).ResetPreview();
	}

	// Token: 0x060077DD RID: 30685 RVA: 0x002D4964 File Offset: 0x002D2B64
	public override void Update(float _dt)
	{
		base.Update(_dt);
		if (this.IsDirty)
		{
			List<ItemClass> list = ItemClass.list.Where<ItemClass>(delegate(ItemClass item)
			{
				ItemClassArmor itemClassArmor = item as ItemClassArmor;
				return itemClassArmor != null && itemClassArmor.EquipSlot == this.selectedSlot && itemClassArmor.IsCosmetic && (this.filterText == "" || item.GetLocalizedItemName().ContainsCaseInsensitive(this.filterText)) && (item.SDCSData == null || (EntitlementManager.Instance.IsAvailableOnPlatform(item.SDCSData.PrefabName) && (EntitlementManager.Instance.IsEntitlementPurchasable(item.SDCSData.PrefabName) || EntitlementManager.Instance.HasEntitlement(item.SDCSData.PrefabName))));
			}).ToList<ItemClass>();
			this.cosmeticGrid.SetCosmeticList(list, this.selectedSlot);
			this.IsDirty = false;
		}
	}

	// Token: 0x060077DE RID: 30686 RVA: 0x002D49B8 File Offset: 0x002D2BB8
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool GetBindingValueInternal(ref string value, string bindingName)
	{
		bool flag = false;
		EntitlementSetEnum entitlementSetEnum = EntitlementSetEnum.None;
		XUiC_CharacterCosmeticList xuiC_CharacterCosmeticList = this.cosmeticGrid;
		if (((xuiC_CharacterCosmeticList != null) ? xuiC_CharacterCosmeticList.SelectedEntry : null) != null)
		{
			ValueTuple<bool, EntitlementSetEnum> valueTuple = this.cosmeticGrid.SelectedEntry.IsUnlocked();
			flag = valueTuple.Item1;
			entitlementSetEnum = valueTuple.Item2;
		}
		if (bindingName == "cosmeticname")
		{
			value = "xuiCosmetics";
			if (this.cosmeticGrid != null && this.cosmeticGrid.SelectedEntry != null)
			{
				value = this.cosmeticGrid.SelectedEntry.Name;
			}
			return true;
		}
		if (bindingName == "applyTextKey")
		{
			value = "xuiCosmeticsApply";
			if (!flag && entitlementSetEnum != EntitlementSetEnum.None)
			{
				value = "xuiCosmeticsPurchase";
			}
			return true;
		}
		if (bindingName == "enableApply")
		{
			value = "false";
			if (flag || entitlementSetEnum != EntitlementSetEnum.None)
			{
				value = "true";
			}
			return true;
		}
		if (!(bindingName == "enableApplySet"))
		{
			return base.GetBindingValueInternal(ref value, bindingName);
		}
		value = "false";
		if (flag)
		{
			value = "true";
		}
		return true;
	}

	// Token: 0x040058AD RID: 22701
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_CharacterCosmeticList cosmeticGrid;

	// Token: 0x040058AE RID: 22702
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_CategoryList categoryList;

	// Token: 0x040058AF RID: 22703
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_SimpleButton btnApply;

	// Token: 0x040058B0 RID: 22704
	public EquipmentSlots selectedSlot;

	// Token: 0x040058B1 RID: 22705
	public static string defaultSelectedElement;

	// Token: 0x040058B2 RID: 22706
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_TextInput txtInput;

	// Token: 0x040058B3 RID: 22707
	[PublicizedFrom(EAccessModifier.Private)]
	public string filterText = "";

	// Token: 0x040058B4 RID: 22708
	[PublicizedFrom(EAccessModifier.Private)]
	public ItemClass[] _cachedCosmeticSlots;
}
