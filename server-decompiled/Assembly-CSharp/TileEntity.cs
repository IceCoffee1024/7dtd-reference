using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000C83 RID: 3203
public abstract class TileEntity : ITileEntity, ILockTarget, IHasWorldAddress
{
	// Token: 0x060060C3 RID: 24771 RVA: 0x00267D2D File Offset: 0x00265F2D
	public bool UseLocalVersioning()
	{
		if (this.readVersion == -1)
		{
			Log.Error("[TileEntity] read must be called before using this.");
			return false;
		}
		return this.readVersion >= 18;
	}

	// Token: 0x060060C4 RID: 24772 RVA: 0x00267D51 File Offset: 0x00265F51
	public int GetLegacyForkVersion()
	{
		if (this.readVersion == -1)
		{
			Log.Error("[TileEntity] read must be called before using this.");
		}
		return this.readVersion;
	}

	// Token: 0x170009F3 RID: 2547
	// (get) Token: 0x060060C5 RID: 24773 RVA: 0x00267D6C File Offset: 0x00265F6C
	// (set) Token: 0x060060C6 RID: 24774 RVA: 0x00267D74 File Offset: 0x00265F74
	public Vector3i localChunkPos
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return this.chunkPos;
		}
		set
		{
			this.chunkPos = value;
			this.OnSetLocalChunkPosition();
		}
	}

	// Token: 0x170009F4 RID: 2548
	// (get) Token: 0x060060C7 RID: 24775 RVA: 0x00267D83 File Offset: 0x00265F83
	public BlockValue blockValue
	{
		get
		{
			return this.chunk.GetBlock(this.localChunkPos);
		}
	}

	// Token: 0x170009F5 RID: 2549
	// (get) Token: 0x060060C8 RID: 24776 RVA: 0x00267D96 File Offset: 0x00265F96
	public Block block
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return Block.list[this.chunk.GetBlockId(this.localChunkPos.x, this.localChunkPos.y, this.localChunkPos.z)];
		}
	}

	// Token: 0x170009F6 RID: 2550
	// (get) Token: 0x060060C9 RID: 24777 RVA: 0x00267DCA File Offset: 0x00265FCA
	// (set) Token: 0x060060CA RID: 24778 RVA: 0x00267DD2 File Offset: 0x00265FD2
	public bool IsRemoving { get; set; }

	// Token: 0x14000087 RID: 135
	// (add) Token: 0x060060CB RID: 24779 RVA: 0x00267DDC File Offset: 0x00265FDC
	// (remove) Token: 0x060060CC RID: 24780 RVA: 0x00267E14 File Offset: 0x00266014
	public event XUiEvent_TileEntityDestroyed Destroyed;

	// Token: 0x170009F7 RID: 2551
	// (get) Token: 0x060060CD RID: 24781 RVA: 0x00267E49 File Offset: 0x00266049
	public List<ITileEntityChangedListener> listeners
	{
		get
		{
			return this._listeners;
		}
	}

	// Token: 0x170009F8 RID: 2552
	// (get) Token: 0x060060CE RID: 24782 RVA: 0x00267E51 File Offset: 0x00266051
	public bool bWaitingForServerResponse
	{
		get
		{
			return this.lockHandleWaitingFor != byte.MaxValue;
		}
	}

	// Token: 0x060060CF RID: 24783 RVA: 0x00267E63 File Offset: 0x00266063
	public TileEntity(Chunk _chunk)
	{
		this.chunk = _chunk;
	}

	// Token: 0x060060D0 RID: 24784 RVA: 0x00267E8F File Offset: 0x0026608F
	public virtual TileEntity Clone()
	{
		throw new NotImplementedException("Clone() not implemented yet");
	}

	// Token: 0x060060D1 RID: 24785 RVA: 0x00267E9B File Offset: 0x0026609B
	public virtual void CopyFrom(TileEntity _other)
	{
		throw new NotImplementedException("CopyFrom() not implemented yet");
	}

	// Token: 0x060060D2 RID: 24786 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void UpdateTick(World world)
	{
	}

	// Token: 0x060060D3 RID: 24787
	public abstract TileEntityType GetTileEntityType();

	// Token: 0x060060D4 RID: 24788 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void OnSetLocalChunkPosition()
	{
	}

	// Token: 0x060060D5 RID: 24789 RVA: 0x00267EA8 File Offset: 0x002660A8
	public Vector3i ToWorldPos()
	{
		if (this.chunk != null)
		{
			return new Vector3i(this.chunk.X * 16, this.chunk.Y * 256, this.chunk.Z * 16) + this.localChunkPos;
		}
		return Vector3i.zero;
	}

	// Token: 0x060060D6 RID: 24790 RVA: 0x00267F00 File Offset: 0x00266100
	public Vector3 ToWorldCenterPos()
	{
		if (this.chunk != null)
		{
			BlockValue blockNoDamage = this.chunk.GetBlockNoDamage(this.chunkPos.x, this.chunkPos.y, this.chunkPos.z);
			Block block = blockNoDamage.Block;
			Vector3 vector;
			vector.x = (float)(this.chunk.X * 16 + this.chunkPos.x);
			vector.y = (float)(this.chunk.Y * 256 + this.chunkPos.y);
			vector.z = (float)(this.chunk.Z * 16 + this.chunkPos.z);
			if (!block.isMultiBlock)
			{
				vector.x += 0.5f;
				vector.y += 0.5f;
				vector.z += 0.5f;
			}
			else
			{
				BlockShapeModelEntity blockShapeModelEntity = block.shape as BlockShapeModelEntity;
				if (blockShapeModelEntity != null)
				{
					Quaternion rotation = blockShapeModelEntity.GetRotation(blockNoDamage);
					vector += blockShapeModelEntity.GetRotatedOffset(block, rotation);
					vector.x += 0.5f;
					vector.z += 0.5f;
				}
			}
			return vector;
		}
		return Vector3.zero;
	}

	// Token: 0x060060D7 RID: 24791 RVA: 0x0026803F File Offset: 0x0026623F
	public Chunk GetChunk()
	{
		return this.chunk;
	}

	// Token: 0x060060D8 RID: 24792 RVA: 0x00268047 File Offset: 0x00266247
	public void SetChunk(Chunk _chunk)
	{
		this.chunk = _chunk;
	}

	// Token: 0x060060D9 RID: 24793 RVA: 0x00268050 File Offset: 0x00266250
	public static TileEntity InstantiateFromRead(PooledBinaryReader _br, StreamModeRead _eStreamMode, TileEntityType _type, Chunk _chunk, int[] _blockIdMapping, Func<int, int, int, BlockValue> _getBlock)
	{
		TileEntity tileEntity;
		if (TileEntityLegacyUtils.TryReadLegacyType(_br, _eStreamMode, _type, _chunk, _getBlock, out tileEntity))
		{
			return tileEntity;
		}
		switch (_type)
		{
		case TileEntityType.Collector:
			tileEntity = new TileEntityCollector(_chunk);
			goto IL_00FA;
		case TileEntityType.VendingMachine:
			tileEntity = new TileEntityVendingMachine(_chunk);
			goto IL_00FA;
		case TileEntityType.Forge:
			tileEntity = new TileEntityForge(_chunk);
			goto IL_00FA;
		case TileEntityType.Workstation:
			tileEntity = new TileEntityWorkstation(_chunk);
			goto IL_00FA;
		case TileEntityType.Powered:
			tileEntity = new TileEntityPoweredBlock(_chunk);
			goto IL_00FA;
		case TileEntityType.PowerSource:
			tileEntity = new TileEntityPowerSource(_chunk);
			goto IL_00FA;
		case TileEntityType.PowerRangeTrap:
			tileEntity = new TileEntityPoweredRangedTrap(_chunk);
			goto IL_00FA;
		case TileEntityType.Light:
			tileEntity = new TileEntityLight(_chunk);
			goto IL_00FA;
		case TileEntityType.Trigger:
			tileEntity = new TileEntityPoweredTrigger(_chunk);
			goto IL_00FA;
		case TileEntityType.Sleeper:
			tileEntity = new TileEntitySleeper(_chunk);
			goto IL_00FA;
		case TileEntityType.PowerMeleeTrap:
			tileEntity = new TileEntityPoweredMeleeTrap(_chunk);
			goto IL_00FA;
		case TileEntityType.Composite:
			tileEntity = new TileEntityComposite(_chunk);
			goto IL_00FA;
		}
		Log.Warning("Dropping TE with unknown/outdated type: " + _type.ToStringCached<TileEntityType>());
		return null;
		IL_00FA:
		TileEntityComposite tileEntityComposite = tileEntity as TileEntityComposite;
		if (tileEntityComposite != null)
		{
			tileEntityComposite.read(_br, _eStreamMode, _blockIdMapping);
			return tileEntityComposite;
		}
		tileEntity.read(_br, _eStreamMode);
		return tileEntity;
	}

	// Token: 0x060060DA RID: 24794 RVA: 0x00268178 File Offset: 0x00266378
	public virtual void read(PooledBinaryReader _br, StreamModeRead _eStreamMode)
	{
		if (_eStreamMode == StreamModeRead.Persistency)
		{
			this.readVersion = (int)_br.ReadUInt16();
			this.chunkPos = StreamUtils.ReadVector3i(_br);
			if (this.readVersion <= 18)
			{
				_br.ReadInt32();
			}
			if (this.readVersion > 1)
			{
				this.heapMapUpdateTime = _br.ReadUInt64();
				this.heapMapLastTime = this.heapMapUpdateTime - AIDirector.GetActivityWorldTimeDelay();
				return;
			}
		}
		else
		{
			this.chunkPos = StreamUtils.ReadVector3i(_br);
		}
	}

	// Token: 0x060060DB RID: 24795 RVA: 0x002681E5 File Offset: 0x002663E5
	public virtual void write(PooledBinaryWriter _bw, StreamModeWrite _eStreamMode)
	{
		if (_eStreamMode == StreamModeWrite.Persistency)
		{
			_bw.Write(19);
			StreamUtils.Write(_bw, this.chunkPos);
			_bw.Write(this.heapMapUpdateTime);
			return;
		}
		StreamUtils.Write(_bw, this.chunkPos);
	}

	// Token: 0x060060DC RID: 24796 RVA: 0x00268218 File Offset: 0x00266418
	public override string ToString()
	{
		return string.Format("[TE] " + this.GetTileEntityType().ToStringCached<TileEntityType>() + "/" + this.ToWorldPos().ToString(), Array.Empty<object>());
	}

	// Token: 0x060060DD RID: 24797 RVA: 0x0026825D File Offset: 0x0026645D
	public virtual void OnRemove(World world)
	{
		this.OnDestroy();
	}

	// Token: 0x060060DE RID: 24798 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void OnLoad()
	{
	}

	// Token: 0x060060DF RID: 24799 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void OnUnload(World world)
	{
	}

	// Token: 0x060060E0 RID: 24800 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void OnReadComplete()
	{
	}

	// Token: 0x060060E1 RID: 24801 RVA: 0x00268265 File Offset: 0x00266465
	public void SetDisableModifiedCheck(bool _b)
	{
		this.bDisableModifiedCheck = _b;
	}

	// Token: 0x060060E2 RID: 24802 RVA: 0x0026826E File Offset: 0x0026646E
	public void SetModified()
	{
		this.setModified();
	}

	// Token: 0x060060E3 RID: 24803 RVA: 0x00268276 File Offset: 0x00266476
	public void SetChunkModified()
	{
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer && this.chunk != null)
		{
			this.chunk.isModified = true;
		}
	}

	// Token: 0x060060E4 RID: 24804 RVA: 0x0001FF61 File Offset: 0x0001E161
	public virtual bool IsActive(World world)
	{
		return true;
	}

	// Token: 0x060060E5 RID: 24805 RVA: 0x00268298 File Offset: 0x00266498
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool IsByWater(World _world, Vector3i _blockPos)
	{
		return _world.IsWater(_blockPos.x, _blockPos.y + 1, _blockPos.z) | _world.IsWater(_blockPos.x + 1, _blockPos.y, _blockPos.z) | _world.IsWater(_blockPos.x - 1, _blockPos.y, _blockPos.z) | _world.IsWater(_blockPos.x, _blockPos.y, _blockPos.z + 1) | _world.IsWater(_blockPos.x, _blockPos.y, _blockPos.z - 1);
	}

	// Token: 0x060060E6 RID: 24806 RVA: 0x0026832C File Offset: 0x0026652C
	[PublicizedFrom(EAccessModifier.Protected)]
	public void emitHeatMapEvent(World world, EnumAIDirectorChunkEvent eventType)
	{
		if (world.worldTime < this.heapMapLastTime)
		{
			this.heapMapUpdateTime = 0UL;
		}
		if (world.worldTime >= this.heapMapUpdateTime && world.aiDirector != null)
		{
			Vector3i vector3i = this.ToWorldPos();
			Block block = world.GetBlock(vector3i).Block;
			if (block != null)
			{
				world.aiDirector.NotifyActivity(eventType, vector3i, block.HeatMapStrength, 720f);
				this.heapMapLastTime = world.worldTime;
				this.heapMapUpdateTime = world.worldTime + AIDirector.GetActivityWorldTimeDelay();
			}
		}
	}

	// Token: 0x060060E7 RID: 24807 RVA: 0x002683B8 File Offset: 0x002665B8
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void setModified()
	{
		if (this.bDisableModifiedCheck)
		{
			return;
		}
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			this.SetChunkModified();
			Vector3? vector = new Vector3?(this.ToWorldCenterPos());
			if (vector.Value == Vector3.zero)
			{
				vector = null;
			}
			if (!this.chunk.NeedsLightCalculation)
			{
				SingletonMonoBehaviour<ConnectionManager>.Instance.SendPackage(NetPackageManager.GetPackage<NetPackageTileEntity>().Setup(this, StreamModeWrite.ToClient, byte.MaxValue), true, -1, -1, -1, vector, 192, false);
			}
		}
		else
		{
			byte b = this.handleCounter + 1;
			this.handleCounter = b;
			if (b == 255)
			{
				this.handleCounter = 0;
			}
			this.lockHandleWaitingFor = this.handleCounter;
			SingletonMonoBehaviour<ConnectionManager>.Instance.SendToServer(NetPackageManager.GetPackage<NetPackageTileEntity>().Setup(this, StreamModeWrite.ToServer, this.lockHandleWaitingFor), false);
		}
		this.NotifyListeners();
		if (GameManager.Instance.IsEditMode() && this.chunk != null && this.block.IsTileEntitySavedInPrefab())
		{
			PrefabEditModeManager.Instance.NeedsSaving = true;
		}
	}

	// Token: 0x060060E8 RID: 24808 RVA: 0x002684BC File Offset: 0x002666BC
	public override int GetHashCode()
	{
		return this.ToWorldPos().GetHashCode() & int.MaxValue;
	}

	// Token: 0x060060E9 RID: 24809 RVA: 0x0020C7EA File Offset: 0x0020A9EA
	public override bool Equals(object obj)
	{
		return base.Equals(obj) && obj.GetHashCode() == this.GetHashCode();
	}

	// Token: 0x060060EA RID: 24810 RVA: 0x002684E4 File Offset: 0x002666E4
	public void NotifyListeners()
	{
		for (int i = 0; i < this.listeners.Count; i++)
		{
			this.listeners[i].OnTileEntityChanged(this);
		}
	}

	// Token: 0x060060EB RID: 24811 RVA: 0x00268519 File Offset: 0x00266719
	public virtual void UpgradeDowngradeFrom(TileEntity _other)
	{
		_other.OnDestroy();
	}

	// Token: 0x060060EC RID: 24812 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void ReplacedBy(BlockValue _bvOld, BlockValue _bvNew, TileEntity _teNew)
	{
	}

	// Token: 0x060060ED RID: 24813 RVA: 0x00268521 File Offset: 0x00266721
	public virtual void SetUserAccessing(bool _bUserAccessing)
	{
		this.bUserAccessing = _bUserAccessing;
	}

	// Token: 0x060060EE RID: 24814 RVA: 0x0026852A File Offset: 0x0026672A
	public bool IsUserAccessing()
	{
		return this.bUserAccessing;
	}

	// Token: 0x060060EF RID: 24815 RVA: 0x00268532 File Offset: 0x00266732
	public virtual WorldAddress GetAddress()
	{
		return WorldAddress.CreateForTileEntity(this.ToWorldPos());
	}

	// Token: 0x060060F0 RID: 24816 RVA: 0x00010C96 File Offset: 0x0000EE96
	public virtual bool IsSharedLock(ushort _channel)
	{
		return false;
	}

	// Token: 0x060060F1 RID: 24817 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void OnLockRequestLocal(PooledBinaryWriter _bwLocalContext, ushort _channel)
	{
	}

	// Token: 0x060060F2 RID: 24818 RVA: 0x0001FF61 File Offset: 0x0001E161
	public virtual bool OnLockRequestServer(int _lockingPlayerID, PooledBinaryReader _brLocalContext, ushort _channel)
	{
		return true;
	}

	// Token: 0x060060F3 RID: 24819 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void OnLockResponseServer(int _lockingPlayerID, PooledBinaryWriter _bwServerContext, ushort _channel)
	{
	}

	// Token: 0x060060F4 RID: 24820 RVA: 0x00045D0C File Offset: 0x00043F0C
	public virtual bool OnLockResponseLocal(bool _success, PooledBinaryReader _brServerContext, ushort _channel)
	{
		return LocalPlayerUI.GetUIForPrimaryPlayer() != null;
	}

	// Token: 0x060060F5 RID: 24821 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void OnUnlockedServer(int _unlockingPlayerID, ushort _channel)
	{
	}

	// Token: 0x060060F6 RID: 24822 RVA: 0x0026853F File Offset: 0x0026673F
	public virtual void SetHandle(byte _handle)
	{
		if (this.lockHandleWaitingFor != 255 && this.lockHandleWaitingFor == _handle)
		{
			this.lockHandleWaitingFor = byte.MaxValue;
		}
	}

	// Token: 0x060060F7 RID: 24823 RVA: 0x00268562 File Offset: 0x00266762
	public virtual void OnDestroy()
	{
		if (this.Destroyed != null)
		{
			this.Destroyed(this);
		}
	}

	// Token: 0x060060F8 RID: 24824 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void Reset(FastTags<TagGroup.Global> questTags)
	{
	}

	// Token: 0x04004C31 RID: 19505
	[PublicizedFrom(EAccessModifier.Private)]
	public const int Version = 19;

	// Token: 0x04004C32 RID: 19506
	[PublicizedFrom(EAccessModifier.Private)]
	public int readVersion = -1;

	// Token: 0x04004C33 RID: 19507
	[PublicizedFrom(EAccessModifier.Protected)]
	public Vector3i chunkPos;

	// Token: 0x04004C34 RID: 19508
	[PublicizedFrom(EAccessModifier.Protected)]
	public Chunk chunk;

	// Token: 0x04004C35 RID: 19509
	[PublicizedFrom(EAccessModifier.Protected)]
	public ulong heapMapLastTime;

	// Token: 0x04004C36 RID: 19510
	[PublicizedFrom(EAccessModifier.Protected)]
	public ulong heapMapUpdateTime;

	// Token: 0x04004C37 RID: 19511
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool bDisableModifiedCheck;

	// Token: 0x04004C38 RID: 19512
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool bUserAccessing;

	// Token: 0x04004C3B RID: 19515
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly List<ITileEntityChangedListener> _listeners = new List<ITileEntityChangedListener>();

	// Token: 0x04004C3C RID: 19516
	[PublicizedFrom(EAccessModifier.Private)]
	public byte handleCounter;

	// Token: 0x04004C3D RID: 19517
	[PublicizedFrom(EAccessModifier.Private)]
	public byte lockHandleWaitingFor = byte.MaxValue;
}
