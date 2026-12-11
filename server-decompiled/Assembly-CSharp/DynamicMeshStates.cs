using System;

// Token: 0x02000372 RID: 882
[Flags]
public enum DynamicMeshStates : short
{
	// Token: 0x04001064 RID: 4196
	None = 0,
	// Token: 0x04001065 RID: 4197
	ThreadUpdating = 1,
	// Token: 0x04001066 RID: 4198
	SaveRequired = 2,
	// Token: 0x04001067 RID: 4199
	LoadRequired = 4,
	// Token: 0x04001068 RID: 4200
	UnloadMark1 = 8,
	// Token: 0x04001069 RID: 4201
	UnloadMark2 = 16,
	// Token: 0x0400106A RID: 4202
	UnloadMark3 = 32,
	// Token: 0x0400106B RID: 4203
	MarkedForDelete = 64,
	// Token: 0x0400106C RID: 4204
	LoadBoosted = 128,
	// Token: 0x0400106D RID: 4205
	MainThreadLoadRequest = 256,
	// Token: 0x0400106E RID: 4206
	FileMissing = 512,
	// Token: 0x0400106F RID: 4207
	Generating = 1024
}
