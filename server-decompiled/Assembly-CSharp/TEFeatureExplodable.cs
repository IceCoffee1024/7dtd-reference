using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x0200017D RID: 381
[Preserve]
public class TEFeatureExplodable : TEFeatureAbs, IFeatureTriggerCapability
{
	// Token: 0x170000DE RID: 222
	// (get) Token: 0x06000B34 RID: 2868 RVA: 0x0001FF61 File Offset: 0x0001E161
	public IFeatureTriggerCapability.ETriggerRole TriggerRole
	{
		get
		{
			return IFeatureTriggerCapability.ETriggerRole.TriggeredBy;
		}
	}

	// Token: 0x06000B35 RID: 2869 RVA: 0x00047C8C File Offset: 0x00045E8C
	public override void Init(TileEntityComposite _parent, TileEntityFeatureData _featureData)
	{
		base.Init(_parent, _featureData);
		DynamicProperties props = _featureData.Props;
		this.explosionData = new ExplosionData(props, null);
		if (this.explosionData.ParticleIndex == 0)
		{
			Log.Error("Block with name " + base.Parent.TeData.Block.GetBlockName() + " has feature TEFeatureExplodable but no property ParticleIndex");
		}
	}

	// Token: 0x06000B36 RID: 2870 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void CopyFromInternal(TileEntityComposite _other)
	{
	}

	// Token: 0x06000B37 RID: 2871 RVA: 0x00047CEB File Offset: 0x00045EEB
	public void OnBlockTriggered(EntityPlayer _player, Vector3i _blockPos, BlockValue _blockValue, List<BlockChangeInfo> _blockChanges, BlockTrigger _triggeredBy)
	{
		this.Explode(_blockPos, _blockValue);
	}

	// Token: 0x06000B38 RID: 2872 RVA: 0x00047CF5 File Offset: 0x00045EF5
	public override void OnAdded(Vector3i _blockPos, BlockValue _blockValue)
	{
		base.OnAdded(_blockPos, _blockValue);
		_blockValue.rotation = (byte)(GameManager.Instance.World.GetGameRandom().RandomFloat * 4f);
	}

	// Token: 0x06000B39 RID: 2873 RVA: 0x00047D21 File Offset: 0x00045F21
	public override void OnBlockStartsToFall(Vector3i _blockPos, BlockValue _blockValue)
	{
		base.OnBlockStartsToFall(_blockPos, _blockValue);
		this.Explode(_blockPos, _blockValue);
	}

	// Token: 0x06000B3A RID: 2874 RVA: 0x00047D33 File Offset: 0x00045F33
	public override Block.DestroyedResult OnBlockDestroyedBy(Vector3i _blockPos, BlockValue _blockValue, int _entityId, bool _bUseHarvestTool)
	{
		base.OnBlockDestroyedBy(_blockPos, _blockValue, _entityId, _bUseHarvestTool);
		if (!_bUseHarvestTool)
		{
			this.Explode(_blockPos, _blockValue);
			return Block.DestroyedResult.Remove;
		}
		return Block.DestroyedResult.None;
	}

	// Token: 0x06000B3B RID: 2875 RVA: 0x00047D50 File Offset: 0x00045F50
	public override Block.DestroyedResult OnBlockDestroyedByExplosion(Vector3i _blockPos, BlockValue _blockValue, int _playerThatStartedExpl)
	{
		base.OnBlockDestroyedByExplosion(_blockPos, _blockValue, _playerThatStartedExpl);
		this.Explode(_blockPos, _blockValue);
		return Block.DestroyedResult.Remove;
	}

	// Token: 0x06000B3C RID: 2876 RVA: 0x00047D65 File Offset: 0x00045F65
	public override void Read(PooledBinaryReader _br, StreamModeRead _eStreamMode)
	{
		base.Read(_br, _eStreamMode);
		if (_eStreamMode == StreamModeRead.Persistency)
		{
			_br.ReadUInt16();
		}
	}

	// Token: 0x06000B3D RID: 2877 RVA: 0x00047D79 File Offset: 0x00045F79
	public override void Write(PooledBinaryWriter _bw, StreamModeWrite _eStreamMode)
	{
		base.Write(_bw, _eStreamMode);
		if (_eStreamMode == StreamModeWrite.Persistency)
		{
			_bw.Write(1);
		}
	}

	// Token: 0x06000B3E RID: 2878 RVA: 0x00047D90 File Offset: 0x00045F90
	[PublicizedFrom(EAccessModifier.Private)]
	public void Explode(Vector3i _blockPos, BlockValue _blockValue)
	{
		if (_blockValue.Block == null)
		{
			return;
		}
		Vector3 vector = _blockPos.ToVector3();
		Quaternion quaternion = Quaternion.identity;
		BlockEntityData blockEntity = GameManager.Instance.World.ChunkCache.GetBlockEntity(_blockPos);
		if (blockEntity != null && blockEntity.transform)
		{
			vector = blockEntity.transform.position + Origin.position;
			quaternion = blockEntity.transform.rotation;
		}
		GameManager.Instance.ExplosionServer(vector, _blockPos, quaternion, this.explosionData, -1, 0.1f, false, null);
	}

	// Token: 0x04000A7F RID: 2687
	[PublicizedFrom(EAccessModifier.Private)]
	public const int Version = 1;

	// Token: 0x04000A80 RID: 2688
	[PublicizedFrom(EAccessModifier.Private)]
	public ExplosionData explosionData;
}
