using System;
using System.Collections.Generic;
using Platform;

// Token: 0x020001DF RID: 479
public abstract class ConsoleCmdAbstract : IConsoleCommand
{
	// Token: 0x17000126 RID: 294
	// (get) Token: 0x06000EBC RID: 3772 RVA: 0x00010C96 File Offset: 0x0000EE96
	public virtual bool IsExecuteOnClient
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000127 RID: 295
	// (get) Token: 0x06000EBD RID: 3773 RVA: 0x00010C96 File Offset: 0x0000EE96
	public virtual int DefaultPermissionLevel
	{
		get
		{
			return 0;
		}
	}

	// Token: 0x17000128 RID: 296
	// (get) Token: 0x06000EBE RID: 3774 RVA: 0x00010C96 File Offset: 0x0000EE96
	public virtual bool AllowedInMainMenu
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000129 RID: 297
	// (get) Token: 0x06000EBF RID: 3775 RVA: 0x0006046D File Offset: 0x0005E66D
	public virtual DeviceFlag AllowedDeviceTypes
	{
		get
		{
			return DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX;
		}
	}

	// Token: 0x1700012A RID: 298
	// (get) Token: 0x06000EC0 RID: 3776 RVA: 0x0006046D File Offset: 0x0005E66D
	public virtual DeviceFlag AllowedDeviceTypesClient
	{
		get
		{
			return DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX;
		}
	}

	// Token: 0x06000EC1 RID: 3777 RVA: 0x0000640C File Offset: 0x0000460C
	public ConsoleCmdAbstract()
	{
	}

	// Token: 0x06000EC2 RID: 3778
	[PublicizedFrom(EAccessModifier.Protected)]
	public abstract string[] getCommands();

	// Token: 0x06000EC3 RID: 3779 RVA: 0x00060470 File Offset: 0x0005E670
	public virtual string[] GetCommands()
	{
		string[] array;
		if ((array = this.commandNamesCache) == null)
		{
			array = (this.commandNamesCache = this.getCommands());
		}
		return array;
	}

	// Token: 0x1700012B RID: 299
	// (get) Token: 0x06000EC4 RID: 3780 RVA: 0x00060498 File Offset: 0x0005E698
	public virtual string PrimaryCommand
	{
		get
		{
			string text;
			if ((text = this.primaryCommand) == null)
			{
				text = (this.primaryCommand = this.GetCommands()[0]);
			}
			return text;
		}
	}

	// Token: 0x06000EC5 RID: 3781
	[PublicizedFrom(EAccessModifier.Protected)]
	public abstract string getDescription();

	// Token: 0x06000EC6 RID: 3782 RVA: 0x000604C0 File Offset: 0x0005E6C0
	public virtual string GetDescription()
	{
		string text;
		if ((text = this.commandDescriptionCache) == null)
		{
			text = (this.commandDescriptionCache = this.getDescription());
		}
		return text;
	}

	// Token: 0x06000EC7 RID: 3783 RVA: 0x0001FF22 File Offset: 0x0001E122
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual string getHelp()
	{
		return null;
	}

	// Token: 0x06000EC8 RID: 3784 RVA: 0x000604E8 File Offset: 0x0005E6E8
	public virtual string GetHelp()
	{
		string text;
		if ((text = this.commandHelpCache) == null)
		{
			text = (this.commandHelpCache = this.getHelp());
		}
		return text;
	}

	// Token: 0x06000EC9 RID: 3785
	public abstract void Execute(List<string> _params, CommandSenderInfo _senderInfo);

	// Token: 0x04000C85 RID: 3205
	[PublicizedFrom(EAccessModifier.Private)]
	public string[] commandNamesCache;

	// Token: 0x04000C86 RID: 3206
	[PublicizedFrom(EAccessModifier.Private)]
	public string commandDescriptionCache;

	// Token: 0x04000C87 RID: 3207
	[PublicizedFrom(EAccessModifier.Private)]
	public string commandHelpCache;

	// Token: 0x04000C88 RID: 3208
	[PublicizedFrom(EAccessModifier.Private)]
	public string primaryCommand;
}
