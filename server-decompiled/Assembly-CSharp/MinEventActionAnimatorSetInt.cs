using System;
using System.Xml.Linq;
using UnityEngine.Scripting;

// Token: 0x020006D0 RID: 1744
[Preserve]
public class MinEventActionAnimatorSetInt : MinEventActionTargetedBase
{
	// Token: 0x0600366E RID: 13934 RVA: 0x00166EB4 File Offset: 0x001650B4
	public override void Execute(MinEventParams _params)
	{
		for (int i = 0; i < this.targets.Count; i++)
		{
			if (this.targets[i].emodel != null && this.targets[i].emodel.avatarController != null)
			{
				this.targets[i].emodel.avatarController.UpdateInt(this.property, this.value, true);
			}
		}
	}

	// Token: 0x0600366F RID: 13935 RVA: 0x00166F38 File Offset: 0x00165138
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
				this.value = int.Parse(_attribute.Value);
				return true;
			}
		}
		return flag;
	}

	// Token: 0x04002BC0 RID: 11200
	[PublicizedFrom(EAccessModifier.Protected)]
	public string property;

	// Token: 0x04002BC1 RID: 11201
	[PublicizedFrom(EAccessModifier.Protected)]
	public int value;
}
