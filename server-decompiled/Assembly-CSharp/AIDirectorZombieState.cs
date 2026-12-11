using System;
using UnityEngine.Scripting;

// Token: 0x02000422 RID: 1058
[Preserve]
public class AIDirectorZombieState : IMemoryPoolableObject
{
	// Token: 0x0600209D RID: 8349 RVA: 0x000C4DA7 File Offset: 0x000C2FA7
	public AIDirectorZombieState Construct(EntityEnemy zombie)
	{
		this.m_zombie = zombie;
		return this;
	}

	// Token: 0x0600209E RID: 8350 RVA: 0x000C4DB1 File Offset: 0x000C2FB1
	public void Reset()
	{
		this.m_zombie = null;
	}

	// Token: 0x0600209F RID: 8351 RVA: 0x000027FC File Offset: 0x000009FC
	public void Cleanup()
	{
	}

	// Token: 0x170003C9 RID: 969
	// (get) Token: 0x060020A0 RID: 8352 RVA: 0x000C4DBA File Offset: 0x000C2FBA
	public EntityEnemy Zombie
	{
		get
		{
			return this.m_zombie;
		}
	}

	// Token: 0x04001651 RID: 5713
	[PublicizedFrom(EAccessModifier.Private)]
	public EntityEnemy m_zombie;
}
