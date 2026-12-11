using System;
using UnityEngine;

// Token: 0x0200050B RID: 1291
public class CollisionCallForward : MonoBehaviour
{
	// Token: 0x06002A29 RID: 10793 RVA: 0x00108BCB File Offset: 0x00106DCB
	public void OnCollisionEnter(Collision collision)
	{
		if (this.Entity != null)
		{
			this.Entity.OnCollisionForward(base.transform, collision, false);
		}
	}

	// Token: 0x06002A2A RID: 10794 RVA: 0x00108BEE File Offset: 0x00106DEE
	public void OnCollisionStay(Collision collision)
	{
		if (this.Entity != null)
		{
			this.Entity.OnCollisionForward(base.transform, collision, true);
		}
	}

	// Token: 0x06002A2B RID: 10795 RVA: 0x00108C14 File Offset: 0x00106E14
	public static Entity FindEntity(Transform _t)
	{
		Entity component = _t.GetComponent<Entity>();
		if (component)
		{
			return component;
		}
		CollisionCallForward componentInParent = _t.GetComponentInParent<CollisionCallForward>();
		if (componentInParent)
		{
			return componentInParent.Entity;
		}
		return null;
	}

	// Token: 0x0400200D RID: 8205
	public Entity Entity;
}
