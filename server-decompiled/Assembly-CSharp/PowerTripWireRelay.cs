using System;

// Token: 0x0200092B RID: 2347
public class PowerTripWireRelay : PowerTrigger
{
	// Token: 0x17000757 RID: 1879
	// (get) Token: 0x0600436B RID: 17259 RVA: 0x000817BA File Offset: 0x0007F9BA
	public override PowerItem.PowerItemTypes PowerItemType
	{
		get
		{
			return PowerItem.PowerItemTypes.TripWireRelay;
		}
	}
}
