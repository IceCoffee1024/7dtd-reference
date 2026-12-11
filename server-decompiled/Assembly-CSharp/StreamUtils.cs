using System;
using System.IO;
using UnityEngine;

// Token: 0x020014E8 RID: 5352
public static class StreamUtils
{
	// Token: 0x0600A73E RID: 42814 RVA: 0x003E5A24 File Offset: 0x003E3C24
	public static long ReadInt64(Stream clientStream)
	{
		return (long)(clientStream.ReadByte() & 255) | ((long)(clientStream.ReadByte() & 255) << 8) | ((long)(clientStream.ReadByte() & 255) << 16) | ((long)(clientStream.ReadByte() & 255) << 24) | ((long)(clientStream.ReadByte() & 255) << 32) | ((long)(clientStream.ReadByte() & 255) << 40) | ((long)(clientStream.ReadByte() & 255) << 48) | ((long)(clientStream.ReadByte() & 255) << 56);
	}

	// Token: 0x0600A73F RID: 42815 RVA: 0x003E5AB4 File Offset: 0x003E3CB4
	public static void Write(Stream clientStream, long v)
	{
		clientStream.WriteByte((byte)(v & 255L));
		clientStream.WriteByte((byte)((v >> 8) & 255L));
		clientStream.WriteByte((byte)((v >> 16) & 255L));
		clientStream.WriteByte((byte)((v >> 24) & 255L));
		clientStream.WriteByte((byte)((v >> 32) & 255L));
		clientStream.WriteByte((byte)((v >> 40) & 255L));
		clientStream.WriteByte((byte)((v >> 48) & 255L));
		clientStream.WriteByte((byte)((v >> 56) & 255L));
	}

	// Token: 0x0600A740 RID: 42816 RVA: 0x003E5B4D File Offset: 0x003E3D4D
	public static int ReadInt32(Stream clientStream)
	{
		return 0 | (clientStream.ReadByte() & 255) | ((clientStream.ReadByte() & 255) << 8) | ((clientStream.ReadByte() & 255) << 16) | ((clientStream.ReadByte() & 255) << 24);
	}

	// Token: 0x0600A741 RID: 42817 RVA: 0x003E5B8C File Offset: 0x003E3D8C
	public static int ReadInt32(byte[] buffer, ref int offset)
	{
		int num = 0;
		int num2 = offset;
		offset = num2 + 1;
		int num3 = num | (int)buffer[num2];
		num2 = offset;
		offset = num2 + 1;
		int num4 = num3 | ((int)buffer[num2] << 8);
		num2 = offset;
		offset = num2 + 1;
		int num5 = num4 | ((int)buffer[num2] << 16);
		num2 = offset;
		offset = num2 + 1;
		return num5 | ((int)buffer[num2] << 24);
	}

	// Token: 0x0600A742 RID: 42818 RVA: 0x003E5BD4 File Offset: 0x003E3DD4
	public static void Write(Stream clientStream, int v)
	{
		clientStream.WriteByte((byte)(v & 255));
		clientStream.WriteByte((byte)((v >> 8) & 255));
		clientStream.WriteByte((byte)((v >> 16) & 255));
		clientStream.WriteByte((byte)((v >> 24) & 255));
	}

	// Token: 0x0600A743 RID: 42819 RVA: 0x003E5C24 File Offset: 0x003E3E24
	public static void Write(byte[] buffer, int v, ref int offset)
	{
		int num = offset;
		offset = num + 1;
		buffer[num] = (byte)(v & 255);
		num = offset;
		offset = num + 1;
		buffer[num] = (byte)((v >> 8) & 255);
		num = offset;
		offset = num + 1;
		buffer[num] = (byte)((v >> 16) & 255);
		num = offset;
		offset = num + 1;
		buffer[num] = (byte)((v >> 24) & 255);
	}

	// Token: 0x0600A744 RID: 42820 RVA: 0x003E5C85 File Offset: 0x003E3E85
	public static ushort ReadUInt16(Stream clientStream)
	{
		return 0 | (ushort)(clientStream.ReadByte() & 255) | (ushort)((clientStream.ReadByte() & 255) << 8);
	}

