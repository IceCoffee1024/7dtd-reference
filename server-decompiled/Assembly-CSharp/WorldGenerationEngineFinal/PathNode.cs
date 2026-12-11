using System;
using Unity.Burst;

namespace WorldGenerationEngineFinal
{
	// Token: 0x02001781 RID: 6017
	[BurstCompile(CompileSynchronously = true)]
	public struct PathNode
	{
		// Token: 0x0600BADC RID: 47836 RVA: 0x0044FE53 File Offset: 0x0044E053
		public PathNode(Vector2i _position, float _travelledCost, float _totalCost, int _next)
		{
			this.position = _position;
			this.travelledCost = _travelledCost;
			this.totalCost = _totalCost;
			this.pathNext = _next;
			this.listNext = -1;
		}

		// Token: 0x0600BADD RID: 47837 RVA: 0x0044FE79 File Offset: 0x0044E079
		public void Set(Vector2i _position, float _travelledCost, float _totalCost, int _next)
		{
			this.position = _position;
			this.travelledCost = _travelledCost;
			this.totalCost = _totalCost;
			this.pathNext = _next;
		}

		// Token: 0x04008B8C RID: 35724
		public Vector2i position;

		// Token: 0x04008B8D RID: 35725
		public float travelledCost;

		// Token: 0x04008B8E RID: 35726
		public float totalCost;

		// Token: 0x04008B8F RID: 35727
		public int pathNext;

		// Token: 0x04008B90 RID: 35728
		public int listNext;
	}
}
