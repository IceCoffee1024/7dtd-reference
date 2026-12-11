using System;

// Token: 0x02000600 RID: 1536
public static class EquipmentSlotExtensions
{
	// Token: 0x06003230 RID: 12848 RVA: 0x0014584C File Offset: 0x00143A4C
	public static EquipmentSlotType SlotType(this EquipmentSlots slot)
	{
		EquipmentSlotType equipmentSlotType;
		switch (slot)
		{
		case EquipmentSlots.Head:
			equipmentSlotType = EquipmentSlotType.Armor;
			break;
		case EquipmentSlots.Chest:
			equipmentSlotType = EquipmentSlotType.Armor;
			break;
		case EquipmentSlots.Hands:
			equipmentSlotType = EquipmentSlotType.Armor;
			break;
		case EquipmentSlots.Feet:
			equipmentSlotType = EquipmentSlotType.Armor;
			break;
		case EquipmentSlots.BiomeBadge:
			equipmentSlotType = EquipmentSlotType.BiomeGear;
			break;
		case EquipmentSlots.BiomeBadge2:
			equipmentSlotType = EquipmentSlotType.BiomeGear;
			break;
		case EquipmentSlots.BiomeBadge3:
			equipmentSlotType = EquipmentSlotType.BiomeGear;
			break;
		case EquipmentSlots.BiomeBadge4:
			equipmentSlotType = EquipmentSlotType.BiomeGear;
			break;
		case EquipmentSlots.ClothingHead:
			equipmentSlotType = EquipmentSlotType.Clothing;
			break;
		case EquipmentSlots.ClothingChest:
			equipmentSlotType = EquipmentSlotType.Clothing;
			break;
		case EquipmentSlots.ClothingHands:
			equipmentSlotType = EquipmentSlotType.Clothing;
			break;
		case EquipmentSlots.ClothingFeet:
			equipmentSlotType = EquipmentSlotType.Clothing;
			break;
		case EquipmentSlots.Backpack:
			equipmentSlotType = EquipmentSlotType.Armor;
			break;
		case EquipmentSlots.Count:
			equipmentSlotType = EquipmentSlotType.None;
			break;
		default:
			throw new ArgumentOutOfRangeException("slot", slot, null);
		}
		return equipmentSlotType;
	}
}
