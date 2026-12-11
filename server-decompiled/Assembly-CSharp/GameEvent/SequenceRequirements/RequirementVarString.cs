using System;
using UnityEngine.Scripting;

namespace GameEvent.SequenceRequirements
{
	// Token: 0x020019B8 RID: 6584
	[Preserve]
	public class RequirementVarString : BaseOperationRequirement
	{
		// Token: 0x0600CA57 RID: 51799 RVA: 0x000027FC File Offset: 0x000009FC
		[PublicizedFrom(EAccessModifier.Protected)]
		public override void OnInit()
		{
		}

		// Token: 0x0600CA58 RID: 51800 RVA: 0x0049D2E4 File Offset: 0x0049B4E4
		[PublicizedFrom(EAccessModifier.Protected)]
		public override object LeftSide(Entity target)
		{
			string empty = string.Empty;
			this.Owner.EventVariables.ParseVarString(this.varName, ref empty);
			return empty;
		}

		// Token: 0x0600CA59 RID: 51801 RVA: 0x0049D310 File Offset: 0x0049B510
		[PublicizedFrom(EAccessModifier.Protected)]
		public override object RightSide(Entity target)
		{
			return this.valueText;
		}

		// Token: 0x0600CA5A RID: 51802 RVA: 0x0049D318 File Offset: 0x0049B518
		public override void ParseProperties(DynamicProperties properties)
		{
			base.ParseProperties(properties);
			properties.ParseString(RequirementVarString.PropVarName, ref this.varName);
			properties.ParseString(RequirementVarString.PropValue, ref this.valueText);
		}

		// Token: 0x0600CA5B RID: 51803 RVA: 0x0049D343 File Offset: 0x0049B543
		[PublicizedFrom(EAccessModifier.Protected)]
		public override BaseRequirement CloneChildSettings()
		{
			return new RequirementVarString
			{
				Invert = this.Invert,
				operation = this.operation,
				varName = this.varName,
				valueText = this.valueText
			};
		}

		// Token: 0x04009840 RID: 38976
		[PublicizedFrom(EAccessModifier.Protected)]
		public string varName;

		// Token: 0x04009841 RID: 38977
		[PublicizedFrom(EAccessModifier.Protected)]
		public string valueText;

		// Token: 0x04009842 RID: 38978
		[PublicizedFrom(EAccessModifier.Protected)]
		public static string PropVarName = "var_name";

		// Token: 0x04009843 RID: 38979
		[PublicizedFrom(EAccessModifier.Protected)]
		public static string PropValue = "value";
	}
}
