using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x02000F62 RID: 3938
[Preserve]
public class XUiC_InfoWindow : XUiController
{
	// Token: 0x06007B00 RID: 31488 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void Deselect()
	{
	}

	// Token: 0x06007B01 RID: 31489 RVA: 0x002EA22E File Offset: 0x002E842E
	public override void Init()
	{
		base.Init();
		base.OnVisiblity += this.OnVisibilityChanged;
	}

	// Token: 0x06007B02 RID: 31490 RVA: 0x002EA248 File Offset: 0x002E8448
	public override void Cleanup()
	{
		base.Cleanup();
		base.OnVisiblity -= this.OnVisibilityChanged;
	}

	// Token: 0x06007B03 RID: 31491 RVA: 0x002EA264 File Offset: 0x002E8464
	public void OnVisibilityChanged(XUiController _sender, bool _visibleSelf, bool _visibleInScene)
	{
		bool flag = this.windowGroup == null || this.windowGroup.isShowing;
		if (_visibleInScene)
		{
			List<XUiC_InfoWindow> childrenByType = this.xui.GetChildrenByType<XUiC_InfoWindow>();
			for (int i = 0; i < childrenByType.Count; i++)
			{
				if (childrenByType[i] != this && (flag || !childrenByType[i].windowGroup.isShowing))
				{
					childrenByType[i].ViewComponent.IsVisible = false;
				}
			}
			return;
		}
		this.Deselect();
	}
}
