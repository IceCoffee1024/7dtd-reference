using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000B34 RID: 2868
public class ChunkCluster : WorldChunkCache, IBlockAccess
{
	// Token: 0x1400007F RID: 127
	// (add) Token: 0x060055F9 RID: 22009 RVA: 0x00210794 File Offset: 0x0020E994
	// (remove) Token: 0x060055FA RID: 22010 RVA: 0x002107CC File Offset: 0x0020E9CC
	public event ChunkCluster.OnBlockDamagedDelegate OnBlockDamagedDelegates;

	// Token: 0x14000080 RID: 128
	// (add) Token: 0x060055FB RID: 22011 RVA: 0x00210804 File Offset: 0x0020EA04
	// (remove) Token: 0x060055FC RID: 22012 RVA: 0x0021083C File Offset: 0x0020EA3C
	public event ChunkCluster.OnChunksFinishedLoadingDelegate OnChunksFinishedLoadingDelegates;

	// Token: 0x14000081 RID: 129
	// (add) Token: 0x060055FD RID: 22013 RVA: 0x00210874 File Offset: 0x0020EA74
	// (remove) Token: 0x060055FE RID: 22014 RVA: 0x002108AC File Offset: 0x0020EAAC
	public event ChunkCluster.OnChunksFinishedDisplayingDelegate OnChunksFinishedDisplayingDelegates;

	// Token: 0x14000082 RID: 130
	// (add) Token: 0x060055FF RID: 22015 RVA: 0x002108E4 File Offset: 0x0020EAE4
	// (remove) Token: 0x06005600 RID: 22016 RVA: 0x0021091C File Offset: 0x0020EB1C
	public event ChunkCluster.OnChunkVisibleDelegate OnChunkVisibleDelegates;

	// Token: 0x14000083 RID: 131
	// (add) Token: 0x06005601 RID: 22017 RVA: 0x00210954 File Offset: 0x0020EB54
	// (remove) Token: 0x06005602 RID: 22018 RVA: 0x0021098C File Offset: 0x0020EB8C
	public event ChunkCluster.OnBlockChangedDelegate OnBlockChangedDelegates;

	// Token: 0x06005603 RID: 22019 RVA: 0x002109C4 File Offset: 0x0020EBC4
	public ChunkCluster(World _world, string _name)
	{
		this.Name = _name;
		this.world = _world;
	}

	// Token: 0x06005604 RID: 22020 RVA: 0x00210A27 File Offset: 0x0020EC27
	public IEnumerator Init(EnumChunkProviderId _providerId, PathAbstractions.AbstractedLocation _worldLocation)
	{
		this.nChunks = new ChunkCacheNeighborChunks(this);
		this.nBlocks = new ChunkCacheNeighborBlocks(this.nChunks);
		this.meshGenerator = new MeshGeneratorMC2(this.nBlocks, this.nChunks);
		this.stabilityCalcMainThread = new StabilityCalculator();
		this.stabilityCalcLightingThread = new StabilityInitializer(this.world);
		this.m_LightProcessorMainThread = new LightProcessor(this);
		this.m_LightProcessorLightingThread = new LightProcessor(this);
		if (this.world.GetGameManager() != null)
		{
			this.stabilityCalcMainThread.Init(this.world);
		}
		this.ChunkProvider = null;
		switch (_providerId)
		{
		case EnumChunkProviderId.Disc:
			this.ChunkProvider = new ChunkProviderDisc(this, this.Name, _worldLocation);
			break;
		case EnumChunkProviderId.GenerateFromDtm:
			this.ChunkProvider = new ChunkProviderGenerateWorldFromImage(this.Name, _worldLocation, true);
			break;
		case EnumChunkProviderId.NetworkClient:
			if (!this.IsFixedSize)
			{
				this.ChunkProvider = new ChunkProviderGenerateWorldFromRaw(this.Name, _worldLocation, true, true);
			}
			else
			{
				this.ChunkProvider = new ChunkProviderDummy();
			}
			break;
		case EnumChunkProviderId.ChunkDataDriven:
			this.ChunkProvider = new ChunkProviderGenerateWorldFromRaw(this.Name, _worldLocation, false, false);
			break;
		case EnumChunkProviderId.FlatWorld:
			this.ChunkProvider = new ChunkProviderGenerateFlat(this, _worldLocation.FullPath);
			break;
		}
		yield return null;
		if (this.ChunkProvider != null)
		{
			yield return this.ChunkProvider.Init(this.world);
		}
		yield break;
	}

	// Token: 0x06005605 RID: 22021 RVA: 0x00210A44 File Offset: 0x0020EC44
	public void Cleanup()
	{
		ChunkManager chunkManager = this.world.m_ChunkManager;
		if (this.ChunkProvider != null)
		{
			this.ChunkProvider.StopUpdate();
		}
		List<Chunk> chunkArrayCopySync = base.GetChunkArrayCopySync();
		for (int i = 0; i < chunkArrayCopySync.Count; i++)
		{
			Chunk chunk = chunkArrayCopySync[i];
			this.RemoveChunk(chunk);
			this.UnloadChunk(chunk);
		}
		chunkManager.ClearChunksForAllObservers(this);
		if (this.ChunkProvider != null)
		{
			this.ChunkProvider.Cleanup();
			this.ChunkProvider = null;
		}
		DictionarySave<long, ChunkGameObject> displayedChunkGameObjects = this.DisplayedChunkGameObjects;
		lock (displayedChunkGameObjects)
		{
			long[] array = new long[this.DisplayedChunkGameObjects.Count];
			this.DisplayedChunkGameObjects.Dict.CopyKeysTo<long, ChunkGameObject>(array);
			foreach (long num in array)
			{
				ChunkGameObject chunkGameObject = this.DisplayedChunkGameObjects[num];
				chunkManager.FreeChunkGameObject(this, num);
			}
			this.DisplayedChunkGameObjects.Clear();
		}
		if (this.stabilityCalcMainThread != null)
		{
			this.stabilityCalcMainThread.Cleanup();
			this.stabilityCalcMainThread = null;
		}
		this.stabilityCalcLightingThread = null;
		this.OnBlockDamagedDelegates = null;
		this.OnChunksFinishedLoadingDelegates = null;
		this.OnChunksFinishedDisplayingDelegates = null;
		this.OnChunkVisibleDelegates = null;
		this.OnBlockChangedDelegates = null;
	}

	// Token: 0x06005606 RID: 22022 RVA: 0x00210B98 File Offset: 0x0020ED98
	public World GetWorld()
	{
		return this.world;
	}

	// Token: 0x06005607 RID: 22023 RVA: 0x00210BA0 File Offset: 0x0020EDA0
	public List<Vector3i> GetIndexedBlocks(string _name)
	{
		List<Vector3i> list = new List<Vector3i>();
		List<Chunk> chunkArrayCopySync = base.GetChunkArrayCopySync();
		for (int i = 0; i < chunkArrayCopySync.Count; i++)
		{
			Chunk chunk = chunkArrayCopySync[i];
			lock (chunk)
			{
				if (!chunkArrayCopySync[i].InProgressUnloading)
				{
					List<Vector3i> list2 = chunkArrayCopySync[i].IndexedBlocks[_name];
					if (list2 != null)
					{
						for (int j = 0; j < list2.Count; j++)
						{
							Vector3i vector3i = list2[j];
							list.Add(chunkArrayCopySync[i].ToWorldPos(vector3i));
						}
					}
				}
			}
		}
		return list;
	}

	// Token: 0x06005608 RID: 22024 RVA: 0x00210C64 File Offset: 0x0020EE64
	public override bool AddChunkSync(Chunk _chunk, bool _bOmitCallbacks = false)
	{
		bool flag = base.AddChunkSync(_chunk, _bOmitCallbacks);
		if (!_bOmitCallbacks && this.IsFixedSize && !this.bFinishedLoadingDelegateCalled)
		{
			if (this.chunkKeysNeedLoading == null)
			{
				this.chunkKeysNeedLoading = new HashSetLong();
				for (int i = this.ChunkMinPos.x; i <= this.ChunkMaxPos.x; i++)
				{
					for (int j = this.ChunkMinPos.y; j <= this.ChunkMaxPos.y; j++)
					{
						long num = WorldChunkCache.MakeChunkKey(i, j);
						this.chunkKeysNeedLoading.Add(num);
					}
				}
			}
			if (this.chunkKeysNeedDisplaying == null)
			{
				this.chunkKeysNeedDisplaying = new HashSetLong();
				for (int k = this.ChunkMinPos.x + 2; k <= this.ChunkMaxPos.x - 2; k++)
				{
					for (int l = this.ChunkMinPos.y + 2; l <= this.ChunkMaxPos.y - 2; l++)
					{
						long num2 = WorldChunkCache.MakeChunkKey(k, l);
						this.chunkKeysNeedDisplaying.Add(num2);
					}
				}
			}
			this.chunkKeysNeedLoading.Remove(_chunk.Key);
			if (this.chunkKeysNeedDisplaying.Count > 0 && _chunk.IsEmpty())
			{
				this.chunkKeysNeedDisplaying.Remove(_chunk.Key);
			}
			if (this.chunkKeysNeedLoading.Count == 0)
			{
				this.NotifyOnChunksFinishedLoading();
			}
		}
		return flag;
	}

	// Token: 0x06005609 RID: 22025 RVA: 0x00210DC8 File Offset: 0x0020EFC8
	public void NotifyOnChunksFinishedLoading()
	{
		if (this.OnChunksFinishedLoadingDelegates != null)
		{
			this.OnChunksFinishedLoadingDelegates();
			this.bFinishedLoadingDelegateCalled = true;
		}
	}

