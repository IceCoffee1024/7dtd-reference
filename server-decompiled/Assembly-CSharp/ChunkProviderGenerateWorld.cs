using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

// Token: 0x02000B4E RID: 2894
public abstract class ChunkProviderGenerateWorld : ChunkProviderAbstract
{
	// Token: 0x06005713 RID: 22291 RVA: 0x00219768 File Offset: 0x00217968
	[PublicizedFrom(EAccessModifier.Private)]
	public void DiagnosticGenerationStart(long _chunkKey)
	{
		object obj = this.diagnosticLock;
		lock (obj)
		{
			this.lastGenerationStartChunk = _chunkKey;
			this.lastGenerationStartTimestamp = DateTime.UtcNow;
		}
	}

	// Token: 0x06005714 RID: 22292 RVA: 0x002197B4 File Offset: 0x002179B4
	[PublicizedFrom(EAccessModifier.Private)]
	public void DiagnosticGenerationEnd(long _chunkKey)
	{
		object obj = this.diagnosticLock;
		lock (obj)
		{
			this.lastGenerationEndChunk = _chunkKey;
			this.lastGenerationEndTimestamp = DateTime.UtcNow;
		}
	}

	// Token: 0x06005715 RID: 22293 RVA: 0x00219800 File Offset: 0x00217A00
	public ChunkProviderGenerateWorld(string _levelName, PathAbstractions.AbstractedLocation _worldLocation, bool _bClientMode = false)
	{
		this.bClientMode = _bClientMode;
		this.levelName = _levelName;
		this.worldLocation = _worldLocation;
		this.bDecorationsEnabled = true;
	}

	// Token: 0x06005716 RID: 22294 RVA: 0x00219867 File Offset: 0x00217A67
	public override DynamicPrefabDecorator GetDynamicPrefabDecorator()
	{
		return this.prefabDecorator;
	}

	// Token: 0x06005717 RID: 22295 RVA: 0x0021986F File Offset: 0x00217A6F
	public override EventPrefabs GetEventPrefabs()
	{
		return this.eventPrefabs;
	}

	// Token: 0x06005718 RID: 22296 RVA: 0x00219877 File Offset: 0x00217A77
	public override IEnumerator Init(World _world)
	{
		this.world = _world;
		this.prefabDecorator = new DynamicPrefabDecorator(_world.m_PrefabCache);
		yield return this.prefabDecorator.Load(this.worldLocation.FullPath, false);
		yield return null;
		this.spawnPointManager = new SpawnPointManager(true);
		if (!this.bClientMode)
		{
			yield return null;
			this.spawnPointManager.Load(this.worldLocation.FullPath);
		}
		if (!this.bClientMode)
		{
			this.threadInfo = ThreadManager.StartThread("GenerateChunks", null, new ThreadManager.ThreadFunctionLoopDelegate(this.GenerateChunksThread), null, null, null, true, false);
		}
		yield return null;
		yield break;
	}

	// Token: 0x06005719 RID: 22297 RVA: 0x00219890 File Offset: 0x00217A90
	public override void SaveAll()
	{
		if (this.bClientMode)
		{
			return;
		}
		if (this.world.IsEditor())
		{
			this.GetDynamicPrefabDecorator().Save(this.worldLocation.FullPath);
			this.spawnPointManager.Save(this.worldLocation.FullPath);
			return;
		}
		if (this.m_RegionFileManager != null)
		{
			this.m_RegionFileManager.MakePersistent(this.world.ChunkCache, false);
			this.m_RegionFileManager.WaitSaveDone();
		}
		EventPrefabs eventPrefabs = this.GetEventPrefabs();
		if (eventPrefabs == null)
		{
			return;
		}
		eventPrefabs.Save(true);
	}

