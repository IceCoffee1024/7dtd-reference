using System;
using InControl;

namespace Platform
{
	// Token: 0x02001C39 RID: 7225
	public interface IUtils
	{
		// Token: 0x0600D6A1 RID: 54945
		void Init(IPlatform _owner);

		// Token: 0x0600D6A2 RID: 54946
		bool OpenBrowser(string _url);

		// Token: 0x0600D6A3 RID: 54947
		void ControllerDisconnected(InputDevice inputDevice);

		// Token: 0x0600D6A4 RID: 54948
		string GetPlatformLanguage();

		// Token: 0x0600D6A5 RID: 54949
		string GetAppLanguage();

		// Token: 0x0600D6A6 RID: 54950
		string GetCountry();

		// Token: 0x0600D6A7 RID: 54951
		string GetStoreBranchName();

		// Token: 0x0600D6A8 RID: 54952
		void ClearTempFiles();

		// Token: 0x0600D6A9 RID: 54953
		string GetTempFileName(string prefix = "", string suffix = "");

		// Token: 0x0600D6AA RID: 54954
		bool? IsFamilyShare();

		// Token: 0x0600D6AB RID: 54955
		string GetCrossplayPlayerIcon(EPlayGroup _playGroup, bool _fetchGenericIcons, EPlatformIdentifier _nativePlatform = EPlatformIdentifier.None);
	}
}
