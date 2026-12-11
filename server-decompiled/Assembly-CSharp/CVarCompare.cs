using System;
using System.Collections.Generic;
using System.Xml.Linq;
using UnityEngine.Scripting;

// Token: 0x02000672 RID: 1650
[Preserve]
public class CVarCompare : TargetedCompareRequirementBase
{
	// Token: 0x06003541 RID: 13633 RVA: 0x001609F4 File Offset: 0x0015EBF4
	public override bool IsValid(MinEventParams _params)
	{
		return base.IsValid(_params) && this.invert != RequirementBase.compareValues(this.target.Buffs.GetCustomVar(this.cvarCompareName), this.operation, this.value);
	}

	// Token: 0x06003542 RID: 13634 RVA: 0x00160A33 File Offset: 0x0015EC33
	public override void GetInfoStrings(ref List<string> list)
	{
		list.Add(string.Format("cvar.{0} {1} {2}", this.cvarCompareName, this.operation.ToStringCached<RequirementBase.OperationTypes>(), this.value.ToCultureInvariantString()));
	}

	// Token: 0x06003543 RID: 13635 RVA: 0x00160A64 File Offset: 0x0015EC64
	public override bool ParseXAttribute(XAttribute _attribute)
	{
		bool flag = base.ParseXAttribute(_attribute);
		if (!flag && _attribute.Name.LocalName == "cvar")
		{
			this.cvarCompareName = _attribute.Value;
			return true;
		}
		return flag;
	}

	// Token: 0x04002B41 RID: 11073
	[PublicizedFrom(EAccessModifier.Protected)]
	public string cvarCompareName;
}
