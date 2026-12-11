using System;
using System.IO;

// Token: 0x02000C59 RID: 3161
public class ExtensionChunkDatabase : DatabaseWithFixedDS<long, byte[]>
{
	// Token: 0x06005FB4 RID: 24500 RVA: 0x00261250 File Offset: 0x0025F450
	public ExtensionChunkDatabase(int _magicBytes, int AraSizeX, int AraSizeY, int ChunkSize)
		: base(_magicBytes, 4, AraSizeX * AraSizeY / ChunkSize / ChunkSize, ChunkSize * ChunkSize, -1L, -1)
	{
		this.SizeOfDataSet = ChunkSize * ChunkSize;
	}

	// Token: 0x06005FB5 RID: 24501 RVA: 0x00261276 File Offset: 0x0025F476
	[PublicizedFrom(EAccessModifier.Protected)]
	public override long readKey(BinaryReader _br)
	{
		return _br.ReadInt64();
	}

	// Token: 0x06005FB6 RID: 24502 RVA: 0x0026127E File Offset: 0x0025F47E
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void writeKey(BinaryWriter _bw, long _key)
	{
		_bw.Write(_key);
	}

	// Token: 0x06005FB7 RID: 24503 RVA: 0x00261288 File Offset: 0x0025F488
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void copyFromRead(byte[] _dataRead, byte[] _data)
	{
		for (int i = 0; i < _data.Length; i++)
		{
			_data[i] = _dataRead[i];
		}
	}

	// Token: 0x06005FB8 RID: 24504 RVA: 0x002612AC File Offset: 0x0025F4AC
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void copyToWrite(byte[] _data, byte[] _dataWrite)
	{
		for (int i = 0; i < _data.Length; i++)
		{
			_dataWrite[i] = _data[i];
		}
	}

	// Token: 0x06005FB9 RID: 24505 RVA: 0x002612CD File Offset: 0x0025F4CD
	[PublicizedFrom(EAccessModifier.Protected)]
	public override byte[] allocateDataStorage()
	{
		return new byte[this.SizeOfDataSet];
	}

	// Token: 0x04004B40 RID: 19264
	[PublicizedFrom(EAccessModifier.Private)]
	public int SizeOfDataSet;
}
