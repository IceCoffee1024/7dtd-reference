using System;
using UnityEngine.Scripting;

// Token: 0x020005F1 RID: 1521
[Preserve]
public class AnimationDelayData
{
	// Token: 0x060031A0 RID: 12704 RVA: 0x00141924 File Offset: 0x0013FB24
	public static void InitStatic()
	{
		AnimationDelayData.AnimationDelay = new AnimationDelayData.AnimationDelays[100];
		for (int i = 0; i < AnimationDelayData.AnimationDelay.Length; i++)
		{
			AnimationDelayData.AnimationDelay[i] = new AnimationDelayData.AnimationDelays(0, 0f, 0f, Constants.cMinHolsterTime, Constants.cMinUnHolsterTime, false);
		}
	}

	// Token: 0x060031A1 RID: 12705 RVA: 0x00141975 File Offset: 0x0013FB75
	public static void Cleanup()
	{
		AnimationDelayData.InitStatic();
	}

	// Token: 0x04002653 RID: 9811
	public static AnimationDelayData.AnimationDelays[] AnimationDelay;

	// Token: 0x020005F2 RID: 1522
	public struct AnimationDelays
	{
		// Token: 0x060031A3 RID: 12707 RVA: 0x0014197C File Offset: 0x0013FB7C
		public AnimationDelays(int _carry, float _rayCast, float _rayCastMoving, float _holster, float _unholster, bool _twoHanded)
		{
			this.Carry = _carry;
			this.RayCast = _rayCast;
			this.RayCastMoving = _rayCastMoving;
			this.Holster = _holster;
			this.Unholster = _unholster;
			this.TwoHanded = _twoHanded;
		}

		// Token: 0x04002654 RID: 9812
		public int Carry;

		// Token: 0x04002655 RID: 9813
		public float RayCast;

		// Token: 0x04002656 RID: 9814
		public float RayCastMoving;

		// Token: 0x04002657 RID: 9815
		public float Holster;

		// Token: 0x04002658 RID: 9816
		public float Unholster;

		// Token: 0x04002659 RID: 9817
		public bool TwoHanded;
	}
}
