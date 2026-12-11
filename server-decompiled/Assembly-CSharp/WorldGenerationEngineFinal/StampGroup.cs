using System;
using System.Collections.Generic;

namespace WorldGenerationEngineFinal
{
	// Token: 0x02001793 RID: 6035
	public class StampGroup
	{
		// Token: 0x0600BB2F RID: 47919 RVA: 0x0045191B File Offset: 0x0044FB1B
		public StampGroup(string _name)
		{
			this.Name = _name;
			this.Stamps = new List<Stamp>();
		}

		// Token: 0x04008BD6 RID: 35798
		public string Name;

		// Token: 0x04008BD7 RID: 35799
		public List<Stamp> Stamps;
	}
}
