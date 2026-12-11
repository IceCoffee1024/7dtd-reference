using System;

namespace Twitch
{
	// Token: 0x020018E1 RID: 6369
	public class BaseTwitchVoteRequirement
	{
		// Token: 0x0600C417 RID: 50199 RVA: 0x000027FC File Offset: 0x000009FC
		[PublicizedFrom(EAccessModifier.Protected)]
		public virtual void OnInit()
		{
		}

		// Token: 0x0600C418 RID: 50200 RVA: 0x0048408C File Offset: 0x0048228C
		public void Init()
		{
			this.OnInit();
		}

		// Token: 0x0600C419 RID: 50201 RVA: 0x0001FF61 File Offset: 0x0001E161
		public virtual bool CanPerform(EntityPlayer player)
		{
			return true;
		}

		// Token: 0x0600C41A RID: 50202 RVA: 0x00484094 File Offset: 0x00482294
		public virtual void ParseProperties(DynamicProperties properties)
		{
			if (properties.Values.ContainsKey(BaseTwitchVoteRequirement.PropInvert))
			{
				this.Invert = StringParsers.ParseBool(properties.Values[BaseTwitchVoteRequirement.PropInvert], 0, -1, true);
			}
		}

		// Token: 0x0400946B RID: 37995
		public TwitchVote Owner;

		// Token: 0x0400946C RID: 37996
		public bool Invert;

		// Token: 0x0400946D RID: 37997
		public static string PropInvert = "invert";
	}
}