	// Token: 0x0600A745 RID: 42821 RVA: 0x003E5CA8 File Offset: 0x003E3EA8
	public static ushort ReadUInt16(byte[] buffer, ref int offset)
	{
		byte b = 0;
		int num = offset;
		offset = num + 1;
		ushort num2 = (ushort)(b | buffer[num]);
		num = offset;
		offset = num + 1;
		return num2 | (ushort)(buffer[num] << 8);
	}

	// Token: 0x0600A746 RID: 42822 RVA: 0x003E5CD3 File Offset: 0x003E3ED3
	public static void Write(Stream clientStream, ushort v)
	{
		clientStream.WriteByte((byte)(v & 255));
		clientStream.WriteByte((byte)((v >> 8) & 255));
	}

	// Token: 0x0600A747 RID: 42823 RVA: 0x003E5CF3 File Offset: 0x003E3EF3
	public static short ReadInt16(Stream clientStream)
	{
		return 0 | (short)(clientStream.ReadByte() & 255) | (short)((clientStream.ReadByte() & 255) << 8);
	}

	// Token: 0x0600A748 RID: 42824 RVA: 0x003E5D18 File Offset: 0x003E3F18
	public static short ReadInt16(byte[] buffer, ref int offset)
	{
		byte b = 0;
		int num = offset;
		offset = num + 1;
		short num2 = (short)(b | buffer[num]);
		num = offset;
		offset = num + 1;
		return num2 | (short)(buffer[num] << 8);
	}

	// Token: 0x0600A749 RID: 42825 RVA: 0x003E5CD3 File Offset: 0x003E3ED3
	public static void Write(Stream clientStream, short v)
	{
		clientStream.WriteByte((byte)(v & 255));
		clientStream.WriteByte((byte)((v >> 8) & 255));
	}

	// Token: 0x0600A74A RID: 42826 RVA: 0x003E5D43 File Offset: 0x003E3F43
	public static byte ReadByte(Stream clientStream)
	{
		return (byte)clientStream.ReadByte();
	}

	// Token: 0x0600A74B RID: 42827 RVA: 0x003E5D4C File Offset: 0x003E3F4C
	public static byte ReadByte(byte[] buffer, ref int offset)
	{
		int num = offset;
		offset = num + 1;
		return buffer[num];
	}

	// Token: 0x0600A74C RID: 42828 RVA: 0x003E5D64 File Offset: 0x003E3F64
	public static void Write(Stream clientStream, byte _b)
	{
		clientStream.WriteByte(_b);
	}

	// Token: 0x0600A74D RID: 42829 RVA: 0x003E5D6D File Offset: 0x003E3F6D
	public static void Write(BinaryWriter _bw, Vector3 _v)
	{
		_bw.Write(_v.x);
		_bw.Write(_v.y);
		_bw.Write(_v.z);
	}

	// Token: 0x0600A74E RID: 42830 RVA: 0x003E5D96 File Offset: 0x003E3F96
	public static Vector3 ReadVector3(BinaryReader _br)
	{
		return new Vector3(_br.ReadSingle(), _br.ReadSingle(), _br.ReadSingle());
	}

	// Token: 0x0600A74F RID: 42831 RVA: 0x003E5DAF File Offset: 0x003E3FAF
	public static void Write(BinaryWriter _bw, Vector3i _v)
	{
		_bw.Write(_v.x);
		_bw.Write(_v.y);
		_bw.Write(_v.z);
	}

	// Token: 0x0600A750 RID: 42832 RVA: 0x003E5DD5 File Offset: 0x003E3FD5
	public static Vector3i ReadVector3i(BinaryReader _br)
	{
		return new Vector3i(_br.ReadInt32(), _br.ReadInt32(), _br.ReadInt32());
	}

	// Token: 0x0600A751 RID: 42833 RVA: 0x003E5DEE File Offset: 0x003E3FEE
	public static void Write(BinaryWriter _bw, Vector2 _v)
	{
		_bw.Write(_v.x);
		_bw.Write(_v.y);
	}

