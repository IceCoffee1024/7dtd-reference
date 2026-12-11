using System;

namespace DynamicMusic
{
	// Token: 0x02001AEE RID: 6894
	public interface IPlayable
	{
		// Token: 0x17001A21 RID: 6689
		// (get) Token: 0x0600CFCD RID: 53197
		// (set) Token: 0x0600CFCC RID: 53196
		float Volume { get; set; }

		// Token: 0x17001A22 RID: 6690
		// (get) Token: 0x0600CFCE RID: 53198
		bool IsDone { get; }

		// Token: 0x17001A23 RID: 6691
		// (get) Token: 0x0600CFCF RID: 53199
		bool IsPaused { get; }

		// Token: 0x17001A24 RID: 6692
		// (get) Token: 0x0600CFD0 RID: 53200
		bool IsPlaying { get; }

		// Token: 0x17001A25 RID: 6693
		// (get) Token: 0x0600CFD1 RID: 53201
		bool IsReady { get; }

		// Token: 0x0600CFD2 RID: 53202
		void Init();

		// Token: 0x0600CFD3 RID: 53203
		void Play();

		// Token: 0x0600CFD4 RID: 53204
		void Pause();

		// Token: 0x0600CFD5 RID: 53205
		void UnPause();

		// Token: 0x0600CFD6 RID: 53206
		void Stop();
	}
}
