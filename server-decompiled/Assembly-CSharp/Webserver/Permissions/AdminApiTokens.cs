using System;
using System.Collections.Generic;
using System.Xml;

namespace Webserver.Permissions
{
	// Token: 0x02001B6D RID: 7021
	public class AdminApiTokens : AdminSectionAbs
	{
		// Token: 0x17001A90 RID: 6800
		// (get) Token: 0x0600D296 RID: 53910 RVA: 0x004C5707 File Offset: 0x004C3907
		public static AdminApiTokens Instance
		{
			get
			{
				return GameManager.Instance.adminTools.ApiTokens;
			}
		}

		// Token: 0x0600D297 RID: 53911 RVA: 0x004C5718 File Offset: 0x004C3918
		public AdminApiTokens(AdminTools _parent)
			: base(_parent, "apitokens")
		{
		}

		// Token: 0x0600D298 RID: 53912 RVA: 0x004C5731 File Offset: 0x004C3931
		public override void Clear()
		{
			this.tokens.Clear();
		}

		// Token: 0x0600D299 RID: 53913 RVA: 0x004C5740 File Offset: 0x004C3940
		[PublicizedFrom(EAccessModifier.Protected)]
		public override void ParseElement(XmlElement _childElement)
		{
			AdminApiTokens.ApiToken apiToken;
			if (AdminApiTokens.ApiToken.TryParse(_childElement, out apiToken))
			{
				this.tokens[apiToken.Name] = apiToken;
			}
		}

		// Token: 0x0600D29A RID: 53914 RVA: 0x004C576C File Offset: 0x004C396C
		public override void Save(XmlElement _root)
		{
			XmlElement xmlElement = _root.AddXmlElement(this.SectionTypeName);
			xmlElement.AddXmlComment(" <token name=\"adminuser1\" secret=\"supersecrettoken\" permission_level=\"0\" /> ");
			foreach (KeyValuePair<string, AdminApiTokens.ApiToken> keyValuePair in this.tokens)
			{
				string text;
				AdminApiTokens.ApiToken apiToken;
				keyValuePair.Deconstruct(out text, out apiToken);
				AdminApiTokens.ApiToken apiToken2 = apiToken;
				apiToken2.ToXml(xmlElement);
			}
		}

		// Token: 0x0600D29B RID: 53915 RVA: 0x004C57E8 File Offset: 0x004C39E8
		public void AddToken(string _name, string _secret, int _permissionLevel)
		{
			AdminTools parent = this.Parent;
			lock (parent)
			{
				AdminApiTokens.ApiToken apiToken = new AdminApiTokens.ApiToken(_name, _secret, _permissionLevel);
				this.tokens[_name] = apiToken;
				this.Parent.Save();
			}
		}

		// Token: 0x0600D29C RID: 53916 RVA: 0x004C5844 File Offset: 0x004C3A44
		public bool RemoveToken(string _name)
		{
			AdminTools parent = this.Parent;
			bool flag3;
			lock (parent)
			{
				bool flag2 = this.tokens.Remove(_name);
				if (flag2)
				{
					this.Parent.Save();
				}
				flag3 = flag2;
			}
			return flag3;
		}

		// Token: 0x0600D29D RID: 53917 RVA: 0x004C589C File Offset: 0x004C3A9C
		public Dictionary<string, AdminApiTokens.ApiToken> GetTokens()
		{
			AdminTools parent = this.Parent;
			Dictionary<string, AdminApiTokens.ApiToken> dictionary;
			lock (parent)
			{
				dictionary = this.tokens;
			}
			return dictionary;
		}

		// Token: 0x0600D29E RID: 53918 RVA: 0x004C58E0 File Offset: 0x004C3AE0
		public int GetPermissionLevel(string _name, string _secret)
		{
			AdminTools parent = this.Parent;
			int num;
			lock (parent)
			{
				AdminApiTokens.ApiToken apiToken;
				if (this.tokens.TryGetValue(_name, out apiToken) && apiToken.Secret == _secret)
				{
					num = apiToken.PermissionLevel;
				}
				else if (this.IsCommandlineToken(_name, _secret))
				{
					num = 0;
				}
				else
				{
					num = int.MaxValue;
				}
			}
			return num;
		}

