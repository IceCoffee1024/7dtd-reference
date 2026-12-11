using System;

namespace SharpEXR.AttributeTypes
{
	// Token: 0x02001745 RID: 5957
	public struct V2I
	{
		// Token: 0x0600B9C3 RID: 47555 RVA: 0x004491D2 File Offset: 0x004473D2
		public V2I(int v0, int v1)
		{
			this.V0 = v0;
			this.V1 = v1;
		}

		// Token: 0x0600B9C4 RID: 47556 RVA: 0x004491E2 File Offset: 0x004473E2
		public override string ToString()
		{
			return string.Format("{0}: {1}, {2}", base.GetType().Name, this.V0, this.V1);
		}

		// Token: 0x1700175B RID: 5979
		// (get) Token: 0x0600B9C5 RID: 47557 RVA: 0x00449219 File Offset: 0x00447419
		public int X
		{
			get
			{
				return this.V0;
			}
		}

		// Token: 0x1700175C RID: 5980
		// (get) Token: 0x0600B9C6 RID: 47558 RVA: 0x00449221 File Offset: 0x00447421
		public int Y
		{
			get
			{
				return this.V1;
			}
		}

		// Token: 0x04008AC1 RID: 35521
		public int V0;

		// Token: 0x04008AC2 RID: 35522
		public int V1;
	}
}
