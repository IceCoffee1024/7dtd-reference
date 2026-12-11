using System;

// Token: 0x020004CB RID: 1227
public enum RespawnProgress : byte
{
	// Token: 0x04001CBC RID: 7356
	Done,
	// Token: 0x04001CBD RID: 7357
	WaitingForVideoToPlay,
	// Token: 0x04001CBE RID: 7358
	WaitingForRespawnTime,
	// Token: 0x04001CBF RID: 7359
	WaitingForSpawnWindowToOpen,
	// Token: 0x04001CC0 RID: 7360
	WaitingForSpawnWindowToClose,
	// Token: 0x04001CC1 RID: 7361
	WaitingForSpawnPointSelection,
	// Token: 0x04001CC2 RID: 7362
	WaitingForSpawnChunk,
	// Token: 0x04001CC3 RID: 7363
	RetryingRespawn,
	// Token: 0x04001CC4 RID: 7364
	WaitingForCollider,
	// Token: 0x04001CC5 RID: 7365
	WaitingForUI,
	// Token: 0x04001CC6 RID: 7366
	WaitingForWorld
}
