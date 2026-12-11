using System;

// Token: 0x02000C81 RID: 3201
public enum TileEntityType : byte
{
	// Token: 0x04004C1A RID: 19482
	None,
	// Token: 0x04004C1B RID: 19483
	Collector = 3,
	// Token: 0x04004C1C RID: 19484
	VendingMachine = 7,
	// Token: 0x04004C1D RID: 19485
	Forge,
	// Token: 0x04004C1E RID: 19486
	Campfire,
	// Token: 0x04004C1F RID: 19487
	Workstation = 12,
	// Token: 0x04004C20 RID: 19488
	Powered = 15,
	// Token: 0x04004C21 RID: 19489
	PowerSource,
	// Token: 0x04004C22 RID: 19490
	PowerRangeTrap,
	// Token: 0x04004C23 RID: 19491
	Light,
	// Token: 0x04004C24 RID: 19492
	Trigger,
	// Token: 0x04004C25 RID: 19493
	Sleeper,
	// Token: 0x04004C26 RID: 19494
	PowerMeleeTrap,
	// Token: 0x04004C27 RID: 19495
	Composite = 25,
	// Token: 0x04004C28 RID: 19496
	Taskboard = 27,
	// Token: 0x04004C29 RID: 19497
	LandClaim = 4,
	// Token: 0x04004C2A RID: 19498
	Loot,
	// Token: 0x04004C2B RID: 19499
	Trader,
	// Token: 0x04004C2C RID: 19500
	SecureLoot = 10,
	// Token: 0x04004C2D RID: 19501
	SecureDoor,
	// Token: 0x04004C2E RID: 19502
	Sign = 13,
	// Token: 0x04004C2F RID: 19503
	GoreBlock,
	// Token: 0x04004C30 RID: 19504
	SecureLootSigned = 22
}
