using System;
using UnityEngine;

// Token: 0x02000C63 RID: 3171
public interface ITerrainGenerator
{
	// Token: 0x06006005 RID: 24581
	void Init(World _world, IBiomeProvider _biomeProvider, int _seed);

	// Token: 0x06006006 RID: 24582
	void GenerateTerrain(World worldData, Chunk chunk, GameRandom _random);

	// Token: 0x06006007 RID: 24583
	void GenerateTerrain(World worldData, Chunk chunk, GameRandom _random, Vector3i _areaStart, Vector3i _areaSize, bool _bFillEmptyBlocks, bool _isReset);

	// Token: 0x06006008 RID: 24584
	byte GetTerrainHeightByteAt(int _xWorld, int _zWorld);

	// Token: 0x06006009 RID: 24585
	sbyte GetDensityAt(int _xWorld, int _yWorld, int _zWorld, BiomeDefinition _bd, float _biomeIntensity);

	// Token: 0x0600600A RID: 24586
	Vector3 GetTerrainNormalAt(int _xWorld, int _zWorld, BiomeDefinition _bd, float _biomeIntensity);

	// Token: 0x0600600B RID: 24587
	float GetTerrainHeightAt(int _xWorld, int _zWorld);
}
