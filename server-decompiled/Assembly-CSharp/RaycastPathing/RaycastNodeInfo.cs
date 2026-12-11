using System;
using UnityEngine;
using UnityEngine.Scripting;

namespace RaycastPathing
{
	// Token: 0x02001938 RID: 6456
	[Preserve]
	public class RaycastNodeInfo
	{
		// Token: 0x0600C6BF RID: 50879 RVA: 0x0048F7F4 File Offset: 0x0048D9F4
		public RaycastNodeInfo(Vector3 pos, float scale = 1f, int depth = 0)
		{
			this.Position = pos;
			this.BlockPos = World.worldToBlockPos(pos);
			this.Scale = scale;
			this.Depth = depth;
			this.Min = pos - Vector3.one * scale * 0.5f;
			this.Max = pos + Vector3.one * scale * 0.5f;
			this.Center = (this.Min + this.Max) * 0.5f;
		}

		// Token: 0x0600C6C0 RID: 50880 RVA: 0x0048F88C File Offset: 0x0048DA8C
		public RaycastNodeInfo(Vector3 min, Vector3 max, float scale = 1f, int depth = 0)
		{
			this.Position = (min + max) * 0.5f;
			this.BlockPos = World.worldToBlockPos(this.Position);
			this.Scale = scale;
			this.Depth = depth;
			this.Min = min;
			this.Max = max;
			this.Center = this.Position;
		}

		// Token: 0x04009643 RID: 38467
		public readonly Vector3 Position;

		// Token: 0x04009644 RID: 38468
		public readonly Vector3i BlockPos;

		// Token: 0x04009645 RID: 38469
		public readonly float Scale;

		// Token: 0x04009646 RID: 38470
		public readonly int Depth;

		// Token: 0x04009647 RID: 38471
		public readonly Vector3 Min;

		// Token: 0x04009648 RID: 38472
		public readonly Vector3 Max;

		// Token: 0x04009649 RID: 38473
		public readonly Vector3 Center;
	}
}
