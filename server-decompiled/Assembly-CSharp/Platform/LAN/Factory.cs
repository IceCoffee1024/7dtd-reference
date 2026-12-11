using System;
using UnityEngine.Scripting;

namespace Platform.LAN
{
	// Token: 0x02001D44 RID: 7492
	[Preserve]
	[PlatformFactory(EPlatformIdentifier.LAN)]
	public class Factory : AbsPlatform
	{
		// Token: 0x0600DE08 RID: 56840 RVA: 0x004F00ED File Offset: 0x004EE2ED
		public override void CreateInstances()
		{
			if (!base.AsServerOnly)
			{
				throw new NotSupportedException("This platform can only be used as a server platform.");
			}
			base.ServerListAnnouncer = new LANMasterServerAnnouncer();
		}
	}
}
