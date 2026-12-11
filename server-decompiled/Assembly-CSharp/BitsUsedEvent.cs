using System;
using Newtonsoft.Json;

// Token: 0x02000C9E RID: 3230
public class BitsUsedEvent
{
	// Token: 0x17000A39 RID: 2617
	// (get) Token: 0x060062A7 RID: 25255 RVA: 0x00272808 File Offset: 0x00270A08
	// (set) Token: 0x060062A8 RID: 25256 RVA: 0x00272810 File Offset: 0x00270A10
	[JsonProperty("is_anonymous")]
	public bool IsAnonymous { get; set; }

	// Token: 0x17000A3A RID: 2618
	// (get) Token: 0x060062A9 RID: 25257 RVA: 0x00272819 File Offset: 0x00270A19
	// (set) Token: 0x060062AA RID: 25258 RVA: 0x00272821 File Offset: 0x00270A21
	[JsonProperty("user_id")]
	public string UserId { get; set; } = "";

	// Token: 0x17000A3B RID: 2619
	// (get) Token: 0x060062AB RID: 25259 RVA: 0x0027282A File Offset: 0x00270A2A
	// (set) Token: 0x060062AC RID: 25260 RVA: 0x00272832 File Offset: 0x00270A32
	[JsonProperty("user_login")]
	public string UserLogin { get; set; } = "";

	// Token: 0x17000A3C RID: 2620
	// (get) Token: 0x060062AD RID: 25261 RVA: 0x0027283B File Offset: 0x00270A3B
	// (set) Token: 0x060062AE RID: 25262 RVA: 0x00272843 File Offset: 0x00270A43
	[JsonProperty("user_name")]
	public string UserName { get; set; } = "";

	// Token: 0x17000A3D RID: 2621
	// (get) Token: 0x060062AF RID: 25263 RVA: 0x0027284C File Offset: 0x00270A4C
	// (set) Token: 0x060062B0 RID: 25264 RVA: 0x00272854 File Offset: 0x00270A54
	[JsonProperty("broadcaster_user_id")]
	public string BroadcasterUserId { get; set; } = "";

	// Token: 0x17000A3E RID: 2622
	// (get) Token: 0x060062B1 RID: 25265 RVA: 0x0027285D File Offset: 0x00270A5D
	// (set) Token: 0x060062B2 RID: 25266 RVA: 0x00272865 File Offset: 0x00270A65
	[JsonProperty("broadcaster_user_login")]
	public string BroadcasterUserLogin { get; set; } = "";

	// Token: 0x17000A3F RID: 2623
	// (get) Token: 0x060062B3 RID: 25267 RVA: 0x0027286E File Offset: 0x00270A6E
	// (set) Token: 0x060062B4 RID: 25268 RVA: 0x00272876 File Offset: 0x00270A76
	[JsonProperty("broadcaster_user_name")]
	public string BroadcasterUserName { get; set; } = "";

	// Token: 0x17000A40 RID: 2624
	// (get) Token: 0x060062B5 RID: 25269 RVA: 0x0027287F File Offset: 0x00270A7F
	// (set) Token: 0x060062B6 RID: 25270 RVA: 0x00272887 File Offset: 0x00270A87
	[JsonProperty("bits")]
	public int Bits { get; set; }
}
