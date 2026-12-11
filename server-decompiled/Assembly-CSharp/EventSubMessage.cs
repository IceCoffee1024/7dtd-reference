using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

// Token: 0x02000CA5 RID: 3237
[Serializable]
public class EventSubMessage
{
	// Token: 0x17000A4E RID: 2638
	// (get) Token: 0x060062E5 RID: 25317 RVA: 0x002732C7 File Offset: 0x002714C7
	// (set) Token: 0x060062E6 RID: 25318 RVA: 0x002732CF File Offset: 0x002714CF
	[JsonProperty("metadata")]
	public EventSubMetadata Metadata { get; set; } = new EventSubMetadata();

	// Token: 0x17000A4F RID: 2639
	// (get) Token: 0x060062E7 RID: 25319 RVA: 0x002732D8 File Offset: 0x002714D8
	// (set) Token: 0x060062E8 RID: 25320 RVA: 0x002732E0 File Offset: 0x002714E0
	[JsonProperty("payload")]
	public JObject Payload { get; set; }
}
