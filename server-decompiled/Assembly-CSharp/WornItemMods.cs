using System;
using System.Collections.Generic;
using System.Xml.Linq;
using UnityEngine.Scripting;

// Token: 0x020006B8 RID: 1720
[Preserve]
public class WornItemMods : TargetedCompareRequirementBase
{
	// Token: 0x0600360C RID: 13836 RVA: 0x001638DC File Offset: 0x00161ADC
	public override bool IsValid(MinEventParams _params)
	{
		if (!base.IsValid(_params))
		{
			return false;
		}
		int num = 0;
		int slotCount = this.target.equipment.GetSlotCount();
		for (int i = 0; i < slotCount; i++)
		{
			ItemValue slotItem = this.target.equipment.GetSlotItem(i);
			if (!slotItem.IsEmpty())
			{
				int modificationCount = slotItem.ModificationCount;
				for (int j = 0; j < modificationCount; j++)
				{
					ItemValue modification = slotItem.GetModification(j);
					if (modification != null)
					{
						ItemClass itemClass = modification.ItemClass;
						if (itemClass != null && itemClass.HasAnyTags(this.tags))
						{
							num++;
						}
					}
				}
			}
		}
		return this.invert != RequirementBase.compareValues((float)num, this.operation, this.value);
	}

	// Token: 0x0600360D RID: 13837 RVA: 0x0016385A File Offset: 0x00161A5A
	public override void GetInfoStrings(ref List<string> list)
	{
		list.Add(string.Format("WornItems: {0}{1} {2}", this.invert ? "NOT " : "", this.operation.ToStringCached<RequirementBase.OperationTypes>(), this.value.ToCultureInvariantString()));
	}

	// Token: 0x0600360E RID: 13838 RVA: 0x00163994 File Offset: 0x00161B94
	public override bool ParseXAttribute(XAttribute _attribute)
	{
		bool flag = base.ParseXAttribute(_attribute);
		if (!flag && _attribute.Name.LocalName == "tags")
		{
			this.tags = FastTags<TagGroup.Global>.Parse(_attribute.Value);
			return true;
		}
		return flag;
	}

	// Token: 0x04002B80 RID: 11136
	[PublicizedFrom(EAccessModifier.Private)]
	public FastTags<TagGroup.Global> tags;
}
