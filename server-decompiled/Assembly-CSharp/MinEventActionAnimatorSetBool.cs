using System;
using System.Xml.Linq;
using UnityEngine.Scripting;

// Token: 0x020006D1 RID: 1745
[Preserve]
public class MinEventActionAnimatorSetBool : MinEventActionTargetedBase
{
	// Token: 0x06003671 RID: 13937 RVA: 0x00166F9C File Offset: 0x0016519C
	public override void Execute(MinEventParams _params)
	{
		for (int i = 0; i < this.targets.Count; i++)
		{
			if (this.targets[i].emodel != null && this.targets[i].emodel.avatarController != null)
			{
				this.targets[i].emodel.avatarController.UpdateBool(this.property, this.value, true);
			}
		}
	}

	// Token: 0x06003672 RID: 13938 RVA: 0x00167020 File Offset: 0x00165220
	public override bool ParseXmlAttribute(XAttribute _attribute)
	{
		bool flag = base.ParseXmlAttribute(_attribute);
		if (!flag)
		{
			string localName = _attribute.Name.LocalName;
			if (localName == "property")
			{
				this.property = _attribute.Value;
				return true;
			}
			if (localName == "value")
			{
				this.value = StringParsers.ParseBool(_attribute.Value, 0, -1, true);
				return true;
			}
		}
		return flag;
	}

	// Token: 0x04002BC2 RID: 11202
	[PublicizedFrom(EAccessModifier.Protected)]
	public string property;

	// Token: 0x04002BC3 RID: 11203
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool value;
}