	// Token: 0x0600571A RID: 22298 RVA: 0x00219920 File Offset: 0x00217B20
	public override void SaveRandomChunks(int count, ulong _curWorldTimeInTicks, ArraySegment<long> _activeChunkSet)
	{
		if (this.bClientMode)
		{
			return;
		}
		GameRandom gameRandom = GameManager.Instance.World.GetGameRandom();
		int i = _activeChunkSet.Offset;
		while (i < _activeChunkSet.Count)
		{
			Chunk chunkSync = this.world.ChunkCache.GetChunkSync(_activeChunkSet.Array[i]);
			if (chunkSync != null && chunkSync.NeedsSaving && !chunkSync.NeedsDecoration && !chunkSync.InProgressDecorating && !chunkSync.NeedsLightCalculation && !chunkSync.InProgressLighting && _curWorldTimeInTicks - chunkSync.SavedInWorldTicks > 400UL && gameRandom.RandomFloat < 0.3f)
			{
				Chunk chunk = chunkSync;
				lock (chunk)
				{
					if (chunkSync.IsLocked)
					{
						goto IL_00E5;
					}
					chunkSync.InProgressSaving = true;
				}
				this.m_RegionFileManager.SaveChunkSnapshot(chunkSync, false);
				count--;
				chunkSync.InProgressSaving = false;
				goto IL_00E1;
			}
			goto IL_00E1;
			IL_00E5:
			i++;
			continue;
			IL_00E1:
			if (count > 0)
			{
				goto IL_00E5;
			}
			break;
		}
	}

	// Token: 0x0600571B RID: 22299 RVA: 0x00219A34 File Offset: 0x00217C34
	public override void ClearCaches()
	{
		if (this.bClientMode)
		{
			return;
		}
		this.m_RegionFileManager.ClearCaches();
	}

	// Token: 0x0600571C RID: 22300 RVA: 0x00219A4A File Offset: 0x00217C4A
	public HashSetLong ResetAllChunks(ChunkProtectionLevel excludedProtectionLevels, EnumResetUnprotectedChunksGroupingMode _groupingMode = EnumResetUnprotectedChunksGroupingMode.GroupedPOIs)
	{
		return this.m_RegionFileManager.ResetAllChunks(excludedProtectionLevels, _groupingMode);
	}

	// Token: 0x0600571D RID: 22301 RVA: 0x00219A59 File Offset: 0x00217C59
	public HashSetLong ResetRegion(int _regionX, int _regionZ, ChunkProtectionLevel excludedProtectionLevels, EnumResetUnprotectedChunksGroupingMode _groupingMode = EnumResetUnprotectedChunksGroupingMode.GroupedPOIs)
	{
		return this.m_RegionFileManager.ResetRegion(_regionX, _regionZ, excludedProtectionLevels, _groupingMode);
	}

	// Token: 0x0600571E RID: 22302 RVA: 0x00219A6B File Offset: 0x00217C6B
	public void RequestChunkReset(long _chunkKey)
	{
		this.m_RegionFileManager.RequestChunkReset(_chunkKey);
	}

	// Token: 0x0600571F RID: 22303 RVA: 0x00219A79 File Offset: 0x00217C79
	public void MainThreadCacheProtectedPositions()
	{
		this.m_RegionFileManager.MainThreadCacheProtectedPositions();
	}

	// Token: 0x06005720 RID: 22304 RVA: 0x00219A86 File Offset: 0x00217C86
	public void SaveChunkAgeDebugTexture(float rangeInDays)
	{
		this.m_RegionFileManager.SaveChunkAgeDebugTexture(rangeInDays);
	}

	// Token: 0x06005721 RID: 22305 RVA: 0x00219A94 File Offset: 0x00217C94
	public void IterateChunkExpiryTimes(Action<long, ulong> action)
	{
		this.m_RegionFileManager.IterateChunkExpiryTimes(action);
	}

	// Token: 0x1700095B RID: 2395
	// (get) Token: 0x06005722 RID: 22306 RVA: 0x00219AA2 File Offset: 0x00217CA2
	public IReadOnlyCollection<LongSetGroups.Group> ChunkGroups
	{
		get
		{
			return this.m_RegionFileManager.ChunkGroups;
		}
	}

	// Token: 0x06005723 RID: 22307 RVA: 0x00219AB0 File Offset: 0x00217CB0
	public override void RequestChunk(int _x, int _y)
	{
		if (this.bClientMode)
		{
			return;
		}
		object syncRoot = ((ICollection)this.m_ChunkQueue.list).SyncRoot;
		lock (syncRoot)
		{
			long num = WorldChunkCache.MakeChunkKey(_x, _y);
			if (this.m_ChunkQueue.hashSet.Contains(num))
			{
				return;
			}
			this.m_ChunkQueue.Add(num);
		}
		this.m_WaitHandle.Set();
	}

	// Token: 0x06005724 RID: 22308 RVA: 0x00219B34 File Offset: 0x00217D34
	public override HashSetList<long> GetRequestedChunks()
	{
		return this.m_ChunkQueue;
	}

