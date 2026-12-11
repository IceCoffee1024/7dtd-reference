using System;

namespace Twitch.PubSub
{
	// Token: 0x020018F2 RID: 6386
	public class PubSubListenMessage : BasePubSubMessage
	{
		// Token: 0x0600C46F RID: 50287 RVA: 0x00484460 File Offset: 0x00482660
		public PubSubListenMessage()
		{
			base.type = "LISTEN";
		}

		// Token: 0x04009490 RID: 38032
		public PubSubListenMessage.PubSubListenData data;

		// Token: 0x020018F3 RID: 6387
		public class PubSubListenData
		{
			// Token: 0x170018C7 RID: 6343
			// (get) Token: 0x0600C470 RID: 50288 RVA: 0x00484473 File Offset: 0x00482673
			// (set) Token: 0x0600C471 RID: 50289 RVA: 0x0048447B File Offset: 0x0048267B
			public string[] topics { get; set; }

			// Token: 0x170018C8 RID: 6344
			// (get) Token: 0x0600C472 RID: 50290 RVA: 0x00484484 File Offset: 0x00482684
			// (set) Token: 0x0600C473 RID: 50291 RVA: 0x0048448C File Offset: 0x0048268C
			public string auth_token { get; set; }
		}
	}
}
