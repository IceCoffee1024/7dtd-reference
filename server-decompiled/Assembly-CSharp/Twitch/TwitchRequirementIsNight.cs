using System;
using UnityEngine.Scripting;

namespace Twitch
{
	// Token: 0x020018C9 RID: 6345
	[Preserve]
	public class TwitchRequirementIsNight : BaseTwitchRequirement
	{
		// Token: 0x0600C374 RID: 50036 RVA: 0x0047F8E6 File Offset: 0x0047DAE6
		public override bool CanPerform(Entity entity)
		{
			if (!this.Invert)
			{
				return !GameManager.Instance.World.IsDaytime();
			}
			return GameManager.Instance.World.IsDaytime();
		}
	}
}
