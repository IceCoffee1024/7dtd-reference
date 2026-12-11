using System;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000499 RID: 1177
[Preserve]
public abstract class EntityContainerAbs : EntityItem
{
	// Token: 0x06002446 RID: 9286 RVA: 0x000DD734 File Offset: 0x000DB934
	public override void CopyPropertiesFromEntityClass()
	{
		base.CopyPropertiesFromEntityClass();
		EntityClass entityClass = EntityClass.list[this.entityClass];
		float num = 5f;
		entityClass.Properties.ParseFloat(EntityClass.PropTimeStayAfterDeath, ref num);
		this.timeStayAfterDeath = (int)(num * 20f);
	}

	// Token: 0x06002447 RID: 9287 RVA: 0x000DD77C File Offset: 0x000DB97C
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void Start()
	{
		base.Start();
		foreach (Collider collider in base.transform.GetComponentsInChildren<Collider>())
		{
			collider.gameObject.tag = "E_BP_Body";
			collider.gameObject.layer = 13;
			collider.enabled = true;
			collider.gameObject.AddMissingComponent<RootTransformRefEntity>().RootTransform = base.transform;
		}
		this.SetDead();
	}

	// Token: 0x06002448 RID: 9288 RVA: 0x000DD7EC File Offset: 0x000DB9EC
	public override void OnUpdateEntity()
	{
		base.OnUpdateEntity();
		using (this.pmEntityType.Auto())
		{
			if (!(SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer ? LockManager.Instance.IsLockedServer(this, 0) : LockManager.Instance.IsLockedByLocalPlayer(this, 0)))
			{
				if (this.bag.Touched && this.bag.IsEmpty())
				{
					this.removeBackpack("empty");
				}
				else if (this.deathUpdateTime >= this.timeStayAfterDeath - 1)
				{
					this.removeBackpack("old");
				}
				else
				{
					this.deathUpdateTime++;
					this.updatePosition();
					this.updateMarkers();
				}
			}
		}
	}

	// Token: 0x06002449 RID: 9289 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void updatePosition()
	{
	}

	// Token: 0x0600244A RID: 9290 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void updateMarkers()
	{
	}

	// Token: 0x0600244B RID: 9291 RVA: 0x000DD8B4 File Offset: 0x000DBAB4
	public override bool AllowActivationCommand(ReadOnlySpan<char> _commandName, EntityPlayerLocal _playerFocusing)
	{
		if (base.CommandIs(_commandName, "search"))
		{
			return this.bag != null;
		}
		return base.AllowActivationCommand(_commandName, _playerFocusing);
	}

	// Token: 0x0600244C RID: 9292 RVA: 0x000DD8D6 File Offset: 0x000DBAD6
	[PublicizedFrom(EAccessModifier.Protected)]
	public void removeBackpack(string reason)
	{
		this.deathUpdateTime = this.timeStayAfterDeath;
		this.onBackpackRemoved(reason);
		this.bRemoved = true;
		this.MarkToUnload();
	}

	// Token: 0x0600244D RID: 9293 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void onBackpackRemoved(string reason)
	{
	}

	// Token: 0x0600244E RID: 9294 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void createMesh()
	{
	}

	// Token: 0x0600244F RID: 9295 RVA: 0x000DD8F8 File Offset: 0x000DBAF8
	public override bool IsMarkedForUnload()
	{
		return base.IsMarkedForUnload() && this.bRemoved;
	}

	// Token: 0x06002450 RID: 9296 RVA: 0x000DD90A File Offset: 0x000DBB0A
	public override void OnUnlockedServer(int _unlockingPlayerId, ushort _channel)
	{
		if (this.bag.IsEmpty())
		{
			this.KillLootContainer();
		}
	}

	// Token: 0x06002451 RID: 9297 RVA: 0x000DD91F File Offset: 0x000DBB1F
	[PublicizedFrom(EAccessModifier.Protected)]
	public EntityContainerAbs()
	{
	}

	// Token: 0x04001AF0 RID: 6896
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public int deathUpdateTime;

	// Token: 0x04001AF1 RID: 6897
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public int timeStayAfterDeath;

	// Token: 0x04001AF2 RID: 6898
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public bool bRemoved;

	// Token: 0x04001AF3 RID: 6899
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public ProfilerMarker pmEntityType;
}
