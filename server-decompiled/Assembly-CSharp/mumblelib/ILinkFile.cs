using System;
using UnityEngine;

namespace mumblelib
{
	// Token: 0x020016F8 RID: 5880
	public interface ILinkFile : IDisposable
	{
		// Token: 0x17001707 RID: 5895
		// (get) Token: 0x0600B816 RID: 47126
		// (set) Token: 0x0600B815 RID: 47125
		uint UIVersion { get; set; }

		// Token: 0x0600B817 RID: 47127
		void Tick();

		// Token: 0x17001708 RID: 5896
		// (set) Token: 0x0600B818 RID: 47128
		Vector3 AvatarPosition { set; }

		// Token: 0x17001709 RID: 5897
		// (set) Token: 0x0600B819 RID: 47129
		Vector3 AvatarForward { set; }

		// Token: 0x1700170A RID: 5898
		// (set) Token: 0x0600B81A RID: 47130
		Vector3 AvatarTop { set; }

		// Token: 0x1700170B RID: 5899
		// (set) Token: 0x0600B81B RID: 47131
		string Name { set; }

		// Token: 0x1700170C RID: 5900
		// (set) Token: 0x0600B81C RID: 47132
		Vector3 CameraPosition { set; }

		// Token: 0x1700170D RID: 5901
		// (set) Token: 0x0600B81D RID: 47133
		Vector3 CameraForward { set; }

		// Token: 0x1700170E RID: 5902
		// (set) Token: 0x0600B81E RID: 47134
		Vector3 CameraTop { set; }

		// Token: 0x1700170F RID: 5903
		// (set) Token: 0x0600B81F RID: 47135
		string Identity { set; }

		// Token: 0x17001710 RID: 5904
		// (set) Token: 0x0600B820 RID: 47136
		string Context { set; }

		// Token: 0x17001711 RID: 5905
		// (set) Token: 0x0600B821 RID: 47137
		string Description { set; }
	}
}
