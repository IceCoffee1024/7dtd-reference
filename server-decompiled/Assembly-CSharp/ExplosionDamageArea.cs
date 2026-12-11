using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200054E RID: 1358
public class ExplosionDamageArea : MonoBehaviour
{
	// Token: 0x06002C5E RID: 11358 RVA: 0x00119799 File Offset: 0x00117999
	[PublicizedFrom(EAccessModifier.Private)]
	public void Awake()
	{
		if (!SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			base.enabled = false;
		}
	}

	// Token: 0x06002C5F RID: 11359 RVA: 0x001197B0 File Offset: 0x001179B0
	[PublicizedFrom(EAccessModifier.Private)]
	public Entity getEntityFromCollider(Collider col)
	{
		Transform transform = col.transform;
		if (!transform.tag.StartsWith("E_") && !transform.CompareTag("Item"))
		{
			return null;
		}
		if (transform.CompareTag("Item"))
		{
			return null;
		}
		Transform transform2 = null;
		if (transform.tag.StartsWith("E_BP_"))
		{
			transform2 = GameUtils.GetHitRootTransform(transform.tag, transform);
		}
		EntityAlive entityAlive = ((transform2 != null) ? transform2.GetComponent<EntityAlive>() : null);
		if (entityAlive == null || entityAlive.IsDead())
		{
			return null;
		}
		return entityAlive;
	}

	// Token: 0x06002C60 RID: 11360 RVA: 0x0011983C File Offset: 0x00117A3C
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnTriggerEnter(Collider other)
	{
		EntityAlive entityAlive = this.getEntityFromCollider(other) as EntityAlive;
		if (entityAlive == null)
		{
			return;
		}
		if (this.BuffActions != null)
		{
			for (int i = 0; i < this.BuffActions.Count; i++)
			{
				entityAlive.Buffs.AddBuff(this.BuffActions[i], this.InitiatorEntityId, entityAlive.isEntityRemote, false, -1f, null);
			}
		}
	}

	// Token: 0x04002220 RID: 8736
	public List<string> BuffActions;

	// Token: 0x04002221 RID: 8737
	public int InitiatorEntityId = -1;
}
