using System;
using System.Xml.Linq;
using UnityEngine.Scripting;

// Token: 0x020006FD RID: 1789
[Preserve]
public class MinEventActionSetDancing : MinEventActionTargetedBase
{
	// Token: 0x06003713 RID: 14099 RVA: 0x0016AB78 File Offset: 0x00168D78
	public override void Execute(MinEventParams _params)
	{
		for (int i = 0; i < this.targets.Count; i++)
		{
			this.targets[i].SetDancing(this.enabled);
		}
	}

	// Token: 0x06003714 RID: 14100 RVA: 0x0016ABB2 File Offset: 0x00168DB2
	public override bool ParseXmlAttribute(XAttribute _attribute)
	{
		bool flag = base.ParseXmlAttribute(_attribute);
		if (!flag && _attribute.Name.LocalName == "enabled")
		{
			this.enabled = StringParsers.ParseBool(_attribute.Value, 0, -1, true);
		}
		return flag;
	}

	// Token: 0x04002C3D RID: 11325
	[PublicizedFrom(EAccessModifier.Private)]
	public bool enabled;
}
