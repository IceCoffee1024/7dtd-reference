using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Scripting;

namespace RaycastPathing
{
	// Token: 0x0200193A RID: 6458
	[Preserve]
	public class FloodFillPath : RaycastPath
	{
		// Token: 0x0600C6C7 RID: 50887 RVA: 0x0048FA0D File Offset: 0x0048DC0D
		public FloodFillPath(Vector3 start, Vector3 target)
			: base(start, target)
		{
		}

		// Token: 0x0600C6C8 RID: 50888 RVA: 0x0048FA30 File Offset: 0x0048DC30
		public bool IsPosOpen(Vector3 pos)
		{
			return this.open.Find((FloodFillNode n) => n.Position == pos) != null;
		}

		// Token: 0x0600C6C9 RID: 50889 RVA: 0x0048FA64 File Offset: 0x0048DC64
		public bool IsPosClosed(Vector3 pos)
		{
			return this.closed.Find((FloodFillNode n) => n.Position == pos) != null;
		}

		// Token: 0x0600C6CA RID: 50890 RVA: 0x0048FA98 File Offset: 0x0048DC98
		public FloodFillNode getLowestScore()
		{
			FloodFillNode floodFillNode = null;
			float num = float.MaxValue;
			float num2 = float.MaxValue;
			for (int i = 0; i < this.open.Count; i++)
			{
				FloodFillNode floodFillNode2 = this.open[i];
				if (floodFillNode2.F <= num && floodFillNode2.Heuristic < num2)
				{
					floodFillNode = floodFillNode2;
					num = floodFillNode2.F;
					num2 = floodFillNode2.Heuristic;
				}
			}
			return floodFillNode;
		}

		// Token: 0x0600C6CB RID: 50891 RVA: 0x0048FB00 File Offset: 0x0048DD00
		public override void DebugDraw()
		{
			for (int i = 0; i < this.closed.Count; i++)
			{
				FloodFillNode floodFillNode = this.closed[i];
				if (floodFillNode.nodeType == cPathNodeType.Air)
				{
					RaycastPathUtils.DrawBounds(floodFillNode.BlockPos, Color.yellow, 0f, 1f);
				}
			}
			base.DebugDraw();
		}

		// Token: 0x04009651 RID: 38481
		public List<FloodFillNode> open = new List<FloodFillNode>();

		// Token: 0x04009652 RID: 38482
		public List<FloodFillNode> closed = new List<FloodFillNode>();
	}
}
