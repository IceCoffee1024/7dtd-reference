using System;
using UnityEngine;

// Token: 0x020015BA RID: 5562
public class vp_Gizmo : MonoBehaviour
{
	// Token: 0x0600AD82 RID: 44418 RVA: 0x0040BD5C File Offset: 0x00409F5C
	public void OnDrawGizmos()
	{
		Vector3 center = base.GetComponent<Collider>().bounds.center;
		Vector3 size = base.GetComponent<Collider>().bounds.size;
		Gizmos.color = this.gizmoColor;
		Gizmos.DrawCube(center, size);
		Gizmos.color = new Color(0f, 0f, 0f, 1f);
		Gizmos.DrawLine(Vector3.zero, Vector3.forward);
	}

	// Token: 0x0600AD83 RID: 44419 RVA: 0x0040BDD0 File Offset: 0x00409FD0
	public void OnDrawGizmosSelected()
	{
		Vector3 center = base.GetComponent<Collider>().bounds.center;
		Vector3 size = base.GetComponent<Collider>().bounds.size;
		Gizmos.color = this.selectedGizmoColor;
		Gizmos.DrawCube(center, size);
		Gizmos.color = new Color(0f, 0f, 0f, 1f);
		Gizmos.DrawLine(Vector3.zero, Vector3.forward);
	}

	// Token: 0x04008057 RID: 32855
	public Color gizmoColor = new Color(1f, 1f, 1f, 0.4f);

	// Token: 0x04008058 RID: 32856
	public Color selectedGizmoColor = new Color(1f, 1f, 1f, 0.4f);
}
