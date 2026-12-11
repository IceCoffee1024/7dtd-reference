using System;
using System.Xml.Linq;
using UnityEngine.Scripting;

// Token: 0x020006E7 RID: 1767
[Preserve]
public class MinEventActionRemoveParticleEffectFromEntity : MinEventActionTargetedBase
{
	// Token: 0x060036B6 RID: 14006 RVA: 0x00168B36 File Offset: 0x00166D36
	public override void Execute(MinEventParams _params)
	{
		if (_params.Self == null)
		{
			return;
		}
		_params.Self.RemoveParticle(this.particleEffectName);
	}

	// Token: 0x060036B7 RID: 14007 RVA: 0x00168B59 File Offset: 0x00166D59
	public override bool CanExecute(MinEventTypes _eventType, MinEventParams _params)
	{
		return base.CanExecute(_eventType, _params) && _params.Self != null && this.particleEffectName != null;
	}

	// Token: 0x060036B8 RID: 14008 RVA: 0x00168B80 File Offset: 0x00166D80
	public override bool ParseXmlAttribute(XAttribute _attribute)
	{
		bool flag = base.ParseXmlAttribute(_attribute);
		if (!flag && _attribute.Name.LocalName == "particle")
		{
			this.particleEffectName = "Ptl_" + _attribute.Value;
			return true;
		}
		return flag;
	}

	// Token: 0x04002BFD RID: 11261
	[PublicizedFrom(EAccessModifier.Private)]
	public string particleEffectName;
}
