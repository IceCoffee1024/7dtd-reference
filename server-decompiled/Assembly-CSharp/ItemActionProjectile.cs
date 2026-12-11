using System;
using UnityEngine.Scripting;

// Token: 0x020005C7 RID: 1479
[Preserve]
public class ItemActionProjectile : ItemActionAttack
{
	// Token: 0x0600304B RID: 12363 RVA: 0x00135128 File Offset: 0x00133328
	public override void ReadFrom(DynamicProperties _props)
	{
		base.ReadFrom(_props);
		this.Explosion = new ExplosionData(this.Properties, this.item.Effects);
		this.Properties.ParseFloat("FlyTime", ref this.FlyTime);
		this.Properties.ParseFloat("LifeTime", ref this.LifeTime);
		this.Properties.ParseFloat("DeadTime", ref this.DeadTime);
		this.Properties.ParseFloat("Velocity", ref this.Velocity);
		this.Gravity = -9.81f;
		this.Properties.ParseFloat("Gravity", ref this.Gravity);
		this.Properties.ParseFloat("CollisionRadius", ref this.collisionRadius);
	}

	// Token: 0x0600304C RID: 12364 RVA: 0x000027FC File Offset: 0x000009FC
	public override void ExecuteAction(ItemActionData _actionData, bool _bReleased)
	{
	}

	// Token: 0x0400252D RID: 9517
	public new ExplosionData Explosion;

	// Token: 0x0400252E RID: 9518
	public new float Velocity;

	// Token: 0x0400252F RID: 9519
	public new float FlyTime;

	// Token: 0x04002530 RID: 9520
	public new float LifeTime;

	// Token: 0x04002531 RID: 9521
	public float DeadTime;

	// Token: 0x04002532 RID: 9522
	public float Gravity;

	// Token: 0x04002533 RID: 9523
	public float collisionRadius;
}
