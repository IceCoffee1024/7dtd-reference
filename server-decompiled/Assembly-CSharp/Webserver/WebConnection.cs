using System;
using System.Collections.Generic;
using System.Net;
using UnityEngine;

namespace Webserver
{
	// Token: 0x02001B36 RID: 6966
	public class WebConnection : ConsoleConnectionAbstract
	{
		// Token: 0x17001A73 RID: 6771
		// (get) Token: 0x0600D15F RID: 53599 RVA: 0x004BE6EB File Offset: 0x004BC8EB
		public string SessionID { get; }

		// Token: 0x17001A74 RID: 6772
		// (get) Token: 0x0600D160 RID: 53600 RVA: 0x004BE6F3 File Offset: 0x004BC8F3
		public IPAddress Endpoint { get; }

		// Token: 0x17001A75 RID: 6773
		// (get) Token: 0x0600D161 RID: 53601 RVA: 0x004BE6FB File Offset: 0x004BC8FB
		public string Username { get; }

		// Token: 0x17001A76 RID: 6774
		// (get) Token: 0x0600D162 RID: 53602 RVA: 0x004BE703 File Offset: 0x004BC903
		public PlatformUserIdentifierAbs UserId { get; }

		// Token: 0x17001A77 RID: 6775
		// (get) Token: 0x0600D163 RID: 53603 RVA: 0x004BE70B File Offset: 0x004BC90B
		public PlatformUserIdentifierAbs CrossplatformUserId { get; }

		// Token: 0x17001A78 RID: 6776
		// (get) Token: 0x0600D164 RID: 53604 RVA: 0x004BE713 File Offset: 0x004BC913
		public TimeSpan Age
		{
			get
			{
				return DateTime.Now - this.lastAction;
			}
		}

		// Token: 0x0600D165 RID: 53605 RVA: 0x004BE728 File Offset: 0x004BC928
		public WebConnection(string _sessionId, IPAddress _endpoint, string _username, PlatformUserIdentifierAbs _userId, PlatformUserIdentifierAbs _crossUserId = null)
		{
			this.SessionID = _sessionId;
			this.Endpoint = _endpoint;
			this.Username = _username;
			this.UserId = _userId;
			this.CrossplatformUserId = _crossUserId;
			this.login = DateTime.Now;
			this.lastAction = this.login;
			this.conDescription = string.Format("WebPanel from {0}", this.Endpoint);
		}

		// Token: 0x0600D166 RID: 53606 RVA: 0x004BE78D File Offset: 0x004BC98D
		public void UpdateUsage()
		{
			this.lastAction = DateTime.Now;
		}

		// Token: 0x0600D167 RID: 53607 RVA: 0x004BE79A File Offset: 0x004BC99A
		public override string GetDescription()
		{
			return this.conDescription;
		}

		// Token: 0x0600D168 RID: 53608 RVA: 0x000027FC File Offset: 0x000009FC
		public override void SendLine(string _text)
		{
		}

		// Token: 0x0600D169 RID: 53609 RVA: 0x000027FC File Offset: 0x000009FC
		public override void SendLines(List<string> _output)
		{
		}

		// Token: 0x0600D16A RID: 53610 RVA: 0x000027FC File Offset: 0x000009FC
		public override void SendLog(string _formattedMsg, string _plainMsg, string _trace, LogType _type, DateTime _timestamp, long _uptime)
		{
		}

		// Token: 0x04009E9B RID: 40603
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly DateTime login;

		// Token: 0x04009E9C RID: 40604
		[PublicizedFrom(EAccessModifier.Private)]
		public DateTime lastAction;

		// Token: 0x04009E9D RID: 40605
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly string conDescription;
	}
}
