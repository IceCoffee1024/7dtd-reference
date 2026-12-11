using System;
using System.Xml.Linq;
using UnityEngine.Scripting;

// Token: 0x020006BD RID: 1725
[Preserve]
public class GameStatBool : RequirementBase
{
	// Token: 0x0600361F RID: 13855 RVA: 0x00163D62 File Offset: 0x00161F62
	public override bool IsValid(MinEventParams _params)
	{
		if (!base.IsValid(_params))
		{
			return false;
		}
		if (GameStats.GetBool(this.GameStat))
		{
			return !this.invert;
		}
		return this.invert;
	}

	// Token: 0x06003620 RID: 13856 RVA: 0x00163D8C File Offset: 0x00161F8C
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

	// Token: 0x04002B85 RID: 11141
	[PublicizedFrom(EAccessModifier.Protected)]
	public EnumGameStats GameStat = EnumGameStats.AnimalCount;
}
