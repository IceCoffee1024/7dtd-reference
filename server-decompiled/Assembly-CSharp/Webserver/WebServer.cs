using System;
using Webserver.UrlHandlers;

namespace Webserver
{
	// Token: 0x02001B38 RID: 6968
	public static class WebServer
	{
		// Token: 0x0600D16C RID: 53612 RVA: 0x004BE890 File Offset: 0x004BCA90
		public static void Init()
		{
			ModEvents.GameStartDone.RegisterHandler(new ModEvents.ModEventHandlerDelegate<ModEvents.SGameStartDoneData>(WebServer.GameStartDone));
			ModEvents.WorldShuttingDown.RegisterHandler(new ModEvents.ModEventHandlerDelegate<ModEvents.SWorldShuttingDownData>(WebServer.WorldShuttingDown));
		}

		// Token: 0x0600D16D RID: 53613 RVA: 0x004BE8BE File Offset: 0x004BCABE
		[PublicizedFrom(EAccessModifier.Private)]
		public static void GameStartDone(ref ModEvents.SGameStartDoneData _data)
		{
			if (!SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
			{
				return;
			}
			WebServer.webInstance = new Web();
			LogBuffer.Init();
			if (ItemIconHandler.Instance != null)
			{
				ThreadManager.StartCoroutine(ItemIconHandler.Instance.LoadIcons());
			}
		}

		// Token: 0x0600D16E RID: 53614 RVA: 0x004BE8F3 File Offset: 0x004BCAF3
		[PublicizedFrom(EAccessModifier.Private)]
		public static void WorldShuttingDown(ref ModEvents.SWorldShuttingDownData _data)
		{
			Web web = WebServer.webInstance;
			if (web == null)
			{
				return;
			}
			web.Disconnect();
		}

		// Token: 0x04009EAB RID: 40619
		[PublicizedFrom(EAccessModifier.Private)]
		public static Web webInstance;
	}
}
