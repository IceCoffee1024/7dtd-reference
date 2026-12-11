using System;
using System.Xml.Linq;
using UnityEngine.Scripting;

// Token: 0x02000709 RID: 1801
[Preserve]
public class MinEventActionPinToolbeltMessage : MinEventActionBase
{
	// Token: 0x06003736 RID: 14134 RVA: 0x0016B6DC File Offset: 0x001698DC
	public override void Execute(MinEventParams _params)
	{
		base.Execute(_params);
		EntityPlayerLocal entityPlayerLocal = _params.Self as EntityPlayerLocal;
		if (entityPlayerLocal != null)
		{
			GameManager.ShowTooltip(entityPlayerLocal, this.messageKey, false, true, 0f);
		}
	}

	// Token: 0x06003737 RID: 14135 RVA: 0x0016B712 File Offset: 0x00169912
	public override bool ParseXmlAttribute(XAttribute _attribute)
	{
		bool flag = base.ParseXmlAttribute(_attribute);
		if (!flag && _attribute.Name.LocalName == "message_key")
		{
			this.messageKey = _attribute.Value;
		}
		return flag;
	}

	// Token: 0x04002C55 RID: 11349
	[PublicizedFrom(EAccessModifier.Private)]
	public string messageKey = "";
}
