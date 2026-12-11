using System;
using Unity.Mathematics;

// Token: 0x02000CE5 RID: 3301
public struct GroundWaterBounds
{
	// Token: 0x17000A9B RID: 2715
	// (get) Token: 0x060064BF RID: 25791 RVA: 0x0027A9F5 File Offset: 0x00278BF5
	public bool IsGroundWater
	{
		get
		{
			return this.state > 0;
		}
	}

	// Token: 0x060064C0 RID: 25792 RVA: 0x0027AA00 File Offset: 0x00278C00
	public GroundWaterBounds(int _groundHeight, int _waterHeight)
	{
		this.state = 1;
		this.waterHeight = (byte)math.clamp(_waterHeight, 0, 255);
		this.bottom = (byte)math.clamp(_groundHeight, 0, (int)this.waterHeight);
	}

	// Token: 0x04004E9E RID: 20126
	[PublicizedFrom(EAccessModifier.Private)]
	public byte state;

	// Token: 0x04004E9F RID: 20127
	public byte waterHeight;

	// Token: 0x04004EA0 RID: 20128
	public byte bottom;
}
