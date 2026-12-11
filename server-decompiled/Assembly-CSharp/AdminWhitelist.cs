using System;
using System.Collections.Generic;
using System.Xml;

// Token: 0x02000092 RID: 146
public class AdminWhitelist : AdminSectionAbs
{
	// Token: 0x060002DE RID: 734 RVA: 0x00016188 File Offset: 0x00014388
	public AdminWhitelist(AdminTools _parent)
		: base(_parent, "whitelist")
	{
	}

	// Token: 0x060002DF RID: 735 RVA: 0x000161AC File Offset: 0x000143AC
	public override void Clear()
	{
		this.whitelistedUsers.Clear();
		this.whitelistedGroups.Clear();
	}

	// Token: 0x060002E0 RID: 736 RVA: 0x000161C4 File Offset: 0x000143C4
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void ParseElement(XmlElement _childElement)
	{
		AdminWhitelist.WhitelistUser whitelistUser;
		if (_childElement.Name == "group")
		{
			AdminWhitelist.WhitelistGroup whitelistGroup;
			if (AdminWhitelist.WhitelistGroup.TryParse(_childElement, out whitelistGroup))
			{
				this.whitelistedGroups[whitelistGroup.SteamIdGroup] = whitelistGroup;
				return;
			}
		}
		else if (AdminWhitelist.WhitelistUser.TryParse(_childElement, out whitelistUser))
		{
			this.whitelistedUsers[whitelistUser.UserIdentifier] = whitelistUser;
		}
	}

	// Token: 0x060002E1 RID: 737 RVA: 0x0001621C File Offset: 0x0001441C
	public override void Save(XmlElement _root)
	{
		XmlElement xmlElement = _root.AddXmlElement(this.SectionTypeName);
		xmlElement.AddXmlComment(" ONLY PUT ITEMS IN WHITELIST IF YOU WANT WHITELIST ONLY ENABLED!!! ");
		xmlElement.AddXmlComment(" If there are any items in the whitelist, the whitelist only mode is enabled ");
		xmlElement.AddXmlComment(" Nobody can join that ISN'T in the whitelist or admins once whitelist only mode is enabled ");
		xmlElement.AddXmlComment(" Name is optional for display purposes only ");
		xmlElement.AddXmlComment(" <user platform=\"\" userid=\"\" name=\"\" /> ");
		xmlElement.AddXmlComment(" <group steamID=\"\" name=\"\" /> ");
		foreach (KeyValuePair<PlatformUserIdentifierAbs, AdminWhitelist.WhitelistUser> keyValuePair in this.whitelistedUsers)
		{
			keyValuePair.Value.ToXml(xmlElement);
		}
		foreach (KeyValuePair<string, AdminWhitelist.WhitelistGroup> keyValuePair2 in this.whitelistedGroups)
		{
			keyValuePair2.Value.ToXml(xmlElement);
		}
	}

	// Token: 0x060002E2 RID: 738 RVA: 0x0001631C File Offset: 0x0001451C
	public void AddUser(string _name, PlatformUserIdentifierAbs _identifier)
	{
		AdminTools parent = this.Parent;
		lock (parent)
		{
			AdminWhitelist.WhitelistUser whitelistUser = new AdminWhitelist.WhitelistUser(_name, _identifier);
			this.whitelistedUsers[_identifier] = whitelistUser;
			this.Parent.Save();
		}
	}

	// Token: 0x060002E3 RID: 739 RVA: 0x00016378 File Offset: 0x00014578
	public bool RemoveUser(PlatformUserIdentifierAbs _identifier)
	{
		AdminTools parent = this.Parent;
		bool flag3;
		lock (parent)
		{
			bool flag2 = this.whitelistedUsers.Remove(_identifier);
			if (flag2)
			{
				this.Parent.Save();
			}
			flag3 = flag2;
		}
		return flag3;
	}

	// Token: 0x060002E4 RID: 740 RVA: 0x000163D0 File Offset: 0x000145D0
	public Dictionary<PlatformUserIdentifierAbs, AdminWhitelist.WhitelistUser> GetUsers()
	{
		AdminTools parent = this.Parent;
		Dictionary<PlatformUserIdentifierAbs, AdminWhitelist.WhitelistUser> dictionary;
		lock (parent)
		{
			dictionary = this.whitelistedUsers;
		}
		return dictionary;
	}

	// Token: 0x060002E5 RID: 741 RVA: 0x00016414 File Offset: 0x00014614
	public void AddGroup(string _name, string _steamId)
	{
		AdminTools parent = this.Parent;
		lock (parent)
		{
			AdminWhitelist.WhitelistGroup whitelistGroup = new AdminWhitelist.WhitelistGroup(_name, _steamId);
			this.whitelistedGroups[_steamId] = whitelistGroup;
			this.Parent.Save();
		}
	}

	// Token: 0x060002E6 RID: 742 RVA: 0x00016470 File Offset: 0x00014670
	public bool RemoveGroup(string _steamId)
	{
		AdminTools parent = this.Parent;
		bool flag3;
		lock (parent)
		{
			bool flag2 = this.whitelistedGroups.Remove(_steamId);
			if (flag2)
			{
				this.Parent.Save();
			}
			flag3 = flag2;
		}
		return flag3;
	}

