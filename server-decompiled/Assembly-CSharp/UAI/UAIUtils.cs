using System;
using System.Collections.Generic;
using UnityEngine;

namespace UAI
{
	// Token: 0x020017F2 RID: 6130
	public static class UAIUtils
	{
		// Token: 0x0600BD5C RID: 48476 RVA: 0x004620E0 File Offset: 0x004602E0
		public static float DistanceSqr(Vector3 pointA, Vector3 pointB)
		{
			Vector3 vector = pointA - pointB;
			return vector.x * vector.x + vector.y * vector.y + vector.z * vector.z;
		}

		// Token: 0x0600BD5D RID: 48477 RVA: 0x00462120 File Offset: 0x00460320
		public static float DistanceSqr(Vector2 pointA, Vector2 pointB)
		{
			Vector2 vector = pointA - pointB;
			return vector.x * vector.x + vector.y * vector.y;
		}

		// Token: 0x0600BD5E RID: 48478 RVA: 0x00462150 File Offset: 0x00460350
		public static EntityAlive ConvertToEntityAlive(object obj)
		{
			EntityAlive entityAlive = null;
			try
			{
				entityAlive = (EntityAlive)obj;
			}
			catch
			{
			}
			return entityAlive;
		}

		// Token: 0x020017F3 RID: 6131
		public class NearestWaypointSorter : IComparer<Vector3>
		{
			// Token: 0x0600BD5F RID: 48479 RVA: 0x0046217C File Offset: 0x0046037C
			public NearestWaypointSorter(Entity _self)
			{
				this.self = _self;
			}

			// Token: 0x0600BD60 RID: 48480 RVA: 0x0046218C File Offset: 0x0046038C
			public int Compare(Vector3 _obj1, Vector3 _obj2)
			{
				float distanceSq = this.self.GetDistanceSq(_obj1);
				float distanceSq2 = this.self.GetDistanceSq(_obj2);
				if (distanceSq < distanceSq2)
				{
					return -1;
				}
				if (distanceSq > distanceSq2)
				{
					return 1;
				}
				return 0;
			}

			// Token: 0x04008DDC RID: 36316
			[PublicizedFrom(EAccessModifier.Private)]
			public Entity self;
		}

		// Token: 0x020017F4 RID: 6132
		public class NearestEntitySorter : IComparer<Entity>
		{
			// Token: 0x0600BD61 RID: 48481 RVA: 0x004621C0 File Offset: 0x004603C0
			public NearestEntitySorter(Entity _self)
			{
				this.self = _self;
			}

			// Token: 0x0600BD62 RID: 48482 RVA: 0x004621D0 File Offset: 0x004603D0
			public int Compare(Entity _obj1, Entity _obj2)
			{
				float distanceSq = this.self.GetDistanceSq(_obj1);
				float distanceSq2 = this.self.GetDistanceSq(_obj2);
				if (distanceSq < distanceSq2)
				{
					return -1;
				}
				if (distanceSq > distanceSq2)
				{
					return 1;
				}
				return 0;
			}

			// Token: 0x04008DDD RID: 36317
			[PublicizedFrom(EAccessModifier.Private)]
			public Entity self;
		}
	}
}