	// Token: 0x0600560A RID: 22026 RVA: 0x00210DE4 File Offset: 0x0020EFE4
	public void RemoveChunk(Chunk _chunk)
	{
		_chunk.OnUnload(this.world);
		this.RemoveChunkSync(_chunk.Key);
	}

	// Token: 0x0600560B RID: 22027 RVA: 0x00210DFE File Offset: 0x0020EFFE
	public void UnloadChunk(Chunk _chunk)
	{
		if (this.ChunkProvider != null)
		{
			_chunk.NeedsRegeneration = true;
			this.ChunkProvider.UnloadChunk(_chunk);
		}
	}

	// Token: 0x0600560C RID: 22028 RVA: 0x00210E1C File Offset: 0x0020F01C
	[PublicizedFrom(EAccessModifier.Private)]
	public void addDistantDecorationBlocks(Chunk _chunk)
	{
		this.multiBlockList.Clear();
		World world = GameManager.Instance.World;
		DecoManager.Instance.GetDecorationsOnChunk(_chunk.X, _chunk.Z, this.multiBlockList);
		for (int i = this.multiBlockList.Count - 1; i >= 0; i--)
		{
			SBlockPosValue sblockPosValue = this.multiBlockList[i];
			int num = World.toBlockXZ(sblockPosValue.blockPos.x);
			int y = sblockPosValue.blockPos.y;
			int num2 = World.toBlockXZ(sblockPosValue.blockPos.z);
			if (!_chunk.GetBlock(num, y, num2).Block.isMultiBlock)
			{
				Block block = sblockPosValue.blockValue.Block;
				if (block.isMultiBlock)
				{
					for (int j = block.multiBlockPos.Length - 1; j >= 0; j--)
					{
						Vector3i vector3i = block.multiBlockPos.Get(j, sblockPosValue.blockValue.type, (int)sblockPosValue.blockValue.rotation);
						Vector3i vector3i2 = sblockPosValue.blockPos + vector3i;
						BlockValue blockValue = sblockPosValue.blockValue;
						if (vector3i.x != 0 || vector3i.y != 0 || vector3i.z != 0)
						{
							blockValue.ischild = true;
							blockValue.parentx = -vector3i.x;
							blockValue.parenty = -vector3i.y;
							blockValue.parentz = -vector3i.z;
						}
						sbyte density = this.GetDensity(vector3i2);
						this.SetBlockRaw(vector3i2, blockValue);
						this.SetDensityRaw(vector3i2, density);
						this.SetStability(vector3i2, 15);
					}
				}
				else if (world.GetBlock(sblockPosValue.blockPos).isair)
				{
					this.SetBlockRaw(sblockPosValue.blockPos, sblockPosValue.blockValue);
				}
			}
		}
	}

	// Token: 0x0600560D RID: 22029 RVA: 0x00210FF3 File Offset: 0x0020F1F3
	public void LightChunk(Chunk chunk, Chunk[] _neighbours)
	{
		this.addDistantDecorationBlocks(chunk);
		if (this.m_LightProcessorLightingThread != null)
		{
			this.m_LightProcessorLightingThread.LightChunk(chunk);
			chunk.CheckSameLight();
		}
		this.CalcStability(chunk);
		chunk.CalcBiomeIntensity(_neighbours);
		chunk.CalcDominantBiome();
	}

	// Token: 0x0600560E RID: 22030 RVA: 0x0021102A File Offset: 0x0020F22A
	public void CalcStability(Chunk chunk)
	{
		if (this.stabilityCalcLightingThread != null)
		{
			this.stabilityCalcLightingThread.DistributeStability(chunk);
			chunk.CheckSameStability();
		}
	}

	// Token: 0x0600560F RID: 22031 RVA: 0x00211048 File Offset: 0x0020F248
	public void RegenerateChunk(Chunk _chunk, Chunk[] _neighbours)
	{
		this.currentChunkKey = _chunk.Key;
		this.UpdateRegenerationDiagnostic(ChunkCluster.ChunkRegenerationState.Start);
		this.nChunks.Init(_chunk, _neighbours);
		while (_chunk.NeedsRegeneration)
		{
			VoxelMeshLayer voxelMeshLayer = null;
			this.UpdateRegenerationDiagnostic(ChunkCluster.ChunkRegenerationState.FindingMeshLayer);
			for (int i = 0; i < 16; i++)
			{
				if ((_chunk.NeedsRegenerationAt & (1 << i)) != 0)
				{
					if (!this.meshGenerator.IsLayerEmpty(i))
					{
						voxelMeshLayer = MemoryPools.poolVML.AllocSync(true);
						voxelMeshLayer.idx = i;
						voxelMeshLayer.SizeToChunkDefaults();
						break;
					}
					_chunk.ClearNeedsRegenerationAt(i);
				}
			}
			if (voxelMeshLayer == null)
			{
				break;
			}
			this.currentChunkVMLIndex = voxelMeshLayer.idx;
			this.UpdateRegenerationDiagnostic(ChunkCluster.ChunkRegenerationState.GeneratingMeshLayer);
			_chunk.ClearNeedsRegenerationAt(voxelMeshLayer.idx);
			this.nChunks.Init(_chunk, _neighbours);
			Vector3i vector3i = new Vector3i(_chunk.X << 4, _chunk.Y << 8 - voxelMeshLayer.idx * 16, _chunk.Z << 4);
			this.meshGenerator.GenerateMesh(vector3i, voxelMeshLayer.idx, voxelMeshLayer.meshes);
			this.UpdateRegenerationDiagnostic(ChunkCluster.ChunkRegenerationState.AddingMeshLayer);
			_chunk.AddMeshLayer(voxelMeshLayer);
		}
		this.UpdateRegenerationDiagnostic(ChunkCluster.ChunkRegenerationState.Complete);
		this.nBlocks.Clear();
		this.nChunks.Clear();
	}

	// Token: 0x06005610 RID: 22032 RVA: 0x00211184 File Offset: 0x0020F384
	public bool IsOnBorder(Chunk _c)
	{
		return this.IsFixedSize && (_c.X == this.ChunkMinPos.x || _c.X == this.ChunkMaxPos.x || _c.Z == this.ChunkMinPos.y || _c.Z == this.ChunkMaxPos.y);
	}

	// Token: 0x06005611 RID: 22033 RVA: 0x002111EC File Offset: 0x0020F3EC
	public sbyte GetDensity(Vector3i _worldPos)
	{
		IChunk chunkSync = base.GetChunkSync(World.toChunkXZ(_worldPos.x), World.toChunkXZ(_worldPos.z));
		if (chunkSync == null)
		{
			return MarchingCubes.DensityAir;
		}
		Vector3i vector3i = World.toBlock(_worldPos);
		return chunkSync.GetDensity(vector3i.x, vector3i.y, vector3i.z);
	}

	// Token: 0x06005612 RID: 22034 RVA: 0x00211240 File Offset: 0x0020F440
	public void SetDensity(Vector3i _pos, sbyte _density, bool _isForceDensity = false)
	{
		this.SetBlock(_pos, false, BlockValue.Air, true, _density, false, false, _isForceDensity, false, -1);
	}

	// Token: 0x06005613 RID: 22035 RVA: 0x00211264 File Offset: 0x0020F464
	public void SetDensityRaw(Vector3i _pos, sbyte _density)
	{
		Chunk chunk = (Chunk)base.GetChunkFromWorldPos(_pos);
		if (chunk == null)
		{
			return;
		}
		int num = World.toBlockXZ(_pos.x);
		int num2 = World.toBlockXZ(_pos.z);
		int num3 = World.toBlockY(_pos.y);
		chunk.SetDensity(num, num3, num2, _density);
	}

	// Token: 0x06005614 RID: 22036 RVA: 0x002112B0 File Offset: 0x0020F4B0
	public void SetStability(Vector3i _pos, byte _v)
	{
		Chunk chunk = (Chunk)base.GetChunkFromWorldPos(_pos);
		if (chunk == null)
		{
			return;
		}
		int num = World.toBlockXZ(_pos.x);
		int num2 = World.toBlockXZ(_pos.z);
		int num3 = World.toBlockY(_pos.y);
		chunk.SetStability(num, num3, num2, _v);
	}

	// Token: 0x06005615 RID: 22037 RVA: 0x002112FC File Offset: 0x0020F4FC
	public WaterValue GetWater(Vector3i _pos)
	{
		if (_pos.y < 256)
		{
			IChunk chunkFromWorldPos = base.GetChunkFromWorldPos(_pos);
			if (chunkFromWorldPos != null)
			{
				return chunkFromWorldPos.GetWater(World.toBlockXZ(_pos.x), _pos.y, World.toBlockXZ(_pos.z));
			}
		}
		return WaterValue.Empty;
	}

	// Token: 0x06005616 RID: 22038 RVA: 0x0021134C File Offset: 0x0020F54C
	public void SetWater(Vector3i _pos, WaterValue _waterData)
	{
		Chunk chunk = (Chunk)base.GetChunkFromWorldPos(_pos);
		if (chunk == null)
		{
			return;
		}
		int num = World.toBlockXZ(_pos.x);
		int num2 = World.toBlockXZ(_pos.z);
		int num3 = World.toBlockY(_pos.y);
		chunk.SetWater(num, num3, num2, _waterData);
		this.chunkPosNeedsRegeneration(chunk, num, num3, num2, false);
	}

