using System;
using System.Collections.Generic;

// Token: 0x02000192 RID: 402
public class MaterialBlock
{
	// Token: 0x170000EE RID: 238
	// (get) Token: 0x06000C2D RID: 3117 RVA: 0x0004C55E File Offset: 0x0004A75E
	// (set) Token: 0x06000C2E RID: 3118 RVA: 0x0004C566 File Offset: 0x0004A766
	public float ExplosionResistance
	{
		get
		{
			return this.explosionResistance;
		}
		set
		{
			this.explosionResistance = Utils.FastClamp01(value);
		}
	}

	// Token: 0x06000C30 RID: 3120 RVA: 0x0004C58A File Offset: 0x0004A78A
	public static void Cleanup()
	{
		MaterialBlock.materials = new Dictionary<string, MaterialBlock>();
	}

	// Token: 0x06000C31 RID: 3121 RVA: 0x0004C598 File Offset: 0x0004A798
	public MaterialBlock()
	{
		this.Properties = new DynamicProperties();
	}

	// Token: 0x06000C32 RID: 3122 RVA: 0x0004C602 File Offset: 0x0004A802
	public MaterialBlock(string _id)
		: this()
	{
		this.id = _id;
		this.IsCollidable = true;
		this.LightOpacity = 0;
		MaterialBlock.materials[_id] = this;
	}

	// Token: 0x06000C33 RID: 3123 RVA: 0x0004C62B File Offset: 0x0004A82B
	public static MaterialBlock fromString(string _name)
	{
		if (!MaterialBlock.materials.ContainsKey(_name))
		{
			return null;
		}
		return MaterialBlock.materials[_name];
	}

	// Token: 0x06000C34 RID: 3124 RVA: 0x0004C647 File Offset: 0x0004A847
	public string GetLocalizedMaterialName()
	{
		return Localization.Get("material" + this.id, false, null);
	}

	// Token: 0x06000C35 RID: 3125 RVA: 0x0004C660 File Offset: 0x0004A860
	[PublicizedFrom(EAccessModifier.Internal)]
	public bool CheckDamageIgnore(FastTags<TagGroup.Global> _tags, EntityAlive _entity)
	{
		if (!this.IgnoreDamageFromTag.IsEmpty && _tags.Test_AnySet(this.IgnoreDamageFromTag))
		{
			if (_entity != null)
			{
				_entity.PlayOneShot("keystone_impact_overlay", false, false, false, null, 1f);
			}
			return true;
		}
		return false;
	}

	// Token: 0x04000AEE RID: 2798
	public static MaterialBlock air = new MaterialBlock();

	// Token: 0x04000AEF RID: 2799
	public static Dictionary<string, MaterialBlock> materials = new Dictionary<string, MaterialBlock>();

	// Token: 0x04000AF0 RID: 2800
	public DynamicProperties Properties;

	// Token: 0x04000AF1 RID: 2801
	public bool StabilitySupport = true;

	// Token: 0x04000AF2 RID: 2802
	public DataItem<float> Hardness;

	// Token: 0x04000AF3 RID: 2803
	public StepSound stepSound;

	// Token: 0x04000AF4 RID: 2804
	public bool IsCollidable;

	// Token: 0x04000AF5 RID: 2805
	public int LightOpacity;

	// Token: 0x04000AF6 RID: 2806
	public int StabilityGlue = 6;

	// Token: 0x04000AF7 RID: 2807
	public bool IsLiquid;

	// Token: 0x04000AF8 RID: 2808
	public string DamageCategory;

	// Token: 0x04000AF9 RID: 2809
	public string SurfaceCategory;

	// Token: 0x04000AFA RID: 2810
	public string ParticleCategory;

	// Token: 0x04000AFB RID: 2811
	public string ParticleDestroyCategory;

	// Token: 0x04000AFC RID: 2812
	public string ForgeCategory;

	// Token: 0x04000AFD RID: 2813
	public int FertileLevel;

	// Token: 0x04000AFE RID: 2814
	public bool IsPlant;

	// Token: 0x04000AFF RID: 2815
	public float MovementFactor = 1f;

	// Token: 0x04000B00 RID: 2816
	public float Friction = 1f;

	// Token: 0x04000B01 RID: 2817
	public DataItem<int> Mass;

	// Token: 0x04000B02 RID: 2818
	public int MaxDamage;

	// Token: 0x04000B03 RID: 2819
	public int MaxIncomingDamage = int.MaxValue;

	// Token: 0x04000B04 RID: 2820
	public float Experience = 1f;

	// Token: 0x04000B05 RID: 2821
	public string id;

	// Token: 0x04000B06 RID: 2822
	public FastTags<TagGroup.Global> IgnoreDamageFromTag = FastTags<TagGroup.Global>.none;

	// Token: 0x04000B07 RID: 2823
	public bool IsGroundCover;

	// Token: 0x04000B08 RID: 2824
	public bool CanDestroy = true;

	// Token: 0x04000B09 RID: 2825
	[PublicizedFrom(EAccessModifier.Private)]
	public float explosionResistance;
}
