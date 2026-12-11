using System;
using UnityEngine;

// Token: 0x02000515 RID: 1301
public class RootTransformRefEntity : RootTransformRef
{
	// Token: 0x06002A7E RID: 10878 RVA: 0x0010CC55 File Offset: 0x0010AE55
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void Start()
	{
		if (this.RootTransform == null)
		{
			this.RootTransform = RootTransformRefEntity.FindEntityUpwards(base.transform);
		}
	}

	// Token: 0x06002A7F RID: 10879 RVA: 0x0010CC78 File Offset: 0x0010AE78
	public static RootTransformRefEntity AddIfEntity(Transform _t)
	{
		Transform transform = RootTransformRefEntity.FindEntityUpwards(_t);
		if (transform)
		{
			RootTransformRefEntity rootTransformRefEntity = _t.gameObject.AddMissingComponent<RootTransformRefEntity>();
			rootTransformRefEntity.RootTransform = transform;
			return rootTransformRefEntity;
		}
		return null;
	}

	// Token: 0x06002A80 RID: 10880 RVA: 0x0010CCA8 File Offset: 0x0010AEA8
	public static Transform FindEntityUpwards(Transform _t)
	{
		while (!_t.GetComponent<Entity>())
		{
			_t = _t.parent;
			if (!_t)
			{
				return null;
			}
		}
		return _t;
	}

	// Token: 0x06002A81 RID: 10881 RVA: 0x000027FC File Offset: 0x000009FC
	public void GunOpen()
	{
	}

	// Token: 0x06002A82 RID: 10882 RVA: 0x000027FC File Offset: 0x000009FC
	public void GunClose()
	{
	}

	// Token: 0x06002A83 RID: 10883 RVA: 0x000027FC File Offset: 0x000009FC
	public void GunRemoveRound()
	{
	}

	// Token: 0x06002A84 RID: 10884 RVA: 0x000027FC File Offset: 0x000009FC
	public void GunLoadRound()
	{
	}

	// Token: 0x06002A85 RID: 10885 RVA: 0x000027FC File Offset: 0x000009FC
	public void GunCockBack()
	{
	}

	// Token: 0x06002A86 RID: 10886 RVA: 0x000027FC File Offset: 0x000009FC
	public void GunCockForward()
	{
	}
}
