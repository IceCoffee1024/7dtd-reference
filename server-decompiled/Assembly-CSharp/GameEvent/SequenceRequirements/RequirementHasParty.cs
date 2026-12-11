using System;
using UnityEngine.Scripting;

namespace GameEvent.SequenceRequirements
{
	// Token: 0x0200199F RID: 6559
	[Preserve]
	public class RequirementHasParty : BaseRequirement
	{
		// Token: 0x0600C9E1 RID: 51681 RVA: 0x000027FC File Offset: 0x000009FC
		[PublicizedFrom(EAccessModifier.Protected)]
		public override void OnInit()
		{
		}

		// Token: 0x0600C9E2 RID: 51682 RVA: 0x0049C2BC File Offset: 0x0049A4BC
		public override bool CanPerform(Entity target)
		{
			EntityPlayer entityPlayer = target as EntityPlayer;
			if (entityPlayer != null && entityPlayer.Party != null)
			{
				return !this.Invert;
			}
			return this.Invert;
		}

		// Token: 0x0600C9E3 RID: 51683 RVA: 0x0049C2EB File Offset: 0x0049A4EB
		[PublicizedFrom(EAccessModifier.Protected)]
		public override BaseRequirement CloneChildSettings()
		{
			return new RequirementHasParty();
		}
	}
}
