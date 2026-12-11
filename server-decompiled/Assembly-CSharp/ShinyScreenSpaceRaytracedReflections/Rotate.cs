using System;
using UnityEngine;

namespace ShinyScreenSpaceRaytracedReflections
{
	// Token: 0x02001656 RID: 5718
	public class Rotate : MonoBehaviour
	{
		// Token: 0x0600B33F RID: 45887 RVA: 0x0042FD62 File Offset: 0x0042DF62
		[PublicizedFrom(EAccessModifier.Private)]
		public void Update()
		{
			base.transform.Rotate(this.axis * (Time.deltaTime * this.speed));
		}

		// Token: 0x040086A9 RID: 34473
		public Vector3 axis = Vector3.up;

		// Token: 0x040086AA RID: 34474
		public float speed = 60f;
	}
}
