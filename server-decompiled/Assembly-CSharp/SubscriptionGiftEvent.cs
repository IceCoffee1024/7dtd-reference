using System;
using Newtonsoft.Json;

// Token: 0x02000CAB RID: 3243
public class SubscriptionGiftEvent : SubscriptionEventBase
{
	// Token: 0x17000A5C RID: 2652
	// (get) Token: 0x06006307 RID: 25351 RVA: 0x0027342D File Offset: 0x0027162D
	// (set) Token: 0x06006308 RID: 25352 RVA: 0x00273435 File Offset: 0x00271635
	[JsonProperty("is_anonymous")]
	public bool IsAnonymous { get; set; }

	// Token: 0x17000A5D RID: 2653
	// (get) Token: 0x06006309 RID: 25353 RVA: 0x0027343E File Offset: 0x0027163E
	// (set) Token: 0x0600630A RID: 25354 RVA: 0x00273446 File Offset: 0x00271646
	[JsonProperty("total")]
	public int Total { get; set; }
}
