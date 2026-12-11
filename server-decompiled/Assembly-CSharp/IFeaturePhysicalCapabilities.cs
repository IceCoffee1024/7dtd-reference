using System;

// Token: 0x02000171 RID: 369
public interface IFeaturePhysicalCapabilities
{
	// Token: 0x06000A94 RID: 2708
	bool IsMovementBlocked(Vector3i _blockPos, BlockValue _blockValue, BlockFace _face);

	// Token: 0x06000A95 RID: 2709
	bool IsMovementBlocked(Vector3i _blockPos, BlockValue _blockValue, BlockFaceFlag _sides);

	// Token: 0x06000A96 RID: 2710
	bool IsSeeThrough(Vector3i _blockPos, BlockValue _blockValue);

	// Token: 0x06000A97 RID: 2711
	float GetStepHeight(Vector3i _blockPos, BlockValue _blockValue, BlockFace crossingFace);
}
