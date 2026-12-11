using System;

namespace PrefabVolumes
{
	// Token: 0x0200192F RID: 6447
	public class PrefabWallVolume : PrefabVolumeAbs<PrefabWallVolume>
	{
		// Token: 0x1700190F RID: 6415
		// (get) Token: 0x0600C667 RID: 50791 RVA: 0x0004700E File Offset: 0x0004520E
		public override PrefabVolumeAbs.EVolumeType VolumeType
		{
			get
			{
				return PrefabVolumeAbs.EVolumeType.Wall;
			}
		}

		// Token: 0x17001910 RID: 6416
		// (get) Token: 0x0600C668 RID: 50792 RVA: 0x0004AC75 File Offset: 0x00048E75
		public override int SerializedSize
		{
			get
			{
				return 25;
			}
		}
	}
}
