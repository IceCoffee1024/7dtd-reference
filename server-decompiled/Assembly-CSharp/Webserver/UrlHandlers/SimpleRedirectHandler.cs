using System;

namespace Webserver.UrlHandlers
{
	// Token: 0x02001B65 RID: 7013
	public class SimpleRedirectHandler : AbsHandler
	{
		// Token: 0x0600D276 RID: 53878 RVA: 0x004C49B0 File Offset: 0x004C2BB0
		public SimpleRedirectHandler(string _target)
			: base(null, 0)
		{
			this.target = _target;
		}

		// Token: 0x0600D277 RID: 53879 RVA: 0x004C49C1 File Offset: 0x004C2BC1
		public override void HandleRequest(RequestContext _context)
		{
			_context.Response.Redirect(this.target);
		}

		// Token: 0x04009FC9 RID: 40905
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly string target;
	}
}
