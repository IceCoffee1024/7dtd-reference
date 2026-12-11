using System;
using System.Xml.Linq;
using UnityEngine.Scripting;

// Token: 0x020006FF RID: 1791
[Preserve]
public class MinEventActionUnregisterSequenceLink : MinEventActionTargetedBase
{
	// Token: 0x06003719 RID: 14105 RVA: 0x0016AD10 File Offset: 0x00168F10
	public override void Execute(MinEventParams _params)
	{
		for (int i = 0; i < this.targets.Count; i++)
		{
			if (this.targets[i] != null)
			{
				GameEventManager.Current.UnRegisterLink(_params.Self as EntityPlayer, this.sequenceLink);
			}
		}
	}

	// Token: 0x0600371A RID: 14106 RVA: 0x0016AD62 File Offset: 0x00168F62
	public override bool ParseXmlAttribute(XAttribute _attribute)
	{
		bool flag = base.ParseXmlAttribute(_attribute);
		if (!flag && _attribute.Name.LocalName == "sequence_link")
		{
			this.sequenceLink = _attribute.Value;
		}
		return flag;
	}

	// Token: 0x04002C41 RID: 11329
	[PublicizedFrom(EAccessModifier.Protected)]
	public string sequenceLink = "";
}
