using System;
using UnityEngine.Scripting;

namespace GameEvent.SequenceRequirements
{
	// Token: 0x020019B7 RID: 6583
	[Preserve]
	public class RequirementVarInt : BaseOperationRequirement
	{
		// Token: 0x0600CA50 RID: 51792 RVA: 0x000027FC File Offset: 0x000009FC
		[PublicizedFrom(EAccessModifier.Protected)]
		public override void OnInit()
		{
		}

		// Token: 0x0600CA51 RID: 51793 RVA: 0x0049D224 File Offset: 0x0049B424
		[PublicizedFrom(EAccessModifier.Protected)]
		public override object LeftSide(Entity target)
		{
			int num = 0;
			this.Owner.EventVariables.ParseVarInt(this.varName, ref num);
			return num;
		}

		// Token: 0x0600CA52 RID: 51794 RVA: 0x0049D251 File Offset: 0x0049B451
		[PublicizedFrom(EAccessModifier.Protected)]
		public override object RightSide(Entity target)
		{
			return GameEventManager.GetIntValue(target as EntityAlive, this.valueText, 0);
		}

		// Token: 0x0600CA53 RID: 51795 RVA: 0x0049D26A File Offset: 0x0049B46A
		public override void ParseProperties(DynamicProperties properties)
		{
			base.ParseProperties(properties);
			properties.ParseString(RequirementVarInt.PropVarName, ref this.varName);
			properties.ParseString(RequirementVarInt.PropValue, ref this.valueText);
		}

		// Token: 0x0600CA54 RID: 51796 RVA: 0x0049D295 File Offset: 0x0049B495
		[PublicizedFrom(EAccessModifier.Protected)]
		public override BaseRequirement CloneChildSettings()
		{
			return new RequirementVarInt
			{
				Invert = this.Invert,
				operation = this.operation,
				varName = this.varName,
				valueText = this.valueText
			};
		}

		// Token: 0x0400983C RID: 38972
		[PublicizedFrom(EAccessModifier.Protected)]
		public string varName;

		// Token: 0x0400983D RID: 38973
		[PublicizedFrom(EAccessModifier.Protected)]
		public string valueText;

		// Token: 0x0400983E RID: 38974
		[PublicizedFrom(EAccessModifier.Protected)]
		public static string PropVarName = "var_name";

		// Token: 0x0400983F RID: 38975
		[PublicizedFrom(EAccessModifier.Protected)]
		public static string PropValue = "value";
	}
}
