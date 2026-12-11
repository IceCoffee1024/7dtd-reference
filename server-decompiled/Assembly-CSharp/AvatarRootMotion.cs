using System;
using UnityEngine;

// Token: 0x020000D3 RID: 211
public class AvatarRootMotion : MonoBehaviour
{
	// Token: 0x06000524 RID: 1316 RVA: 0x00023256 File Offset: 0x00021456
	public void Init(AvatarController _mainController, Animator _root)
	{
		this.mainController = _mainController;
		this.root = _root;
	}

	// Token: 0x06000525 RID: 1317 RVA: 0x00023266 File Offset: 0x00021466
	[PublicizedFrom(EAccessModifier.Protected)]
	public void OnAnimatorMove()
	{
		if (this.mainController != null && this.root != null)
		{
			this.mainController.NotifyAnimatorMove(this.root);
		}
	}

	// Token: 0x04000583 RID: 1411
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public AvatarController mainController;

	// Token: 0x04000584 RID: 1412
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public Animator root;
}
