using System;
using UnityEngine.Scripting;

// Token: 0x02000E81 RID: 3713
[Preserve]
public class XUiC_WorldSelectionList : XUiC_List<XUiC_WorldSelectionList.Entry>
{
	// Token: 0x060071DB RID: 29147 RVA: 0x002BF062 File Offset: 0x002BD262
	public override void OnOpen()
	{
		base.OnOpen();
		this.RebuildList(false);
	}

	// Token: 0x060071DC RID: 29148 RVA: 0x002BF071 File Offset: 0x002BD271
	public override void OnClose()
	{
		base.OnClose();
	}

	// Token: 0x060071DD RID: 29149 RVA: 0x002BF07C File Offset: 0x002BD27C
	public override void RebuildList(bool _resetFilter = false)
	{
		this.allEntries.Clear();
		foreach (PathAbstractions.AbstractedLocation abstractedLocation in PathAbstractions.WorldsSearchPaths.GetAvailablePathsList(null, false, null))
		{
			GameUtils.WorldInfo worldInfo = GameUtils.WorldInfo.LoadWorldInfo(abstractedLocation);
			if (worldInfo != null)
			{
				this.allEntries.Add(new XUiC_WorldSelectionList.Entry(abstractedLocation, worldInfo.GameVersionCreated));
			}
		}
		this.allEntries.Sort();
		base.RebuildList(_resetFilter);
	}

	// Token: 0x02000E82 RID: 3714
	[Preserve]
	public class Entry : XUiListEntry<XUiC_WorldSelectionList.Entry>
	{
		// Token: 0x060071DF RID: 29151 RVA: 0x002BF120 File Offset: 0x002BD320
		public Entry(PathAbstractions.AbstractedLocation _location, VersionInformation _version)
		{
			this.Location = _location;
			this.Version = _version;
		}

		// Token: 0x060071E0 RID: 29152 RVA: 0x002BF136 File Offset: 0x002BD336
		public override int CompareTo(XUiC_WorldSelectionList.Entry _otherEntry)
		{
			if (_otherEntry == null)
			{
				return -1;
			}
			return this.Location.CompareTo(_otherEntry.Location);
		}

		// Token: 0x060071E1 RID: 29153 RVA: 0x002BF14E File Offset: 0x002BD34E
		public override bool MatchesSearch(string _searchString)
		{
			return this.Location.Name.EqualsCaseInsensitive(_searchString);
		}

		// Token: 0x0400560E RID: 22030
		public readonly PathAbstractions.AbstractedLocation Location;

		// Token: 0x0400560F RID: 22031
		public readonly VersionInformation Version;
	}

	// Token: 0x02000E83 RID: 3715
	[Preserve]
	[PublicizedFrom(EAccessModifier.Protected)]
	public class EntryController : XUiC_List<XUiC_WorldSelectionList.Entry>.XUiC_ListEntry
	{
		// Token: 0x060071E2 RID: 29154 RVA: 0x002BF161 File Offset: 0x002BD361
		[XuiXmlBinding("name")]
		[PublicizedFrom(EAccessModifier.Private)]
		public string bindingName()
		{
			if (this.entryData != null)
			{
				return this.entryData.Location.Name;
			}
			return "";
		}

		// Token: 0x060071E3 RID: 29155 RVA: 0x002BF181 File Offset: 0x002BD381
		[XuiXmlBinding("location")]
		[PublicizedFrom(EAccessModifier.Private)]
		public string bindingLocation()
		{
			if (this.entryData == null)
			{
				return "";
			}
			return this.entryData.Location.GetLocationTypeDisplayString();
		}

		// Token: 0x060071E4 RID: 29156 RVA: 0x002BF1A4 File Offset: 0x002BD3A4
		[XuiXmlBinding("version")]
		[PublicizedFrom(EAccessModifier.Private)]
		public string bindingVersion()
		{
			if (this.entryData == null)
			{
				return "";
			}
			if (!this.entryData.Version.IsValid)
			{
				return VersionInformation.EGameReleaseType.V.ToString() + " " + 3.ToString();
			}
			return this.entryData.Version.LongStringNoBuild;
		}
	}
}
