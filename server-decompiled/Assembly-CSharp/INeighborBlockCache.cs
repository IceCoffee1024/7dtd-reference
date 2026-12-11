using System;

// Token: 0x02000B30 RID: 2864
public interface INeighborBlockCache
{
	// Token: 0x060055DD RID: 21981
	void Init(int _bX, int _bZ);

	// Token: 0x060055DE RID: 21982
	void Clear();

	// Token: 0x060055DF RID: 21983
	IChunk GetChunk(int x, int z);

	// Token: 0x060055E0 RID: 21984
	IChunk GetNeighborChunk(int x, int z);

	// Token: 0x060055E1 RID: 21985
	BlockValue Get(int absy);

	// Token: 0x060055E2 RID: 21986
	BlockValue Get(int relx, int absy, int relz);

	// Token: 0x060055E3 RID: 21987
	byte GetStab(int relx, int absy, int relz);

	// Token: 0x060055E4 RID: 21988
	bool IsWater(int relx, int absy, int relz);

	// Token: 0x060055E5 RID: 21989
	bool IsAir(int relx, int absy, int relz);
}
