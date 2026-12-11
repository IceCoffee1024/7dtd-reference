using System;
using UnityEngine.Scripting;

// Token: 0x02000FB1 RID: 4017
[Preserve]
public class XUiC_MapWaypoint : XUiController
{
	// Token: 0x06007E50 RID: 32336 RVA: 0x00300C8C File Offset: 0x002FEE8C
	public override void Init()
	{
		base.Init();
		this.waypointList = (XUiC_MapWaypointList)base.Parent.GetChildById("waypointList");
	}

	// Token: 0x06007E51 RID: 32337 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Private)]
	public void HandleWaypointSetPressed(XUiController _sender, EventArgs _e)
	{
	}

	// Token: 0x04005DAF RID: 23983
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_MapWaypointList waypointList;
}
