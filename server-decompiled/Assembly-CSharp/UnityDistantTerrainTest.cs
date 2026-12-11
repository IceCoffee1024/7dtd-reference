using System;
using UnityEngine;

// Token: 0x02000BF5 RID: 3061
public class UnityDistantTerrainTest
{
	// Token: 0x06005BA6 RID: 23462 RVA: 0x0023874E File Offset: 0x0023694E
	public static void Create()
	{
		UnityDistantTerrainTest.Instance = new UnityDistantTerrainTest();
	}

	// Token: 0x06005BA7 RID: 23463 RVA: 0x0023875C File Offset: 0x0023695C
	public void LoadTerrain()
	{
		if (!this.parentObj)
		{
			this.parentObj = new GameObject("DistantUnityTerrain");
		}
		UnityDistantTerrain.Config config = new UnityDistantTerrain.Config
		{
			DataWidth = this.hmWidth,
			DataHeight = this.hmHeight,
			DataTileSize = 512,
			DataSteps = 2,
			SplatSteps = 1,
			MetersPerHeightPix = 2,
			MaxHeight = 256,
			PixelError = 5
		};
		int num = Mathf.CeilToInt((float)(Mathf.Clamp(GamePrefs.GetInt(EnumGamePrefs.OptionsGfxTerrainQuality), 2, 4) * 512) / (float)config.ChunkWorldSize * 2f) + 1;
		int num2 = config.DataWidth / config.DataTileSize;
		int num3 = config.DataHeight / config.DataTileSize;
		TileAreaConfig tileAreaConfig = new TileAreaConfig
		{
			tileStart = new Vector2i(-num2 / 2, -num3 / 2),
			tileEnd = new Vector2i(Utils.FastMax(0, num2 / 2 - 1), Utils.FastMax(0, num3 / 2 - 1)),
			tileSizeInWorldUnits = config.ChunkWorldSize,
			bWrapAroundX = false,
			bWrapAroundZ = false
		};
		TileAreaConfig tileAreaConfig2 = tileAreaConfig;
		tileAreaConfig2.tileSizeInWorldUnits = config.DataTileSize;
		ITileArea<float[,]> tileArea = this.LoadTerrainHeightTiles(tileAreaConfig, this.HeightMap, config.DataWidth, config.DataHeight, config.DataTileSize);
		this.unityTerrain = new UnityDistantTerrain();
		this.unityTerrain.Init(this.parentObj, config, num, this.TerrainMaterial, this.WaterMaterial, this.WaterChunks16x16Width, this.WaterChunks16x16, tileArea, null, null, null);
	}

	// Token: 0x06005BA8 RID: 23464 RVA: 0x002388FC File Offset: 0x00236AFC
	public ITileArea<float[,]> LoadTerrainHeightTiles(TileAreaConfig _config, IBackedArray<ushort> _rawHeightMap, int _heightMapWidth, int _heightMapHeight, int _sliceAtPix)
	{
		if (PlatformOptimizations.FileBackedTerrainTiles)
		{
			TileFile<float> tileFile = HeightMapUtils.ConvertAndSliceUnityHeightmapQuarteredToFile(_rawHeightMap, _heightMapWidth, _heightMapHeight, _sliceAtPix);
			return new TileAreaCache<float>(_config, tileFile, 9);
		}
		float[,][,] array = HeightMapUtils.ConvertAndSliceUnityHeightmapQuartered(_rawHeightMap, _heightMapWidth, _heightMapHeight, _sliceAtPix);
		return new TileArea<float[,]>(_config, array);
	}

	// Token: 0x06005BA9 RID: 23465 RVA: 0x00238939 File Offset: 0x00236B39
	public void FrameUpdate(EntityPlayerLocal _player)
	{
		if (this.unityTerrain != null)
		{
			this.unityTerrain.FrameUpdate(_player);
		}
	}

	// Token: 0x06005BAA RID: 23466 RVA: 0x0023894F File Offset: 0x00236B4F
	public void OnChunkVisible(int _chunkX, int _chunkZ, bool _visible)
	{
		if (this.unityTerrain != null)
		{
			this.unityTerrain.OnChunkUpdate(_chunkX, _chunkZ, _visible);
		}
	}

	// Token: 0x06005BAB RID: 23467 RVA: 0x00238967 File Offset: 0x00236B67
	public void Cleanup()
	{
		if (this.unityTerrain != null)
		{
			this.unityTerrain.Cleanup();
			this.unityTerrain = null;
		}
		global::UnityEngine.Object.Destroy(this.parentObj);
	}

	// Token: 0x0400477A RID: 18298
	public const string cGameObjectName = "DistantUnityTerrain";

	// Token: 0x0400477B RID: 18299
	public static UnityDistantTerrainTest Instance;

	// Token: 0x0400477C RID: 18300
	public UnityDistantTerrain unityTerrain;

	// Token: 0x0400477D RID: 18301
	public IBackedArray<ushort> HeightMap;

	// Token: 0x0400477E RID: 18302
	public int hmWidth = 6144;

	// Token: 0x0400477F RID: 18303
	public int hmHeight = 6144;

	// Token: 0x04004780 RID: 18304
	public Material TerrainMaterial;

	// Token: 0x04004781 RID: 18305
	public Material WaterMaterial;

	// Token: 0x04004782 RID: 18306
	public int WaterChunks16x16Width;

	// Token: 0x04004783 RID: 18307
	public byte[] WaterChunks16x16;

	// Token: 0x04004784 RID: 18308
	public GameObject parentObj;

	// Token: 0x04004785 RID: 18309
	[PublicizedFrom(EAccessModifier.Private)]
	public const int cTileSize = 512;
}
