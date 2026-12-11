using System;
using UnityEngine.Scripting;

// Token: 0x02000EB1 RID: 3761
[Preserve]
public class XUiC_StringList : XUiC_List<XUiC_StringList.Entry>
{
	// Token: 0x0600747B RID: 29819 RVA: 0x002C566F File Offset: 0x002C386F
	public void ClearList()
	{
		this.allEntries.Clear();
	}

	// Token: 0x0600747C RID: 29820 RVA: 0x002C567C File Offset: 0x002C387C
	public void AddEntry(object _entry, object _tag = null)
	{
		this.allEntries.Add(new XUiC_StringList.Entry(this, _entry, _tag));
	}

	// Token: 0x0600747D RID: 29821 RVA: 0x002C5691 File Offset: 0x002C3891
	public void SortList()
	{
		this.allEntries.Sort();
	}

	// Token: 0x0600747E RID: 29822 RVA: 0x002C56A0 File Offset: 0x002C38A0
	public bool SelectByString(string _toSelect)
	{
		int num = this.filteredEntries.FindIndex((XUiC_StringList.Entry _entry) => _entry.DataString.Equals(_toSelect));
		if (num < 0)
		{
			return false;
		}
		base.SelectedEntryIndex = num;
		return true;
	}

	// Token: 0x0600747F RID: 29823 RVA: 0x002C56E0 File Offset: 0x002C38E0
	public bool SelectByTag(object _tag)
	{
		if (_tag == null)
		{
			return false;
		}
		int num = this.filteredEntries.FindIndex((XUiC_StringList.Entry _entry) => _tag.Equals(_entry.Tag));
		if (num < 0)
		{
			return false;
		}
		base.SelectedEntryIndex = num;
		return true;
	}

	// Token: 0x040056F1 RID: 22257
	public StringComparison SortingMode = StringComparison.OrdinalIgnoreCase;

	// Token: 0x02000EB2 RID: 3762
	[Preserve]
	public class Entry : XUiListEntry<XUiC_StringList.Entry>
	{
		// Token: 0x06007481 RID: 29825 RVA: 0x002C5739 File Offset: 0x002C3939
		public Entry(XUiC_StringList _parentList, object _data, object _tag)
		{
			this.parentList = _parentList;
			this.Data = _data;
			this.Tag = _tag;
			this.DataString = this.Data.ToString();
		}

		// Token: 0x06007482 RID: 29826 RVA: 0x002C5767 File Offset: 0x002C3967
		public override int CompareTo(XUiC_StringList.Entry _otherEntry)
		{
			if (_otherEntry == null)
			{
				return 1;
			}
			return string.Compare(this.DataString, _otherEntry.DataString, this.parentList.SortingMode);
		}

		// Token: 0x06007483 RID: 29827 RVA: 0x002C578A File Offset: 0x002C398A
		public override bool MatchesSearch(string _searchString)
		{
			return this.DataString.IndexOf(_searchString, StringComparison.OrdinalIgnoreCase) >= 0;
		}

		// Token: 0x040056F2 RID: 22258
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly XUiC_StringList parentList;

		// Token: 0x040056F3 RID: 22259
		public readonly object Data;

		// Token: 0x040056F4 RID: 22260
		public readonly string DataString;

		// Token: 0x040056F5 RID: 22261
		public readonly object Tag;
	}

	// Token: 0x02000EB3 RID: 3763
	[Preserve]
	[PublicizedFrom(EAccessModifier.Protected)]
	public class EntryController : XUiC_List<XUiC_StringList.Entry>.XUiC_ListEntry
	{
		// Token: 0x06007484 RID: 29828 RVA: 0x002C579F File Offset: 0x002C399F
		[XuiXmlBinding("name")]
		[PublicizedFrom(EAccessModifier.Private)]
		public string bindingName()
		{
			XUiC_StringList.Entry entryData = this.entryData;
			return ((entryData != null) ? entryData.DataString : null) ?? "";
		}
	}
}