	// Token: 0x06005725 RID: 22309 RVA: 0x00219B3C File Offset: 0x00217D3C
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void generateTerrain(World _world, Chunk _chunk, GameRandom _random)
	{
		this.m_TerrainGenerator.GenerateTerrain(_world, _chunk, _random, Vector3i.zero, Vector3i.zero, false, false);
	}

	// Token: 0x06005726 RID: 22310 RVA: 0x00219B58 File Offset: 0x00217D58
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void generateTerrain(World _world, Chunk _chunk, GameRandom _random, Vector3i _areaStart, Vector3i _areaSize, bool _bFillEmptyBlocks, bool _isReset)
	{
		this.m_TerrainGenerator.GenerateTerrain(_world, _chunk, _random, _areaStart, _areaSize, _bFillEmptyBlocks, _isReset);
	}

	// Token: 0x06005727 RID: 22311 RVA: 0x00219B70 File Offset: 0x00217D70
	public bool GenerateSingleChunk(ChunkCluster cc, long key, bool _forceRebuild = false)
	{
		if (!_forceRebuild && cc.ContainsChunkSync(key))
		{
			return false;
		}
		Chunk chunk = null;
		if (this.m_RegionFileManager.ContainsChunkSync(key))
		{
			chunk = this.m_RegionFileManager.GetChunkSync(key);
			this.m_RegionFileManager.RemoveChunkSync(key);
		}
		if (_forceRebuild)
		{
			chunk = cc.GetChunkSync(key);
			if (chunk != null)
			{
				chunk.RemoveBlockEntityTransforms();
				chunk.Reset();
			}
		}
		if (_forceRebuild || chunk == null)
		{
			int num = WorldChunkCache.extractX(key);
			int num2 = WorldChunkCache.extractZ(key);
			if (chunk == null)
			{
				chunk = MemoryPools.PoolChunks.AllocSync(true);
			}
			if (chunk != null)
			{
				chunk.X = num;
				chunk.Z = num2;
				GameRandom gameRandom = Utils.RandomFromSeedOnPos(num, num2, this.world.Seed);
				this.generateTerrain(this.world, chunk, gameRandom);
				GameRandomManager.Instance.FreeGameRandom(gameRandom);
				if (!this.bDecorationsEnabled)
				{
					chunk.NeedsDecoration = false;
					chunk.NeedsLightCalculation = false;
					chunk.NeedsRegeneration = true;
				}
				if (this.bDecorationsEnabled)
				{
					chunk.NeedsDecoration = true;
					chunk.NeedsLightCalculation = true;
					if (this.GetDynamicPrefabDecorator() != null)
					{
						this.GetDynamicPrefabDecorator().DecorateChunk(this.world, chunk);
					}
				}
			}
		}
		bool flag = false;
		if (chunk != null)
		{
			if (!_forceRebuild)
			{
				flag = cc.AddChunkSync(chunk, false);
			}
			else
			{
				ReaderWriterLockSlim syncRoot = cc.GetSyncRoot();
				syncRoot.EnterUpgradeableReadLock();
				if (cc.ContainsChunkSync(key))
				{
					cc.RemoveChunkSync(key);
				}
				flag = cc.AddChunkSync(chunk, false);
				syncRoot.ExitUpgradeableReadLock();
			}
			if (flag)
			{
				if (!chunk.NeedsDecoration)
				{
					ChunkProviderGenerateWorld.OnChunkSyncedAndDecorated(chunk);
				}
				this.updateDecorationsWherePossible(chunk);
				if (_forceRebuild)
				{
					chunk.isModified = true;
				}
			}
			else
			{
				MemoryPools.PoolChunks.FreeSync(chunk);
			}
		}
		return flag;
	}

	// Token: 0x06005728 RID: 22312 RVA: 0x00219CFB File Offset: 0x00217EFB
	[PublicizedFrom(EAccessModifier.Private)]
	public static void OnChunkSyncedAndDecorated(Chunk chunk)
	{
		WaterSimulationNative.Instance.InitializeChunk(chunk);
	}

