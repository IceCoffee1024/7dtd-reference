using System;
using Newtonsoft.Json;

// Token: 0x02000CA9 RID: 3241
public class SubscriptionEvent : SubscriptionEventBase
{
	// Token: 0x17000A57 RID: 2647
	// (get) Token: 0x060062FB RID: 25339 RVA: 0x0027339C File Offset: 0x0027159C
	// (set) Token: 0x060062FC RID: 25340 RVA: 0x002733A4 File Offset: 0x002715A4
	[JsonProperty("is_gift")]
	public bool IsGift { get; set; }
}
