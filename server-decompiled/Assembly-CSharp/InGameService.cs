using System;

// Token: 0x02001042 RID: 4162
public class InGameService
{
	// Token: 0x17000F6B RID: 3947
	// (get) Token: 0x06008310 RID: 33552 RVA: 0x0031EEBB File Offset: 0x0031D0BB
	// (set) Token: 0x06008311 RID: 33553 RVA: 0x0031EEC3 File Offset: 0x0031D0C3
	public InGameService.InGameServiceTypes ServiceType { get; set; }

	// Token: 0x17000F6C RID: 3948
	// (get) Token: 0x06008312 RID: 33554 RVA: 0x0031EECC File Offset: 0x0031D0CC
	// (set) Token: 0x06008313 RID: 33555 RVA: 0x0031EED4 File Offset: 0x0031D0D4
	public string Name { get; set; }

	// Token: 0x17000F6D RID: 3949
	// (get) Token: 0x06008314 RID: 33556 RVA: 0x0031EEDD File Offset: 0x0031D0DD
	// (set) Token: 0x06008315 RID: 33557 RVA: 0x0031EEE5 File Offset: 0x0031D0E5
	public string Description { get; set; }

	// Token: 0x17000F6E RID: 3950
	// (get) Token: 0x06008316 RID: 33558 RVA: 0x0031EEEE File Offset: 0x0031D0EE
	// (set) Token: 0x06008317 RID: 33559 RVA: 0x0031EEF6 File Offset: 0x0031D0F6
	public string Icon { get; set; }

	// Token: 0x17000F6F RID: 3951
	// (get) Token: 0x06008318 RID: 33560 RVA: 0x0031EEFF File Offset: 0x0031D0FF
	// (set) Token: 0x06008319 RID: 33561 RVA: 0x0031EF07 File Offset: 0x0031D107
	public int Price { get; set; }

	// Token: 0x0400612C RID: 24876
	public Action<bool> VisibleChangedHandler;

	// Token: 0x02001043 RID: 4163
	public enum InGameServiceTypes
	{
		// Token: 0x0400612E RID: 24878
		VendingRent
	}
}
