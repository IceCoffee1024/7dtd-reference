using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02001528 RID: 5416
public struct Vector2d : IEquatable<Vector2d>
{
	// Token: 0x0600A9B3 RID: 43443 RVA: 0x003F5136 File Offset: 0x003F3336
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Vector2d(double _x, double _y)
	{
		this.x = _x;
		this.y = _y;
	}

	// Token: 0x0600A9B4 RID: 43444 RVA: 0x003F5146 File Offset: 0x003F3346
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Vector2d(Vector2 _v)
	{
		this.x = (double)_v.x;
		this.y = (double)_v.y;
	}

	// Token: 0x0600A9B5 RID: 43445 RVA: 0x003F5162 File Offset: 0x003F3362
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Vector2d(Vector2i _v)
	{
		this.x = (double)_v.x;
		this.y = (double)_v.y;
	}

	// Token: 0x0600A9B6 RID: 43446 RVA: 0x003F517E File Offset: 0x003F337E
	public bool Equals(double _x, double _y)
	{
		return this.x == _x && this.y == _y;
	}

	// Token: 0x0600A9B7 RID: 43447 RVA: 0x003F5194 File Offset: 0x003F3394
	public override bool Equals(object obj)
	{
		Vector2d vector2d = (Vector2d)obj;
		return this.Equals(vector2d);
	}

	// Token: 0x0600A9B8 RID: 43448 RVA: 0x003F51AF File Offset: 0x003F33AF
	public bool Equals(Vector2d other)
	{
		return other.x == this.x && other.y == this.y;
	}

	// Token: 0x0600A9B9 RID: 43449 RVA: 0x003F51CF File Offset: 0x003F33CF
	public static bool operator ==(Vector2d one, Vector2d other)
	{
		return one.x == other.x && one.y == other.y;
	}

	// Token: 0x0600A9BA RID: 43450 RVA: 0x003F51EF File Offset: 0x003F33EF
	public override int GetHashCode()
	{
		return this.x.GetHashCode() ^ (this.y.GetHashCode() << 2);
	}

	// Token: 0x0600A9BB RID: 43451 RVA: 0x003F520A File Offset: 0x003F340A
	public static bool operator !=(Vector2d one, Vector2d other)
	{
		return !(one == other);
	}

	// Token: 0x0600A9BC RID: 43452 RVA: 0x003F5216 File Offset: 0x003F3416
	public static Vector2d operator -(Vector2d one, Vector2d other)
	{
		return new Vector2d(one.x - other.x, one.y - other.y);
	}

	// Token: 0x0600A9BD RID: 43453 RVA: 0x003F5237 File Offset: 0x003F3437
	public static Vector2d operator +(Vector2d one, Vector2d other)
	{
		return new Vector2d(one.x + other.x, one.y + other.y);
	}

	// Token: 0x0600A9BE RID: 43454 RVA: 0x003F5258 File Offset: 0x003F3458
	public static Vector2d operator *(Vector2d a, double d)
	{
		return new Vector2d(a.x * d, a.y * d);
	}

	// Token: 0x0600A9BF RID: 43455 RVA: 0x003F526F File Offset: 0x003F346F
	public static Vector2d operator *(double d, Vector2d a)
	{
		return new Vector2d(a.x * d, a.y * d);
	}

	// Token: 0x0600A9C0 RID: 43456 RVA: 0x003F5286 File Offset: 0x003F3486
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static double Dot(Vector2d lhs, Vector2d rhs)
	{
		return lhs.x * rhs.x + lhs.y * rhs.y;
	}

	// Token: 0x0600A9C1 RID: 43457 RVA: 0x003F52A3 File Offset: 0x003F34A3
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public double Dot(Vector2 rhs)
	{
		return this.x * (double)rhs.x + this.y * (double)rhs.y;
	}

	// Token: 0x0600A9C2 RID: 43458 RVA: 0x003F52C2 File Offset: 0x003F34C2
	public override string ToString()
	{
		return this.ToCultureInvariantString();
	}

	// Token: 0x0600A9C3 RID: 43459 RVA: 0x003F52CC File Offset: 0x003F34CC
	public string ToCultureInvariantString()
	{
		return string.Concat(new string[]
		{
			"(",
			this.x.ToCultureInvariantString("F1"),
			", ",
			this.y.ToCultureInvariantString("F1"),
			")"
		});
	}

	// Token: 0x04007DBC RID: 32188
	public double x;

	// Token: 0x04007DBD RID: 32189
	public double y;

	// Token: 0x04007DBE RID: 32190
	public static readonly Vector2d Zero = new Vector2d(0.0, 0.0);
}
