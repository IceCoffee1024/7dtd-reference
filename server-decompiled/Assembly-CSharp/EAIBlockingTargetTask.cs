using System;
using UnityEngine.Scripting;

// Token: 0x02000438 RID: 1080
[Preserve]
public class EAIBlockingTargetTask : EAIBase
{
	// Token: 0x06002108 RID: 8456 RVA: 0x000C7658 File Offset: 0x000C5858
	public override void Init(EntityAlive _theEntity)
	{
		base.Init(_theEntity);
		this.MutexBits = 1;
	}

	// Token: 0x06002109 RID: 8457 RVA: 0x000C77FA File Offset: 0x000C59FA
	public override bool CanExecute()
	{
		return this.canExecute;
	}

	// Token: 0x0600210A RID: 8458 RVA: 0x000C77FA File Offset: 0x000C59FA
	public override bool Continue()
	{
		return this.canExecute;
	}

	// Token: 0x040016B8 RID: 5816
	public bool canExecute;
}