	// Token: 0x0600A752 RID: 42834 RVA: 0x003E5E0A File Offset: 0x003E400A
	public static Vector2 ReadVector2(BinaryReader _br)
	{
		return new Vector2(_br.ReadSingle(), _br.ReadSingle());
	}

	// Token: 0x0600A753 RID: 42835 RVA: 0x003E5E1D File Offset: 0x003E401D
	public static void Write(BinaryWriter _bw, Vector2i _v)
	{
		_bw.Write(_v.x);
		_bw.Write(_v.y);
	}

	// Token: 0x0600A754 RID: 42836 RVA: 0x003E5E37 File Offset: 0x003E4037
	public static Vector2i ReadVector2i(BinaryReader _br)
	{
		return new Vector2i(_br.ReadInt32(), _br.ReadInt32());
	}

	// Token: 0x0600A755 RID: 42837 RVA: 0x003E5E4A File Offset: 0x003E404A
	public static void Write(BinaryWriter _bw, Quaternion _q)
	{
		_bw.Write(_q.x);
		_bw.Write(_q.y);
		_bw.Write(_q.z);
		_bw.Write(_q.w);
	}

	// Token: 0x0600A756 RID: 42838 RVA: 0x003E5E80 File Offset: 0x003E4080
	public static Quaternion ReadQuaterion(BinaryReader _br)
	{
		return new Quaternion(_br.ReadSingle(), _br.ReadSingle(), _br.ReadSingle(), _br.ReadSingle());
	}

	// Token: 0x0600A757 RID: 42839 RVA: 0x003E5E9F File Offset: 0x003E409F
	public static Color ReadColor(BinaryReader _br)
	{
		return new Color(_br.ReadSingle(), _br.ReadSingle(), _br.ReadSingle(), _br.ReadSingle());
	}

	// Token: 0x0600A758 RID: 42840 RVA: 0x003E5EBE File Offset: 0x003E40BE
	public static void Write(BinaryWriter _bw, Color _c)
	{
		_bw.Write(_c.r);
		_bw.Write(_c.g);
		_bw.Write(_c.b);
		_bw.Write(_c.a);
	}

	// Token: 0x0600A759 RID: 42841 RVA: 0x003E5EF4 File Offset: 0x003E40F4
	public static Color ReadColor32(BinaryReader _br)
	{
		uint num = _br.ReadUInt32();
		return new Color(((num >> 24) & 255U) / 255f, ((num >> 16) & 255U) / 255f, ((num >> 8) & 255U) / 255f, (num & 255U) / 255f);
	}

	// Token: 0x0600A75A RID: 42842 RVA: 0x003E5F54 File Offset: 0x003E4154
	public static void WriteColor32(BinaryWriter _bw, Color _c)
	{
		uint num = ((uint)(_c.r * 255f) << 24) | ((uint)(_c.g * 255f) << 16) | ((uint)(_c.b * 255f) << 8) | (uint)(_c.a * 255f);
		_bw.Write(num);
	}

	// Token: 0x0600A75B RID: 42843 RVA: 0x003E5FA8 File Offset: 0x003E41A8
	public static void Write(BinaryWriter _bw, string _s)
	{
		_bw.Write(_s != null);
		if (_s != null)
		{
			_bw.Write(_s);
		}
	}

	// Token: 0x0600A75C RID: 42844 RVA: 0x003E5FBE File Offset: 0x003E41BE
	public static string ReadString(BinaryReader _br)
	{
		if (!_br.ReadBoolean())
		{
			return null;
		}
		return _br.ReadString();
	}

