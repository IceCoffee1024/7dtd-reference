using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

namespace UAI
{
	// Token: 0x020017F5 RID: 6133
	[Preserve]
	public class Context
	{
		// Token: 0x170017A0 RID: 6048
		// (get) Token: 0x0600BD63 RID: 48483 RVA: 0x00462204 File Offset: 0x00460404
		public List<string> AIPackages
		{
			get
			{
				return this.Self.AIPackages;
			}
		}

		// Token: 0x0600BD64 RID: 48484 RVA: 0x00462211 File Offset: 0x00460411
		public Context(EntityAlive _self)
		{
			this.Self = _self;
			this.World = GameManager.Instance.World;
			this.ConsiderationData = new ConsiderationData();
			this.ActionData = default(ActionData);
		}

		// Token: 0x04008DDE RID: 36318
		public EntityAlive Self;

		// Token: 0x04008DDF RID: 36319
		public World World;

		// Token: 0x04008DE0 RID: 36320
		public ConsiderationData ConsiderationData;

		// Token: 0x04008DE1 RID: 36321
		public ActionData ActionData;

		// Token: 0x04008DE2 RID: 36322
		public float updateTimer;
	}
}
