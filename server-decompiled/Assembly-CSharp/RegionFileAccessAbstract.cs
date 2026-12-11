using System;
using System.IO;

// Token: 0x02000BA7 RID: 2983
public abstract class RegionFileAccessAbstract
{
	// Token: 0x060059D1 RID: 22993 RVA: 0x0000640C File Offset: 0x0000460C
	public RegionFileAccessAbstract()
	{
	}

	// Token: 0x060059D2 RID: 22994 RVA: 0x002295D8 File Offset: 0x002277D8
	public static bool ExtractKey(string _filename, out long _key)
	{
		_key = 0L;
		if (_filename.Length > 0 && _filename.StartsWith("r.") && _filename.EndsWith(".ttc"))
		{
			string text = GameIO.RemoveExtension(_filename.Substring(2), ".ttc");
			int num = text.IndexOf(".");
			int num2;
			int num3;
			if (num > 0 && int.TryParse(text.Substring(0, num), out num2) && int.TryParse(text.Substring(num + 1), out num3))
			{
				_key = WorldChunkCache.MakeChunkKey(num2, num3);
				return true;
			}
		}
		return false;
	}

	// Token: 0x060059D3 RID: 22995 RVA: 0x0022965D File Offset: 0x0022785D
	public static string MakeFilename(int _x, int _z)
	{
		return string.Concat(new string[]
		{
			"r.",
			_x.ToString(),
			".",
			_z.ToString(),
			".ttc"
		});
	}

	// Token: 0x060059D4 RID: 22996 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void Close()
	{
	}

	// Token: 0x17000993 RID: 2451
	// (get) Token: 0x060059D5 RID: 22997
	public abstract int ChunksPerRegionPerDimension { get; }

	// Token: 0x060059D6 RID: 22998
	public abstract void ReadDirectory(string _dir, Action<long, string, uint> _chunkAndTimeStampHandler);

	// Token: 0x060059D7 RID: 22999
	public abstract Stream GetOutputStream(string _dir, int _chunkX, int _chunkZ, string _ext);

	// Token: 0x060059D8 RID: 23000
	public abstract Stream GetInputStream(string _dir, int _chunkX, int _chunkZ, string _ext);

	// Token: 0x060059D9 RID: 23001
	public abstract void Remove(string _dir, int _chunkX, int _chunkZ);

	// Token: 0x060059DA RID: 23002 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void OptimizeLayouts()
	{
	}

	// Token: 0x060059DB RID: 23003
	public abstract void ClearCache();

	// Token: 0x060059DC RID: 23004
	public abstract void RemoveRegionFromCache(int _regionX, int _regionZ, string _dir);

	// Token: 0x060059DD RID: 23005 RVA: 0x000883A8 File Offset: 0x000865A8
	public virtual int GetChunkByteCount(string _dir, int _chunkX, int _chunkZ)
	{
		throw new NotImplementedException();
	}

	// Token: 0x060059DE RID: 23006 RVA: 0x000883A8 File Offset: 0x000865A8
	public virtual long GetTotalByteCount(string _dir)
	{
		throw new NotImplementedException();
	}
}
