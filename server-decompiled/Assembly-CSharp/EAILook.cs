using System;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x0200044B RID: 1099
[Preserve]
public class EAILook : EAIBase
{
	// Token: 0x06002171 RID: 8561 RVA: 0x000C9AE9 File Offset: 0x000C7CE9
	public EAILook()
	{
		this.MutexBits = 1;
	}

	// Token: 0x06002172 RID: 8562 RVA: 0x000C9AF8 File Offset: 0x000C7CF8
	public override bool CanExecute()
	{
		return this.manager.lookTime > 0f && !this.theEntity.Jumping;
	}

	// Token: 0x06002173 RID: 8563 RVA: 0x000C9B1C File Offset: 0x000C7D1C
	public override void Start()
	{
		this.waitTicks = (int)(this.manager.lookTime * 20f);
		this.manager.lookTime = 0f;
		this.theEntity.GetEntitySenses().Clear();
		this.lookAtTicks = 0;
		this.turnTicks = 0;
		this.theEntity.moveHelper.Stop();
	}

	// Token: 0x06002174 RID: 8564 RVA: 0x000C9B80 File Offset: 0x000C7D80
	public override bool Continue()
	{
		if (this.theEntity.bodyDamage.CurrentStun != EnumEntityStunType.None)
		{
			return false;
		}
		int num;
		if (this.theEntity.IsAlert)
		{
			this.waitTicks--;
			this.lookAtTicks -= 2;
			num = this.turnTicks - 1;
			this.turnTicks = num;
			if (num <= 0)
			{
				this.turnTicks = 14;
				this.theEntity.SeekYaw(this.theEntity.rotation.y + (base.RandomFloat * 120f - 60f), 0f, 35f);
			}
		}
		num = this.waitTicks - 1;
		this.waitTicks = num;
		if (num <= 0)
		{
			return false;
		}
		num = this.lookAtTicks - 1;
		this.lookAtTicks = num;
		if (num <= 0)
		{
			this.lookAtTicks = 40;
			Vector3 headPosition = this.theEntity.getHeadPosition();
			Vector3 vector = this.theEntity.GetForwardVector() * 20f;
			vector = Quaternion.Euler(base.RandomFloat * 60f - 30f, base.RandomFloat * 120f - 60f, 0f) * vector;
			this.theEntity.SetLookPosition(headPosition + vector);
		}
		return true;
	}

	// Token: 0x06002175 RID: 8565 RVA: 0x000C9CBB File Offset: 0x000C7EBB
	public override void Reset()
	{
		this.theEntity.SetLookPosition(Vector3.zero);
	}

	// Token: 0x06002176 RID: 8566 RVA: 0x000C9CCD File Offset: 0x000C7ECD
	public override string ToString()
	{
		return string.Format("{0}, wait {1}", base.ToString(), ((float)this.waitTicks / 20f).ToCultureInvariantString());
	}

	// Token: 0x0400170C RID: 5900
	[PublicizedFrom(EAccessModifier.Private)]
	public int waitTicks;

	// Token: 0x0400170D RID: 5901
	[PublicizedFrom(EAccessModifier.Private)]
	public int lookAtTicks;

	// Token: 0x0400170E RID: 5902
	[PublicizedFrom(EAccessModifier.Private)]
	public int turnTicks;
}
