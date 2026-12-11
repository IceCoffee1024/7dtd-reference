using System;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x020004FE RID: 1278
[Preserve]
public class EntityZombieDog : EntityEnemyAnimal
{
	// Token: 0x060029A9 RID: 10665 RVA: 0x00106C28 File Offset: 0x00104E28
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void Awake()
	{
		base.Awake();
		Transform transform = base.transform.Find("Graphics/BlobShadowProjector");
		if (transform)
		{
			transform.gameObject.SetActive(false);
		}
	}

	// Token: 0x060029AA RID: 10666 RVA: 0x00106C60 File Offset: 0x00104E60
	public override void Init(int _entityClass, EntityInstanceAssets _assets, EModelInstanceAssets _eModelAssets)
	{
		base.Init(_entityClass, _assets, _eModelAssets);
		this.timeToDie = this.world.worldTime + 1800UL + (ulong)(22000f * this.rand.RandomFloat);
	}

	// Token: 0x060029AB RID: 10667 RVA: 0x00106C96 File Offset: 0x00104E96
	public override void OnUpdateLive()
	{
		base.OnUpdateLive();
		if (this.world.worldTime >= this.timeToDie && !this.isEntityRemote)
		{
			this.Kill(DamageResponse.New(true));
		}
	}

	// Token: 0x060029AC RID: 10668 RVA: 0x0001FF61 File Offset: 0x0001E161
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool isDetailedHeadBodyColliders()
	{
		return true;
	}

	// Token: 0x060029AD RID: 10669 RVA: 0x00106CC5 File Offset: 0x00104EC5
	[PublicizedFrom(EAccessModifier.Protected)]
	public override int GetMaxAttackTime()
	{
		return 30;
	}

	// Token: 0x060029AE RID: 10670 RVA: 0x00106CC9 File Offset: 0x00104EC9
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void OnEntityTargeted(EntityAlive target)
	{
		base.OnEntityTargeted(target);
	}

	// Token: 0x04001FB3 RID: 8115
	public ulong timeToDie;
}
