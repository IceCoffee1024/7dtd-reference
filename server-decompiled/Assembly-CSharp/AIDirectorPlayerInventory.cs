using System;
using System.Collections.Generic;

// Token: 0x0200041A RID: 1050
public struct AIDirectorPlayerInventory : IEquatable<AIDirectorPlayerInventory>
{
	// Token: 0x0600205B RID: 8283 RVA: 0x000C42E8 File Offset: 0x000C24E8
	public static AIDirectorPlayerInventory FromEntity(EntityAlive entity)
	{
		AIDirectorPlayerInventory aidirectorPlayerInventory;
		aidirectorPlayerInventory.bag = AIDirectorPlayerInventory.TrackedItemsFromBag(entity.bag);
		aidirectorPlayerInventory.belt = AIDirectorPlayerInventory.TrackedItemsFromInventory(entity.inventory);
		return aidirectorPlayerInventory;
	}

	// Token: 0x0600205C RID: 8284 RVA: 0x000C431C File Offset: 0x000C251C
	public bool Equals(AIDirectorPlayerInventory other)
	{
		return this.bag != null == (other.bag != null) && this.belt != null == (other.belt != null) && AIDirectorPlayerInventory.OrderIndependantEquals(this.bag, other.bag) && AIDirectorPlayerInventory.OrderIndependantEquals(this.belt, other.belt);
	}

	// Token: 0x0600205D RID: 8285 RVA: 0x0001FF22 File Offset: 0x0001E122
	public static List<AIDirectorPlayerInventory.ItemId> TrackedItemsFromBag(Bag bag)
	{
		return null;
	}

	// Token: 0x0600205E RID: 8286 RVA: 0x0001FF22 File Offset: 0x0001E122
	public static List<AIDirectorPlayerInventory.ItemId> TrackedItemsFromInventory(Inventory inv)
	{
		return null;
	}

	// Token: 0x0600205F RID: 8287 RVA: 0x000C437C File Offset: 0x000C257C
	[PublicizedFrom(EAccessModifier.Private)]
	public static void AppendId(List<AIDirectorPlayerInventory.ItemId> list, AIDirectorPlayerInventory.ItemId id)
	{
		for (int i = 0; i < list.Count; i++)
		{
			AIDirectorPlayerInventory.ItemId itemId = list[i];
			if (itemId.id == id.id)
			{
				itemId.count += id.count;
				list[i] = itemId;
				return;
			}
		}
		list.Add(id);
	}

	// Token: 0x06002060 RID: 8288 RVA: 0x000C43D4 File Offset: 0x000C25D4
	[PublicizedFrom(EAccessModifier.Private)]
	public static bool OrderIndependantEquals(List<AIDirectorPlayerInventory.ItemId> a, List<AIDirectorPlayerInventory.ItemId> b)
	{
		if (a == null && b == null)
		{
			return true;
		}
		if (a == null || b == null)
		{
			return false;
		}
		if (a.Count != b.Count)
		{
			return false;
		}
		for (int i = 0; i < a.Count; i++)
		{
			AIDirectorPlayerInventory.ItemId itemId = a[i];
			if (!b.Contains(itemId))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x0400162E RID: 5678
	public List<AIDirectorPlayerInventory.ItemId> bag;

	// Token: 0x0400162F RID: 5679
	public List<AIDirectorPlayerInventory.ItemId> belt;

	// Token: 0x0200041B RID: 1051
	public struct ItemId : IEquatable<AIDirectorPlayerInventory.ItemId>
	{
		// Token: 0x06002061 RID: 8289 RVA: 0x000C4428 File Offset: 0x000C2628
		public static AIDirectorPlayerInventory.ItemId FromStack(ItemStack stack)
		{
			AIDirectorPlayerInventory.ItemId itemId;
			itemId.id = stack.itemValue.type;
			itemId.count = stack.count;
			return itemId;
		}

		// Token: 0x06002062 RID: 8290 RVA: 0x000C4458 File Offset: 0x000C2658
		public static AIDirectorPlayerInventory.ItemId Read(PooledBinaryReader stream)
		{
			AIDirectorPlayerInventory.ItemId itemId;
			itemId.id = (int)stream.ReadInt16();
			itemId.count = (int)stream.ReadInt16();
			return itemId;
		}

		// Token: 0x06002063 RID: 8291 RVA: 0x000C4480 File Offset: 0x000C2680
		public void Write(PooledBinaryWriter stream)
		{
			stream.Write((short)this.id);
			stream.Write((short)this.count);
		}

		// Token: 0x06002064 RID: 8292 RVA: 0x000C449C File Offset: 0x000C269C
		public bool Equals(AIDirectorPlayerInventory.ItemId other)
		{
			return this.id == other.id && this.count == other.count;
		}

		// Token: 0x04001630 RID: 5680
		public const int kNetworkSize = 4;

		// Token: 0x04001631 RID: 5681
		public int id;

		// Token: 0x04001632 RID: 5682
		public int count;
	}
}