	// Token: 0x0600A75D RID: 42845 RVA: 0x003E5FD0 File Offset: 0x003E41D0
	public static void Write7BitEncodedSignedInt(Stream _stream, int _value)
	{
		long num = (long)_value;
		bool flag = num < 0L;
		num = Math.Abs(num);
		long num2 = (num >> 6) & 33554431L;
		byte b = (byte)(num & 63L);
		if (num2 != 0L)
		{
			b |= 128;
		}
		if (flag)
		{
			b |= 64;
		}
		StreamUtils.Write(_stream, b);
		for (num = num2; num != 0L; num = num2)
		{
			num2 = (num >> 7) & 16777215L;
			b = (byte)(num & 127L);
			if (num2 != 0L)
			{
				b |= 128;
			}
			StreamUtils.Write(_stream, b);
		}
	}

	// Token: 0x0600A75E RID: 42846 RVA: 0x003E6048 File Offset: 0x003E4248
	public static void Write7BitEncodedInt(Stream _stream, int _value)
	{
		do
		{
			int num = (_value >> 7) & 16777215;
			byte b = (byte)(_value & 127);
			if (num != 0)
			{
				b |= 128;
			}
			StreamUtils.Write(_stream, b);
			_value = num;
		}
		while (_value != 0);
	}

	// Token: 0x0600A75F RID: 42847 RVA: 0x003E607C File Offset: 0x003E427C
	public static int Read7BitEncodedSignedInt(Stream _stream)
	{
		int num = 0;
		int i = 0;
		byte b = (byte)(_stream.ReadByte() & 255);
		num |= (int)(b & 63);
		i += 6;
		bool flag = (b & 64) > 0;
		if ((b & 128) != 0)
		{
			while (i < 32)
			{
				b = (byte)(_stream.ReadByte() & 255);
				num |= (int)(b & 127) << i;
				i += 7;
				if ((b & 128) == 0)
				{
					if (!flag)
					{
						return num;
					}
					return -num;
				}
			}
			throw new FormatException("Illegal encoding for 7 bit encoded int");
		}
		if (!flag)
		{
			return num;
		}
		return -num;
	}

	// Token: 0x0600A760 RID: 42848 RVA: 0x003E6100 File Offset: 0x003E4300
	public static int Read7BitEncodedInt(Stream _stream)
	{
		int num = 0;
		int i = 0;
		while (i < 35)
		{
			byte b = (byte)(_stream.ReadByte() & 255);
			num |= (int)(b & 127) << i;
			i += 7;
			if ((b & 128) == 0)
			{
				return num;
			}
		}
		throw new FormatException("Illegal encoding for 7 bit encoded int");
	}

	// Token: 0x0600A761 RID: 42849 RVA: 0x003E614C File Offset: 0x003E434C
	public unsafe static Guid ReadGuid(BinaryReader _br)
	{
		Span<byte> span = new Span<byte>(stackalloc byte[(UIntPtr)16], 16);
		if (_br.Read(span) != 16)
		{
			throw new EndOfStreamException("Failed to read 16 bytes for Guid");
		}
		return new Guid(span);
	}

	// Token: 0x0600A762 RID: 42850 RVA: 0x003E6188 File Offset: 0x003E4388
	public unsafe static void Write(BinaryWriter _bw, Guid _guid)
	{
		Span<byte> span = new Span<byte>(stackalloc byte[(UIntPtr)16], 16);
		if (!_guid.TryWriteBytes(span))
		{
			throw new InvalidOperationException("Failed to write Guid to span");
		}
		_bw.Write(span);
	}

	// Token: 0x0600A763 RID: 42851 RVA: 0x003E61C4 File Offset: 0x003E43C4
	public static void StreamCopy(Stream _source, Stream _destination, byte[] _tempBuf = null, bool _bFlush = true)
	{
		byte[] array = _tempBuf ?? MemoryPools.poolByte.Alloc(4096);
		bool flag = true;
		while (flag)
		{
			int num = _source.Read(array, 0, array.Length);
			if (num > 0)
			{
				_destination.Write(array, 0, num);
			}
			else
			{
				if (_bFlush)
				{
					_destination.Flush();
				}
				flag = false;
			}
		}
		if (_tempBuf == null)
		{
			MemoryPools.poolByte.Free(array);
		}
	}

