using System;
using UnityEngine;

// Token: 0x02000C61 RID: 3169
public sealed class HeightMap : IDisposable
{
	// Token: 0x06005FEF RID: 24559 RVA: 0x00262364 File Offset: 0x00260564
	public HeightMap(int _w, int _h, float _maxHeight, IBackedArray<ushort> _data, int _targetSize = 0)
	{
		this.w = _w;
		this.h = _h;
		this.scaleShift = ((_targetSize != 0) ? ((int)Mathf.Log((float)(_targetSize / _w), 2f)) : 0);
		this.scalePixs = _targetSize / _w;
		this.maxHeight = _maxHeight;
		this.data = BackedArrays.CreateSingleView<ushort>(_data, BackedArrayHandleMode.ReadOnly, 16 * _w);
	}

	// Token: 0x06005FF0 RID: 24560 RVA: 0x002623C5 File Offset: 0x002605C5
	public void Dispose()
	{
		IBackedArrayView<ushort> backedArrayView = this.data;
		if (backedArrayView != null)
		{
			backedArrayView.Dispose();
		}
		this.data = null;
	}

	// Token: 0x06005FF1 RID: 24561 RVA: 0x002623E0 File Offset: 0x002605E0
	public float GetAt(int _x, int _z)
	{
		ushort num;
		if (this.scaleShift == 0 && _x + _z * this.w < this.data.Length)
		{
			num = this.data[_x + _z * this.w];
		}
		else
		{
			num = this.getInterpolatedHeight(_x, _z);
		}
		return (float)num * (this.maxHeight / 65535f);
	}

	// Token: 0x06005FF2 RID: 24562 RVA: 0x0026243C File Offset: 0x0026063C
	public ushort getInterpolatedHeight(int xf, int zf)
	{
		object obj = ((xf >= 0) ? (xf >> this.scaleShift) : (xf - this.scalePixs + 1 >> this.scaleShift));
		int num = ((zf >= 0) ? (zf >> this.scaleShift) : (zf - this.scalePixs + 1 >> this.scaleShift));
		object obj2 = obj;
		int num2 = obj2 + num * this.w;
		ushort num3 = this.data[(num2 + this.w) & (this.data.Length - 1)];
		ushort num4 = this.data[num2 & (this.data.Length - 1)];
		ushort num5 = this.data[(num2 + 1) & (this.data.Length - 1)];
		ushort num6 = this.data[(num2 + 1 + this.w) & (this.data.Length - 1)];
		int num7 = obj2 << (this.scaleShift & 31);
		int num8 = num << this.scaleShift;
		float num9 = 1f - (float)(zf - num8) / (float)this.scalePixs;
		float num10 = (float)(xf - num7) / (float)this.scalePixs;
		return (ushort)((1f - num9) * ((1f - num10) * (float)num3 + num10 * (float)num6) + num9 * ((1f - num10) * (float)num4 + num10 * (float)num5));
	}

	// Token: 0x06005FF3 RID: 24563 RVA: 0x00262590 File Offset: 0x00260790
	public float GetAt(int _offs)
	{
		ushort num;
		if (this.scaleShift == 0)
		{
			num = this.data[_offs];
		}
		else
		{
			int num2 = _offs / this.w;
			int num3 = _offs % this.w;
			num = this.getInterpolatedHeight(num3, num2);
		}
		return (float)num * this.maxHeight / 65535f;
	}

	// Token: 0x06005FF4 RID: 24564 RVA: 0x002625DE File Offset: 0x002607DE
	public int CalcOffset(int _x, int _z)
	{
		_x >>= this.scaleShift;
		_z >>= this.scaleShift;
		return _x + _z * this.w;
	}

	// Token: 0x06005FF5 RID: 24565 RVA: 0x00262604 File Offset: 0x00260804
	public int GetWidth()
	{
		return this.w;
	}

	// Token: 0x06005FF6 RID: 24566 RVA: 0x0026260C File Offset: 0x0026080C
	public int GetHeight()
	{
		return this.h;
	}

	// Token: 0x06005FF7 RID: 24567 RVA: 0x00262614 File Offset: 0x00260814
	public int GetScaleSteps()
	{
		return this.scalePixs;
	}

	// Token: 0x06005FF8 RID: 24568 RVA: 0x0026261C File Offset: 0x0026081C
	public int GetScaleShift()
	{
		return this.scaleShift;
	}

	// Token: 0x04004B68 RID: 19304
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly int w;

	// Token: 0x04004B69 RID: 19305
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly int h;

	// Token: 0x04004B6A RID: 19306
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly int scaleShift;

	// Token: 0x04004B6B RID: 19307
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly int scalePixs;

	// Token: 0x04004B6C RID: 19308
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly float maxHeight;

	// Token: 0x04004B6D RID: 19309
	[PublicizedFrom(EAccessModifier.Private)]
	public IBackedArrayView<ushort> data;
}
