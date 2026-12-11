using System;
using System.Collections.Generic;
using Audio;
using UnityEngine.Scripting;

// Token: 0x02000F53 RID: 3923
[Preserve]
public class XUiC_EquipmentStackGrid : XUiController
{
	// Token: 0x06007A94 RID: 31380 RVA: 0x002E74A4 File Offset: 0x002E56A4
	public override void Init()
	{
		base.Init();
		XUiC_EquipmentStack[] childrenByType = base.GetChildrenByType<XUiC_EquipmentStack>(null);
		this.RegisterExtraSlots(childrenByType);
		this.IsDirty = false;
		XUiM_PlayerEquipment.HandleRefreshEquipment += this.XUiM_PlayerEquipment_HandleRefreshEquipment;
		this.xui.OnShutdown += this.handleShutdown;
	}

	// Token: 0x06007A95 RID: 31381 RVA: 0x002E74F5 File Offset: 0x002E56F5
	[PublicizedFrom(EAccessModifier.Private)]
	public void XUiM_PlayerEquipment_HandleRefreshEquipment(XUiM_PlayerEquipment _playerEquipment)
	{
		if (this.xui.PlayerEquipment == _playerEquipment)
		{
			this.IsDirty = true;
		}
	}

	// Token: 0x06007A96 RID: 31382 RVA: 0x002E750C File Offset: 0x002E570C
	[PublicizedFrom(EAccessModifier.Private)]
	public void handleShutdown()
	{
		XUiM_PlayerEquipment.HandleRefreshEquipment -= this.XUiM_PlayerEquipment_HandleRefreshEquipment;
		this.xui.OnShutdown -= this.handleShutdown;
	}

	// Token: 0x06007A97 RID: 31383 RVA: 0x002E7538 File Offset: 0x002E5738
	public void RegisterExtraSlots(IEnumerable<XUiC_EquipmentStack> _slots)
	{
		foreach (XUiC_EquipmentStack xuiC_EquipmentStack in _slots)
		{
			if (xuiC_EquipmentStack.EquipSlot == EquipmentSlots.Count)
			{
				Log.Error("[XUi] EquipmentStack slot does not have a proper 'slot' value");
			}
			this.itemControllers[xuiC_EquipmentStack.EquipSlot] = xuiC_EquipmentStack;
			xuiC_EquipmentStack.SlotChangedEvent += this.HandleSlotChangedEvent;
		}
	}

	// Token: 0x06007A98 RID: 31384 RVA: 0x002E75B4 File Offset: 0x002E57B4
	public override void Update(float _dt)
	{
		if (GameManager.Instance == null && GameManager.Instance.World == null)
		{
			return;
		}
		if (this.IsDirty)
		{
			this.items = this.GetSlots();
			this.SetStacks(this.items);
			this.IsDirty = false;
		}
		base.Update(_dt);
	}

	// Token: 0x06007A99 RID: 31385 RVA: 0x002E760C File Offset: 0x002E580C
	public virtual ItemValue[] GetSlots()
	{
		Equipment equipment = this.xui.PlayerEquipment.Equipment;
		ItemValue[] array = new ItemValue[13];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = equipment.GetSlotItem(i) ?? ItemValue.None;
		}
		return array;
	}

	// Token: 0x06007A9A RID: 31386 RVA: 0x002E7654 File Offset: 0x002E5854
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void SetStacks(ItemValue[] _stackList)
	{
		if (_stackList == null)
		{
			return;
		}
		XUiC_ItemInfoWindow childByType = this.xui.GetChildByType<XUiC_ItemInfoWindow>();
		XUiC_CharacterFrameWindow childByType2 = this.xui.GetChildByType<XUiC_CharacterFrameWindow>();
		for (int i = 0; i < _stackList.Length; i++)
		{
			XUiC_EquipmentStack slot = this.GetSlot((EquipmentSlots)i);
			if (slot != null)
			{
				slot.SlotChangedEvent -= this.HandleSlotChangedEvent;
				slot.ItemValue = _stackList[i];
				slot.SlotChangedEvent += this.HandleSlotChangedEvent;
				slot.InfoWindow = childByType;
				slot.FrameWindow = childByType2;
			}
		}
	}

	// Token: 0x06007A9B RID: 31387 RVA: 0x002E76D4 File Offset: 0x002E58D4
	public void HandleSlotChangedEvent(int _slotNumber, ItemStack _stack)
	{
		if (this.items == null)
		{
			this.items = this.GetSlots();
		}
		if (!_stack.IsEmpty())
		{
			string soundPlace = _stack.itemValue.ItemClass.SoundPlace;
			if (!string.IsNullOrEmpty(soundPlace))
			{
				Manager.PlayInsidePlayerHead(soundPlace, -1, 0f, false, false);
			}
		}
		if (_stack.IsEmpty())
		{
			this.xui.PlayerEquipment.Equipment.SetSlotItem(_slotNumber, null);
			this.xui.PlayerEquipment.RefreshEquipment();
			return;
		}
		this.items[_slotNumber] = _stack.itemValue.Clone();
		this.xui.PlayerEquipment.Equipment.SetSlotItem(_slotNumber, _stack.itemValue);
		this.xui.PlayerEquipment.RefreshEquipment();
		QuestEventManager.Current.WoreItem(_stack.itemValue);
	}

	// Token: 0x06007A9C RID: 31388 RVA: 0x002E77A4 File Offset: 0x002E59A4
	public XUiC_EquipmentStack GetSlot(EquipmentSlots _slotType)
	{
		XUiC_EquipmentStack xuiC_EquipmentStack;
		this.itemControllers.TryGetValue(_slotType, out xuiC_EquipmentStack);
		return xuiC_EquipmentStack;
	}

	// Token: 0x06007A9D RID: 31389 RVA: 0x002E77C1 File Offset: 0x002E59C1
	public override void OnOpen()
	{
		if (base.ViewComponent != null && !base.ViewComponent.IsVisible)
		{
			base.ViewComponent.IsVisible = true;
		}
		this.IsDirty = true;
	}

	// Token: 0x06007A9E RID: 31390 RVA: 0x002E77EC File Offset: 0x002E59EC
	public override void OnClose()
	{
		foreach (KeyValuePair<EquipmentSlots, XUiC_EquipmentStack> keyValuePair in this.itemControllers)
		{
			EquipmentSlots equipmentSlots;
			XUiC_EquipmentStack xuiC_EquipmentStack;
			keyValuePair.Deconstruct(out equipmentSlots, out xuiC_EquipmentStack);
			xuiC_EquipmentStack.Hovered(false);
		}
		if (base.ViewComponent != null && base.ViewComponent.IsVisible)
		{
			base.ViewComponent.IsVisible = false;
		}
	}

	// Token: 0x04005AEB RID: 23275
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly EnumDictionary<EquipmentSlots, XUiC_EquipmentStack> itemControllers = new EnumDictionary<EquipmentSlots, XUiC_EquipmentStack>();

	// Token: 0x04005AEC RID: 23276
	[PublicizedFrom(EAccessModifier.Private)]
	public ItemValue[] items;
}