	// Token: 0x06005729 RID: 22313 RVA: 0x00219D08 File Offset: 0x00217F08
	[PublicizedFrom(EAccessModifier.Private)]
	public int GenerateChunksThread(ThreadManager.ThreadInfo _threadInfo)
	{
		if (_threadInfo.TerminationRequested())
		{
			return -1;
		}
		if (this.m_RegionFileManager == null)
		{
			return 15;
		}
		long num = this.world.GetNextChunkToProvide();
		if (num == 9223372036854775807L)
		{
			num = DynamicMeshThread.GetNextChunkToLoad();
			if (num == 9223372036854775807L)
			{
				return 15;
			}
		}
		ChunkCluster chunkCache = this.world.ChunkCache;
		this.DiagnosticGenerationStart(num);
		this.GenerateSingleChunk(chunkCache, num, false);
		this.DiagnosticGenerationEnd(num);
		return 0;
	}

	// Token: 0x0600572A RID: 22314 RVA: 0x00219D7C File Offset: 0x00217F7C
	[PublicizedFrom(EAccessModifier.Private)]
	public void tryToDecorate(Chunk _chunk)
	{
		if (_chunk == null)
		{
			return;
		}
		if (!_chunk.NeedsDecoration)
		{
			return;
		}
		if (_chunk.IsLocked)
		{
			return;
		}
		this.decorate(_chunk);
	}

	// Token: 0x0600572B RID: 22315 RVA: 0x00219DA0 File Offset: 0x00217FA0
	[PublicizedFrom(EAccessModifier.Private)]
	public void decorate(Chunk _chunk)
	{
		int x = _chunk.X;
		int z = _chunk.Z;
		Chunk chunk;
		Chunk chunk2;
		Chunk chunk3;
		if ((chunk = (Chunk)this.world.GetChunkSync(x + 1, z + 1)) == null || (chunk2 = (Chunk)this.world.GetChunkSync(x, z + 1)) == null || (chunk3 = (Chunk)this.world.GetChunkSync(x + 1, z)) == null)
		{
			return;
		}
		chunk.InProgressDecorating = true;
		chunk2.InProgressDecorating = true;
		chunk3.InProgressDecorating = true;
		_chunk.InProgressDecorating = true;
		this.updateDecosAllowedForChunk(_chunk, chunk3, chunk2);
		for (int i = 0; i < this.m_Decorators.Count; i++)
		{
			this.m_Decorators[i].DecorateChunkOverlapping(this.world, _chunk, chunk3, chunk2, chunk, this.world.Seed);
		}
		_chunk.OnDecorated();
		_chunk.ResetStability();
		_chunk.RefreshSunlight();
		_chunk.NeedsDecoration = false;
		_chunk.NeedsLightCalculation = true;
		chunk.InProgressDecorating = false;
		chunk2.InProgressDecorating = false;
		chunk3.InProgressDecorating = false;
		_chunk.InProgressDecorating = false;
		ChunkProviderGenerateWorld.OnChunkSyncedAndDecorated(_chunk);
	}

