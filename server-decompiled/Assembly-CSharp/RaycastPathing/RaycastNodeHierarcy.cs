using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Scripting;

namespace RaycastPathing
{
	// Token: 0x02001939 RID: 6457
	[Preserve]
	public class RaycastNodeHierarcy
	{
		// Token: 0x0600C6C1 RID: 50881 RVA: 0x0048F8F0 File Offset: 0x0048DAF0
		public void SetWayPoint(RaycastNode node)
		{
			this.flowToWaypoint = true;
			this.waypoint = node;
		}

		// Token: 0x0600C6C2 RID: 50882 RVA: 0x0048F900 File Offset: 0x0048DB00
		public void SetParent(RaycastNode node)
		{
			this.parent = node;
		}

		// Token: 0x0600C6C3 RID: 50883 RVA: 0x0048F909 File Offset: 0x0048DB09
		public void AddNeighbor(RaycastNode node)
		{
			if (!this.neighbors.Contains(node))
			{
				this.neighbors.Add(node);
			}
		}

		// Token: 0x0600C6C4 RID: 50884 RVA: 0x0048F928 File Offset: 0x0048DB28
		public RaycastNode GetNeighbor(Vector3 pos)
		{
			for (int i = 0; i < this.neighbors.Count; i++)
			{
				if (this.neighbors[i].Center == pos)
				{
					return this.neighbors[i];
				}
			}
			return null;
		}

		// Token: 0x0600C6C5 RID: 50885 RVA: 0x0048F974 File Offset: 0x0048DB74
		public void AddChild(RaycastNode node)
		{
			if (!this.children.Contains(node))
			{
				this.children.Add(node);
				if (node.nodeType == cPathNodeType.Air)
				{
					if (!this.childAirBlocks.Contains(node))
					{
						this.childAirBlocks.Add(node);
						return;
					}
				}
				else if (!this.childSolidBlocks.Contains(node))
				{
					this.childSolidBlocks.Add(node);
				}
			}
		}

		// Token: 0x0400964A RID: 38474
		public RaycastNode parent;

		// Token: 0x0400964B RID: 38475
		public List<RaycastNode> neighbors = new List<RaycastNode>();

		// Token: 0x0400964C RID: 38476
		public List<RaycastNode> children = new List<RaycastNode>();

		// Token: 0x0400964D RID: 38477
		public List<RaycastNode> childAirBlocks = new List<RaycastNode>();

		// Token: 0x0400964E RID: 38478
		public List<RaycastNode> childSolidBlocks = new List<RaycastNode>();

		// Token: 0x0400964F RID: 38479
		public bool flowToWaypoint;

		// Token: 0x04009650 RID: 38480
		public RaycastNode waypoint;
	}
}
