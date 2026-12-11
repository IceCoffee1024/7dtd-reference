using System;
using UnityEngine;

// Token: 0x02000B6C RID: 2924
public struct Lighting
{
	// Token: 0x06005830 RID: 22576 RVA: 0x0021E1DB File Offset: 0x0021C3DB
	public Lighting(byte _sun, byte _block, byte _stability)
	{
		this.sun = _sun;
		this.block = _block;
		this.stability = _stability;
	}

	// Token: 0x06005831 RID: 22577 RVA: 0x0021E1F2 File Offset: 0x0021C3F2
	public Color ToColor()
	{
		return new Color((float)this.sun * 0.06666667f, 0f, (float)this.stability * 0.06666667f, (float)this.block * 0.06666667f);
	}

	// Token: 0x06005832 RID: 22578 RVA: 0x0021E228 File Offset: 0x0021C428
	public static Color ToColor(int _sunLight, int _blockLight)
	{
		Color color;
		color.r = (float)_sunLight * 0.06666667f;
		color.g = 0f;
		color.b = 0f;
		color.a = (float)_blockLight * 0.06666667f;
		return color;
	}

	// Token: 0x06005833 RID: 22579 RVA: 0x0021E26C File Offset: 0x0021C46C
	public static Color ToColor(int _sunLight, int _blockLight, float _sideFactor)
	{
		Color color;
		color.r = (float)_sunLight * 0.06666667f * _sideFactor;
		color.g = 0f;
		color.b = 0f;
		color.a = (float)_blockLight * 0.06666667f;
		return color;
	}

	// Token: 0x0400443E RID: 17470
	public static Lighting one = new Lighting(15, 15, 0);

	// Token: 0x0400443F RID: 17471
	public byte sun;

	// Token: 0x04004440 RID: 17472
	public byte block;

	// Token: 0x04004441 RID: 17473
	public byte stability;

	// Token: 0x04004442 RID: 17474
	[PublicizedFrom(EAccessModifier.Private)]
	public const float cToPer = 0.06666667f;
}
