using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000B64 RID: 2916
public interface IChunkProvider
{
	// Token: 0x060057D2 RID: 22482
	IEnumerator Init(World _worldData);

	// Token: 0x060057D3 RID: 22483
	void Update();

	// Token: 0x060057D4 RID: 22484
	void StopUpdate();

	// Token: 0x060057D5 RID: 22485
	void Cleanup();

	// Token: 0x060057D6 RID: 22486
	void RequestChunk(int _x, int _y);

	// Token: 0x060057D7 RID: 22487
	HashSetList<long> GetRequestedChunks();

	// Token: 0x060057D8 RID: 22488
	void SaveAll();

	// Token: 0x060057D9 RID: 22489
	void SaveRandomChunks(int count, ulong _curWorldTimeInTicks, ArraySegment<long> _activeChunkSet);

	// Token: 0x060057DA RID: 22490
	void ReloadAllChunks();

	// Token: 0x060057DB RID: 22491
	void ClearCaches();

	// Token: 0x060057DC RID: 22492
	EnumChunkProviderId GetProviderId();

	// Token: 0x060057DD RID: 22493
	void UnloadChunk(Chunk _chunk);

	// Token: 0x060057DE RID: 22494
	DynamicPrefabDecorator GetDynamicPrefabDecorator();

	// Token: 0x060057DF RID: 22495
	EventPrefabs GetEventPrefabs();

	// Token: 0x060057E0 RID: 22496
	SpawnPointList GetSpawnPointList();

	// Token: 0x060057E1 RID: 22497
	void SetSpawnPointList(SpawnPointList _spawnPointList);

	// Token: 0x060057E2 RID: 22498
	bool GetOverviewMap(Vector2i _startPos, Vector2i _size, Color[] mapColors);

	// Token: 0x060057E3 RID: 22499
	void SetDecorationsEnabled(bool _bEnable);

	// Token: 0x060057E4 RID: 22500
	bool IsDecorationsEnabled();

	// Token: 0x060057E5 RID: 22501
	bool GetWorldExtent(out Vector3i _minSize, out Vector3i _maxSize);

	// Token: 0x060057E6 RID: 22502
	BoundsInt GetWorldBounds();

	// Token: 0x060057E7 RID: 22503
	Vector2i GetWorldSize();

	// Token: 0x060057E8 RID: 22504
	IBiomeProvider GetBiomeProvider();

	// Token: 0x060057E9 RID: 22505
	ITerrainGenerator GetTerrainGenerator();

	// Token: 0x060057EA RID: 22506
	int GetPOIBlockIdOverride(int x, int z);

	// Token: 0x060057EB RID: 22507
	float GetPOIHeightOverride(int x, int z);

	// Token: 0x060057EC RID: 22508
	IEnumerator FillOccupiedMap(int xStart, int zStart, DecoOccupiedMap occupiedMap, List<PrefabInstance> overridePOIList = null);

	// Token: 0x060057ED RID: 22509
	void RebuildTerrain(HashSetLong _chunks, Vector3i _areaStart, Vector3i _areaSize, bool _isStopStabilityCalc, bool _isRegenChunk, bool _isFillEmptyBlocks, bool _isReset);

	// Token: 0x060057EE RID: 22510
	ChunkProtectionLevel GetChunkProtectionLevel(Vector3i worldPos);

	// Token: 0x1700096B RID: 2411
	// (get) Token: 0x060057EF RID: 22511
	GameUtils.WorldInfo WorldInfo { get; }
}
