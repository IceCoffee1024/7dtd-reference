using System;
using Newtonsoft.Json;

namespace Twitch.PubSub
{
	// Token: 0x020018F4 RID: 6388
	public class PubSubSubscriptionRedemptionMessage : BasePubSubMessage
	{
		// Token: 0x170018C9 RID: 6345
		// (get) Token: 0x0600C475 RID: 50293 RVA: 0x00484495 File Offset: 0x00482695
		// (set) Token: 0x0600C476 RID: 50294 RVA: 0x0048449D File Offset: 0x0048269D
		public int benefit_end_month { get; set; }

		// Token: 0x170018CA RID: 6346
		// (get) Token: 0x0600C477 RID: 50295 RVA: 0x004844A6 File Offset: 0x004826A6
		// (set) Token: 0x0600C478 RID: 50296 RVA: 0x004844AE File Offset: 0x004826AE
		public string user_name { get; set; }

		// Token: 0x170018CB RID: 6347
		// (get) Token: 0x0600C479 RID: 50297 RVA: 0x004844B7 File Offset: 0x004826B7
		// (set) Token: 0x0600C47A RID: 50298 RVA: 0x004844BF File Offset: 0x004826BF
		public string channel_name { get; set; }

		// Token: 0x170018CC RID: 6348
		// (get) Token: 0x0600C47B RID: 50299 RVA: 0x004844C8 File Offset: 0x004826C8
		// (set) Token: 0x0600C47C RID: 50300 RVA: 0x004844D0 File Offset: 0x004826D0
		public string user_id { get; set; }

		// Token: 0x170018CD RID: 6349
		// (get) Token: 0x0600C47D RID: 50301 RVA: 0x004844D9 File Offset: 0x004826D9
		// (set) Token: 0x0600C47E RID: 50302 RVA: 0x004844E1 File Offset: 0x004826E1
		public string channel_id { get; set; }

		// Token: 0x170018CE RID: 6350
		// (get) Token: 0x0600C47F RID: 50303 RVA: 0x004844EA File Offset: 0x004826EA
		// (set) Token: 0x0600C480 RID: 50304 RVA: 0x004844F2 File Offset: 0x004826F2
		public string sub_plan { get; set; }

		// Token: 0x170018CF RID: 6351
		// (get) Token: 0x0600C481 RID: 50305 RVA: 0x004844FB File Offset: 0x004826FB
		// (set) Token: 0x0600C482 RID: 50306 RVA: 0x00484503 File Offset: 0x00482703
		public string sub_plan_name { get; set; }

		// Token: 0x170018D0 RID: 6352
		// (get) Token: 0x0600C483 RID: 50307 RVA: 0x0048450C File Offset: 0x0048270C
		// (set) Token: 0x0600C484 RID: 50308 RVA: 0x00484514 File Offset: 0x00482714
		public int months { get; set; }

		// Token: 0x170018D1 RID: 6353
		// (get) Token: 0x0600C485 RID: 50309 RVA: 0x0048451D File Offset: 0x0048271D
		// (set) Token: 0x0600C486 RID: 50310 RVA: 0x00484525 File Offset: 0x00482725
		public int cumulative_months { get; set; }

		// Token: 0x170018D2 RID: 6354
		// (get) Token: 0x0600C487 RID: 50311 RVA: 0x0048452E File Offset: 0x0048272E
		// (set) Token: 0x0600C488 RID: 50312 RVA: 0x00484536 File Offset: 0x00482736
		public string context { get; set; }

		// Token: 0x170018D3 RID: 6355
		// (get) Token: 0x0600C489 RID: 50313 RVA: 0x0048453F File Offset: 0x0048273F
		// (set) Token: 0x0600C48A RID: 50314 RVA: 0x00484547 File Offset: 0x00482747
		public bool is_gift { get; set; }

		// Token: 0x170018D4 RID: 6356
		// (get) Token: 0x0600C48B RID: 50315 RVA: 0x00484550 File Offset: 0x00482750
		// (set) Token: 0x0600C48C RID: 50316 RVA: 0x00484558 File Offset: 0x00482758
		public int multi_month_duration { get; set; }

		// Token: 0x0600C48D RID: 50317 RVA: 0x00484561 File Offset: 0x00482761
		public static PubSubSubscriptionRedemptionMessage Deserialize(string message)
		{
			return JsonConvert.DeserializeObject<PubSubSubscriptionRedemptionMessage>(message);
		}
	}
}
