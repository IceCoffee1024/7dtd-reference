using System;
using System.IO;
using Webserver.FileCache;
using Webserver.UrlHandlers;

namespace Webserver
{
	// Token: 0x02001B37 RID: 6967
	public class WebMod
	{
		// Token: 0x0600D16B RID: 53611 RVA: 0x004BE7A4 File Offset: 0x004BC9A4
		public WebMod(Web _parentWeb, Mod _parentMod, bool _useStaticCache)
		{
			this.ParentMod = _parentMod;
			string text = _parentMod.Path + "/WebMod";
			this.IsWebMod = Directory.Exists(text);
			if (!this.IsWebMod)
			{
				return;
			}
			this.ModUrl = "/webmods/" + _parentMod.Name + "/";
			this.ReactBundle = text + "/bundle.js";
			this.ReactBundle = (File.Exists(this.ReactBundle) ? (this.ModUrl + "bundle.js") : null);
			this.CssPath = text + "/styling.css";
			this.CssPath = (File.Exists(this.CssPath) ? (this.ModUrl + "styling.css") : null);
			_parentWeb.RegisterPathHandler(this.ModUrl, new StaticHandler(text, _useStaticCache ? new SimpleCache() : new DirectAccess(), false, null));
		}

		// Token: 0x04009EA3 RID: 40611
		[PublicizedFrom(EAccessModifier.Private)]
		public const string modsBaseUrl = "/webmods/";

		// Token: 0x04009EA4 RID: 40612
		[PublicizedFrom(EAccessModifier.Private)]
		public const string reactBundleName = "bundle.js";

		// Token: 0x04009EA5 RID: 40613
		[PublicizedFrom(EAccessModifier.Private)]
		public const string stylingFileName = "styling.css";

		// Token: 0x04009EA6 RID: 40614
		public readonly Mod ParentMod;

		// Token: 0x04009EA7 RID: 40615
		public readonly string ModUrl;

		// Token: 0x04009EA8 RID: 40616
		public readonly string ReactBundle;

		// Token: 0x04009EA9 RID: 40617
		public readonly string CssPath;

		// Token: 0x04009EAA RID: 40618
		public readonly bool IsWebMod;
	}
}
