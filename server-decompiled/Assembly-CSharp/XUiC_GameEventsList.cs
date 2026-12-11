using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x02000F57 RID: 3927
[Preserve]
public class XUiC_GameEventsList : XUiC_List<XUiC_GameEventsList.GameEventEntry>
{
	// Token: 0x17000E76 RID: 3702
	// (get) Token: 0x06007ABD RID: 31421 RVA: 0x002E7EFB File Offset: 0x002E60FB
	// (set) Token: 0x06007ABE RID: 31422 RVA: 0x002E7F03 File Offset: 0x002E6103
	public string Category
	{
		get
		{
			return this.category;
		}
		set
		{
			this.category = value;
			this.RebuildList(false);
		}
	}

	// Token: 0x06007ABF RID: 31423 RVA: 0x002E7F14 File Offset: 0x002E6114
	public override void RebuildList(bool _resetFilter = false)
	{
		this.allEntries.Clear();
		foreach (KeyValuePair<string, GameEventActionSequence> keyValuePair in GameEventManager.GameEventSequences)
		{
			if (keyValuePair.Value.AllowUserTrigger && (this.category == "" || (keyValuePair.Value.CategoryNames != null && keyValuePair.Value.CategoryNames.ContainsCaseInsensitive(this.category))))
			{
				this.allEntries.Add(new XUiC_GameEventsList.GameEventEntry(keyValuePair.Key));
			}
		}
		this.allEntries.Sort();
		base.RebuildList(_resetFilter);
	}

	// Token: 0x06007AC0 RID: 31424 RVA: 0x002E7FDC File Offset: 0x002E61DC
	public override void OnOpen()
	{
		base.OnOpen();
		if (this.allEntries.Count == 0)
		{
			this.RebuildList(false);
		}
	}

	// Token: 0x04005AFD RID: 23293
	[PublicizedFrom(EAccessModifier.Private)]
	public string category = "";

	// Token: 0x02000F58 RID: 3928
	[Preserve]
	public class GameEventEntry : XUiListEntry<XUiC_GameEventsList.GameEventEntry>
	{
		// Token: 0x06007AC2 RID: 31426 RVA: 0x002E800B File Offset: 0x002E620B
		public GameEventEntry(string _name)
		{
			this.name = _name;
		}

		// Token: 0x06007AC3 RID: 31427 RVA: 0x002E801A File Offset: 0x002E621A
		public override int CompareTo(XUiC_GameEventsList.GameEventEntry _otherEntry)
		{
			if (_otherEntry == null)
			{
				return 1;
			}
			return string.Compare(this.name, _otherEntry.name, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x06007AC4 RID: 31428 RVA: 0x002E8033 File Offset: 0x002E6233
		public override bool MatchesSearch(string _searchString)
		{
			return this.name.IndexOf(_searchString, StringComparison.OrdinalIgnoreCase) >= 0;
		}

		// Token: 0x04005AFE RID: 23294
		public readonly string name;

		// Token: 0x04005AFF RID: 23295
		public readonly string camelCase;
	}

	// Token: 0x02000F59 RID: 3929
	[Preserve]
	[PublicizedFrom(EAccessModifier.Protected)]
	public class EntryController : XUiC_List<XUiC_GameEventsList.GameEventEntry>.XUiC_ListEntry
	{
		// Token: 0x06007AC5 RID: 31429 RVA: 0x002E8048 File Offset: 0x002E6248
		[XuiXmlBinding("name")]
		[PublicizedFrom(EAccessModifier.Private)]
		public string bindingName()
		{
			XUiC_GameEventsList.GameEventEntry entryData = this.entryData;
			return ((entryData != null) ? entryData.name : null) ?? "";
		}
	}
}
