using System;
using System.Collections.Generic;
using System.Net;

namespace Webserver
{
	// Token: 0x02001B27 RID: 6951
	public class ConnectionHandler
	{
		// Token: 0x0600D125 RID: 53541 RVA: 0x004BA924 File Offset: 0x004B8B24
		public WebConnection IsLoggedIn(string _sessionId, IPAddress _ip)
		{
			WebConnection webConnection;
			if (!this.connections.TryGetValue(_sessionId, out webConnection))
			{
				return null;
			}
			webConnection.UpdateUsage();
			return webConnection;
		}

		// Token: 0x0600D126 RID: 53542 RVA: 0x004BA94A File Offset: 0x004B8B4A
		public void LogOut(string _sessionId)
		{
			this.connections.Remove(_sessionId);
		}

		// Token: 0x0600D127 RID: 53543 RVA: 0x004BA95C File Offset: 0x004B8B5C
		public WebConnection LogIn(IPAddress _ip, string _username, PlatformUserIdentifierAbs _userId, PlatformUserIdentifierAbs _crossUserId = null)
		{
			string text = Guid.NewGuid().ToString();
			WebConnection webConnection = new WebConnection(text, _ip, _username, _userId, _crossUserId);
			this.connections.Add(text, webConnection);
			return webConnection;
		}

		// Token: 0x0600D128 RID: 53544 RVA: 0x004BA998 File Offset: 0x004B8B98
		public void SendLine(string _line)
		{
			foreach (KeyValuePair<string, WebConnection> keyValuePair in this.connections)
			{
				keyValuePair.Value.SendLine(_line);
			}
		}

		// Token: 0x04009E51 RID: 40529
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly Dictionary<string, WebConnection> connections = new Dictionary<string, WebConnection>();
	}
}
