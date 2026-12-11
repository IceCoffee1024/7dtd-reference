using System;
using System.IO;
using System.Text;
using System.Threading;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x020014B4 RID: 5300
public class PooledBinaryReader : BinaryReader, IBinaryReaderOrWriter, IMemoryPoolableObject, IDisposable
{
	// Token: 0x170013B0 RID: 5040
	// (get) Token: 0x0600A5C1 RID: 42433 RVA: 0x003DEDAA File Offset: 0x003DCFAA
	public override Stream BaseStream
	{
		get
		{
			return this.baseStream;
		}
	}

	// Token: 0x170013B1 RID: 5041
	// (get) Token: 0x0600A5C2 RID: 42434 RVA: 0x003DEDB2 File Offset: 0x003DCFB2
	// (set) Token: 0x0600A5C3 RID: 42435 RVA: 0x003DEDBA File Offset: 0x003DCFBA
	public Encoding Encoding
	{
		get
		{
			return this.encoding;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			this.encoding = value;
			this.decoder = null;
		}
	}

	// Token: 0x0600A5C4 RID: 42436 RVA: 0x003DEDD8 File Offset: 0x003DCFD8
	public PooledBinaryReader()
		: base(Stream.Null)
	{
		this.Encoding = new UTF8Encoding(false, false);
		Interlocked.Increment(ref PooledBinaryReader.INSTANCES_CREATED);
		Interlocked.Increment(ref PooledBinaryReader.INSTANCES_LIVE);
		if (PooledBinaryReader.INSTANCES_LIVE > PooledBinaryReader.INSTANCES_MAX)
		{
			Interlocked.Exchange(ref PooledBinaryReader.INSTANCES_MAX, PooledBinaryReader.INSTANCES_LIVE);
		}
	}

	// Token: 0x0600A5C5 RID: 42437 RVA: 0x003DEE60 File Offset: 0x003DD060
	[PublicizedFrom(EAccessModifier.Protected)]
	public ~PooledBinaryReader()
	{
		Interlocked.Decrement(ref PooledBinaryReader.INSTANCES_LIVE);
	}

	// Token: 0x0600A5C6 RID: 42438 RVA: 0x003DEE94 File Offset: 0x003DD094
	public void SetBaseStream(Stream _stream)
	{
		if (_stream != null && !_stream.CanRead)
		{
			throw new ArgumentException("The stream doesn't support reading.");
		}
		this.baseStream = _stream;
		this.decoder = null;
	}

	// Token: 0x0600A5C7 RID: 42439 RVA: 0x003DEEBC File Offset: 0x003DD0BC
	public override int PeekChar()
	{
		if (this.baseStream == null)
		{
			throw new IOException("Stream is invalid");
		}
		if (!this.baseStream.CanSeek)
		{
			return -1;
		}
		int num;
		bool flag = this.ReadCharBytes(this.charBuffer, 0, 1, out num) != 0;
		this.baseStream.Position -= (long)num;
		if (!flag)
		{
			return -1;
		}
		return (int)this.charBuffer[0];
	}

	// Token: 0x0600A5C8 RID: 42440 RVA: 0x003DEF1B File Offset: 0x003DD11B
	public override int Read()
	{
		if (this.Read(this.charBuffer, 0, 1) == 0)
		{
			return -1;
		}
		return (int)this.charBuffer[0];
	}

	// Token: 0x0600A5C9 RID: 42441 RVA: 0x003DEF37 File Offset: 0x003DD137
	public override bool ReadBoolean()
	{
		return this.ReadByte() > 0;
	}

	// Token: 0x0600A5CA RID: 42442 RVA: 0x003DEF42 File Offset: 0x003DD142
	public override byte ReadByte()
	{
		if (this.baseStream == null)
		{
			throw new IOException("Stream is invalid");
		}
		int num = this.baseStream.ReadByte();
		if (num == -1)
		{
			throw new EndOfStreamException();
		}
		return (byte)num;
	}

	// Token: 0x0600A5CB RID: 42443 RVA: 0x003DEF6D File Offset: 0x003DD16D
	public override sbyte ReadSByte()
	{
		return (sbyte)this.ReadByte();
	}