	// Token: 0x06005617 RID: 22039 RVA: 0x002113A4 File Offset: 0x0020F5A4
	public BlockValue GetBlock(int x, int y, int z)
	{
		if (y < 256)
		{
			IChunk chunkFromWorldPos = base.GetChunkFromWorldPos(x, y, z);
			if (chunkFromWorldPos != null)
			{
				return chunkFromWorldPos.GetBlock(World.toBlockXZ(x), y, World.toBlockXZ(z));
			}
		}
		return BlockValue.Air;
	}

	// Token: 0x06005618 RID: 22040 RVA: 0x001B4190 File Offset: 0x001B2390
	public BlockValue GetBlock(Vector3i pos)
	{
		return IBlockAccess.DefaultGetBlock(this, pos);
	}

	// Token: 0x06005619 RID: 22041 RVA: 0x001B4199 File Offset: 0x001B2399
	public BlockValue GetBlock(BlockValueRef bvRef)
	{
		return IBlockAccess.DefaultGetBlock(this, bvRef);
	}

	// Token: 0x0600561A RID: 22042 RVA: 0x002113E0 File Offset: 0x0020F5E0
	public BlockValue SetBlock(BlockValueRef _bvRef, BlockValue _bv, bool _isNotify, bool _isUpdateLight)
	{
		return this.SetBlock(_bvRef, true, _bv, false, 0, _isNotify, _isUpdateLight, false, false, -1);
	}

	// Token: 0x0600561B RID: 22043 RVA: 0x00211400 File Offset: 0x0020F600
	public BlockValue SetBlock(BlockValueRef _bvRef, bool _isChangeBV, BlockValue _bv, bool _isChangeDensity, sbyte _density, bool _isNotify, bool _isUpdateLight, bool _isForceDensity = false, bool _wasChild = false, int _changedByEntityId = -1)
	{
		BlockValue blockValue;
		switch (_bvRef.Type)
		{
		case BlockValueRefType.None:
			blockValue = BlockValue.Air;
			break;
		case BlockValueRefType.Block:
			blockValue = this.SetBlock(_bvRef.BlockPosition, _isChangeBV, _bv, _isChangeDensity, _density, _isNotify, _isUpdateLight, _isForceDensity, _wasChild, _changedByEntityId);
			break;
		case BlockValueRefType.Prop:
		{
			PropRef propReference = _bvRef.PropReference;
			BlockValue? blockValue2 = new BlockValue?(_bv);
			blockValue = this.SetProp(propReference, null, null, null, blockValue2).blockValue;
			break;
		}
		default:
			throw new ArgumentOutOfRangeException();
		}
		return blockValue;
	}

	// Token: 0x0600561C RID: 22044 RVA: 0x00211490 File Offset: 0x0020F690
	public unsafe BlockValue SetBlock(Vector3i _pos, bool _isChangeBV, BlockValue _bv, bool _isChangeDensity, sbyte _density, bool _isNotify, bool _isUpdateLight, bool _isForceDensity = false, bool _wasChild = false, int _changedByEntityId = -1)
	{
		if (_pos.y <= 0 || _pos.y >= 255)
		{
			return BlockValue.Air;
		}
		Block block = _bv.Block;
		if (block == null)
		{
			return BlockValue.Air;
		}
		int num = World.toChunkXZ(_pos.x);
		int num2 = World.toChunkXZ(_pos.z);
		if (this.IsFixedSize && SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			if (num <= this.ChunkMinPos.x + 2)
			{
				int x = this.ChunkMinPos.x;
				this.ChunkMinPos.x = num - 3;
				for (int i = this.ChunkMinPos.x; i < x; i++)
				{
					for (int j = this.ChunkMinPos.y; j <= this.ChunkMaxPos.y; j++)
					{
						this.AddChunkSync(new Chunk(i, j), false);
					}
				}
			}
			if (num >= this.ChunkMaxPos.x - 2)
			{
				int x2 = this.ChunkMaxPos.x;
				this.ChunkMaxPos.x = num + 3;
				for (int k = x2 + 1; k <= this.ChunkMaxPos.x; k++)
				{
					for (int l = this.ChunkMinPos.y; l <= this.ChunkMaxPos.y; l++)
					{
						this.AddChunkSync(new Chunk(k, l), false);
					}
				}
			}
			if (num2 <= this.ChunkMinPos.y + 2)
			{
				int y = this.ChunkMinPos.y;
				this.ChunkMinPos.y = num2 - 3;
				for (int m = this.ChunkMinPos.y; m < y; m++)
				{
					for (int n = this.ChunkMinPos.x; n <= this.ChunkMaxPos.x; n++)
					{
						this.AddChunkSync(new Chunk(n, m), false);
					}
				}
			}
			if (num2 >= this.ChunkMaxPos.y - 2)
			{
				int y2 = this.ChunkMaxPos.y;
				this.ChunkMaxPos.y = num2 + 3;
				for (int num3 = y2 + 1; num3 <= this.ChunkMaxPos.y; num3++)
				{
					for (int num4 = this.ChunkMinPos.x; num4 <= this.ChunkMaxPos.x; num4++)
					{
						this.AddChunkSync(new Chunk(num4, num3), false);
					}
				}
			}
		}
		Chunk chunkSync = base.GetChunkSync(num, num2);
		if (chunkSync == null)
		{
			if (_bv.isair)
			{
				DecoManager.Instance.SetBlock(this.world, _pos, BlockValue.Air);
			}
			else if (block.IsDistantDecoration)
			{
				DecoManager.Instance.SetBlock(this.world, _pos, _bv);
			}
			return BlockValue.Air;
		}
		int num5 = World.toBlockXZ(_pos.x);
		int num6 = World.toBlockY(_pos.y);
		int num7 = World.toBlockXZ(_pos.z);
		BlockValue blockValue = BlockValue.Air;
		if (_isChangeBV)
		{
			blockValue = chunkSync.SetBlock(this.world, num5, _pos.y, num7, _bv, true, !_wasChild, false, false, _changedByEntityId);
		}
		bool flag;
		bool flag2;
		bool flag3;
		blockValue.Block.CheckUpdate(blockValue, _bv, out flag, out flag2, out flag3);
		if (_isNotify && !flag2)
		{
			_isNotify = false;
		}
		if (_isUpdateLight && !flag3)
		{
			_isUpdateLight = false;
		}
		if (!_isChangeBV)
		{
			_bv = chunkSync.GetBlock(num5, _pos.y, num7);
			block = _bv.Block;
		}
		sbyte density = chunkSync.GetDensity(num5, _pos.y, num7);
		if (!_isChangeDensity)
		{
			_density = density;
		}
		if (!_isForceDensity)
		{
			if (block.shape.IsTerrain())
			{
				if (_density > MarchingCubes.DensityAirHi)
				{
					_density = MarchingCubes.DensityAirHi;
					_isChangeDensity = true;
				}
			}
			else if (_density < MarchingCubes.DensityTerrainHi)
			{
				_density = MarchingCubes.DensityTerrainHi;
				_isChangeDensity = true;
			}
		}
		if (_isChangeDensity)
		{
			chunkSync.SetDensity(num5, _pos.y, num7, _density);
		}
		TextureFullArray textureFullArray = chunkSync.GetTextureFullArray(num5, _pos.y, num7, true);
		if (_isChangeBV && _isNotify && (!blockValue.Equals(_bv) || blockValue.damage != _bv.damage))
		{
			if (!this.isInNotify && !this.world.IsRemote())
			{
				this.isInNotify = true;
				this.notifyBlocksOfNeighborChange(_pos, _bv, blockValue);
				this.isInNotify = false;
			}
			bool flag4 = !chunkSync.StopStabilityCalculation;
			if (flag4 && blockValue.Block.isMultiBlock)
			{
				Span<long> span = new Span<long>(stackalloc byte[(UIntPtr)24], 3);
				span.Clear();
				Block.MultiBlockArray multiBlockPos = blockValue.Block.multiBlockPos;
				int num8 = multiBlockPos.Length - 1;
				while (num8 >= 0 && *span[2] == 0L)
				{
					Vector2i vector2i = World.toChunkXZ(_pos + multiBlockPos.Get(num8, blockValue.type, (int)blockValue.rotation));
					long num9 = WorldChunkCache.MakeChunkKey(vector2i.x, vector2i.y);
					if (num9 != chunkSync.Key)
					{
						bool flag5 = false;
						for (int num10 = 0; num10 < 3; num10++)
						{
							long num11 = *span[num10];
							if (num11 == 0L)
							{
								*span[num10] = num9;
								break;
							}
							if (num11 == num9)
							{
								flag5 = true;
								break;
							}
						}
						if (!flag5)
						{
							Chunk chunkSync2 = this.GetChunkSync(num9);
							if (chunkSync2 != null && chunkSync2.StopStabilityCalculation)
							{
								flag4 = false;
								break;
							}
						}
					}
					num8--;
				}
			}
			if (GameManager.bPhysicsActive && flag4 && !blockValue.Equals(_bv))
			{
				bool isair = _bv.isair;
				if (!isair && !block.blockMaterial.IsLiquid)
				{
					bool stabilityFull = _bv.Block.StabilityFull;
					this.stabilityCalcMainThread.BlockPlacedAt(_pos, stabilityFull);
					if (block.isMultiBlock)
					{
						for (int num12 = block.multiBlockPos.Length - 1; num12 >= 0; num12--)
						{
							Vector3i vector3i = _pos + block.multiBlockPos.Get(num12, _bv.type, (int)_bv.rotation);
							if (vector3i.x != 0 || vector3i.y != 0 || vector3i.z != 0)
							{
								this.stabilityCalcMainThread.BlockPlacedAt(vector3i, stabilityFull);
							}
						}
					}
				}
				else if (isair && !blockValue.Block.blockMaterial.IsLiquid)
				{
					this.stabilityCalcMainThread.BlockRemovedAt(_pos);
					Block block2 = blockValue.Block;
					if (block2.isMultiBlock)
					{
						for (int num13 = block2.multiBlockPos.Length - 1; num13 >= 0; num13--)
						{
							Vector3i vector3i2 = block2.multiBlockPos.Get(num13, blockValue.type, (int)blockValue.rotation);
							if (vector3i2.x != 0 || vector3i2.y != 0 || vector3i2.z != 0)
							{
								Vector3i vector3i3 = _pos + vector3i2;
								this.stabilityCalcMainThread.BlockRemovedAt(vector3i3);
							}
						}
					}
				}
				if (MeshDescription.bDebugStability)
				{
					for (int num14 = num2 - 1; num14 <= num2 + 1; num14++)
					{
						for (int num15 = num - 1; num15 <= num + 1; num15++)
						{
							Chunk chunkSync3 = base.GetChunkSync(num15, num14);
							if (chunkSync3 != null)
							{
								chunkSync3.NeedsRegeneration = true;
							}
						}
					}
				}
			}
		}
		if (flag)
		{
			this.chunkPosNeedsRegeneration(chunkSync, num5, num6, num7, _isChangeDensity || blockValue.Block.shape.IsTerrain() || block.shape.IsTerrain());
		}
		if (_isChangeBV && _isUpdateLight)
		{
			this.m_LightProcessorMainThread.RefreshSunlightAtLocalPos(chunkSync, num5, num7, true);
			byte light = chunkSync.GetLight(num5, _pos.y, num7, Chunk.LIGHT_TYPE.BLOCK);
			byte b;
			if (!blockValue.isair && _bv.isair)
			{
				chunkSync.SetLight(num5, _pos.y, num7, 0, Chunk.LIGHT_TYPE.BLOCK);
				this.m_LightProcessorMainThread.RefreshLightAtLocalPos(chunkSync, num5, _pos.y, num7, Chunk.LIGHT_TYPE.BLOCK);
				b = chunkSync.GetLight(num5, _pos.y, num7, Chunk.LIGHT_TYPE.BLOCK);
			}
			else
			{
				b = block.GetLightValue(_bv);
				chunkSync.SetLight(num5, _pos.y, num7, b, Chunk.LIGHT_TYPE.BLOCK);
			}
			if (b > light)
			{
				this.m_LightProcessorMainThread.SpreadLight(chunkSync, num5, _pos.y, num7, b, Chunk.LIGHT_TYPE.BLOCK, true);
			}
			else if (b < light)
			{
				this.m_LightProcessorMainThread.UnspreadLight(chunkSync, num5, _pos.y, num7, light, Chunk.LIGHT_TYPE.BLOCK);
			}
		}
		if (chunkSync.GetTextureFull(num5, _pos.y, num7, 0) != 0L && !blockValue.isair && _bv.isair)
		{
			chunkSync.SetTextureFull(num5, _pos.y, num7, 0L, 0);
		}
		if (this.OnBlockChangedDelegates != null)
		{
			this.OnBlockChangedDelegates(_pos, blockValue, density, textureFullArray, _bv);
		}
		return blockValue;
	}

