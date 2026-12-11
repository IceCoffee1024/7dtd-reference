using System;
using System.Xml.Linq;
using UnityEngine.Scripting;

// Token: 0x020006DD RID: 1757
[Preserve]
public class MinEventActionGetBuffDuration : MinEventActionTargetedBase
{
	// Token: 0x06003693 RID: 13971 RVA: 0x00167A62 File Offset: 0x00165C62
	public override bool CanExecute(MinEventTypes _eventType, MinEventParams _params)
	{
		if (base.CanExecute(_eventType, _params))
		{
			BuffValue buff = _params.Buff;
			if (((buff != null) ? buff.BuffClass : null) != null)
			{
				return !string.IsNullOrEmpty(this.reference);
			}
		}
		return false;
	}

	// Token: 0x06003694 RID: 13972 RVA: 0x00167A94 File Offset: 0x00165C94
	public override void Execute(MinEventParams _params)
	{
		for (int i = 0; i < this.targets.Count; i++)
		{
			this.targets[i].Buffs.SetCustomVar(this.reference, _params.Buff.BuffClass.DurationMax, true, CVarOperation.set, false);
		}
	}

	// Token: 0x06003695 RID: 13973 RVA: 0x00167AE8 File Offset: 0x00165CE8
	public override bool ParseXmlAttribute(XAttribute _attribute)
	{
		bool flag = base.ParseXmlAttribute(_attribute);
		if (!flag && _attribute.Name.LocalName == "reference")
		{
			this.reference = _attribute.Value;
			return true;
		}
		return flag;
	}

	// Token: 0x04002BD6 RID: 11222
	[PublicizedFrom(EAccessModifier.Private)]
	public string reference;
}
