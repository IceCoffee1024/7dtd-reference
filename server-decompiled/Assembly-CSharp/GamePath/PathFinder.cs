using System;
using UnityEngine;

namespace GamePath
{
	// Token: 0x0200194C RID: 6476
	public class PathFinder
	{
		// Token: 0x0600C74B RID: 51019 RVA: 0x00492A94 File Offset: 0x00490C94
		public PathFinder(PathInfo _pathInfo, bool _bDrn, bool _canClimbLadders, bool _bCanClimbWalls)
		{
			this.pathInfo = _pathInfo;
			this.canEntityDrown = _bDrn;
			this.canClimbWalls = _bCanClimbWalls;
			this.canClimbLadders = _canClimbLadders;
		}

		// Token: 0x0600C74C RID: 51020 RVA: 0x000027FC File Offset: 0x000009FC
		public virtual void Calculate(Vector3 _fromPos)
		{
		}

		// Token: 0x0600C74D RID: 51021 RVA: 0x000027FC File Offset: 0x000009FC
		public virtual void Destruct()
		{
		}

		// Token: 0x04009678 RID: 38520
		[PublicizedFrom(EAccessModifier.Protected)]
		public PathInfo pathInfo;

		// Token: 0x04009679 RID: 38521
		public bool canClimbWalls;

		// Token: 0x0400967A RID: 38522
		public bool canClimbLadders;

		// Token: 0x0400967B RID: 38523
		public bool canEntityDrown;
	}
}
