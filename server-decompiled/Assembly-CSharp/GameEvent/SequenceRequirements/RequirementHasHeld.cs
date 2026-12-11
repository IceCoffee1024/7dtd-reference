using System;
using UnityEngine.Scripting;

namespace GameEvent.SequenceRequirements
{
	// Token: 0x0200199E RID: 6558
	[Preserve]
	public class RequirementHasHeld : BaseRequirement
	{
		// Token: 0x0600C9DC RID: 51676 RVA: 0x000027FC File Offset: 0x000009FC
		[PublicizedFrom(EAccessModifier.Protected)]
		public override void OnInit()
		{
		}

		// Token: 0x0600C9DD RID: 51677 RVA: 0x0049C280 File Offset: 0x0049A480
		public override bool CanPerform(Entity target)
		{
			EntityPlayer entityPlayer = target as EntityPlayer;
			return entityPlayer != null && !entityPlayer.inventory.holdingItemStack.IsEmpty();
		}

		// Token: 0x0600C9DE RID: 51678 RVA: 0x0049C2AC File Offset: 0x0049A4AC
		public override void ParseProperties(DynamicProperties properties)
		{
			base.ParseProperties(properties);
		}

		// Token: 0x0600C9DF RID: 51679 RVA: 0x0049C2B5 File Offset: 0x0049A4B5
		[PublicizedFrom(EAccessModifier.Protected)]
		public override BaseRequirement CloneChildSettings()
		{
			return new RequirementHasHeld();
		}
	}
}
