using System;
using Newtonsoft.Json;

namespace Twitch.PubSub
{
	// Token: 0x020018ED RID: 6381
	public class PubSubGoalMessage : BasePubSubMessage
	{
		// Token: 0x170018BE RID: 6334
		// (get) Token: 0x0600C457 RID: 50263 RVA: 0x004843B1 File Offset: 0x004825B1
		// (set) Token: 0x0600C458 RID: 50264 RVA: 0x004843B9 File Offset: 0x004825B9
		public new string type { get; set; }

		// Token: 0x170018BF RID: 6335
		// (get) Token: 0x0600C459 RID: 50265 RVA: 0x004843C2 File Offset: 0x004825C2
		public string TheType
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x170018C0 RID: 6336
		// (get) Token: 0x0600C45A RID: 50266 RVA: 0x004843CA File Offset: 0x004825CA
		// (set) Token: 0x0600C45B RID: 50267 RVA: 0x004843D2 File Offset: 0x004825D2
		public PubSubGoalMessage.GoalData data { get; set; }

		// Token: 0x0600C45C RID: 50268 RVA: 0x004843DB File Offset: 0x004825DB
		public static PubSubGoalMessage Deserialize(string message)
		{
			return JsonConvert.DeserializeObject<PubSubGoalMessage>(message);
		}

		// Token: 0x020018EE RID: 6382
		public class GoalData
		{
			// Token: 0x170018C1 RID: 6337
			// (get) Token: 0x0600C45E RID: 50270 RVA: 0x004843E3 File Offset: 0x004825E3
			// (set) Token: 0x0600C45F RID: 50271 RVA: 0x004843EB File Offset: 0x004825EB
			public PubSubGoalMessage.Goal goal { get; set; }
		}

		// Token: 0x020018EF RID: 6383
		public class Goal
		{
			// Token: 0x170018C2 RID: 6338
			// (get) Token: 0x0600C461 RID: 50273 RVA: 0x004843F4 File Offset: 0x004825F4
			// (set) Token: 0x0600C462 RID: 50274 RVA: 0x004843FC File Offset: 0x004825FC
			public string contributionType { get; set; }

			// Token: 0x170018C3 RID: 6339
			// (get) Token: 0x0600C463 RID: 50275 RVA: 0x00484405 File Offset: 0x00482605
			// (set) Token: 0x0600C464 RID: 50276 RVA: 0x0048440D File Offset: 0x0048260D
			public string state { get; set; }

			// Token: 0x170018C4 RID: 6340
			// (get) Token: 0x0600C465 RID: 50277 RVA: 0x00484416 File Offset: 0x00482616
			// (set) Token: 0x0600C466 RID: 50278 RVA: 0x0048441E File Offset: 0x0048261E
			public int currentContributions { get; set; }

			// Token: 0x170018C5 RID: 6341
			// (get) Token: 0x0600C467 RID: 50279 RVA: 0x00484427 File Offset: 0x00482627
			// (set) Token: 0x0600C468 RID: 50280 RVA: 0x0048442F File Offset: 0x0048262F
			public int targetContributions { get; set; }
		}
	}
}
