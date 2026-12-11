using System;
using System.Xml.Linq;
using UnityEngine.Scripting;

// Token: 0x020006D2 RID: 1746
[Preserve]
public class MinEventActionAnimatorFireTrigger : MinEventActionTargetedBase
{
	// Token: 0x06003674 RID: 13940 RVA: 0x00167088 File Offset: 0x00165288
	public override void Execute(MinEventParams _params)
	{
		for (int i = 0; i < this.targets.Count; i++)
		{
			if (this.targets[i].emodel != null && this.targets[i].emodel.avatarController != null)
			{
				this.targets[i].emodel.avatarController.TriggerEvent(this.property);
			}
		}
	}

	// Token: 0x06003675 RID: 13941 RVA: 0x00167104 File Offset: 0x00165304
	public override bool ParseXmlAttribute(XAttribute _attribute)
	{
		bool flag = base.ParseXmlAttribute(_attribute);
		if (!flag && _attribute.Name.LocalName == "property")
		{
			this.property = _attribute.Value;
			return true;
		}
		return flag;
	}

	// Token: 0x04002BC4 RID: 11204
	[PublicizedFrom(EAccessModifier.Protected)]
	public string property;

	// Token: 0x04002BC5 RID: 11205
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool value;
}
