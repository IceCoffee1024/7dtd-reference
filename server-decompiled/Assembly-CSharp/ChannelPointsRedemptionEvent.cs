using System;
using Newtonsoft.Json;

// Token: 0x02000C9F RID: 3231
public class ChannelPointsRedemptionEvent
{
	// Token: 0x17000A41 RID: 2625
	// (get) Token: 0x060062B8 RID: 25272 RVA: 0x002728E5 File Offset: 0x00270AE5
	// (set) Token: 0x060062B9 RID: 25273 RVA: 0x002728ED File Offset: 0x00270AED
	[JsonProperty("user_id")]
	public string UserId { get; set; } = "";

	// Token: 0x17000A42 RID: 2626
	// (get) Token: 0x060062BA RID: 25274 RVA: 0x002728F6 File Offset: 0x00270AF6
	// (set) Token: 0x060062BB RID: 25275 RVA: 0x002728FE File Offset: 0x00270AFE
	[JsonProperty("user_login")]
	public string UserLogin { get; set; } = "";

	// Token: 0x17000A43 RID: 2627
	// (get) Token: 0x060062BC RID: 25276 RVA: 0x00272907 File Offset: 0x00270B07
	// (set) Token: 0x060062BD RID: 25277 RVA: 0x0027290F File Offset: 0x00270B0F
	[JsonProperty("user_name")]
	public string UserName { get; set; } = "";

	// Token: 0x17000A44 RID: 2628
	// (get) Token: 0x060062BE RID: 25278 RVA: 0x00272918 File Offset: 0x00270B18
	// (set) Token: 0x060062BF RID: 25279 RVA: 0x00272920 File Offset: 0x00270B20
	[JsonProperty("reward")]
	public Reward Reward { get; set; } = new Reward();
}
