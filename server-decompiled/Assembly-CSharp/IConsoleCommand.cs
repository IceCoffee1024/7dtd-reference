using System;
using System.Collections.Generic;
using Platform;
using UnityEngine.Scripting;

// Token: 0x020002CA RID: 714
[Preserve]
public interface IConsoleCommand
{
	// Token: 0x1700023A RID: 570
	// (get) Token: 0x0600148C RID: 5260
	bool IsExecuteOnClient { get; }

	// Token: 0x1700023B RID: 571
	// (get) Token: 0x0600148D RID: 5261
	int DefaultPermissionLevel { get; }

	// Token: 0x1700023C RID: 572
	// (get) Token: 0x0600148E RID: 5262
	bool AllowedInMainMenu { get; }

	// Token: 0x1700023D RID: 573
	// (get) Token: 0x0600148F RID: 5263
	DeviceFlag AllowedDeviceTypes { get; }

	// Token: 0x1700023E RID: 574
	// (get) Token: 0x06001490 RID: 5264
	DeviceFlag AllowedDeviceTypesClient { get; }

	// Token: 0x1700023F RID: 575
	// (get) Token: 0x06001491 RID: 5265 RVA: 0x0007CB4C File Offset: 0x0007AD4C
	bool CanExecuteForDevice
	{
		get
		{
			if (!Submission.Enabled)
			{
				return true;
			}
			if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsClient)
			{
				return this.AllowedDeviceTypesClient.IsCurrent();
			}
			return this.AllowedDeviceTypes.IsCurrent();
		}
	}

	// Token: 0x06001492 RID: 5266
	string[] GetCommands();

	// Token: 0x17000240 RID: 576
	// (get) Token: 0x06001493 RID: 5267
	string PrimaryCommand { get; }

	// Token: 0x06001494 RID: 5268
	string GetDescription();

	// Token: 0x06001495 RID: 5269
	string GetHelp();

	// Token: 0x06001496 RID: 5270
	void Execute(List<string> _params, CommandSenderInfo _senderInfo);
}
