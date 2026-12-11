using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Scripting;

namespace UAI
{
	// Token: 0x020017F6 RID: 6134
	[Preserve]
	public class ConsiderationData
	{
		// Token: 0x0600BD65 RID: 48485 RVA: 0x00462247 File Offset: 0x00460447
		public ConsiderationData()
		{
			this.EntityTargets = new List<Entity>();
			this.WaypointTargets = new List<Vector3>();
		}

		// Token: 0x04008DE3 RID: 36323
		public List<Entity> EntityTargets;

		// Token: 0x04008DE4 RID: 36324
		public List<Vector3> WaypointTargets;
	}
}
