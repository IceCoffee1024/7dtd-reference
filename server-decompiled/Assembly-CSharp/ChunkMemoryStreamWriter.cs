using System;
using System.IO;

// Token: 0x02000BA8 RID: 2984
[PublicizedFrom(EAccessModifier.Internal)]
public class ChunkMemoryStreamWriter : MemoryStream
{
	// Token: 0x060059DF RID: 23007 RVA: 0x00229696 File Offset: 0x00227896
	public ChunkMemoryStreamWriter()
		: this(new byte[512000])
	{
	}

	// Token: 0x060059E0 RID: 23008 RVA: 0x002296A8 File Offset: 0x002278A8
	[PublicizedFrom(EAccessModifier.Private)]
	public ChunkMemoryStreamWriter(byte[] _buffer)
		: base(_buffer)
	{
		this.buffer = _buffer;
	}

	// Token: 0x060059E1 RID: 23009 RVA: 0x002296B8 File Offset: 0x002278B8
	public void Init(RegionFileAccessMultipleChunks _regionFileAccess, string _dir, int _x, int _z, string _ext)
	{
		this.dir = _dir;
		this.chunkX = _x;
		this.chunkZ = _z;
		this.ext = _ext;
		this.regionFileAccess = _regionFileAccess;
		this.Seek(0L, SeekOrigin.Begin);
	}

	// Token: 0x060059E2 RID: 23010 RVA: 0x002296E9 File Offset: 0x002278E9
	public override void Close()
	{
		this.regionFileAccess.Write(this.dir, this.chunkX, this.chunkZ, this.ext, this.buffer, (int)this.Position);
	}

	// Token: 0x040045E4 RID: 17892
	[PublicizedFrom(EAccessModifier.Private)]
	public string dir;

	// Token: 0x040045E5 RID: 17893
	[PublicizedFrom(EAccessModifier.Private)]
	public int chunkX;

	// Token: 0x040045E6 RID: 17894
	[PublicizedFrom(EAccessModifier.Private)]
	public int chunkZ;

	// Token: 0x040045E7 RID: 17895
	[PublicizedFrom(EAccessModifier.Private)]
	public string ext;

	// Token: 0x040045E8 RID: 17896
	[PublicizedFrom(EAccessModifier.Private)]
	public RegionFileAccessMultipleChunks regionFileAccess;

	// Token: 0x040045E9 RID: 17897
	[PublicizedFrom(EAccessModifier.Private)]
	public byte[] buffer;
}
