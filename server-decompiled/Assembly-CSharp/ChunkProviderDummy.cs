using System;
using System.Collections;

// Token: 0x02000B49 RID: 2889
public class ChunkProviderDummy : ChunkProviderAbstract
{
	// Token: 0x060056F3 RID: 22259 RVA: 0x00218BEB File Offset: 0x00216DEB
	public override IEnumerator Init(World _worldData)
	{
		MultiBlockManager.Instance.Initialize(null);
		yield return null;
		yield break;
	}

	// Token: 0x060056F4 RID: 22260 RVA: 0x00218BF3 File Offset: 0x00216DF3
	public override void Cleanup()
	{
		base.Cleanup();
		MultiBlockManager.Instance.Cleanup();
	}

	// Token: 0x060056F5 RID: 22261 RVA: 0x0004700E File Offset: 0x0004520E
	public override EnumChunkProviderId GetProviderId()
	{
		return EnumChunkProviderId.NetworkClient;
	}

	// Token: 0x060056F6 RID: 22262 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void setChunkPrerequisits(string sSeed)
	{
	}

	// Token: 0x060056F7 RID: 22263 RVA: 0x00218C05 File Offset: 0x00216E05
	public override void UnloadChunk(Chunk _c)
	{
		MemoryPools.PoolChunks.FreeSync(_c);
	}

	// Token: 0x060056F8 RID: 22264 RVA: 0x00218C12 File Offset: 0x00216E12
	public override SpawnPointList GetSpawnPointList()
	{
		return this.dummySpawnPointList;
	}

	// Token: 0x060056F9 RID: 22265 RVA: 0x00218C1A File Offset: 0x00216E1A
	public override void SetSpawnPointList(SpawnPointList _spawnPointList)
	{
		this.dummySpawnPointList = _spawnPointList;
	}

	// Token: 0x04004386 RID: 17286
	[PublicizedFrom(EAccessModifier.Private)]
	public SpawnPointList dummySpawnPointList = new SpawnPointList();
}
