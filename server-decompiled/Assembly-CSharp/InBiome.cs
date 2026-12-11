using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml.Linq;
using UnityEngine.Scripting;

// Token: 0x020006A7 RID: 1703
[Preserve]
public class InBiome : TargetedCompareRequirementBase
{
	// Token: 0x060035D7 RID: 13783 RVA: 0x00162CD4 File Offset: 0x00160ED4
	public override bool IsValid(MinEventParams _params)
	{
		if (!base.IsValid(_params))
		{
			return false;
		}
		if (_params.Biome == null)
		{
			return false;
		}
		if (!this.invert)
		{
			return this.biomeID == (int)_params.Biome.m_Id;
		}
		return this.biomeID != (int)_params.Biome.m_Id;
	}

	// Token: 0x060035D8 RID: 13784 RVA: 0x00162D28 File Offset: 0x00160F28
	public override void GetInfoStrings(ref List<string> list)
	{
		list.Add(string.Format("{0}in biome {1}", this.invert ? "NOT " : "", this.biomeID));
	}

	// Token: 0x060035D9 RID: 13785 RVA: 0x00162D5C File Offset: 0x00160F5C
	public override bool ParseXAttribute(XAttribute _attribute)
	{
		bool flag = base.ParseXAttribute(_attribute);
		if (!flag && _attribute.Name.LocalName == "biome")
		{
			this.biomeID = StringParsers.ParseSInt32(_attribute.Value, 0, -1, NumberStyles.Integer);
			return true;
		}
		return flag;
	}

	// Token: 0x04002B77 RID: 11127
	[PublicizedFrom(EAccessModifier.Private)]
	public int biomeID;
}
