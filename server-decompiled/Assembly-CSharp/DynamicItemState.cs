using System;

// Token: 0x0200037E RID: 894
public enum DynamicItemState : byte
{
	// Token: 0x040010E0 RID: 4320
	Waiting,
	// Token: 0x040010E1 RID: 4321
	UpdateRequired,
	// Token: 0x040010E2 RID: 4322
	Empty,
	// Token: 0x040010E3 RID: 4323
	LoadRequested,
	// Token: 0x040010E4 RID: 4324
	Loading,
	// Token: 0x040010E5 RID: 4325
	Loaded,
	// Token: 0x040010E6 RID: 4326
	ReadyToDelete,
	// Token: 0x040010E7 RID: 4327
	Invalid
}
