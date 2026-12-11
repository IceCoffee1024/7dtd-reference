using System;

// Token: 0x02000AF8 RID: 2808
public class BiomeSpawnEntityGroupData
{
	// Token: 0x06005380 RID: 21376 RVA: 0x00201488 File Offset: 0x001FF688
	public BiomeSpawnEntityGroupData(int _idHash, int _maxCount, int[] _respawndelay, EDaytime _daytime, BiomeSpawnEntityGroupData.eType _type)
	{
		this.idHash = _idHash;
		this.maxCount = _maxCount;
		this.daytime = _daytime;
		this.respawnDelayInWorldTime = _respawndelay;
		this.type = _type;
	}

	// Token: 0x04004138 RID: 16696
	public int idHash;

	// Token: 0x04004139 RID: 16697
	public string entityGroupName;

	// Token: 0x0400413A RID: 16698
	public int maxCount;

	// Token: 0x0400413B RID: 16699
	public int[] respawnDelayInWorldTime;

	// Token: 0x0400413C RID: 16700
	public EDaytime daytime;

	// Token: 0x0400413D RID: 16701
	public FastTags<TagGroup.Poi> POITags;

	// Token: 0x0400413E RID: 16702
	public FastTags<TagGroup.Poi> noPOITags;

	// Token: 0x0400413F RID: 16703
	public BiomeSpawnEntityGroupData.eType type;

	// Token: 0x02000AF9 RID: 2809
	public enum eType
	{
		// Token: 0x04004141 RID: 16705
		Normal,
		// Token: 0x04004142 RID: 16706
		Animal,
		// Token: 0x04004143 RID: 16707
		Rare
	}
}
