using System;
using UnityEngine;

// Token: 0x0200152C RID: 5420
public struct Vector3d : IEquatable<Vector3d>
{
	// Token: 0x0600A9F0 RID: 43504 RVA: 0x003F5891 File Offset: 0x003F3A91
	public Vector3d(double _x, double _y, double _z)
	{
		this.x = _x;
		this.y = _y;
		this.z = _z;
	}

	// Token: 0x0600A9F1 RID: 43505 RVA: 0x003F58A8 File Offset: 0x003F3AA8
	public Vector3d(Vector3 _v)
	{
		this.x = (double)_v.x;
		this.y = (double)_v.y;
		this.z = (double)_v.z;
	}

	// Token: 0x0600A9F2 RID: 43506 RVA: 0x003F58D1 File Offset: 0x003F3AD1
	public Vector3d(Vector3i _v)
	{
		this.x = (double)_v.x;
		this.y = (double)_v.y;
		this.z = (double)_v.z;
	}

	// Token: 0x0600A9F3 RID: 43507 RVA: 0x003F58FA File Offset: 0x003F3AFA
	public bool Equals(double _x, double _y, double _z)
	{
		return this.x == _x && this.y == _y && this.z == _z;
	}

	// Token: 0x0600A9F4 RID: 43508 RVA: 0x003F591C File Offset: 0x003F3B1C
	public override bool Equals(object obj)
	{
		Vector3d vector3d = (Vector3d)obj;
		return this.Equals(vector3d);
	}

	// Token: 0x0600A9F5 RID: 43509 RVA: 0x003F5937 File Offset: 0x003F3B37
	public bool Equals(Vector3d other)
	{
		return other.x == this.x && other.y == this.y && other.z == this.z;
	}

	// Token: 0x0600A9F6 RID: 43510 RVA: 0x003F5965 File Offset: 0x003F3B65
	public static bool operator ==(Vector3d one, Vector3d other)
	{
		return one.x == other.x && one.y == other.y && one.z == other.z;
	}

	// Token: 0x0600A9F7 RID: 43511 RVA: 0x003F5993 File Offset: 0x003F3B93
	public override int GetHashCode()
	{
		return this.x.GetHashCode() ^ (this.y.GetHashCode() << 2) ^ (this.z.GetHashCode() >> 2);
	}

	// Token: 0x0600A9F8 RID: 43512 RVA: 0x003F59BC File Offset: 0x003F3BBC
	public static bool operator !=(Vector3d one, Vector3d other)
	{
		return !(one == other);
	}

	// Token: 0x0600A9F9 RID: 43513 RVA: 0x003F59C8 File Offset: 0x003F3BC8
	public static Vector3d operator -(Vector3d one, Vector3d other)
	{
		return new Vector3d(one.x - other.x, one.y - other.y, one.z - other.z);
	}

	// Token: 0x0600A9FA RID: 43514 RVA: 0x003F59F6 File Offset: 0x003F3BF6
	public static Vector3d operator +(Vector3d one, Vector3d other)
	{
		return new Vector3d(one.x + other.x, one.y + other.y, one.z + other.z);
	}

	// Token: 0x0600A9FB RID: 43515 RVA: 0x003F5A24 File Offset: 0x003F3C24
	public static Vector3d operator *(Vector3d a, double d)
	{
		return new Vector3d(a.x * d, a.y * d, a.z * d);
	}

	// Token: 0x0600A9FC RID: 43516 RVA: 0x003F5A43 File Offset: 0x003F3C43
	public static Vector3d operator *(double d, Vector3d a)
	{
		return new Vector3d(a.x * d, a.y * d, a.z * d);
	}

	// Token: 0x0600A9FD RID: 43517 RVA: 0x003F5A62 File Offset: 0x003F3C62
	public override string ToString()
	{
		return this.ToCultureInvariantString();
	}

	// Token: 0x0600A9FE RID: 43518 RVA: 0x003F5A6C File Offset: 0x003F3C6C
	public string ToCultureInvariantString()
	{
		return string.Concat(new string[]
		{
			"(",
			this.x.ToCultureInvariantString("F1"),
			", ",
			this.y.ToCultureInvariantString("F1"),
			", ",
			this.z.ToCultureInvariantString("F1"),
			")"
		});
	}

	// Token: 0x0600A9FF RID: 43519 RVA: 0x003F5AE0 File Offset: 0x003F3CE0
	public static Vector3d Cross(Vector3d _a, Vector3d _b)
	{
		return new Vector3d(_a.y * _b.z - _a.z * _b.y, _a.z * _b.x - _a.x * _b.z, _a.x * _b.y - _a.y * _b.x);
	}

	// Token: 0x04007DCF RID: 32207
	public double x;

	// Token: 0x04007DD0 RID: 32208
	public double y;

	// Token: 0x04007DD1 RID: 32209
	public double z;

	// Token: 0x04007DD2 RID: 32210
	public static readonly Vector3d Zero = new Vector3d(0.0, 0.0, 0.0);
}
