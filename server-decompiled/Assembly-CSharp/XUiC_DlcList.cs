using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000E1C RID: 3612
[Preserve]
public class XUiC_DlcList : XUiC_List<XUiC_DlcList.DlcEntry>
{
	// Token: 0x17000C4E RID: 3150
	// (get) Token: 0x06006E0F RID: 28175 RVA: 0x002B032A File Offset: 0x002AE52A
	[XuiXmlBinding("dlc_count")]
	public int DlcCount
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.allEntries.Count;
		}
	}

	// Token: 0x17000C4F RID: 3151
	// (get) Token: 0x06006E10 RID: 28176 RVA: 0x002B0337 File Offset: 0x002AE537
	[XuiXmlBinding("paging_active")]
	public bool PagingRequired
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.allEntries.Count > base.PageLength;
		}
	}

	// Token: 0x06006E11 RID: 28177 RVA: 0x002B034C File Offset: 0x002AE54C
	public override void RebuildList(bool _resetFilter = false)
	{
		this.allEntries.Clear();
		foreach (XUiC_DlcList.DlcEntry dlcEntry in XUiC_DlcList.DlcEntries)
		{
			if (EntitlementManager.Instance.IsAvailableOnPlatform(dlcEntry.DlcSet) && EntitlementManager.Instance.IsEntitlementPurchasable(dlcEntry.DlcSet))
			{
				this.allEntries.Add(dlcEntry);
			}
		}
		base.RebuildList(_resetFilter);
	}

	// Token: 0x06006E12 RID: 28178 RVA: 0x002B03DC File Offset: 0x002AE5DC
	public override void OnOpen()
	{
		base.OnOpen();
		this.RebuildList(false);
	}

	// Token: 0x0400540D RID: 21517
	public static readonly List<XUiC_DlcList.DlcEntry> DlcEntries = new List<XUiC_DlcList.DlcEntry>
	{
		new XUiC_DlcList.DlcEntry("armorCreepyTheSnowmanSet", "Data/DlcInfo/banner_kreepysthesnowman_outfit", EntitlementSetEnum.CreepyTheSnowman),
		new XUiC_DlcList.DlcEntry("armorMolassesMarauderSet", "Data/DlcInfo/banner_molassemarauder_outfit", EntitlementSetEnum.MolassesMarauder),
		new XUiC_DlcList.DlcEntry("armorNaughtyListSet", "Data/DlcInfo/banner_naughtylist_outfit", EntitlementSetEnum.NaughtyList),
		new XUiC_DlcList.DlcEntry("armorWraithWoodWitchSet", "Data/DlcInfo/banner_wraith_outfit", EntitlementSetEnum.WraithWoodWitch),
		new XUiC_DlcList.DlcEntry("armorScarletScoundrelSet", "Data/DlcInfo/banner_scarlet_outfit", EntitlementSetEnum.ScarletScoundrel),
		new XUiC_DlcList.DlcEntry("armorRedRidingRogueSet", "Data/DlcInfo/banner_redriding_outfit", EntitlementSetEnum.RedRidingRogue),
		new XUiC_DlcList.DlcEntry("armorOktoberfestSet", "Data/DlcInfo/banner_octoberfest_outfit", EntitlementSetEnum.OktoberfestCosmetic),
		new XUiC_DlcList.DlcEntry("armorWorkingStiffSet", "Data/DlcInfo/banner_workingstiff_outfit", EntitlementSetEnum.WorkingStiffCosmetic),
		new XUiC_DlcList.DlcEntry("armorBigBeakSet", "Data/DlcInfo/banner_bigbeak_outfit", EntitlementSetEnum.HenpocalypseCosmetic),
		new XUiC_DlcList.DlcEntry("armorBeachwearSet", "Data/DlcInfo/banner_beachwear_outfit", EntitlementSetEnum.BeachCosmetic),
		new XUiC_DlcList.DlcEntry("armorClassicSurvivorSet", "Data/DlcInfo/banner_classicsurvivor_outfit", EntitlementSetEnum.ClassicSurvivorCosmetic),
		new XUiC_DlcList.DlcEntry("armorHolidayHatsSet", "Data/DlcInfo/banner_holidayhats", EntitlementSetEnum.ChristmasCosmetics),
		new XUiC_DlcList.DlcEntry("armorButcherSet", "Data/DlcInfo/banner_butcher_outfit", EntitlementSetEnum.ButcherCosmetic),
		new XUiC_DlcList.DlcEntry("armorHellreaverSet", "Data/DlcInfo/banner_hellreaver_outfit", EntitlementSetEnum.HellreaverCosmetic),
		new XUiC_DlcList.DlcEntry("armorPirateSet", "Data/DlcInfo/banner_pirate_outfit", EntitlementSetEnum.PirateCosmetic),
		new XUiC_DlcList.DlcEntry("armorHoarderSet", "Data/DlcInfo/banner_hoarder_outfit", EntitlementSetEnum.HoarderCosmetic),
		new XUiC_DlcList.DlcEntry("armorMarauderSet", "Data/DlcInfo/banner_marauder_outfit", EntitlementSetEnum.MarauderCosmetic),
		new XUiC_DlcList.DlcEntry("armorDesertSet", "Data/DlcInfo/banner_desert_outfit", EntitlementSetEnum.DesertCosmetic)
	};

	// Token: 0x02000E1D RID: 3613
	[Preserve]
	public class DlcEntry : XUiListEntry<XUiC_DlcList.DlcEntry>
	{
		// Token: 0x06006E15 RID: 28181 RVA: 0x002B05A2 File Offset: 0x002AE7A2
		public DlcEntry(string _nameKey, string _imageResourceUri, EntitlementSetEnum _dlcSet)
		{
			this.Name = Localization.Get(_nameKey, false, null);
			this.ImageResourceUri = _imageResourceUri;
			this.DlcSet = _dlcSet;
		}

		// Token: 0x06006E16 RID: 28182 RVA: 0x002B05C6 File Offset: 0x002AE7C6
		public override int CompareTo(XUiC_DlcList.DlcEntry _otherEntry)
		{
			if (_otherEntry == null)
			{
				return -1;
			}
			return string.Compare(this.Name, _otherEntry.Name, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x0400540E RID: 21518
		public readonly string Name;

		// Token: 0x0400540F RID: 21519
		public readonly string ImageResourceUri;

		// Token: 0x04005410 RID: 21520
		public readonly EntitlementSetEnum DlcSet;
	}

	// Token: 0x02000E1E RID: 3614
	[Preserve]
	[PublicizedFrom(EAccessModifier.Protected)]
	public class DlcListEntryController : XUiC_List<XUiC_DlcList.DlcEntry>.XUiC_ListEntry
	{
		// Token: 0x06006E17 RID: 28183 RVA: 0x002B05E0 File Offset: 0x002AE7E0
		public override void Init()
		{
			base.Init();
			XUiController childById = base.GetChildById("dlcImage");
			XUiV_Texture xuiV_Texture = ((childById != null) ? childById.ViewComponent : null) as XUiV_Texture;
			if (xuiV_Texture != null)
			{
				this.textureScaler = xuiV_Texture.UiTransform.gameObject.AddComponent<TweenScale>();
				this.textureScaler.enabled = false;
				this.textureScaler.from = Vector3.one;
				this.textureScaler.to = Vector3.one * 1.15f;
				this.textureScaler.duration = 0.25f;
				this.textureScaler.ResetToBeginning();
			}
		}

		// Token: 0x06006E18 RID: 28184 RVA: 0x002B067A File Offset: 0x002AE87A
		[PublicizedFrom(EAccessModifier.Protected)]
		public override void OnHovered(bool _isOver)
		{
			base.OnHovered(_isOver);
			if (this.textureScaler == null)
			{
				return;
			}
			if (_isOver)
			{
				this.textureScaler.PlayForward();
				return;
			}
			this.textureScaler.PlayReverse();
		}

		// Token: 0x06006E19 RID: 28185 RVA: 0x002B06AC File Offset: 0x002AE8AC
		[XuiXmlBinding("name")]
		[PublicizedFrom(EAccessModifier.Private)]
		public string bindingName()
		{
			XUiC_DlcList.DlcEntry entryData = this.entryData;
			return ((entryData != null) ? entryData.Name : null) ?? "";
		}

		// Token: 0x06006E1A RID: 28186 RVA: 0x002B06C9 File Offset: 0x002AE8C9
		[XuiXmlBinding("texture_uri")]
		[PublicizedFrom(EAccessModifier.Private)]
		public string bindingTextureUri()
		{
			XUiC_DlcList.DlcEntry entryData = this.entryData;
			return ((entryData != null) ? entryData.ImageResourceUri : null) ?? "";
		}

		// Token: 0x06006E1B RID: 28187 RVA: 0x002B06E6 File Offset: 0x002AE8E6
		[XuiXmlBinding("owned")]
		[PublicizedFrom(EAccessModifier.Private)]
		public bool bindingOwned()
		{
			return this.entryData != null && EntitlementManager.Instance.HasEntitlement(this.entryData.DlcSet);
		}

		// Token: 0x04005411 RID: 21521
		[PublicizedFrom(EAccessModifier.Private)]
		public const float HoverDuration = 0.25f;

		// Token: 0x04005412 RID: 21522
		[PublicizedFrom(EAccessModifier.Private)]
		public const float HoverScale = 1.15f;

		// Token: 0x04005413 RID: 21523
		[PublicizedFrom(EAccessModifier.Private)]
		public TweenScale textureScaler;
	}
}
