using System;
using System.Collections.Generic;

namespace Platform
{
	// Token: 0x02001C05 RID: 7173
	public interface IPlayerInteractionsRecorder
	{
		// Token: 0x0600D5EF RID: 54767
		void Init(IPlatform owner);

		// Token: 0x0600D5F0 RID: 54768
		void RecordPlayerInteraction(PlayerInteraction interaction);

		// Token: 0x0600D5F1 RID: 54769
		void RecordPlayerInteractions(IEnumerable<PlayerInteraction> interactions);

		// Token: 0x0600D5F2 RID: 54770
		void Destroy();
	}
}
