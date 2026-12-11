using System;
using UnityEngine.Scripting;

// Token: 0x020004F9 RID: 1273
[Preserve]
public class EntityVJeep : EntityDriveable
{
	// Token: 0x06002983 RID: 10627 RVA: 0x001050FD File Offset: 0x001032FD
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void UpdateWheelsSteering()
	{
		this.wheels[0].wheelC.steerAngle = this.wheelDir;
		this.wheels[1].wheelC.steerAngle = this.wheelDir;
	}
}
