using System;

// Token: 0x02000C65 RID: 3173
[PublicizedFrom(EAccessModifier.Internal)]
public class TerrainFromDTM : TerrainGeneratorWithBiomeResource
{
	// Token: 0x0600600D RID: 24589 RVA: 0x00262624 File Offset: 0x00260824
	public void Init(ArrayWithOffset<byte> _dtm, IBiomeProvider _biomeProvider, string _levelName, string _worldPath, int _seed)
	{
		base.Init(null, _biomeProvider, _seed);
		this.m_DTM = _dtm;
		if (!HeightMapUtils.TryGetHeightDataFromResources(_levelName, out this.heightData))
		{
			this.heightData = HeightMapUtils.GetHeightDataFromWorld(_worldPath, true);
		}
		this.heightData = HeightMapUtils.SmoothTerrain(5, this.heightData);
	}

	// Token: 0x0600600E RID: 24590 RVA: 0x00262670 File Offset: 0x00260870
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void fillDensityInBlock(Chunk _chunk, int _x, int _y, int _z, BlockValue _bv)
	{
		int num = (_chunk.X << 4) + _x + this.heightData.GetLength(0) / 2;
		int num2 = (_chunk.Z << 4) + _z + this.heightData.GetLength(1) / 2;
		if (num < 0 || num2 < 0 || num >= this.heightData.GetLength(0) || num2 >= this.heightData.GetLength(1))
		{
			return;
		}
		float num3 = this.heightData[num, num2] + 0.5f;
		int num4 = (int)num3;
		sbyte b;
		if (_y < num4)
		{
			b = MarchingCubes.DensityTerrain;
		}
		else if (_y > num4 + 1)
		{
			b = MarchingCubes.DensityAir;
		}
		else
		{
			float num5 = num3 - (float)num4;
			if (num4 == _y)
			{
				b = (sbyte)((float)MarchingCubes.DensityTerrain * num5);
			}
			else
			{
				b = (sbyte)((float)MarchingCubes.DensityAir * (1f - num5));
			}
		}
		_chunk.SetDensity(_x, _y, _z, b);
	}

	// Token: 0x0600600F RID: 24591 RVA: 0x00262742 File Offset: 0x00260942
	public override sbyte GetDensityAt(int _xWorld, int _yWorld, int _zWorld, BiomeDefinition _bd, float _biomeIntensity)
	{
		if ((int)this.m_DTM[_xWorld, _zWorld] > _yWorld)
		{
			return MarchingCubes.DensityAir;
		}
		return MarchingCubes.DensityTerrain;
	}

	// Token: 0x06006010 RID: 24592 RVA: 0x00262760 File Offset: 0x00260960
	public override byte GetTerrainHeightByteAt(int _x, int _z)
	{
		int num = _x + this.heightData.GetLength(0) / 2;
		int num2 = _z + this.heightData.GetLength(1) / 2;
		if (num < 0 || num2 < 0 || num >= this.heightData.GetLength(0) || num2 >= this.heightData.GetLength(1))
		{
			return 0;
		}
		return (byte)((int)(this.heightData[num, num2] + 0.5f));
	}

	// Token: 0x06006011 RID: 24593 RVA: 0x002627CC File Offset: 0x002609CC
	public override float GetTerrainHeightAt(int x, int z)
	{
		float num;
		try
		{
			x += this.heightData.GetLength(0) / 2;
			z += this.heightData.GetLength(1) / 2;
			num = this.heightData[x, z];
		}
		catch (Exception)
		{
			num = 0f;
		}
		return num;
	}

	// Token: 0x04004B6E RID: 19310
	[PublicizedFrom(EAccessModifier.Private)]
	public ArrayWithOffset<byte> m_DTM;

	// Token: 0x04004B6F RID: 19311
	[PublicizedFrom(EAccessModifier.Private)]
	public float[,] heightData;
}
