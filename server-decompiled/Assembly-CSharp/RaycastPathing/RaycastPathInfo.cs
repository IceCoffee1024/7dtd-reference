using System;
using UnityEngine;
using UnityEngine.Scripting;

namespace RaycastPathing
{
	// Token: 0x02001935 RID: 6453
	[Preserve]
	public class RaycastPathInfo
	{
		// Token: 0x0600C6A0 RID: 50848 RVA: 0x0048F600 File Offset: 0x0048D800
		public RaycastPathInfo(Vector3 start, Vector3 target)
		{
			this.Start = start;
			this.Target = target;
			this.StartNode = new RaycastNode(this.Start, 1f, 0);
			this.TargetNode = new RaycastNode(this.Target, 1f, 0);
			this.PathStartsIndoors = RaycastPathWorldUtils.IsUnderground(start);
			this.PathEndsIndoors = RaycastPathWorldUtils.IsUnderground(target);
		}

		// Token: 0x17001927 RID: 6439
		// (get) Token: 0x0600C6A1 RID: 50849 RVA: 0x0048F667 File Offset: 0x0048D867
		public Vector3i StartBlockPos
		{
			get
			{
				return this.StartNode.BlockPos;
			}
		}

		// Token: 0x17001928 RID: 6440
		// (get) Token: 0x0600C6A2 RID: 50850 RVA: 0x0048F674 File Offset: 0x0048D874
		public Vector3i TargetBlockPos
		{
			get
			{
				return this.TargetNode.BlockPos;
			}
		}

		// Token: 0x17001929 RID: 6441
		// (get) Token: 0x0600C6A3 RID: 50851 RVA: 0x0048F681 File Offset: 0x0048D881
		// (set) Token: 0x0600C6A4 RID: 50852 RVA: 0x0048F689 File Offset: 0x0048D889
		public bool PathStartsIndoors
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		}

		// Token: 0x1700192A RID: 6442
		// (get) Token: 0x0600C6A5 RID: 50853 RVA: 0x0048F692 File Offset: 0x0048D892
		// (set) Token: 0x0600C6A6 RID: 50854 RVA: 0x0048F69A File Offset: 0x0048D89A
		public bool PathEndsIndoors
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		}

		// Token: 0x0600C6A7 RID: 50855 RVA: 0x0019E188 File Offset: 0x0019C388
		public static implicit operator bool(RaycastPathInfo exists)
		{
			return exists != null;
		}

		// Token: 0x04009634 RID: 38452
		public readonly Vector3 Start;

		// Token: 0x04009635 RID: 38453
		public readonly Vector3 Target;

		// Token: 0x04009636 RID: 38454
		[PublicizedFrom(EAccessModifier.Private)]
		public RaycastNode StartNode;

		// Token: 0x04009637 RID: 38455
		[PublicizedFrom(EAccessModifier.Private)]
		public RaycastNode TargetNode;
	}
}
