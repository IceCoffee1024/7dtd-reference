using System;

// Token: 0x02000BAD RID: 2989
public class RegionFileAccessRaw : RegionFileAccessMultipleChunks
{
	// Token: 0x17000994 RID: 2452
	// (get) Token: 0x060059F9 RID: 23033 RVA: 0x000817E9 File Offset: 0x0007F9E9
	public override int ChunksPerRegionPerDimension
	{
		get
		{
			return 8;
		}
	}

	// Token: 0x060059FA RID: 23034 RVA: 0x00229F5E File Offset: 0x0022815E
	public override void ReadDirectory(string _dir, Action<long, string, uint> _chunkAndTimeStampHandler)
	{
		this.ReadDirectory(_dir, _chunkAndTimeStampHandler, 8);
	}

	// Token: 0x060059FB RID: 23035 RVA: 0x00229F6C File Offset: 0x0022816C
	[PublicizedFrom(EAccessModifier.Protected)]
	public override RegionFile OpenRegionFile(string _dir, int _regionX, int _regionZ, string _ext)
	{
		string text = RegionFile.ConstructFullFilePath(_dir, _regionX, _regionZ, _ext);
		if (SdFile.Exists(text))
		{
			return RegionFileRaw.Load(text, _regionX, _regionZ);
		}
		return RegionFileRaw.New(text, _regionX, _regionZ, 1024);
	}

	// Token: 0x060059FC RID: 23036 RVA: 0x00229FA2 File Offset: 0x002281A2
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void GetRegionCoords(int _chunkX, int _chunkZ, out int _regionX, out int _regionZ)
	{
		_regionX = (int)Math.Floor((double)_chunkX / 8.0);
		_regionZ = (int)Math.Floor((double)_chunkZ / 8.0);
	}
}
