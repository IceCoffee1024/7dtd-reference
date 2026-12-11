using System;
using UnityEngine.Scripting;

namespace GameEvent.SequenceRequirements
{
	// Token: 0x020019A7 RID: 6567
	[Preserve]
	public class RequirementInVehicle : BaseRequirement
	{
		// Token: 0x0600CA01 RID: 51713 RVA: 0x000027FC File Offset: 0x000009FC
		[PublicizedFrom(EAccessModifier.Protected)]
		public override void OnInit()
		{
		}

		// Token: 0x0600CA02 RID: 51714 RVA: 0x0049C76E File Offset: 0x0049A96E
		public override bool CanPerform(Entity target)
		{
			if (target == null)
			{
				return false;
			}
			if (target.AttachedToEntity)
			{
				return !this.Invert;
			}
			return this.Invert;
		}

		// Token: 0x0600CA03 RID: 51715 RVA: 0x0049C798 File Offset: 0x0049A998
		[PublicizedFrom(EAccessModifier.Protected)]
		public override BaseRequirement CloneChildSettings()
		{
			return new RequirementInVehicle
			{
				Invert = this.Invert
			};
		}
	}
}
