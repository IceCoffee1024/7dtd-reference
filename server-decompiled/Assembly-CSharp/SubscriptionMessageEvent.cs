using System;
using Newtonsoft.Json;

// Token: 0x02000CAC RID: 3244
public class SubscriptionMessageEvent : SubscriptionEventBase
{
	// Token: 0x17000A5E RID: 2654
	// (get) Token: 0x0600630C RID: 25356 RVA: 0x0027344F File Offset: 0x0027164F
	// (set) Token: 0x0600630D RID: 25357 RVA: 0x00273457 File Offset: 0x00271657
	[JsonProperty("cumulative_months")]
	public int CumulativeMonths { get; set; }

	// Token: 0x17000A5F RID: 2655
	// (get) Token: 0x0600630E RID: 25358 RVA: 0x00273460 File Offset: 0x00271660
	// (set) Token: 0x0600630F RID: 25359 RVA: 0x00273468 File Offset: 0x00271668
	[JsonProperty("streak_months")]
	public string StreakMonths { get; set; }

	// Token: 0x17000A60 RID: 2656
	// (get) Token: 0x06006310 RID: 25360 RVA: 0x00273471 File Offset: 0x00271671
	// (set) Token: 0x06006311 RID: 25361 RVA: 0x00273479 File Offset: 0x00271679
	[JsonProperty("duration_months")]
	public string DurationMonths { get; set; } = "";
}
