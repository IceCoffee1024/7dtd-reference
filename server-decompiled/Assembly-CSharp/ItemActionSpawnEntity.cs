using System;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x020005D6 RID: 1494
[Preserve]
public class ItemActionSpawnEntity : ItemAction
{
	// Token: 0x060030D2 RID: 12498 RVA: 0x0013A58D File Offset: 0x0013878D
	public override ItemActionData CreateModifierData(ItemInventoryData _invData, int _indexInEntityOfAction)
	{
		return new ItemActionSpawnEntity.ItemActionDataSpawnEntity(_invData, _indexInEntityOfAction);
	}

	// Token: 0x060030D3 RID: 12499 RVA: 0x0013A598 File Offset: 0x00138798
	public override void ReadFrom(DynamicProperties _props)
	{
		base.ReadFrom(_props);
		this.animType = _props.GetInt("AnimType");
		this.animWait = _props.GetFloat("AnimWait");
		this.soundWarn = _props.GetString("SoundWarn");
		this.soundAttack = _props.GetString("SoundAttack");
		this.entityToSpawn = _props.GetString("Entity");
		_props.ParseVec("EntityOffset", ref this.entityOffset);
	}

	// Token: 0x060030D4 RID: 12500 RVA: 0x000027FC File Offset: 0x000009FC
	public override void StartHolding(ItemActionData _actionData)
	{
	}

	// Token: 0x060030D5 RID: 12501 RVA: 0x000027FC File Offset: 0x000009FC
	public override void StopHolding(ItemActionData _actionData)
	{
	}

	// Token: 0x060030D6 RID: 12502 RVA: 0x0013A614 File Offset: 0x00138814
	public override void OnHoldingUpdate(ItemActionData _actionData)
	{
		ItemActionSpawnEntity.ItemActionDataSpawnEntity itemActionDataSpawnEntity = (ItemActionSpawnEntity.ItemActionDataSpawnEntity)_actionData;
		itemActionDataSpawnEntity.stateTime += 0.05f;
		ItemActionSpawnEntity.ItemActionDataSpawnEntity.State state = itemActionDataSpawnEntity.state;
		if (state != ItemActionSpawnEntity.ItemActionDataSpawnEntity.State.Anim)
		{
			if (state != ItemActionSpawnEntity.ItemActionDataSpawnEntity.State.Spawn)
			{
				return;
			}
			this.Spawn(itemActionDataSpawnEntity);
			itemActionDataSpawnEntity.state = ItemActionSpawnEntity.ItemActionDataSpawnEntity.State.End;
			return;
		}
		else
		{
			if (itemActionDataSpawnEntity.stateTime < this.animWait)
			{
				return;
			}
			itemActionDataSpawnEntity.state = ItemActionSpawnEntity.ItemActionDataSpawnEntity.State.Spawn;
			return;
		}
	}

	// Token: 0x060030D7 RID: 12503 RVA: 0x0013A66F File Offset: 0x0013886F
	public override void CancelAction(ItemActionData _actionData)
	{
		((ItemActionSpawnEntity.ItemActionDataSpawnEntity)_actionData).state = ItemActionSpawnEntity.ItemActionDataSpawnEntity.State.None;
	}

	// Token: 0x060030D8 RID: 12504 RVA: 0x0013A680 File Offset: 0x00138880
	public override void ExecuteAction(ItemActionData _actionData, bool _bReleased)
	{
		EntityAlive holdingEntity = _actionData.invData.holdingEntity;
		if (!holdingEntity)
		{
			return;
		}
		ItemActionSpawnEntity.ItemActionDataSpawnEntity itemActionDataSpawnEntity = (ItemActionSpawnEntity.ItemActionDataSpawnEntity)_actionData;
		if (!_bReleased)
		{
			if (itemActionDataSpawnEntity.state == ItemActionSpawnEntity.ItemActionDataSpawnEntity.State.None)
			{
				itemActionDataSpawnEntity.state = ItemActionSpawnEntity.ItemActionDataSpawnEntity.State.Anim;
				itemActionDataSpawnEntity.stateTime = 0f;
				holdingEntity.StartAnimAction(this.animType + 3000);
				holdingEntity.PlayOneShot(this.soundWarn, false, false, false, null, 1f);
			}
			return;
		}
		itemActionDataSpawnEntity.state = ItemActionSpawnEntity.ItemActionDataSpawnEntity.State.None;
	}

