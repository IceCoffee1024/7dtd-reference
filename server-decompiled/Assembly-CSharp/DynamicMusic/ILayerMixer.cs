using System;
using System.Collections;
using MusicUtils.Enums;

namespace DynamicMusic
{
	// Token: 0x02001AE5 RID: 6885
	public interface ILayerMixer
	{
		// Token: 0x17001A1E RID: 6686
		// (get) Token: 0x0600CFC2 RID: 53186
		// (set) Token: 0x0600CFC3 RID: 53187
		SectionType Sect { get; set; }

		// Token: 0x17001A1F RID: 6687
		float this[int _idx] { get; }

		// Token: 0x0600CFC5 RID: 53189
		IEnumerator Load();

		// Token: 0x0600CFC6 RID: 53190
		void Unload();
	}
}
