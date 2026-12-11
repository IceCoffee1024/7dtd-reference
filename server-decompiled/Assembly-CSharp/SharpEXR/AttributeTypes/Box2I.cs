using System;

namespace SharpEXR.AttributeTypes
{
	// Token: 0x0200173C RID: 5948
	public struct Box2I
	{
		// Token: 0x0600B9B1 RID: 47537 RVA: 0x00448E5B File Offset: 0x0044705B
		public Box2I(int xMin, int yMin, int xMax, int yMax)
		{
			this.XMin = xMin;
			this.YMin = yMin;
			this.XMax = xMax;
			this.YMax = yMax;
		}

		// Token: 0x0600B9B2 RID: 47538 RVA: 0x00448E7C File Offset: 0x0044707C
		public override string ToString()
		{
			return string.Format("{0}: ({1}, {2})-({3}, {4})", new object[]
			{
				base.GetType().Name,
				this.XMin,
				this.YMin,
				this.XMax,
				this.YMax
			});
		}

		// Token: 0x17001756 RID: 5974
		// (get) Token: 0x0600B9B3 RID: 47539 RVA: 0x00448EE9 File Offset: 0x004470E9
		public int Width
		{
			get
			{
				return this.XMax - this.XMin + 1;
			}
		}

		// Token: 0x17001757 RID: 5975
		// (get) Token: 0x0600B9B4 RID: 47540 RVA: 0x00448EFA File Offset: 0x004470FA
		public int Height
		{
			get
			{
				return this.YMax - this.YMin + 1;
			}
		}

		// Token: 0x04008AA2 RID: 35490
		public readonly int XMin;

		// Token: 0x04008AA3 RID: 35491
		public readonly int YMin;

		// Token: 0x04008AA4 RID: 35492
		public readonly int XMax;

		// Token: 0x04008AA5 RID: 35493
		public readonly int YMax;
	}
}
