using System;
using UnityEngine.Scripting;

// Token: 0x02000F65 RID: 3941
[Preserve]
public class XUiC_InGameHUD : XUiController
{
	// Token: 0x06007B24 RID: 31524 RVA: 0x002EAFCC File Offset: 0x002E91CC
	public override void Init()
	{
		base.Init();
		XUiController[] childrenByType = base.GetChildrenByType<XUiC_HUDStatBar>(null);
		this.statBarList = childrenByType;
		this.IsDirty = true;
	}

	// Token: 0x06007B25 RID: 31525 RVA: 0x002EAFF5 File Offset: 0x002E91F5
	public override void Update(float _dt)
	{
		base.Update(_dt);
		if (this.IsDirty)
		{
			EntityPlayerLocal entityPlayer = this.xui.playerUI.entityPlayer;
			this.IsDirty = true;
		}
	}

	// Token: 0x04005B6B RID: 23403
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiController[] statBarList;
}
