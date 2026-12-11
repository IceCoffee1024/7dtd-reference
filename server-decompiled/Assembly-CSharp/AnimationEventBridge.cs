using System;
using Audio;
using UnityEngine;

// Token: 0x020000B1 RID: 177
public class AnimationEventBridge : RootTransformRefEntity
{
	// Token: 0x17000048 RID: 72
	// (get) Token: 0x0600035B RID: 859 RVA: 0x000187A4 File Offset: 0x000169A4
	public EntityAlive entity
	{
		get
		{
			if (!this._entity && this.RootTransform)
			{
				this._entity = this.RootTransform.GetComponent<EntityAlive>();
			}
			return this._entity;
		}
	}

	// Token: 0x0600035C RID: 860 RVA: 0x000187D7 File Offset: 0x000169D7
	public void PlaySound(AnimationEvent ae)
	{
		this.playSound(ae.stringParameter, ae);
	}

	// Token: 0x0600035D RID: 861 RVA: 0x000187E8 File Offset: 0x000169E8
	public void playSound(string name, AnimationEvent ae = null)
	{
		if (this.entity != null)
		{
			EntityPlayer entityPlayer = this.entity as EntityPlayer;
			if (entityPlayer != null && entityPlayer.IsReloadCancelled())
			{
				return;
			}
			this.entity.PlayOneShot(name, false, true, false, ae, 1f);
		}
	}

	// Token: 0x0600035E RID: 862 RVA: 0x00018838 File Offset: 0x00016A38
	public void PlayWeaponSound(AnimationEvent ae)
	{
		EntityPlayer entityPlayer = this.entity as EntityPlayer;
		if (entityPlayer != null && entityPlayer.inventory.holdingItem.HoldType.Value == ae.intParameter)
		{
			this.playSound(ae.stringParameter, ae);
		}
	}

	// Token: 0x0600035F RID: 863 RVA: 0x0001887E File Offset: 0x00016A7E
	public void PlayLocalSound(string name)
	{
		this.playSound(name, null);
	}

	// Token: 0x06000360 RID: 864 RVA: 0x00018888 File Offset: 0x00016A88
	public void PlayStepSound(AnimationEvent _animEvent)
	{
		if (this.entity && _animEvent.animatorClipInfo.weight >= 0.3f)
		{
			float time = Time.time;
			if (time - this.lastTimeStepPlayed >= 0.1f)
			{
				this.lastTimeStepPlayed = time;
				float num = _animEvent.floatParameter;
				if (num == 0f)
				{
					num = 1f;
				}
				this.entity.PlayStepSound(num);
			}
		}
	}

	// Token: 0x06000361 RID: 865 RVA: 0x000188F4 File Offset: 0x00016AF4
	public void DeathImpactLight()
	{
		if (this.entity != null && this.entity.IsDead())
		{
			Manager.Play(this.entity, "impactbodylight", 1f, false);
		}
	}

	// Token: 0x06000362 RID: 866 RVA: 0x00018928 File Offset: 0x00016B28
	public void DeathImpactHeavy()
	{
		if (this.entity != null && this.entity.IsDead())
		{
			Manager.Play(this.entity, "impactbodyheavy", 1f, false);
		}
	}

	// Token: 0x06000363 RID: 867 RVA: 0x0001895C File Offset: 0x00016B5C
	public void HideHoldingItem()
	{
		EntityAlive entity = this.entity;
		if (entity && entity.emodel)
		{
			entity.ShowHoldingItem(false);
		}
	}

	// Token: 0x06000364 RID: 868 RVA: 0x0001898C File Offset: 0x00016B8C
	public void ShowHoldingItem()
	{
		EntityAlive entity = this.entity;
		if (entity && entity.emodel)
		{
			entity.ShowHoldingItem(true);
		}
	}

	// Token: 0x06000365 RID: 869 RVA: 0x000189BC File Offset: 0x00016BBC
	public void Hit()
	{
		Entity entity = this.entity;
		if (entity && entity.emodel && entity.emodel.avatarController)
		{
			entity.emodel.avatarController.SetAttackImpact();
		}
	}

	// Token: 0x06000366 RID: 870 RVA: 0x00018A08 File Offset: 0x00016C08
	public void ConsumeComplete()
	{
		EntityPlayerLocal entityPlayerLocal = this.entity as EntityPlayerLocal;
		if (entityPlayerLocal != null)
		{
			ItemClass holdingItem = entityPlayerLocal.inventory.holdingItem;
			for (int i = 0; i < holdingItem.Actions.Length; i++)
			{
				ItemActionEat itemActionEat = holdingItem.Actions[i] as ItemActionEat;
				if (itemActionEat != null && itemActionEat.PercentDone(entityPlayerLocal.inventory.holdingItemData.actionData[i]) > 0f)
				{
					itemActionEat.Completed(entityPlayerLocal.inventory.holdingItemData.actionData[i]);
					return;
				}
			}
		}
	}

	// Token: 0x06000367 RID: 871 RVA: 0x00018A9C File Offset: 0x00016C9C
	public void HeldEntityStress()
	{
		EntityPlayerLocal primaryPlayer = GameManager.Instance.World.GetPrimaryPlayer();
		if (primaryPlayer != null)
		{
			ItemClassHeldEntity itemClassHeldEntity = primaryPlayer.inventory.holdingItem as ItemClassHeldEntity;
			if (itemClassHeldEntity != null)
			{
				itemClassHeldEntity.PlayStressSound();
			}
		}
	}

	// Token: 0x06000368 RID: 872 RVA: 0x00018ADC File Offset: 0x00016CDC
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnEnable()
	{
		EntityAlive entity = this.entity;
		if (entity != null && entity.emodel != null)
		{
			entity.emodel.avatarController.SetCrouching(entity.IsCrouching);
			entity.SetVehiclePoseMode(entity.vehiclePoseMode);
		}
	}

	// Token: 0x040003CE RID: 974
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public EntityAlive _entity;

	// Token: 0x040003CF RID: 975
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public float lastTimeStepPlayed;
}
