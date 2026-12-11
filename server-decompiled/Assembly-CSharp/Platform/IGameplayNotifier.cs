using System;

namespace Platform
{
	// Token: 0x02001BDB RID: 7131
	public interface IGameplayNotifier
	{
		// Token: 0x0600D4FA RID: 54522
		void Init(IPlatform platform);

		// Token: 0x0600D4FB RID: 54523
		void GameplayStart(bool isOnlineMultiplayer, bool isCrossplayEnabled);

		// Token: 0x0600D4FC RID: 54524
		void EndOnlineMultiplayer();

		// Token: 0x0600D4FD RID: 54525
		void GameplayEnd();
	}
}
