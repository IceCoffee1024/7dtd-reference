using System;
using UnityEngine;

// Token: 0x0200050A RID: 1290
public class ColliderHitCallForward : MonoBehaviour
{
	// Token: 0x06002A27 RID: 10791 RVA: 0x00108BAF File Offset: 0x00106DAF
	public void OnControllerColliderHit(ControllerColliderHit hit)
	{
		if (this.Entity != null)
		{
			this.Entity.OnControllerColliderHit(hit);
		}
	}

	// Token: 0x0400200C RID: 8204
	public Entity Entity;
}
