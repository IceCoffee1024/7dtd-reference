using System;
using Newtonsoft.Json;

// Token: 0x02000CA0 RID: 3232
public class Reward
{
	// Token: 0x17000A45 RID: 2629
	// (get) Token: 0x060062C1 RID: 25281 RVA: 0x0027295D File Offset: 0x00270B5D
	// (set) Token: 0x060062C2 RID: 25282 RVA: 0x00272965 File Offset: 0x00270B65
	[JsonProperty("id")]
	public string Id { get; set; } = "";

	// Token: 0x17000A46 RID: 2630
	// (get) Token: 0x060062C3 RID: 25283 RVA: 0x0027296E File Offset: 0x00270B6E
	// (set) Token: 0x060062C4 RID: 25284 RVA: 0x00272976 File Offset: 0x00270B76
	[JsonProperty("title")]
	public string Title { get; set; } = "";

	// Token: 0x17000A47 RID: 2631
	// (get) Token: 0x060062C5 RID: 25285 RVA: 0x0027297F File Offset: 0x00270B7F
	// (set) Token: 0x060062C6 RID: 25286 RVA: 0x00272987 File Offset: 0x00270B87
	[JsonProperty("cost")]
	public int Cost { get; set; }
}
