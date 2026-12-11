using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

namespace MapRendering.Commands
{
	// Token: 0x02001B24 RID: 6948
	[Preserve]
	public class EnableRendering : ConsoleCmdAbstract
	{
		// Token: 0x0600D117 RID: 53527 RVA: 0x004BA6F0 File Offset: 0x004B88F0
		[PublicizedFrom(EAccessModifier.Protected)]
		public override string getDescription()
		{
			return "Disable live map rendering";
		}

		// Token: 0x0600D118 RID: 53528 RVA: 0x004BA6F7 File Offset: 0x004B88F7
		[PublicizedFrom(EAccessModifier.Protected)]
		public override string getHelp()
		{
			return "\r\n\t\t\t|Usage:\r\n\t\t\t|  1. enablerendering\r\n\t\t\t|  2. enablerendering <0/1>\r\n\t\t\t|1. Show current state of renderer\r\n\t\t\t|2. Disable/enable renderer\r\n\t\t\t|NOTE: This command can only turn the renderer off, it can not turn it on if it is not enabled in the serverconfig!\r\n\t\t\t".Unindent(true);
		}

		// Token: 0x0600D119 RID: 53529 RVA: 0x004BA704 File Offset: 0x004B8904
		[PublicizedFrom(EAccessModifier.Protected)]
		public override string[] getCommands()
		{
			return new string[] { "enablerendering" };
		}

		// Token: 0x0600D11A RID: 53530 RVA: 0x004BA714 File Offset: 0x004B8914
		public override void Execute(List<string> _params, CommandSenderInfo _senderInfo)
		{
			if (_params.Count != 1)
			{
				SingletonMonoBehaviour<SdtdConsole>.Instance.Output(string.Format("Current state: {0}{1}", MapRenderer.Enabled && MapRenderer.renderingEnabled, (!MapRenderer.Enabled) ? " (disabled by serverconfig!)" : ""));
				return;
			}
			MapRenderer.renderingEnabled = _params[0].Equals("1");
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output(string.Format("Set live map rendering to {0}", _params[0].Equals("1")));
		}
	}
}
