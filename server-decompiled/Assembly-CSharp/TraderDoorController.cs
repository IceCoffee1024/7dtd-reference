using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000F3 RID: 243
public class TraderDoorController : MonoBehaviour
{
	// Token: 0x0600062C RID: 1580 RVA: 0x0002BB54 File Offset: 0x00029D54
	public static TraderDoorController AddTraderDoorController(Transform _doorTransform, GameObject go)
	{
		TraderDoorController.RemoveTraderDoorController(_doorTransform);
		TraderDoorController traderDoorController = go.AddComponent<TraderDoorController>();
		traderDoorController.doorTransform = _doorTransform;
		TraderDoorController.ControllerDictionary.Add(_doorTransform, traderDoorController);
		return traderDoorController;
	}

	// Token: 0x0600062D RID: 1581 RVA: 0x0002BB84 File Offset: 0x00029D84
	public static TraderDoorController GetTraderDoorController(Transform _doorTransform)
	{
		TraderDoorController traderDoorController;
		if (_doorTransform != null && TraderDoorController.ControllerDictionary.TryGetValue(_doorTransform, out traderDoorController))
		{
			return traderDoorController;
		}
		return null;
	}

	// Token: 0x0600062E RID: 1582 RVA: 0x0002BBA8 File Offset: 0x00029DA8
	public static void RemoveTraderDoorController(Transform _doorTransform)
	{
		TraderDoorController traderDoorController;
		if (_doorTransform == null || !TraderDoorController.ControllerDictionary.TryGetValue(_doorTransform, out traderDoorController))
		{
			return;
		}
		TraderDoorController.ControllerDictionary.Remove(_doorTransform);
		traderDoorController.ReleaseHornActivation();
		if (traderDoorController)
		{
			traderDoorController.doorTransform = null;
			traderDoorController.gameObject.SetActive(false);
			global::UnityEngine.Object.Destroy(traderDoorController.gameObject);
		}
	}

	// Token: 0x0600062F RID: 1583 RVA: 0x0002BC00 File Offset: 0x00029E00
	public static void OnWorldUnloaded()
	{
		foreach (TraderDoorController traderDoorController in TraderDoorController.ControllerDictionary.Values)
		{
			if (traderDoorController)
			{
				traderDoorController.doorTransform = null;
				global::UnityEngine.Object.Destroy(traderDoorController.gameObject);
			}
		}
		TraderDoorController.ControllerDictionary.Clear();
	}

	// Token: 0x06000630 RID: 1584 RVA: 0x0002BC74 File Offset: 0x00029E74
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnDisable()
	{
		this.ReleaseHornActivation();
	}

	// Token: 0x06000631 RID: 1585 RVA: 0x0002BC7C File Offset: 0x00029E7C
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnDestroy()
	{
		TraderDoorController traderDoorController;
		if (this.doorTransform != null && TraderDoorController.ControllerDictionary.TryGetValue(this.doorTransform, out traderDoorController) && traderDoorController == this)
		{
			TraderDoorController.ControllerDictionary.Remove(this.doorTransform);
		}
	}

	// Token: 0x06000632 RID: 1586 RVA: 0x0002BCBC File Offset: 0x00029EBC
	[PublicizedFrom(EAccessModifier.Private)]
	public void ReleaseHornActivation()
	{
		for (int i = 0; i < this.vehiclesInside.Count; i++)
		{
			EntityVehicle entityVehicle = this.vehiclesInside[i];
			if (entityVehicle)
			{
				entityVehicle.HornTriggerRemove(this);
			}
		}
		this.vehiclesInside.Clear();
	}

	// Token: 0x06000633 RID: 1587 RVA: 0x0002BD08 File Offset: 0x00029F08
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnTriggerEnter(Collider other)
	{
		EntityVehicle vehicleFromCollider = this.GetVehicleFromCollider(other);
		if (vehicleFromCollider != null)
		{
			if (!this.vehiclesInside.Contains(vehicleFromCollider))
			{
				this.vehiclesInside.Add(vehicleFromCollider);
			}
			vehicleFromCollider.HornTriggerEnter(this);
		}
	}

	// Token: 0x06000634 RID: 1588 RVA: 0x0002BD48 File Offset: 0x00029F48
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnTriggerExit(Collider other)
	{
		EntityVehicle vehicleFromCollider = this.GetVehicleFromCollider(other);
		if (vehicleFromCollider != null && vehicleFromCollider.HornTriggerExit(this))
		{
			this.vehiclesInside.Remove(vehicleFromCollider);
		}
	}

	// Token: 0x06000635 RID: 1589 RVA: 0x0002BD7C File Offset: 0x00029F7C
	[PublicizedFrom(EAccessModifier.Private)]
	public EntityVehicle GetVehicleFromCollider(Collider collider)
	{
		if (collider == null)
		{
			return null;
		}
		Transform transform = collider.transform;
		if (transform != null)
		{
			EntityVehicle entityVehicle = transform.GetComponent<EntityVehicle>();
			if (entityVehicle == null)
			{
				entityVehicle = transform.GetComponentInParent<EntityVehicle>();
			}
			if (entityVehicle == null && transform.parent != null)
			{
				entityVehicle = transform.parent.GetComponentInChildren<EntityVehicle>();
			}
			if (entityVehicle == null)
			{
				entityVehicle = transform.GetComponentInChildren<EntityVehicle>();
			}
			if (entityVehicle != null && entityVehicle.IsAlive())
			{
				return entityVehicle;
			}
		}
		return null;
	}

	// Token: 0x06000636 RID: 1590 RVA: 0x0002BE02 File Offset: 0x0002A002
	public bool CanActivate(EntityPlayer _player)
	{
		return this.OwnerDoor != null && this.OwnerDoor.CanHonkOpen(_player);
	}

	// Token: 0x06000637 RID: 1591 RVA: 0x0002BE1A File Offset: 0x0002A01A
	public void Activate(EntityPlayer _player)
	{
		if (!this.CanActivate(_player))
		{
			return;
		}
		this.Activate();
	}

	// Token: 0x06000638 RID: 1592 RVA: 0x0002BE2C File Offset: 0x0002A02C
	public void Activate()
	{
		TEFeatureLockable tefeatureLockable = null;
		this.OwnerDoor.TryGetSelfOrFeature<TEFeatureLockable>(out tefeatureLockable);
		if (tefeatureLockable != null && tefeatureLockable.IsLocked())
		{
			return;
		}
		this.OwnerDoor.SetOpen(!this.OwnerDoor.IsOpen(), true);
	}

	// Token: 0x040006DB RID: 1755
	public TEFeatureDoor OwnerDoor;

	// Token: 0x040006DC RID: 1756
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public static Dictionary<Transform, TraderDoorController> ControllerDictionary = new Dictionary<Transform, TraderDoorController>();

	// Token: 0x040006DD RID: 1757
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public Transform doorTransform;

	// Token: 0x040006DE RID: 1758
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public readonly List<EntityVehicle> vehiclesInside = new List<EntityVehicle>();
}