	// Token: 0x0600A5CC RID: 42444 RVA: 0x003DEF76 File Offset: 0x003DD176
	public override char ReadChar()
	{
		int num = this.Read();
		if (num == -1)
		{
			throw new EndOfStreamException();
		}
		return (char)num;
	}

	// Token: 0x0600A5CD RID: 42445 RVA: 0x003DEF89 File Offset: 0x003DD189
	public override short ReadInt16()
	{
		this.FillBuffer(2);
		return (short)((int)this.buffer[0] | ((int)this.buffer[1] << 8));
	}

	// Token: 0x0600A5CE RID: 42446 RVA: 0x003DEFA6 File Offset: 0x003DD1A6
	public override ushort ReadUInt16()
	{
		this.FillBuffer(2);
		return (ushort)((int)this.buffer[0] | ((int)this.buffer[1] << 8));
	}

	// Token: 0x0600A5CF RID: 42447 RVA: 0x003DEFC3 File Offset: 0x003DD1C3
	public override int ReadInt32()
	{
		this.FillBuffer(4);
		return (int)this.buffer[0] | ((int)this.buffer[1] << 8) | ((int)this.buffer[2] << 16) | ((int)this.buffer[3] << 24);
	}

	// Token: 0x0600A5D0 RID: 42448 RVA: 0x003DEFC3 File Offset: 0x003DD1C3
	public override uint ReadUInt32()
	{
		this.FillBuffer(4);
		return (uint)((int)this.buffer[0] | ((int)this.buffer[1] << 8) | ((int)this.buffer[2] << 16) | ((int)this.buffer[3] << 24));
	}

	// Token: 0x0600A5D1 RID: 42449 RVA: 0x003DEFF8 File Offset: 0x003DD1F8
	public override long ReadInt64()
	{
		this.FillBuffer(8);
		uint num = (uint)((int)this.buffer[0] | ((int)this.buffer[1] << 8) | ((int)this.buffer[2] << 16) | ((int)this.buffer[3] << 24));
		return (long)(((ulong)((int)this.buffer[4] | ((int)this.buffer[5] << 8) | ((int)this.buffer[6] << 16) | ((int)this.buffer[7] << 24)) << 32) | (ulong)num);
	}

	// Token: 0x0600A5D2 RID: 42450 RVA: 0x003DF06C File Offset: 0x003DD26C
	public override ulong ReadUInt64()
	{
		this.FillBuffer(8);
		uint num = (uint)((int)this.buffer[0] | ((int)this.buffer[1] << 8) | ((int)this.buffer[2] << 16) | ((int)this.buffer[3] << 24));
		return ((ulong)((int)this.buffer[4] | ((int)this.buffer[5] << 8) | ((int)this.buffer[6] << 16) | ((int)this.buffer[7] << 24)) << 32) | (ulong)num;
	}

	// Token: 0x0600A5D3 RID: 42451 RVA: 0x003DF0DE File Offset: 0x003DD2DE
	public override float ReadSingle()
	{
		this.FillBuffer(4);
		return BitConverterLE.ToSingle(this.buffer, 0);
	}

	// Token: 0x0600A5D4 RID: 42452 RVA: 0x003DF0F3 File Offset: 0x003DD2F3
	public override double ReadDouble()
	{
		this.FillBuffer(8);
		return BitConverterLE.ToDouble(this.buffer, 0);
	}

	// Token: 0x0600A5D5 RID: 42453 RVA: 0x003DF108 File Offset: 0x003DD308
	public unsafe override decimal ReadDecimal()
	{
		this.FillBuffer(16);
		decimal num;
		byte* ptr = (byte*)(&num);
		if (BitConverter.IsLittleEndian)
		{
			for (int i = 0; i < 16; i++)
			{
				if (i < 4)
				{
					ptr[i + 8] = this.buffer[i];
				}
				else if (i < 8)
				{
					ptr[i + 8] = this.buffer[i];
				}
				else if (i < 12)
				{
					ptr[i - 4] = this.buffer[i];
				}
				else if (i < 16)
				{
					ptr[i - 12] = this.buffer[i];
				}
			}
		}
		else
		{
			for (int j = 0; j < 16; j++)
			{
				if (j < 4)
				{
					ptr[11 - j] = this.buffer[j];
				}
				else if (j < 8)
				{
					ptr[19 - j] = this.buffer[j];
				}
				else if (j < 12)
				{
					ptr[15 - j] = this.buffer[j];
				}
				else if (j < 16)
				{
					ptr[15 - j] = this.buffer[j];
				}
			}
		}
		return num;
	}

