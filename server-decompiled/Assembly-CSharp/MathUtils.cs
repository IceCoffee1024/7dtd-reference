using System;
using UnityEngine;

// Token: 0x02001476 RID: 5238
public static class MathUtils
{
	// Token: 0x0600A40B RID: 41995 RVA: 0x003D79D5 File Offset: 0x003D5BD5
	public static float Clamp(float value, float min, float max)
	{
		if (value < min)
		{
			return min;
		}
		if (value <= max)
		{
			return value;
		}
		return max;
	}

	// Token: 0x0600A40C RID: 41996 RVA: 0x003D79E4 File Offset: 0x003D5BE4
	public static float Lerp(float a, float b, float x)
	{
		return a + (b - a) * x;
	}

	// Token: 0x0600A40D RID: 41997 RVA: 0x003D79ED File Offset: 0x003D5BED
	public static int Min(int a, int b)
	{
		if (a < b)
		{
			return a;
		}
		return b;
	}

	// Token: 0x0600A40E RID: 41998 RVA: 0x003D79F6 File Offset: 0x003D5BF6
	public static int Min(int a, int b, int c)
	{
		if (a >= c && b >= c)
		{
			return c;
		}
		if (a < b)
		{
			return a;
		}
		return b;
	}

	// Token: 0x0600A40F RID: 41999 RVA: 0x003D7A09 File Offset: 0x003D5C09
	public static int Min(int a, int b, int c, int d)
	{
		if (a >= d && b >= d && c >= d)
		{
			return d;
		}
		if (a >= c && b >= c)
		{
			return c;
		}
		if (a < b)
		{
			return a;
		}
		return b;
	}

	// Token: 0x0600A410 RID: 42000 RVA: 0x003D7A2A File Offset: 0x003D5C2A
	public static int Max(int a, int b)
	{
		if (a > b)
		{
			return a;
		}
		return b;
	}

	// Token: 0x0600A411 RID: 42001 RVA: 0x003D7A33 File Offset: 0x003D5C33
	public static int Max(int a, int b, int c)
	{
		if (a <= c && b <= c)
		{
			return c;
		}
		if (a > b)
		{
			return a;
		}
		return b;
	}

	// Token: 0x0600A412 RID: 42002 RVA: 0x003D7A46 File Offset: 0x003D5C46
	public static int Max(int a, int b, int c, int d)
	{
		if (a <= d && b <= d && c <= d)
		{
			return d;
		}
		if (a <= c && b <= c)
		{
			return c;
		}
		if (a > b)
		{
			return a;
		}
		return b;
	}

	// Token: 0x0600A413 RID: 42003 RVA: 0x003D7A68 File Offset: 0x003D5C68
	public static double RoundToSignificantDigits(double value, int digits)
	{
		if (value == 0.0)
		{
			return 0.0;
		}
		double num = Math.Pow(10.0, Math.Floor(Math.Log10(Math.Abs(value))) + 1.0);
		return num * Math.Round(value / num, digits);
	}

	// Token: 0x0600A414 RID: 42004 RVA: 0x003D7AC0 File Offset: 0x003D5CC0
	public static double TruncateToSignificantDigits(double value, int digits)
	{
		if (value == 0.0)
		{
			return 0.0;
		}
		double num = Math.Pow(10.0, Math.Floor(Math.Log10(Math.Abs(value))) + 1.0 - (double)digits);
		return num * Math.Truncate(value / num);
	}

	// Token: 0x0600A415 RID: 42005 RVA: 0x003D7B1C File Offset: 0x003D5D1C
	public static void Swap(ref int x, ref int z)
	{
		int num = x;
		x = z;
		z = num;
	}

	// Token: 0x0600A416 RID: 42006 RVA: 0x003D7B33 File Offset: 0x003D5D33
	public static int Mod(int _value, int _modulus)
	{
		return (_value % _modulus + _modulus) % _modulus;
	}

	// Token: 0x0600A417 RID: 42007 RVA: 0x003D7B33 File Offset: 0x003D5D33
	public static float Mod(float _value, float _modulus)
	{
		return (_value % _modulus + _modulus) % _modulus;
	}

	// Token: 0x0600A418 RID: 42008 RVA: 0x003D7B3C File Offset: 0x003D5D3C
	public static uint ToNextPowerOfTwo(uint _x, bool _allowCurrent = false)
	{
		if (_allowCurrent)
		{
			_x -= 1U;
		}
		_x |= _x >> 1;
		_x |= _x >> 2;
		_x |= _x >> 4;
		_x |= _x >> 8;
		_x |= _x >> 16;
		return _x + 1U;
	}

	// Token: 0x0600A419 RID: 42009 RVA: 0x003D7B6D File Offset: 0x003D5D6D
	public static uint ToPreviousPowerOfTwo(uint _x, bool _allowCurrent = false)
	{
		return MathUtils.ToNextPowerOfTwo(_x, !_allowCurrent) >> 1;
	}

	// Token: 0x0600A41A RID: 42010 RVA: 0x003D7B7B File Offset: 0x003D5D7B
	public static float ClampAxis(float Angle)
	{
		Angle %= 360f;
		if (Angle < 0f)
		{
			Angle += 360f;
		}
		return Angle;
	}

	// Token: 0x0600A41B RID: 42011 RVA: 0x003D7B98 File Offset: 0x003D5D98
	public static float NormalizeAxis(float Angle)
	{
		Angle = MathUtils.ClampAxis(Angle);
		if (Angle > 180f)
		{
			Angle -= 360f;
		}
		return Angle;
	}

	// Token: 0x0600A41C RID: 42012 RVA: 0x003D7BB4 File Offset: 0x003D5DB4
	public static float YawForDirection(Vector3 direction)
	{
		float x = direction.x;
		return -(float)(Math.Atan2((double)direction.z, (double)x) * 180.0 / 3.141592653589793) + 90f;
	}

	// Token: 0x0600A41D RID: 42013 RVA: 0x003D7BF4 File Offset: 0x003D5DF4
	public static float DistanceToSegment(Vector3 point, Vector3 start, Vector3 end)
	{
		Vector3 vector = end - start;
		float sqrMagnitude = vector.sqrMagnitude;
		if (sqrMagnitude == 0f)
		{
			return Vector3.Distance(point, start);
		}
		float num = Vector3.Dot(point - start, vector) / sqrMagnitude;
		num = Mathf.Clamp01(num);
		Vector3 vector2 = start + num * vector;
		return Vector3.Distance(point, vector2);
	}
}
