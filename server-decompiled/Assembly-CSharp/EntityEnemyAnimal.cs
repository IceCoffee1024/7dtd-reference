using System;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x020004B2 RID: 1202
[Preserve]
public class EntityEnemyAnimal : EntityEnemy
{
	// Token: 0x060025B6 RID: 9654 RVA: 0x000E5E5C File Offset: 0x000E405C
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void Awake()
	{
		base.Awake();
		if (this.ModelTransform)
		{
			this.animator = this.ModelTransform.GetComponentInChildren<Animator>();
		}
	}

	// Token: 0x060025B7 RID: 9655 RVA: 0x000D9F1B File Offset: 0x000D811B
	public override Color GetMapIconColor()
	{
		return new Color(1f, 0.8235294f, 0.34117648f);
	}

	// Token: 0x060025B8 RID: 9656 RVA: 0x000D9F31 File Offset: 0x000D8131
	[PublicizedFrom(EAccessModifier.Protected)]
	public override float getNextStepSoundDistance()
	{
		return 0.8f;
	}

	// Token: 0x060025B9 RID: 9657 RVA: 0x00010C96 File Offset: 0x0000EE96
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool isGameMessageOnDeath()
	{
		return false;
	}

	// Token: 0x060025BA RID: 9658 RVA: 0x000E5E84 File Offset: 0x000E4084
	public override bool CanDamageEntity(int _sourceEntityId)
	{
		Entity entity = this.world.GetEntity(_sourceEntityId);
		return !entity || entity.entityClass != this.entityClass;
	}

	// Token: 0x060025BB RID: 9659 RVA: 0x000E5EB8 File Offset: 0x000E40B8
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void updateTasks()
	{
		if (this.Electrocuted)
		{
			base.SetMoveForward(0f);
			if (this.animator)
			{
				this.animator.enabled = false;
			}
			return;
		}
		if (this.animator)
		{
			this.animator.enabled = true;
		}
		base.updateTasks();
	}

	// Token: 0x04001C0E RID: 7182
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public Animator animator;
}
