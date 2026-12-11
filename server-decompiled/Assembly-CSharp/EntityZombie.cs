using System;
using UnityEngine.Scripting;

// Token: 0x020004FC RID: 1276
[Preserve]
public class EntityZombie : EntityHuman
{
	// Token: 0x17000487 RID: 1159
	// (get) Token: 0x0600299B RID: 10651 RVA: 0x00010C96 File Offset: 0x0000EE96
	// (set) Token: 0x0600299C RID: 10652 RVA: 0x000027FC File Offset: 0x000009FC
	public override bool AimingGun
	{
		get
		{
			return false;
		}
		set
		{
		}
	}
}
