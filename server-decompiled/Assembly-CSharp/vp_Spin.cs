using System;
using UnityEngine;

// Token: 0x020015B4 RID: 5556
public class vp_Spin : MonoBehaviour
{
	// Token: 0x0600AD52 RID: 44370 RVA: 0x0040B039 File Offset: 0x00409239
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void Start()
	{
		this.m_Transform = base.transform;
	}

	// Token: 0x0600AD53 RID: 44371 RVA: 0x0040B047 File Offset: 0x00409247
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void Update()
	{
		this.m_Transform.Rotate(this.RotationSpeed * Time.deltaTime);
	}

	// Token: 0x04008038 RID: 32824
	public Vector3 RotationSpeed = new Vector3(0f, 90f, 0f);

	// Token: 0x04008039 RID: 32825
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public Transform m_Transform;
}
