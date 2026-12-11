using System;
using Newtonsoft.Json;

// Token: 0x02000CAA RID: 3242
public class SubscriptionEventBase
{
	// Token: 0x17000A58 RID: 2648
	// (get) Token: 0x060062FE RID: 25342 RVA: 0x002733B5 File Offset: 0x002715B5
	// (set) Token: 0x060062FF RID: 25343 RVA: 0x002733BD File Offset: 0x002715BD
	[JsonProperty("user_id")]
	public string UserId { get; set; } = "";

	// Token: 0x17000A59 RID: 2649
	// (get) Token: 0x06006300 RID: 25344 RVA: 0x002733C6 File Offset: 0x002715C6
	// (set) Token: 0x06006301 RID: 25345 RVA: 0x002733CE File Offset: 0x002715CE
	[JsonProperty("user_login")]
	public string UserLogin { get; set; } = "";

	// Token: 0x17000A5A RID: 2650
	// (get) Token: 0x06006302 RID: 25346 RVA: 0x002733D7 File Offset: 0x002715D7
	// (set) Token: 0x06006303 RID: 25347 RVA: 0x002733DF File Offset: 0x002715DF
	[JsonProperty("user_name")]
	public string UserName { get; set; } = "";

	// Token: 0x17000A5B RID: 2651
	// (get) Token: 0x06006304 RID: 25348 RVA: 0x002733E8 File Offset: 0x002715E8
	// (set) Token: 0x06006305 RID: 25349 RVA: 0x002733F0 File Offset: 0x002715F0
	[JsonProperty("tier")]
	public string Tier { get; set; } = "";
}
