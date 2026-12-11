using System;
using UnityEngine;

// Token: 0x020014CD RID: 5325
public class RootTransformRefParent : RootTransformRef
{
	// Token: 0x0600A69A RID: 42650 RVA: 0x003E1F68 File Offset: 0x003E0168
	[PublicizedFrom(EAccessModifier.Protected)]
	public void Awake()
	{
		if (this.RootTransform)
		{
			return;
		}
		this.RootTransform = this.FindTopTransform(base.transform);
	}

	// Token: 0x0600A69B RID: 42651 RVA: 0x003E1F8C File Offset: 0x003E018C
	[PublicizedFrom(EAccessModifier.Private)]
	public Transform FindTopTransform(Transform _t)
	{
		Transform parent;
		while ((parent = _t.parent) != null)
		{
			_t = parent;
		}
		return _t;
	}

	// Token: 0x0600A69C RID: 42652 RVA: 0x003E1FB0 File Offset: 0x003E01B0
	public static Transform FindRoot(Transform _t)
	{
		Transform transform = _t;
		RootTransformRefParent rootTransformRefParent;
		while (!transform.TryGetComponent<RootTransformRefParent>(out rootTransformRefParent))
		{
			transform = transform.parent;
			if (!transform)
			{
				return _t;
			}
		}
		return rootTransformRefParent.RootTransform;
	}
}
