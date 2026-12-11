using System;

namespace Platform.EOS
{
	// Token: 0x02001D65 RID: 7525
	public static class AntiCheatCommon
	{
		// Token: 0x0600DEC2 RID: 57026 RVA: 0x004F2A64 File Offset: 0x004F0C64
		public static void Init()
		{
			if (AntiCheatCommon.initialized)
			{
				return;
			}
			string launchArgument = GameUtils.GetLaunchArgument("debugeac");
			AntiCheatCommon.DebugEacVerbose = launchArgument != null && launchArgument == "verbose";
			AntiCheatCommon.NoEacCmdLine = GameUtils.GetLaunchArgument("noeac") != null;
			AntiCheatCommon.initialized = true;
		}

		// Token: 0x0600DEC3 RID: 57027 RVA: 0x004F2AB4 File Offset: 0x004F0CB4
		public static ClientInfo IntPtrToClientInfo(IntPtr _ptr, string _messageIfNull = null)
		{
			int num = _ptr.ToInt32();
			ClientInfo clientInfo = SingletonMonoBehaviour<ConnectionManager>.Instance.Clients.ForClientNumber(num);
			if (clientInfo == null && _messageIfNull != null)
			{
				Log.Error(string.Format(_messageIfNull, num));
			}
			return clientInfo;
		}

		// Token: 0x0600DEC4 RID: 57028 RVA: 0x004F2AF0 File Offset: 0x004F0CF0
		public static IntPtr ClientInfoToIntPtr(ClientInfo _clientInfo)
		{
			return new IntPtr(_clientInfo.ClientNumber);
		}

		// Token: 0x0400A829 RID: 43049
		[PublicizedFrom(EAccessModifier.Private)]
		public static bool initialized;

		// Token: 0x0400A82A RID: 43050
		public static bool NoEacCmdLine;

		// Token: 0x0400A82B RID: 43051
		public static bool DebugEacVerbose;

		// Token: 0x0400A82C RID: 43052
		public static readonly object LockObject = new object();
	}
}
