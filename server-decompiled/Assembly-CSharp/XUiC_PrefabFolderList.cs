using System;
using System.IO;
using UnityEngine.Scripting;

// Token: 0x02000FE8 RID: 4072
[Preserve]
public class XUiC_PrefabFolderList : XUiC_List<XUiC_PrefabFolderList.PrefabFolderEntry>
{
	// Token: 0x17000F18 RID: 3864
	// (get) Token: 0x0600802A RID: 32810 RVA: 0x0030C815 File Offset: 0x0030AA15
	// (set) Token: 0x0600802B RID: 32811 RVA: 0x0030C81D File Offset: 0x0030AA1D
	public PathAbstractions.EAbstractedLocationType LocationType
	{
		get
		{
			return this.locationType;
		}
		set
		{
			if (value == this.locationType)
			{
				return;
			}
			this.locationType = value;
			this.RebuildList(false);
		}
	}

	// Token: 0x17000F19 RID: 3865
	// (get) Token: 0x0600802C RID: 32812 RVA: 0x0030C837 File Offset: 0x0030AA37
	// (set) Token: 0x0600802D RID: 32813 RVA: 0x0030C83F File Offset: 0x0030AA3F
	public Mod Mod
	{
		get
		{
			return this.mod;
		}
		set
		{
			if (value == this.mod)
			{
				return;
			}
			this.mod = value;
			this.RebuildList(false);
		}
	}

	// Token: 0x0600802E RID: 32814 RVA: 0x0030C859 File Offset: 0x0030AA59
	public override void OnOpen()
	{
		base.OnOpen();
		this.RebuildList(false);
	}

	// Token: 0x0600802F RID: 32815 RVA: 0x0030C868 File Offset: 0x0030AA68
	public override void RebuildList(bool _resetFilter = false)
	{
		this.allEntries.Clear();
		string basePath = PathAbstractions.PrefabsSearchPaths.GetBasePath(this.locationType, this.mod);
		if (SdDirectory.Exists(basePath))
		{
			foreach (string text in SdDirectory.GetDirectories(basePath))
			{
				string fileName = Path.GetFileName(text);
				this.allEntries.Add(new XUiC_PrefabFolderList.PrefabFolderEntry(fileName, fileName, text));
			}
			this.allEntries.Sort();
		}
		this.allEntries.Insert(0, new XUiC_PrefabFolderList.PrefabFolderEntry("<Root>", "", basePath));
		base.RebuildList(_resetFilter);
		base.SelectedEntryIndex = 0;
	}

	// Token: 0x06008030 RID: 32816 RVA: 0x0030C90C File Offset: 0x0030AB0C
	public bool SelectByName(string _name)
	{
		if (string.IsNullOrEmpty(_name))
		{
			return false;
		}
		for (int i = 0; i < this.filteredEntries.Count; i++)
		{
			if (this.filteredEntries[i].Name.Equals(_name, StringComparison.OrdinalIgnoreCase))
			{
				base.SelectedEntryIndex = i;
				return true;
			}
		}
		return false;
	}

	// Token: 0x04005F21 RID: 24353
	[PublicizedFrom(EAccessModifier.Private)]
	public PathAbstractions.EAbstractedLocationType locationType = PathAbstractions.EAbstractedLocationType.GameData;

	// Token: 0x04005F22 RID: 24354
	[PublicizedFrom(EAccessModifier.Private)]
	public Mod mod;

	// Token: 0x02000FE9 RID: 4073
	public class PrefabFolderEntry : XUiListEntry<XUiC_PrefabFolderList.PrefabFolderEntry>
	{
		// Token: 0x06008032 RID: 32818 RVA: 0x0030C96C File Offset: 0x0030AB6C
		public PrefabFolderEntry(string _name, string _relativePath, string _absolutePath)
		{
			this.Name = _name;
			this.RelativePath = _relativePath;
			this.AbsolutePath = _absolutePath;
		}

		// Token: 0x06008033 RID: 32819 RVA: 0x0030C989 File Offset: 0x0030AB89
		public override int CompareTo(XUiC_PrefabFolderList.PrefabFolderEntry _otherEntry)
		{
			return string.Compare(this.Name, _otherEntry.Name, StringComparison.Ordinal);
		}

		// Token: 0x06008034 RID: 32820 RVA: 0x0030C99D File Offset: 0x0030AB9D
		public override bool MatchesSearch(string _searchString)
		{
			return this.Name.ContainsCaseInsensitive(_searchString);
		}

		// Token: 0x04005F23 RID: 24355
		public readonly string Name;

		// Token: 0x04005F24 RID: 24356
		public readonly string RelativePath;

		// Token: 0x04005F25 RID: 24357
		public readonly string AbsolutePath;
	}

	// Token: 0x02000FEA RID: 4074
	[Preserve]
	[PublicizedFrom(EAccessModifier.Protected)]
	public class EntryController : XUiC_List<XUiC_PrefabFolderList.PrefabFolderEntry>.XUiC_ListEntry
	{
		// Token: 0x06008035 RID: 32821 RVA: 0x0030C9AB File Offset: 0x0030ABAB
		[XuiXmlBinding("name")]
		[PublicizedFrom(EAccessModifier.Private)]
		public string bindingName()
		{
			XUiC_PrefabFolderList.PrefabFolderEntry entryData = this.entryData;
			return ((entryData != null) ? entryData.Name : null) ?? "";
		}
	}
}
