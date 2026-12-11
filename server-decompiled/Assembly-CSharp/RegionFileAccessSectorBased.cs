using System;

// Token: 0x02000BAE RID: 2990
public class RegionFileAccessSectorBased : RegionFileAccessMultipleChunks
{
	// Token: 0x17000995 RID: 2453
	// (get) Token: 0x060059FE RID: 23038 RVA: 0x00229FD5 File Offset: 0x002281D5
	public override int ChunksPerRegionPerDimension
	{
		get
		{
			return 32;
		}
	}

	// Token: 0x060059FF RID: 23039 RVA: 0x00229FD9 File Offset: 0x002281D9
	public override void ReadDirectory(string _dir, Action<long, string, uint> _chunkAndTimeStampHandler)
	{
		this.ReadDirectory(_dir, _chunkAndTimeStampHandler, 32);
	}

	// Token: 0x06005A00 RID: 23040 RVA: 0x00229FE5 File Offset: 0x002281E5
	[PublicizedFrom(EAccessModifier.Protected)]
	public override RegionFile OpenRegionFile(string _dir, int _regionX, int _regionZ, string _ext)
	{
		return RegionFileSectorBased.Get(_dir, _regionX, _regionZ, _ext);
	}

	// Token: 0x06005A01 RID: 23041 RVA: 0x00229FF1 File Offset: 0x002281F1
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void GetRegionCoords(int _chunkX, int _chunkZ, out int _regionX, out int _regionZ)
	{
		_regionX = (int)Math.Floor((double)_chunkX / 32.0);
		_regionZ = (int)Math.Floor((double)_chunkZ / 32.0);
	}
}
