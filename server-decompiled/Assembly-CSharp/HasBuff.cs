using System;
using System.Collections.Generic;
using System.Xml.Linq;
using UnityEngine.Scripting;

// Token: 0x0200068E RID: 1678
[Preserve]
public class HasBuff : TargetedCompareRequirementBase
{
	// Token: 0x06003586 RID: 13702 RVA: 0x00161B10 File Offset: 0x0015FD10
	public override bool IsValid(MinEventParams _params)
	{
		if (!base.IsValid(_params))
		{
			return false;
		}
		int num = this.buffNames.Length;
		for (int i = 0; i < num; i++)
		{
			if (this.target.Buffs.HasBuff(this.buffNames[i]))
			{
				return !this.invert;
			}
		}
		return this.invert;
	}

	// Token: 0x06003587 RID: 13703 RVA: 0x00161B68 File Offset: 0x0015FD68
	public override bool ParseXAttribute(XAttribute _attribute)
	{
		bool flag = base.ParseXAttribute(_attribute);
		if (!flag && _attribute.Name.LocalName == "buff")
		{
			this.buffNames = _attribute.Value.ToLower().Split(RequirementBase.commaSeparator);
			return true;
		}
		return flag;
	}

	// Token: 0x06003588 RID: 13704 RVA: 0x00161BB5 File Offset: 0x0015FDB5
	public override void GetInfoStrings(ref List<string> list)
	{
		list.Add(string.Format("Target does {0}have buff '{1}(0)'", this.invert ? "NOT " : "", this.buffNames));
	}

	// Token: 0x04002B60 RID: 11104
	[PublicizedFrom(EAccessModifier.Private)]
	public string[] buffNames;
}
