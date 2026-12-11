using System;
using System.Net;
using UnityEngine.Scripting;

namespace Webserver.WebAPI.APIs
{
	// Token: 0x02001B43 RID: 6979
	[Preserve]
	public class OpenAPI : AbsRestApi
	{
		// Token: 0x0600D1B8 RID: 53688 RVA: 0x004C0214 File Offset: 0x004BE414
		public OpenAPI(Web _parentWeb)
			: base(_parentWeb, null)
		{
		}

		// Token: 0x0600D1B9 RID: 53689 RVA: 0x004C0220 File Offset: 0x004BE420
		[PublicizedFrom(EAccessModifier.Protected)]
		public override void HandleRestGet(RequestContext _context)
		{
			string requestPath = _context.RequestPath;
			string text;
			if (!this.ParentWeb.OpenApiHelpers.TryGetOpenApiSpec(requestPath, out text))
			{
				WebUtils.WriteText(_context.Response, "Spec for " + requestPath + " not found", HttpStatusCode.NotFound, null);
				return;
			}
			WebUtils.WriteText(_context.Response, text, HttpStatusCode.OK, "text/x-yaml");
		}

		// Token: 0x0600D1BA RID: 53690 RVA: 0x004C0281 File Offset: 0x004BE481
		public override int DefaultPermissionLevel()
		{
			return 2000;
		}
	}
}
