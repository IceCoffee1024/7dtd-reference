using System;
using System.Runtime.CompilerServices;

// Token: 0x02000D05 RID: 3333
public struct WaterValue
{
	// Token: 0x06006574 RID: 25972 RVA: 0x0027E98C File Offset: 0x0027CB8C
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool HasMass()
	{
		return this.mass > 195;
	}

	// Token: 0x06006575 RID: 25973 RVA: 0x0027E99B File Offset: 0x0027CB9B
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public int GetMass()
	{
		return (int)this.mass;
	}

	// Token: 0x06006576 RID: 25974 RVA: 0x0027E9A3 File Offset: 0x0027CBA3
	public float GetMassPercent()
	{
		if (this.mass <= 195)
		{
			return 0f;
		}
		if (this.mass >= 15600)
		{
			return 1f;
		}
		return (float)(this.mass - 195) / 15405f;
	}

	// Token: 0x06006577 RID: 25975 RVA: 0x0027E9DE File Offset: 0x0027CBDE
	public void SetMass(int value)
	{
		this.mass = (ushort)Utils.FastClamp(value, 0, 65535);
	}

	// Token: 0x06006578 RID: 25976 RVA: 0x0027E9F3 File Offset: 0x0027CBF3
	public override string ToString()
	{
		return string.Format("Raw Mass: {0:d}", this.mass);
	}

	// Token: 0x17000AAF RID: 2735
	// (get) Token: 0x06006579 RID: 25977 RVA: 0x0027EA0A File Offset: 0x0027CC0A
	public long RawData
	{
		get
		{
			return (long)((ulong)this.mass);
		}
	}

	// Token: 0x0600657A RID: 25978 RVA: 0x0027EA14 File Offset: 0x0027CC14
	public static WaterValue FromRawData(long rawData)
	{
		return new WaterValue
		{
			mass = (ushort)rawData
		};
	}

	// Token: 0x0600657B RID: 25979 RVA: 0x0027EA33 File Offset: 0x0027CC33
	public static WaterValue FromBlockType(int type)
	{
		if (type == 240 || type == 241 || type == 242)
		{
			return new WaterValue(19500);
		}
		return WaterValue.Empty;
	}

	// Token: 0x0600657C RID: 25980 RVA: 0x0027EA60 File Offset: 0x0027CC60
	public static WaterValue FromStream(PooledBinaryReader _reader)
	{
		WaterValue waterValue = default(WaterValue);
		waterValue.Read(_reader);
		return waterValue;
	}

	// Token: 0x0600657D RID: 25981 RVA: 0x0027EA7E File Offset: 0x0027CC7E
	public WaterValue(BlockValue _bv)
	{
		this.mass = (_bv.isWater ? 19500 : 0);
	}

	// Token: 0x0600657E RID: 25982 RVA: 0x0027E9DE File Offset: 0x0027CBDE
	public WaterValue(int mass)
	{
		this.mass = (ushort)Utils.FastClamp(mass, 0, 65535);
	}

	// Token: 0x0600657F RID: 25983 RVA: 0x0027EA98 File Offset: 0x0027CC98
	public void Write(PooledBinaryWriter writer)
	{
		writer.Write(this.mass);
	}

	// Token: 0x06006580 RID: 25984 RVA: 0x0027EAA6 File Offset: 0x0027CCA6
	public void Read(PooledBinaryReader reader)
	{
		this.mass = reader.ReadUInt16();
	}

	// Token: 0x06006581 RID: 25985 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
	public static int SerializedLength()
	{
		return 2;
	}

	// Token: 0x04004F2B RID: 20267
	public const float cTopPerCap = 0.6f;

	// Token: 0x04004F2C RID: 20268
	public const int MAX_MASS_VALUE = 65535;

	// Token: 0x04004F2D RID: 20269
	public static readonly WaterValue Empty = new WaterValue(0);

	// Token: 0x04004F2E RID: 20270
	public static readonly WaterValue Full = new WaterValue(19500);

	// Token: 0x04004F2F RID: 20271
	[PublicizedFrom(EAccessModifier.Private)]
	public ushort mass;
}
