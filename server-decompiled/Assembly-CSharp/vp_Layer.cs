using System;
using UnityEngine;

// Token: 0x020015BD RID: 5565
public sealed class vp_Layer
{
	// Token: 0x0600AD9D RID: 44445 RVA: 0x0040C5F4 File Offset: 0x0040A7F4
	[PublicizedFrom(EAccessModifier.Private)]
	static vp_Layer()
	{
		Physics.IgnoreLayerCollision(30, 29);
		Physics.IgnoreLayerCollision(29, 29);
		Physics.IgnoreLayerCollision(22, 23);
	}

	// Token: 0x0600AD9E RID: 44446 RVA: 0x0000640C File Offset: 0x0000460C
	[PublicizedFrom(EAccessModifier.Private)]
	public vp_Layer()
	{
	}

	// Token: 0x0600AD9F RID: 44447 RVA: 0x0040C61C File Offset: 0x0040A81C
	public static void Set(GameObject obj, int layer, bool recursive = false)
	{
		if (layer < 0 || layer > 31)
		{
			Debug.LogError("vp_Layer: Attempted to set layer id out of range [0-31].");
			return;
		}
		obj.layer = layer;
		if (recursive)
		{
			foreach (object obj2 in obj.transform)
			{
				vp_Layer.Set(((Transform)obj2).gameObject, layer, true);
			}
		}
	}

	// Token: 0x0600ADA0 RID: 44448 RVA: 0x0040C698 File Offset: 0x0040A898
	public static bool IsInMask(int layer, int layerMask)
	{
		return (layerMask & (1 << layer)) == 0;
	}

	// Token: 0x04008067 RID: 32871
	public static readonly vp_Layer instance = new vp_Layer();

	// Token: 0x04008068 RID: 32872
	public const int Default = 0;

	// Token: 0x04008069 RID: 32873
	public const int TransparentFX = 1;

	// Token: 0x0400806A RID: 32874
	public const int IgnoreRaycast = 2;

	// Token: 0x0400806B RID: 32875
	public const int Water = 4;

	// Token: 0x0400806C RID: 32876
	public const int Ragdoll = 22;

	// Token: 0x0400806D RID: 32877
	public const int PlayerDamageCollider = 23;

	// Token: 0x0400806E RID: 32878
	public const int IgnoreBullets = 24;

	// Token: 0x0400806F RID: 32879
	public const int Enemy = 25;

	// Token: 0x04008070 RID: 32880
	public const int Pickup = 26;

	// Token: 0x04008071 RID: 32881
	public const int Trigger = 27;

	// Token: 0x04008072 RID: 32882
	public const int MovableObject = 28;

	// Token: 0x04008073 RID: 32883
	public const int Debris = 29;

	// Token: 0x04008074 RID: 32884
	public const int LocalPlayer = 30;

	// Token: 0x04008075 RID: 32885
	public const int Weapon = 10;

	// Token: 0x020015BE RID: 5566
	public static class Mask
	{
		// Token: 0x04008076 RID: 32886
		public const int BulletBlockers = -538750989;

		// Token: 0x04008077 RID: 32887
		public const int ExternalBlockers = 1084850184;

		// Token: 0x04008078 RID: 32888
		public const int CameraBlockers = 1082195968;

		// Token: 0x04008079 RID: 32889
		public const int PhysicsBlockers = 2261000;

		// Token: 0x0400807A RID: 32890
		public const int IgnoreWalkThru = -738197525;
	}
}
