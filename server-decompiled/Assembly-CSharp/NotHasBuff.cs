using System;
using System.Collections.Generic;
using System.Xml.Linq;
using UnityEngine.Scripting;

// Token: 0x0200068F RID: 1679
[Preserve]
public class NotHasBuff : TargetedCompareRequirementBase
{
	// Token: 0x0600358A RID: 13706 RVA: 0x00161BE4 File Offset: 0x0015FDE4
	public override bool IsValid(MinEventParams _params)
	{
		if (!base.IsValid(_params))
		{
			return false;
		}
		if (!this.invert)
		{
			return !this.target.Buffs.HasBuff(this.buffName);
		}
		return this.target.Buffs.HasBuff(this.buffName);
	}

	// Token: 0x0600358B RID: 13707 RVA: 0x00161C34 File Offset: 0x0015FE34
	public override bool ParseXAttribute(XAttribute _attribute)
	{
		bool flag = base.ParseXAttribute(_attribute);
		if (!flag && _attribute.Name.LocalName == "buff")
		{
			this.buffName = _attribute.Value.ToLower();
			return true;
		}
		return flag;
	}

	// Token: 0x0600358C RID: 13708 RVA: 0x00161C77 File Offset: 0x0015FE77
	public override void GetInfoStrings(ref List<string> list)
	{
		list.Add(string.Format("Target does {0}have buff '{1}'", (!this.invert) ? "NOT " : "", this.buffName));
	}

	// Token: 0x04002B61 RID: 11105
	[PublicizedFrom(EAccessModifier.Private)]
	public string buffName;
}
