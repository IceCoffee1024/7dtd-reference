using System;
using System.Collections.Generic;
using UniLinq;

// Token: 0x02000A5A RID: 2650
public class Archetype
{
	// Token: 0x170008A3 RID: 2211
	// (get) Token: 0x06004F8C RID: 20364 RVA: 0x001E50C3 File Offset: 0x001E32C3
	// (set) Token: 0x06004F8D RID: 20365 RVA: 0x001E50D8 File Offset: 0x001E32D8
	public string Sex
	{
		get
		{
			if (!this.IsMale)
			{
				return "Female";
			}
			return "Male";
		}
		set
		{
			this.IsMale = value.ToLower() == "male";
		}
	}

	// Token: 0x170008A4 RID: 2212
	// (get) Token: 0x06004F8E RID: 20366 RVA: 0x001E50F0 File Offset: 0x001E32F0
	public bool ShowInList
	{
		get
		{
			return this.Name != "BaseMale" && this.Name != "BaseFemale";
		}
	}

	// Token: 0x06004F8F RID: 20367 RVA: 0x001E5118 File Offset: 0x001E3318
	public Archetype(string _name, bool _isMale, bool _canCustomize)
	{
		this.Name = _name;
		this.IsMale = _isMale;
		this.CanCustomize = _canCustomize;
	}

	// Token: 0x06004F90 RID: 20368 RVA: 0x001E5182 File Offset: 0x001E3382
	public static void InitializeStatics()
	{
		Archetype.s_Archetypes = new CaseInsensitiveStringDictionary<Archetype>();
	}

	// Token: 0x06004F91 RID: 20369 RVA: 0x001E5190 File Offset: 0x001E3390
	public static void SetArchetype(Archetype archetype)
	{
		if (Archetype.s_Archetypes == null)
		{
			return;
		}
		if (Archetype.s_Archetypes.ContainsKey(archetype.Name))
		{
			Archetype.s_Archetypes[archetype.Name] = archetype;
			return;
		}
		Archetype.s_Archetypes[archetype.Name] = archetype;
		if (!archetype.CanCustomize)
		{
			ProfileSDF.SaveArchetype(archetype.Name, archetype.IsMale);
		}
	}

	// Token: 0x06004F92 RID: 20370 RVA: 0x001E51F3 File Offset: 0x001E33F3
	public static Archetype GetArchetype(string name)
	{
		if (Archetype.s_Archetypes == null)
		{
			return null;
		}
		if (!Archetype.s_Archetypes.ContainsKey(name))
		{
			return null;
		}
		return Archetype.s_Archetypes[name];
	}

	// Token: 0x06004F93 RID: 20371 RVA: 0x001E5218 File Offset: 0x001E3418
	public void AddEquipmentSlot(SDCSUtils.SlotData slotData)
	{
		if (this.Equipment == null)
		{
			this.Equipment = new List<SDCSUtils.SlotData>();
		}
		this.Equipment.Add(slotData);
	}

	// Token: 0x06004F94 RID: 20372 RVA: 0x001E523C File Offset: 0x001E343C
	public Archetype Clone()
	{
		return new Archetype(this.Name, this.IsMale, this.CanCustomize)
		{
			CanCustomize = this.CanCustomize,
			IsMale = this.IsMale,
			Race = this.Race,
			Variant = this.Variant,
			Hair = this.Hair,
			HairColor = this.HairColor,
			MustacheName = this.MustacheName,
			ChopsName = this.ChopsName,
			BeardName = this.BeardName,
			EyeColorName = this.EyeColorName
		};
	}

	// Token: 0x06004F95 RID: 20373 RVA: 0x001E52D8 File Offset: 0x001E34D8
	public static void SaveArchetypesToFile()
	{
		SDCSArchetypesFromXml.Save("archetypes", Archetype.s_Archetypes.Values.ToList<Archetype>());
	}

	// Token: 0x04003D5D RID: 15709
	public static Dictionary<string, Archetype> s_Archetypes;

	// Token: 0x04003D5E RID: 15710
	public string Name;

	// Token: 0x04003D5F RID: 15711
	public string Race;

	// Token: 0x04003D60 RID: 15712
	public int Variant;

	// Token: 0x04003D61 RID: 15713
	public string Hair = "";

	// Token: 0x04003D62 RID: 15714
	public string HairColor = "";

	// Token: 0x04003D63 RID: 15715
	public string MustacheName = "";

	// Token: 0x04003D64 RID: 15716
	public string ChopsName = "";

	// Token: 0x04003D65 RID: 15717
	public string BeardName = "";

	// Token: 0x04003D66 RID: 15718
	public string EyeColorName = "Blue01";

	// Token: 0x04003D67 RID: 15719
	public bool IsMale;

	// Token: 0x04003D68 RID: 15720
	public bool CanCustomize;

	// Token: 0x04003D69 RID: 15721
	public List<SDCSUtils.SlotData> Equipment;
}
