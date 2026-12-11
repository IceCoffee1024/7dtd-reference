using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

namespace MapRendering.Commands
{
	// Token: 0x02001B25 RID: 6949
	[Preserve]
	public class RenderMap : ConsoleCmdAbstract
	{
		// Token: 0x0600D11C RID: 53532 RVA: 0x004BA7A6 File Offset: 0x004B89A6
		[PublicizedFrom(EAccessModifier.Protected)]
		public override string getDescription()
		{
			return "render the current map to a file";
		}

		// Token: 0x0600D11D RID: 53533 RVA: 0x004BA7AD File Offset: 0x004B89AD
		[PublicizedFrom(EAccessModifier.Protected)]
		public override string[] getCommands()
		{
			return new string[] { "rendermap" };
		}

		// Token: 0x0600D11E RID: 53534 RVA: 0x004BA7BD File Offset: 0x004B89BD
		public override void Execute(List<string> _params, CommandSenderInfo _senderInfo)
		{
			if (!MapRenderer.HasInstance)
			{
				SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Renderer not enabled");
				return;
			}
			MapRenderer.Instance.RenderFullMap();
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Render map done");
		}
	}
}
