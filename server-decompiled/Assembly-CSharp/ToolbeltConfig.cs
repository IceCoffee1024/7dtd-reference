using System;

// Token: 0x02000592 RID: 1426
public class ToolbeltConfig
{
	// Token: 0x1700051D RID: 1309
	// (get) Token: 0x06002EF5 RID: 12021 RVA: 0x00129543 File Offset: 0x00127743
	// (set) Token: 0x06002EF6 RID: 12022 RVA: 0x0012954A File Offset: 0x0012774A
	public static ToolbeltConfig GameConfig { get; set; } = new ToolbeltConfig();

	// Token: 0x1700051E RID: 1310
	// (get) Token: 0x06002EF7 RID: 12023 RVA: 0x00129552 File Offset: 0x00127752
	// (set) Token: 0x06002EF8 RID: 12024 RVA: 0x00129559 File Offset: 0x00127759
	public static ToolbeltConfig EditorConfig { get; set; } = new ToolbeltConfig();

	// Token: 0x1700051F RID: 1311
	// (get) Token: 0x06002EF9 RID: 12025 RVA: 0x00129561 File Offset: 0x00127761
	public static ToolbeltConfig CurrentConfig
	{
		get
		{
			if (PrefabEditModeManager.Instance == null || !PrefabEditModeManager.Instance.IsActive())
			{
				return ToolbeltConfig.GameConfig;
			}
			return ToolbeltConfig.EditorConfig;
		}
	}

	// Token: 0x17000520 RID: 1312
	// (get) Token: 0x06002EFA RID: 12026 RVA: 0x00129581 File Offset: 0x00127781
	// (set) Token: 0x06002EFB RID: 12027 RVA: 0x00129589 File Offset: 0x00127789
	public int SlotsPerBar { get; set; } = 10;

	// Token: 0x17000521 RID: 1313
	// (get) Token: 0x06002EFC RID: 12028 RVA: 0x00129592 File Offset: 0x00127792
	// (set) Token: 0x06002EFD RID: 12029 RVA: 0x0012959A File Offset: 0x0012779A
	public int BarsPerPage { get; set; } = 1;

	// Token: 0x17000522 RID: 1314
	// (get) Token: 0x06002EFE RID: 12030 RVA: 0x001295A3 File Offset: 0x001277A3
	// (set) Token: 0x06002EFF RID: 12031 RVA: 0x001295AB File Offset: 0x001277AB
	public int PageCount { get; set; } = 1;

	// Token: 0x17000523 RID: 1315
	// (get) Token: 0x06002F00 RID: 12032 RVA: 0x001295B4 File Offset: 0x001277B4
	public int SlotsPerPage
	{
		get
		{
			return this.BarsPerPage * this.SlotsPerBar;
		}
	}

	// Token: 0x17000524 RID: 1316
	// (get) Token: 0x06002F01 RID: 12033 RVA: 0x001295C3 File Offset: 0x001277C3
	public int TotalSlots
	{
		get
		{
			return this.SlotsPerBar * this.BarsPerPage * this.PageCount;
		}
	}
}
