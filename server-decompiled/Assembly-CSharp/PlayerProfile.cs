using System;
using System.IO;

// Token: 0x02000A5C RID: 2652
public class PlayerProfile
{
	// Token: 0x170008A6 RID: 2214
	// (get) Token: 0x06004F9A RID: 20378 RVA: 0x001E5413 File Offset: 0x001E3613
	// (set) Token: 0x06004F9B RID: 20379 RVA: 0x001E541B File Offset: 0x001E361B
	public bool IsMale
	{
		get
		{
			return this.isMale;
		}
		set
		{
			this.isMale = value;
		}
	}

	// Token: 0x170008A7 RID: 2215
	// (get) Token: 0x06004F9C RID: 20380 RVA: 0x001E5424 File Offset: 0x001E3624
	// (set) Token: 0x06004F9D RID: 20381 RVA: 0x001E542C File Offset: 0x001E362C
	public string RaceName
	{
		get
		{
			return this.raceName;
		}
		set
		{
			this.raceName = value;
		}
	}

	// Token: 0x170008A8 RID: 2216
	// (get) Token: 0x06004F9E RID: 20382 RVA: 0x001E5435 File Offset: 0x001E3635
	// (set) Token: 0x06004F9F RID: 20383 RVA: 0x001E543D File Offset: 0x001E363D
	public string EyeColor
	{
		get
		{
			return this.eyeColor;
		}
		set
		{
			this.eyeColor = value;
		}
	}

	// Token: 0x170008A9 RID: 2217
	// (get) Token: 0x06004FA0 RID: 20384 RVA: 0x001E5446 File Offset: 0x001E3646
	// (set) Token: 0x06004FA1 RID: 20385 RVA: 0x001E544E File Offset: 0x001E364E
	public string HairName
	{
		get
		{
			return this.hairName;
		}
		set
		{
			this.hairName = value;
		}
	}

	// Token: 0x170008AA RID: 2218
	// (get) Token: 0x06004FA2 RID: 20386 RVA: 0x001E5457 File Offset: 0x001E3657
	// (set) Token: 0x06004FA3 RID: 20387 RVA: 0x001E545F File Offset: 0x001E365F
	public string HairColor
	{
		get
		{
			return this.hairColor;
		}
		set
		{
			this.hairColor = value;
		}
	}

	// Token: 0x170008AB RID: 2219
	// (get) Token: 0x06004FA4 RID: 20388 RVA: 0x001E5468 File Offset: 0x001E3668
	// (set) Token: 0x06004FA5 RID: 20389 RVA: 0x001E5470 File Offset: 0x001E3670
	public string MustacheName
	{
		get
		{
			return this.mustacheName;
		}
		set
		{
			this.mustacheName = value;
		}
	}

	// Token: 0x170008AC RID: 2220
	// (get) Token: 0x06004FA6 RID: 20390 RVA: 0x001E5479 File Offset: 0x001E3679
	// (set) Token: 0x06004FA7 RID: 20391 RVA: 0x001E5481 File Offset: 0x001E3681
	public string ChopsName
	{
		get
		{
			return this.chopsName;
		}
		set
		{
			this.chopsName = value;
		}
	}

	// Token: 0x170008AD RID: 2221
	// (get) Token: 0x06004FA8 RID: 20392 RVA: 0x001E548A File Offset: 0x001E368A
	// (set) Token: 0x06004FA9 RID: 20393 RVA: 0x001E5492 File Offset: 0x001E3692
	public string BeardName
	{
		get
		{
			return this.beardName;
		}
		set
		{
			this.beardName = value;
		}
	}

	// Token: 0x170008AE RID: 2222
	// (get) Token: 0x06004FAA RID: 20394 RVA: 0x001E549B File Offset: 0x001E369B
	// (set) Token: 0x06004FAB RID: 20395 RVA: 0x001E54A3 File Offset: 0x001E36A3
	public int VariantNumber
	{
		get
		{
			return this.variantNumber;
		}
		set
		{
			this.variantNumber = value;
		}
	}

	// Token: 0x170008AF RID: 2223
	// (get) Token: 0x06004FAC RID: 20396 RVA: 0x001E54AC File Offset: 0x001E36AC
	// (set) Token: 0x06004FAD RID: 20397 RVA: 0x001E54F9 File Offset: 0x001E36F9
	public string ProfileArchetype
	{
		get
		{
			if (this.archetype == null || this.archetype == string.Empty)
			{
				if (this.isMale)
				{
					this.archetype = "BaseMale";
				}
				else
				{
					this.archetype = "BaseFemale";
				}
			}
			return this.archetype;
		}
		set
		{
			this.archetype = value;
		}
	}

	// Token: 0x06004FAE RID: 20398 RVA: 0x001E5504 File Offset: 0x001E3704
	public Archetype CreateTempArchetype()
	{
		if (this.archetype != "BaseMale" && this.archetype != "BaseFemale")
		{
			return Archetype.GetArchetype(this.archetype);
		}
		return new Archetype(this.archetype, this.isMale, true)
		{
			Race = this.raceName,
			Variant = this.variantNumber,
			Hair = this.hairName,
			HairColor = this.hairColor,
			MustacheName = this.mustacheName,
			ChopsName = this.chopsName,
			BeardName = this.beardName,
			EyeColorName = this.EyeColor
		};
	}

