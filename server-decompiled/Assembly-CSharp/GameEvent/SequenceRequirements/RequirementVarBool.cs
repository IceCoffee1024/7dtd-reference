using System;
using UnityEngine.Scripting;

namespace GameEvent.SequenceRequirements
{
	// Token: 0x020019B5 RID: 6581
	[Preserve]
	public class RequirementVarBool : BaseRequirement
	{
		// Token: 0x0600CA44 RID: 51780 RVA: 0x0049D0A4 File Offset: 0x0049B2A4
		public override bool CanPerform(Entity target)
		{
			if (target is EntityAlive)
			{
				bool flag = false;
				this.Owner.EventVariables.ParseBool(this.varName, ref flag);
				if (flag == StringParsers.ParseBool(this.valueText, 0, -1, true))
				{
					return !this.Invert;
				}
			}
			return this.Invert;
		}

		// Token: 0x0600CA45 RID: 51781 RVA: 0x0049D0F4 File Offset: 0x0049B2F4
		public override void ParseProperties(DynamicProperties properties)
		{
			base.ParseProperties(properties);
			properties.ParseString(RequirementVarBool.PropVarName, ref this.varName);
			properties.ParseString(RequirementVarBool.PropValue, ref this.valueText);
		}

		// Token: 0x0600CA46 RID: 51782 RVA: 0x0049D11F File Offset: 0x0049B31F
		[PublicizedFrom(EAccessModifier.Protected)]
		public override BaseRequirement CloneChildSettings()
		{
			return new RequirementVarBool
			{
				Invert = this.Invert,
				varName = this.varName,
				valueText = this.valueText
			};
		}

		// Token: 0x04009834 RID: 38964
		[PublicizedFrom(EAccessModifier.Protected)]
		public string varName;

		// Token: 0x04009835 RID: 38965
		[PublicizedFrom(EAccessModifier.Protected)]
		public string valueText;

		// Token: 0x04009836 RID: 38966
		[PublicizedFrom(EAccessModifier.Protected)]
		public static string PropVarName = "var_name";

		// Token: 0x04009837 RID: 38967
		[PublicizedFrom(EAccessModifier.Protected)]
		public static string PropValue = "value";
	}
}
