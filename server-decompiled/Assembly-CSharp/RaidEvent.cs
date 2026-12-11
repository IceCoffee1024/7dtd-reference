using System;
using Newtonsoft.Json;

// Token: 0x02000CA8 RID: 3240
public class RaidEvent
{
	// Token: 0x17000A54 RID: 2644
	// (get) Token: 0x060062F4 RID: 25332 RVA: 0x00273369 File Offset: 0x00271569
	// (set) Token: 0x060062F5 RID: 25333 RVA: 0x00273371 File Offset: 0x00271571
	[JsonProperty("from_broadcaster_user_id")]
	public string RaiderID { get; set; }

	// Token: 0x17000A55 RID: 2645
	// (get) Token: 0x060062F6 RID: 25334 RVA: 0x0027337A File Offset: 0x0027157A
	// (set) Token: 0x060062F7 RID: 25335 RVA: 0x00273382 File Offset: 0x00271582
	[JsonProperty("from_broadcaster_user_login")]
	public string RaiderUserName { get; set; }

	// Token: 0x17000A56 RID: 2646
	// (get) Token: 0x060062F8 RID: 25336 RVA: 0x0027338B File Offset: 0x0027158B
	// (set) Token: 0x060062F9 RID: 25337 RVA: 0x00273393 File Offset: 0x00271593
	[JsonProperty("viewers")]
	public int viewerCount { get; set; }
}
