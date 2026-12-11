using System;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x0200015C RID: 348
[Preserve]
public class BlockTNT : Block
{
	// Token: 0x06000999 RID: 2457 RVA: 0x0004207B File Offset: 0x0004027B
	public override void Init()
	{
		base.Init();
		this.explosion = new ExplosionData(base.Properties, null);
	}

	// Token: 0x0600099A RID: 2458 RVA: 0x00042098 File Offset: 0x00040298
	public override int OnBlockDamaged(WorldBase _world, BlockValueRef _bvRef, BlockValue _blockValue, int _damagePoints, int _entityId, ItemActionAttack.AttackHitInfo _attackHitInfo, bool _bUseHarvestTool, bool _bBypassMaxDamage, int _recDepth = 0)
	{
		if (_world.GetGameRandom().RandomFloat <= (float)_damagePoints / (float)_blockValue.Block.MaxDamage)
		{
			this.explode(_world, _bvRef, _entityId, 0.1f);
		}
		ChunkCluster chunkCache = _world.ChunkCache;
		if (chunkCache != null)
		{
			chunkCache.InvokeOnBlockDamagedDelegates(_bvRef, _blockValue, _damagePoints, _entityId);
		}
		return _blockValue.damage;
	}

	// Token: 0x0600099B RID: 2459 RVA: 0x000420EE File Offset: 0x000402EE
	public override Block.DestroyedResult OnBlockDestroyedByExplosion(WorldBase _world, BlockValueRef _pos, BlockValue _blockValue, int _playerIdx)
	{
		base.OnBlockDestroyedByExplosion(_world, _pos, _blockValue, _playerIdx);
		this.explode(_world, _pos, _playerIdx, _world.GetGameRandom().RandomFloat * 0.5f + 0.3f);
		return Block.DestroyedResult.Remove;
	}

	// Token: 0x0600099C RID: 2460 RVA: 0x00042120 File Offset: 0x00040320
	[PublicizedFrom(EAccessModifier.Private)]
	public void explode(WorldBase _world, BlockValueRef _bvRef, int _entityId, float _delay)
	{
		Vector3 vector = _bvRef.ToVector3Center(_world);
		_world.GetGameManager().ExplosionServer(vector, _bvRef, Quaternion.identity, this.explosion, _entityId, _delay, true, null);
	}

	// Token: 0x040009DA RID: 2522
	[PublicizedFrom(EAccessModifier.Private)]
	public ExplosionData explosion;
}
