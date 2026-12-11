using System;

namespace SharpEXR.AttributeTypes
{
	// Token: 0x02001744 RID: 5956
	public struct V2F
	{
		// Token: 0x0600B9BF RID: 47551 RVA: 0x0044917B File Offset: 0x0044737B
		public V2F(float v0, float v1)
		{
			this.V0 = v0;
			this.V1 = v1;
		}

		// Token: 0x0600B9C0 RID: 47552 RVA: 0x0044918B File Offset: 0x0044738B
		public override string ToString()
		{
			return string.Format("{0}: {1}, {2}", base.GetType().Name, this.V0, this.V1);
		}

		// Token: 0x17001759 RID: 5977
		// (get) Token: 0x0600B9C1 RID: 47553 RVA: 0x004491C2 File Offset: 0x004473C2
		public float X
		{
			get
			{
				return this.V0;
			}
		}

		// Token: 0x1700175A RID: 5978
		// (get) Token: 0x0600B9C2 RID: 47554 RVA: 0x004491CA File Offset: 0x004473CA
		public float Y
		{
			get
			{
				return this.V1;
			}
		}

		// Token: 0x04008ABF RID: 35519
		public float V0;

		// Token: 0x04008AC0 RID: 35520
		public float V1;
	}
}
