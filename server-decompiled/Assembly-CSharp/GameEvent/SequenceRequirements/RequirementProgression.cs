using System;
using UnityEngine.Scripting;

namespace GameEvent.SequenceRequirements
{
	// Token: 0x020019B0 RID: 6576
	[Preserve]
	public class RequirementProgression : BaseOperationRequirement
	{
		// Token: 0x0600CA23 RID: 51747 RVA: 0x000027FC File Offset: 0x000009FC
		[PublicizedFrom(EAccessModifier.Protected)]
		public override void OnInit()
		{
		}

		// Token: 0x0600CA24 RID: 51748 RVA: 0x0049CCEC File Offset: 0x0049AEEC
		[PublicizedFrom(EAccessModifier.Protected)]
		public override object LeftSide(Entity target)
		{
			EntityAlive entityAlive = target as EntityAlive;
			if (entityAlive != null && entityAlive.Progression != null)
			{
				this.pv = entityAlive.Progression.GetProgressionValue(this.progressionName);
				if (this.pv != null)
				{
					return this.pv.GetCalculatedLevel(entityAlive);
				}
			}
			return 0;
		}

		// Token: 0x0600CA25 RID: 51749 RVA: 0x0049CD42 File Offset: 0x0049AF42
		[PublicizedFrom(EAccessModifier.Protected)]
		public override object RightSide(Entity target)
		{
			return GameEventManager.GetIntValue(target as EntityAlive, this.valueText, 0);
		}

		// Token: 0x0600CA26 RID: 51750 RVA: 0x0049CD5B File Offset: 0x0049AF5B
		public override void ParseProperties(DynamicProperties properties)
		{
			base.ParseProperties(properties);
			properties.ParseString(RequirementProgression.PropProgressionName, ref this.progressionName);
			properties.ParseString(RequirementProgression.PropValue, ref this.valueText);
		}

		// Token: 0x0600CA27 RID: 51751 RVA: 0x0049CD86 File Offset: 0x0049AF86
		[PublicizedFrom(EAccessModifier.Protected)]
		public override BaseRequirement CloneChildSettings()
		{
			return new RequirementProgression
			{
				Invert = this.Invert,
				operation = this.operation,
				progressionName = this.progressionName,
				valueText = this.valueText
			};
		}

		// Token: 0x04009820 RID: 38944
		[PublicizedFrom(EAccessModifier.Protected)]
		public string progressionName = "";

		// Token: 0x04009821 RID: 38945
		[PublicizedFrom(EAccessModifier.Protected)]
		public ProgressionValue pv;

		// Token: 0x04009822 RID: 38946
		[PublicizedFrom(EAccessModifier.Protected)]
		public string valueText;

		// Token: 0x04009823 RID: 38947
		[PublicizedFrom(EAccessModifier.Protected)]
		public static string PropProgressionName = "name";

		// Token: 0x04009824 RID: 38948
		[PublicizedFrom(EAccessModifier.Protected)]
		public static string PropValue = "value";
	}
}
