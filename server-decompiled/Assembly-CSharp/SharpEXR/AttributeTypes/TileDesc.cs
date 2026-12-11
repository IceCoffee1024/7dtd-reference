using System;

namespace SharpEXR.AttributeTypes
{
	// Token: 0x02001742 RID: 5954
	public struct TileDesc
	{
		// Token: 0x0600B9BC RID: 47548 RVA: 0x004490FC File Offset: 0x004472FC
		public TileDesc(uint xSize, uint ySize, byte mode)
		{
			this.XSize = xSize;
			this.YSize = ySize;
			int num = (mode & 240) >> 4;
			int num2 = (int)(mode & 15);
			this.RoundingMode = (RoundingMode)num;
			this.LevelMode = (LevelMode)num2;
		}

		// Token: 0x0600B9BD RID: 47549 RVA: 0x00449134 File Offset: 0x00447334
		public override string ToString()
		{
			return string.Format("{0}: XSize={1}, YSize={2}", base.GetType().Name, this.XSize, this.YSize);
		}

		// Token: 0x04008AB9 RID: 35513
		public readonly uint XSize;

		// Token: 0x04008ABA RID: 35514
		public readonly uint YSize;

		// Token: 0x04008ABB RID: 35515
		public readonly LevelMode LevelMode;

		// Token: 0x04008ABC RID: 35516
		public readonly RoundingMode RoundingMode;
	}
}
