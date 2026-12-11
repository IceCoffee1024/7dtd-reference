using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x0200045F RID: 1119
[Preserve]
public class EAITerritorial : EAIBase
{
	// Token: 0x060021FB RID: 8699 RVA: 0x000C9AE9 File Offset: 0x000C7CE9
	public EAITerritorial()
	{
		this.MutexBits = 1;
	}

	// Token: 0x060021FC RID: 8700 RVA: 0x000C97E0 File Offset: 0x000C79E0
	public override void SetData(Dictionary<string, string> data)
	{
		base.SetData(data);
	}

	// Token: 0x060021FD RID: 8701 RVA: 0x000CDCC8 File Offset: 0x000CBEC8
	public override bool CanExecute()
	{
		if (this.theEntity.isWithinHomeDistanceCurrentPosition())
		{
			return false;
		}
		ChunkCoordinates homePosition = this.theEntity.getHomePosition();
		Vector3 vector = RandomPositionGenerator.CalcTowards(this.theEntity, 5, 15, 7, homePosition.position.ToVector3());
		if (vector.Equals(Vector3.zero))
		{
			return false;
		}
		this.movePos = vector;
		return true;
	}

	// Token: 0x060021FE RID: 8702 RVA: 0x000CDD23 File Offset: 0x000CBF23
	public override bool Continue()
	{
		return !this.theEntity.getNavigator().noPathAndNotPlanningOne();
	}

	// Token: 0x060021FF RID: 8703 RVA: 0x000CDD38 File Offset: 0x000CBF38
	public override void Start()
	{
		this.theEntity.FindPath(this.movePos, this.theEntity.GetMoveSpeed(), false, this);
	}

	// Token: 0x04001786 RID: 6022
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector3 movePos;
}