	// Token: 0x0600A5D6 RID: 42454 RVA: 0x003DF1EC File Offset: 0x003DD3EC
	public override string ReadString()
	{
		int num = this.Read7BitEncodedInt();
		if (num < 0)
		{
			throw new IOException("Invalid binary file (string len < 0)");
		}
		if (num == 0)
		{
			return string.Empty;
		}
		this.stringBuilder.Length = 0;
		this.stringBuilder.EnsureCapacity(num);
		do
		{
			int num2 = ((num <= 128) ? num : 128);
			this.FillBuffer(num2);
			if (this.decoder == null)
			{
				this.decoder = this.encoding.GetDecoder();
			}
			int chars = this.decoder.GetChars(this.buffer, 0, num2, this.charBuffer, 0);
			this.stringBuilder.Append(this.charBuffer, 0, chars);
			num -= num2;
		}
		while (num > 0);
		return this.stringBuilder.ToString();
	}

	// Token: 0x0600A5D7 RID: 42455 RVA: 0x003DF2A4 File Offset: 0x003DD4A4
	public override int Read(char[] _buffer, int _index, int _count)
	{
		if (this.baseStream == null)
		{
			throw new IOException("Stream is invalid");
		}
		if (_buffer == null)
		{
			throw new ArgumentNullException("_buffer", "_buffer is null");
		}
		if (_index < 0)
		{
			throw new ArgumentOutOfRangeException("_index", "_index is less than 0");
		}
		if (_count < 0)
		{
			throw new ArgumentOutOfRangeException("_count", "_count is less than 0");
		}
		if (_buffer.Length - _index < _count)
		{
			throw new ArgumentException("buffer is too small");
		}
		int num;
		return this.ReadCharBytes(_buffer, _index, _count, out num);
	}

	// Token: 0x0600A5D8 RID: 42456 RVA: 0x003DF320 File Offset: 0x003DD520
	[Obsolete("char[] ReadChars (int) allocates memory. Try using int Read (char[], int, int) instead.")]
	public override char[] ReadChars(int _count)
	{
		if (_count < 0)
		{
			throw new ArgumentOutOfRangeException("_count", "_count is less than 0");
		}
		if (_count == 0)
		{
			return new char[0];
		}
		char[] array = new char[_count];
		int num = this.Read(array, 0, _count);
		if (num == 0)
		{
			throw new EndOfStreamException();
		}
		if (num != array.Length)
		{
			char[] array2 = new char[num];
			Array.Copy(array, 0, array2, 0, num);
			return array2;
		}
		return array;
	}

	// Token: 0x0600A5D9 RID: 42457 RVA: 0x003DF380 File Offset: 0x003DD580
	public override int Read(Span<char> _buffer)
	{
		if (this.baseStream == null)
		{
			throw new IOException("Stream is invalid");
		}
		int num;
		return this.ReadCharBytes(_buffer, out num);
	}

	// Token: 0x0600A5DA RID: 42458 RVA: 0x003DF3A9 File Offset: 0x003DD5A9
	public override int Read(Span<byte> _buffer)
	{
		if (this.baseStream == null)
		{
			throw new IOException("Stream is invalid");
		}
		return this.baseStream.Read(_buffer);
	}

	// Token: 0x0600A5DB RID: 42459 RVA: 0x003DF3CC File Offset: 0x003DD5CC
	public override int Read(byte[] _buffer, int _index, int _count)
	{
		if (this.baseStream == null)
		{
			throw new IOException("Stream is invalid");
		}
		if (_buffer == null)
		{
			throw new ArgumentNullException("_buffer", "_buffer is null");
		}
		if (_index < 0)
		{
			throw new ArgumentOutOfRangeException("_index", "_index is less than 0");
		}
		if (_count < 0)
		{
			throw new ArgumentOutOfRangeException("_count", "_count is less than 0");
		}
		if (_buffer.Length - _index < _count)
		{
			throw new ArgumentException("buffer is too small");
		}
		return this.baseStream.Read(_buffer, _index, _count);
	}

