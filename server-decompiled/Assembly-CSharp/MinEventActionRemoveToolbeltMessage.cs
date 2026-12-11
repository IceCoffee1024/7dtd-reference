using System;
using System.Xml.Linq;
using UnityEngine.Scripting;

// Token: 0x0200070A RID: 1802
[Preserve]
public class MinEventActionRemoveToolbeltMessage : MinEventActionBase
{
	// Token: 0x06003739 RID: 14137 RVA: 0x0016B754 File Offset: 0x00169954
	public override void Execute(MinEventParams _params)
	{
		base.Execute(_params);
		EntityPlayerLocal entityPlayerLocal = _params.Self as EntityPlayerLocal;
		if (entityPlayerLocal != null)
		{
			GameManager.RemovePinnedTooltip(entityPlayerLocal, this.messageKey);
		}
	}

	// Token: 0x0600373A RID: 14138 RVA: 0x0016B783 File Offset: 0x00169983
	public override bool ParseXmlAttribute(XAttribute _attribute)
	{
		bool flag = base.ParseXmlAttribute(_attribute);
		if (!flag && _attribute.Name.LocalName == "message_key")
		{
			this.messageKey = _attribute.Value;
		}
		return flag;
	}

	// Token: 0x04002C56 RID: 11350
	[PublicizedFrom(EAccessModifier.Private)]
	public string messageKey = "";
}
