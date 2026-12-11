using System;
using System.IO;

// Token: 0x020014DD RID: 5341
public class SmartArray
{
	// Token: 0x0600A70B RID: 42763 RVA: 0x003E4454 File Offset: 0x003E2654
	public SmartArray(int xPow, int yPow, int zPos)
	{
		this._lXPow = xPow;
		this._lYPow = yPow;
		this._lZPow = zPos;
		this._size = (1 << this._lXPow) * (1 << this._lYPow) * (1 << this._lZPow);
		this._halfSize = this._size / 2;
		this._array = new byte[this._halfSize];
	}

	// Token: 0x0600A70C RID: 42764 RVA: 0x003E44C4 File Offset: 0x003E26C4
	public void clear()
	{
		for (int i = 0; i < this._array.Length; i++)
		{
			this._array[i] = 0;
		}
	}

	// Token: 0x0600A70D RID: 42765 RVA: 0x003E44ED File Offset: 0x003E26ED
	public void write(BinaryWriter stream)
	{
		stream.Write(this._array);
	}

	// Token: 0x0600A70E RID: 42766 RVA: 0x003E44FB File Offset: 0x003E26FB
	public void read(BinaryReader stream)
	{
		this._array = stream.ReadBytes(this._halfSize);
	}

	// Token: 0x0600A70F RID: 42767 RVA: 0x003E4510 File Offset: 0x003E2710
	public byte get(int x, int y, int z)
	{
		int num = (x << this._lXPow << this._lYPow) + (y << this._lXPow) + z;
		if (num < this._halfSize)
		{
			return this._array[num] & 15;
		}
		return (byte)((this._array[num % this._halfSize] >> 4) & 15);
	}

	// Token: 0x0600A710 RID: 42768 RVA: 0x003E456C File Offset: 0x003E276C
	public void set(int x, int y, int z, byte b)
	{
		int num = (x << this._lXPow << this._lYPow) + (y << this._lXPow) + z;
		int num2;
		if (num < this._halfSize)
		{
			num2 = (int)((this._array[num] & 240) | (b & 15));
			this._array[num] = (byte)num2;
			return;
		}
		num2 = (((int)b << 4) & 240) | (int)(this._array[num % this._halfSize] & 15);
		this._array[num % this._halfSize] = (byte)num2;
	}

	// Token: 0x0600A711 RID: 42769 RVA: 0x003E45F7 File Offset: 0x003E27F7
	public int size()
	{
		return this._size;
	}

	// Token: 0x0600A712 RID: 42770 RVA: 0x003E45FF File Offset: 0x003E27FF
	public int sizePacked()
	{
		return this._halfSize;
	}

	// Token: 0x0600A713 RID: 42771 RVA: 0x003E4607 File Offset: 0x003E2807
	public void copyFrom(SmartArray _other)
	{
		_other._array.CopyTo(this._array, 0);
	}

	// Token: 0x0600A714 RID: 42772 RVA: 0x003E461B File Offset: 0x003E281B
	public int GetUsedMem()
	{
		return this._array.Length;
	}

	// Token: 0x04007C68 RID: 31848
	public byte[] _array;

	// Token: 0x04007C69 RID: 31849
	[PublicizedFrom(EAccessModifier.Private)]
	public int _lXPow;

	// Token: 0x04007C6A RID: 31850
	[PublicizedFrom(EAccessModifier.Private)]
	public int _lYPow;

	// Token: 0x04007C6B RID: 31851
	[PublicizedFrom(EAccessModifier.Private)]
	public int _lZPow;

	// Token: 0x04007C6C RID: 31852
	public int _size;

	// Token: 0x04007C6D RID: 31853
	public int _halfSize;
}
