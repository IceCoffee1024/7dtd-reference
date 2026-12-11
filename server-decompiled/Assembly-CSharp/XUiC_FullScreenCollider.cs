using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x02000EA1 RID: 3745
[Preserve]
public class XUiC_FullScreenCollider : XUiController
{
	// Token: 0x060073BB RID: 29627 RVA: 0x002C3894 File Offset: 0x002C1A94
	public override void Cleanup()
	{
		base.Cleanup();
		XUiC_FullScreenCollider.visibleInstances.Remove(this);
	}

	// Token: 0x060073BC RID: 29628 RVA: 0x002C38A8 File Offset: 0x002C1AA8
	[XuiBindEvent("OnVisiblity", null)]
	[PublicizedFrom(EAccessModifier.Private)]
	public void visibilityChanged(XUiController _sender, bool _visibleSelf, bool _visibleInScene)
	{
		if (_visibleInScene)
		{
			XUiC_FullScreenCollider.visibleInstances.Add(this);
			return;
		}
		XUiC_FullScreenCollider.visibleInstances.Remove(this);
	}

	// Token: 0x060073BD RID: 29629 RVA: 0x002C38C6 File Offset: 0x002C1AC6
	public static bool IsBlocked(XUiView _view)
	{
		return XUiC_FullScreenCollider.visibleInstances.Count != 0 && XUiC_FullScreenCollider.visibleInstances.Max.ViewComponent.Depth > _view.Depth + 5;
	}

	// Token: 0x040056AF RID: 22191
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly SortedSet<XUiC_FullScreenCollider> visibleInstances = new SortedSet<XUiC_FullScreenCollider>(XUiControllerComparerDepth.Instance);
}
