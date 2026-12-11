using System;
using System.Xml.Linq;
using UnityEngine.Scripting;

// Token: 0x020006E3 RID: 1763
[Preserve]
public class MinEventActionLogMessage : MinEventActionBase
{
	// Token: 0x060036AA RID: 13994 RVA: 0x00168142 File Offset: 0x00166342
	public override void Execute(MinEventParams _params)
	{
		Log.Out("MinEventLogMessage: {0}", new object[] { this.message });
	}

	// Token: 0x060036AB RID: 13995 RVA: 0x00168160 File Offset: 0x00166360
	public override bool ParseXmlAttribute(XAttribute _attribute)
	{
		bool flag = base.ParseXmlAttribute(_attribute);
		if (!flag && _attribute.Name.LocalName == "message")
		{
			this.message = _attribute.Value;
			return true;
		}
		return flag;
	}

	// Token: 0x04002BEC RID: 11244
	[PublicizedFrom(EAccessModifier.Private)]
	public string message;
}