	// Token: 0x0600A5DC RID: 42460 RVA: 0x003DF448 File Offset: 0x003DD648
	public void ReadExact(Span<byte> _buffer)
	{
		if (this.baseStream == null)
		{
			throw new IOException("Stream is invalid");
		}
		int num;
		for (int i = 0; i < _buffer.Length; i += num)
		{
			num = this.baseStream.Read(_buffer.Slice(i));
			if (num <= 0)
			{
				throw new EndOfStreamException();
			}
		}
	}

	// Token: 0x0600A5DD RID: 42461 RVA: 0x003DF498 File Offset: 0x003DD698
	[Obsolete("byte[] ReadBytes (int) allocates memory. Try using int Read (byte[], int, int) instead.")]
	public override byte[] ReadBytes(int _count)
	{
		if (this.baseStream == null)
		{
			throw new IOException("Stream is invalid");
		}
		if (_count < 0)
		{
			throw new ArgumentOutOfRangeException("_count", "_count is less than 0");
		}
		byte[] array = new byte[_count];
		int i;
		int num;
		for (i = 0; i < _count; i += num)
		{
			num = this.baseStream.Read(array, i, _count - i);
			if (num == 0)
			{
				break;
			}
		}
		if (i != _count)
		{
			byte[] array2 = new byte[i];
			Buffer.BlockCopy(array, 0, array2, 0, i);
			return array2;
		}
		return array;
	}

