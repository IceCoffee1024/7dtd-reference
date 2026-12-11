using System;
using System.Diagnostics;

// Token: 0x02000CF6 RID: 3318
public static class WaterDebug
{
	// Token: 0x17000AA6 RID: 2726
	// (get) Token: 0x0600651E RID: 25886 RVA: 0x0027D10F File Offset: 0x0027B30F
	// (set) Token: 0x0600651F RID: 25887 RVA: 0x0027D116 File Offset: 0x0027B316
	public static WaterDebugManager Manager
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000AA7 RID: 2727
	// (get) Token: 0x06006520 RID: 25888 RVA: 0x0027D11E File Offset: 0x0027B31E
	public static bool IsAvailable
	{
		get
		{
			return WaterDebug.Manager != null;
		}
	}

	// Token: 0x17000AA8 RID: 2728
	// (get) Token: 0x06006521 RID: 25889 RVA: 0x0027D128 File Offset: 0x0027B328
	// (set) Token: 0x06006522 RID: 25890 RVA: 0x0027D13A File Offset: 0x0027B33A
	public static bool RenderingEnabled
	{
		get
		{
			WaterDebugManager manager = WaterDebug.Manager;
			return manager != null && manager.RenderingEnabled;
		}
		set
		{
			if (WaterDebug.Manager != null)
			{
				WaterDebug.Manager.RenderingEnabled = value;
			}
		}
	}

	// Token: 0x06006523 RID: 25891 RVA: 0x0027D14E File Offset: 0x0027B34E
	[Conditional("UNITY_EDITOR")]
	public static void Init()
	{
		if (!WaterSimulationNative.Instance.ShouldEnable)
		{
			return;
		}
		WaterDebugPools.CreatePools();
		WaterDebug.Manager = new WaterDebugManager();
		WaterDebug.RenderingEnabled = false;
	}

	// Token: 0x06006524 RID: 25892 RVA: 0x0027D172 File Offset: 0x0027B372
	[Conditional("UNITY_EDITOR")]
	public static void InitializeForChunk(Chunk _chunk)
	{
		WaterDebugManager manager = WaterDebug.Manager;
		if (manager == null)
		{
			return;
		}
		manager.InitializeDebugRender(_chunk);
	}

	// Token: 0x06006525 RID: 25893 RVA: 0x0027D184 File Offset: 0x0027B384
	[Conditional("UNITY_EDITOR")]
	public static void Draw()
	{
		WaterDebugManager manager = WaterDebug.Manager;
		if (manager == null)
		{
			return;
		}
		manager.DebugDraw();
	}

	// Token: 0x06006526 RID: 25894 RVA: 0x0027D195 File Offset: 0x0027B395
	[Conditional("UNITY_EDITOR")]
	public static void Cleanup()
	{
		WaterDebugManager manager = WaterDebug.Manager;
		if (manager != null)
		{
			manager.Cleanup();
		}
		WaterDebugPools.Cleanup();
		WaterDebug.Manager = null;
	}
}
