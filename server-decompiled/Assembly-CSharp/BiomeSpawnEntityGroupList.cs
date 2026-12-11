using System;
using System.Collections.Generic;

// Token: 0x02000AF7 RID: 2807
public class BiomeSpawnEntityGroupList
{
	// Token: 0x0600537E RID: 21374 RVA: 0x00201430 File Offset: 0x001FF630
	public BiomeSpawnEntityGroupData Find(int _idHash)
	{
		for (int i = 0; i < this.list.Count; i++)
		{
			if (this.list[i].idHash == _idHash)
			{
				return this.list[i];
			}
		}
		return null;
	}

	// Token: 0x04004137 RID: 16695
	public List<BiomeSpawnEntityGroupData> list = new List<BiomeSpawnEntityGroupData>();
}
