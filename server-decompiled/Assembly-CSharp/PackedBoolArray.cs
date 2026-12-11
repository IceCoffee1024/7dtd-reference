using System;
using System.IO;

// Token: 0x020014A3 RID: 5283
public class PackedBoolArray
{
	// Token: 0x170013A6 RID: 5030
	// (get) Token: 0x0600A544 RID: 42308 RVA: 0x003DC16C File Offset: 0x003DA36C
	// (set) Token: 0x0600A545 RID: 42309 RVA: 0x003DC174 File Offset: 0x003DA374
	public int Length
	{
		get
		{
			return this.length;
		}
		set
		{
			if (value == this.length)
			{
				return;
			}
			if (value == 0)
			{
				this.data = null;
				this.length = value;
				return;
			}
			if (this.data == null)
			{
				this.data = new byte[PackedBoolArray.calcArraySize(value)];
				this.length = value;
				return;
			}
			int num = PackedBoolArray.calcArraySize(this.length);
			int num2 = PackedBoolArray.calcArraySize(value);
			if (num2 > num)
			{
				byte[] array = new byte[num2];
				Array.Copy(this.data, array, num);
				this.data = array;
				this.length = value;
				return;
			}
			if (num2 < num)
			{
				byte[] array2 = new byte[num2];
				Array.Copy(this.data, array2, num2);
				this.data = array2;
			}
			this.length = num2 * 8;
			for (int i = value; i < num2 * 8; i++)
			{
				this[i] = false;
			}
			this.length = value;
		}
	}

	// Token: 0x170013A7 RID: 5031
	// (get) Token: 0x0600A546 RID: 42310 RVA: 0x003DC242 File Offset: 0x003DA442
	public int ByteSize
	{
		get
		{
			return PackedBoolArray.calcArraySize(this.Length);
		}
	}

	// Token: 0x170013A8 RID: 5032
	public bool this[int _i]
	{
		get
		{
			this.validateIndex(_i);
			return ((int)this.data[_i / 8] & (1 << _i % 8)) != 0;
		}
		set
		{
			this.validateIndex(_i);
			if (value)
			{
				byte[] array = this.data;
				int num = _i / 8;
				array[num] |= (byte)(1 << _i % 8);
				return;
			}
			byte[] array2 = this.data;
			int num2 = _i / 8;
			array2[num2] &= (byte)(~(byte)(1 << _i % 8));
		}
	}

	// Token: 0x0600A549 RID: 42313 RVA: 0x003DC2C1 File Offset: 0x003DA4C1
	public PackedBoolArray(int _length = 0)
	{
		this.Length = _length;
	}

	// Token: 0x0600A54A RID: 42314 RVA: 0x003DC2D0 File Offset: 0x003DA4D0
	[PublicizedFrom(EAccessModifier.Private)]
	public void validateIndex(int _i)
	{
		if (_i < 0)
		{
			throw new IndexOutOfRangeException(string.Format("Index ({0}) needs to be non-negative", _i));
		}
		if (_i >= this.length)
		{
			throw new IndexOutOfRangeException(string.Format("Index ({0}) needs to be lower than length ({1})", _i, this.Length));
		}
	}

	// Token: 0x0600A54B RID: 42315 RVA: 0x003DC324 File Offset: 0x003DA524
	public PackedBoolArray Clone()
	{
		PackedBoolArray packedBoolArray = new PackedBoolArray(this.Length);
		for (int i = 0; i < PackedBoolArray.calcArraySize(this.Length); i++)
		{
			packedBoolArray.data[i] = this.data[i];
		}
		return packedBoolArray;
	}

	// Token: 0x0600A54C RID: 42316 RVA: 0x003DC364 File Offset: 0x003DA564
	public void CopyFrom(PackedBoolArray _other)
	{
		this.Length = _other.Length;
		if (this.Length > 0)
		{
			Array.Copy(_other.data, this.data, this.ByteSize);
		}
	}

	// Token: 0x0600A54D RID: 42317 RVA: 0x003DC392 File Offset: 0x003DA592
	public void Write(Stream _targetStream)
	{
		StreamUtils.Write7BitEncodedInt(_targetStream, this.Length);
		if (this.Length > 0)
		{
			_targetStream.Write(this.data, 0, this.ByteSize);
		}
	}

	// Token: 0x0600A54E RID: 42318 RVA: 0x003DC3BC File Offset: 0x003DA5BC
	public void Write(BinaryWriter _targetWriter)
	{
		StreamUtils.Write7BitEncodedInt(_targetWriter.BaseStream, this.Length);
		if (this.Length > 0)
		{
			_targetWriter.Write(this.data);
		}
	}

	// Token: 0x0600A54F RID: 42319 RVA: 0x003DC3E4 File Offset: 0x003DA5E4
	public void Write(PooledBinaryWriter _targetWriter)
	{
		_targetWriter.Write7BitEncodedInt(this.Length);
		if (this.Length > 0)
		{
			_targetWriter.Write(this.data);
		}
	}

	// Token: 0x0600A550 RID: 42320 RVA: 0x003DC407 File Offset: 0x003DA607
	public void Read(Stream _sourceStream)
	{
		this.Length = StreamUtils.Read7BitEncodedInt(_sourceStream);
		if (this.Length > 0)
		{
			_sourceStream.Read(this.data, 0, this.ByteSize);
		}
	}

	// Token: 0x0600A551 RID: 42321 RVA: 0x003DC432 File Offset: 0x003DA632
	public void Read(BinaryReader _sourceReader)
	{
		this.Length = StreamUtils.Read7BitEncodedInt(_sourceReader.BaseStream);
		if (this.Length > 0)
		{
			_sourceReader.Read(this.data, 0, this.ByteSize);
		}
	}

	// Token: 0x0600A552 RID: 42322 RVA: 0x003DC462 File Offset: 0x003DA662
	public void Read(PooledBinaryReader _sourceReader)
	{
		this.Length = _sourceReader.Read7BitEncodedInt();
		if (this.Length > 0)
		{
			_sourceReader.Read(this.data, 0, this.ByteSize);
		}
	}

	// Token: 0x0600A553 RID: 42323 RVA: 0x003DC48D File Offset: 0x003DA68D
	[PublicizedFrom(EAccessModifier.Private)]
	public static int calcArraySize(int _length)
	{
		return (_length + 7) / 8;
	}

	// Token: 0x0600A554 RID: 42324 RVA: 0x003DC494 File Offset: 0x003DA694
	public void Clear()
	{
		for (int i = 0; i < this.ByteSize; i++)
		{
			this.data[i] = 0;
		}
	}

	// Token: 0x04007B92 RID: 31634
	[PublicizedFrom(EAccessModifier.Private)]
	public int length;

	// Token: 0x04007B93 RID: 31635
	[PublicizedFrom(EAccessModifier.Private)]
	public byte[] data;
}
