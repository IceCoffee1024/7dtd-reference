using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000122 RID: 290
[Preserve]
public class BlockHay : Block
{
	// Token: 0x060007A4 RID: 1956 RVA: 0x00036153 File Offset: 0x00034353
	public BlockHay()
	{
		this.IsCheckCollideWithEntity = true;
	}

	// Token: 0x060007A5 RID: 1957 RVA: 0x00036164 File Offset: 0x00034364
	public override void GetCollisionAABB(BlockValue _blockValue, int _x, int _y, int _z, float _distortedY, List<Bounds> _result)
	{
		float num = 0.0625f;
		_result.Add(BoundsUtils.BoundsForMinMax((float)_x + num, (float)_y, (float)_z + num, (float)(_x + 1) - num, (float)(_y + 1) - num, (float)(_z + 1) - num));
	}

	// Token: 0x060007A6 RID: 1958 RVA: 0x0003553F File Offset: 0x0003373F
	public override IList<Bounds> GetClipBoundsList(BlockValue _blockValue, Vector3 _blockPos)
	{
		Block.staticList_IntersectRayWithBlockList.Clear();
		this.GetCollisionAABB(_blockValue, (int)_blockPos.x, (int)_blockPos.y, (int)_blockPos.z, 0f, Block.staticList_IntersectRayWithBlockList);
		return Block.staticList_IntersectRayWithBlockList;
	}

	// Token: 0x060007A7 RID: 1959 RVA: 0x000361A1 File Offset: 0x000343A1
	public override bool OnEntityCollidedWithBlock(WorldBase _world, Vector3i _blockPos, BlockValue _blockValue, Entity _e)
	{
		_e.fallDistance = Mathf.Max(_e.fallDistance - 5f, 0f);
		return true;
	}
}
