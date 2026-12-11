using System;
using UnityEngine;

// Token: 0x020004B1 RID: 1201
public abstract class EntityEnemy : EntityAlive
{
	// Token: 0x060025AA RID: 9642 RVA: 0x000DF480 File Offset: 0x000DD680
	public override void Init(int _entityClass, EntityInstanceAssets _assets, EModelInstanceAssets _eModelAssets)
	{
		base.Init(_entityClass, _assets, _eModelAssets);
	}

	// Token: 0x060025AB RID: 9643 RVA: 0x000E5DA3 File Offset: 0x000E3FA3
	public override void PostInit()
	{
		base.PostInit();
		if (!this.isEntityRemote)
		{
			this.IsBloodMoon = this.world.aiDirector.BloodMoonComponent.BloodMoonActive;
		}
	}

	// Token: 0x060025AC RID: 9644 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool IsDrawMapIcon()
	{
		return true;
	}

	// Token: 0x060025AD RID: 9645 RVA: 0x000E5DCE File Offset: 0x000E3FCE
	public override Vector3 GetMapIconScale()
	{
		return new Vector3(0.75f, 0.75f, 1f);
	}

	// Token: 0x060025AE RID: 9646 RVA: 0x000E5DE4 File Offset: 0x000E3FE4
	public override bool IsSavedToFile()
	{
		return (base.GetSpawnerSource() != EnumSpawnerSource.Dynamic || this.IsDead()) && base.IsSavedToFile();
	}

	// Token: 0x060025AF RID: 9647 RVA: 0x000E5DFF File Offset: 0x000E3FFF
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool canDespawn()
	{
		return (!this.IsHordeZombie || this.world.GetPlayers().Count == 0) && base.canDespawn();
	}

	// Token: 0x060025B0 RID: 9648 RVA: 0x00010C96 File Offset: 0x0000EE96
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool isRadiationSensitive()
	{
		return false;
	}

	// Token: 0x060025B1 RID: 9649 RVA: 0x0001FF61 File Offset: 0x0001E161
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool isDetailedHeadBodyColliders()
	{
		return true;
	}

	// Token: 0x060025B2 RID: 9650 RVA: 0x00010C96 File Offset: 0x0000EE96
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool isGameMessageOnDeath()
	{
		return false;
	}

	// Token: 0x060025B3 RID: 9651 RVA: 0x000E5E23 File Offset: 0x000E4023
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void OnEntityTargeted(EntityAlive target)
	{
		base.OnEntityTargeted(target);
		if (!this.isEntityRemote && base.GetSpawnerSource() != EnumSpawnerSource.Dynamic && target is EntityPlayer)
		{
			this.world.aiDirector.NotifyIntentToAttack(this, target as EntityPlayer);
		}
	}

	// Token: 0x060025B4 RID: 9652 RVA: 0x000D9F38 File Offset: 0x000D8138
	public override int DamageEntity(DamageSource _damageSource, int _strength, bool _criticalHit, float _impulseScale)
	{
		return base.DamageEntity(_damageSource, _strength, _criticalHit, _impulseScale);
	}

	// Token: 0x060025B5 RID: 9653 RVA: 0x000DB59C File Offset: 0x000D979C
	[PublicizedFrom(EAccessModifier.Protected)]
	public EntityEnemy()
	{
	}

	// Token: 0x04001C0D RID: 7181
	public bool IsHordeZombie;
}
