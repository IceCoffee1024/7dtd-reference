using System;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000488 RID: 1160
[Preserve]
public class EntityAnimalSnake : EntityEnemyAnimal
{
	// Token: 0x060023F7 RID: 9207 RVA: 0x000DA0D0 File Offset: 0x000D82D0
	public override Vector3 GetAttackTargetHitPosition()
	{
		Vector3 position = this.attackTarget.position;
		position.y += 0.5f;
		return position;
	}
}
