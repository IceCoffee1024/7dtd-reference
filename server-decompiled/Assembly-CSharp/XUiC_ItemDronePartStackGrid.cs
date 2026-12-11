using System;
using UnityEngine.Scripting;

// Token: 0x02000F4A RID: 3914
[Preserve]
public class XUiC_ItemDronePartStackGrid : XUiC_ItemPartStackGrid
{
	// Token: 0x17000E67 RID: 3687
	// (get) Token: 0x06007A3F RID: 31295 RVA: 0x002E47BA File Offset: 0x002E29BA
	// (set) Token: 0x06007A40 RID: 31296 RVA: 0x002E47C2 File Offset: 0x002E29C2
	public EntityDrone CurrentVehicle { get; set; }

	// Token: 0x06007A41 RID: 31297 RVA: 0x002E47CC File Offset: 0x002E29CC
	public override void Init()
	{
		base.Init();
		XUiController[] childrenByType = base.GetChildrenByType<XUiC_ItemDronePartStack>(null);
		this.itemControllers = childrenByType;
	}
}