		// Token: 0x0600D29F RID: 53919 RVA: 0x004C5958 File Offset: 0x004C3B58
		[PublicizedFrom(EAccessModifier.Private)]
		public bool IsCommandlineToken(string _name, string _secret)
		{
			if (!this.commandlineChecked)
			{
				this.commandlineTokenName = GameUtils.GetLaunchArgument("webapitokenname");
				this.commandlineTokenSecret = GameUtils.GetLaunchArgument("webapitokensecret");
				this.commandlineChecked = true;
			}
			return !string.IsNullOrEmpty(this.commandlineTokenName) && !string.IsNullOrEmpty(this.commandlineTokenSecret) && _name == this.commandlineTokenName && _secret == this.commandlineTokenSecret;
		}

		// Token: 0x04009FEF RID: 40943
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly Dictionary<string, AdminApiTokens.ApiToken> tokens = new CaseInsensitiveStringDictionary<AdminApiTokens.ApiToken>();

		// Token: 0x04009FF0 RID: 40944
		[PublicizedFrom(EAccessModifier.Private)]
		public bool commandlineChecked;

		// Token: 0x04009FF1 RID: 40945
		[PublicizedFrom(EAccessModifier.Private)]
		public string commandlineTokenName;

		// Token: 0x04009FF2 RID: 40946
		[PublicizedFrom(EAccessModifier.Private)]
		public string commandlineTokenSecret;

		// Token: 0x02001B6E RID: 7022
		public readonly struct ApiToken
		{
			// Token: 0x0600D2A0 RID: 53920 RVA: 0x004C59CC File Offset: 0x004C3BCC
			public ApiToken(string _name, string _secret, int _permissionLevel)
			{
				this.Name = _name;
				this.Secret = _secret;
				this.PermissionLevel = _permissionLevel;
			}

			// Token: 0x0600D2A1 RID: 53921 RVA: 0x004C59E4 File Offset: 0x004C3BE4
			public void ToXml(XmlElement _parent)
			{
				_parent.AddXmlElement("token").SetAttrib("name", this.Name).SetAttrib("secret", this.Secret)
					.SetAttrib("permission_level", this.PermissionLevel.ToString());
			}

			// Token: 0x0600D2A2 RID: 53922 RVA: 0x004C5A38 File Offset: 0x004C3C38
			public static bool TryParse(XmlElement _element, out AdminApiTokens.ApiToken _result)
			{
				_result = default(AdminApiTokens.ApiToken);
				string text;
				if (!_element.TryGetAttribute("name", out text))
				{
					Log.Warning("[Web] [Perms] Ignoring apitoken-entry because of missing 'name' attribute: " + _element.OuterXml);
					return false;
				}
				string text2;
				if (!_element.TryGetAttribute("secret", out text2))
				{
					Log.Warning("[Web] [Perms] Ignoring apitoken-entry because of missing 'secret' attribute: " + _element.OuterXml);
					return false;
				}
				string text3;
				if (!_element.TryGetAttribute("permission_level", out text3))
				{
					Log.Warning("[Web] [Perms] Ignoring apitoken-entry because of missing 'permission_level' attribute: " + _element.OuterXml);
					return false;
				}
				int num;
				if (!int.TryParse(text3, out num))
				{
					Log.Warning("[Web] [Perms] Ignoring apitoken-entry because of invalid (non-numeric) value for 'permission_level' attribute: " + _element.OuterXml);
					return false;
				}
				_result = new AdminApiTokens.ApiToken(text, text2, num);
				return true;
			}

			// Token: 0x04009FF3 RID: 40947
			public readonly string Name;

			// Token: 0x04009FF4 RID: 40948
			public readonly string Secret;

			// Token: 0x04009FF5 RID: 40949
			public readonly int PermissionLevel;
		}
	}
}
