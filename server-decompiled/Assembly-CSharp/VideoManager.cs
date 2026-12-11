using System;
using System.Collections.Generic;

// Token: 0x02000CC9 RID: 3273
public class VideoManager
{
	// Token: 0x06006402 RID: 25602 RVA: 0x0027806A File Offset: 0x0027626A
	public static void Init()
	{
		VideoManager.initialized = true;
		VideoManager.videos = new Dictionary<string, VideoData>();
	}

	// Token: 0x06006403 RID: 25603 RVA: 0x0027807C File Offset: 0x0027627C
	public static void AddVideo(VideoData data)
	{
		if (!VideoManager.initialized)
		{
			VideoManager.Init();
		}
		if (!VideoManager.videos.ContainsKey(data.name))
		{
			VideoManager.videos.Add(data.name, data);
			return;
		}
		VideoManager.videos[data.name] = data;
	}

	// Token: 0x06006404 RID: 25604 RVA: 0x002780CC File Offset: 0x002762CC
	public static VideoData GetVideoData(string id)
	{
		VideoData videoData;
		if (VideoManager.videos.TryGetValue(id, out videoData))
		{
			return videoData;
		}
		return null;
	}

	// Token: 0x04004E0D RID: 19981
	public static Dictionary<string, VideoData> videos;

	// Token: 0x04004E0E RID: 19982
	[PublicizedFrom(EAccessModifier.Private)]
	public static bool initialized;
}