	// Token: 0x0600572C RID: 22316 RVA: 0x00219EC8 File Offset: 0x002180C8
	[PublicizedFrom(EAccessModifier.Private)]
	public void updateDecosAllowedForChunk(Chunk _chunk, Chunk _c10, Chunk _c01)
	{
		Vector3 vector = new Vector3(0f, 0f, 1f);
		Vector3 vector2 = new Vector3(1f, 0f, 0f);
		for (int i = 0; i < 16; i++)
		{
			for (int j = 0; j < 16; j++)
			{
				int terrainHeight = (int)_chunk.GetTerrainHeight(j, i);
				int num = (int)((j < 15) ? _chunk.GetTerrainHeight(j + 1, i) : _c10.GetTerrainHeight(0, i));
				int num2 = (int)((i < 15) ? _chunk.GetTerrainHeight(j, i + 1) : _c01.GetTerrainHeight(j, 0));
				if (terrainHeight >= 253 || num >= 253 || num2 >= 253)
				{
					_chunk.SetDecoAllowedAt(j, i, EnumDecoAllowed.Nothing);
				}
				else
				{
					float num3 = (float)_chunk.GetDensity(j, terrainHeight, i) / -128f;
					float num4 = ((j < 15) ? ((float)_chunk.GetDensity(j + 1, num, i) / -128f) : ((float)_c10.GetDensity(0, num, i) / -128f));
					float num5 = ((i < 15) ? ((float)_chunk.GetDensity(j, num2, i + 1) / -128f) : ((float)_c01.GetDensity(j, num2, 0) / -128f));
					float num6 = (float)_chunk.GetDensity(j, terrainHeight + 1, i) / 127f;
					float num7 = ((j < 15) ? ((float)_chunk.GetDensity(j + 1, num + 1, i) / 127f) : ((float)_c10.GetDensity(0, num + 1, i) / 127f));
					float num8 = ((i < 15) ? ((float)_chunk.GetDensity(j, num2 + 1, i + 1) / 127f) : ((float)_c01.GetDensity(j, num2 + 1, 0) / 127f));
					if (num3 > 0.999f && num6 > 0.999f)
					{
						num3 = 0.5f;
					}
					if (num4 > 0.999f && num7 > 0.999f)
					{
						num4 = 0.5f;
					}
					if (num5 > 0.999f && num8 > 0.999f)
					{
						num5 = 0.5f;
					}
					float num9 = (float)terrainHeight + num3;
					float num10 = (float)num + num4;
					float num11 = (float)num2 + num5;
					vector.y = num11 - num9;
					vector2.y = num10 - num9;
					Vector3 normalized = Vector3.Cross(vector, vector2).normalized;
					_chunk.SetTerrainNormal(j, i, normalized);
					if (normalized.y < 0.55f)
					{
						_chunk.SetDecoAllowedSlopeAt(j, i, EnumDecoAllowedSlope.Steep);
					}
					else if (normalized.y < 0.65f)
					{
						_chunk.SetDecoAllowedSlopeAt(j, i, EnumDecoAllowedSlope.Sloped);
					}
					if (terrainHeight <= 1 || terrainHeight >= 255 || _chunk.IsWater(j, terrainHeight, i) || _chunk.IsWater(j, terrainHeight + 1, i))
					{
						_chunk.SetDecoAllowedAt(j, i, EnumDecoAllowed.Nothing);
					}
				}
			}
		}
	}

	// Token: 0x0600572D RID: 22317 RVA: 0x0021A174 File Offset: 0x00218374
	public void UpdateDecorations(Chunk _chunk)
	{
		this.decorate(_chunk);
	}

	// Token: 0x0600572E RID: 22318 RVA: 0x0021A180 File Offset: 0x00218380
	[PublicizedFrom(EAccessModifier.Private)]
	public void updateDecorationsWherePossible(Chunk chunk)
	{
		World world = this.world;
		int x = chunk.X;
		int z = chunk.Z;
		this.tryToDecorate(chunk);
		this.tryToDecorate((Chunk)world.GetChunkSync(x - 1, z));
		this.tryToDecorate((Chunk)world.GetChunkSync(x, z - 1));
		this.tryToDecorate((Chunk)world.GetChunkSync(x - 1, z - 1));
	}

	// Token: 0x0600572F RID: 22319 RVA: 0x0021A1EA File Offset: 0x002183EA
	public override void UnloadChunk(Chunk _chunk)
	{
		if (this.bClientMode)
		{
			MemoryPools.PoolChunks.FreeSync(_chunk);
			return;
		}
		this.m_RegionFileManager.AddChunkSync(_chunk, false);
	}

	// Token: 0x06005730 RID: 22320 RVA: 0x0021A210 File Offset: 0x00218410
	public override void ReloadAllChunks()
	{
		object syncRoot = ((ICollection)this.m_ChunkQueue.list).SyncRoot;
		lock (syncRoot)
		{
			this.m_ChunkQueue.Clear();
		}
		this.m_RegionFileManager.Clear();
	}

	// Token: 0x06005731 RID: 22321 RVA: 0x0021A26C File Offset: 0x0021846C
	public List<ChunkProviderParameter> GetParameters()
	{
		return this.m_Parameters;
	}

	// Token: 0x06005732 RID: 22322 RVA: 0x0021A274 File Offset: 0x00218474
	public override void Update()
	{
		RegionFileManager regionFileManager = this.m_RegionFileManager;
		if (regionFileManager == null)
		{
			return;
		}
		regionFileManager.Update();
	}

	// Token: 0x06005733 RID: 22323 RVA: 0x0021A286 File Offset: 0x00218486
	public override void StopUpdate()
	{
		if (this.threadInfo != null)
		{
			this.threadInfo.WaitForEnd(30);
			this.threadInfo = null;
		}
	}

