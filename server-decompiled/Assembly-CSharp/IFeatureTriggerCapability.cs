using System;
using System.Collections.Generic;

// Token: 0x0200016F RID: 367
public interface IFeatureTriggerCapability
{
	// Token: 0x170000CF RID: 207
	// (get) Token: 0x06000A92 RID: 2706
	IFeatureTriggerCapability.ETriggerRole TriggerRole { get; }

	// Token: 0x06000A93 RID: 2707
	void OnBlockTriggered(EntityPlayer _player, Vector3i _blockPos, BlockValue _blockValue, List<BlockChangeInfo> _blockChanges, BlockTrigger _triggeredBy);

	// Token: 0x02000170 RID: 368
	[Flags]
	public enum ETriggerRole
	{
		// Token: 0x04000A29 RID: 2601
		None = 0,
		// Token: 0x04000A2A RID: 2602
		TriggeredBy = 1,
		// Token: 0x04000A2B RID: 2603
		Source = 2,
		// Token: 0x04000A2C RID: 2604
		Both = 3
	}
}
