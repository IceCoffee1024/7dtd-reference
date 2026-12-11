using System;
using UnityEngine;

namespace GamePath
{
	// Token: 0x0200194B RID: 6475
	public class PathEntity
	{
		// Token: 0x0600C73A RID: 51002 RVA: 0x00492898 File Offset: 0x00490A98
		public void Destruct()
		{
			PathPoint[] array = this.points;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Release();
			}
			this.points = null;
		}

		// Token: 0x0600C73B RID: 51003 RVA: 0x004928C9 File Offset: 0x00490AC9
		public void SetPoints(PathPoint[] _points)
		{
			this.points = _points;
			this.pathLength = _points.Length;
		}

		// Token: 0x0600C73C RID: 51004 RVA: 0x004928DB File Offset: 0x00490ADB
		public bool HasPoints()
		{
			return this.points != null;
		}

		// Token: 0x0600C73D RID: 51005 RVA: 0x004928E6 File Offset: 0x00490AE6
		public bool isFinished()
		{
			return this.currentPathIndex >= this.pathLength;
		}

		// Token: 0x0600C73E RID: 51006 RVA: 0x004928F9 File Offset: 0x00490AF9
		public int NodeCountRemaining()
		{
			return this.pathLength - this.currentPathIndex;
		}

		// Token: 0x0600C73F RID: 51007 RVA: 0x00492908 File Offset: 0x00490B08
		public Vector3 GetEndPos()
		{
			if (this.pathLength > 0)
			{
				return this.points[this.pathLength - 1].projectedLocation;
			}
			return this.rawEndPos;
		}

		// Token: 0x0600C740 RID: 51008 RVA: 0x0049292E File Offset: 0x00490B2E
		public PathPoint GetEndPoint()
		{
			if (this.pathLength > 0)
			{
				return this.points[this.pathLength - 1];
			}
			return null;
		}

		// Token: 0x0600C741 RID: 51009 RVA: 0x0049294C File Offset: 0x00490B4C
		public void ShortenEnd(float _distance)
		{
			if (this.pathLength >= 2)
			{
				PathPoint pathPoint = this.points[this.pathLength - 2];
				this.points[this.pathLength - 1].projectedLocation = pathPoint.projectedLocation;
			}
		}

		// Token: 0x0600C742 RID: 51010 RVA: 0x0049298C File Offset: 0x00490B8C
		public PathPoint getPathPointFromIndex(int _idx)
		{
			return this.points[_idx];
		}

		// Token: 0x0600C743 RID: 51011 RVA: 0x00492996 File Offset: 0x00490B96
		public int getCurrentPathLength()
		{
			return this.pathLength;
		}

		// Token: 0x0600C744 RID: 51012 RVA: 0x0049299E File Offset: 0x00490B9E
		public void setCurrentPathLength(int _length)
		{
			this.pathLength = _length;
		}

		// Token: 0x0600C745 RID: 51013 RVA: 0x004929A7 File Offset: 0x00490BA7
		public int getCurrentPathIndex()
		{
			return this.currentPathIndex;
		}

		// Token: 0x0600C746 RID: 51014 RVA: 0x004929AF File Offset: 0x00490BAF
		public void setCurrentPathIndex(int _idx, Entity entity, Vector3 entityPos)
		{
			this.currentPathIndex = _idx;
		}

		// Token: 0x1700193F RID: 6463
		// (get) Token: 0x0600C747 RID: 51015 RVA: 0x004929B8 File Offset: 0x00490BB8
		public PathPoint CurrentPoint
		{
			get
			{
				return this.points[this.currentPathIndex];
			}
		}

		// Token: 0x17001940 RID: 6464
		// (get) Token: 0x0600C748 RID: 51016 RVA: 0x004929C8 File Offset: 0x00490BC8
		public PathPoint NextPoint
		{
			get
			{
				int num = this.currentPathIndex + 1;
				if (num >= this.points.Length)
				{
					return null;
				}
				return this.points[num];
			}
		}

		// Token: 0x0600C749 RID: 51017 RVA: 0x004929F4 File Offset: 0x00490BF4
		public override bool Equals(object _other)
		{
			if (!(_other is PathEntity) || _other == null)
			{
				return false;
			}
			PathEntity pathEntity = (PathEntity)_other;
			if (pathEntity.points.Length != this.points.Length)
			{
				return false;
			}
			for (int i = 0; i < this.points.Length; i++)
			{
				if (!this.points[i].IsSamePos(pathEntity.points[i]))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600C74A RID: 51018 RVA: 0x00492A58 File Offset: 0x00490C58
		public override int GetHashCode()
		{
			if (this.points == null)
			{
				return 0;
			}
			int num = 0;
			foreach (PathPoint pathPoint in this.points)
			{
				num += pathPoint.GetHashCode();
			}
			return num;
		}

		// Token: 0x04009673 RID: 38515
		public PathPoint[] points;

		// Token: 0x04009674 RID: 38516
		public Vector3 toPos;

		// Token: 0x04009675 RID: 38517
		public Vector3 rawEndPos;

		// Token: 0x04009676 RID: 38518
		[PublicizedFrom(EAccessModifier.Private)]
		public int currentPathIndex;

		// Token: 0x04009677 RID: 38519
		[PublicizedFrom(EAccessModifier.Private)]
		public int pathLength;
	}
}
