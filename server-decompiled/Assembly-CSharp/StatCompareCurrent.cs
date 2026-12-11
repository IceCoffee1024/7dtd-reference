using System;
using UnityEngine.Scripting;

// Token: 0x02000678 RID: 1656
[Preserve]
public class StatCompareCurrent : StatCompareAbs
{
	// Token: 0x0600354E RID: 13646 RVA: 0x00160D5C File Offset: 0x0015EF5C
	public override bool Compare(MinEventParams _params)
	{
		float num;
		switch (this.stat)
		{
		case StatCompareAbs.StatTypes.Health:
			num = base.Stats.Health.Value;
			break;
		case StatCompareAbs.StatTypes.Stamina:
			num = base.Stats.Stamina.Value;
			break;
		case StatCompareAbs.StatTypes.Food:
			num = base.Stats.Food.Value;
			break;
		case StatCompareAbs.StatTypes.Water:
			num = base.Stats.Water.Value;
			break;
		case StatCompareAbs.StatTypes.Armor:
			num = this.target.equipment.CurrentLowestDurability;
			break;
		default:
			return false;
		}
		return this.invert != RequirementBase.compareValues(num, this.operation, this.value);
	}
}
