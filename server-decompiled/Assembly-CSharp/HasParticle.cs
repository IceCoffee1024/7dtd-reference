using System;
using System.Xml.Linq;
using UnityEngine.Scripting;

// Token: 0x020006B3 RID: 1715
[Preserve]
public class HasParticle : TargetedCompareRequirementBase
{
	// Token: 0x060035FB RID: 13819 RVA: 0x00163514 File Offset: 0x00161714
	public override bool IsValid(MinEventParams _params)
	{
		if (!base.IsValid(_params))
		{
			return false;
		}
		if (!this.invert)
		{
			return _params.Self.HasParticle(this.particleName);
		}
		return !_params.Self.HasParticle(this.particleName);
	}

	// Token: 0x060035FC RID: 13820 RVA: 0x00163550 File Offset: 0x00161750
	public override bool ParseXAttribute(XAttribute _attribute)
	{
		bool flag = base.ParseXAttribute(_attribute);
		if (!flag && _attribute.Name.LocalName == "particle")
		{
			this.particleName = _attribute.Value;
			return true;
		}
		return flag;
	}

	// Token: 0x04002B7C RID: 11132
	[PublicizedFrom(EAccessModifier.Private)]
	public string particleName = "";
}
