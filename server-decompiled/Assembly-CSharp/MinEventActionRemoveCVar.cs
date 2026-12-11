using System;
using System.Xml.Linq;
using UnityEngine.Scripting;

// Token: 0x020006E2 RID: 1762
[Preserve]
public class MinEventActionRemoveCVar : MinEventActionTargetedBase
{
	// Token: 0x060036A7 RID: 13991 RVA: 0x00168078 File Offset: 0x00166278
	public override void Execute(MinEventParams _params)
	{
		for (int i = 0; i < this.targets.Count; i++)
		{
			for (int j = 0; j < this.cvarNames.Length; j++)
			{
				this.targets[i].Buffs.SetCustomVar(this.cvarNames[j], 0f, (this.targets[i].isEntityRemote && !_params.Self.isEntityRemote) || _params.IsLocal, CVarOperation.set, false);
			}
		}
	}

	// Token: 0x060036A8 RID: 13992 RVA: 0x001680FC File Offset: 0x001662FC
	public override bool ParseXmlAttribute(XAttribute _attribute)
	{
		bool flag = base.ParseXmlAttribute(_attribute);
		if (!flag && _attribute.Name.LocalName == "cvar")
		{
			this.cvarNames = _attribute.Value.Split(',', StringSplitOptions.None);
			return true;
		}
		return flag;
	}

	// Token: 0x04002BEB RID: 11243
	[PublicizedFrom(EAccessModifier.Private)]
	public string[] cvarNames;
}
