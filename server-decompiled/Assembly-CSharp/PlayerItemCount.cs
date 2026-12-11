using System;
using System.Collections.Generic;
using System.Xml.Linq;
using UnityEngine.Scripting;

// Token: 0x0200069E RID: 1694
[Preserve]
public class PlayerItemCount : TargetedCompareRequirementBase
{
	// Token: 0x060035BA RID: 13754 RVA: 0x001626CC File Offset: 0x001608CC
	public override bool IsValid(MinEventParams _params)
	{
		if (!base.IsValid(_params))
		{
			return false;
		}
		if (this.item_name != null && this.item == null)
		{
			this.item = ItemClass.GetItem(this.item_name, true);
		}
		if (this.item == null)
		{
			return false;
		}
		int num = this.target.inventory.GetItemCount(this.item, false, -1, -1, true);
		num += this.target.bag.GetItemCount(this.item, -1, -1, true);
		if (this.invert)
		{
			return !RequirementBase.compareValues((float)num, this.operation, this.value);
		}
		return RequirementBase.compareValues((float)num, this.operation, this.value);
	}

	// Token: 0x060035BB RID: 13755 RVA: 0x00162779 File Offset: 0x00160979
	public override void GetInfoStrings(ref List<string> list)
	{
		list.Add(string.Format("Item count {0}{1} {2}", this.invert ? "NOT " : "", this.operation.ToStringCached<RequirementBase.OperationTypes>(), this.value.ToCultureInvariantString()));
	}

	// Token: 0x060035BC RID: 13756 RVA: 0x001627B8 File Offset: 0x001609B8
	public override bool ParseXAttribute(XAttribute _attribute)
	{
		bool flag = base.ParseXAttribute(_attribute);
		if (!flag && _attribute.Name.LocalName == "item_name")
		{
			this.item_name = _attribute.Value;
			return true;
		}
		return flag;
	}

	// Token: 0x04002B70 RID: 11120
	[PublicizedFrom(EAccessModifier.Private)]
	public string item_name;

	// Token: 0x04002B71 RID: 11121
	[PublicizedFrom(EAccessModifier.Private)]
	public ItemValue item;
}
