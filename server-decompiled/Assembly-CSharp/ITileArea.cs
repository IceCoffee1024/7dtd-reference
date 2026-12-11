using System;

// Token: 0x02000BEA RID: 3050
public interface ITileArea<T> where T : class
{
	// Token: 0x170009A5 RID: 2469
	// (get) Token: 0x06005B6B RID: 23403
	TileAreaConfig Config { get; }

	// Token: 0x170009A6 RID: 2470
	T this[int _tileX, int _tileZ] { get; }

	// Token: 0x170009A7 RID: 2471
	T this[uint _key] { get; }

	// Token: 0x06005B6E RID: 23406 RVA: 0x000027FC File Offset: 0x000009FC
	void Cleanup()
	{
	}
}
