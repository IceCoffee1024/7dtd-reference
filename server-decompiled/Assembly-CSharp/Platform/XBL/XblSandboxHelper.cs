using System;
using System.Runtime.CompilerServices;
using Unity.XGamingRuntime;
using Unity.XGamingRuntime.Interop;

namespace Platform.XBL
{
	// Token: 0x02001C97 RID: 7319
	public class XblSandboxHelper
	{
		// Token: 0x17001B95 RID: 7061
		// (get) Token: 0x0600D8E2 RID: 55522 RVA: 0x004DB6E8 File Offset: 0x004D98E8
		public string SandboxId
		{
			get
			{
				string text = this.sandboxId;
				if (text == null)
				{
					Log.Error("[XBL] XblSandboxHelper SandboxId has not finished refreshing");
					return null;
				}
				return text;
			}
		}

		// Token: 0x0600D8E3 RID: 55523 RVA: 0x004DB70C File Offset: 0x004D990C
		public void RefreshSandboxId()
		{
			this.sandboxId = null;
			ThreadManager.AddSingleTask(new ThreadManager.TaskFunctionDelegate(this.<RefreshSandboxId>g__GetSandboxTask|3_0), null, null, true);
		}

		// Token: 0x0600D8E4 RID: 55524 RVA: 0x004DB72A File Offset: 0x004D992A
		public static EMatchmakingGroup SandboxIdToMatchmakingGroup(string sandboxId)
		{
			if (sandboxId == "CERT" || sandboxId == "CERT.DEBUG")
			{
				return EMatchmakingGroup.CertQA;
			}
			if (!(sandboxId == "RETAIL"))
			{
				return EMatchmakingGroup.Dev;
			}
			return EMatchmakingGroup.Retail;
		}

		// Token: 0x0600D8E5 RID: 55525 RVA: 0x004DB75A File Offset: 0x004D995A
		public static DLCEnvironmentFlags SandboxIdToDLCEnvironment(string sandboxId)
		{
			if (sandboxId == "CERT" || sandboxId == "CERT.DEBUG")
			{
				return DLCEnvironmentFlags.Cert;
			}
			if (!(sandboxId == "RETAIL"))
			{
				return DLCEnvironmentFlags.Dev;
			}
			return DLCEnvironmentFlags.Retail;
		}

		// Token: 0x0600D8E7 RID: 55527 RVA: 0x004DB78C File Offset: 0x004D998C
		[CompilerGenerated]
		[PublicizedFrom(EAccessModifier.Private)]
		public void <RefreshSandboxId>g__GetSandboxTask|3_0(ThreadManager.TaskInfo taskInfo)
		{
			string text;
			int num = SDK.XSystemGetXboxLiveSandboxId(out text);
			XblHelpers.LogHR(num, "XSystemGetXboxLiveSandboxId", false);
			if (Unity.XGamingRuntime.Interop.HR.SUCCEEDED(num))
			{
				Log.Out("[XBL] retrieved sandbox id: " + text);
				this.sandboxId = text;
			}
		}

		// Token: 0x0400A518 RID: 42264
		[PublicizedFrom(EAccessModifier.Private)]
		public string sandboxId;
	}
}
