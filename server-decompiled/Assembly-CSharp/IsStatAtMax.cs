using System;
using System.Xml.Linq;
using UnityEngine.Scripting;

// Token: 0x02000673 RID: 1651
[Preserve]
public class IsStatAtMax : TargetedCompareRequirementBase
{
	// Token: 0x06003545 RID: 13637 RVA: 0x00160AA4 File Offset: 0x0015ECA4
	public override bool IsValid(MinEventParams _params)
	{
		if (!base.IsValid(_params))
		{
			return false;
		}
		switch (this.stat)
		{
		case IsStatAtMax.StatTypes.Health:
			if (this.target.Stats.Health.Max - this.target.Stats.Health.Value < 0.1f)
			{
				return !this.invert;
			}
			return this.invert;
		case IsStatAtMax.StatTypes.Stamina:
			if (this.target.Stats.Stamina.Max - this.target.Stats.Stamina.Value < 0.1f)
			{
				return !this.invert;
			}
			return this.invert;
		case IsStatAtMax.StatTypes.Food:
			if (this.target.Stats.Food.Max - this.target.Stats.Food.Value < 0.1f)
			{
				return !this.invert;
			}
			return this.invert;
		case IsStatAtMax.StatTypes.Water:
			if (this.target.Stats.Water.Max - this.target.Stats.Water.Value < 0.1f)
			{
				return !this.invert;
			}
			return this.invert;
		default:
			return false;
		}
	}

	// Token: 0x06003546 RID: 13638 RVA: 0x00160BF0 File Offset: 0x0015EDF0
	public override bool ParseXAttribute(XAttribute _attribute)
	{
		bool flag = base.ParseXAttribute(_attribute);
		if (!flag && _attribute.Name.LocalName == "stat")
		{
			this.stat = EnumUtils.Parse<IsStatAtMax.StatTypes>(_attribute.Value, true);
			return true;
		}
		return flag;
	}

	// Token: 0x04002B42 RID: 11074
	[PublicizedFrom(EAccessModifier.Protected)]
	public IsStatAtMax.StatTypes stat;

	// Token: 0x02000674 RID: 1652
	[PublicizedFrom(EAccessModifier.Protected)]
	public enum StatTypes
	{
		// Token: 0x04002B44 RID: 11076
		None,
		// Token: 0x04002B45 RID: 11077
		Health,
		// Token: 0x04002B46 RID: 11078
		Stamina,
		// Token: 0x04002B47 RID: 11079
		Food,
		// Token: 0x04002B48 RID: 11080
		Water
	}
}
