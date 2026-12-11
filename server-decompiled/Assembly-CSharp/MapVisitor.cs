using System;
using System.Collections;
using UnityEngine;

// Token: 0x02001472 RID: 5234
public class MapVisitor
{
	// Token: 0x14000102 RID: 258
	// (add) Token: 0x0600A3ED RID: 41965 RVA: 0x003D7394 File Offset: 0x003D5594
	// (remove) Token: 0x0600A3EE RID: 41966 RVA: 0x003D73CC File Offset: 0x003D55CC
	public event MapVisitor.VisitChunkDelegate OnVisitChunk;

	// Token: 0x14000103 RID: 259
	// (add) Token: 0x0600A3EF RID: 41967 RVA: 0x003D7404 File Offset: 0x003D5604
	// (remove) Token: 0x0600A3F0 RID: 41968 RVA: 0x003D743C File Offset: 0x003D563C
	public event MapVisitor.VisitMapDoneDelegate OnVisitMapDone;

	// Token: 0x17001379 RID: 4985
	// (get) Token: 0x0600A3F1 RID: 41969 RVA: 0x003D7471 File Offset: 0x003D5671
	public Vector3i ChunkPosStart
	{
		get
		{
			return this.chunkPos1;
		}
	}

	// Token: 0x1700137A RID: 4986
	// (get) Token: 0x0600A3F2 RID: 41970 RVA: 0x003D7479 File Offset: 0x003D5679
	public Vector3i ChunkPosEnd
	{
		get
		{
			return this.chunkPos2;
		}
	}

	// Token: 0x1700137B RID: 4987
	// (get) Token: 0x0600A3F3 RID: 41971 RVA: 0x003D7481 File Offset: 0x003D5681
	public Vector3i WorldPosStart
	{
		get
		{
			return new Vector3i(this.chunkPos1.x << 4, 0, this.chunkPos1.z << 4);
		}
	}

	// Token: 0x1700137C RID: 4988
	// (get) Token: 0x0600A3F4 RID: 41972 RVA: 0x003D74A3 File Offset: 0x003D56A3
	public Vector3i WorldPosEnd
	{
		get
		{
			return new Vector3i((this.chunkPos2.x + 1 << 4) - 1, 255, (this.chunkPos2.z + 1 << 4) - 1);
		}
	}

	// Token: 0x0600A3F5 RID: 41973 RVA: 0x003D74D4 File Offset: 0x003D56D4
	public MapVisitor(Vector3i _worldPos1, Vector3i _worldPos2)
	{
		int x = _worldPos1.x;
		int z = _worldPos1.z;
		int x2 = _worldPos2.x;
		int z2 = _worldPos2.z;
		this.chunkPos1 = new Vector3i(World.toChunkXZ((x <= x2) ? x : x2), 0, World.toChunkXZ((z <= z2) ? z : z2));
		this.chunkPos2 = new Vector3i(World.toChunkXZ((x <= x2) ? x2 : x), 0, World.toChunkXZ((z <= z2) ? z2 : z));
	}

	// Token: 0x0600A3F6 RID: 41974 RVA: 0x003D754F File Offset: 0x003D574F
	public void Start()
	{
		if (!this.hasBeenStarted)
		{
			this.coroutine = ThreadManager.StartCoroutine(this.visitCo());
			this.hasBeenStarted = true;
		}
	}

	// Token: 0x0600A3F7 RID: 41975 RVA: 0x003D7571 File Offset: 0x003D5771
	public void Stop()
	{
		if (this.hasBeenStarted && this.coroutine != null)
		{
			ThreadManager.StopCoroutine(this.coroutine);
			GameManager.Instance.RemoveChunkObserver(this.observer);
			this.observer = null;
			this.coroutine = null;
		}
	}

	// Token: 0x0600A3F8 RID: 41976 RVA: 0x003D75AC File Offset: 0x003D57AC
	public bool IsRunning()
	{
		return this.coroutine != null;
	}

	// Token: 0x0600A3F9 RID: 41977 RVA: 0x003D75B7 File Offset: 0x003D57B7
	public bool HasBeenStarted()
	{
		return this.hasBeenStarted;
	}

