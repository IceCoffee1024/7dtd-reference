using System;
using UnityEngine;

namespace KinematicCharacterController
{
	// Token: 0x02001DDC RID: 7644
	public struct OverlapResult
	{
		// Token: 0x0600E13D RID: 57661 RVA: 0x00502F4F File Offset: 0x0050114F
		public OverlapResult(Vector3 normal, Collider collider)
		{
			this.Normal = normal;
			this.Collider = collider;
		}

		// Token: 0x0400AA61 RID: 43617
		public Vector3 Normal;

		// Token: 0x0400AA62 RID: 43618
		public Collider Collider;
	}
}
