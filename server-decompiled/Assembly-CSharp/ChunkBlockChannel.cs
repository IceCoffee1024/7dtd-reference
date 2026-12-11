using System;
using System.IO;
using System.Runtime.CompilerServices;

// Token: 0x02000B2A RID: 2858
public class ChunkBlockChannel
{
	// Token: 0x06005579 RID: 21881 RVA: 0x0020DB98 File Offset: 0x0020BD98
	public ChunkBlockChannel(long _defaultValue, int _bytesPerVal = 1)
	{
		this.defaultValue = _defaultValue;
		this.bytesPerVal = _bytesPerVal;
		this.sameValue = new byte[64 * this.bytesPerVal];
		this.fillSameValue(-1L);
		this.layers = new CBCLayer[64 * this.bytesPerVal];
	}

	// Token: 0x0600557A RID: 21882 RVA: 0x0020DBE9 File Offset: 0x0020BDE9
	[PublicizedFrom(EAccessModifier.Private)]
	public CBCLayer allocLayer()
	{
		return MemoryPools.poolCBC.AllocSync(true);
	}

	// Token: 0x0600557B RID: 21883 RVA: 0x0020DBF6 File Offset: 0x0020BDF6
	[PublicizedFrom(EAccessModifier.Private)]
	public void freeLayer(int _idx)
	{
		if (this.layers[_idx] == null)
		{
			return;
		}
		MemoryPools.poolCBC.FreeSync(this.layers[_idx]);
		this.layers[_idx] = null;
	}

	// Token: 0x0600557C RID: 21884 RVA: 0x0020DC1E File Offset: 0x0020BE1E
	[PublicizedFrom(EAccessModifier.Private)]
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int calcOffset(int _x, int _y, int _z)
	{
		return _x + _z * 16 + (_y & 3) * 256;
	}

	// Token: 0x0600557D RID: 21885 RVA: 0x0020DC30 File Offset: 0x0020BE30
	[PublicizedFrom(EAccessModifier.Private)]
	public void fillSameValue(long _value = -1L)
	{
		long num = ((_value == -1L) ? this.defaultValue : _value);
		for (int i = 0; i < this.bytesPerVal; i++)
		{
			byte b = (byte)(num >> i * 8);
			for (int j = 63; j >= 0; j--)
			{
				this.sameValue[j * this.bytesPerVal + i] = b;
			}
		}
	}

	// Token: 0x0600557E RID: 21886 RVA: 0x0020DC88 File Offset: 0x0020BE88
	[PublicizedFrom(EAccessModifier.Private)]
	public long getSameValue(int _idx)
	{
		long num = 0L;
		for (int i = 0; i < this.bytesPerVal; i++)
		{
			num |= (long)((long)((ulong)this.sameValue[_idx + i]) << i * 8);
		}
		return num;
	}

	// Token: 0x0600557F RID: 21887 RVA: 0x0020DCC0 File Offset: 0x0020BEC0
	[PublicizedFrom(EAccessModifier.Private)]
	public void setSameValue(int _idx, long _value)
	{
		for (int i = 0; i < this.bytesPerVal; i++)
		{
			this.sameValue[_idx + i] = (byte)_value;
			_value >>= 8;
		}
	}

	// Token: 0x06005580 RID: 21888 RVA: 0x0020DCF0 File Offset: 0x0020BEF0
	[PublicizedFrom(EAccessModifier.Private)]
	public long getData(int _idx, int _offs)
	{
		long num = 0L;
		for (int i = 0; i < this.bytesPerVal; i++)
		{
			CBCLayer cbclayer = this.layers[_idx + i];
			if (cbclayer == null)
			{
				break;
			}
			num |= (long)((long)((ulong)cbclayer.data[_offs]) << i * 8);
		}
		return num;
	}

	// Token: 0x06005581 RID: 21889 RVA: 0x0020DD34 File Offset: 0x0020BF34
	[PublicizedFrom(EAccessModifier.Private)]
	public long getSetData(int _idx, int _offs, long _value)
	{
		long num = 0L;
		for (int i = 0; i < this.bytesPerVal; i++)
		{
			CBCLayer cbclayer = this.layers[_idx + i];
			if (cbclayer == null)
			{
				break;
			}
			num |= (long)((long)((ulong)cbclayer.data[_offs]) << i * 8);
			cbclayer.data[_offs] = (byte)_value;
			_value >>= 8;
		}
		return num;
	}

