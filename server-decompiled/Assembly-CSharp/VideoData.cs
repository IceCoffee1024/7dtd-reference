using System;
using System.Collections.Generic;

// Token: 0x02000CC7 RID: 3271
public class VideoData
{
	// Token: 0x06006401 RID: 25601 RVA: 0x00278057 File Offset: 0x00276257
	public VideoData()
	{
		this.subtitles = new List<VideoSubtitle>();
	}

	// Token: 0x04004E06 RID: 19974
	public string name;

	// Token: 0x04004E07 RID: 19975
	public string url;

	// Token: 0x04004E08 RID: 19976
	public float defaultSubtitleDuration;

	// Token: 0x04004E09 RID: 19977
	public List<VideoSubtitle> subtitles;
}
