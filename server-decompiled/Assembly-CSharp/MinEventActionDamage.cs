using System;
using System.Globalization;
using System.Xml.Linq;
using UnityEngine.Scripting;

// Token: 0x0200070B RID: 1803
[Preserve]
public class MinEventActionDamage : MinEventActionTargetedBase
{
	// Token: 0x0600373C RID: 14140 RVA: 0x0016B7C8 File Offset: 0x001699C8
	public override void Execute(MinEventParams _params)
	{
		base.Execute(_params);
		foreach (EntityAlive entityAlive in this.targets)
		{
			int num = ((!this._cvarRef) ? this._damageStrength : ((int)entityAlive.Buffs.GetCustomVar(this._refCvarName)));
			entityAlive.DamageEntity(new DamageSource(_params.Buff.BuffClass.DamageSource, _params.Buff.BuffClass.DamageType)
			{
				BuffClass = _params.Buff.BuffClass
			}, num, false, 1f);
		}
	}

	// Token: 0x0600373D RID: 14141 RVA: 0x0016B884 File Offset: 0x00169A84
	public override bool ParseXmlAttribute(XAttribute _attribute)
	{
		bool flag = base.ParseXmlAttribute(_attribute);
		if (!flag && _attribute.Name.LocalName == "amount")
		{
			if (_attribute.Value.StartsWith("@"))
			{
				this._cvarRef = true;
				this._refCvarName = _attribute.Value.Substring(1);
				return flag;
			}
			this._damageStrength = StringParsers.ParseSInt32(_attribute.Value, 0, -1, NumberStyles.Integer);
		}
		return flag;
	}

	// Token: 0x04002C57 RID: 11351
	[PublicizedFrom(EAccessModifier.Private)]
	public bool _cvarRef;

	// Token: 0x04002C58 RID: 11352
	[PublicizedFrom(EAccessModifier.Private)]
	public string _refCvarName;

	// Token: 0x04002C59 RID: 11353
	[PublicizedFrom(EAccessModifier.Private)]
	public int _damageStrength;
}
