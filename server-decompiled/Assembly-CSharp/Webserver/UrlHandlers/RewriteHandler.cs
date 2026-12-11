using System;

namespace Webserver.UrlHandlers
{
	// Token: 0x02001B63 RID: 7011
	public class RewriteHandler : AbsHandler
	{
		// Token: 0x0600D26D RID: 53869 RVA: 0x004C4400 File Offset: 0x004C2600
		public RewriteHandler(string _target, bool _fixedTarget = false)
			: base(null, 0)
		{
			this.target = _target;
			this.fixedTarget = _fixedTarget;
		}

		// Token: 0x0600D26E RID: 53870 RVA: 0x004C4418 File Offset: 0x004C2618
		public override void HandleRequest(RequestContext _context)
		{
			_context.RequestPath = (this.fixedTarget ? this.target : (this.target + _context.RequestPath.Remove(0, this.urlBasePath.Length)));
			this.parent.ApplyPathHandler(_context);
		}

		// Token: 0x04009FBF RID: 40895
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly string target;

		// Token: 0x04009FC0 RID: 40896
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly bool fixedTarget;
	}
}
