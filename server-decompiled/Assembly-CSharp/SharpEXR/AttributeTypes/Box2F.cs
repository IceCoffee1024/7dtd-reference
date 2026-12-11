using System;

namespace SharpEXR.AttributeTypes
{
	// Token: 0x0200173B RID: 5947
	public struct Box2F
	{
		// Token: 0x0600B9AD RID: 47533 RVA: 0x00448DA3 File Offset: 0x00446FA3
		public Box2F(float xMin, float yMin, float xMax, float yMax)
		{
			this.XMin = xMin;
			this.YMin = yMin;
			this.XMax = xMax;
			this.YMax = yMax;
		}

		// Token: 0x0600B9AE RID: 47534 RVA: 0x00448DC4 File Offset: 0x00446FC4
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

		// Token: 0x17001754 RID: 5972
		// (get) Token: 0x0600B9AF RID: 47535 RVA: 0x00448E31 File Offset: 0x00447031
		public float Width
		{
			get
			{
				return this.XMax - this.XMin + 1f;
			}
		}

		// Token: 0x17001755 RID: 5973
		// (get) Token: 0x0600B9B0 RID: 47536 RVA: 0x00448E46 File Offset: 0x00447046
		public float Height
		{
			get
			{
				return this.YMax - this.YMin + 1f;
			}
		}

		// Token: 0x04008A9E RID: 35486
		public readonly float XMin;

		// Token: 0x04008A9F RID: 35487
		public readonly float YMin;

		// Token: 0x04008AA0 RID: 35488
		public readonly float XMax;

		// Token: 0x04008AA1 RID: 35489
		public readonly float YMax;
	}
}
