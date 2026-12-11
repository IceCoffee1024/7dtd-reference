using System;

namespace SharpEXR.AttributeTypes
{
	// Token: 0x0200173D RID: 5949
	public struct Chromaticities
	{
		// Token: 0x0600B9B5 RID: 47541 RVA: 0x00448F0B File Offset: 0x0044710B
		public Chromaticities(float redX, float redY, float greenX, float greenY, float blueX, float blueY, float whiteX, float whiteY)
		{
			this.RedX = redX;
			this.RedY = redY;
			this.GreenX = greenX;
			this.GreenY = greenY;
			this.BlueX = blueX;
			this.BlueY = blueY;
			this.WhiteX = whiteX;
			this.WhiteY = whiteY;
		}

		// Token: 0x04008AA6 RID: 35494
		public readonly float RedX;

		// Token: 0x04008AA7 RID: 35495
		public readonly float RedY;

		// Token: 0x04008AA8 RID: 35496
		public readonly float GreenX;

		// Token: 0x04008AA9 RID: 35497
		public readonly float GreenY;

		// Token: 0x04008AAA RID: 35498
		public readonly float BlueX;

		// Token: 0x04008AAB RID: 35499
		public readonly float BlueY;

		// Token: 0x04008AAC RID: 35500
		public readonly float WhiteX;

		// Token: 0x04008AAD RID: 35501
		public readonly float WhiteY;
	}
}
