using System;

// Token: 0x02000471 RID: 1137
public struct DamageResponse
{
	// Token: 0x06002224 RID: 8740 RVA: 0x000CE700 File Offset: 0x000CC900
	public static DamageResponse New(bool _fatal)
	{
		return new DamageResponse
		{
			HitBodyPart = EnumBodyPartHit.Torso,
			Random = GameManager.Instance.World.GetGameRandom().RandomFloat,
			Fatal = _fatal,
			PainHit = !_fatal,
			ImpulseScale = 1f,
			ArmorSlot = EquipmentSlots.Count,
			ArmorDamage = 0
		};
	}

	// Token: 0x06002225 RID: 8741 RVA: 0x000CE76C File Offset: 0x000CC96C
	public static DamageResponse New(DamageSource _source, bool _fatal)
	{
		return new DamageResponse
		{
			HitBodyPart = EnumBodyPartHit.Torso,
			Random = GameManager.Instance.World.GetGameRandom().RandomFloat,
			Fatal = _fatal,
			PainHit = !_fatal,
			Source = _source,
			ImpulseScale = 1f,
			ArmorSlot = EquipmentSlots.Count,
			ArmorDamage = 0
		};
	}

	// Token: 0x040017D7 RID: 6103
	public DamageSource Source;

	// Token: 0x040017D8 RID: 6104
	public int Strength;

	// Token: 0x040017D9 RID: 6105
	public int ModStrength;

	// Token: 0x040017DA RID: 6106
	public int MovementState;

	// Token: 0x040017DB RID: 6107
	public Utils.EnumHitDirection HitDirection;

	// Token: 0x040017DC RID: 6108
	public EnumBodyPartHit HitBodyPart;

	// Token: 0x040017DD RID: 6109
	public bool PainHit;

	// Token: 0x040017DE RID: 6110
	public bool Fatal;

	// Token: 0x040017DF RID: 6111
	public bool Critical;

	// Token: 0x040017E0 RID: 6112
	public bool Dismember;

	// Token: 0x040017E1 RID: 6113
	public bool CrippleLegs;

	// Token: 0x040017E2 RID: 6114
	public bool TurnIntoCrawler;

	// Token: 0x040017E3 RID: 6115
	public float Random;

	// Token: 0x040017E4 RID: 6116
	public float ImpulseScale;

	// Token: 0x040017E5 RID: 6117
	public EnumEntityStunType Stun;

	// Token: 0x040017E6 RID: 6118
	public float StunDuration;

	// Token: 0x040017E7 RID: 6119
	public EquipmentSlots ArmorSlot;

	// Token: 0x040017E8 RID: 6120
	public EquipmentSlotGroups ArmorSlotGroup;

	// Token: 0x040017E9 RID: 6121
	public int ArmorDamage;
}
