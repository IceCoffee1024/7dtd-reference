using System;
using Webserver.Permissions;

namespace Webserver.WebAPI
{
	// Token: 0x02001B3B RID: 6971
	public abstract class AbsWebAPI
	{
		// Token: 0x0600D188 RID: 53640 RVA: 0x004BEFC5 File Offset: 0x004BD1C5
		[PublicizedFrom(EAccessModifier.Protected)]
		public AbsWebAPI(string _name = null)
			: this(null, _name)
		{
		}

		// Token: 0x0600D189 RID: 53641 RVA: 0x004BEFD0 File Offset: 0x004BD1D0
		[PublicizedFrom(EAccessModifier.Protected)]
		public AbsWebAPI(Web _parentWeb, string _name = null)
		{
			this.Name = _name ?? base.GetType().Name;
			this.ParentWeb = _parentWeb;
			this.CachedApiModuleName = "webapi." + this.Name;
			this.RegisterPermissions();
		}

		// Token: 0x0600D18A RID: 53642 RVA: 0x004BF01C File Offset: 0x004BD21C
		[PublicizedFrom(EAccessModifier.Protected)]
		public virtual void RegisterPermissions()
		{
			AdminWebModules.Instance.AddKnownModule(new AdminWebModules.WebModule(this.CachedApiModuleName, this.DefaultPermissionLevel(), true));
		}

		// Token: 0x0600D18B RID: 53643
		public abstract void HandleRequest(RequestContext _context);

		// Token: 0x0600D18C RID: 53644 RVA: 0x004BF03A File Offset: 0x004BD23A
		public virtual bool Authorized(RequestContext _context)
		{
			return AdminWebModules.Instance.GetModule(this.CachedApiModuleName).LevelGlobal >= _context.PermissionLevel;
		}

		// Token: 0x0600D18D RID: 53645 RVA: 0x00010C96 File Offset: 0x0000EE96
		public virtual int DefaultPermissionLevel()
		{
			return 0;
		}

		// Token: 0x04009EBC RID: 40636
		public readonly string Name;

		// Token: 0x04009EBD RID: 40637
		[PublicizedFrom(EAccessModifier.Protected)]
		public readonly Web ParentWeb;

		// Token: 0x04009EBE RID: 40638
		[PublicizedFrom(EAccessModifier.Protected)]
		public readonly string CachedApiModuleName;
	}
}
