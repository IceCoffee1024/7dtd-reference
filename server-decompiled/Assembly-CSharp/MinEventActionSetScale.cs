using System;
using System.Globalization;
using System.Xml.Linq;
using UnityEngine.Scripting;

// Token: 0x02000700 RID: 1792
[Preserve]
public class MinEventActionSetScale : MinEventActionTargetedBase
{
	// Token: 0x0600371C RID: 14108 RVA: 0x0016ADA4 File Offset: 0x00168FA4
	public override void Execute(MinEventParams _params)
	{
		for (int i = 0; i < this.targets.Count; i++)
		{
			EntityAlive entityAlive = this.targets[i];
			entityAlive.OverrideSize = this.scale;
			entityAlive.SetScale(this.scale);
		}
	}

	// Token: 0x0600371D RID: 14109 RVA: 0x0016ADEC File Offset: 0x00168FEC
	public override bool ParseXmlAttribute(XAttribute _attribute)
	{
		bool flag = base.ParseXmlAttribute(_attribute);
		if (!flag && _attribute.Name.LocalName == "scale")
		{
			this.scale = StringParsers.ParseFloat(_attribute.Value, 0, -1, NumberStyles.Any);
			return true;
		}
		return flag;
	}

	// Token: 0x04002C42 RID: 11330
	[PublicizedFrom(EAccessModifier.Private)]
	public float scale = 1f;
}
