using System;
using UnityEngine;

// Token: 0x02000554 RID: 1364
public class POIBoundsSideHelper : MonoBehaviour
{
	// Token: 0x06002C77 RID: 11383 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Private)]
	public void Awake()
	{
	}

	// Token: 0x06002C78 RID: 11384 RVA: 0x0011A642 File Offset: 0x00118842
	public void Setup()
	{
		this.MeshRenderer = base.GetComponent<MeshRenderer>();
	}

	// Token: 0x06002C79 RID: 11385 RVA: 0x0011A650 File Offset: 0x00118850
	public void SetSize(Vector3 size)
	{
		switch (this.SideType)
		{
		case POIBoundsSideHelper.SideTypes.PositiveX:
			base.transform.localPosition = new Vector3(size.z * 0.5f, 0f, 0f);
			base.transform.localScale = new Vector3(size.x, 100f, 6f);
			return;
		case POIBoundsSideHelper.SideTypes.NegativeX:
			base.transform.localPosition = new Vector3(size.z * -0.5f, 0f, 0f);
			base.transform.localScale = new Vector3(size.x, 100f, 6f);
			return;
		case POIBoundsSideHelper.SideTypes.PositiveZ:
			base.transform.localPosition = new Vector3(0f, 0f, size.x * 0.5f);
			base.transform.localScale = new Vector3(size.z, 100f, 6f);
			return;
		case POIBoundsSideHelper.SideTypes.NegativeZ:
			base.transform.localPosition = new Vector3(0f, 0f, size.x * -0.5f);
			base.transform.localScale = new Vector3(size.z, 100f, 6f);
			return;
		default:
			return;
		}
	}

	// Token: 0x06002C7A RID: 11386 RVA: 0x0011A796 File Offset: 0x00118996
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.layer == 24)
		{
			this.Owner.AddSideEntered(this);
		}
	}

	// Token: 0x06002C7B RID: 11387 RVA: 0x0011A7B3 File Offset: 0x001189B3
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnTriggerExit(Collider other)
	{
		if (other.gameObject.layer == 24)
		{
			this.Owner.RemoveSideEntered(this);
		}
	}

	// Token: 0x0400224D RID: 8781
	public POIBoundsSideHelper.SideTypes SideType;

	// Token: 0x0400224E RID: 8782
	public POIBoundsHelper Owner;

	// Token: 0x0400224F RID: 8783
	public MeshRenderer MeshRenderer;

	// Token: 0x02000555 RID: 1365
	public enum SideTypes
	{
		// Token: 0x04002251 RID: 8785
		PositiveX,
		// Token: 0x04002252 RID: 8786
		NegativeX,
		// Token: 0x04002253 RID: 8787
		PositiveZ,
		// Token: 0x04002254 RID: 8788
		NegativeZ
	}
}