	// Token: 0x060002E7 RID: 743 RVA: 0x000164C8 File Offset: 0x000146C8
	public Dictionary<string, AdminWhitelist.WhitelistGroup> GetGroups()
	{
		AdminTools parent = this.Parent;
		Dictionary<string, AdminWhitelist.WhitelistGroup> dictionary;
		lock (parent)
		{
			dictionary = this.whitelistedGroups;
		}
		return dictionary;
	}

	// Token: 0x060002E8 RID: 744 RVA: 0x0001650C File Offset: 0x0001470C
	public bool IsWhitelisted(ClientInfo _clientInfo)
	{
		AdminTools parent = this.Parent;
		bool flag2;
		lock (parent)
		{
			if (this.whitelistedUsers.ContainsKey(_clientInfo.PlatformId) || this.whitelistedUsers.ContainsKey(_clientInfo.CrossplatformId))
			{
				flag2 = true;
			}
			else
			{
				foreach (KeyValuePair<string, int> keyValuePair in _clientInfo.groupMemberships)
				{
					if (this.whitelistedGroups.ContainsKey(keyValuePair.Key))
					{
						return true;
					}
				}
				flag2 = false;
			}
		}
		return flag2;
	}

	// Token: 0x060002E9 RID: 745 RVA: 0x000165C8 File Offset: 0x000147C8
	public bool IsWhiteListEnabled()
	{
		AdminTools parent = this.Parent;
		bool flag2;
		lock (parent)
		{
			flag2 = this.whitelistedUsers.Count > 0 || this.whitelistedGroups.Count > 0;
		}
		return flag2;
	}

	// Token: 0x04000378 RID: 888
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly Dictionary<PlatformUserIdentifierAbs, AdminWhitelist.WhitelistUser> whitelistedUsers = new Dictionary<PlatformUserIdentifierAbs, AdminWhitelist.WhitelistUser>();

	// Token: 0x04000379 RID: 889
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly Dictionary<string, AdminWhitelist.WhitelistGroup> whitelistedGroups = new Dictionary<string, AdminWhitelist.WhitelistGroup>();

	// Token: 0x02000093 RID: 147
	public readonly struct WhitelistUser
	{
		// Token: 0x060002EA RID: 746 RVA: 0x00016624 File Offset: 0x00014824
		public WhitelistUser(string _name, PlatformUserIdentifierAbs _userIdentifier)
		{
			this.Name = _name;
			this.UserIdentifier = _userIdentifier;
		}

		// Token: 0x060002EB RID: 747 RVA: 0x00016634 File Offset: 0x00014834
		public void ToXml(XmlElement _parent)
		{
			XmlElement xmlElement = _parent.AddXmlElement("user");
			this.UserIdentifier.ToXml(xmlElement, "");
			if (this.Name != null)
			{
				xmlElement.SetAttrib("name", this.Name);
			}
		}

		// Token: 0x060002EC RID: 748 RVA: 0x00016678 File Offset: 0x00014878
		public static bool TryParse(XmlElement _element, out AdminWhitelist.WhitelistUser _result)
		{
			_result = default(AdminWhitelist.WhitelistUser);
			string text = _element.GetAttribute("name");
			if (text.Length == 0)
			{
				text = null;
			}
			PlatformUserIdentifierAbs platformUserIdentifierAbs = AdminTools.ParseUserIdentifier(_element);
			if (platformUserIdentifierAbs == null)
			{
				return false;
			}
			_result = new AdminWhitelist.WhitelistUser(text, platformUserIdentifierAbs);
			return true;
		}

		// Token: 0x0400037A RID: 890
		public readonly string Name;

		// Token: 0x0400037B RID: 891
		public readonly PlatformUserIdentifierAbs UserIdentifier;
	}

	// Token: 0x02000094 RID: 148
	public readonly struct WhitelistGroup
	{
		// Token: 0x060002ED RID: 749 RVA: 0x000166BC File Offset: 0x000148BC
		public WhitelistGroup(string _name, string _steamIdGroup)
		{
			this.Name = _name;
			this.SteamIdGroup = _steamIdGroup;
		}

		// Token: 0x060002EE RID: 750 RVA: 0x000166CC File Offset: 0x000148CC
		public void ToXml(XmlElement _parent)
		{
			XmlElement xmlElement = _parent.AddXmlElement("group");
			xmlElement.SetAttrib("steamID", this.SteamIdGroup);
			if (this.Name != null)
			{
				xmlElement.SetAttrib("name", this.Name);
			}
		}

		// Token: 0x060002EF RID: 751 RVA: 0x00016714 File Offset: 0x00014914
		public static bool TryParse(XmlElement _element, out AdminWhitelist.WhitelistGroup _result)
		{
			_result = default(AdminWhitelist.WhitelistGroup);
			string text = _element.GetAttribute("name");
			if (text.Length == 0)
			{
				text = null;
			}
			if (!_element.HasAttribute("steamID"))
			{
				Log.Warning("Ignoring whitelist-entry because of missing 'steamID' attribute: " + _element.OuterXml);
				return false;
			}
			string attribute = _element.GetAttribute("steamID");
			_result = new AdminWhitelist.WhitelistGroup(text, attribute);
			return true;
		}

		// Token: 0x0400037C RID: 892
		public readonly string Name;

		// Token: 0x0400037D RID: 893
		public readonly string SteamIdGroup;
	}
}
