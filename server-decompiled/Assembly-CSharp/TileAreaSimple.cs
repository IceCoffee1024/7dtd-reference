using System;

// Token: 0x02000BEC RID: 3052
public class TileAreaSimple<T> : ITileArea<T> where T : class
{
	// Token: 0x06005B76 RID: 23414 RVA: 0x00235EB3 File Offset: 0x002340B3
	public TileAreaSimple(T[,] _data = null)
	{
		this.data = _data;
	}

	// Token: 0x170009AB RID: 2475
	public T this[uint _key]
	{
		get
		{
			return this.data[0, 0];
		}
	}

	// Token: 0x170009AC RID: 2476
	public T this[int _tileX, int _tileZ]
	{
		get
		{
			return this.data[0, 0];
		}
	}

	// Token: 0x170009AD RID: 2477
	// (get) Token: 0x06005B79 RID: 23417 RVA: 0x00235ED4 File Offset: 0x002340D4
	public TileAreaConfig Config
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	// Token: 0x0400472D RID: 18221
	[PublicizedFrom(EAccessModifier.Private)]
	public T[,] data;
}
