using System;
using System.Runtime.CompilerServices;

// Token: 0x0200152B RID: 5419
public struct Vector3b : IEquatable<Vector3b>
{
	// Token: 0x0600A9EA RID: 43498 RVA: 0x003F57E1 File Offset: 0x003F39E1
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Vector3b(byte _x, byte _y, byte _z)
	{
		this.x = _x;
		this.y = _y;
		this.z = _z;
	}

	// Token: 0x0600A9EB RID: 43499 RVA: 0x003F57F8 File Offset: 0x003F39F8
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Vector3b(int _x, int _y, int _z)
	{
		this.x = (byte)_x;
		this.y = (byte)_y;
		this.z = (byte)_z;
	}

	// Token: 0x0600A9EC RID: 43500 RVA: 0x003F5812 File Offset: 0x003F3A12
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Vector3i ToVector3i()
	{
		return new Vector3i((int)this.x, (int)this.y, (int)this.z);
	}

	// Token: 0x0600A9ED RID: 43501 RVA: 0x003F582B File Offset: 0x003F3A2B
	public override int GetHashCode()
	{
		return ((int)this.x << 16) | ((int)this.y << 8) | (int)this.z;
	}

	// Token: 0x0600A9EE RID: 43502 RVA: 0x003F5846 File Offset: 0x003F3A46
	public override bool Equals(object obj)
	{
		return obj != null && obj is Vector3b && this.Equals((Vector3b)obj);
	}

	// Token: 0x0600A9EF RID: 43503 RVA: 0x003F5863 File Offset: 0x003F3A63
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool Equals(Vector3b other)
	{
		return this.x == other.x && this.y == other.y && this.z == other.z;
	}

	// Token: 0x04007DCC RID: 32204
	public byte x;

	// Token: 0x04007DCD RID: 32205
	public byte y;

	// Token: 0x04007DCE RID: 32206
	public byte z;
}
