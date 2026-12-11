using System;
using Platform;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x02001205 RID: 4613
public static class GameOptionsPlatforms
{
	// Token: 0x06009369 RID: 37737 RVA: 0x0037B169 File Offset: 0x00379369
	public static float GetStreamingMipmapBudget()
	{
		return (float)SystemInfo.graphicsMemorySize * 0.9f;
	}

	// Token: 0x0600936A RID: 37738 RVA: 0x0037B178 File Offset: 0x00379378
	public static string GetItemIconFilterString()
	{
		string text = "mip0";
		if ((float)SystemInfo.graphicsMemorySize <= 3200f || SystemInfo.systemMemorySize < 6800)
		{
			text = "mip1";
		}
		return text;
	}

	// Token: 0x0600936B RID: 37739 RVA: 0x0037B1AC File Offset: 0x003793AC
	public static int CalcTextureQualityMin()
	{
		int systemMemorySize = SystemInfo.systemMemorySize;
		if (SystemInfo.graphicsMemorySize < 2400 || systemMemorySize < 4900)
		{
			return 1;
		}
		return 0;
	}

	// Token: 0x0600936C RID: 37740 RVA: 0x0037B1D8 File Offset: 0x003793D8
	public static GameOptionsPlatforms.GfxPreset CalcDefaultGfxPreset()
	{
		if ((DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX).IsCurrent())
		{
			GameOptionsPlatforms.GfxPreset gfxPreset = GameOptionsPlatforms.GfxPreset.Medium;
			float num = (float)SystemInfo.systemMemorySize;
			float num2 = (float)SystemInfo.graphicsMemorySize;
			if (!SystemInfo.operatingSystem.Contains(" Steam ") && (num2 < 2400f || num < 4800f))
			{
				gfxPreset = GameOptionsPlatforms.GfxPreset.Low;
			}
			if (num2 > 7500f && num > 5200f)
			{
				string text = SystemInfo.graphicsDeviceVendor.ToLower();
				if (text.Contains("nvidia"))
				{
					if (!GameOptionsPlatforms.FindGfxName(" 1070, 305"))
					{
						gfxPreset = GameOptionsPlatforms.GfxPreset.High;
						if (GameOptionsPlatforms.FindGfxName(" 208, 307, 308, 309, 407, 408, 409, 507, 508, 509"))
						{
							gfxPreset = GameOptionsPlatforms.GfxPreset.Ultra;
						}
					}
				}
				else if ((text == "amd" || text == "ati") && !GameOptionsPlatforms.FindGfxName("RX 570,RX 580,RX 590,RX 5500,RX 65,RX 66"))
				{
					gfxPreset = GameOptionsPlatforms.GfxPreset.High;
					if (GameOptionsPlatforms.FindGfxName(" 680, 690, 695, 770, 780, 790, 907, 908, 909"))
					{
						gfxPreset = GameOptionsPlatforms.GfxPreset.Ultra;
					}
				}
			}
			return gfxPreset;
		}
		if ((DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5).IsCurrent())
		{
			return GameOptionsPlatforms.GfxPreset.ConsolePerformance;
		}
		return GameOptionsPlatforms.GfxPreset.Medium;
	}

	// Token: 0x170011C6 RID: 4550
	// (get) Token: 0x0600936D RID: 37741 RVA: 0x0037B2AD File Offset: 0x003794AD
	public static int DefaultUpscalerMode
	{
		get
		{
			if (!FSR3.FSR3Supported())
			{
				return 4;
			}
			return 2;
		}
	}

	// Token: 0x0600936E RID: 37742 RVA: 0x0037B2BC File Offset: 0x003794BC
	[PublicizedFrom(EAccessModifier.Private)]
	public static bool FindGfxName(string names)
	{
		string text = SystemInfo.graphicsDeviceName.ToLower();
		if (text.Contains("laptop"))
		{
			return false;
		}
		string[] array = names.Split(',', StringSplitOptions.None);
		for (int i = 0; i < array.Length; i++)
		{
			if (text.Contains(array[i]))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600936F RID: 37743 RVA: 0x0037B309 File Offset: 0x00379509
	public static int ApplyTextureFilterLimit(int filter)
	{
		if ((float)SystemInfo.graphicsMemorySize < 3200f)
		{
			filter = 0;
		}
		return filter;
	}

	// Token: 0x02001206 RID: 4614
	public enum GfxPreset
	{
		// Token: 0x04006CAB RID: 27819
		Lowest,
		// Token: 0x04006CAC RID: 27820
		Low,
		// Token: 0x04006CAD RID: 27821
		Medium,
		// Token: 0x04006CAE RID: 27822
		High,
		// Token: 0x04006CAF RID: 27823
		Ultra,
		// Token: 0x04006CB0 RID: 27824
		Custom,
		// Token: 0x04006CB1 RID: 27825
		ConsolePerformance,
		// Token: 0x04006CB2 RID: 27826
		LEGACY_ConsolePerformanceFSR,
		// Token: 0x04006CB3 RID: 27827
		ConsoleQuality,
		// Token: 0x04006CB4 RID: 27828
		LEGACY_ConsoleQualityFSR,
		// Token: 0x04006CB5 RID: 27829
		Simplified = 100
	}

	// Token: 0x02001207 RID: 4615
	public static class UpscalerMode
	{
		// Token: 0x06009370 RID: 37744 RVA: 0x0037B31C File Offset: 0x0037951C
		public static string ToString(int upscalerSettingValue)
		{
			switch (upscalerSettingValue)
			{
			case 0:
				return "Off";
			case 1:
				return "FSR2";
			case 2:
				return "FSR3";
			case 3:
				return "Dynamic Resolution";
			case 4:
				return "Scale";
			case 5:
				return "DLSS";
			default:
				return "Unknown";
			}
		}

		// Token: 0x04006CB6 RID: 27830
		public const int Off = 0;

		// Token: 0x04006CB7 RID: 27831
		public const int FSR2 = 1;

		// Token: 0x04006CB8 RID: 27832
		public const int FSR3 = 2;

		// Token: 0x04006CB9 RID: 27833
		public const int DynamicResolution = 3;

		// Token: 0x04006CBA RID: 27834
		public const int Scale = 4;

		// Token: 0x04006CBB RID: 27835
		public const int DLSS = 5;
	}
}
