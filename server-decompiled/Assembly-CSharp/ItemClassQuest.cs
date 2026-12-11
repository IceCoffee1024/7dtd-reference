using System;
using UnityEngine.Scripting;

// Token: 0x02000606 RID: 1542
[Preserve]
public class ItemClassQuest : ItemClass
{
	// Token: 0x06003272 RID: 12914 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override bool CanDrop(ItemValue _iv = null)
	{
		return false;
	}

	// Token: 0x06003273 RID: 12915 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override bool CanStack()
	{
		return false;
	}

	// Token: 0x06003274 RID: 12916 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool KeepOnDeath()
	{
		return true;
	}

	// Token: 0x06003275 RID: 12917 RVA: 0x00146E73 File Offset: 0x00145073
	public new static void Cleanup()
	{
		ItemClassQuest.questItemList = null;
	}

	// Token: 0x06003276 RID: 12918 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override bool CanPlaceInContainer()
	{
		return false;
	}

	// Token: 0x06003277 RID: 12919 RVA: 0x00146E7B File Offset: 0x0014507B
	public static ItemClassQuest GetItemQuestById(ushort _questTypeID)
	{
		if (ItemClassQuest.questItemList == null)
		{
			return null;
		}
		if (_questTypeID < 0 || (int)_questTypeID >= ItemClassQuest.questItemList.Length)
		{
			return null;
		}
		return ItemClassQuest.questItemList[(int)_questTypeID];
	}

	// Token: 0x040027B6 RID: 10166
	public static ItemClassQuest[] questItemList = new ItemClassQuest[100];
}
