using System;

// Token: 0x02000B4D RID: 2893
public class ChunkProviderParameter
{
	// Token: 0x06005712 RID: 22290 RVA: 0x00219738 File Offset: 0x00217938
	public ChunkProviderParameter(int _id, string _name, float _val, float _minVal, float _maxVal)
	{
		this.id = _id;
		this.name = _name;
		this.val = _val;
		this.minVal = _minVal;
		this.maxVal = _maxVal;
	}

	// Token: 0x04004399 RID: 17305
	public int id;

	// Token: 0x0400439A RID: 17306
	public string name;

	// Token: 0x0400439B RID: 17307
	public float val;

	// Token: 0x0400439C RID: 17308
	public float minVal;

	// Token: 0x0400439D RID: 17309
	public float maxVal;
}
