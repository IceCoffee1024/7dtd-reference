using System;
using Unity.Mathematics;

// Token: 0x02000CE2 RID: 3298
public struct WaterVoxelState : IEquatable<WaterVoxelState>
{
	// Token: 0x060064B1 RID: 25777 RVA: 0x0027A8D3 File Offset: 0x00278AD3
	public WaterVoxelState(byte stateBits)
	{
		this.stateBits = stateBits;
	}

	// Token: 0x060064B2 RID: 25778 RVA: 0x0027A8DC File Offset: 0x00278ADC
	public WaterVoxelState(WaterVoxelState other)
	{
		this.stateBits = other.stateBits;
	}

	// Token: 0x060064B3 RID: 25779 RVA: 0x0027A8EA File Offset: 0x00278AEA
	public bool IsDefault()
	{
		return this.stateBits == 0;
	}

	// Token: 0x060064B4 RID: 25780 RVA: 0x0027A8F5 File Offset: 0x00278AF5
	public bool IsSolidYPos()
	{
		return (this.stateBits & 1) > 0;
	}

	// Token: 0x060064B5 RID: 25781 RVA: 0x0027A902 File Offset: 0x00278B02
	public bool IsSolidYNeg()
	{
		return (this.stateBits & 2) > 0;
	}

	// Token: 0x060064B6 RID: 25782 RVA: 0x0027A90F File Offset: 0x00278B0F
	public bool IsSolidXPos()
	{
		return (this.stateBits & 32) > 0;
	}

	// Token: 0x060064B7 RID: 25783 RVA: 0x0027A91D File Offset: 0x00278B1D
	public bool IsSolidXNeg()
	{
		return (this.stateBits & 8) > 0;
	}

	// Token: 0x060064B8 RID: 25784 RVA: 0x0027A92A File Offset: 0x00278B2A
	public bool IsSolidZPos()
	{
		return (this.stateBits & 4) > 0;
	}

	// Token: 0x060064B9 RID: 25785 RVA: 0x0027A937 File Offset: 0x00278B37
	public bool IsSolidZNeg()
	{
		return (this.stateBits & 16) > 0;
	}

	// Token: 0x060064BA RID: 25786 RVA: 0x0027A948 File Offset: 0x00278B48
	public bool IsSolidXZ(int2 side)
	{
		if (side.x > 0)
		{
			return this.IsSolidXPos();
		}
		if (side.x < 0)
		{
			return this.IsSolidXNeg();
		}
		if (side.y > 0)
		{
			return this.IsSolidZPos();
		}
		if (side.y < 0)
		{
			return this.IsSolidZNeg();
		}
		return this.IsSolid();
	}

	// Token: 0x060064BB RID: 25787 RVA: 0x0027A99B File Offset: 0x00278B9B
	public bool IsSolid()
	{
		return this.stateBits != 0 && (~this.stateBits & 63) == 0;
	}

	// Token: 0x060064BC RID: 25788 RVA: 0x0027A9B4 File Offset: 0x00278BB4
	public void SetSolid(BlockFaceFlag flags)
	{
		this.stateBits = (byte)flags;
	}

	// Token: 0x060064BD RID: 25789 RVA: 0x0027A9BE File Offset: 0x00278BBE
	public void SetSolidMask(BlockFaceFlag mask, bool value)
	{
		if (value)
		{
			this.stateBits |= (byte)mask;
			return;
		}
		this.stateBits &= (byte)(~(byte)mask);
	}

	// Token: 0x060064BE RID: 25790 RVA: 0x0027A9E5 File Offset: 0x00278BE5
	public bool Equals(WaterVoxelState other)
	{
		return this.stateBits == other.stateBits;
	}

	// Token: 0x04004E99 RID: 20121
	[PublicizedFrom(EAccessModifier.Private)]
	public byte stateBits;
}
