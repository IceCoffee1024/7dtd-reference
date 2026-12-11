using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Platform.Shared;
using UnityEngine;

namespace Platform
{
	// Token: 0x02001C3D RID: 7229
	public interface IPlatformApplication
	{
		// Token: 0x17001B34 RID: 6964
		// (get) Token: 0x0600D6B7 RID: 54967
		Resolution[] SupportedResolutions { get; }

		// Token: 0x17001B35 RID: 6965
		// (get) Token: 0x0600D6B8 RID: 54968
		[TupleElementNames(new string[] { "width", "height", "fullScreenMode" })]
		ValueTuple<int, int, FullScreenMode> ScreenOptions
		{
			[return: TupleElementNames(new string[] { "width", "height", "fullScreenMode" })]
			get;
		}

		// Token: 0x0600D6B9 RID: 54969
		void SetResolution(int width, int height, FullScreenMode fullscreen);

		// Token: 0x17001B36 RID: 6966
		// (get) Token: 0x0600D6BA RID: 54970
		string temporaryCachePath { get; }

		// Token: 0x0600D6BB RID: 54971
		void RestartProcess(params string[] argv);

		// Token: 0x0600D6BC RID: 54972 RVA: 0x004D37D0 File Offset: 0x004D19D0
		public static IPlatformApplication Create()
		{
			return new PlatformApplicationStandalone();
		}

		// Token: 0x0600D6BD RID: 54973 RVA: 0x004D37D7 File Offset: 0x004D19D7
		public static string JoinAndEscapeArgv(params string[] args)
		{
			if (args != null)
			{
				return string.Join<string>(' ', args.Select<string, string>(new Func<string, string>(IPlatformApplication.EscapeArg)));
			}
			return null;
		}

		// Token: 0x0600D6BE RID: 54974 RVA: 0x004D37F8 File Offset: 0x004D19F8
		public static string EscapeArg(string arg)
		{
			if (arg.Length > 0 && arg.AsSpan().IndexOfAny<char>(" \t\n\v\"") < 0)
			{
				return arg;
			}
			if (arg.Length <= 0)
			{
				return "\"\"";
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append('"');
			int num = 0;
			int num2;
			for (;;)
			{
				num2 = 0;
				while (num < arg.Length && arg[num] == '\\')
				{
					num++;
					num2++;
				}
				if (num >= arg.Length)
				{
					break;
				}
				if (arg[num] == '"')
				{
					stringBuilder.Append('\\', num2 * 2 + 1);
					stringBuilder.Append(arg[num]);
				}
				else
				{
					stringBuilder.Append('\\', num2);
					stringBuilder.Append(arg[num]);
				}
				num++;
			}
			stringBuilder.Append('\\', num2 * 2);
			stringBuilder.Append('"');
			return stringBuilder.ToString();
		}

		// Token: 0x0600D6BF RID: 54975 RVA: 0x004D38D8 File Offset: 0x004D1AD8
		RefreshRate GetCurrentRefreshRate()
		{
			return Screen.currentResolution.refreshRateRatio;
		}

		// Token: 0x0600D6C0 RID: 54976 RVA: 0x004D38F2 File Offset: 0x004D1AF2
		Resolution GetCurrentResolution()
		{
			return Screen.currentResolution;
		}

		// Token: 0x17001B37 RID: 6967
		// (get) Token: 0x0600D6C1 RID: 54977 RVA: 0x004D38F9 File Offset: 0x004D1AF9
		EnumGamePrefs VSyncCountPref
		{
			get
			{
				return EnumGamePrefs.OptionsGfxVsync;
			}
		}
	}
}
