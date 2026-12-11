using System;
using UnityEngine;
using UnityEngine.Scripting;

namespace RaycastPathing
{
	// Token: 0x0200193D RID: 6461
	[Preserve]
	public class FloodFillNode : RaycastNode
	{
		// Token: 0x0600C6D0 RID: 50896 RVA: 0x0048FB7F File Offset: 0x0048DD7F
		public FloodFillNode(Vector3 pos, float scale = 1f, int depth = 0)
			: base(pos, scale, depth)
		{
			this.score = new FloodFillNodeScore();
		}

		// Token: 0x0600C6D1 RID: 50897 RVA: 0x0048FB95 File Offset: 0x0048DD95
		public FloodFillNode(Vector3 min, Vector3 max, float scale = 1f, int depth = 0)
			: base(min, max, scale, depth)
		{
			this.score = new FloodFillNodeScore();
		}

		// Token: 0x17001939 RID: 6457
		// (get) Token: 0x0600C6D2 RID: 50898 RVA: 0x0048FBAD File Offset: 0x0048DDAD
		// (set) Token: 0x0600C6D3 RID: 50899 RVA: 0x0048FBBA File Offset: 0x0048DDBA
		public float G
		{
			get
			{
				return this.score.G;
			}
			set
			{
				this.score.G = value;
			}
		}

		// Token: 0x1700193A RID: 6458
		// (get) Token: 0x0600C6D4 RID: 50900 RVA: 0x0048FBC8 File Offset: 0x0048DDC8
		// (set) Token: 0x0600C6D5 RID: 50901 RVA: 0x0048FBD5 File Offset: 0x0048DDD5
		public float Heuristic
		{
			get
			{
				return this.score.H;
			}
			set
			{
				this.score.H = value;
			}
		}

		// Token: 0x1700193B RID: 6459
		// (get) Token: 0x0600C6D6 RID: 50902 RVA: 0x0048FBE3 File Offset: 0x0048DDE3
		public float F
		{
			get
			{
				return this.score.F;
			}
		}

		// Token: 0x04009655 RID: 38485
		[PublicizedFrom(EAccessModifier.Private)]
		public FloodFillNodeScore score;
	}
}
