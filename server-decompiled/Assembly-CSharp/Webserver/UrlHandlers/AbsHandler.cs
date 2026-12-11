using System;
using Webserver.Permissions;

namespace Webserver.UrlHandlers
{
	// Token: 0x02001B5C RID: 7004
	public abstract class AbsHandler
	{
		// Token: 0x17001A88 RID: 6792
		// (get) Token: 0x0600D240 RID: 53824 RVA: 0x004C33D1 File Offset: 0x004C15D1
		public string UrlBasePath
		{
			get
			{
				return this.urlBasePath;
			}
		}

		// Token: 0x0600D241 RID: 53825 RVA: 0x004C33D9 File Offset: 0x004C15D9
		[PublicizedFrom(EAccessModifier.Protected)]
		public AbsHandler(string _moduleName, int _defaultPermissionLevel = 0)
		{
			this.ModuleName = _moduleName;
			AdminWebModules.Instance.AddKnownModule(new AdminWebModules.WebModule(_moduleName, _defaultPermissionLevel, true));
		}

		// Token: 0x0600D242 RID: 53826
		public abstract void HandleRequest(RequestContext _context);

		// Token: 0x0600D243 RID: 53827 RVA: 0x004C33FA File Offset: 0x004C15FA
		public virtual bool IsAuthorizedForHandler(RequestContext _context)
		{
			return this.ModuleName == null || AdminWebModules.Instance.ModuleAllowedWithLevel(this.ModuleName, _context.PermissionLevel);
		}

		// Token: 0x0600D244 RID: 53828 RVA: 0x000027FC File Offset: 0x000009FC
		public virtual void Shutdown()
		{
		}

		// Token: 0x0600D245 RID: 53829 RVA: 0x004C341C File Offset: 0x004C161C
		public virtual void SetBasePathAndParent(Web _parent, string _relativePath)
		{
			this.parent = _parent;
			this.urlBasePath = _relativePath;
			this.parent.OpenApiHelpers.LoadOpenApiSpec(this);
		}

		// Token: 0x04009F88 RID: 40840
		public readonly string ModuleName;

		// Token: 0x04009F89 RID: 40841
		[PublicizedFrom(EAccessModifier.Protected)]
		public string urlBasePath;

		// Token: 0x04009F8A RID: 40842
		[PublicizedFrom(EAccessModifier.Protected)]
		public Web parent;
	}
}
