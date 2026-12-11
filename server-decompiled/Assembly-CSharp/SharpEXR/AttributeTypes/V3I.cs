using System;

namespace SharpEXR.AttributeTypes
{
	// Token: 0x02001747 RID: 5959
	public struct V3I
	{
		// Token: 0x0600B9CC RID: 47564 RVA: 0x004492B7 File Offset: 0x004474B7
		public V3I(int v0, int v1, int v2)
		{
			this.V0 = v0;
			this.V1 = v1;
			this.V2 = v2;
		}

		// Token: 0x0600B9CD RID: 47565 RVA: 0x004492D0 File Offset: 0x004474D0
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

		// Token: 0x17001760 RID: 5984
		// (get) Token: 0x0600B9CE RID: 47566 RVA: 0x0044932F File Offset: 0x0044752F
		public int X
		{
			get
			{
				return this.V0;
			}
		}

		// Token: 0x17001761 RID: 5985
		// (get) Token: 0x0600B9CF RID: 47567 RVA: 0x00449337 File Offset: 0x00447537
		public int Y
		{
			get
			{
				return this.V1;
			}
		}

		// Token: 0x17001762 RID: 5986
		// (get) Token: 0x0600B9D0 RID: 47568 RVA: 0x0044933F File Offset: 0x0044753F
		public int Z
		{
			get
			{
				return this.V2;
			}
		}

		// Token: 0x04008AC6 RID: 35526
		public int V0;

		// Token: 0x04008AC7 RID: 35527
		public int V1;

		// Token: 0x04008AC8 RID: 35528
		public int V2;
	}
}
