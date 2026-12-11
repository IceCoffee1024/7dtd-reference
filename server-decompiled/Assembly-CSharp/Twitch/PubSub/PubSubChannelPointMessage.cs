using System;
using Newtonsoft.Json;

namespace Twitch.PubSub
{
	// Token: 0x020018E8 RID: 6376
	public class PubSubChannelPointMessage : BasePubSubMessage
	{
		// Token: 0x0600C445 RID: 50245 RVA: 0x00484343 File Offset: 0x00482543
		public static PubSubChannelPointMessage Deserialize(string message)
		{
			return JsonConvert.DeserializeObject<PubSubChannelPointMessage>(message);
		}

		// Token: 0x04009480 RID: 38016
		public PubSubChannelPointMessage.ChannelRedemptionData data;

		// Token: 0x020018E9 RID: 6377
		public class ChannelRedemptionData : EventArgs
		{
			// Token: 0x170018B8 RID: 6328
			// (get) Token: 0x0600C447 RID: 50247 RVA: 0x0048434B File Offset: 0x0048254B
			// (set) Token: 0x0600C448 RID: 50248 RVA: 0x00484353 File Offset: 0x00482553
			public PubSubChannelPointMessage.Redemption redemption { get; set; }
		}

		// Token: 0x020018EA RID: 6378
		public class Redemption
		{
			// Token: 0x170018B9 RID: 6329
			// (get) Token: 0x0600C44A RID: 50250 RVA: 0x0048435C File Offset: 0x0048255C
			// (set) Token: 0x0600C44B RID: 50251 RVA: 0x00484364 File Offset: 0x00482564
			public PubSubChannelPointMessage.User user { get; set; }

			// Token: 0x170018BA RID: 6330
			// (get) Token: 0x0600C44C RID: 50252 RVA: 0x0048436D File Offset: 0x0048256D
			// (set) Token: 0x0600C44D RID: 50253 RVA: 0x00484375 File Offset: 0x00482575
			public PubSubChannelPointMessage.Reward reward { get; set; }
		}

		// Token: 0x020018EB RID: 6379
		public class User
		{
			// Token: 0x170018BB RID: 6331
			// (get) Token: 0x0600C44F RID: 50255 RVA: 0x0048437E File Offset: 0x0048257E
			// (set) Token: 0x0600C450 RID: 50256 RVA: 0x00484386 File Offset: 0x00482586
			public string login { get; set; }

			// Token: 0x170018BC RID: 6332
			// (get) Token: 0x0600C451 RID: 50257 RVA: 0x0048438F File Offset: 0x0048258F
			// (set) Token: 0x0600C452 RID: 50258 RVA: 0x00484397 File Offset: 0x00482597
			public string display_name { get; set; }
		}

		// Token: 0x020018EC RID: 6380
		public class Reward
		{
			// Token: 0x170018BD RID: 6333
			// (get) Token: 0x0600C454 RID: 50260 RVA: 0x004843A0 File Offset: 0x004825A0
			// (set) Token: 0x0600C455 RID: 50261 RVA: 0x004843A8 File Offset: 0x004825A8
			public string title { get; set; }
		}
	}
}
