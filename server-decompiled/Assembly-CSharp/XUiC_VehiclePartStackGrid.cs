using System;
using UnityEngine.Scripting;

// Token: 0x020010D7 RID: 4311
[Preserve]
public class XUiC_VehiclePartStackGrid : XUiC_ItemPartStackGrid
{
	// Token: 0x1700102A RID: 4138
	// (get) Token: 0x0600891F RID: 35103 RVA: 0x00081DC8 File Offset: 0x0007FFC8
	public override XUiC_ItemStack.StackLocationTypes StackLocation
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return XUiC_ItemStack.StackLocationTypes.Vehicle;
		}
	}

	// Token: 0x1700102B RID: 4139
	// (get) Token: 0x06008920 RID: 35104 RVA: 0x00348B41 File Offset: 0x00346D41
	// (set) Token: 0x06008921 RID: 35105 RVA: 0x00348B49 File Offset: 0x00346D49
	public Vehicle CurrentVehicle { get; set; }

	// Token: 0x06008922 RID: 35106 RVA: 0x00348B52 File Offset: 0x00346D52
	public override void Init()
	{
		base.Init();
	}
}
