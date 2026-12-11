using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000C7E RID: 3198
public interface ITileEntity : ILockTarget, IHasWorldAddress
{
	// Token: 0x14000086 RID: 134
	// (add) Token: 0x060060AE RID: 24750
	// (remove) Token: 0x060060AF RID: 24751
	event XUiEvent_TileEntityDestroyed Destroyed;

	// Token: 0x170009F0 RID: 2544
	// (get) Token: 0x060060B0 RID: 24752
	List<ITileEntityChangedListener> listeners { get; }

	// Token: 0x060060B1 RID: 24753
	void SetUserAccessing(bool _bUserAccessing);

	// Token: 0x060060B2 RID: 24754
	bool IsUserAccessing();

	// Token: 0x060060B3 RID: 24755
	void SetModified();

	// Token: 0x060060B4 RID: 24756
	Chunk GetChunk();

	// Token: 0x060060B5 RID: 24757
	Vector3i ToWorldPos();

	// Token: 0x060060B6 RID: 24758
	Vector3 ToWorldCenterPos();

	// Token: 0x170009F1 RID: 2545
	// (get) Token: 0x060060B7 RID: 24759
	BlockValue blockValue { get; }

	// Token: 0x170009F2 RID: 2546
	// (get) Token: 0x060060B8 RID: 24760
	// (set) Token: 0x060060B9 RID: 24761
	bool IsRemoving { get; set; }
}
