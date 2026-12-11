using System;
using UnityEngine;

// Token: 0x020003DF RID: 991
public class TripWireController : MonoBehaviour
{
	// Token: 0x06001DF6 RID: 7670 RVA: 0x000027FC File Offset: 0x000009FC
	public void Init(DynamicProperties _properties)
	{
	}

	// Token: 0x06001DF7 RID: 7671 RVA: 0x000B64C8 File Offset: 0x000B46C8
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnTriggerEnter(Collider other)
	{
		this.checkIfTriggered(other);
	}

	// Token: 0x06001DF8 RID: 7672 RVA: 0x000B64C8 File Offset: 0x000B46C8
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnTriggerStay(Collider other)
	{
		this.checkIfTriggered(other);
	}

	// Token: 0x06001DF9 RID: 7673 RVA: 0x000B64D4 File Offset: 0x000B46D4
	[PublicizedFrom(EAccessModifier.Private)]
	public void checkIfTriggered(Collider other)
	{
		if (this.TileEntityParent == null || this.WireNode == null)
		{
			return;
		}
		EntityAlive entityAlive = other.transform.GetComponent<EntityAlive>();
		if (entityAlive == null)
		{
			entityAlive = other.transform.GetComponentInParent<EntityAlive>();
		}
		if (entityAlive == null)
		{
			entityAlive = other.transform.parent.GetComponentInChildren<EntityAlive>();
		}
		if (entityAlive == null)
		{
			entityAlive = other.transform.GetComponentInChildren<EntityAlive>();
		}
		if (entityAlive != null && entityAlive as EntityVehicle != null && !(entityAlive as EntityVehicle).HasDriver)
		{
			return;
		}
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer && this.TileEntityParent.IsPowered)
		{
			this.TileEntityChild.IsTriggered = true;
		}
	}

	// Token: 0x04001408 RID: 5128
	public TileEntityPoweredTrigger TileEntityParent;

	// Token: 0x04001409 RID: 5129
	public TileEntityPoweredTrigger TileEntityChild;

	// Token: 0x0400140A RID: 5130
	public IWireNode WireNode;
}
