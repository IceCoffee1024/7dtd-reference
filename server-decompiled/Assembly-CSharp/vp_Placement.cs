using System;
using UnityEngine;

// Token: 0x02001609 RID: 5641
public class vp_Placement
{
	// Token: 0x0600AFC1 RID: 44993 RVA: 0x00419F08 File Offset: 0x00418108
	public static bool AdjustPosition(vp_Placement p, float physicsRadius, int attempts = 1000)
	{
		attempts--;
		if (attempts > 0)
		{
			if (p.IsObstructed(physicsRadius))
			{
				Vector3 insideUnitSphere = global::UnityEngine.Random.insideUnitSphere;
				p.Position.x = p.Position.x + insideUnitSphere.x;
				p.Position.z = p.Position.z + insideUnitSphere.z;
				vp_Placement.AdjustPosition(p, physicsRadius, attempts);
			}
			return true;
		}
		Debug.LogWarning("(vp_Placement.AdjustPosition) Failed to find valid placement.");
		return false;
	}

	// Token: 0x0600AFC2 RID: 44994 RVA: 0x00419F6F File Offset: 0x0041816F
	public virtual bool IsObstructed(float physicsRadius = 1f)
	{
		return Physics.CheckSphere(this.Position, physicsRadius, 2261000);
	}

	// Token: 0x0600AFC3 RID: 44995 RVA: 0x00419F88 File Offset: 0x00418188
	public static void SnapToGround(vp_Placement p, float radius, float snapDistance)
	{
		if (snapDistance == 0f)
		{
			return;
		}
		RaycastHit raycastHit;
		Physics.SphereCast(new Ray(p.Position + Vector3.up * snapDistance, Vector3.down), radius, out raycastHit, snapDistance * 2f, 1084850184);
		if (raycastHit.collider != null)
		{
			p.Position.y = raycastHit.point.y + 0.05f;
		}
	}

	// Token: 0x040082FA RID: 33530
	public Vector3 Position = Vector3.zero;

	// Token: 0x040082FB RID: 33531
	public Quaternion Rotation = Quaternion.identity;
}