	// Token: 0x0600561D RID: 22045 RVA: 0x00211CD4 File Offset: 0x0020FED4
	public void SetBlockRaw(Vector3i _worldBlockPos, BlockValue _blockValue)
	{
		Chunk chunkSync = base.GetChunkSync(World.toChunkXZ(_worldBlockPos.x), World.toChunkXZ(_worldBlockPos.z));
		if (chunkSync == null)
		{
			return;
		}
		chunkSync.SetBlockRaw(World.toBlockXZ(_worldBlockPos.x), _worldBlockPos.y, World.toBlockXZ(_worldBlockPos.z), _blockValue);
	}

	// Token: 0x0600561E RID: 22046 RVA: 0x00211D28 File Offset: 0x0020FF28
	public byte GetLight(Vector3i _blockPos, Chunk.LIGHT_TYPE type)
	{
		IChunk chunkFromWorldPos = base.GetChunkFromWorldPos(_blockPos);
		if (chunkFromWorldPos != null)
		{
			return chunkFromWorldPos.GetLight(World.toBlockXZ(_blockPos.x), World.toBlockY(_blockPos.y), World.toBlockXZ(_blockPos.z), type);
		}
		return 0;
	}

	// Token: 0x0600561F RID: 22047 RVA: 0x00211D6A File Offset: 0x0020FF6A
	public PropValue GetProp(int chunkX, int chunkZ, int propId)
	{
		Chunk chunkSync = base.GetChunkSync(chunkX, chunkZ);
		if (chunkSync == null)
		{
			return PropValue.AIR;
		}
		return chunkSync.GetProp(chunkX, chunkZ, propId);
	}

	// Token: 0x06005620 RID: 22048 RVA: 0x00211D86 File Offset: 0x0020FF86
	public PropValue GetProp(long chunkKey, int propId)
	{
		Chunk chunkSync = this.GetChunkSync(chunkKey);
		if (chunkSync == null)
		{
			return PropValue.AIR;
		}
		return chunkSync.GetProp(chunkKey, propId);
	}

	// Token: 0x06005621 RID: 22049 RVA: 0x001B4325 File Offset: 0x001B2525
	public PropValue GetProp(Vector2i chunkPos, int propId)
	{
		return IBlockAccess.DefaultGetProp(this, chunkPos, propId);
	}

	// Token: 0x06005622 RID: 22050 RVA: 0x001B432F File Offset: 0x001B252F
	public PropValue GetProp(PropRef propRef)
	{
		return IBlockAccess.DefaultGetProp(this, propRef);
	}

	// Token: 0x06005623 RID: 22051 RVA: 0x00211DA0 File Offset: 0x0020FFA0
	public PropValue SetProp(PropRef propRef, Vector3? position = null, Quaternion? rotation = null, Vector3? scale = null, BlockValue? blockValue = null)
	{
		return this.SetProp(propRef.ChunkPos, new int?(propRef.PropId), position, rotation, scale, blockValue);
	}

	// Token: 0x06005624 RID: 22052 RVA: 0x00211DC0 File Offset: 0x0020FFC0
	public PropValue SetProp(Vector2i chunkPos, int? propId = null, Vector3? position = null, Quaternion? rotation = null, Vector3? scale = null, BlockValue? blockValue = null)
	{
		Chunk chunk = (Chunk)base.GetChunkSync(chunkPos);
		PropValue propValue = ((propId != null) ? chunk.GetProp(chunkPos, propId.Value) : PropValue.AIR);
		PropValue propValue2 = chunk.SetProp(propId, position, rotation, scale, blockValue);
		if (propValue != propValue2)
		{
			Vector3i vector3i = Vector3i.Floor(propValue2.position);
			this.chunkPosNeedsRegeneration(chunk, vector3i.x, vector3i.y, vector3i.z, false);
		}
		if (!propValue2.IsAir)
		{
			return propValue2;
		}
		return PropValue.AIR;
	}

