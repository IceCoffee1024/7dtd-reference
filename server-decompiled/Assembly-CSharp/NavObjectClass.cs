using System;
using System.Collections.Generic;

// Token: 0x0200075B RID: 1883
public class NavObjectClass
{
	// Token: 0x06003859 RID: 14425 RVA: 0x0017187C File Offset: 0x0016FA7C
	public static void Reset()
	{
		NavObjectClass.NavObjectClassList.Clear();
	}

	// Token: 0x0600385A RID: 14426 RVA: 0x00171888 File Offset: 0x0016FA88
	public NavObjectMapSettings GetMapSettings(bool isActive)
	{
		if (isActive)
		{
			return this.MapSettings;
		}
		return this.InactiveMapSettings;
	}

	// Token: 0x0600385B RID: 14427 RVA: 0x0017189A File Offset: 0x0016FA9A
	public NavObjectCompassSettings GetCompassSettings(bool isActive)
	{
		if (isActive)
		{
			return this.CompassSettings;
		}
		return this.InactiveCompassSettings;
	}

	// Token: 0x0600385C RID: 14428 RVA: 0x001718AC File Offset: 0x0016FAAC
	public NavObjectScreenSettings GetOnScreenSettings(bool isActive)
	{
		if (isActive)
		{
			return this.OnScreenSettings;
		}
		return this.InactiveOnScreenSettings;
	}

	// Token: 0x0600385D RID: 14429 RVA: 0x001718BE File Offset: 0x0016FABE
	public NavObjectClass(string name)
	{
		this.NavObjectClassName = name;
	}

	// Token: 0x0600385E RID: 14430 RVA: 0x001718F0 File Offset: 0x0016FAF0
	public static NavObjectClass GetNavObjectClass(string className)
	{
		for (int i = 0; i < NavObjectClass.NavObjectClassList.Count; i++)
		{
			if (NavObjectClass.NavObjectClassList[i].NavObjectClassName == className)
			{
				return NavObjectClass.NavObjectClassList[i];
			}
		}
		return null;
	}

	// Token: 0x0600385F RID: 14431 RVA: 0x00171938 File Offset: 0x0016FB38
	public void Init()
	{
		if (this.Properties.Values.ContainsKey("requirement_type"))
		{
			if (!Enum.TryParse<NavObjectClass.RequirementTypes>(this.Properties.Values["requirement_type"], out this.RequirementType))
			{
				this.RequirementType = NavObjectClass.RequirementTypes.None;
			}
			if (this.RequirementType != NavObjectClass.RequirementTypes.None)
			{
				this.Properties.ParseString("requirement_name", ref this.RequirementName);
			}
		}
		this.Properties.ParseString("tag", ref this.Tag);
		this.Properties.ParseBool("use_override_icon", ref this.UseOverrideIcon);
	}

	// Token: 0x04002DFC RID: 11772
	public static List<NavObjectClass> NavObjectClassList = new List<NavObjectClass>();

	// Token: 0x04002DFD RID: 11773
	public DynamicProperties Properties = new DynamicProperties();

	// Token: 0x04002DFE RID: 11774
	public string NavObjectClassName = "";

	// Token: 0x04002DFF RID: 11775
	public NavObjectClass.RequirementTypes RequirementType;

	// Token: 0x04002E00 RID: 11776
	public string RequirementName = "";

	// Token: 0x04002E01 RID: 11777
	public bool UseOverrideIcon;

	// Token: 0x04002E02 RID: 11778
	public string Tag;

	// Token: 0x04002E03 RID: 11779
	public NavObjectMapSettings MapSettings;

	// Token: 0x04002E04 RID: 11780
	public NavObjectCompassSettings CompassSettings;

	// Token: 0x04002E05 RID: 11781
	public NavObjectScreenSettings OnScreenSettings;

	// Token: 0x04002E06 RID: 11782
	public NavObjectMapSettings InactiveMapSettings;

	// Token: 0x04002E07 RID: 11783
	public NavObjectCompassSettings InactiveCompassSettings;

	// Token: 0x04002E08 RID: 11784
	public NavObjectScreenSettings InactiveOnScreenSettings;

	// Token: 0x0200075C RID: 1884
	public enum RequirementTypes
	{
		// Token: 0x04002E0A RID: 11786
		None,
		// Token: 0x04002E0B RID: 11787
		CVar,
		// Token: 0x04002E0C RID: 11788
		QuestBounds,
		// Token: 0x04002E0D RID: 11789
		Tracking,
		// Token: 0x04002E0E RID: 11790
		NoTag,
		// Token: 0x04002E0F RID: 11791
		InParty,
		// Token: 0x04002E10 RID: 11792
		IsAlly,
		// Token: 0x04002E11 RID: 11793
		IsPlayer,
		// Token: 0x04002E12 RID: 11794
		IsVehicleOwner,
		// Token: 0x04002E13 RID: 11795
		IsOwner,
		// Token: 0x04002E14 RID: 11796
		NoActiveQuests,
		// Token: 0x04002E15 RID: 11797
		MinimumTreasureRadius,
		// Token: 0x04002E16 RID: 11798
		IsTwitchSpawnedSelf,
		// Token: 0x04002E17 RID: 11799
		IsTwitchSpawnedOther
	}
}
