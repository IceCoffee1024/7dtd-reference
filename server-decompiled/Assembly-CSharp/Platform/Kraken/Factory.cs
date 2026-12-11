using System;
using UnityEngine.Scripting;

namespace Platform.Kraken
{
	// Token: 0x02001D51 RID: 7505
	[Preserve]
	[PlatformFactory(EPlatformIdentifier.Kraken)]
	public class Factory : AbsPlatform
	{
		// Token: 0x0600DE50 RID: 56912 RVA: 0x004F0DAB File Offset: 0x004EEFAB
		public override void CreateInstances()
		{
			if (GameManager.IsDedicatedServer)
			{
				return;
			}
			base.Api = new Api();
			base.User = new User();
		}
	}
}
