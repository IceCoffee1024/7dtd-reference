using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x0200152A RID: 5418
public struct Vector2i : IEquatable<Vector2i>
{
	// Token: 0x1700140B RID: 5131
	public int this[int _index]
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			if (_index == 0)
			{
				return this.x;
			}
			if (_index != 1)
			{
				throw new IndexOutOfRangeException("Invalid Vector2i index!");
			}
			return this.y;
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		set
		{
			if (_index == 0)
			{
				this.x = value;
				return;
			}
			if (_index != 1)
			{
				throw new IndexOutOfRangeException("Invalid Vector2i index!");
			}
			this.y = value;
		}
	}

	// Token: 0x0600A9D4 RID: 43476 RVA: 0x003F54DD File Offset: 0x003F36DD
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Vector2i(int _x, int _y)
	{
		this.x = _x;
		this.y = _y;
	}

	// Token: 0x0600A9D5 RID: 43477 RVA: 0x003F54ED File Offset: 0x003F36ED
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Vector2i(Vector2 vector2)
	{
		this = default(Vector2i);
		this.x = Mathf.FloorToInt(vector2.x);
		this.y = Mathf.FloorToInt(vector2.y);
	}

	// Token: 0x0600A9D6 RID: 43478 RVA: 0x003F5518 File Offset: 0x003F3718
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Vector2i(Vector2Int vector2)
	{
		this = default(Vector2i);
		this.x = vector2.x;
		this.y = vector2.y;
	}

	// Token: 0x0600A9D7 RID: 43479 RVA: 0x003F54DD File Offset: 0x003F36DD
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Set(int _x, int _y)
	{
		this.x = _x;
		this.y = _y;
	}

	// Token: 0x0600A9D8 RID: 43480 RVA: 0x003F553B File Offset: 0x003F373B
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Vector2Int AsVector2Int()
	{
		return new Vector2Int(this.x, this.y);
	}

	// Token: 0x0600A9D9 RID: 43481 RVA: 0x003F554E File Offset: 0x003F374E
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Vector2 AsVector2()
	{
		return new Vector2((float)this.x, (float)this.y);
	}

	// Token: 0x0600A9DA RID: 43482 RVA: 0x003F5564 File Offset: 0x003F3764
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override bool Equals(object obj)
	{
		Vector2i vector2i = (Vector2i)obj;
		return this.Equals(vector2i);
	}

	// Token: 0x0600A9DB RID: 43483 RVA: 0x003F557F File Offset: 0x003F377F
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool Equals(Vector2i other)
	{
		return other.x == this.x && other.y == this.y;
	}

	// Token: 0x0600A9DC RID: 43484 RVA: 0x003F55A0 File Offset: 0x003F37A0
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float Distance(Vector2i a, Vector2i b)
	{
		double num = (double)(a.x - b.x);
		double num2 = (double)(a.y - b.y);
		return (float)Math.Sqrt(num * num + num2 * num2);
	}

	// Token: 0x0600A9DD RID: 43485 RVA: 0x003F55D8 File Offset: 0x003F37D8
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float DistanceSqr(Vector2i a, Vector2i b)
	{
		float num = (float)(a.x - b.x);
		float num2 = (float)(a.y - b.y);
		return num * num + num2 * num2;
	}

	// Token: 0x0600A9DE RID: 43486 RVA: 0x003F5608 File Offset: 0x003F3808
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int DistanceSqrInt(Vector2i a, Vector2i b)
	{
		int num = a.x - b.x;
		int num2 = a.y - b.y;
		return num * num + num2 * num2;
	}

	// Token: 0x0600A9DF RID: 43487 RVA: 0x003F5638 File Offset: 0x003F3838
	public void Normalize()
	{
		if (this.x < 0)
		{
			this.x = -1;
		}
		else if (this.x > 0)
		{
			this.x = 1;
		}
		if (this.y < 0)
		{
			this.y = -1;
			return;
		}
		if (this.y > 0)
		{
			this.y = 1;
		}
	}

	// Token: 0x0600A9E0 RID: 43488 RVA: 0x003F5688 File Offset: 0x003F3888
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(Vector2i one, Vector2i other)
	{
		return one.x == other.x && one.y == other.y;
	}

	// Token: 0x0600A9E1 RID: 43489 RVA: 0x003F56A8 File Offset: 0x003F38A8
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override int GetHashCode()
	{
		return this.x * 8976890 + this.y * 981131;
	}

	// Token: 0x0600A9E2 RID: 43490 RVA: 0x003F56C3 File Offset: 0x003F38C3
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(Vector2i one, Vector2i other)
	{
		return !(one == other);
	}

	// Token: 0x0600A9E3 RID: 43491 RVA: 0x003F56CF File Offset: 0x003F38CF
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector2i operator +(Vector2i one, Vector2i other)
	{
		return new Vector2i(one.x + other.x, one.y + other.y);
	}

	// Token: 0x0600A9E4 RID: 43492 RVA: 0x003F56F0 File Offset: 0x003F38F0
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector2i operator -(Vector2i one, Vector2i other)
	{
		return new Vector2i(one.x - other.x, one.y - other.y);
	}

	// Token: 0x0600A9E5 RID: 43493 RVA: 0x003F5711 File Offset: 0x003F3911
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector2i operator /(Vector2i one, int div)
	{
		return new Vector2i(one.x / div, one.y / div);
	}

	// Token: 0x0600A9E6 RID: 43494 RVA: 0x003F5728 File Offset: 0x003F3928
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector2i operator *(Vector2i a, int i)
	{
		return new Vector2i(a.x * i, a.y * i);
	}

	// Token: 0x0600A9E7 RID: 43495 RVA: 0x003F573F File Offset: 0x003F393F
	public override string ToString()
	{
		return string.Format("{0}, {1}", this.x, this.y);
	}

	// Token: 0x0600A9E8 RID: 43496 RVA: 0x003F553B File Offset: 0x003F373B
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static implicit operator Vector2Int(Vector2i _v2i)
	{
		return new Vector2Int(_v2i.x, _v2i.y);
	}

	// Token: 0x04007DC2 RID: 32194
	public static readonly Vector2i zero = new Vector2i(0, 0);

	// Token: 0x04007DC3 RID: 32195
	public static readonly Vector2i one = new Vector2i(1, 1);

	// Token: 0x04007DC4 RID: 32196
	public static readonly Vector2i min = new Vector2i(int.MinValue, int.MinValue);

	// Token: 0x04007DC5 RID: 32197
	public static readonly Vector2i max = new Vector2i(int.MaxValue, int.MaxValue);

	// Token: 0x04007DC6 RID: 32198
	public static readonly Vector2i up = new Vector2i(0, 1);

	// Token: 0x04007DC7 RID: 32199
	public static readonly Vector2i down = new Vector2i(0, -1);

	// Token: 0x04007DC8 RID: 32200
	public static readonly Vector2i right = new Vector2i(1, 0);

	// Token: 0x04007DC9 RID: 32201
	public static readonly Vector2i left = new Vector2i(-1, 0);

	// Token: 0x04007DCA RID: 32202
	public int x;

	// Token: 0x04007DCB RID: 32203
	public int y;
}
