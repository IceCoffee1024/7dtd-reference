using System;
using UnityEngine;

namespace GamePath
{
	// Token: 0x02001957 RID: 6487
	public class PathPoint
	{
		// Token: 0x0600C772 RID: 51058 RVA: 0x00492CD4 File Offset: 0x00490ED4
		public static PathPoint Allocate(Vector3 _pos)
		{
			DynamicObjectPool<PathPoint> s_pool = MemoryPools.s_pool;
			PathPoint pathPoint2;
			lock (s_pool)
			{
				PathPoint pathPoint = MemoryPools.s_pool.Allocate();
				pathPoint.x = (int)_pos.x;
				pathPoint.y = (int)_pos.y;
				pathPoint.z = (int)_pos.z;
				pathPoint.projectedLocation = _pos;
				pathPoint.hash = PathPoint.makeHash(pathPoint.x, pathPoint.y, pathPoint.z);
				pathPoint2 = pathPoint;
			}
			return pathPoint2;
		}

		// Token: 0x0600C773 RID: 51059 RVA: 0x00492D68 File Offset: 0x00490F68
		public static void CompactPool()
		{
			DynamicObjectPool<PathPoint> s_pool = MemoryPools.s_pool;
			lock (s_pool)
			{
				MemoryPools.s_pool.Compact();
			}
		}

		// Token: 0x0600C774 RID: 51060 RVA: 0x00492DAC File Offset: 0x00490FAC
		public void Release()
		{
			DynamicObjectPool<PathPoint> s_pool = MemoryPools.s_pool;
			lock (s_pool)
			{
				MemoryPools.s_pool.Free(this);
			}
		}

		// Token: 0x0600C775 RID: 51061 RVA: 0x00492DF0 File Offset: 0x00490FF0
		public static int makeHash(int _x, int _y, int _z)
		{
			return (_y & 255) | ((_x & 32767) << 8) | ((_z & 32767) << 24) | ((_x >= 0) ? 0 : int.MinValue) | ((_z >= 0) ? 0 : 32768);
		}

		// Token: 0x0600C776 RID: 51062 RVA: 0x00492E28 File Offset: 0x00491028
		public override bool Equals(object _obj)
		{
			PathPoint pathPoint = _obj as PathPoint;
			return pathPoint != null && this.hash == pathPoint.hash && this.IsSamePos(pathPoint);
		}

		// Token: 0x0600C777 RID: 51063 RVA: 0x00492E58 File Offset: 0x00491058
		public bool IsSamePos(PathPoint _p)
		{
			return _p.x == this.x && _p.y == this.y && _p.z == this.z;
		}

		// Token: 0x0600C778 RID: 51064 RVA: 0x00492E86 File Offset: 0x00491086
		public override int GetHashCode()
		{
			return this.hash;
		}

		// Token: 0x0600C779 RID: 51065 RVA: 0x00492E90 File Offset: 0x00491090
		public float GetDistanceSq(int _x, int _y, int _z)
		{
			int num = this.x - _x;
			int num2 = this.y - _y;
			int num3 = this.z - _z;
			return (float)(num * num + num2 * num2 + num3 * num3);
		}

		// Token: 0x0600C77A RID: 51066 RVA: 0x00492EC2 File Offset: 0x004910C2
		public Vector3 AdjustedPositionForEntity(Entity entity)
		{
			return this.projectedLocation;
		}

		// Token: 0x0600C77B RID: 51067 RVA: 0x00492EC2 File Offset: 0x004910C2
		public Vector3 ProjectToGround(Entity entity)
		{
			return this.projectedLocation;
		}

		// Token: 0x0600C77C RID: 51068 RVA: 0x00492ECA File Offset: 0x004910CA
		public Vector3i GetBlockPos()
		{
			return World.worldToBlockPos(this.projectedLocation);
		}

		// Token: 0x0600C77D RID: 51069 RVA: 0x00492ED8 File Offset: 0x004910D8
		public string toString()
		{
			return string.Concat(new string[]
			{
				this.x.ToString(),
				", ",
				this.y.ToString(),
				", ",
				this.z.ToString()
			});
		}

		// Token: 0x040096A7 RID: 38567
		public Vector3 projectedLocation;

		// Token: 0x040096A8 RID: 38568
		[PublicizedFrom(EAccessModifier.Private)]
		public int x;

		// Token: 0x040096A9 RID: 38569
		[PublicizedFrom(EAccessModifier.Private)]
		public int y;

		// Token: 0x040096AA RID: 38570
		[PublicizedFrom(EAccessModifier.Private)]
		public int z;

		// Token: 0x040096AB RID: 38571
		[PublicizedFrom(EAccessModifier.Private)]
		public int hash;
	}
}
