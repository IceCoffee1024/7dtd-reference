using System;
using System.Xml.Linq;
using UnityEngine.Scripting;

// Token: 0x020006BF RID: 1727
[Preserve]
public class GameStatFloat : TargetedCompareRequirementBase
{
	// Token: 0x06003625 RID: 13861 RVA: 0x00163E8C File Offset: 0x0016208C
	public override bool IsValid(MinEventParams _params)
	{
		if (!base.IsValid(_params))
		{
			return false;
		}
		float @float = GameStats.GetFloat(this.GameStat);
		if (this.invert)
		{
			return !RequirementBase.compareValues(@float, this.operation, this.value);
		}
		return RequirementBase.compareValues(@float, this.operation, this.value);
	}

	// Token: 0x06003626 RID: 13862 RVA: 0x00163EE0 File Offset: 0x001620E0
	public override bool ParseXAttribute(XAttribute _attribute)
	{
		bool flag = base.ParseXAttribute(_attribute);
		if (!flag && _attribute.Name.LocalName == "gamestat")
		{
			this.GameStat = Enum.Parse<EnumGameStats>(_attribute.Value);
			return true;
		}
		return flag;
	}

	// Token: 0x04002B87 RID: 11143
	[PublicizedFrom(EAccessModifier.Protected)]
	public EnumGameStats GameStat = EnumGameStats.AnimalCount;
}