	// Token: 0x060030D9 RID: 12505 RVA: 0x0013A6F5 File Offset: 0x001388F5
	public override bool IsActionRunning(ItemActionData _actionData)
	{
		return ((ItemActionSpawnEntity.ItemActionDataSpawnEntity)_actionData).state > ItemActionSpawnEntity.ItemActionDataSpawnEntity.State.None;
	}

	// Token: 0x060030DA RID: 12506 RVA: 0x0013A708 File Offset: 0x00138908
	[PublicizedFrom(EAccessModifier.Private)]
	public void Spawn(ItemActionData _actionData)
	{
		EntityAlive holdingEntity = _actionData.invData.holdingEntity;
		if (!holdingEntity)
		{
			return;
		}
		if (holdingEntity.IsAttackValid())
		{
			Vector3 vector = holdingEntity.getHeadPosition();
			vector += holdingEntity.qrotation * this.entityOffset;
			Entity entity = EntityFactory.CreateEntity(EntityClass.GetId(this.entityToSpawn), vector, new Vector3(0f, holdingEntity.rotation.y, 0f));
			entity.SetSpawnerSource(EnumSpawnerSource.StaticSpawner);
			GameManager.Instance.World.SpawnEntityInWorld(entity);
			EntityAlive entityAlive = entity as EntityAlive;
			if (entityAlive != null)
			{
				entityAlive.SetAttackTarget(holdingEntity.GetAttackTarget(), 600);
			}
			holdingEntity.PlayOneShot(this.soundAttack, false, false, false, null, 1f);
		}
	}

	// Token: 0x040025B8 RID: 9656
	[PublicizedFrom(EAccessModifier.Private)]
	public int animType;

	// Token: 0x040025B9 RID: 9657
	[PublicizedFrom(EAccessModifier.Private)]
	public float animWait;

	// Token: 0x040025BA RID: 9658
	[PublicizedFrom(EAccessModifier.Private)]
	public string soundWarn;

	// Token: 0x040025BB RID: 9659
	[PublicizedFrom(EAccessModifier.Private)]
	public string soundAttack;

	// Token: 0x040025BC RID: 9660
	[PublicizedFrom(EAccessModifier.Private)]
	public string entityToSpawn;

	// Token: 0x040025BD RID: 9661
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector3 entityOffset;

	// Token: 0x020005D7 RID: 1495
	[PublicizedFrom(EAccessModifier.Protected)]
	public class ItemActionDataSpawnEntity : ItemActionAttackData
	{
		// Token: 0x060030DB RID: 12507 RVA: 0x0012C2B0 File Offset: 0x0012A4B0
		public ItemActionDataSpawnEntity(ItemInventoryData _invData, int _indexInEntityOfAction)
			: base(_invData, _indexInEntityOfAction)
		{
		}

		// Token: 0x040025BE RID: 9662
		public ItemActionSpawnEntity.ItemActionDataSpawnEntity.State state;

		// Token: 0x040025BF RID: 9663
		public float stateTime;

		// Token: 0x020005D8 RID: 1496
		public enum State
		{
			// Token: 0x040025C1 RID: 9665
			None,
			// Token: 0x040025C2 RID: 9666
			Anim,
			// Token: 0x040025C3 RID: 9667
			Spawn,
			// Token: 0x040025C4 RID: 9668
			End
		}
	}
}
