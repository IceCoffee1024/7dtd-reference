using System;
using System.IO;

// Token: 0x02000C5F RID: 3167
public struct BiomeIntensity : IEquatable<BiomeIntensity>
{
	// Token: 0x170009E2 RID: 2530
	// (get) Token: 0x06005FD6 RID: 24534 RVA: 0x00261AEF File Offset: 0x0025FCEF
	// (set) Token: 0x06005FD7 RID: 24535 RVA: 0x00261B01 File Offset: 0x0025FD01
	public float intensity0
	{
		get
		{
			return (float)(this.intensity0and1 & 15) / 15f;
		}
		set
		{
			this.intensity0and1 = (byte)((int)(this.intensity0and1 & 240) | ((int)(value * 15f) & 15));
		}
	}

	// Token: 0x170009E3 RID: 2531
	// (get) Token: 0x06005FD8 RID: 24536 RVA: 0x00261B22 File Offset: 0x0025FD22
	// (set) Token: 0x06005FD9 RID: 24537 RVA: 0x00261B36 File Offset: 0x0025FD36
	public float intensity1
	{
		get
		{
			return (float)((this.intensity0and1 >> 4) & 15) / 15f;
		}
		set
		{
			this.intensity0and1 = (byte)((int)(this.intensity0and1 & 15) | (((int)(value * 15f) << 4) & 240));
		}
	}

	// Token: 0x170009E4 RID: 2532
	// (get) Token: 0x06005FDA RID: 24538 RVA: 0x00261B59 File Offset: 0x0025FD59
	// (set) Token: 0x06005FDB RID: 24539 RVA: 0x00261B6B File Offset: 0x0025FD6B
	public float intensity2
	{
		get
		{
			return (float)(this.intensity2and3 & 15) / 15f;
		}
		set
		{
			this.intensity2and3 = (byte)((int)(this.intensity2and3 & 240) | ((int)(value * 15f) & 15));
		}
	}

	// Token: 0x170009E5 RID: 2533
	// (get) Token: 0x06005FDC RID: 24540 RVA: 0x00261B8C File Offset: 0x0025FD8C
	// (set) Token: 0x06005FDD RID: 24541 RVA: 0x00261BA0 File Offset: 0x0025FDA0
	public float intensity3
	{
		get
		{
			return (float)((this.intensity2and3 >> 4) & 15) / 15f;
		}
		set
		{
			this.intensity2and3 = (byte)((int)(this.intensity2and3 & 15) | (((int)(value * 15f) << 4) & 240));
		}
	}

	// Token: 0x06005FDE RID: 24542 RVA: 0x00261BC3 File Offset: 0x0025FDC3
	public BiomeIntensity(byte _singleBiomeId)
	{
		this.biomeId0 = _singleBiomeId;
		this.biomeId1 = 0;
		this.biomeId2 = 0;
		this.biomeId3 = 0;
		this.intensity0and1 = 15;
		this.intensity2and3 = 0;
	}

	// Token: 0x06005FDF RID: 24543 RVA: 0x00261BF0 File Offset: 0x0025FDF0
	public BiomeIntensity(byte[] _chunkBiomeIntensityArray, int _offs)
	{
		this.biomeId0 = _chunkBiomeIntensityArray[_offs];
		this.biomeId1 = _chunkBiomeIntensityArray[_offs + 1];
		this.biomeId2 = _chunkBiomeIntensityArray[_offs + 2];
		this.biomeId3 = _chunkBiomeIntensityArray[_offs + 3];
		this.intensity0and1 = _chunkBiomeIntensityArray[_offs + 4];
		this.intensity2and3 = _chunkBiomeIntensityArray[_offs + 5];
	}

