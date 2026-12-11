using System;
using Platform;

// Token: 0x02001143 RID: 4419
public static class UIOptions
{
	// Token: 0x17001052 RID: 4178
	// (get) Token: 0x06008B83 RID: 35715 RVA: 0x00354354 File Offset: 0x00352554
	// (set) Token: 0x06008B84 RID: 35716 RVA: 0x0035435B File Offset: 0x0035255B
	public static OptionsVideoWindowMode OptionsVideoWindow
	{
		get
		{
			return UIOptions.optionsVideoWindow;
		}
		set
		{
			UIOptions.optionsVideoWindow = value;
			Action<OptionsVideoWindowMode> onOptionsVideoWindowChanged = UIOptions.OnOptionsVideoWindowChanged;
			if (onOptionsVideoWindowChanged == null)
			{
				return;
			}
			onOptionsVideoWindowChanged(value);
		}
	}

	// Token: 0x140000E2 RID: 226
	// (add) Token: 0x06008B85 RID: 35717 RVA: 0x00354374 File Offset: 0x00352574
	// (remove) Token: 0x06008B86 RID: 35718 RVA: 0x003543A8 File Offset: 0x003525A8
	public static event Action<OptionsVideoWindowMode> OnOptionsVideoWindowChanged;

	// Token: 0x06008B87 RID: 35719 RVA: 0x003543DB File Offset: 0x003525DB
	public static void Init()
	{
		UIOptions.optionsVideoWindow = ((DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5).IsCurrent() ? OptionsVideoWindowMode.Simplified : OptionsVideoWindowMode.Detailed);
	}

	// Token: 0x04006786 RID: 26502
	[PublicizedFrom(EAccessModifier.Private)]
	public static OptionsVideoWindowMode optionsVideoWindow;
}
