using System;
using System.Collections;

// Token: 0x02000C62 RID: 3170
public interface IBiomeProvider
{
	// Token: 0x06005FF9 RID: 24569
	IEnumerator InitData();

	// Token: 0x06005FFA RID: 24570
	void Init(int _seed, string _worldName, WorldBiomes _biomes, string _params1, string _params2);

	// Token: 0x06005FFB RID: 24571
	int GetSubBiomeIdxAt(BiomeDefinition bd, int _x, int _y, int _z);

	// Token: 0x06005FFC RID: 24572
	BiomeDefinition GetBiomeAt(int _x, int _z);

	// Token: 0x06005FFD RID: 24573
	BiomeDefinition GetBiomeAt(int _x, int _z, out float _intensity);

	// Token: 0x06005FFE RID: 24574 RVA: 0x0001FF22 File Offset: 0x0001E122
	BiomeDefinition GetBiomeOrSubAt(int x, int z)
	{
		return null;
	}

	// Token: 0x06005FFF RID: 24575
	float GetHumidityAt(int x, int z);

	// Token: 0x06006000 RID: 24576
	float GetTemperatureAt(int x, int z);

	// Token: 0x06006001 RID: 24577
	float GetRadiationAt(int x, int z);

	// Token: 0x06006002 RID: 24578
	string GetWorldName();

	// Token: 0x06006003 RID: 24579
	BlockValue GetTopmostBlockValue(int xWorld, int zWorld);

	// Token: 0x06006004 RID: 24580 RVA: 0x000027FC File Offset: 0x000009FC
	void Cleanup()
	{
	}
}