	// Token: 0x170008B0 RID: 2224
	// (get) Token: 0x06004FAF RID: 20399 RVA: 0x001E55B3 File Offset: 0x001E37B3
	public string EntityClassName
	{
		get
		{
			if (!this.isMale)
			{
				return "playerFemale";
			}
			return "playerMale";
		}
	}

	// Token: 0x06004FB0 RID: 20400 RVA: 0x001E55C8 File Offset: 0x001E37C8
	public PlayerProfile()
	{
		this.raceName = "white";
		this.isMale = true;
		this.variantNumber = 1;
	}

	// Token: 0x06004FB1 RID: 20401 RVA: 0x001E565C File Offset: 0x001E385C
	public PlayerProfile Clone()
	{
		return new PlayerProfile
		{
			raceName = this.raceName,
			isMale = this.isMale,
			variantNumber = this.variantNumber,
			archetype = this.archetype,
			hairName = this.hairName,
			hairColor = this.hairColor,
			mustacheName = this.mustacheName,
			chopsName = this.chopsName,
			beardName = this.beardName,
			EyeColor = this.EyeColor
		};
	}

	// Token: 0x06004FB2 RID: 20402 RVA: 0x001E56E8 File Offset: 0x001E38E8
	public void Write(BinaryWriter writer)
	{
		writer.Write(5);
		writer.Write(this.archetype);
		writer.Write(this.isMale);
		writer.Write(this.raceName);
		writer.Write((byte)this.variantNumber);
		writer.Write(this.hairName ?? "");
		writer.Write(this.hairColor ?? "");
		writer.Write(this.mustacheName ?? "");
		writer.Write(this.chopsName ?? "");
		writer.Write(this.beardName ?? "");
		writer.Write(this.eyeColor ?? "Blue01");
	}

	// Token: 0x06004FB3 RID: 20403 RVA: 0x001E57AC File Offset: 0x001E39AC
	public static PlayerProfile Read(BinaryReader reader)
	{
		PlayerProfile playerProfile = new PlayerProfile();
		int num = reader.ReadInt32();
		playerProfile.archetype = reader.ReadString();
		playerProfile.IsMale = reader.ReadBoolean();
		playerProfile.RaceName = reader.ReadString();
		playerProfile.VariantNumber = (int)reader.ReadByte();
		if (num > 1)
		{
			playerProfile.HairName = reader.ReadString();
		}
		if (num > 2)
		{
			playerProfile.HairColor = reader.ReadString();
		}
		if (num > 3)
		{
			playerProfile.MustacheName = reader.ReadString();
			playerProfile.ChopsName = reader.ReadString();
			playerProfile.BeardName = reader.ReadString();
		}
		if (num > 4)
		{
			playerProfile.EyeColor = reader.ReadString();
		}
		return playerProfile;
	}

	// Token: 0x06004FB4 RID: 20404 RVA: 0x001E584F File Offset: 0x001E3A4F
	public static PlayerProfile LoadLocalProfile()
	{
		return PlayerProfile.LoadProfile(ProfileSDF.CurrentProfileName());
	}

	// Token: 0x06004FB5 RID: 20405 RVA: 0x001E585C File Offset: 0x001E3A5C
	public static PlayerProfile LoadProfile(string _profileName)
	{
		return new PlayerProfile
		{
			IsMale = ProfileSDF.GetIsMale(_profileName),
			RaceName = ProfileSDF.GetRaceName(_profileName),
			VariantNumber = ProfileSDF.GetVariantNumber(_profileName),
			ProfileArchetype = ProfileSDF.GetArchetype(_profileName),
			HairName = ProfileSDF.GetHairName(_profileName),
			HairColor = ProfileSDF.GetHairColorName(_profileName),
			MustacheName = ProfileSDF.GetMustacheName(_profileName),
			ChopsName = ProfileSDF.GetChopsName(_profileName),
			BeardName = ProfileSDF.GetBeardName(_profileName),
			EyeColor = ProfileSDF.GetEyeColorName(_profileName)
		};
	}

	// Token: 0x04003D6A RID: 15722
	[PublicizedFrom(EAccessModifier.Private)]
	public bool isMale = true;

	// Token: 0x04003D6B RID: 15723
	[PublicizedFrom(EAccessModifier.Private)]
	public string raceName = "";

	// Token: 0x04003D6C RID: 15724
	[PublicizedFrom(EAccessModifier.Private)]
	public int variantNumber = 1;

	// Token: 0x04003D6D RID: 15725
	[PublicizedFrom(EAccessModifier.Private)]
	public string archetype = "";

	// Token: 0x04003D6E RID: 15726
	[PublicizedFrom(EAccessModifier.Private)]
	public string eyeColor = "";

	// Token: 0x04003D6F RID: 15727
	[PublicizedFrom(EAccessModifier.Private)]
	public string hairName = "";

	// Token: 0x04003D70 RID: 15728
	[PublicizedFrom(EAccessModifier.Private)]
	public string hairColor = "";

	// Token: 0x04003D71 RID: 15729
	[PublicizedFrom(EAccessModifier.Private)]
	public string mustacheName = "";

	// Token: 0x04003D72 RID: 15730
	[PublicizedFrom(EAccessModifier.Private)]
	public string chopsName = "";

	// Token: 0x04003D73 RID: 15731
	[PublicizedFrom(EAccessModifier.Private)]
	public string beardName = "";

	// Token: 0x04003D74 RID: 15732
	[PublicizedFrom(EAccessModifier.Private)]
	public const int version = 5;
}
