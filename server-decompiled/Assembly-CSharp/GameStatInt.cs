using System;
using System.Xml.Linq;
using UnityEngine.Scripting;

// Token: 0x020006BE RID: 1726
[Preserve]
public class GameStatInt : TargetedCompareRequirementBase
{
	// Token: 0x06003622 RID: 13858 RVA: 0x00163DE0 File Offset: 0x00161FE0
	public override bool IsValid(MinEventParams _params)
	{
		if (!base.IsValid(_params))
		{
			return false;
		}
		int @int = GameStats.GetInt(this.GameStat);
		if (this.invert)
		{
			return !RequirementBase.compareValues((float)@int, this.operation, this.value);
		}
		return RequirementBase.compareValues((float)@int, this.operation, this.value);
	}

	// Token: 0x06003623 RID: 13859 RVA: 0x00163E38 File Offset: 0x00162038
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

	// Token: 0x04002B86 RID: 11142
	[PublicizedFrom(EAccessModifier.Protected)]
	public EnumGameStats GameStat = EnumGameStats.AnimalCount;
}
