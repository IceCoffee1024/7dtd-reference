using System;
using System.IO;

// Token: 0x02000BA6 RID: 2982
public abstract class RegionFile
{
	// Token: 0x17000992 RID: 2450
	// (get) Token: 0x060059BF RID: 22975 RVA: 0x0022950C File Offset: 0x0022770C
	// (set) Token: 0x060059C0 RID: 22976 RVA: 0x00229514 File Offset: 0x00227714
	public long Length
	{
		get; [PublicizedFrom(EAccessModifier.Protected)]
		set;
	}

	// Token: 0x060059C1 RID: 22977 RVA: 0x0022951D File Offset: 0x0022771D
	public static string ConstructFullFilePath(string dir, int rX, int rZ, string ext)
	{
		return string.Format("{0}/r.{1}.{2}.{3}", new object[] { dir, rX, rZ, ext });
	}

	// Token: 0x060059C2 RID: 22978 RVA: 0x00229549 File Offset: 0x00227749
	[PublicizedFrom(EAccessModifier.Protected)]
	public RegionFile(string fullFilePath, int rX, int rZ)
	{
		this.regionX = rX;
		this.regionZ = rZ;
		this.fullFilePath = fullFilePath;
	}

	// Token: 0x060059C3 RID: 22979 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void Close()
	{
	}

	// Token: 0x060059C4 RID: 22980 RVA: 0x00229576 File Offset: 0x00227776
	public void GetPositionAndPath(out int regionX, out int regionZ, out string fullFilePath)
	{
		regionX = this.regionX;
		regionZ = this.regionZ;
		fullFilePath = this.fullFilePath;
	}

	// Token: 0x060059C5 RID: 22981
	public abstract void SaveHeaderData();

	// Token: 0x060059C6 RID: 22982
	public abstract void GetTimestampInfo(int cX, int cZ, out uint timeStamp);

	// Token: 0x060059C7 RID: 22983
	public abstract void SetTimestampInfo(int cX, int cZ, uint timeStamp);

	// Token: 0x060059C8 RID: 22984
	public abstract bool HasChunk(int _cX, int _cZ);

	// Token: 0x060059C9 RID: 22985
	public abstract int GetChunkByteCount(int _cX, int _cZ);

	// Token: 0x060059CA RID: 22986
	public abstract void ReadData(int cX, int cZ, Stream _targetStream);

	// Token: 0x060059CB RID: 22987
	public abstract void WriteData(int _cX, int _cZ, int _dataLength, byte _compression, byte[] _data, bool _saveHeaderToFile);

	// Token: 0x060059CC RID: 22988
	public abstract void RemoveChunk(int cX, int cZ);

	// Token: 0x060059CD RID: 22989
	public abstract void OptimizeLayout();

	// Token: 0x060059CE RID: 22990
	public abstract int ChunkCount();

	// Token: 0x060059CF RID: 22991 RVA: 0x00229590 File Offset: 0x00227790
	[PublicizedFrom(EAccessModifier.Protected)]
	public static short ToShort(short byte1, short byte2)
	{
		int num = ((int)byte2 << 8) + (int)byte1;
		short num2;
		try
		{
			num2 = Convert.ToInt16(num);
		}
		catch
		{
			num2 = 0;
		}
		return num2;
	}

	// Token: 0x060059D0 RID: 22992 RVA: 0x002295C4 File Offset: 0x002277C4
	[PublicizedFrom(EAccessModifier.Protected)]
	public static void FromShort(short number, out byte byte1, out byte byte2)
	{
		byte2 = (byte)(number >> 8);
		byte1 = (byte)(number & 255);
	}

	// Token: 0x040045DF RID: 17887
	[PublicizedFrom(EAccessModifier.Protected)]
	public readonly byte[] tempReadBuffer = new byte[4096];

	// Token: 0x040045E0 RID: 17888
	[PublicizedFrom(EAccessModifier.Protected)]
	public readonly string fullFilePath;

	// Token: 0x040045E1 RID: 17889
	[PublicizedFrom(EAccessModifier.Protected)]
	public readonly int regionX;

	// Token: 0x040045E2 RID: 17890
	[PublicizedFrom(EAccessModifier.Protected)]
	public readonly int regionZ;
}
