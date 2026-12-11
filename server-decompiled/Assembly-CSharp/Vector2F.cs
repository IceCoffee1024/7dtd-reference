using System;

// Token: 0x02001529 RID: 5417
public struct Vector2F : IEquatable<Vector2F>
{
	// Token: 0x0600A9C5 RID: 43461 RVA: 0x003F5340 File Offset: 0x003F3540
	public Vector2F(double angle)
	{
		this.X = (float)Math.Sin(angle);
		this.Y = (float)Math.Cos(angle);
	}

	// Token: 0x0600A9C6 RID: 43462 RVA: 0x003F535C File Offset: 0x003F355C
	public Vector2F(float x, float y)
	{
		this.X = x;
		this.Y = y;
	}

	// Token: 0x1700140A RID: 5130
	// (get) Token: 0x0600A9C7 RID: 43463 RVA: 0x003F536C File Offset: 0x003F356C
	public double Length
	{
		get
		{
			return Math.Sqrt((double)(this.X * this.X + this.Y * this.Y));
		}
	}

	// Token: 0x0600A9C8 RID: 43464 RVA: 0x003F538F File Offset: 0x003F358F
	public static double Lengthsquared(Vector2F a)
	{
		return (double)(a.X * a.X + a.Y * a.Y);
	}

	// Token: 0x0600A9C9 RID: 43465 RVA: 0x003F53AD File Offset: 0x003F35AD
	public static Vector2F operator -(Vector2F a, Vector2F b)
	{
		return new Vector2F(a.X - b.X, a.Y - b.Y);
	}

	// Token: 0x0600A9CA RID: 43466 RVA: 0x003F53CE File Offset: 0x003F35CE
	public static bool operator ==(Vector2F a, Vector2F b)
	{
		return a.X == b.X && a.Y == b.Y;
	}

	// Token: 0x0600A9CB RID: 43467 RVA: 0x003F53EE File Offset: 0x003F35EE
	public static bool operator !=(Vector2F a, Vector2F b)
	{
		return a.X != b.X || a.Y != b.Y;
	}

	// Token: 0x0600A9CC RID: 43468 RVA: 0x003F5411 File Offset: 0x003F3611
	public override int GetHashCode()
	{
		return this.X.GetHashCode() * this.Y.GetHashCode();
	}

	// Token: 0x0600A9CD RID: 43469 RVA: 0x003F538F File Offset: 0x003F358F
	public double Lengthsquared()
	{
		return (double)(this.X * this.X + this.Y * this.Y);
	}

	// Token: 0x0600A9CE RID: 43470 RVA: 0x003F542A File Offset: 0x003F362A
	public override bool Equals(object obj)
	{
		return this == (Vector2F)obj;
	}

	// Token: 0x0600A9CF RID: 43471 RVA: 0x003F543D File Offset: 0x003F363D
	public bool Equals(Vector2F other)
	{
		return other.X == this.X && other.Y == this.Y;
	}

	// Token: 0x0600A9D0 RID: 43472 RVA: 0x003F545D File Offset: 0x003F365D
	public override string ToString()
	{
		return this.X.ToCultureInvariantString() + ", " + this.Y.ToCultureInvariantString();
	}

	// Token: 0x04007DBF RID: 32191
	public float Y;

	// Token: 0x04007DC0 RID: 32192
	public float X;

	// Token: 0x04007DC1 RID: 32193
	public static readonly Vector2F Zero = new Vector2F(0f, 0f);
}