	// Token: 0x0600A5DE RID: 42462 RVA: 0x003DF50C File Offset: 0x003DD70C
	public int Read7BitEncodedSignedInt()
	{
		int num = 0;
		int i = 0;
		byte b = this.ReadByte();
		num |= (int)(b & 63);
		i += 6;
		bool flag = (b & 64) > 0;
		if ((b & 128) != 0)
		{
			while (i < 32)
			{
				b = this.ReadByte();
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

	// Token: 0x0600A5DF RID: 42463 RVA: 0x003DF580 File Offset: 0x003DD780
	public new int Read7BitEncodedInt()
	{
		int num = 0;
		int i = 0;
		while (i < 35)
		{
			byte b = this.ReadByte();
			num |= (int)(b & 127) << i;
			i += 7;
			if ((b & 128) == 0)
			{
				return num;
			}
		}
		throw new FormatException("Illegal encoding for 7 bit encoded int");
	}

	// Token: 0x0600A5E0 RID: 42464 RVA: 0x003DF5C4 File Offset: 0x003DD7C4
	[MustUseReturnValue]
	public PooledBinaryReader.StreamReadSizeMarker ReadSizeMarker(PooledBinaryWriter.EMarkerSize _markerSize)
	{
		long position = this.baseStream.Position;
		uint num;
		switch (_markerSize)
		{
		case PooledBinaryWriter.EMarkerSize.UInt8:
			num = (uint)this.ReadByte();
			goto IL_004C;
		case PooledBinaryWriter.EMarkerSize.UInt16:
			num = (uint)this.ReadUInt16();
			goto IL_004C;
		case PooledBinaryWriter.EMarkerSize.UInt32:
			num = this.ReadUInt32();
			goto IL_004C;
		}
		throw new ArgumentOutOfRangeException("_markerSize");
		IL_004C:
		uint num2 = num;
		return new PooledBinaryReader.StreamReadSizeMarker(position, num2);
	}

	// Token: 0x0600A5E1 RID: 42465 RVA: 0x003DF628 File Offset: 0x003DD828
	public bool ValidateSizeMarker(ref PooledBinaryReader.StreamReadSizeMarker _sizeMarker, out uint _bytesReceived, bool _fixPosition = true)
	{
		long num = this.baseStream.Position - _sizeMarker.Position;
		_bytesReceived = (uint)num;
		if (num == (long)((ulong)_sizeMarker.ExpectedSize))
		{
			return true;
		}
		if (_fixPosition)
		{
			this.baseStream.Position = _sizeMarker.Position + (long)((ulong)_sizeMarker.ExpectedSize);
		}
		return false;
	}

	// Token: 0x0600A5E2 RID: 42466 RVA: 0x003DF675 File Offset: 0x003DD875
	[PublicizedFrom(EAccessModifier.Private)]
	public int ReadCharBytes(char[] _targetBuffer, int _targetIndex, int _count, out int _bytesRead)
	{
		return this.ReadCharBytes(_targetBuffer.AsSpan<char>(_targetIndex, _count), out _bytesRead);
	}

	// Token: 0x0600A5E3 RID: 42467 RVA: 0x003DF688 File Offset: 0x003DD888
	[PublicizedFrom(EAccessModifier.Private)]
	public int ReadCharBytes(Span<char> _targetBuffer, out int _bytesRead)
	{
		int i = 0;
		_bytesRead = 0;
		while (i < _targetBuffer.Length)
		{
			int num = 0;
			int chars;
			do
			{
				int num2 = this.baseStream.ReadByte();
				if (num2 == -1)
				{
					return i;
				}
				this.buffer[num++] = (byte)num2;
				_bytesRead++;
				chars = this.encoding.GetChars(this.buffer.AsSpan<byte>(0, num), _targetBuffer.Slice(i));
			}
			while (chars <= 0);
			i++;
		}
		return i;
	}

	// Token: 0x0600A5E4 RID: 42468 RVA: 0x003DF700 File Offset: 0x003DD900
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void FillBuffer(int _numBytes)
	{
		if (this.baseStream == null)
		{
			throw new IOException("Stream is invalid");
		}
		int num;
		for (int i = 0; i < _numBytes; i += num)
		{
			num = this.baseStream.Read(this.buffer, i, _numBytes - i);
			if (num == 0)
			{
				throw new EndOfStreamException();
			}
		}
	}

	// Token: 0x0600A5E5 RID: 42469 RVA: 0x003DF74B File Offset: 0x003DD94B
	public void Flush()
	{
		if (this.baseStream != null)
		{
			this.baseStream.Flush();
		}
	}

	// Token: 0x0600A5E6 RID: 42470 RVA: 0x000027FC File Offset: 0x000009FC
	public override void Close()
	{
	}

	// Token: 0x0600A5E7 RID: 42471 RVA: 0x003DF760 File Offset: 0x003DD960
	public void Reset()
	{
		this.stringBuilder.Length = 0;
		this.baseStream = null;
	}

	// Token: 0x0600A5E8 RID: 42472 RVA: 0x003DF775 File Offset: 0x003DD975
	public void Cleanup()
	{
		this.Reset();
	}

	// Token: 0x0600A5E9 RID: 42473 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void Dispose(bool _disposing)
	{
	}

	// Token: 0x0600A5EA RID: 42474 RVA: 0x003DF77D File Offset: 0x003DD97D
	[PublicizedFrom(EAccessModifier.Private)]
	public void System.IDisposable.Dispose()
	{
		MemoryPools.poolBinaryReader.FreeSync(this);
	}

	// Token: 0x0600A5EB RID: 42475 RVA: 0x003DF78A File Offset: 0x003DD98A
	public bool ReadWrite(bool _value)
	{
		return this.ReadBoolean();
	}

	// Token: 0x0600A5EC RID: 42476 RVA: 0x003DF792 File Offset: 0x003DD992
	public byte ReadWrite(byte _value)
	{
		return this.ReadByte();
	}

	// Token: 0x0600A5ED RID: 42477 RVA: 0x003DF79A File Offset: 0x003DD99A
	public sbyte ReadWrite(sbyte _value)
	{
		return this.ReadSByte();
	}

	// Token: 0x0600A5EE RID: 42478 RVA: 0x003DF7A2 File Offset: 0x003DD9A2
	public char ReadWrite(char _value)
	{
		return this.ReadChar();
	}

	// Token: 0x0600A5EF RID: 42479 RVA: 0x003DF7AA File Offset: 0x003DD9AA
	public short ReadWrite(short _value)
	{
		return this.ReadInt16();
	}

	// Token: 0x0600A5F0 RID: 42480 RVA: 0x003DF7B2 File Offset: 0x003DD9B2
	public ushort ReadWrite(ushort _value)
	{
		return this.ReadUInt16();
	}

	// Token: 0x0600A5F1 RID: 42481 RVA: 0x003DF7BA File Offset: 0x003DD9BA
	public int ReadWrite(int _value)
	{
		return this.ReadInt32();
	}

	// Token: 0x0600A5F2 RID: 42482 RVA: 0x003DF7C2 File Offset: 0x003DD9C2
	public uint ReadWrite(uint _value)
	{
		return this.ReadUInt32();
	}

	// Token: 0x0600A5F3 RID: 42483 RVA: 0x003DF7CA File Offset: 0x003DD9CA
	public long ReadWrite(long _value)
	{
		return this.ReadInt64();
	}

	// Token: 0x0600A5F4 RID: 42484 RVA: 0x003DF7D2 File Offset: 0x003DD9D2
	public ulong ReadWrite(ulong _value)
	{
		return this.ReadUInt64();
	}

	// Token: 0x0600A5F5 RID: 42485 RVA: 0x003DF7DA File Offset: 0x003DD9DA
	public float ReadWrite(float _value)
	{
		return this.ReadSingle();
	}

	// Token: 0x0600A5F6 RID: 42486 RVA: 0x003DF7E2 File Offset: 0x003DD9E2
	public double ReadWrite(double _value)
	{
		return this.ReadDouble();
	}

	// Token: 0x0600A5F7 RID: 42487 RVA: 0x003DF7EA File Offset: 0x003DD9EA
	public decimal ReadWrite(decimal _value)
	{
		return this.ReadDecimal();
	}

	// Token: 0x0600A5F8 RID: 42488 RVA: 0x003DF7F2 File Offset: 0x003DD9F2
	public string ReadWrite(string _value)
	{
		return this.ReadString();
	}

	// Token: 0x0600A5F9 RID: 42489 RVA: 0x003DF7FA File Offset: 0x003DD9FA
	public void ReadWrite(byte[] _buffer, int _index, int _count)
	{
		this.Read(_buffer, _index, _count);
	}

	// Token: 0x0600A5FA RID: 42490 RVA: 0x003DF808 File Offset: 0x003DDA08
	public Vector3 ReadWrite(Vector3 _value)
	{
		Vector3 vector = _value;
		vector.x = this.ReadSingle();
		vector.y = this.ReadSingle();
		vector.z = this.ReadSingle();
		return vector;
	}

	// Token: 0x04007BCD RID: 31693
	public static int INSTANCES_LIVE;

	// Token: 0x04007BCE RID: 31694
	public static int INSTANCES_MAX;

	// Token: 0x04007BCF RID: 31695
	public static int INSTANCES_CREATED;

	// Token: 0x04007BD0 RID: 31696
	[PublicizedFrom(EAccessModifier.Private)]
	public const int BYTE_BUFFER_SIZE = 128;

	// Token: 0x04007BD1 RID: 31697
	[PublicizedFrom(EAccessModifier.Private)]
	public const int CHAR_BUFFER_SIZE = 128;

	// Token: 0x04007BD2 RID: 31698
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly byte[] buffer = new byte[128];

	// Token: 0x04007BD3 RID: 31699
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly char[] charBuffer = new char[128];

	// Token: 0x04007BD4 RID: 31700
	[PublicizedFrom(EAccessModifier.Private)]
	public Decoder decoder;

	// Token: 0x04007BD5 RID: 31701
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly StringBuilder stringBuilder = new StringBuilder(128);

	// Token: 0x04007BD6 RID: 31702
	[PublicizedFrom(EAccessModifier.Private)]
	public Stream baseStream;

	// Token: 0x04007BD7 RID: 31703
	[PublicizedFrom(EAccessModifier.Private)]
	public Encoding encoding;

	// Token: 0x020014B5 RID: 5301
	public readonly struct StreamReadSizeMarker
	{
		// Token: 0x0600A5FB RID: 42491 RVA: 0x003DF83F File Offset: 0x003DDA3F
		public StreamReadSizeMarker(long _position, uint _expectedSize)
		{
			this.Position = _position;
			this.ExpectedSize = _expectedSize;
		}

		// Token: 0x04007BD8 RID: 31704
		public readonly long Position;

		// Token: 0x04007BD9 RID: 31705
		public readonly uint ExpectedSize;
	}
}