	// Token: 0x06005582 RID: 21890 RVA: 0x0020DD88 File Offset: 0x0020BF88
	public long GetSet(int _x, int _y, int _z, long _value)
	{
		int num = (_y >> 2) * this.bytesPerVal;
		if (this.layers[num] == null)
		{
			long num2 = this.getSameValue(num);
			if (num2 == _value)
			{
				return _value;
			}
			for (int i = 0; i < this.bytesPerVal; i++)
			{
				CBCLayer cbclayer = this.allocLayer();
				this.layers[num + i] = cbclayer;
				byte b = (byte)(num2 >> i * 8);
				for (int j = 1023; j >= 0; j--)
				{
					cbclayer.data[j] = b;
				}
			}
		}
		int num3 = ChunkBlockChannel.calcOffset(_x, _y, _z);
		return this.getSetData(num, num3, _value);
	}

	// Token: 0x06005583 RID: 21891 RVA: 0x0020DE24 File Offset: 0x0020C024
	public void Set(int _x, int _y, int _z, long _value)
	{
		int num = (_y >> 2) * this.bytesPerVal;
		if (this.layers[num] == null)
		{
			long num2 = this.getSameValue(num);
			if (num2 == _value)
			{
				return;
			}
			for (int i = 0; i < this.bytesPerVal; i++)
			{
				CBCLayer cbclayer = this.allocLayer();
				this.layers[num + i] = cbclayer;
				byte b = (byte)(num2 >> i * 8);
				for (int j = 1023; j >= 0; j--)
				{
					cbclayer.data[j] = b;
				}
			}
		}
		int num3 = ChunkBlockChannel.calcOffset(_x, _y, _z);
		for (int k = 0; k < this.bytesPerVal; k++)
		{
			CBCLayer cbclayer = this.layers[num + k];
			if (cbclayer == null)
			{
				break;
			}
			cbclayer.data[num3] = (byte)_value;
			_value >>= 8;
		}
	}

	// Token: 0x06005584 RID: 21892 RVA: 0x0020DEE8 File Offset: 0x0020C0E8
	public long Get(int _x, int _y, int _z)
	{
		int num = (_y >> 2) * this.bytesPerVal;
		if (num < 0)
		{
			return 0L;
		}
		CBCLayer cbclayer = this.layers[num];
		if (cbclayer == null)
		{
			return this.getSameValue(num);
		}
		int num2 = ChunkBlockChannel.calcOffset(_x, _y, _z);
		if (this.bytesPerVal == 1)
		{
			return (long)((ulong)cbclayer.data[num2]);
		}
		return this.getData(num, num2);
	}

	// Token: 0x06005585 RID: 21893 RVA: 0x0020DF40 File Offset: 0x0020C140
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public byte GetByte(int _x, int _y, int _z)
	{
		int num = _y >> 2;
		if (num >= 64)
		{
			return 0;
		}
		CBCLayer cbclayer = this.layers[num];
		if (cbclayer == null)
		{
			return this.sameValue[num];
		}
		int num2 = ChunkBlockChannel.calcOffset(_x, _y, _z);
		return cbclayer.data[num2];
	}

	// Token: 0x06005586 RID: 21894 RVA: 0x0020DF80 File Offset: 0x0020C180
	public void Read(BinaryReader _br, uint _version, bool _bNetworkRead)
	{
		if (_version > 34U)
		{
			for (int i = 0; i < 64; i++)
			{
				int num = i * this.bytesPerVal;
				bool flag = _br.ReadByte() == 1;
				for (int j = 0; j < this.bytesPerVal; j++)
				{
					int num2 = num + j;
					if (!flag)
					{
						if (this.layers[num2] == null)
						{
							this.layers[num2] = this.allocLayer();
						}
						_br.Read(this.layers[num2].data, 0, 1024);
					}
					else
					{
						this.sameValue[num2] = _br.ReadByte();
						this.freeLayer(num2);
					}
				}
				this.onLayerRead(num);
			}
			return;
		}
		for (int k = 0; k < 64; k++)
		{
			int num3 = k * this.bytesPerVal;
			bool flag2 = _br.ReadBoolean();
			for (int l = 0; l < this.bytesPerVal; l++)
			{
				if (!flag2)
				{
					if (this.layers[num3 + l] == null)
					{
						this.layers[num3 + l] = this.allocLayer();
					}
					_br.Read(this.layers[num3 + l].data, 0, 1024);
				}
				else
				{
					this.sameValue[num3 + l] = _br.ReadByte();
					this.freeLayer(num3 + l);
				}
			}
			this.onLayerRead(num3);
		}
	}

