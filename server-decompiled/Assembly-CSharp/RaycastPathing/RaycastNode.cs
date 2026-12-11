using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Scripting;

namespace RaycastPathing
{
	// Token: 0x02001937 RID: 6455
	[Preserve]
	public class RaycastNode
	{
		// Token: 0x0600C6A8 RID: 50856 RVA: 0x0048F6A3 File Offset: 0x0048D8A3
		public RaycastNode(Vector3 pos, float scale = 1f, int depth = 0)
		{
			this.info = new RaycastNodeInfo(pos, scale, depth);
			this.hierarchy = new RaycastNodeHierarcy();
		}

		// Token: 0x0600C6A9 RID: 50857 RVA: 0x0048F6C4 File Offset: 0x0048D8C4
		public RaycastNode(Vector3 min, Vector3 max, float scale = 1f, int depth = 0)
		{
			this.info = new RaycastNodeInfo(min, max, scale, depth);
			this.hierarchy = new RaycastNodeHierarcy();
		}

		// Token: 0x1700192B RID: 6443
		// (get) Token: 0x0600C6AA RID: 50858 RVA: 0x0048F6E7 File Offset: 0x0048D8E7
		public Vector3 Position
		{
			get
			{
				return this.info.Position;
			}
		}

		// Token: 0x1700192C RID: 6444
		// (get) Token: 0x0600C6AB RID: 50859 RVA: 0x0048F6F4 File Offset: 0x0048D8F4
		public Vector3 Center
		{
			get
			{
				return this.info.Center;
			}
		}

		// Token: 0x1700192D RID: 6445
		// (get) Token: 0x0600C6AC RID: 50860 RVA: 0x0048F701 File Offset: 0x0048D901
		public Vector3i BlockPos
		{
			get
			{
				return this.info.BlockPos;
			}
		}

		// Token: 0x1700192E RID: 6446
		// (get) Token: 0x0600C6AD RID: 50861 RVA: 0x0048F70E File Offset: 0x0048D90E
		public float Scale
		{
			get
			{
				return this.info.Scale;
			}
		}

		// Token: 0x1700192F RID: 6447
		// (get) Token: 0x0600C6AE RID: 50862 RVA: 0x0048F71B File Offset: 0x0048D91B
		public int Depth
		{
			get
			{
				return this.info.Depth;
			}
		}

		// Token: 0x17001930 RID: 6448
		// (get) Token: 0x0600C6AF RID: 50863 RVA: 0x0048F728 File Offset: 0x0048D928
		public Vector3 Min
		{
			get
			{
				return this.info.Min;
			}
		}

		// Token: 0x17001931 RID: 6449
		// (get) Token: 0x0600C6B0 RID: 50864 RVA: 0x0048F735 File Offset: 0x0048D935
		public Vector3 Max
		{
			get
			{
				return this.info.Max;
			}
		}

		// Token: 0x17001932 RID: 6450
		// (get) Token: 0x0600C6B1 RID: 50865 RVA: 0x0048F742 File Offset: 0x0048D942
		public RaycastNode Parent
		{
			get
			{
				return this.hierarchy.parent;
			}
		}

		// Token: 0x17001933 RID: 6451
		// (get) Token: 0x0600C6B2 RID: 50866 RVA: 0x0048F74F File Offset: 0x0048D94F
		public List<RaycastNode> Neighbors
		{
			get
			{
				return this.hierarchy.neighbors;
			}
		}

		// Token: 0x0600C6B3 RID: 50867 RVA: 0x0048F75C File Offset: 0x0048D95C
		public void SetParent(RaycastNode node)
		{
			this.hierarchy.parent = node;
		}

		// Token: 0x0600C6B4 RID: 50868 RVA: 0x0048F76A File Offset: 0x0048D96A
		public void AddNeighbor(RaycastNode node)
		{
			this.hierarchy.neighbors.Add(node);
		}

		// Token: 0x0600C6B5 RID: 50869 RVA: 0x0048F77D File Offset: 0x0048D97D
		public RaycastNode GetNeighbor(Vector3 pos)
		{
			return this.hierarchy.GetNeighbor(pos);
		}

		// Token: 0x0600C6B6 RID: 50870 RVA: 0x0048F78B File Offset: 0x0048D98B
		public void AddChild(RaycastNode node)
		{
			this.hierarchy.AddChild(node);
		}

		// Token: 0x17001934 RID: 6452
		// (get) Token: 0x0600C6B7 RID: 50871 RVA: 0x0048F799 File Offset: 0x0048D999
		public List<RaycastNode> Children
		{
			get
			{
				return this.hierarchy.children;
			}
		}

		// Token: 0x17001935 RID: 6453
		// (get) Token: 0x0600C6B8 RID: 50872 RVA: 0x0048F7A6 File Offset: 0x0048D9A6
		public List<RaycastNode> ChildAirBlocks
		{
			get
			{
				return this.hierarchy.childAirBlocks;
			}
		}

		// Token: 0x17001936 RID: 6454
		// (get) Token: 0x0600C6B9 RID: 50873 RVA: 0x0048F7B3 File Offset: 0x0048D9B3
		public List<RaycastNode> ChildSolidBlocks
		{
			get
			{
				return this.hierarchy.childSolidBlocks;
			}
		}

		// Token: 0x17001937 RID: 6455
		// (get) Token: 0x0600C6BA RID: 50874 RVA: 0x0048F7C0 File Offset: 0x0048D9C0
		public RaycastNode Waypoint
		{
			get
			{
				return this.hierarchy.waypoint;
			}
		}

		// Token: 0x0600C6BB RID: 50875 RVA: 0x0048F7CD File Offset: 0x0048D9CD
		public void SetWaypoint(RaycastNode node)
		{
			this.hierarchy.SetWayPoint(node);
		}

		// Token: 0x17001938 RID: 6456
		// (get) Token: 0x0600C6BC RID: 50876 RVA: 0x0048F7DB File Offset: 0x0048D9DB
		public bool FlowToWaypoint
		{
			get
			{
				return this.hierarchy.flowToWaypoint;
			}
		}

		// Token: 0x0600C6BD RID: 50877 RVA: 0x0048F7E8 File Offset: 0x0048D9E8
		public void SetType(cPathNodeType _nodeType)
		{
			this.nodeType = _nodeType;
		}

		// Token: 0x0600C6BE RID: 50878 RVA: 0x000027FC File Offset: 0x000009FC
		public virtual void DebugDraw()
		{
		}

		// Token: 0x04009640 RID: 38464
		[PublicizedFrom(EAccessModifier.Private)]
		public RaycastNodeInfo info;

		// Token: 0x04009641 RID: 38465
		[PublicizedFrom(EAccessModifier.Private)]
		public RaycastNodeHierarcy hierarchy;

		// Token: 0x04009642 RID: 38466
		public cPathNodeType nodeType;
	}
}
