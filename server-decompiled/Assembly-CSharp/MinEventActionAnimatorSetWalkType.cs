using System;
using System.Xml.Linq;
using UnityEngine.Scripting;

// Token: 0x020006D4 RID: 1748
[Preserve]
public class MinEventActionAnimatorSetWalkType : MinEventActionTargetedBase
{
	// Token: 0x0600367A RID: 13946 RVA: 0x00167200 File Offset: 0x00165400
	public override void Execute(MinEventParams _params)
	{
		for (int i = 0; i < this.targets.Count; i++)
		{
			EntityAlive entityAlive = this.targets[i];
			if (entityAlive)
			{
				entityAlive.SetWalkType(this.value);
			}
		}
	}

	// Token: 0x0600367B RID: 13947 RVA: 0x00167244 File Offset: 0x00165444
	public override bool ParseXmlAttribute(XAttribute _attribute)
	{
		bool flag = base.ParseXmlAttribute(_attribute);
		if (!flag && _attribute.Name.LocalName == "value")
		{
			this.value = int.Parse(_attribute.Value);
			return true;
		}
		return flag;
	}

	// Token: 0x04002BC8 RID: 11208
	[PublicizedFrom(EAccessModifier.Protected)]
	public int value;
}
