using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000454 RID: 1108
[Preserve]
public class EAIRunawayFromEntity : EAIRunAway
{
	// Token: 0x060021B8 RID: 8632 RVA: 0x000C7658 File Offset: 0x000C5858
	public override void Init(EntityAlive _theEntity)
	{
		base.Init(_theEntity);
		this.MutexBits = 1;
	}

	// Token: 0x060021B9 RID: 8633 RVA: 0x000CC244 File Offset: 0x000CA444
	public override void SetData(Dictionary<string, string> data)
	{
		base.SetData(data);
		string text;
		if (data.TryGetValue("flags", out text))
		{
			EntityClass.ParseEntityFlags(text, ref this.flags);
		}
		if (data.TryGetValue("safeFlags", out text))
		{
			EntityClass.ParseEntityFlags(text, ref this.safeFlags);
		}
		base.GetData(data, "safeDistance", ref this.safeDistance);
		base.GetData(data, "dangerDistance", ref this.dangerDistance);
	}

	// Token: 0x060021BA RID: 8634 RVA: 0x000CC2B2 File Offset: 0x000CA4B2
	public override bool CanExecute()
	{
		this.FindEnemy();
		return this.enemy && base.CanExecute();
	}

	// Token: 0x060021BB RID: 8635 RVA: 0x000CC2D0 File Offset: 0x000CA4D0
	public void FindEnemy()
	{
		this.enemy = null;
		if (this.theEntity.noisePlayer && this.theEntity.noisePlayerVolume >= 8f)
		{
			this.enemy = this.theEntity.noisePlayer;
			return;
		}
		float num = Utils.FastMin(this.theEntity.GetSeeDistance(), this.safeDistance) * 0.8f;
		this.theEntity.world.GetEntitiesAround(EntityFlags.None, this.safeFlags, this.theEntity.position, num, EAIRunawayFromEntity.entityList);
		float num2 = float.MaxValue;
		for (int i = 0; i < EAIRunawayFromEntity.entityList.Count; i++)
		{
			Entity entity = EAIRunawayFromEntity.entityList[i];
			if ((entity.entityFlags & this.flags) != EntityFlags.None)
			{
				EntityPlayer entityPlayer = entity as EntityPlayer;
				if (entityPlayer != null)
				{
					float seeDistance = this.manager.GetSeeDistance(entityPlayer);
					float num3 = seeDistance * seeDistance;
					if (num3 < num2 && this.theEntity.CanSee(entityPlayer) && this.theEntity.CanSeeStealth(seeDistance, entityPlayer.Stealth.lightLevel) && !entityPlayer.IsIgnoredByAI())
					{
						num2 = num3;
						this.enemy = entityPlayer;
					}
				}
				else
				{
					EntityAlive entityAlive = entity as EntityAlive;
					if (entityAlive != null)
					{
						float distanceSq = this.theEntity.GetDistanceSq(entityAlive);
						if (distanceSq < num2 && (distanceSq <= this.dangerDistance * this.dangerDistance || (this.theEntity.CanSee(entityAlive) && !entityAlive.IsIgnoredByAI())))
						{
							num2 = distanceSq;
							this.enemy = entityAlive;
						}
					}
				}
			}
		}
	}

	// Token: 0x060021BC RID: 8636 RVA: 0x000CC45F File Offset: 0x000CA65F
	public override bool Continue()
	{
		return this.theEntity.GetDistanceSq(this.enemy) < this.safeDistance * this.safeDistance && base.Continue();
	}

	// Token: 0x060021BD RID: 8637 RVA: 0x000CC489 File Offset: 0x000CA689
	public override void Update()
	{
		base.Update();
		this.theEntity.navigator.setMoveSpeed(this.theEntity.IsSwimming() ? this.theEntity.GetMoveSpeed() : this.theEntity.GetMoveSpeedPanic());
	}

	// Token: 0x060021BE RID: 8638 RVA: 0x000CC4C6 File Offset: 0x000CA6C6
	[PublicizedFrom(EAccessModifier.Protected)]
	public override Vector3 GetFleeFromPos()
	{
		return this.enemy.position;
	}

	// Token: 0x04001759 RID: 5977
	[PublicizedFrom(EAccessModifier.Private)]
	public const int cRunNoiseVolume = 8;

	// Token: 0x0400175A RID: 5978
	[PublicizedFrom(EAccessModifier.Private)]
	public EntityFlags flags;

	// Token: 0x0400175B RID: 5979
	[PublicizedFrom(EAccessModifier.Private)]
	public EntityFlags safeFlags;

	// Token: 0x0400175C RID: 5980
	[PublicizedFrom(EAccessModifier.Private)]
	public float safeDistance = 38f;

	// Token: 0x0400175D RID: 5981
	[PublicizedFrom(EAccessModifier.Private)]
	public float dangerDistance = 4.5f;

	// Token: 0x0400175E RID: 5982
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly List<Entity> entityList = new List<Entity>();
}
