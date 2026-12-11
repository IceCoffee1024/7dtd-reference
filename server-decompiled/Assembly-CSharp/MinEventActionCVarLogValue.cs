using System;
using System.Xml.Linq;
using UnityEngine.Scripting;

// Token: 0x020006E1 RID: 1761
[Preserve]
public class MinEventActionCVarLogValue : MinEventActionTargetedBase
{
	// Token: 0x060036A4 RID: 13988 RVA: 0x00167FD8 File Offset: 0x001661D8
	public override void Execute(MinEventParams _params)
	{
		for (int i = 0; i < this.targets.Count; i++)
		{
			Log.Out("CVarLogValue: {0} == {1}", new object[]
			{
				this.cvarName,
				this.targets[i].Buffs.GetCustomVar(this.cvarName).ToCultureInvariantString()
			});
		}
	}

	// Token: 0x060036A5 RID: 13989 RVA: 0x00168038 File Offset: 0x00166238
	public override bool ParseXmlAttribute(XAttribute _attribute)
	{
		bool flag = base.ParseXmlAttribute(_attribute);
		if (!flag && _attribute.Name.LocalName == "cvar")
		{
			this.cvarName = _attribute.Value;
			return true;
		}
		return flag;
	}

	// Token: 0x04002BEA RID: 11242
	[PublicizedFrom(EAccessModifier.Private)]
	public string cvarName;
}