	// Token: 0x06005587 RID: 21895 RVA: 0x0020E0D4 File Offset: 0x0020C2D4
	public void Write(BinaryWriter _bw, bool _bNetworkWrite, byte[] temp)
	{
		int num = 0;
		for (int i = 0; i < 64; i++)
		{
			int num2 = i * this.bytesPerVal;
			bool flag = this.layers[num2] == null;
			temp[num++] = (flag ? 1 : 0);
			if (num == temp.Length)
			{
				_bw.Write(temp, 0, num);
				num = 0;
			}
			for (int j = 0; j < this.bytesPerVal; j++)
			{
				if (!flag)
				{
					if (num > 0)
					{
						_bw.Write(temp, 0, num);
						num = 0;
					}
					_bw.Write(this.layers[num2 + j].data, 0, 1024);
				}
				else
				{
					temp[num++] = this.sameValue[num2 + j];
					if (num == temp.Length)
					{
						_bw.Write(temp, 0, num);
						num = 0;
					}
				}
			}
		}
		if (num > 0)
		{
			_bw.Write(temp, 0, num);
		}
	}

	// Token: 0x06005588 RID: 21896 RVA: 0x0020E1A2 File Offset: 0x0020C3A2
	[PublicizedFrom(EAccessModifier.Private)]
	public void onLayerRead(int _idx)
	{
		if (this.layers[_idx] == null)
		{
			return;
		}
		this.checkSameValue(_idx);
	}

	// Token: 0x06005589 RID: 21897 RVA: 0x0020E1B8 File Offset: 0x0020C3B8
	public void CheckSameValue()
	{
		for (int i = 63; i >= 0; i--)
		{
			this.checkSameValue(i * this.bytesPerVal);
		}
	}

	// Token: 0x0600558A RID: 21898 RVA: 0x0020E1E0 File Offset: 0x0020C3E0
	[PublicizedFrom(EAccessModifier.Private)]
	public void checkSameValue(int _idx)
	{
		if (this.layers[_idx] == null)
		{
			return;
		}
		long data = this.getData(_idx, 0);
		for (int i = 1; i < 1024; i++)
		{
			if (data != this.getData(_idx, i))
			{
				return;
			}
		}
		this.setSameValue(_idx, data);
		for (int j = 0; j < this.bytesPerVal; j++)
		{
			this.freeLayer(_idx + j);
		}
	}

	// Token: 0x0600558B RID: 21899 RVA: 0x0020E240 File Offset: 0x0020C440
	public bool HasSameValue(int _y)
	{
		int num = (_y >> 2) * this.bytesPerVal;
		return this.layers[num] == null;
	}

	// Token: 0x0600558C RID: 21900 RVA: 0x0020E264 File Offset: 0x0020C464
	public long GetSameValue(int _y)
	{
		int num = (_y >> 2) * this.bytesPerVal;
		return this.getSameValue(num);
	}

