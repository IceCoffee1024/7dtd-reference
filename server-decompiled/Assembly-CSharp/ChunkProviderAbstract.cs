using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000B65 RID: 2917
public abstract class ChunkProviderAbstract : IChunkProvider
{
	// Token: 0x060057F0 RID: 22512 RVA: 0x0021DE93 File Offset: 0x0021C093
	public virtual IEnumerator Init(World _worldData)
	{
		yield return null;
		yield break;
	}

	// Token: 0x060057F1 RID: 22513 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void Update()
	{
	}

	// Token: 0x060057F2 RID: 22514 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void StopUpdate()
	{
	}

	// Token: 0x060057F3 RID: 22515 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void Cleanup()
	{
	}

	// Token: 0x060057F4 RID: 22516 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void RequestChunk(int _x, int _y)
	{
	}

	// Token: 0x060057F5 RID: 22517 RVA: 0x0001FF22 File Offset: 0x0001E122
	public virtual HashSetList<long> GetRequestedChunks()
	{
		return null;
	}

	// Token: 0x060057F6 RID: 22518 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void SaveAll()
	{
	}

	// Token: 0x060057F7 RID: 22519 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void SaveRandomChunks(int count, ulong _curWorldTimeInTicks, ArraySegment<long> _activeChunkSet)
	{
	}

	// Token: 0x060057F8 RID: 22520 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void ReloadAllChunks()
	{
	}

	// Token: 0x060057F9 RID: 22521 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void ClearCaches()
	{
	}

	// Token: 0x060057FA RID: 22522 RVA: 0x00010C96 File Offset: 0x0000EE96
	public virtual EnumChunkProviderId GetProviderId()
	{
		return EnumChunkProviderId.None;
	}

	// Token: 0x060057FB RID: 22523 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void UnloadChunk(Chunk _chunk)
	{
	}

	// Token: 0x060057FC RID: 22524 RVA: 0x0001FF22 File Offset: 0x0001E122
	public virtual DynamicPrefabDecorator GetDynamicPrefabDecorator()
	{
		return null;
	}

	// Token: 0x060057FD RID: 22525 RVA: 0x0001FF22 File Offset: 0x0001E122
	public virtual EventPrefabs GetEventPrefabs()
	{
		return null;
	}

	// Token: 0x060057FE RID: 22526 RVA: 0x0001FF22 File Offset: 0x0001E122
	public virtual SpawnPointList GetSpawnPointList()
	{
		return null;
	}

	// Token: 0x060057FF RID: 22527 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void SetSpawnPointList(SpawnPointList _spawnPointList)
	{
	}

	// Token: 0x06005800 RID: 22528 RVA: 0x00010C96 File Offset: 0x0000EE96
	public virtual bool GetOverviewMap(Vector2i _startPos, Vector2i _size, Color[] mapColors)
	{
		return false;
	}

	// Token: 0x06005801 RID: 22529 RVA: 0x0021DE9B File Offset: 0x0021C09B
	public virtual void SetDecorationsEnabled(bool _bEnable)
	{
		this.bDecorationsEnabled = _bEnable;
	}

	// Token: 0x06005802 RID: 22530 RVA: 0x0021DEA4 File Offset: 0x0021C0A4
	public virtual bool IsDecorationsEnabled()
	{
		return this.bDecorationsEnabled;
	}

	// Token: 0x06005803 RID: 22531 RVA: 0x0021DEAC File Offset: 0x0021C0AC
	public virtual bool GetWorldExtent(out Vector3i _minSize, out Vector3i _maxSize)
	{
		_minSize = Vector3i.zero;
		_maxSize = Vector3i.zero;
		return false;
	}

	// Token: 0x06005804 RID: 22532 RVA: 0x0021DEC8 File Offset: 0x0021C0C8
	public virtual BoundsInt GetWorldBounds()
	{
		Vector3i vector3i;
		Vector3i vector3i2;
		this.GetWorldExtent(out vector3i, out vector3i2);
		return new BoundsInt(vector3i.x, vector3i.y, vector3i.z, vector3i2.x, vector3i2.y, vector3i2.z);
	}

	// Token: 0x06005805 RID: 22533 RVA: 0x0021DF0C File Offset: 0x0021C10C
	public virtual Vector2i GetWorldSize()
	{
		Vector3i vector3i;
		Vector3i vector3i2;
		this.GetWorldExtent(out vector3i, out vector3i2);
		return new Vector2i(vector3i2.x - vector3i.x + 1, vector3i2.y - vector3i.y + 1);
	}

	// Token: 0x06005806 RID: 22534 RVA: 0x0001FF22 File Offset: 0x0001E122
	public virtual IBiomeProvider GetBiomeProvider()
	{
		return null;
	}

	// Token: 0x06005807 RID: 22535 RVA: 0x0001FF22 File Offset: 0x0001E122
	public virtual ITerrainGenerator GetTerrainGenerator()
	{
		return null;
	}

	// Token: 0x06005808 RID: 22536 RVA: 0x00010C96 File Offset: 0x0000EE96
	public virtual int GetPOIBlockIdOverride(int x, int z)
	{
		return 0;
	}

	// Token: 0x06005809 RID: 22537 RVA: 0x0003D30A File Offset: 0x0003B50A
	public virtual float GetPOIHeightOverride(int x, int z)
	{
		return 0f;
	}

	// Token: 0x0600580A RID: 22538 RVA: 0x0021DF47 File Offset: 0x0021C147
	public virtual IEnumerator FillOccupiedMap(int w, int h, DecoOccupiedMap occupiedMap, List<PrefabInstance> overridePOIList = null)
	{
		yield break;
	}

	// Token: 0x0600580B RID: 22539 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void RebuildTerrain(HashSetLong _chunks, Vector3i _areaStart, Vector3i _areaSize, bool _isStopStabilityCalc, bool _isRegenChunk, bool _isFillEmptyBlocks, bool _isReset)
	{
	}

	// Token: 0x0600580C RID: 22540 RVA: 0x00010C96 File Offset: 0x0000EE96
	public virtual ChunkProtectionLevel GetChunkProtectionLevel(Vector3i worldPos)
	{
		return ChunkProtectionLevel.None;
	}

	// Token: 0x1700096C RID: 2412
	// (get) Token: 0x0600580D RID: 22541 RVA: 0x0021DF4F File Offset: 0x0021C14F
	// (set) Token: 0x0600580E RID: 22542 RVA: 0x0021DF57 File Offset: 0x0021C157
	public GameUtils.WorldInfo WorldInfo
	{
		get; [PublicizedFrom(EAccessModifier.Protected)]
		set;
	}

	// Token: 0x0600580F RID: 22543 RVA: 0x0000640C File Offset: 0x0000460C
	[PublicizedFrom(EAccessModifier.Protected)]
	public ChunkProviderAbstract()
	{
	}

	// Token: 0x04004433 RID: 17459
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool bDecorationsEnabled;
}
