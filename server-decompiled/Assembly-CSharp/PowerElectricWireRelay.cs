using System;

// Token: 0x0200092C RID: 2348
public class PowerElectricWireRelay : PowerConsumer
{
	// Token: 0x17000758 RID: 1880
	// (get) Token: 0x0600436D RID: 17261 RVA: 0x001332FD File Offset: 0x001314FD
	public override PowerItem.PowerItemTypes PowerItemType
	{
		get
		{
			return PowerItem.PowerItemTypes.ElectricWireRelay;
		}
	}
}
