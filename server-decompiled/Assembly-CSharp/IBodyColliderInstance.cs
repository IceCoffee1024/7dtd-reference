using System;
using UnityEngine;

// Token: 0x0200090E RID: 2318
public interface IBodyColliderInstance
{
	// Token: 0x17000723 RID: 1827
	// (get) Token: 0x0600428B RID: 17035
	Transform Transform { get; }

	// Token: 0x17000724 RID: 1828
	// (set) Token: 0x0600428C RID: 17036
	EnumColliderMode ColliderMode { set; }

	// Token: 0x17000725 RID: 1829
	// (get) Token: 0x0600428D RID: 17037
	PhysicsBodyColliderConfiguration Config { get; }
}
