using System;

namespace PrefabVolumes
{
	// Token: 0x0200192D RID: 6445
	public class PrefabTeleportVolume : PrefabVolumeAbs<PrefabTeleportVolume>
	{
		// Token: 0x1700190B RID: 6411
		// (get) Token: 0x0600C661 RID: 50785 RVA: 0x0001FF61 File Offset: 0x0001E161
		public override PrefabVolumeAbs.EVolumeType VolumeType
		{
			get
			{
				return PrefabVolumeAbs.EVolumeType.Teleport;
			}
		}

		// Token: 0x1700190C RID: 6412
		// (get) Token: 0x0600C662 RID: 50786 RVA: 0x0004AC75 File Offset: 0x00048E75
		public override int SerializedSize
		{
			get
			{
				return 25;
			}
		}
	}
}
