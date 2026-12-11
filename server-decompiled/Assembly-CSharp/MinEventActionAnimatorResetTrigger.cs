using System;
using System.Xml.Linq;
using UnityEngine.Scripting;

// Token: 0x020006D3 RID: 1747
[Preserve]
public class MinEventActionAnimatorResetTrigger : MinEventActionTargetedBase
{
	// Token: 0x06003677 RID: 13943 RVA: 0x00167144 File Offset: 0x00165344
	public override void Execute(MinEventParams _params)
	{
		for (int i = 0; i < this.targets.Count; i++)
		{
			if (this.targets[i].emodel != null && this.targets[i].emodel.avatarController != null)
			{
				this.targets[i].emodel.avatarController.CancelEvent(this.property);
			}
		}
	}

	// Token: 0x06003678 RID: 13944 RVA: 0x001671C0 File Offset: 0x001653C0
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

	// Token: 0x04002BC6 RID: 11206
	[PublicizedFrom(EAccessModifier.Protected)]
	public string property;

	// Token: 0x04002BC7 RID: 11207
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool value;
}
