using System;

// Token: 0x020003A9 RID: 937
public static class DynamicMeshSettings
{
	// Token: 0x1700033F RID: 831
	// (get) Token: 0x06001BCC RID: 7116 RVA: 0x000A52F2 File Offset: 0x000A34F2
	// (set) Token: 0x06001BCD RID: 7117 RVA: 0x000A52F9 File Offset: 0x000A34F9
	public static bool UseImposterValues { get; set; } = true;

	// Token: 0x17000340 RID: 832
	// (get) Token: 0x06001BCE RID: 7118 RVA: 0x000A5301 File Offset: 0x000A3501
	// (set) Token: 0x06001BCF RID: 7119 RVA: 0x000A5308 File Offset: 0x000A3508
	public static bool OnlyPlayerAreas { get; set; } = false;

	// Token: 0x17000341 RID: 833
	// (get) Token: 0x06001BD0 RID: 7120 RVA: 0x000A5310 File Offset: 0x000A3510
	// (set) Token: 0x06001BD1 RID: 7121 RVA: 0x000A5317 File Offset: 0x000A3517
	public static int PlayerAreaChunkBuffer { get; set; } = 3;

	// Token: 0x17000342 RID: 834
	// (get) Token: 0x06001BD2 RID: 7122 RVA: 0x000A531F File Offset: 0x000A351F
	// (set) Token: 0x06001BD3 RID: 7123 RVA: 0x000A5326 File Offset: 0x000A3526
	public static int MaxViewDistance
	{
		get
		{
			return DynamicMeshSettings._maxViewDistance;
		}
		set
		{
			DynamicMeshSettings._maxViewDistance = Math.Min(3000, value);
			PrefabLODManager.lodPoiDistance = DynamicMeshSettings._maxViewDistance;
		}
	}

	// Token: 0x17000343 RID: 835
	// (get) Token: 0x06001BD4 RID: 7124 RVA: 0x000A5342 File Offset: 0x000A3542
	// (set) Token: 0x06001BD5 RID: 7125 RVA: 0x000A5349 File Offset: 0x000A3549
	public static bool NewWorldFullRegen { get; set; } = false;

	// Token: 0x06001BD6 RID: 7126 RVA: 0x000A5354 File Offset: 0x000A3554
	[PublicizedFrom(EAccessModifier.Private)]
	static DynamicMeshSettings()
	{
		GamePrefs.OnGamePrefChanged += DynamicMeshSettings.OnGamePrefChanged;
	}

	// Token: 0x06001BD7 RID: 7127 RVA: 0x000A53A6 File Offset: 0x000A35A6
	[PublicizedFrom(EAccessModifier.Private)]
	public static void OnGamePrefChanged(EnumGamePrefs _pref)
	{
		if (_pref == EnumGamePrefs.DynamicMeshDistance)
		{
			DynamicMeshSettings.MaxViewDistance = GamePrefs.GetInt(_pref);
		}
	}

	// Token: 0x06001BD8 RID: 7128 RVA: 0x000A53BC File Offset: 0x000A35BC
	public static void LogSettings()
	{
		Log.Out("Dynamic Mesh Settings");
		Log.Out("Use Imposter Values: " + DynamicMeshSettings.UseImposterValues.ToString());
		Log.Out("Only Player Areas: " + DynamicMeshSettings.OnlyPlayerAreas.ToString());
		Log.Out("Player Area Buffer: " + DynamicMeshSettings.PlayerAreaChunkBuffer.ToString());
		Log.Out("Max View Distance: " + DynamicMeshSettings.MaxViewDistance.ToString());
		Log.Out("Regen all on new world: " + DynamicMeshSettings.NewWorldFullRegen.ToString());
	}

	// Token: 0x06001BD9 RID: 7129 RVA: 0x000027FC File Offset: 0x000009FC
	public static void Validate()
	{
	}

	// Token: 0x040011F6 RID: 4598
	public static int MaxRegionMeshData = 1;

	// Token: 0x040011F7 RID: 4599
	public static int MaxRegionLoadMsPerFrame = 2;

	// Token: 0x040011F8 RID: 4600
	public static int MaxDyMeshData = 3;

	// Token: 0x040011FC RID: 4604
	[PublicizedFrom(EAccessModifier.Private)]
	public static int _maxViewDistance = 1000;
}
