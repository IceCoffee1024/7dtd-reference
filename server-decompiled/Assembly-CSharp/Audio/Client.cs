using System;
using UnityEngine;

namespace Audio
{
	// Token: 0x02001B94 RID: 7060
	public class Client : IDisposable
	{
		// Token: 0x0600D36D RID: 54125 RVA: 0x004CC104 File Offset: 0x004CA304
		public Client(int _entityId)
		{
			this.entityId = _entityId;
		}

		// Token: 0x0600D36E RID: 54126 RVA: 0x000027FC File Offset: 0x000009FC
		public void Dispose()
		{
		}

		// Token: 0x0600D36F RID: 54127 RVA: 0x004CC114 File Offset: 0x004CA314
		public void Play(int playOnEntityId, string soundGroupName, float occlusion, float volumeScale = 1f)
		{
			NetPackageAudio netPackageAudio = NetPackageManager.GetPackage<NetPackageAudio>().Setup(playOnEntityId, soundGroupName, occlusion, true, false, volumeScale);
			SingletonMonoBehaviour<ConnectionManager>.Instance.SendPackage(netPackageAudio, false, this.entityId, -1, -1, null, 192, false);
		}

		// Token: 0x0600D370 RID: 54128 RVA: 0x004CC158 File Offset: 0x004CA358
		public void Play(Vector3 position, string soundGroupName, float occlusion, int entityId = -1, float volumeScale = 1f)
		{
			NetPackageAudio netPackageAudio = NetPackageManager.GetPackage<NetPackageAudio>().Setup(position, soundGroupName, occlusion, true, entityId, volumeScale);
			SingletonMonoBehaviour<ConnectionManager>.Instance.SendPackage(netPackageAudio, false, this.entityId, -1, -1, null, 192, false);
		}

		// Token: 0x0600D371 RID: 54129 RVA: 0x004CC19C File Offset: 0x004CA39C
		public void Stop(int stopOnEntityId, string soundGroupName)
		{
			NetPackageAudio netPackageAudio = NetPackageManager.GetPackage<NetPackageAudio>().Setup(stopOnEntityId, soundGroupName, 0f, false, false, 1f);
			SingletonMonoBehaviour<ConnectionManager>.Instance.SendPackage(netPackageAudio, false, this.entityId, -1, -1, null, 192, false);
		}

		// Token: 0x0600D372 RID: 54130 RVA: 0x004CC1E8 File Offset: 0x004CA3E8
		public void Stop(Vector3 position, string soundGroupName)
		{
			NetPackageAudio netPackageAudio = NetPackageManager.GetPackage<NetPackageAudio>().Setup(position, soundGroupName, 0f, false, -1, 1f);
			SingletonMonoBehaviour<ConnectionManager>.Instance.SendPackage(netPackageAudio, false, this.entityId, -1, -1, null, 192, false);
		}

		// Token: 0x0400A103 RID: 41219
		public int entityId;
	}
}
