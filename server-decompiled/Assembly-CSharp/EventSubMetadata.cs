using System;
using Newtonsoft.Json;

// Token: 0x02000CA6 RID: 3238
[Serializable]
public class EventSubMetadata
{
	// Token: 0x17000A50 RID: 2640
	// (get) Token: 0x060062EA RID: 25322 RVA: 0x002732FC File Offset: 0x002714FC
	// (set) Token: 0x060062EB RID: 25323 RVA: 0x00273304 File Offset: 0x00271504
	[JsonProperty("message_id")]
	public string MessageId { get; set; } = string.Empty;

	// Token: 0x17000A51 RID: 2641
	// (get) Token: 0x060062EC RID: 25324 RVA: 0x0027330D File Offset: 0x0027150D
	// (set) Token: 0x060062ED RID: 25325 RVA: 0x00273315 File Offset: 0x00271515
	[JsonProperty("message_type")]
	public string MessageType { get; set; } = string.Empty;

	// Token: 0x17000A52 RID: 2642
	// (get) Token: 0x060062EE RID: 25326 RVA: 0x0027331E File Offset: 0x0027151E
	// (set) Token: 0x060062EF RID: 25327 RVA: 0x00273326 File Offset: 0x00271526
	[JsonProperty("message_timestamp")]
	public string MessageTimestamp { get; set; } = string.Empty;
}
