using System;
using System.Text;
using UnityEngine.Scripting;

namespace Webserver.WebAPI
{
	// Token: 0x02001B3E RID: 6974
	[Preserve]
	public class Null : AbsWebAPI
	{
		// Token: 0x0600D19C RID: 53660 RVA: 0x004BF490 File Offset: 0x004BD690
		public Null(string _name)
			: base(_name)
		{
		}

		// Token: 0x0600D19D RID: 53661 RVA: 0x004BF49C File Offset: 0x004BD69C
		public override void HandleRequest(RequestContext _context)
		{
			_context.Response.ContentLength64 = 0L;
			_context.Response.ContentType = "text/plain";
			_context.Response.ContentEncoding = Encoding.ASCII;
			_context.Response.OutputStream.Write(Array.Empty<byte>(), 0, 0);
		}
	}
}
