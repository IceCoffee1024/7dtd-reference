using System;

// Token: 0x02000B6E RID: 2926
public class LightingAround
{
	// Token: 0x0600583A RID: 22586 RVA: 0x0021E478 File Offset: 0x0021C678
	public LightingAround(byte _sun, byte _block, byte _stabilityMiddle)
	{
		Lighting lighting = new Lighting(_sun, _block, _stabilityMiddle);
		for (int i = 0; i < 9; i++)
		{
			this.lights[i] = lighting;
		}
	}

	// Token: 0x0600583B RID: 22587 RVA: 0x0021E4BC File Offset: 0x0021C6BC
	public void SetStab(byte _stab)
	{
		for (int i = 0; i < 9; i++)
		{
			this.lights[i].stability = _stab;
		}
	}

	// Token: 0x17000972 RID: 2418
	public Lighting this[LightingAround.Pos _pos]
	{
		get
		{
			return this.lights[(int)_pos];
		}
		set
		{
			this.lights[(int)_pos] = value;
		}
	}

	// Token: 0x0400444A RID: 17482
	[PublicizedFrom(EAccessModifier.Private)]
	public const int cCount = 9;

	// Token: 0x0400444B RID: 17483
	[PublicizedFrom(EAccessModifier.Private)]
	public Lighting[] lights = new Lighting[9];

	// Token: 0x02000B6F RID: 2927
	public enum Pos
	{
		// Token: 0x0400444D RID: 17485
		Middle,
		// Token: 0x0400444E RID: 17486
		X0Y0Z0,
		// Token: 0x0400444F RID: 17487
		X1Y0Z0,
		// Token: 0x04004450 RID: 17488
		X1Y0Z1,
		// Token: 0x04004451 RID: 17489
		X0Y0Z1,
		// Token: 0x04004452 RID: 17490
		X0Y1Z0,
		// Token: 0x04004453 RID: 17491
		X1Y1Z0,
		// Token: 0x04004454 RID: 17492
		X1Y1Z1,
		// Token: 0x04004455 RID: 17493
		X0Y1Z1
	}
}
