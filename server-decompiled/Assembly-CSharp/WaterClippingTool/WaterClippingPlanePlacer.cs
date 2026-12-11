using System;
using UnityEngine;

namespace WaterClippingTool
{
	// Token: 0x02001697 RID: 5783
	public class WaterClippingPlanePlacer : MonoBehaviour
	{
		// Token: 0x0600B518 RID: 46360 RVA: 0x0043C9F9 File Offset: 0x0043ABF9
		public Plane GetPlane()
		{
			return new Plane(base.transform.forward, base.transform.position);
		}

		// Token: 0x040087A8 RID: 34728
		public static readonly Plane DisabledPlane = new Plane(Vector3.up, 1000f);

		// Token: 0x040087A9 RID: 34729
		public static readonly Vector4 DisabledPlaneVec = new Vector4(0f, 1f, 0f, 1000f);

		// Token: 0x040087AA RID: 34730
		public static readonly Vector3 DefaultModelOffset = new Vector3(1f, 0f, 1f);

		// Token: 0x040087AB RID: 34731
		public ShapeSettings liveSettings;
	}
}
