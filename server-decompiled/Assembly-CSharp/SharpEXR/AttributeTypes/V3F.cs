using System;

namespace SharpEXR.AttributeTypes
{
	// Token: 0x02001746 RID: 5958
	public struct V3F
	{
		// Token: 0x0600B9C7 RID: 47559 RVA: 0x00449229 File Offset: 0x00447429
		public V3F(float v0, float v1, float v2)
		{
			this.V0 = v0;
			this.V1 = v1;
			this.V2 = v2;
		}

		// Token: 0x0600B9C8 RID: 47560 RVA: 0x00449240 File Offset: 0x00447440
		public override string ToString()
		{
			return string.Format("{0}: {1}, {2}, {3}", new object[]
			{
				base.GetType().Name,
				this.V0,
				this.V1,
				this.V2
			});
		}

		// Token: 0x1700175D RID: 5981
		// (get) Token: 0x0600B9C9 RID: 47561 RVA: 0x0044929F File Offset: 0x0044749F
		public float X
		{
			get
			{
				return this.V0;
			}
		}

		// Token: 0x1700175E RID: 5982
		// (get) Token: 0x0600B9CA RID: 47562 RVA: 0x004492A7 File Offset: 0x004474A7
		public float Y
		{
			get
			{
				return this.V1;
			}
		}

		// Token: 0x1700175F RID: 5983
		// (get) Token: 0x0600B9CB RID: 47563 RVA: 0x004492AF File Offset: 0x004474AF
		public float Z
		{
			get
			{
				return this.V2;
			}
		}

		// Token: 0x04008AC3 RID: 35523
		public float V0;

		// Token: 0x04008AC4 RID: 35524
		public float V1;

		// Token: 0x04008AC5 RID: 35525
		public float V2;
	}
}
