using System;

// Token: 0x02000BBA RID: 3002
[Flags]
public enum ChunkProtectionLevel
{
	// Token: 0x04004602 RID: 17922
	None = 0,
	// Token: 0x04004603 RID: 17923
	NearOfflinePlayer = 1,
	// Token: 0x04004604 RID: 17924
	NearBedroll = 2,
	// Token: 0x04004605 RID: 17925
	NearSupplyCrate = 4,
	// Token: 0x04004606 RID: 17926
	NearQuestObjective = 8,
	// Token: 0x04004607 RID: 17927
	NearDroppedBackpack = 16,
	// Token: 0x04004608 RID: 17928
	NearVehicle = 32,
	// Token: 0x04004609 RID: 17929
	NearLandClaim = 64,
	// Token: 0x0400460A RID: 17930
	OfflinePlayer = 128,
	// Token: 0x0400460B RID: 17931
	Bedroll = 256,
	// Token: 0x0400460C RID: 17932
	SupplyCrate = 512,
	// Token: 0x0400460D RID: 17933
	QuestObjective = 1024,
	// Token: 0x0400460E RID: 17934
	DroppedBackpack = 2048,
	// Token: 0x0400460F RID: 17935
	Trader = 4096,
	// Token: 0x04004610 RID: 17936
	Drone = 8192,
	// Token: 0x04004611 RID: 17937
	Vehicle = 16384,
	// Token: 0x04004612 RID: 17938
	LandClaim = 32768,
	// Token: 0x04004613 RID: 17939
	CurrentlySynced = 65536,
	// Token: 0x04004614 RID: 17940
	All = -1
}