	// Token: 0x06005FE0 RID: 24544 RVA: 0x00261C40 File Offset: 0x0025FE40
	public static BiomeIntensity FromArray(int[] _unsortedBiomeIdArray)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		BiomeIntensity biomeIntensity = default(BiomeIntensity);
		for (int i = 0; i < _unsortedBiomeIdArray.Length; i++)
		{
			if (num < _unsortedBiomeIdArray[i])
			{
				biomeIntensity.biomeId0 = (byte)i;
				num = _unsortedBiomeIdArray[i];
				if (num5 < num)
				{
					num5 = num;
				}
			}
		}
		_unsortedBiomeIdArray[(int)biomeIntensity.biomeId0] = 0;
		for (int j = 0; j < _unsortedBiomeIdArray.Length; j++)
		{
			if (num2 < _unsortedBiomeIdArray[j])
			{
				biomeIntensity.biomeId1 = (byte)j;
				num2 = _unsortedBiomeIdArray[j];
				if (num5 < num2)
				{
					num5 = num2;
				}
			}
		}
		_unsortedBiomeIdArray[(int)biomeIntensity.biomeId1] = 0;
		for (int k = 0; k < _unsortedBiomeIdArray.Length; k++)
		{
			if (num3 < _unsortedBiomeIdArray[k])
			{
				biomeIntensity.biomeId2 = (byte)k;
				num3 = _unsortedBiomeIdArray[k];
				if (num5 < num3)
				{
					num5 = num3;
				}
			}
		}
		_unsortedBiomeIdArray[(int)biomeIntensity.biomeId2] = 0;
		for (int l = 0; l < _unsortedBiomeIdArray.Length; l++)
		{
			if (num4 < _unsortedBiomeIdArray[l])
			{
				biomeIntensity.biomeId3 = (byte)l;
				num4 = _unsortedBiomeIdArray[l];
				if (num5 < num4)
				{
					num5 = num4;
				}
			}
		}
		_unsortedBiomeIdArray[(int)biomeIntensity.biomeId3] = 0;
		biomeIntensity.intensity0 = (float)num / (float)num5;
		biomeIntensity.intensity1 = (float)num2 / (float)num5;
		biomeIntensity.intensity2 = (float)num3 / (float)num5;
		biomeIntensity.intensity3 = (float)num4 / (float)num5;
		return biomeIntensity;
	}

	// Token: 0x06005FE1 RID: 24545 RVA: 0x00261D80 File Offset: 0x0025FF80
	public void ToArray(byte[] _array, int offs)
	{
		_array[offs] = this.biomeId0;
		_array[1 + offs] = this.biomeId1;
		_array[2 + offs] = this.biomeId2;
		_array[3 + offs] = this.biomeId3;
		_array[4 + offs] = this.intensity0and1;
		_array[5 + offs] = this.intensity2and3;
	}

	// Token: 0x06005FE2 RID: 24546 RVA: 0x00261DD0 File Offset: 0x0025FFD0
	public void Write(BinaryWriter _bw)
	{
		_bw.Write(this.biomeId0);
		_bw.Write((byte)(this.intensity0 * 255f));
		_bw.Write(this.biomeId1);
		_bw.Write((byte)(this.intensity1 * 255f));
		_bw.Write(this.biomeId2);
		_bw.Write((byte)(this.intensity2 * 255f));
		_bw.Write(this.biomeId3);
		_bw.Write((byte)(this.intensity3 * 255f));
	}

	// Token: 0x06005FE3 RID: 24547 RVA: 0x00261E5C File Offset: 0x0026005C
	public void Read(BinaryReader _br)
	{
		this.biomeId0 = _br.ReadByte();
		this.intensity0 = (float)_br.ReadByte() / 255f;
		this.biomeId1 = _br.ReadByte();
		this.intensity1 = (float)_br.ReadByte() / 255f;
		this.biomeId2 = _br.ReadByte();
		this.intensity2 = (float)_br.ReadByte() / 255f;
		this.biomeId3 = _br.ReadByte();
		this.intensity3 = (float)_br.ReadByte() / 255f;
	}

	// Token: 0x06005FE4 RID: 24548 RVA: 0x00261EE8 File Offset: 0x002600E8
	public bool Equals(BiomeIntensity other)
	{
		return this.biomeId0 == other.biomeId0 && this.biomeId1 == other.biomeId1 && this.biomeId2 == other.biomeId2 && this.biomeId3 == other.biomeId3 && this.intensity0and1 == other.intensity0and1 && this.intensity2and3 == other.intensity2and3;
	}

	// Token: 0x06005FE5 RID: 24549 RVA: 0x00261F4B File Offset: 0x0026014B
	public override bool Equals(object obj)
	{
		return obj != null && obj is BiomeIntensity && this.Equals((BiomeIntensity)obj);
	}

	// Token: 0x06005FE6 RID: 24550 RVA: 0x00261F68 File Offset: 0x00260168
	public override int GetHashCode()
	{
		return (((((((((this.biomeId0.GetHashCode() * 397) ^ this.biomeId1.GetHashCode()) * 397) ^ this.biomeId2.GetHashCode()) * 397) ^ this.biomeId3.GetHashCode()) * 397) ^ this.intensity0and1.GetHashCode()) * 397) ^ this.intensity2and3.GetHashCode();
	}

	// Token: 0x06005FE7 RID: 24551 RVA: 0x00261FDC File Offset: 0x002601DC
	public override string ToString()
	{
		return string.Format("[b0={0} b1={1} i0={2} i1={3}]", new object[]
		{
			this.biomeId0,
			this.biomeId1,
			this.intensity0.ToCultureInvariantString("0.0"),
			this.intensity1.ToCultureInvariantString("0.0")
		});
	}

	// Token: 0x04004B5F RID: 19295
	public const int cDataSize = 6;

	// Token: 0x04004B60 RID: 19296
	public static BiomeIntensity Default = new BiomeIntensity(0);

	// Token: 0x04004B61 RID: 19297
	public byte biomeId0;

	// Token: 0x04004B62 RID: 19298
	public byte biomeId1;

	// Token: 0x04004B63 RID: 19299
	public byte biomeId2;

	// Token: 0x04004B64 RID: 19300
	public byte biomeId3;

	// Token: 0x04004B65 RID: 19301
	public byte intensity0and1;

	// Token: 0x04004B66 RID: 19302
	public byte intensity2and3;
}
