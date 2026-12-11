using System;

namespace Twitch.PubSub
{
	// Token: 0x020018E5 RID: 6373
	public class BasePubSubMessage
	{
		// Token: 0x170018AE RID: 6318
		// (get) Token: 0x0600C42C RID: 50220 RVA: 0x0048424B File Offset: 0x0048244B
		// (set) Token: 0x0600C42D RID: 50221 RVA: 0x00484253 File Offset: 0x00482453
		public string type
		{
			get; [PublicizedFrom(EAccessModifier.Protected)]
			set;
		}

		// Token: 0x170018AF RID: 6319
		// (get) Token: 0x0600C42E RID: 50222 RVA: 0x0048425C File Offset: 0x0048245C
		// (set) Token: 0x0600C42F RID: 50223 RVA: 0x00484264 File Offset: 0x00482464
		public string nonce { get; set; } = Guid.NewGuid().ToString().Replace("-", "");

		// Token: 0x0600C430 RID: 50224 RVA: 0x000027FC File Offset: 0x000009FC
		public virtual void ReceiveData(string data)
		{
		}
	}
}