	// Token: 0x06005734 RID: 22324 RVA: 0x0021A2A4 File Offset: 0x002184A4
	public override void Cleanup()
	{
		this.StopUpdate();
		if (this.spawnPointManager != null)
		{
			this.spawnPointManager.Cleanup();
		}
		if (this.m_RegionFileManager != null)
		{
			this.m_RegionFileManager.Cleanup();
		}
		MultiBlockManager.Instance.Cleanup();
	}

	// Token: 0x06005735 RID: 22325 RVA: 0x0021A2DC File Offset: 0x002184DC
	public override bool GetOverviewMap(Vector2i _startPos, Vector2i _size, Color[] mapColors)
	{
		this.m_RegionFileManager.SetCacheSize(1000);
		new TerrainMapGenerator().GenerateTerrain(this);
		this.m_RegionFileManager.SetCacheSize(0);
		return true;
	}

	// Token: 0x06005736 RID: 22326 RVA: 0x0021A306 File Offset: 0x00218506
	public override IBiomeProvider GetBiomeProvider()
	{
		return this.m_BiomeProvider;
	}

	// Token: 0x06005737 RID: 22327 RVA: 0x0021A30E File Offset: 0x0021850E
	public override ITerrainGenerator GetTerrainGenerator()
	{
		return this.m_TerrainGenerator;
	}

	// Token: 0x06005738 RID: 22328 RVA: 0x0021A316 File Offset: 0x00218516
	public override SpawnPointList GetSpawnPointList()
	{
		return this.spawnPointManager.spawnPointList;
	}

	// Token: 0x06005739 RID: 22329 RVA: 0x0021A323 File Offset: 0x00218523
	public override void SetSpawnPointList(SpawnPointList _spawnPointList)
	{
		this.spawnPointManager.spawnPointList = _spawnPointList;
	}

	// Token: 0x0600573A RID: 22330 RVA: 0x0021A334 File Offset: 0x00218534
	public override void RebuildTerrain(HashSetLong _chunks, Vector3i _areaStart, Vector3i _areaSize, bool _isStopStabilityCalc, bool _isRegenChunk, bool _isFillEmptyBlocks, bool _isReset)
	{
		ChunkCluster chunkCache = this.world.ChunkCache;
		foreach (long num in _chunks)
		{
			Chunk chunkSync = chunkCache.GetChunkSync(num);
			if (chunkSync != null)
			{
				GameRandom gameRandom = Utils.RandomFromSeedOnPos(chunkSync.X, chunkSync.Z, this.world.Seed);
				chunkSync.StopStabilityCalculation = _isStopStabilityCalc;
				this.generateTerrain(this.world, chunkSync, gameRandom, _areaStart, _areaSize, _isFillEmptyBlocks, _isReset);
				GameRandomManager.Instance.FreeGameRandom(gameRandom);
				if (_isRegenChunk)
				{
					chunkSync.NeedsRegeneration = true;
				}
			}
		}
	}

	// Token: 0x0600573B RID: 22331 RVA: 0x0021A3E4 File Offset: 0x002185E4
	public void RemoveChunks(HashSetLong _chunks)
	{
		if (this.m_RegionFileManager != null)
		{
			this.m_RegionFileManager.RemoveChunks(_chunks, true, true);
		}
	}

	// Token: 0x0600573C RID: 22332 RVA: 0x0021A3FC File Offset: 0x002185FC
	public override ChunkProtectionLevel GetChunkProtectionLevel(Vector3i worldPos)
	{
		return this.m_RegionFileManager.GetChunkProtectionLevelForWorldPos(worldPos);
	}

	// Token: 0x0600573D RID: 22333 RVA: 0x0021A40A File Offset: 0x0021860A
	public void CheckPersistentData()
	{
		this.m_RegionFileManager.CheckPersistentData();
	}