	// Token: 0x0600558D RID: 21901 RVA: 0x0020E284 File Offset: 0x0020C484
	public bool IsDefault()
	{
		for (int i = 63; i >= 0; i--)
		{
			if (!this.IsDefaultLayer(i))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x0600558E RID: 21902 RVA: 0x0020E2AC File Offset: 0x0020C4AC
	public bool IsDefault(int _y)
	{
		int num = _y >> 2;
		return this.IsDefaultLayer(num);
	}

	// Token: 0x0600558F RID: 21903 RVA: 0x0020E2C4 File Offset: 0x0020C4C4
	public bool IsDefaultLayer(int _blockLayer)
	{
		return this.isDefault(_blockLayer * this.bytesPerVal);
	}

	// Token: 0x06005590 RID: 21904 RVA: 0x0020E2D4 File Offset: 0x0020C4D4
	[PublicizedFrom(EAccessModifier.Private)]
	public bool isDefault(int _idx)
	{
		this.checkSameValue(_idx);
		return this.layers[_idx] == null && this.getSameValue(_idx) == this.defaultValue;
	}

	// Token: 0x06005591 RID: 21905 RVA: 0x0020E2F8 File Offset: 0x0020C4F8
	public int GetUsedMem()
	{
		int num = 0;
		for (int i = this.layers.Length - 1; i >= 0; i--)
		{
			if (this.layers[i] != null)
			{
				num += 1024;
			}
		}
		num += this.sameValue.Length;
		return num + this.layers.Length * 4;
	}

	// Token: 0x06005592 RID: 21906 RVA: 0x0020E347 File Offset: 0x0020C547
	public void FreeLayers()
	{
		MemoryPools.poolCBC.FreeSync(this.layers);
		this.fillSameValue(-1L);
	}

	// Token: 0x06005593 RID: 21907 RVA: 0x0020E364 File Offset: 0x0020C564
	public void Clear(long _defaultValue = -1L)
	{
		for (int i = 0; i < this.layers.Length; i++)
		{
			this.freeLayer(i);
		}
		this.fillSameValue(_defaultValue);
	}

	// Token: 0x06005594 RID: 21908 RVA: 0x0020E394 File Offset: 0x0020C594
	public void ClearHalf(bool _bClearUpperHalf)
	{
		byte b = (_bClearUpperHalf ? 15 : 240);
		for (int i = 0; i < 64; i++)
		{
			CBCLayer cbclayer = this.layers[i];
			if (cbclayer != null)
			{
				for (int j = 0; j < 1024; j++)
				{
					byte[] data = cbclayer.data;
					int num = j;
					data[num] &= b;
				}
			}
			else
			{
				byte[] array = this.sameValue;
				int num2 = i;
				array[num2] &= b;
			}
		}
	}

	// Token: 0x06005595 RID: 21909 RVA: 0x0020E400 File Offset: 0x0020C600
	public void SetHalf(bool _bSetUpperHalf, byte _v)
	{
		byte b = (_bSetUpperHalf ? 15 : 240);
		for (int i = 0; i < 64; i++)
		{
			CBCLayer cbclayer = this.layers[i];
			if (cbclayer != null)
			{
				for (int j = 0; j < 1024; j++)
				{
					byte[] data = cbclayer.data;
					int num = j;
					data[num] &= b;
					byte[] data2 = cbclayer.data;
					int num2 = j;
					data2[num2] |= _v;
				}
			}
			else
			{
				byte[] array = this.sameValue;
				int num3 = i;
				array[num3] &= b;
				byte[] array2 = this.sameValue;
				int num4 = i;
				array2[num4] |= _v;
			}
		}
	}

	// Token: 0x06005596 RID: 21910 RVA: 0x0020E490 File Offset: 0x0020C690
	public void CopyFrom(ChunkBlockChannel _other)
	{
		for (int i = 0; i < _other.layers.Length; i++)
		{
			if (_other.layers[i] != null)
			{
				if (this.layers[i] == null)
				{
					this.layers[i] = this.allocLayer();
				}
				this.layers[i].CopyFrom(_other.layers[i]);
			}
			else
			{
				this.freeLayer(i);
			}
		}
		for (int j = 0; j < _other.sameValue.Length; j++)
		{
			this.sameValue[j] = _other.sameValue[j];
		}
	}

	// Token: 0x06005597 RID: 21911 RVA: 0x0020E514 File Offset: 0x0020C714
	public void Convert(SmartArray _sa, int _shiftBits)
	{
		for (int i = 0; i < 256; i++)
		{
			for (int j = 0; j < 16; j++)
			{
				for (int k = 0; k < 16; k++)
				{
					byte b = _sa.get(j, i, k);
					byte b2 = (byte)this.Get(j, i, k);
					b2 |= (byte)(b << _shiftBits);
					this.Set(j, i, k, (long)((ulong)b2));
				}
			}
		}
		this.CheckSameValue();
	}

	// Token: 0x06005598 RID: 21912 RVA: 0x0020E580 File Offset: 0x0020C780
	public void Convert(ChunkBlockLayerLegacy[] m_BlockLayers)
	{
		for (int i = 0; i < 256; i++)
		{
			for (int j = 0; j < 16; j++)
			{
				for (int k = 0; k < 16; k++)
				{
					byte b;
					if (m_BlockLayers[i] != null)
					{
						b = m_BlockLayers[i].GetStabilityAt(j, k);
					}
					else
					{
						b = 0;
					}
					this.Set(j, i, k, (long)((ulong)b));
				}
			}
		}
		this.CheckSameValue();
	}

	// Token: 0x0400429D RID: 17053
	public const int cElementsPerLayer = 1024;

	// Token: 0x0400429E RID: 17054
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly byte[] sameValue;

	// Token: 0x0400429F RID: 17055
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly CBCLayer[] layers;

	// Token: 0x040042A0 RID: 17056
	[PublicizedFrom(EAccessModifier.Private)]
	public long defaultValue;

	// Token: 0x040042A1 RID: 17057
	[PublicizedFrom(EAccessModifier.Private)]
	public int bytesPerVal;
}
