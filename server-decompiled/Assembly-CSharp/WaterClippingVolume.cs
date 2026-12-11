using System;
using UnityEngine;

// Token: 0x0200152F RID: 5423
public class WaterClippingVolume
{
	// Token: 0x0600AA2F RID: 43567 RVA: 0x003F6968 File Offset: 0x003F4B68
	public void Prepare(Plane waterClipPlane)
	{
		this.waterClipPlane = waterClipPlane;
		this.isSliced = WaterClippingUtils.GetCubePlaneIntersectionEdgeLoop(waterClipPlane, ref this.intersectionPoints, out this.count);
	}

	// Token: 0x0600AA30 RID: 43568 RVA: 0x003F698C File Offset: 0x003F4B8C
	public void ApplyClipping(ref Vector3 vertLocalPos)
	{
		if (!this.isSliced)
		{
			return;
		}
		if (this.waterClipPlane.GetDistanceToPoint(vertLocalPos) > 0f)
		{
			vertLocalPos = this.waterClipPlane.ClosestPointOnPlane(vertLocalPos);
			if (!WaterClippingUtils.CubeBounds.Contains(vertLocalPos))
			{
				vertLocalPos = GeometryUtils.NearestPointOnEdgeLoop(vertLocalPos, this.intersectionPoints, this.count);
			}
			return;
		}
	}

	// Token: 0x04007DEE RID: 32238
	[PublicizedFrom(EAccessModifier.Private)]
	public Plane waterClipPlane;

	// Token: 0x04007DEF RID: 32239
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector3[] intersectionPoints = new Vector3[6];

	// Token: 0x04007DF0 RID: 32240
	[PublicizedFrom(EAccessModifier.Private)]
	public int count = -1;

	// Token: 0x04007DF1 RID: 32241
	[PublicizedFrom(EAccessModifier.Private)]
	public bool isSliced;
}
