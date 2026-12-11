using System;

// Token: 0x02000C51 RID: 3153
public class ThreadInfoParam
{
	// Token: 0x06005F86 RID: 24454 RVA: 0x0025FBD4 File Offset: 0x0025DDD4
	public ThreadInfoParam()
	{
		this.IsBigCapacity = false;
		this.ThreadContListA = new ThreadContainer[this.TmpArraySizeFristDim * 20];
		this.ForwardChunkToDeleteIdA = new DistantChunk[this.TmpArraySizeFristDim];
		this.BackwardChunkToDeleteIdA = new DistantChunk[this.TmpArraySizeFristDim * 2];
		this.ForwardChunkSeamToAdjust = new DistantChunk[this.TmpArraySizeFristDim][];
		this.BackwardChunkSeamToAdjust = new DistantChunk[this.TmpArraySizeFristDim][];
		this.ForwardEdgeId = new int[this.TmpArraySizeFristDim][];
		this.BackwardEdgeId = new int[this.TmpArraySizeFristDim][];
		this.SDLengthForwardChunkSeamToAdjust = new int[this.TmpArraySizeFristDim];
		this.SDLengthBackwardChunkSeamToAdjust = new int[this.TmpArraySizeFristDim];
		for (int i = 0; i < this.TmpArraySizeFristDim; i++)
		{
			this.ForwardChunkSeamToAdjust[i] = new DistantChunk[this.TmpArraySizeSecondDim];
			this.BackwardChunkSeamToAdjust[i] = new DistantChunk[this.TmpArraySizeSecondDim];
			this.ForwardEdgeId[i] = new int[this.TmpArraySizeSecondDim];
			this.BackwardEdgeId[i] = new int[this.TmpArraySizeSecondDim];
		}
		this.FDLengthForwardChunkSeamToAdjust = 0;
		this.FDLengthBackwardChunkSeamToAdjust = 0;
		this.CntForwardChunkSeamToAdjust = 0;
		this.CntBackwardChunkSeamToAdjust = 0;
		this.ResLevel = 0;
		this.OutId = 0;
		this.IsThreadDone = false;
		this.IsCoroutineDone = false;
	}

	// Token: 0x06005F87 RID: 24455 RVA: 0x0025FD34 File Offset: 0x0025DF34
	public ThreadInfoParam(DistantChunkMap _CMap, int _ResLevel, int _OutId, bool _IsBigCapacity)
	{
		this.ThreadContListA = new ThreadContainer[this.TmpArraySizeFristDim * 20];
		this.ForwardChunkToDeleteIdA = new DistantChunk[this.TmpArraySizeFristDim];
		this.BackwardChunkToDeleteIdA = new DistantChunk[this.TmpArraySizeFristDim * 2];
		this.ForwardChunkSeamToAdjust = new DistantChunk[this.TmpArraySizeFristDim][];
		this.BackwardChunkSeamToAdjust = new DistantChunk[this.TmpArraySizeFristDim][];
		this.ForwardEdgeId = new int[this.TmpArraySizeFristDim][];
		this.BackwardEdgeId = new int[this.TmpArraySizeFristDim][];
		this.SDLengthForwardChunkSeamToAdjust = new int[this.TmpArraySizeFristDim];
		this.SDLengthBackwardChunkSeamToAdjust = new int[this.TmpArraySizeFristDim];
		for (int i = 0; i < this.TmpArraySizeFristDim; i++)
		{
			this.ForwardChunkSeamToAdjust[i] = new DistantChunk[this.TmpArraySizeSecondDim];
			this.BackwardChunkSeamToAdjust[i] = new DistantChunk[this.TmpArraySizeSecondDim];
			this.ForwardEdgeId[i] = new int[this.TmpArraySizeSecondDim];
			this.BackwardEdgeId[i] = new int[this.TmpArraySizeSecondDim];
			this.SDLengthForwardChunkSeamToAdjust[i] = 0;
			this.SDLengthBackwardChunkSeamToAdjust[i] = 0;
		}
		this.Init(_CMap, _ResLevel, _OutId, _IsBigCapacity);
	}

