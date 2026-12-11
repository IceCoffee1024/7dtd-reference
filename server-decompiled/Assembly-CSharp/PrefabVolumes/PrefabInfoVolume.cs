using System;

namespace PrefabVolumes
{
	// Token: 0x0200192E RID: 6446
	public class PrefabInfoVolume : PrefabVolumeAbs<PrefabInfoVolume>
	{
		// Token: 0x1700190D RID: 6413
		// (get) Token: 0x0600C664 RID: 50788 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
		public override PrefabVolumeAbs.EVolumeType VolumeType
		{
			get
			{
				return PrefabVolumeAbs.EVolumeType.Info;
			}
		}

		// Token: 0x1700190E RID: 6414
		// (get) Token: 0x0600C665 RID: 50789 RVA: 0x0004AC75 File Offset: 0x00048E75
		public override int SerializedSize
		{
			get
			{
				return 25;
			}
		}
	}
}
