using System;
using UnityEngine;

// Token: 0x020005F3 RID: 1523
public class AnimationGunjointOffsetData
{
	// Token: 0x060031A4 RID: 12708 RVA: 0x001419AC File Offset: 0x0013FBAC
	public static void InitStatic()
	{
		AnimationGunjointOffsetData.AnimationGunjointOffset = new AnimationGunjointOffsetData.AnimationGunjointOffsets[100];
		for (int i = 0; i < AnimationGunjointOffsetData.AnimationGunjointOffset.Length; i++)
		{
			AnimationGunjointOffsetData.AnimationGunjointOffset[i] = new AnimationGunjointOffsetData.AnimationGunjointOffsets(Vector3.zero, Vector3.zero);
		}
	}

	// Token: 0x060031A5 RID: 12709 RVA: 0x001419F1 File Offset: 0x0013FBF1
	public static void Cleanup()
	{
		AnimationGunjointOffsetData.InitStatic();
	}

	// Token: 0x0400265A RID: 9818
	public static AnimationGunjointOffsetData.AnimationGunjointOffsets[] AnimationGunjointOffset;

	// Token: 0x020005F4 RID: 1524
	public struct AnimationGunjointOffsets
	{
		// Token: 0x060031A7 RID: 12711 RVA: 0x001419F8 File Offset: 0x0013FBF8
		public AnimationGunjointOffsets(Vector3 _position, Vector3 _rotation)
		{
			this.position = _position;
			this.rotation = _rotation;
		}

		// Token: 0x0400265B RID: 9819
		public Vector3 position;

		// Token: 0x0400265C RID: 9820
		public Vector3 rotation;
	}
}
