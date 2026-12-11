using System;

// Token: 0x02000C55 RID: 3157
public class ThreadContainer
{
	// Token: 0x06005F9E RID: 24478 RVA: 0x002606FC File Offset: 0x0025E8FC
	public ThreadContainer(DistantTerrain _TerExt, DistantChunk _DChunk, DistantChunkBasicMesh _BMesh, bool _WasReset)
	{
		this.Init(_TerExt, _DChunk, _BMesh, _WasReset);
	}

	// Token: 0x06005F9F RID: 24479 RVA: 0x00260716 File Offset: 0x0025E916
	public ThreadContainer()
	{
		this.TerExt = null;
		this.DChunk = null;
		this.BMesh = null;
		this.WasReset = false;
	}

	// Token: 0x06005FA0 RID: 24480 RVA: 0x00260741 File Offset: 0x0025E941
	public void Init(DistantTerrain _TerExt, DistantChunk _DChunk, DistantChunkBasicMesh _BMesh, bool _WasReset)
	{
		this.TerExt = _TerExt;
		this.DChunk = _DChunk;
		this.BMesh = _BMesh;
		this.WasReset = _WasReset;
	}

	// Token: 0x06005FA1 RID: 24481 RVA: 0x00260760 File Offset: 0x0025E960
	public void ThreadExtraWork()
	{
		this.TerExt.ThreadExtraWork(this.DChunk, this.BMesh, this.WasReset);
	}

	// Token: 0x06005FA2 RID: 24482 RVA: 0x0026077F File Offset: 0x0025E97F
	public void MainExtraWork()
	{
		this.TerExt.MainExtraWork(this.DChunk, this.BMesh);
	}

	// Token: 0x06005FA3 RID: 24483 RVA: 0x00260798 File Offset: 0x0025E998
	public void Clear(bool IsClearItem)
	{
		if (IsClearItem)
		{
			this.TerExt = null;
			this.DChunk = null;
			this.BMesh = null;
			this.WasReset = false;
		}
	}

	// Token: 0x04004B28 RID: 19240
	public int DEBUG_TCId = -1;

	// Token: 0x04004B29 RID: 19241
	[PublicizedFrom(EAccessModifier.Private)]
	public DistantTerrain TerExt;

	// Token: 0x04004B2A RID: 19242
	public DistantChunk DChunk;

	// Token: 0x04004B2B RID: 19243
	public DistantChunkBasicMesh BMesh;

	// Token: 0x04004B2C RID: 19244
	public bool WasReset;
}
