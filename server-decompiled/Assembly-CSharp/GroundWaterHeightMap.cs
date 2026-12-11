using System;

// Token: 0x02000CDA RID: 3290
public class GroundWaterHeightMap
{
	// Token: 0x06006489 RID: 25737 RVA: 0x00279E97 File Offset: 0x00278097
	public GroundWaterHeightMap(World _world)
	{
		this.world = _world;
	}

	// Token: 0x0600648A RID: 25738 RVA: 0x00279EA8 File Offset: 0x002780A8
	public bool TryInit()
	{
		if (this.poiColors != null && this.biomes != null)
		{
			return true;
		}
		ChunkProviderGenerateWorldFromRaw chunkProviderGenerateWorldFromRaw = this.world.ChunkCache.ChunkProvider as ChunkProviderGenerateWorldFromRaw;
		if (chunkProviderGenerateWorldFromRaw == null)
		{
			return false;
		}
		WorldDecoratorPOIFromImage poiFromImage = chunkProviderGenerateWorldFromRaw.poiFromImage;
		if (poiFromImage == null)
		{
			return false;
		}
		this.poiColors = poiFromImage.m_Poi;
		this.biomes = this.world.Biomes;
		return this.poiColors != null && this.biomes != null;
	}

	// Token: 0x0600648B RID: 25739 RVA: 0x00279F20 File Offset: 0x00278120
	[PublicizedFrom(EAccessModifier.Private)]
	public PoiMapElement GetPoiMapElement(int _worldX, int _worldZ)
	{
		if (!this.poiColors.Contains(_worldX, _worldZ))
		{
			return null;
		}
		byte data = this.poiColors.GetData(_worldX, _worldZ);
		if (data == 0)
		{
			return null;
		}
		return this.biomes.getPoiForColor((uint)data);
	}

	// Token: 0x0600648C RID: 25740 RVA: 0x00279F60 File Offset: 0x00278160
	public bool TryGetWaterHeightAt(int _worldX, int _worldZ, out int _height)
	{
		PoiMapElement poiMapElement = this.GetPoiMapElement(_worldX, _worldZ);
		if (poiMapElement == null)
		{
			_height = 0;
			return false;
		}
		if (poiMapElement.m_BlockValue.type != 240)
		{
			_height = 0;
			return false;
		}
		_height = poiMapElement.m_YPosFill;
		return true;
	}

	// Token: 0x04004E7F RID: 20095
	[PublicizedFrom(EAccessModifier.Private)]
	public World world;

	// Token: 0x04004E80 RID: 20096
	[PublicizedFrom(EAccessModifier.Private)]
	public WorldGridCompressedData<byte> poiColors;

	// Token: 0x04004E81 RID: 20097
	[PublicizedFrom(EAccessModifier.Private)]
	public WorldBiomes biomes;
}
