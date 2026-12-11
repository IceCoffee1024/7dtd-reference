using System;

namespace KinematicCharacterController
{
	// Token: 0x02001DDA RID: 7642
	public enum MovementSweepState
	{
		// Token: 0x0400AA54 RID: 43604
		Initial,
		// Token: 0x0400AA55 RID: 43605
		AfterFirstHit,
		// Token: 0x0400AA56 RID: 43606
		FoundBlockingCrease,
		// Token: 0x0400AA57 RID: 43607
		FoundBlockingCorner
	}
}
