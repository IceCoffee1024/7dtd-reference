using System;
using UnityEngine;

// Token: 0x02000557 RID: 1367
public class RotateObject : MonoBehaviour
{
	// Token: 0x06002C81 RID: 11393 RVA: 0x0011AC2F File Offset: 0x00118E2F
	[PublicizedFrom(EAccessModifier.Private)]
	public void Start()
	{
		if (!this.rotateTransform)
		{
			this.rotateTransform = base.transform;
		}
	}

	// Token: 0x06002C82 RID: 11394 RVA: 0x0011AC4A File Offset: 0x00118E4A
	[PublicizedFrom(EAccessModifier.Private)]
	public void Update()
	{
		this.rotateTransform.localEulerAngles += this.RPM * (Time.deltaTime * 6f);
	}

	// Token: 0x0400225A RID: 8794
	public Transform rotateTransform;

	// Token: 0x0400225B RID: 8795
	public Vector3 RPM;
}
