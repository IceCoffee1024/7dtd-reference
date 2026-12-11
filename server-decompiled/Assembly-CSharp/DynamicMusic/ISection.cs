using System;
using MusicUtils.Enums;

namespace DynamicMusic
{
	// Token: 0x02001AF1 RID: 6897
	public interface ISection : IPlayable, IFadeable, ICleanable
	{
		// Token: 0x17001A27 RID: 6695
		// (get) Token: 0x0600CFD9 RID: 53209
		bool IsInitialized { get; }

		// Token: 0x17001A28 RID: 6696
		// (get) Token: 0x0600CFDA RID: 53210
		// (set) Token: 0x0600CFDB RID: 53211
		SectionType Sect { get; set; }
	}
}