	// Token: 0x0600A3FA RID: 41978 RVA: 0x003D75BF File Offset: 0x003D57BF
	[PublicizedFrom(EAccessModifier.Private)]
	public IEnumerator visitCo()
	{
		int viewDim = 8;
		int num = this.chunkPos2.x - this.chunkPos1.x + 1;
		int num2 = this.chunkPos2.z - this.chunkPos1.z + 1;
		int chunksTotal = num * num2;
		int chunksDone = 0;
		float startTime = Time.time;
		int curChunkX = Math.Min(this.chunkPos1.x + viewDim, this.chunkPos2.x);
		int curChunkZ = Math.Min(this.chunkPos1.z + viewDim, this.chunkPos2.z);
		this.observer = GameManager.Instance.AddChunkObserver(this.chunkPosToBlockPos(curChunkX, curChunkZ), false, viewDim, -1);
		yield return null;
		while (curChunkX - viewDim <= this.chunkPos2.x && curChunkZ - viewDim <= this.chunkPos2.z)
		{
			this.observer.SetPosition(this.chunkPosToBlockPos(curChunkX, curChunkZ));
			int num3;
			for (int xOffset = -viewDim; xOffset <= viewDim; xOffset = num3 + 1)
			{
				for (int zOffset = -viewDim; zOffset <= viewDim; zOffset = num3 + 1)
				{
					if (curChunkX + xOffset >= this.chunkPos1.x && curChunkZ + zOffset >= this.chunkPos1.z && curChunkX + xOffset <= this.chunkPos2.x && curChunkZ + zOffset <= this.chunkPos2.z)
					{
						Chunk chunk;
						while ((chunk = GameManager.Instance.World.GetChunkSync(curChunkX + xOffset, curChunkZ + zOffset) as Chunk) == null || chunk.NeedsDecoration)
						{
							yield return null;
						}
						num3 = chunksDone;
						chunksDone = num3 + 1;
						if (this.OnVisitChunk != null)
						{
							float num4 = Time.time - startTime;
							this.OnVisitChunk(chunk, chunksDone, chunksTotal, num4);
						}
					}
					num3 = zOffset;
				}
				num3 = xOffset;
			}
			curChunkX += viewDim * 2 + 1;
			if (curChunkX - viewDim > this.chunkPos2.x)
			{
				curChunkX = Math.Min(this.chunkPos1.x + viewDim, this.chunkPos2.x);
				curChunkZ += viewDim * 2 + 1;
			}
		}
		yield return null;
		GameManager.Instance.RemoveChunkObserver(this.observer);
		this.observer = null;
		float num5 = Time.time - startTime;
		if (this.OnVisitMapDone != null)
		{
			this.OnVisitMapDone(chunksDone, num5);
		}
		this.coroutine = null;
		yield break;
	}

	// Token: 0x0600A3FB RID: 41979 RVA: 0x003D75CE File Offset: 0x003D57CE
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector3 chunkPosToBlockPos(int _x, int _z)
	{
		return new Vector3((float)this.chunkXZtoBlockXZ(_x), 0f, (float)this.chunkXZtoBlockXZ(_z));
	}

	// Token: 0x0600A3FC RID: 41980 RVA: 0x003D75EA File Offset: 0x003D57EA
	[PublicizedFrom(EAccessModifier.Private)]
	public int chunkXZtoBlockXZ(int _xz)
	{
		if (_xz >= 0)
		{
			return _xz * 16;
		}
		return _xz * 16 + 1;
	}

	// Token: 0x04007AF4 RID: 31476
	[PublicizedFrom(EAccessModifier.Private)]
	public Coroutine coroutine;

	// Token: 0x04007AF5 RID: 31477
	[PublicizedFrom(EAccessModifier.Private)]
	public ChunkManager.ChunkObserver observer;

	// Token: 0x04007AF6 RID: 31478
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly Vector3i chunkPos1;

	// Token: 0x04007AF7 RID: 31479
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly Vector3i chunkPos2;

	// Token: 0x04007AF8 RID: 31480
	[PublicizedFrom(EAccessModifier.Private)]
	public bool hasBeenStarted;

	// Token: 0x02001473 RID: 5235
	// (Invoke) Token: 0x0600A3FE RID: 41982
	public delegate void VisitChunkDelegate(Chunk _chunk, int _chunksVisited, int _chunksTotal, float _elapsedSeconds);

	// Token: 0x02001474 RID: 5236
	// (Invoke) Token: 0x0600A402 RID: 41986
	public delegate void VisitMapDoneDelegate(int _chunks, float _elapsedSeconds);
}
