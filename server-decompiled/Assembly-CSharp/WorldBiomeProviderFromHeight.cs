using System;
using System.Collections;

// Token: 0x02000C68 RID: 3176
public class WorldBiomeProviderFromHeight : IBiomeProvider
{
	// Token: 0x06006024 RID: 24612 RVA: 0x00262F57 File Offset: 0x00261157
	public WorldBiomeProviderFromHeight(string _levelName, ITerrainGenerator _terrainGenerator, int _waterLevel, BiomeDefinition _waterBiome, BiomeDefinition _otherBiome)
	{
		this.worldName = _levelName;
		this.waterBiome = _waterBiome;
		this.otherBiome = _otherBiome;
		this.waterLevel = _waterLevel;
		this.terrainGenerator = _terrainGenerator;
	}

	// Token: 0x06006025 RID: 24613 RVA: 0x00262F84 File Offset: 0x00261184
	public string GetWorldName()
	{
		return this.worldName;
	}

	// Token: 0x06006026 RID: 24614 RVA: 0x000027FC File Offset: 0x000009FC
	public void SetBiomeSizeFactor(float _factor)
	{
	}

	// Token: 0x06006027 RID: 24615 RVA: 0x00262F8C File Offset: 0x0026118C
	public IEnumerator InitData()
	{
		yield break;
	}

	// Token: 0x06006028 RID: 24616 RVA: 0x000027FC File Offset: 0x000009FC
	public void Init(int _seed, string _worldName, WorldBiomes _biomes, string _params1, string _params2)
	{
	}

	// Token: 0x06006029 RID: 24617 RVA: 0x00100D71 File Offset: 0x000FEF71
	public int GetSubBiomeIdxAt(BiomeDefinition bd, int _x, int _y, int _z)
	{
		return -1;
	}

	// Token: 0x0600602A RID: 24618 RVA: 0x00262F94 File Offset: 0x00261194
	public BiomeDefinition GetBiomeAt(int x, int z, out float _intensity)
	{
		_intensity = 1f;
		return this.GetBiomeAt(x, z);
	}

	// Token: 0x0600602B RID: 24619 RVA: 0x00262FA5 File Offset: 0x002611A5
	public BiomeDefinition GetBiomeAt(int x, int z)
	{
		if (this.terrainGenerator.GetTerrainHeightAt(x, z) <= (float)this.waterLevel)
		{
			return this.waterBiome;
		}
		return this.otherBiome;
	}

	// Token: 0x0600602C RID: 24620 RVA: 0x00262FCA File Offset: 0x002611CA
	public Vector2i GetSize()
	{
		return new Vector2i(1, 1);
	}

	// Token: 0x0600602D RID: 24621 RVA: 0x00262FD3 File Offset: 0x002611D3
	public BiomeIntensity GetBiomeIntensityAt(int _x, int _z)
	{
		return BiomeIntensity.Default;
	}

	// Token: 0x0600602E RID: 24622 RVA: 0x0003D30A File Offset: 0x0003B50A
	public float GetHumidityAt(int x, int z)
	{
		return 0f;
	}

	// Token: 0x0600602F RID: 24623 RVA: 0x0003D30A File Offset: 0x0003B50A
	public float GetTemperatureAt(int x, int z)
	{
		return 0f;
	}

	// Token: 0x06006030 RID: 24624 RVA: 0x0003D30A File Offset: 0x0003B50A
	public float GetRadiationAt(int x, int z)
	{
		return 0f;
	}

	// Token: 0x06006031 RID: 24625 RVA: 0x001ABB29 File Offset: 0x001A9D29
	public BlockValue GetTopmostBlockValue(int xWorld, int zWorld)
	{
		return BlockValue.Air;
	}

	// Token: 0x04004B77 RID: 19319
	[PublicizedFrom(EAccessModifier.Private)]
	public string worldName;

	// Token: 0x04004B78 RID: 19320
	[PublicizedFrom(EAccessModifier.Private)]
	public BiomeDefinition waterBiome;

	// Token: 0x04004B79 RID: 19321
	[PublicizedFrom(EAccessModifier.Private)]
	public BiomeDefinition otherBiome;

	// Token: 0x04004B7A RID: 19322
	[PublicizedFrom(EAccessModifier.Private)]
	public ITerrainGenerator terrainGenerator;

	// Token: 0x04004B7B RID: 19323
	[PublicizedFrom(EAccessModifier.Private)]
	public int waterLevel;
}
