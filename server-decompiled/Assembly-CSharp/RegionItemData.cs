using System;
using UnityEngine.Scripting;

// Token: 0x02000395 RID: 917
[Preserve]
public class RegionItemData
{
	// Token: 0x06001B34 RID: 6964 RVA: 0x000A1891 File Offset: 0x0009FA91
	public RegionItemData(int x, int z, int updateTime)
	{
		this.X = x;
		this.Z = z;
		this.UpdateTime = updateTime;
	}

	// Token: 0x06001B35 RID: 6965 RVA: 0x000A18AE File Offset: 0x0009FAAE
	public void Update(int x, int z, int updateTime)
	{
		this.X = x;
		this.Z = z;
		this.UpdateTime = updateTime;
	}

	// Token: 0x06001B36 RID: 6966 RVA: 0x000A18C5 File Offset: 0x0009FAC5
	public void Update(DynamicMeshItem item)
	{
		this.X = item.WorldPosition.x;
		this.Z = item.WorldPosition.z;
		this.UpdateTime = item.UpdateTime;
	}

	// Token: 0x0400118A RID: 4490
	public int X;

	// Token: 0x0400118B RID: 4491
	public int Z;

	// Token: 0x0400118C RID: 4492
	public int UpdateTime;
}
