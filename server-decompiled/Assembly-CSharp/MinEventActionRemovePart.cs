using System;
using System.Xml.Linq;
using UnityEngine.Scripting;

// Token: 0x020006EB RID: 1771
[Preserve]
public class MinEventActionRemovePart : MinEventActionTargetedBase
{
	// Token: 0x060036C2 RID: 14018 RVA: 0x0016908E File Offset: 0x0016728E
	public override void Execute(MinEventParams _params)
	{
		if (_params.Self == null)
		{
			return;
		}
		_params.Self.RemovePart(this.partName);
	}

	// Token: 0x060036C3 RID: 14019 RVA: 0x001690B0 File Offset: 0x001672B0
	public override bool CanExecute(MinEventTypes _eventType, MinEventParams _params)
	{
		return base.CanExecute(_eventType, _params) && _params.Self != null && this.partName != null;
	}

	// Token: 0x060036C4 RID: 14020 RVA: 0x001690D8 File Offset: 0x001672D8
	public override bool ParseXmlAttribute(XAttribute _attribute)
	{
		bool flag = base.ParseXmlAttribute(_attribute);
		if (!flag && _attribute.Name.LocalName == "part")
		{
			this.partName = _attribute.Value;
			return true;
		}
		return flag;
	}

	// Token: 0x04002C05 RID: 11269
	[PublicizedFrom(EAccessModifier.Private)]
	public string partName;
}
