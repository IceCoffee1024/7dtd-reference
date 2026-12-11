using System;
using System.Globalization;
using System.Net;

namespace Twitch
{
	// Token: 0x0200184D RID: 6221
	public class TwitchExtensionCommand
	{
		// Token: 0x0600C06F RID: 49263 RVA: 0x0046D940 File Offset: 0x0046BB40
		public TwitchExtensionCommand(HttpListenerRequest _req)
		{
			this.userId = StringParsers.ParseSInt32(_req.QueryString.Get(0), 0, -1, NumberStyles.Integer);
			this.command = "#" + _req.QueryString.Get(1);
			this.id = StringParsers.ParseSInt32(_req.QueryString.Get(2), 0, -1, NumberStyles.Integer);
			this.isRerun = StringParsers.ParseBool(_req.QueryString.Get(3), 0, -1, true);
			Log.Out(string.Format("{0}: {1} : {2}", this.userId, this.command, this.id));
		}

		// Token: 0x0400900C RID: 36876
		public int userId;

		// Token: 0x0400900D RID: 36877
		public string command;

		// Token: 0x0400900E RID: 36878
		public int id;

		// Token: 0x0400900F RID: 36879
		public bool isRerun;
	}
}
