using System;
using System.Xml.Linq;
using UnityEngine.Scripting;

// Token: 0x0200071A RID: 1818
[Preserve]
public class MinEventActionRefreshPerks : MinEventActionBase
{
	// Token: 0x06003771 RID: 14193 RVA: 0x0016D061 File Offset: 0x0016B261
	public override void Execute(MinEventParams _params)
	{
		if (_params.Self.Progression == null)
		{
			return;
		}
		_params.Self.Progression.RefreshPerks(this.attribute);
	}

	// Token: 0x06003772 RID: 14194 RVA: 0x0016D088 File Offset: 0x0016B288
	public override bool ParseXmlAttribute(XAttribute _attribute)
	{
		bool flag = base.ParseXmlAttribute(_attribute);
		if (!flag && _attribute.Name.LocalName == "attribute")
		{
			this.attribute = _attribute.Value;
			return true;
		}
		return flag;
	}

	// Token: 0x04002CA0 RID: 11424
	[PublicizedFrom(EAccessModifier.Private)]
	public string attribute = "";
}
