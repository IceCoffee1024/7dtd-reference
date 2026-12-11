using System;
using UnityEngine.Scripting;

namespace GameEvent.SequenceRequirements
{
	// Token: 0x020019AA RID: 6570
	[Preserve]
	public class RequirementIsIndoors : BaseRequirement
	{
		// Token: 0x0600CA0F RID: 51727 RVA: 0x0049C91C File Offset: 0x0049AB1C
		public override bool CanPerform(Entity target)
		{
			EntityAlive entityAlive = target as EntityAlive;
			if (entityAlive == null)
			{
				return false;
			}
			if (!this.Invert)
			{
				return entityAlive.Stats.AmountEnclosed > 0f;
			}
			return entityAlive.Stats.AmountEnclosed <= 0f;
		}

		// Token: 0x0600CA10 RID: 51728 RVA: 0x0049C965 File Offset: 0x0049AB65
		[PublicizedFrom(EAccessModifier.Protected)]
		public override BaseRequirement CloneChildSettings()
		{
			return new RequirementIsIndoors
			{
				Invert = this.Invert
			};
		}
	}
}