	// Token: 0x06005F88 RID: 24456 RVA: 0x0025FE74 File Offset: 0x0025E074
	public void Init(DistantChunkMap _CMap, int _ResLevel, int _OutId, bool _IsBigCapacity)
	{
		this.IsBigCapacity = _IsBigCapacity;
		this.CntThreadContList = 0;
		this.LengthThreadContList = 0;
		this.CntForwardChunkToDeleteId = 0;
		this.LengthForwardChunkToDeleteId = 0;
		this.CntBackwardChunkToDeleteId = 0;
		this.LengthBackwardChunkToDeleteId = 0;
		for (int i = 0; i < this.TmpArraySizeFristDim; i++)
		{
			this.SDLengthForwardChunkSeamToAdjust[i] = 0;
			this.SDLengthBackwardChunkSeamToAdjust[i] = 0;
		}
		this.CntForwardChunkSeamToAdjust = 0;
		this.CntBackwardChunkSeamToAdjust = 0;
		this.FDLengthForwardChunkSeamToAdjust = 0;
		this.FDLengthBackwardChunkSeamToAdjust = 0;
		this.ResLevel = _ResLevel;
		this.OutId = _OutId;
		this.IsThreadDone = false;
		this.IsCoroutineDone = false;
	}

	// Token: 0x06005F89 RID: 24457 RVA: 0x0025FF10 File Offset: 0x0025E110
	public void ClearAll(ThreadContainerPool TmpThContPool = null)
	{
		if (TmpThContPool != null)
		{
			while (this.CntThreadContList < this.LengthThreadContList)
			{
				TmpThContPool.ReturnObject(this.ThreadContListA[this.CntThreadContList], true);
				this.ThreadContListA[this.CntThreadContList] = null;
				this.CntThreadContList++;
			}
		}
		this.IsThreadDone = true;
		this.IsCoroutineDone = true;
	}

	// Token: 0x04004B03 RID: 19203
	public ThreadContainer[] ThreadContListA;

	// Token: 0x04004B04 RID: 19204
	public int CntThreadContList;

	// Token: 0x04004B05 RID: 19205
	public int LengthThreadContList;

	// Token: 0x04004B06 RID: 19206
	public int ResLevel;

	// Token: 0x04004B07 RID: 19207
	public int OutId;

	// Token: 0x04004B08 RID: 19208
	public DistantChunk[] ForwardChunkToDeleteIdA;

	// Token: 0x04004B09 RID: 19209
	public DistantChunk[] BackwardChunkToDeleteIdA;

	// Token: 0x04004B0A RID: 19210
	public int CntForwardChunkToDeleteId;

	// Token: 0x04004B0B RID: 19211
	public int LengthForwardChunkToDeleteId;

	// Token: 0x04004B0C RID: 19212
	public int CntBackwardChunkToDeleteId;

	// Token: 0x04004B0D RID: 19213
	public int LengthBackwardChunkToDeleteId;

	// Token: 0x04004B0E RID: 19214
	public DistantChunk[][] ForwardChunkSeamToAdjust;

	// Token: 0x04004B0F RID: 19215
	public DistantChunk[][] BackwardChunkSeamToAdjust;

	// Token: 0x04004B10 RID: 19216
	public int[][] ForwardEdgeId;

	// Token: 0x04004B11 RID: 19217
	public int[][] BackwardEdgeId;

	// Token: 0x04004B12 RID: 19218
	public int CntForwardChunkSeamToAdjust;

	// Token: 0x04004B13 RID: 19219
	public int CntBackwardChunkSeamToAdjust;

	// Token: 0x04004B14 RID: 19220
	public int FDLengthForwardChunkSeamToAdjust;

	// Token: 0x04004B15 RID: 19221
	public int FDLengthBackwardChunkSeamToAdjust;

	// Token: 0x04004B16 RID: 19222
	public int[] SDLengthForwardChunkSeamToAdjust;

	// Token: 0x04004B17 RID: 19223
	public int[] SDLengthBackwardChunkSeamToAdjust;

	// Token: 0x04004B18 RID: 19224
	[PublicizedFrom(EAccessModifier.Private)]
	public int TmpArraySizeFristDim = 150;

	// Token: 0x04004B19 RID: 19225
	[PublicizedFrom(EAccessModifier.Private)]
	public int TmpArraySizeSecondDim = 64;

	// Token: 0x04004B1A RID: 19226
	public bool IsThreadDone;

	// Token: 0x04004B1B RID: 19227
	public bool IsCoroutineDone;

	// Token: 0x04004B1C RID: 19228
	public bool IsBigCapacity;

	// Token: 0x04004B1D RID: 19229
	public bool IsAsynchronous;
}