	// Token: 0x0600573E RID: 22334 RVA: 0x0021A418 File Offset: 0x00218618
	public void LogCurrentChunkGeneration()
	{
		if (this.threadInfo == null)
		{
			Log.Out("[ChunkGenState] ChunkProviderGenerateWorld GenerateChunksThread has not started");
			return;
		}
		if (this.threadInfo.HasTerminated())
		{
			Log.Out("[ChunkGenState] ChunkProviderGenerateWorld GenerateChunksThread has terminated");
			return;
		}
		Log.Out("[ChunkGenState] ChunkProviderGenerateWorld GenerateChunksThread is running.");
		object obj = this.diagnosticLock;
		lock (obj)
		{
			DateTime utcNow = DateTime.UtcNow;
			Vector2i vector2i = WorldChunkCache.extractXZ(this.lastGenerationStartChunk);
			TimeSpan timeSpan = utcNow - this.lastGenerationStartTimestamp;
			Log.Out(string.Format("[ChunkGenState] ChunkProviderGenerateWorld last start chunk [{0} ({1}, {2})], time since: {3:F3}s", new object[] { this.lastGenerationStartChunk, vector2i.x, vector2i.y, timeSpan.TotalSeconds }));
			WorldChunkCache.extractXZ(this.lastGenerationEndChunk);
			TimeSpan timeSpan2 = utcNow - this.lastGenerationEndTimestamp;
			Log.Out(string.Format("[ChunkGenState] ChunkProviderGenerateWorld last end chunk [{0} ({1}, {2})], time since: {3:F3}s", new object[] { this.lastGenerationEndChunk, vector2i.x, vector2i.y, timeSpan2.TotalSeconds }));
		}
	}

	// Token: 0x0400439E RID: 17310
	[PublicizedFrom(EAccessModifier.Protected)]
	public const int cCacheChunks = 0;

	// Token: 0x0400439F RID: 17311
	[PublicizedFrom(EAccessModifier.Protected)]
	public World world;

	// Token: 0x040043A0 RID: 17312
	[PublicizedFrom(EAccessModifier.Protected)]
	public readonly PathAbstractions.AbstractedLocation worldLocation;

	// Token: 0x040043A1 RID: 17313
	[PublicizedFrom(EAccessModifier.Protected)]
	public readonly string levelName;

	// Token: 0x040043A2 RID: 17314
	[PublicizedFrom(EAccessModifier.Protected)]
	public readonly string gameName;

	// Token: 0x040043A3 RID: 17315
	[PublicizedFrom(EAccessModifier.Protected)]
	public DynamicPrefabDecorator prefabDecorator;

	// Token: 0x040043A4 RID: 17316
	[PublicizedFrom(EAccessModifier.Protected)]
	public EventPrefabs eventPrefabs;

	// Token: 0x040043A5 RID: 17317
	[PublicizedFrom(EAccessModifier.Protected)]
	public SpawnPointManager spawnPointManager;

	// Token: 0x040043A6 RID: 17318
	[PublicizedFrom(EAccessModifier.Protected)]
	public RegionFileManager m_RegionFileManager;

	// Token: 0x040043A7 RID: 17319
	[PublicizedFrom(EAccessModifier.Protected)]
	public IBiomeProvider m_BiomeProvider;

	// Token: 0x040043A8 RID: 17320
	[PublicizedFrom(EAccessModifier.Protected)]
	public List<ChunkProviderParameter> m_Parameters = new List<ChunkProviderParameter>();

	// Token: 0x040043A9 RID: 17321
	[PublicizedFrom(EAccessModifier.Protected)]
	public List<IWorldDecorator> m_Decorators = new List<IWorldDecorator>();

	// Token: 0x040043AA RID: 17322
	[PublicizedFrom(EAccessModifier.Protected)]
	public ITerrainGenerator m_TerrainGenerator;

	// Token: 0x040043AB RID: 17323
	public HashSetList<long> m_ChunkQueue = new HashSetList<long>();

	// Token: 0x040043AC RID: 17324
	[PublicizedFrom(EAccessModifier.Private)]
	public AutoResetEvent m_WaitHandle = new AutoResetEvent(false);

	// Token: 0x040043AD RID: 17325
	[PublicizedFrom(EAccessModifier.Private)]
	public ThreadManager.ThreadInfo threadInfo;

	// Token: 0x040043AE RID: 17326
	[PublicizedFrom(EAccessModifier.Private)]
	public object diagnosticLock = new object();

	// Token: 0x040043AF RID: 17327
	[PublicizedFrom(EAccessModifier.Private)]
	public long lastGenerationStartChunk;

	// Token: 0x040043B0 RID: 17328
	[PublicizedFrom(EAccessModifier.Private)]
	public DateTime lastGenerationStartTimestamp;

	// Token: 0x040043B1 RID: 17329
	[PublicizedFrom(EAccessModifier.Private)]
	public long lastGenerationEndChunk;

	// Token: 0x040043B2 RID: 17330
	[PublicizedFrom(EAccessModifier.Private)]
	public DateTime lastGenerationEndTimestamp;

	// Token: 0x040043B3 RID: 17331
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool bClientMode;
}