	// Token: 0x0600A764 RID: 42852 RVA: 0x003E6224 File Offset: 0x003E4424
	public static void StreamCopy(Stream _source, Stream _destination, int _length, byte[] _tempBuf = null, bool _bFlush = true)
	{
		byte[] array = _tempBuf ?? MemoryPools.poolByte.Alloc(4096);
		bool flag = true;
		while (flag)
		{
			int num = _source.Read(array, 0, Math.Min(_length, array.Length));
			if (num > 0)
			{
				_destination.Write(array, 0, num);
				_length -= num;
			}
			else
			{
				if (_bFlush)
				{
					_destination.Flush();
				}
				flag = false;
			}
		}
		if (_tempBuf == null)
		{
			MemoryPools.poolByte.Free(array);
		}
	}

	// Token: 0x0600A765 RID: 42853 RVA: 0x003E6290 File Offset: 0x003E4490
	public static void WriteStreamToFile(Stream _source, string _fileName)
	{
		using (Stream stream = SdFile.Create(_fileName))
		{
			StreamUtils.StreamCopy(_source, stream, null, true);
		}
	}

	// Token: 0x0600A766 RID: 42854 RVA: 0x003E62CC File Offset: 0x003E44CC
	public static void WriteStreamToFile(Stream _source, string _fileName, int _length)
	{
		using (Stream stream = SdFile.Create(_fileName))
		{
			StreamUtils.StreamCopy(_source, stream, _length, null, true);
		}
	}

	// Token: 0x0600A767 RID: 42855 RVA: 0x003E6308 File Offset: 0x003E4508
	public static MemoryStream ToBlob(Action<PooledBinaryWriter> _write)
	{
		MemoryStream memoryStream = new MemoryStream();
		using (PooledBinaryWriter pooledBinaryWriter = MemoryPools.poolBinaryWriter.AllocSync(false))
		{
			pooledBinaryWriter.SetBaseStream(memoryStream);
			_write(pooledBinaryWriter);
		}
		return memoryStream;
	}

	// Token: 0x0600A768 RID: 42856 RVA: 0x003E6354 File Offset: 0x003E4554
	public static void FromBlob(MemoryStream _blob, Action<PooledBinaryReader> _read)
	{
		if (_blob == null || _blob.Length == 0L)
		{
			return;
		}
		ArraySegment<byte> blobData = StreamUtils.GetBlobData(_blob);
		using (MemoryStream memoryStream = new MemoryStream(blobData.Array, blobData.Offset, blobData.Count, false))
		{
			using (PooledBinaryReader pooledBinaryReader = MemoryPools.poolBinaryReader.AllocSync(false))
			{
				pooledBinaryReader.SetBaseStream(memoryStream);
				_read(pooledBinaryReader);
			}
		}
	}

	// Token: 0x0600A769 RID: 42857 RVA: 0x003E63DC File Offset: 0x003E45DC
	public static MemoryStream ReadBlob(PooledBinaryReader _br)
	{
		int num = _br.ReadInt32();
		if (num <= 0)
		{
			return new MemoryStream();
		}
		byte[] array = _br.ReadBytes(num);
		return new MemoryStream(array, 0, array.Length, true, true);
	}

	// Token: 0x0600A76A RID: 42858 RVA: 0x003E6410 File Offset: 0x003E4610
	public static void WriteBlob(PooledBinaryWriter _bw, MemoryStream _blob)
	{
		ArraySegment<byte> blobData = StreamUtils.GetBlobData(_blob);
		_bw.Write(blobData.Count);
		_bw.Write(blobData.Array, blobData.Offset, blobData.Count);
	}

	// Token: 0x0600A76B RID: 42859 RVA: 0x003E644C File Offset: 0x003E464C
	[PublicizedFrom(EAccessModifier.Private)]
	public static ArraySegment<byte> GetBlobData(MemoryStream _blob)
	{
		ArraySegment<byte> arraySegment;
		if (_blob.TryGetBuffer(out arraySegment))
		{
			return arraySegment;
		}
		return new ArraySegment<byte>(_blob.ToArray());
	}
}
