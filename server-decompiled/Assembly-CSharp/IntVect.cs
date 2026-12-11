using System;

// Token: 0x0200145A RID: 5210
public struct IntVect
{
	// Token: 0x0600A344 RID: 41796 RVA: 0x003D54EB File Offset: 0x003D36EB
	public IntVect(int x, int y, int z)
	{
		this.m_X = x;
		this.m_Y = y;
		this.m_Z = z;
	}

	// Token: 0x17001351 RID: 4945
	// (get) Token: 0x0600A345 RID: 41797 RVA: 0x003D5502 File Offset: 0x003D3702
	public int X
	{
		get
		{
			return this.m_X;
		}
	}

	// Token: 0x17001352 RID: 4946
	// (get) Token: 0x0600A346 RID: 41798 RVA: 0x003D550A File Offset: 0x003D370A
	public int Y
	{
		get
		{
			return this.m_Y;
		}
	}

	// Token: 0x17001353 RID: 4947
	// (get) Token: 0x0600A347 RID: 41799 RVA: 0x003D5512 File Offset: 0x003D3712
	public int Z
	{
		get
		{
			return this.m_Z;
		}
	}

	// Token: 0x0600A348 RID: 41800 RVA: 0x003D551C File Offset: 0x003D371C
	public override bool Equals(object obj)
	{
		IntVect intVect = (IntVect)obj;
		return intVect.X == this.m_X && intVect.Y == this.m_Y && intVect.Z == this.m_Z;
	}

	// Token: 0x0600A349 RID: 41801 RVA: 0x003D555F File Offset: 0x003D375F
	public override int GetHashCode()
	{
		return this.m_X * 8976890 + this.m_Y * 981131 + this.m_Z;
	}

	// Token: 0x0600A34A RID: 41802 RVA: 0x003D5581 File Offset: 0x003D3781
	public static bool operator ==(IntVect one, IntVect other)
	{
		return one.X == other.X && one.Y == other.Y && one.Z == other.Z;
	}

	// Token: 0x0600A34B RID: 41803 RVA: 0x003D55B5 File Offset: 0x003D37B5
	public static bool operator !=(IntVect one, IntVect other)
	{
		return !(one == other);
	}

	// Token: 0x04007A99 RID: 31385
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly int m_X;

	// Token: 0x04007A9A RID: 31386
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly int m_Y;

	// Token: 0x04007A9B RID: 31387
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly int m_Z;
}
