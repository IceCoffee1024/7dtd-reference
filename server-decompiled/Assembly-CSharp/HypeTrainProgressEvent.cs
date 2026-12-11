using System;
using Newtonsoft.Json;

// Token: 0x02000CA7 RID: 3239
public class HypeTrainProgressEvent
{
	// Token: 0x17000A53 RID: 2643
	// (get) Token: 0x060062F1 RID: 25329 RVA: 0x00273358 File Offset: 0x00271558
	// (set) Token: 0x060062F2 RID: 25330 RVA: 0x00273360 File Offset: 0x00271560
	[JsonProperty("level")]
	public int Level { get; set; }
}
