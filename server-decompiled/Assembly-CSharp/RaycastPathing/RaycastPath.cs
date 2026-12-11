using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Scripting;

namespace RaycastPathing
{
	// Token: 0x02001934 RID: 6452
	[Preserve]
	public class RaycastPath
	{
		// Token: 0x17001920 RID: 6432
		// (get) Token: 0x0600C692 RID: 50834 RVA: 0x0048F292 File Offset: 0x0048D492
		// (set) Token: 0x0600C693 RID: 50835 RVA: 0x0048F29A File Offset: 0x0048D49A
		public RaycastPathInfo Info
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		}

		// Token: 0x17001921 RID: 6433
		// (get) Token: 0x0600C694 RID: 50836 RVA: 0x0048F2A3 File Offset: 0x0048D4A3
		public Vector3 Start
		{
			get
			{
				return this.Info.Start;
			}
		}

		// Token: 0x17001922 RID: 6434
		// (get) Token: 0x0600C695 RID: 50837 RVA: 0x0048F2B0 File Offset: 0x0048D4B0
		public Vector3 Target
		{
			get
			{
				return this.Info.Target;
			}
		}

		// Token: 0x17001923 RID: 6435
		// (get) Token: 0x0600C696 RID: 50838 RVA: 0x0048F2BD File Offset: 0x0048D4BD
		public Vector3i StartBlockPos
		{
			get
			{
				return this.Info.StartBlockPos;
			}
		}

		// Token: 0x17001924 RID: 6436
		// (get) Token: 0x0600C697 RID: 50839 RVA: 0x0048F2CA File Offset: 0x0048D4CA
		public Vector3i TargetBlockPos
		{
			get
			{
				return this.Info.TargetBlockPos;
			}
		}

		// Token: 0x17001925 RID: 6437
		// (get) Token: 0x0600C698 RID: 50840 RVA: 0x0048F2D7 File Offset: 0x0048D4D7
		public bool PathStartsIndoors
		{
			get
			{
				return this.Info.PathStartsIndoors;
			}
		}

		// Token: 0x17001926 RID: 6438
		// (get) Token: 0x0600C699 RID: 50841 RVA: 0x0048F2E4 File Offset: 0x0048D4E4
		public bool PathEndsIndoors
		{
			get
			{
				return this.Info.PathEndsIndoors;
			}
		}

		// Token: 0x0600C69A RID: 50842 RVA: 0x0048F2F1 File Offset: 0x0048D4F1
		public RaycastPath(Vector3 start, Vector3 target)
		{
			this.Info = new RaycastPathInfo(start, target);
			RaycastPathManager.Instance.Add(this);
		}

		// Token: 0x0600C69B RID: 50843 RVA: 0x0048F328 File Offset: 0x0048D528
		[PublicizedFrom(EAccessModifier.Protected)]
		public ~RaycastPath()
		{
			this.Destruct();
		}

		// Token: 0x0600C69C RID: 50844 RVA: 0x0048F354 File Offset: 0x0048D554
		public void Destruct()
		{
			RaycastPathManager.Instance.Remove(this);
		}

		// Token: 0x0600C69D RID: 50845 RVA: 0x0048F361 File Offset: 0x0048D561
		public void AddNode(RaycastNode node)
		{
			if (!this.Nodes.Contains(node))
			{
				this.Nodes.Add(node);
			}
		}

		// Token: 0x0600C69E RID: 50846 RVA: 0x0048F37D File Offset: 0x0048D57D
		public void AddProjectedPoint(Vector3 point)
		{
			if (!this.ProjectedPoints.Contains(point))
			{
				this.ProjectedPoints.Add(point);
			}
		}

		// Token: 0x0600C69F RID: 50847 RVA: 0x0048F39C File Offset: 0x0048D59C
		public virtual void DebugDraw()
		{
			for (int i = 0; i < this.ProjectedPoints.Count - 1; i++)
			{
				Utils.DrawLine(World.blockToTransformPos(new Vector3i(this.ProjectedPoints[i] - Origin.position)), World.blockToTransformPos(new Vector3i(this.ProjectedPoints[i + 1] - Origin.position)), Color.white, Color.cyan, 2, 0f);
			}
			for (int j = 0; j < this.Nodes.Count; j++)
			{
				RaycastNode raycastNode = this.Nodes[j];
				for (int k = 0; k < raycastNode.Neighbors.Count; k++)
				{
					RaycastNode raycastNode2 = raycastNode.Neighbors[k];
					for (int l = 0; l < raycastNode2.ChildSolidBlocks.Count; l++)
					{
						RaycastPathUtils.DrawNode(raycastNode2.ChildSolidBlocks[l], Color.red, 0f);
					}
					for (int m = 0; m < raycastNode2.ChildAirBlocks.Count; m++)
					{
						RaycastPathUtils.DrawNode(raycastNode2.ChildAirBlocks[m], Color.cyan, 0f);
					}
				}
				if (raycastNode.Children.Count < 1)
				{
					cPathNodeType nodeType = raycastNode.nodeType;
					if (nodeType != cPathNodeType.Air)
					{
						if (nodeType == cPathNodeType.Door)
						{
							RaycastPathUtils.DrawNode(raycastNode, Color.green, 0f);
						}
					}
					else
					{
						RaycastPathUtils.DrawNode(raycastNode, Color.cyan, 0f);
					}
				}
				else
				{
					for (int n = 0; n < raycastNode.ChildSolidBlocks.Count; n++)
					{
						RaycastPathUtils.DrawNode(raycastNode.ChildSolidBlocks[n], Color.red, 0f);
					}
					for (int num = 0; num < raycastNode.ChildAirBlocks.Count; num++)
					{
						RaycastPathUtils.DrawNode(raycastNode.ChildAirBlocks[num], Color.cyan, 0f);
					}
				}
			}
			for (int num2 = 0; num2 < this.Nodes.Count - 1; num2++)
			{
				RaycastNode raycastNode3 = this.Nodes[num2];
				RaycastNode raycastNode4 = this.Nodes[num2 + 1];
				Utils.DrawLine(raycastNode3.Position - Origin.position, raycastNode4.Position - Origin.position, Color.white, Color.green, 2, 0f);
			}
		}

		// Token: 0x04009631 RID: 38449
		public List<RaycastNode> Nodes = new List<RaycastNode>();

		// Token: 0x04009632 RID: 38450
		public List<Vector3> ProjectedPoints = new List<Vector3>();
	}
}