	// Token: 0x06005625 RID: 22053 RVA: 0x00211E48 File Offset: 0x00210048
	public void SetBlockValue(BlockValueRef blockValueRef, BlockValue blockValue)
	{
		switch (blockValueRef.Type)
		{
		case BlockValueRefType.None:
			return;
		case BlockValueRefType.Block:
			this.SetBlockRaw(blockValueRef.BlockPosition, blockValue);
			return;
		case BlockValueRefType.Prop:
			this.SetProp(blockValueRef.PropReference, null, null, null, new BlockValue?(blockValue));
			return;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	// Token: 0x06005626 RID: 22054 RVA: 0x00211EB4 File Offset: 0x002100B4
	public ChunkGameObject RemoveDisplayedChunkGameObject(long _key)
	{
		DictionarySave<long, ChunkGameObject> displayedChunkGameObjects = this.DisplayedChunkGameObjects;
		ChunkGameObject chunkGameObject;
		lock (displayedChunkGameObjects)
		{
			chunkGameObject = this.DisplayedChunkGameObjects[_key];
			this.DisplayedChunkGameObjects.Remove(_key);
		}
		return chunkGameObject;
	}

	// Token: 0x06005627 RID: 22055 RVA: 0x00211F08 File Offset: 0x00210108
	public void SetDisplayedChunkGameObject(long _key, ChunkGameObject _cgo)
	{
		DictionarySave<long, ChunkGameObject> displayedChunkGameObjects = this.DisplayedChunkGameObjects;
		lock (displayedChunkGameObjects)
		{
			this.DisplayedChunkGameObjects[_key] = _cgo;
		}
	}

	// Token: 0x06005628 RID: 22056 RVA: 0x00211F50 File Offset: 0x00210150
	public void ChunkPosNeedsRegeneration_DelayedStart()
	{
		this.delayedRegenCount++;
		if (this.delayedRegenCount == 1)
		{
			Dictionary<Chunk, int> dictionary = this.delayedRegenChunks;
			lock (dictionary)
			{
				this.delayedRegenChunks.Clear();
			}
		}
	}

	// Token: 0x06005629 RID: 22057 RVA: 0x00211FAC File Offset: 0x002101AC
	public void ChunkPosNeedsRegeneration_DelayedStop()
	{
		this.delayedRegenCount--;
		if (this.delayedRegenCount == 0)
		{
			Dictionary<Chunk, int> dictionary = this.delayedRegenChunks;
			lock (dictionary)
			{
				foreach (KeyValuePair<Chunk, int> keyValuePair in this.delayedRegenChunks)
				{
					keyValuePair.Key.NeedsRegenerationOrBits(keyValuePair.Value);
				}
				this.delayedRegenChunks.Clear();
			}
		}
	}

	// Token: 0x0600562A RID: 22058 RVA: 0x00212058 File Offset: 0x00210258
	[PublicizedFrom(EAccessModifier.Private)]
	public void chunkRegenerateAt(Chunk _c, int _yPos)
	{
		if (this.delayedRegenCount == 0)
		{
			_c.NeedsRegenerationAt = _yPos;
			return;
		}
		Dictionary<Chunk, int> dictionary = this.delayedRegenChunks;
		lock (dictionary)
		{
			int needsRegenerationAt;
			if (!this.delayedRegenChunks.TryGetValue(_c, out needsRegenerationAt))
			{
				needsRegenerationAt = _c.NeedsRegenerationAt;
				this.delayedRegenChunks.Add(_c, 0);
			}
			this.delayedRegenChunks[_c] = needsRegenerationAt | (1 << (_yPos >> 4));
		}
	}

	// Token: 0x0600562B RID: 22059 RVA: 0x002120DC File Offset: 0x002102DC
	[PublicizedFrom(EAccessModifier.Private)]
	public void chunkPosNeedsRegeneration(Chunk _chunk, int _blockX, int _blockY, int _blockZ, bool _bTerrainBlockChanged)
	{
		this.chunksNeedingRegThisCall.Clear();
		this.chunkRegenerateAt(_chunk, _blockY);
		this.chunksNeedingRegThisCall.Add(_chunk);
		if (_blockY > 0 && _blockY % 16 == 0)
		{
			this.chunkRegenerateAt(_chunk, _blockY - 1);
		}
		else if (_blockY < 255 && (_blockY + 1) % 16 == 0)
		{
			this.chunkRegenerateAt(_chunk, _blockY + 1);
		}
		if (_blockX == 15)
		{
			Chunk chunkSync = base.GetChunkSync(_chunk.X + 1, _chunk.Z);
			if (chunkSync != null)
			{
				this.chunkRegenerateAt(chunkSync, _blockY);
				this.chunksNeedingRegThisCall.Add(chunkSync);
				if (_blockY > 0 && _blockY % 16 == 0)
				{
					this.chunkRegenerateAt(chunkSync, _blockY - 1);
				}
				else if (_blockY < 255 && (_blockY + 1) % 16 == 0)
				{
					this.chunkRegenerateAt(chunkSync, _blockY + 1);
				}
			}
		}
		else if (_blockX == 0)
		{
			Chunk chunkSync2 = base.GetChunkSync(_chunk.X - 1, _chunk.Z);
			if (chunkSync2 != null)
			{
				this.chunkRegenerateAt(chunkSync2, _blockY);
				this.chunksNeedingRegThisCall.Add(chunkSync2);
				if (_blockY > 0 && _blockY % 16 == 0)
				{
					this.chunkRegenerateAt(chunkSync2, _blockY - 1);
				}
				else if (_blockY < 255 && (_blockY + 1) % 16 == 0)
				{
					this.chunkRegenerateAt(chunkSync2, _blockY + 1);
				}
			}
		}
		if (_blockZ == 0)
		{
			Chunk chunkSync3 = base.GetChunkSync(_chunk.X, _chunk.Z - 1);
			if (chunkSync3 != null)
			{
				this.chunkRegenerateAt(chunkSync3, _blockY);
				this.chunksNeedingRegThisCall.Add(chunkSync3);
				if (_blockY > 0 && _blockY % 16 == 0)
				{
					this.chunkRegenerateAt(chunkSync3, _blockY - 1);
				}
				else if (_blockY < 255 && (_blockY + 1) % 16 == 0)
				{
					this.chunkRegenerateAt(chunkSync3, _blockY + 1);
				}
			}
		}
		else if (_blockZ == 15)
		{
			Chunk chunkSync4 = base.GetChunkSync(_chunk.X, _chunk.Z + 1);
			if (chunkSync4 != null)
			{
				this.chunkRegenerateAt(chunkSync4, _blockY);
				this.chunksNeedingRegThisCall.Add(chunkSync4);
				if (_blockY > 0 && _blockY % 16 == 0)
				{
					this.chunkRegenerateAt(chunkSync4, _blockY - 1);
				}
				else if (_blockY < 255 && (_blockY + 1) % 16 == 0)
				{
					this.chunkRegenerateAt(chunkSync4, _blockY + 1);
				}
			}
		}
		if (_bTerrainBlockChanged)
		{
			if (_blockX == 0 && _blockZ == 0)
			{
				Chunk chunkSync5 = base.GetChunkSync(_chunk.X - 1, _chunk.Z - 1);
				if (chunkSync5 != null)
				{
					this.chunkRegenerateAt(chunkSync5, _blockY);
					this.chunksNeedingRegThisCall.Add(chunkSync5);
					if (_blockY > 0 && _blockY % 16 == 0)
					{
						this.chunkRegenerateAt(chunkSync5, _blockY - 1);
					}
					else if (_blockY < 255 && (_blockY + 1) % 16 == 0)
					{
						this.chunkRegenerateAt(chunkSync5, _blockY + 1);
					}
				}
			}
			if (_blockX == 0 && _blockZ == 15)
			{
				Chunk chunkSync6 = base.GetChunkSync(_chunk.X - 1, _chunk.Z + 1);
				if (chunkSync6 != null)
				{
					this.chunkRegenerateAt(chunkSync6, _blockY);
					this.chunksNeedingRegThisCall.Add(chunkSync6);
					if (_blockY > 0 && _blockY % 16 == 0)
					{
						this.chunkRegenerateAt(chunkSync6, _blockY - 1);
					}
					else if (_blockY < 255 && (_blockY + 1) % 16 == 0)
					{
						this.chunkRegenerateAt(chunkSync6, _blockY + 1);
					}
				}
			}
			if (_blockX == 15 && _blockZ == 0)
			{
				Chunk chunkSync7 = base.GetChunkSync(_chunk.X + 1, _chunk.Z - 1);
				if (chunkSync7 != null)
				{
					this.chunkRegenerateAt(chunkSync7, _blockY);
					this.chunksNeedingRegThisCall.Add(chunkSync7);
					if (_blockY > 0 && _blockY % 16 == 0)
					{
						this.chunkRegenerateAt(chunkSync7, _blockY - 1);
					}
					else if (_blockY < 255 && (_blockY + 1) % 16 == 0)
					{
						this.chunkRegenerateAt(chunkSync7, _blockY + 1);
					}
				}
			}
			if (_blockX == 15 && _blockZ == 15)
			{
				Chunk chunkSync8 = base.GetChunkSync(_chunk.X + 1, _chunk.Z + 1);
				if (chunkSync8 != null)
				{
					this.chunkRegenerateAt(chunkSync8, _blockY);
					this.chunksNeedingRegThisCall.Add(chunkSync8);
					if (_blockY > 0 && _blockY % 16 == 0)
					{
						this.chunkRegenerateAt(chunkSync8, _blockY - 1);
					}
					else if (_blockY < 255 && (_blockY + 1) % 16 == 0)
					{
						this.chunkRegenerateAt(chunkSync8, _blockY + 1);
					}
				}
			}
		}
		EntityPlayerLocal primaryPlayer = this.world.GetPrimaryPlayer();
		if (primaryPlayer != null && this.chunksNeedingRegThisCall.Count > 0)
		{
			Vector3i vector3i = World.worldToBlockPos(this.ToLocalPosition(primaryPlayer.GetPosition()));
			int num = World.toChunkXZ(vector3i.x);
			int num2 = World.toChunkXZ(vector3i.z);
			ChunkManager chunkManager = this.world.m_ChunkManager;
			chunkManager.ResetChunksToCopyInOneFrame();
			for (int i = 0; i < this.chunksNeedingRegThisCall.Count; i++)
			{
				Chunk chunk = this.chunksNeedingRegThisCall[i];
				int num3 = num - chunk.X;
				int num4 = num2 - chunk.Z;
				if (num3 < 0)
				{
					num3 = -num3;
				}
				if (num4 < 0)
				{
					num4 = -num4;
				}
				if (num3 <= 1 && num4 <= 1)
				{
					chunkManager.ChunksToCopyInOneFrame.Add(chunk);
				}
			}
		}
		this.chunksNeedingRegThisCall.Clear();
	}

	// Token: 0x0600562C RID: 22060 RVA: 0x00212568 File Offset: 0x00210768
	[PublicizedFrom(EAccessModifier.Private)]
	public void notifyBlocksOfNeighborChange(Vector3i _worldBlockPos, BlockValue _newBlockValue, BlockValue _oldBlockValue)
	{
		for (int i = 0; i < Vector3i.AllDirections.Length; i++)
		{
			this.notifyBlockOfNeighborChange(_worldBlockPos + Vector3i.AllDirections[i], _newBlockValue, _oldBlockValue, _worldBlockPos);
		}
	}

	// Token: 0x0600562D RID: 22061 RVA: 0x002125A4 File Offset: 0x002107A4
	[PublicizedFrom(EAccessModifier.Private)]
	public void notifyBlockOfNeighborChange(Vector3i _myBlockPos, BlockValue _newBlockValue, BlockValue _oldBlockValue, Vector3i _blockPosThatChanged)
	{
		if (this.world.IsRemote())
		{
			return;
		}
		BlockValue block = this.world.GetBlock(_myBlockPos);
		if (!block.isair)
		{
			block.Block.OnNeighborBlockChange(this.world, _myBlockPos, block, _blockPosThatChanged, _newBlockValue, _oldBlockValue);
		}
	}

	// Token: 0x0600562E RID: 22062 RVA: 0x002125ED File Offset: 0x002107ED
	public Vector3 ToWorldPosition(Vector3 _localPos)
	{
		return _localPos + this.Position;
	}

	// Token: 0x0600562F RID: 22063 RVA: 0x002125FC File Offset: 0x002107FC
	public Vector3 ToLocalPosition(Vector3 _worldPos)
	{
		_worldPos.x -= this.Position.x;
		_worldPos.y -= this.Position.y;
		_worldPos.z -= this.Position.z;
		return _worldPos;
	}

	// Token: 0x06005630 RID: 22064 RVA: 0x000147E2 File Offset: 0x000129E2
	public Vector3 ToLocalVector(Vector3 _vector)
	{
		return _vector;
	}

	// Token: 0x06005631 RID: 22065 RVA: 0x0021264C File Offset: 0x0021084C
	public long ToLocalKey(long _key)
	{
		int num = World.toChunkXZ(Mathf.FloorToInt(this.Position.x));
		int num2 = World.toChunkXZ(Mathf.FloorToInt(this.Position.z));
		int num3 = WorldChunkCache.extractX(_key) - num;
		int num4 = WorldChunkCache.extractZ(_key) - num2;
		return WorldChunkCache.MakeChunkKey(num3, num4);
	}

	// Token: 0x06005632 RID: 22066 RVA: 0x0021269C File Offset: 0x0021089C
	public List<BlockEntityData> GetBlockEntities(string _indexedBlockKey)
	{
		List<BlockEntityData> list = new List<BlockEntityData>();
		List<Chunk> chunkArrayCopySync = base.GetChunkArrayCopySync();
		for (int i = 0; i < chunkArrayCopySync.Count; i++)
		{
			List<Vector3i> list2 = chunkArrayCopySync[i].IndexedBlocks[_indexedBlockKey];
			if (list2 != null)
			{
				for (int j = 0; j < list2.Count; j++)
				{
					Vector3i vector3i = list2[j];
					Vector3i vector3i2 = chunkArrayCopySync[i].ToWorldPos(vector3i);
					BlockEntityData blockEntity = chunkArrayCopySync[i].GetBlockEntity(vector3i2);
					if (blockEntity != null)
					{
						list.Add(blockEntity);
					}
				}
			}
		}
		return list;
	}

	// Token: 0x06005633 RID: 22067 RVA: 0x0021272C File Offset: 0x0021092C
	public BlockEntityData GetBlockEntity(Vector3i _blockLocalPos)
	{
		IChunk chunkFromWorldPos = base.GetChunkFromWorldPos(_blockLocalPos);
		if (chunkFromWorldPos == null)
		{
			return null;
		}
		return chunkFromWorldPos.GetBlockEntity(_blockLocalPos);
	}

	// Token: 0x06005634 RID: 22068 RVA: 0x00212750 File Offset: 0x00210950
	public void DebugOnGUI(float middleX, float middleY, float size)
	{
		List<Chunk> chunkArrayCopySync = base.GetChunkArrayCopySync();
		Vector2 vector = new Vector2(float.MaxValue, float.MaxValue);
		Vector2 vector2 = new Vector2(float.MinValue, float.MinValue);
		for (int i = 0; i < chunkArrayCopySync.Count; i++)
		{
			Chunk chunk = chunkArrayCopySync[i];
			vector.x = Utils.FastMin((float)chunk.X, vector.x);
			vector.y = Utils.FastMin((float)chunk.Z, vector.y);
			vector2.x = Utils.FastMax((float)chunk.X, vector2.x);
			vector2.y = Utils.FastMax((float)chunk.Z, vector2.y);
		}
		vector *= size;
		vector2 *= size;
		float num = middleX + vector.x;
		if (num < 0f)
		{
			middleX -= num;
		}
		float num2 = middleY + vector.y;
		if (num2 < 0f)
		{
			middleY += num2;
		}
		num = middleX - vector2.x;
		if (num < 0f)
		{
			middleX += num;
		}
		num2 = middleY - vector2.y;
		if (num2 < 0f)
		{
			middleY -= num2;
		}
		for (int j = 0; j < chunkArrayCopySync.Count; j++)
		{
			Chunk chunk2 = chunkArrayCopySync[j];
			bool flag = this.DisplayedChunkGameObjects.ContainsKey(chunk2.Key);
			Color color = new Color(0.1f, 0.5f, 0.1f);
			Color black = Color.black;
			if (flag)
			{
				black = new Color(0.6f, 0.6f, 0.6f);
			}
			if (chunk2.NeedsDecoration)
			{
				color = Color.red;
			}
			else if (chunk2.NeedsLightCalculation)
			{
				color = new Color(0.7f, 0.7f, 0f);
			}
			else if (chunk2.NeedsRegeneration)
			{
				color = new Color(0.1f, 0.1f, 0.7f);
			}
			else if (chunk2.NeedsCopying)
			{
				color = new Color(0.7f, 0.1f, 0.7f);
			}
			else if (chunk2.NeedsOnlyCollisionMesh)
			{
				color = Color.gray;
			}
			color.a = 0.7f;
			GUIUtils.DrawFilledRect(new Rect(middleX + (float)chunk2.X * size - size * 0.5f, middleY - (float)chunk2.Z * size - size * 0.5f, size, size), color, true, black);
		}
	}

	// Token: 0x06005635 RID: 22069 RVA: 0x002129BA File Offset: 0x00210BBA
	public void SnapTerrainToPositionAroundLocal(Vector3i _worldPos)
	{
		this.SnapTerrainToPositionAroundRPC(null, _worldPos);
	}

	// Token: 0x06005636 RID: 22070 RVA: 0x002129C4 File Offset: 0x00210BC4
	public void SnapTerrainToPositionAroundRPC(WorldBase _world, Vector3i _worldPos)
	{
		if (!this.GetBlock(_worldPos).Block.shape.IsTerrain())
		{
			return;
		}
		this.snapTerrainToPosition(_world, _worldPos, false, false);
		this.snapTerrainToPosition(_world, _worldPos + Vector3i.right, false, true);
		this.snapTerrainToPosition(_world, _worldPos - Vector3i.right, false, true);
		this.snapTerrainToPosition(_world, _worldPos + Vector3i.forward, false, true);
		this.snapTerrainToPosition(_world, _worldPos - Vector3i.forward, false, true);
	}

	// Token: 0x06005637 RID: 22071 RVA: 0x00212A47 File Offset: 0x00210C47
	public void SnapTerrainToPositionAtLocal(Vector3i _worldPos, bool _bLiftUpTerrainByOneIfNeeded, bool _bUseHalfTerrainDensity)
	{
		this.snapTerrainToPosition(null, _worldPos, _bLiftUpTerrainByOneIfNeeded, _bUseHalfTerrainDensity);
	}

	// Token: 0x06005638 RID: 22072 RVA: 0x00212A54 File Offset: 0x00210C54
	[PublicizedFrom(EAccessModifier.Private)]
	public void snapTerrainToPosition(WorldBase _world, Vector3i _worldPos, bool _bLiftUpTerrainByOneIfNeeded, bool _bUseHalfTerrainDensity)
	{
		if (_worldPos.y < 1)
		{
			return;
		}
		BlockValue block = this.GetBlock(_worldPos);
		if (!block.Block.shape.IsTerrain())
		{
			if (!_bLiftUpTerrainByOneIfNeeded)
			{
				return;
			}
			if (!block.isair)
			{
				return;
			}
			BlockValue block2 = this.GetBlock(_worldPos - Vector3i.up);
			if (block2.Block.shape.IsTerrain())
			{
				sbyte density = this.GetDensity(_worldPos);
				sbyte b = (_bUseHalfTerrainDensity ? (MarchingCubes.DensityTerrain / 2) : MarchingCubes.DensityTerrain);
				if (_world == null)
				{
					this.SetBlockRaw(_worldPos, block2);
					if (density > b)
					{
						this.SetDensityRaw(_worldPos, b);
						return;
					}
				}
				else
				{
					if (density > b)
					{
						_world.SetBlockRPC(_worldPos, block2, b);
						return;
					}
					_world.SetBlockRPC(_worldPos, block2);
					return;
				}
			}
		}
		else
		{
			if (this.GetBlock(_worldPos + Vector3i.up).Block.IsTerrainDecoration)
			{
				return;
			}
			sbyte density2 = this.GetDensity(_worldPos);
			sbyte b2 = (_bUseHalfTerrainDensity ? (MarchingCubes.DensityTerrain / 2) : MarchingCubes.DensityTerrain);
			if (density2 > b2)
			{
				if (_world == null)
				{
					this.SetDensityRaw(_worldPos, b2);
					return;
				}
				_world.SetBlockRPC(_worldPos, b2);
			}
		}
	}

	// Token: 0x06005639 RID: 22073 RVA: 0x00212B74 File Offset: 0x00210D74
	public void InvokeOnBlockDamagedDelegates(BlockValueRef _bvRef, BlockValue _blockValue, int _damage, int _attackerEntityId)
	{
		if (this.OnBlockDamagedDelegates != null)
		{
			this.OnBlockDamagedDelegates(_bvRef, _blockValue, _damage, _attackerEntityId);
		}
	}

	// Token: 0x0600563A RID: 22074 RVA: 0x0001FF61 File Offset: 0x0001E161
	public bool Overlaps(Bounds _boundsInWorldCoord)
	{
		return true;
	}

	// Token: 0x0600563B RID: 22075 RVA: 0x00212B90 File Offset: 0x00210D90
	public void OnChunkDisplayed(long _key, bool _isDisplayed)
	{
		if (this.OnChunkVisibleDelegates != null)
		{
			this.OnChunkVisibleDelegates(_key, _isDisplayed);
		}
		if (!this.bFinishedDisplayingDelegateCalled && this.chunkKeysNeedDisplaying != null)
		{
			this.chunkKeysNeedDisplaying.Remove(_key);
			if (this.chunkKeysNeedDisplaying.Count == 0)
			{
				this.bFinishedDisplayingDelegateCalled = true;
				if (this.OnChunksFinishedDisplayingDelegates != null)
				{
					this.OnChunksFinishedDisplayingDelegates();
				}
			}
		}
	}

	// Token: 0x0600563C RID: 22076 RVA: 0x00212BF8 File Offset: 0x00210DF8
	public void CheckCollisionWithBlocks(Entity _entity)
	{
		Vector3 vector = this.ToLocalPosition(_entity.boundingBox.min + new Vector3(0.001f, 0.001f, 0.001f));
		Vector3 vector2 = this.ToLocalPosition(_entity.boundingBox.max - new Vector3(0.001f, 0.001f, 0.001f));
		int num = Utils.Fastfloor(vector.x - 0.5f);
		int num2 = Utils.Fastfloor(vector.y - 0.5f);
		int num3 = Utils.Fastfloor(vector.z - 0.5f);
		int num4 = Utils.Fastfloor(vector2.x + 0.5f);
		int num5 = Utils.Fastfloor(vector2.y + 0.5f);
		int num6 = Utils.Fastfloor(vector2.z + 0.5f);
		Bounds bounds = default(Bounds);
		bounds.SetMinMax(vector, vector2);
		bounds.Expand(new Vector3(0.05f, 0.05f, 0.05f));
		CharacterControllerAbstract characterController = _entity.m_characterController;
		float num7;
		if (characterController != null)
		{
			num7 = characterController.GetSkinWidth();
		}
		else
		{
			num7 = 0.08f;
		}
		bounds.min = new Vector3(bounds.min.x, bounds.min.y - num7, bounds.min.z);
		if (num2 <= 0)
		{
			num2 = 1;
		}
		if (num5 >= 256)
		{
			num5 = 255;
		}
		IChunk chunk = null;
		for (int i = num; i <= num4; i++)
		{
			int j = num3;
			while (j <= num6)
			{
				int num8 = World.toChunkXZ(i);
				int num9 = World.toChunkXZ(j);
				if (chunk != null && chunk.X == num8 && chunk.Z == num9)
				{
					goto IL_01A8;
				}
				chunk = base.GetChunkSync(num8, num9);
				if (chunk != null)
				{
					goto IL_01A8;
				}
				IL_027C:
				j++;
				continue;
				IL_01A8:
				int num10 = World.toBlockXZ(i);
				int num11 = World.toBlockXZ(j);
				for (int k = num2; k <= num5; k++)
				{
					BlockValue blockValue = chunk.GetBlock(num10, k, num11);
					if (!blockValue.isair)
					{
						Block block = blockValue.Block;
						if (block.IsCheckCollideWithEntity)
						{
							Vector3i vector3i = new Vector3i(i, k, j);
							if (block.isMultiBlock && blockValue.ischild)
							{
								Vector3i parentPos = block.multiBlockPos.GetParentPos(vector3i, blockValue);
								blockValue = this.world.GetBlock(parentPos);
								vector3i = parentPos;
							}
							if (block.HasCollidingAABB(blockValue, vector3i.x, vector3i.y, vector3i.z, 0f, bounds))
							{
								block.OnEntityCollidedWithBlock(this.world, vector3i, blockValue, _entity);
							}
						}
					}
				}
				goto IL_027C;
			}
		}
	}

	// Token: 0x0600563D RID: 22077 RVA: 0x00212E9F File Offset: 0x0021109F
	public void Save()
	{
		if (this.ChunkProvider != null)
		{
			this.ChunkProvider.SaveAll();
		}
	}

	// Token: 0x0600563E RID: 22078 RVA: 0x00212EB4 File Offset: 0x002110B4
	public int GetBlockFaceTexture(Vector3i _blockPos, BlockFace _blockFace, int _channel)
	{
		Chunk chunk = (Chunk)base.GetChunkFromWorldPos(_blockPos);
		if (chunk == null)
		{
			return 0;
		}
		return chunk.GetBlockFaceTexture(World.toBlockXZ(_blockPos.x), World.toBlockY(_blockPos.y), World.toBlockXZ(_blockPos.z), _blockFace, _channel);
	}

	// Token: 0x0600563F RID: 22079 RVA: 0x00212EFC File Offset: 0x002110FC
	public void SetBlockFaceTexture(Vector3i _blockPos, BlockFace _blockFace, int _textureIdx, int _channel)
	{
		Chunk chunk = (Chunk)base.GetChunkFromWorldPos(_blockPos);
		if (chunk == null)
		{
			return;
		}
		int num = World.toBlockXZ(_blockPos.x);
		int num2 = World.toBlockY(_blockPos.y);
		int num3 = World.toBlockXZ(_blockPos.z);
		TextureFullArray textureFullArray = chunk.GetTextureFullArray(num, num2, num3, false);
		chunk.SetBlockFaceTexture(num, num2, num3, _blockFace, _textureIdx, _channel);
		this.chunkPosNeedsRegeneration(chunk, num, num2, num3, false);
		if (this.OnBlockChangedDelegates != null)
		{
			BlockValue block = this.GetBlock(_blockPos);
			this.OnBlockChangedDelegates(_blockPos, block, this.GetDensity(_blockPos), textureFullArray, block);
		}
	}

	// Token: 0x06005640 RID: 22080 RVA: 0x00212F90 File Offset: 0x00211190
	public void SetTextureFull(Vector3i _blockPos, long _textureFull, int channel)
	{
		Chunk chunk = (Chunk)base.GetChunkFromWorldPos(_blockPos);
		if (chunk == null)
		{
			return;
		}
		int num = World.toBlockXZ(_blockPos.x);
		int num2 = World.toBlockY(_blockPos.y);
		int num3 = World.toBlockXZ(_blockPos.z);
		TextureFullArray textureFullArray = chunk.GetTextureFullArray(num, num2, num3, false);
		chunk.SetTextureFull(num, num2, num3, _textureFull, channel);
		this.chunkPosNeedsRegeneration(chunk, num, num2, num3, false);
		if (this.OnBlockChangedDelegates != null)
		{
			BlockValue block = this.GetBlock(_blockPos);
			this.OnBlockChangedDelegates(_blockPos, block, this.GetDensity(_blockPos), textureFullArray, block);
		}
	}

	// Token: 0x06005641 RID: 22081 RVA: 0x00213020 File Offset: 0x00211220
	public void SetTextureFull(BlockValueRef _bvRef, long _textureFull, int channel)
	{
		switch (_bvRef.Type)
		{
		case BlockValueRefType.None:
			return;
		case BlockValueRefType.Block:
			this.SetTextureFull(_bvRef.BlockPosition, _textureFull, channel);
			return;
		case BlockValueRefType.Prop:
			return;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	// Token: 0x06005642 RID: 22082 RVA: 0x00213060 File Offset: 0x00211260
	public void SetTextureFullArray(Vector3i _blockPos, TextureFullArray _textureFull)
	{
		Chunk chunk = (Chunk)base.GetChunkFromWorldPos(_blockPos);
		if (chunk == null)
		{
			return;
		}
		int num = World.toBlockXZ(_blockPos.x);
		int num2 = World.toBlockY(_blockPos.y);
		int num3 = World.toBlockXZ(_blockPos.z);
		TextureFullArray setTextureFullArray = chunk.GetSetTextureFullArray(num, num2, num3, _textureFull);
		this.chunkPosNeedsRegeneration(chunk, num, num2, num3, false);
		if (this.OnBlockChangedDelegates != null)
		{
			BlockValue block = this.GetBlock(_blockPos);
			this.OnBlockChangedDelegates(_blockPos, block, this.GetDensity(_blockPos), setTextureFullArray, block);
		}
	}

	// Token: 0x06005643 RID: 22083 RVA: 0x002130E4 File Offset: 0x002112E4
	public void SetTextureFullArray(BlockValueRef _bvRef, TextureFullArray _textureFull)
	{
		switch (_bvRef.Type)
		{
		case BlockValueRefType.None:
			return;
		case BlockValueRefType.Block:
			this.SetTextureFullArray(_bvRef.BlockPosition, _textureFull);
			return;
		case BlockValueRefType.Prop:
			return;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	// Token: 0x06005644 RID: 22084 RVA: 0x00213124 File Offset: 0x00211324
	public long GetTextureFull(Vector3i _blockPos)
	{
		Chunk chunk = (Chunk)base.GetChunkFromWorldPos(_blockPos);
		if (chunk == null)
		{
			return 0L;
		}
		return chunk.GetTextureFull(World.toBlockXZ(_blockPos.x), World.toBlockY(_blockPos.y), World.toBlockXZ(_blockPos.z), 0);
	}

	// Token: 0x06005645 RID: 22085 RVA: 0x0021316C File Offset: 0x0021136C
	public long GetTextureFull(BlockValueRef _bvRef)
	{
		switch (_bvRef.Type)
		{
		case BlockValueRefType.None:
			return 0L;
		case BlockValueRefType.Block:
			return this.GetTextureFull(_bvRef.BlockPosition);
		case BlockValueRefType.Prop:
			return 0L;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	// Token: 0x06005646 RID: 22086 RVA: 0x002131AC File Offset: 0x002113AC
	public TextureFullArray GetTextureFullArray(Vector3i _blockPos)
	{
		Chunk chunk = (Chunk)base.GetChunkFromWorldPos(_blockPos);
		if (chunk == null)
		{
			return TextureFullArray.Default;
		}
		return chunk.GetTextureFullArray(World.toBlockXZ(_blockPos.x), World.toBlockY(_blockPos.y), World.toBlockXZ(_blockPos.z), true);
	}

	// Token: 0x06005647 RID: 22087 RVA: 0x002131F8 File Offset: 0x002113F8
	public TextureFullArray GetTextureFullArray(BlockValueRef _bvRef)
	{
		switch (_bvRef.Type)
		{
		case BlockValueRefType.None:
			return TextureFullArray.Default;
		case BlockValueRefType.Block:
			return this.GetTextureFullArray(_bvRef.BlockPosition);
		case BlockValueRefType.Prop:
			return TextureFullArray.Default;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	// Token: 0x06005648 RID: 22088 RVA: 0x0021323E File Offset: 0x0021143E
	public void MGTest()
	{
		this.meshGenerator.Test();
	}

	// Token: 0x06005649 RID: 22089 RVA: 0x0021324C File Offset: 0x0021144C
	public void LogCurrentChunkRegenerationState()
	{
		object obj = this.regenerationThreadDiagnosticLock;
		lock (obj)
		{
			TimeSpan timeSpan = DateTime.UtcNow - this.regenerateThreadTimestamp;
			Log.Out(string.Format("[ChunkGenState] ChunkCluster Current Mesh Regeneration State - Chunk: {0}, VML Index: {1}, Regeneration State: {2}, Time since last state change: {3:F3}", new object[] { this.currentChunkKey, this.currentChunkVMLIndex, this.regenerateThreadState, timeSpan.TotalSeconds }));
		}
	}

	// Token: 0x0600564A RID: 22090 RVA: 0x002132E8 File Offset: 0x002114E8
	[PublicizedFrom(EAccessModifier.Private)]
	public void UpdateRegenerationDiagnostic(ChunkCluster.ChunkRegenerationState state)
	{
		object obj = this.regenerationThreadDiagnosticLock;
		lock (obj)
		{
			if (state != this.regenerateThreadState)
			{
				this.regenerateThreadState = state;
				this.regenerateThreadTimestamp = DateTime.UtcNow;
			}
		}
	}

	// Token: 0x0600564B RID: 22091 RVA: 0x00213340 File Offset: 0x00211540
	public void ClearStabilityForChunks(HashSetLong chunks)
	{
		this.stabilityCalcMainThread.ClearChunkStabilityQueues(chunks);
		this.world.ClearFallingBlocksForChunks(chunks);
	}

	// Token: 0x040042CA RID: 17098
	public static readonly IReadOnlyDictionary<string, int> LayerMappingTable = new Dictionary<string, int>
	{
		{ "terraincollision", 16 },
		{ "nocollision", 14 },
		{ "grass", 18 },
		{ "Glass", 30 },
		{ "water", 4 },
		{ "terrain", 28 }
	};

	// Token: 0x040042D0 RID: 17104
	[PublicizedFrom(EAccessModifier.Private)]
	public bool bFinishedLoadingDelegateCalled;

	// Token: 0x040042D1 RID: 17105
	[PublicizedFrom(EAccessModifier.Private)]
	public HashSetLong chunkKeysNeedLoading;

	// Token: 0x040042D2 RID: 17106
	[PublicizedFrom(EAccessModifier.Private)]
	public bool bFinishedDisplayingDelegateCalled;

	// Token: 0x040042D3 RID: 17107
	[PublicizedFrom(EAccessModifier.Private)]
	public HashSetLong chunkKeysNeedDisplaying;

	// Token: 0x040042D4 RID: 17108
	public string Name;

	// Token: 0x040042D5 RID: 17109
	public bool IsFixedSize;

	// Token: 0x040042D6 RID: 17110
	public int LayerMappingId;

	// Token: 0x040042D7 RID: 17111
	public DictionarySave<long, ChunkGameObject> DisplayedChunkGameObjects = new DictionarySave<long, ChunkGameObject>();

	// Token: 0x040042D8 RID: 17112
	[PublicizedFrom(EAccessModifier.Private)]
	public long currentChunkKey;

	// Token: 0x040042D9 RID: 17113
	[PublicizedFrom(EAccessModifier.Private)]
	public int currentChunkVMLIndex;

	// Token: 0x040042DA RID: 17114
	[PublicizedFrom(EAccessModifier.Private)]
	public object regenerationThreadDiagnosticLock = new object();

	// Token: 0x040042DB RID: 17115
	[PublicizedFrom(EAccessModifier.Private)]
	public ChunkCluster.ChunkRegenerationState regenerateThreadState;

	// Token: 0x040042DC RID: 17116
	[PublicizedFrom(EAccessModifier.Private)]
	public DateTime regenerateThreadTimestamp;

	// Token: 0x040042DD RID: 17117
	public Vector3 Position;

	// Token: 0x040042DE RID: 17118
	[PublicizedFrom(EAccessModifier.Private)]
	public ILightProcessor m_LightProcessorMainThread;

	// Token: 0x040042DF RID: 17119
	[PublicizedFrom(EAccessModifier.Private)]
	public ILightProcessor m_LightProcessorLightingThread;

	// Token: 0x040042E0 RID: 17120
	[PublicizedFrom(EAccessModifier.Private)]
	public StabilityCalculator stabilityCalcMainThread;

	// Token: 0x040042E1 RID: 17121
	[PublicizedFrom(EAccessModifier.Private)]
	public StabilityInitializer stabilityCalcLightingThread;

	// Token: 0x040042E2 RID: 17122
	[PublicizedFrom(EAccessModifier.Private)]
	public ChunkCacheNeighborChunks nChunks;

	// Token: 0x040042E3 RID: 17123
	[PublicizedFrom(EAccessModifier.Private)]
	public ChunkCacheNeighborBlocks nBlocks;

	// Token: 0x040042E4 RID: 17124
	[PublicizedFrom(EAccessModifier.Private)]
	public MeshGenerator meshGenerator;

	// Token: 0x040042E5 RID: 17125
	[PublicizedFrom(EAccessModifier.Private)]
	public World world;

	// Token: 0x040042E6 RID: 17126
	public IChunkProvider ChunkProvider;

	// Token: 0x040042E7 RID: 17127
	[PublicizedFrom(EAccessModifier.Private)]
	public List<SBlockPosValue> multiBlockList = new List<SBlockPosValue>();

	// Token: 0x040042E8 RID: 17128
	[PublicizedFrom(EAccessModifier.Private)]
	public bool isInNotify;

	// Token: 0x040042E9 RID: 17129
	[PublicizedFrom(EAccessModifier.Private)]
	public List<Chunk> chunksNeedingRegThisCall = new List<Chunk>();

	// Token: 0x040042EA RID: 17130
	[PublicizedFrom(EAccessModifier.Private)]
	public Dictionary<Chunk, int> delayedRegenChunks = new Dictionary<Chunk, int>();

	// Token: 0x040042EB RID: 17131
	[PublicizedFrom(EAccessModifier.Private)]
	public int delayedRegenCount;

	// Token: 0x040042EC RID: 17132
	[PublicizedFrom(EAccessModifier.Private)]
	public List<Bounds> aabbList = new List<Bounds>();

	// Token: 0x02000B35 RID: 2869
	// (Invoke) Token: 0x0600564E RID: 22094
	public delegate void OnBlockDamagedDelegate(BlockValueRef _bvRef, BlockValue _blockValue, int _damage, int _attackerEntityId);

	// Token: 0x02000B36 RID: 2870
	// (Invoke) Token: 0x06005652 RID: 22098
	public delegate void OnChunksFinishedLoadingDelegate();

	// Token: 0x02000B37 RID: 2871
	// (Invoke) Token: 0x06005656 RID: 22102
	public delegate void OnChunksFinishedDisplayingDelegate();

	// Token: 0x02000B38 RID: 2872
	// (Invoke) Token: 0x0600565A RID: 22106
	public delegate void OnChunkVisibleDelegate(long _key, bool _isDisplayed);

	// Token: 0x02000B39 RID: 2873
	// (Invoke) Token: 0x0600565E RID: 22110
	public delegate void OnBlockChangedDelegate(Vector3i pos, BlockValue bvOld, sbyte densOld, TextureFullArray texOld, BlockValue bvNew);

	// Token: 0x02000B3A RID: 2874
	[PublicizedFrom(EAccessModifier.Private)]
	public enum ChunkRegenerationState : byte
	{
		// Token: 0x040042EE RID: 17134
		Start,
		// Token: 0x040042EF RID: 17135
		FindingMeshLayer,
		// Token: 0x040042F0 RID: 17136
		GeneratingMeshLayer,
		// Token: 0x040042F1 RID: 17137
		AddingMeshLayer,
		// Token: 0x040042F2 RID: 17138
		Complete
	}
}
