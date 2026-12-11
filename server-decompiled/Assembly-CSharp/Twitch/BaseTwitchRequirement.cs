using System;
using UnityEngine.Scripting;

namespace Twitch
{
	// Token: 0x020018C5 RID: 6341
	[Preserve]
	public class BaseTwitchRequirement
	{
		// Token: 0x0600C361 RID: 50017 RVA: 0x000027FC File Offset: 0x000009FC
		[PublicizedFrom(EAccessModifier.Protected)]
		public virtual void OnInit()
		{
		}

		// Token: 0x0600C362 RID: 50018 RVA: 0x0047F71B File Offset: 0x0047D91B
		public void Init()
		{
			this.OnInit();
		}

		// Token: 0x0600C363 RID: 50019 RVA: 0x0001FF61 File Offset: 0x0001E161
		public virtual bool CanPerform(Entity player)
		{
			return true;
		}

		// Token: 0x0600C364 RID: 50020 RVA: 0x0047F723 File Offset: 0x0047D923
		public virtual void ParseProperties(DynamicProperties properties)
		{
			this.Properties = properties;
			properties.ParseBool(BaseTwitchRequirement.PropInvert, ref this.Invert);
			properties.ParseBool(BaseTwitchRequirement.PropHidesAction, ref this.HideAction);
		}

		// Token: 0x04009343 RID: 37699
		public BaseTwitchRequirement.OwnerTypes OwnerType;

		// Token: 0x04009344 RID: 37700
		public TwitchAction OwnerAction;

		// Token: 0x04009345 RID: 37701
		public TwitchVote OwnerVote;

		// Token: 0x04009346 RID: 37702
		public BaseTwitchEventEntry OwnerEvent;

		// Token: 0x04009347 RID: 37703
		public DynamicProperties Properties;

		// Token: 0x04009348 RID: 37704
		public bool HideAction;

		// Token: 0x04009349 RID: 37705
		public bool Invert;

		// Token: 0x0400934A RID: 37706
		public static string PropInvert = "invert";

		// Token: 0x0400934B RID: 37707
		public static string PropHidesAction = "hide_action";

		// Token: 0x020018C6 RID: 6342
		public enum OwnerTypes
		{
			// Token: 0x0400934D RID: 37709
			Action,
			// Token: 0x0400934E RID: 37710
			Vote,
			// Token: 0x0400934F RID: 37711
			Event
		}
	}
}
