using System;
using Platform;
using UnityEngine.Scripting;

// Token: 0x02000DD9 RID: 3545
[Preserve]
public class XUiC_OptionsVideoBase : XUiC_OptionsDialogBase
{
	// Token: 0x17000BEC RID: 3052
	// (get) Token: 0x06006BEF RID: 27631 RVA: 0x002A719B File Offset: 0x002A539B
	[XuiXmlBinding("vsync_count_pref")]
	public EnumGamePrefs VSyncCountPref
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return PlatformApplicationManager.Application.VSyncCountPref;
		}
	}

	// Token: 0x17000BED RID: 3053
	// (get) Token: 0x06006BF0 RID: 27632 RVA: 0x002A71A8 File Offset: 0x002A53A8
	[XuiXmlBinding("ui_size_limited")]
	public bool UiSizeLimited
	{
		get
		{
			float num = (float)GameOptionsManager.GetUiSizeLimit();
			return GamePrefs.GetFloat(EnumGamePrefs.OptionsHudSize) > num;
		}
	}

	// Token: 0x17000BEE RID: 3054
	// (get) Token: 0x06006BF1 RID: 27633 RVA: 0x002A71C9 File Offset: 0x002A53C9
	[XuiXmlBinding("ui_size_limit")]
	public float UiSizeLimit
	{
		get
		{
			return (float)GameOptionsManager.GetUiSizeLimit();
		}
	}

	// Token: 0x17000BEF RID: 3055
	// (get) Token: 0x06006BF2 RID: 27634 RVA: 0x002A71D1 File Offset: 0x002A53D1
	[XuiXmlBinding("fov_min")]
	public int FovMin
	{
		get
		{
			return Constants.cMinCameraFieldOfView;
		}
	}

	// Token: 0x17000BF0 RID: 3056
	// (get) Token: 0x06006BF3 RID: 27635 RVA: 0x002A71D8 File Offset: 0x002A53D8
	[XuiXmlBinding("fov_max")]
	public int FovMax
	{
		get
		{
			return Constants.cMaxCameraFieldOfView;
		}
	}

	// Token: 0x17000BF1 RID: 3057
	// (get) Token: 0x06006BF4 RID: 27636 RVA: 0x002A71DF File Offset: 0x002A53DF
	[XuiXmlBinding("ui_opacity_background_min")]
	public float UiOpacityBackgroundMin
	{
		get
		{
			return Constants.cMinGlobalBackgroundOpacity;
		}
	}

	// Token: 0x17000BF2 RID: 3058
	// (get) Token: 0x06006BF5 RID: 27637 RVA: 0x002A71E6 File Offset: 0x002A53E6
	[XuiXmlBinding("ui_opacity_foreground_min")]
	public float UiOpacityForegroundMin
	{
		get
		{
			return Constants.cMinGlobalForegroundOpacity;
		}
	}
}
