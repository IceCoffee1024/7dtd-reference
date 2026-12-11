using System;

// Token: 0x0200065E RID: 1630
public enum PassiveEffects : byte
{
	// Token: 0x040029F9 RID: 10745
	None,
	// Token: 0x040029FA RID: 10746
	EntityDamage,
	// Token: 0x040029FB RID: 10747
	EntityHeal,
	// Token: 0x040029FC RID: 10748
	BlockDamage,
	// Token: 0x040029FD RID: 10749
	BlockRepairAmount,
	// Token: 0x040029FE RID: 10750
	DamageModifier,
	// Token: 0x040029FF RID: 10751
	LandClaimDamageModifier,
	// Token: 0x04002A00 RID: 10752
	DegradationPerUse,
	// Token: 0x04002A01 RID: 10753
	DegradationMax,
	// Token: 0x04002A02 RID: 10754
	MagazineSize,
	// Token: 0x04002A03 RID: 10755
	DamageFalloffRange,
	// Token: 0x04002A04 RID: 10756
	MaxRange,
	// Token: 0x04002A05 RID: 10757
	BlockRange,
	// Token: 0x04002A06 RID: 10758
	WeaponHandling,
	// Token: 0x04002A07 RID: 10759
	IncrementalSpreadMultiplier,
	// Token: 0x04002A08 RID: 10760
	BurstRoundCount,
	// Token: 0x04002A09 RID: 10761
	RoundRayCount,
	// Token: 0x04002A0A RID: 10762
	RoundsPerMinute,
	// Token: 0x04002A0B RID: 10763
	AttacksPerMinute,
	// Token: 0x04002A0C RID: 10764
	ExplosionBlockDamage,
	// Token: 0x04002A0D RID: 10765
	ExplosionEntityDamage,
	// Token: 0x04002A0E RID: 10766
	ExplosionRadius,
	// Token: 0x04002A0F RID: 10767
	ExplosionIncomingDamage,
	// Token: 0x04002A10 RID: 10768
	ModSlots,
	// Token: 0x04002A11 RID: 10769
	ModPowerBonus,
	// Token: 0x04002A12 RID: 10770
	SpreadMultiplierHip,
	// Token: 0x04002A13 RID: 10771
	SpreadMultiplierAiming,
	// Token: 0x04002A14 RID: 10772
	SpreadMultiplierRunning,
	// Token: 0x04002A15 RID: 10773
	SpreadMultiplierWalking,
	// Token: 0x04002A16 RID: 10774
	SpreadMultiplierCrouching,
	// Token: 0x04002A17 RID: 10775
	SpreadMultiplierIdle,
	// Token: 0x04002A18 RID: 10776
	SpreadDegreesVertical,
	// Token: 0x04002A19 RID: 10777
	SpreadDegreesHorizontal,
	// Token: 0x04002A1A RID: 10778
	KickDegreesVerticalMin,
	// Token: 0x04002A1B RID: 10779
	KickDegreesHorizontalMin,
	// Token: 0x04002A1C RID: 10780
	KickDegreesVerticalMax,
	// Token: 0x04002A1D RID: 10781
	KickDegreesHorizontalMax,
	// Token: 0x04002A1E RID: 10782
	SphereCastRadius,
	// Token: 0x04002A1F RID: 10783
	GrazeDamageMultiplier,
	// Token: 0x04002A20 RID: 10784
	GrazeStaminaMultiplier,
	// Token: 0x04002A21 RID: 10785
	GeneralDamageResist,
	// Token: 0x04002A22 RID: 10786
	PhysicalDamageResist,
	// Token: 0x04002A23 RID: 10787
	PhysicalDamageResistMax,
	// Token: 0x04002A24 RID: 10788
	ElementalDamageResist,
	// Token: 0x04002A25 RID: 10789
	ElementalDamageResistMax,
	// Token: 0x04002A26 RID: 10790
	HypothermalResist,
	// Token: 0x04002A27 RID: 10791
	HyperthermalResist,
	// Token: 0x04002A28 RID: 10792
	FallDamageReduction,
	// Token: 0x04002A29 RID: 10793
	Tier,
	// Token: 0x04002A2A RID: 10794
	LightIntensity,
	// Token: 0x04002A2B RID: 10795
	VehicleFuelMaxPer,
	// Token: 0x04002A2C RID: 10796
	VehicleFuelUsePer,
	// Token: 0x04002A2D RID: 10797
	VehicleVelocityMaxPer,
	// Token: 0x04002A2E RID: 10798
	VehicleMotorTorquePer,
	// Token: 0x04002A2F RID: 10799
	VehicleCarryCapacity,
	// Token: 0x04002A30 RID: 10800
	VehicleEntityDamage,
	// Token: 0x04002A31 RID: 10801
	VehicleBlockDamage,
	// Token: 0x04002A32 RID: 10802
	VehicleSelfDamage,
	// Token: 0x04002A33 RID: 10803
	VehicleStrongSelfDamage,
	// Token: 0x04002A34 RID: 10804
	VehicleSeats,
	// Token: 0x04002A35 RID: 10805
	VehicleTankSize,
	// Token: 0x04002A36 RID: 10806
	VehicleHopStrength,
	// Token: 0x04002A37 RID: 10807
	VehiclePlayerStaminaDrainRate,
	// Token: 0x04002A38 RID: 10808
	BatteryMaxLoadInVolts,
	// Token: 0x04002A39 RID: 10809
	BatteryDischargeTimeInMinutes,
	// Token: 0x04002A3A RID: 10810
	DistractionResistance,
	// Token: 0x04002A3B RID: 10811
	DistractionRadius,
	// Token: 0x04002A3C RID: 10812
	DistractionLifetime,
	// Token: 0x04002A3D RID: 10813
	DistractionStrength,
	// Token: 0x04002A3E RID: 10814
	DistractionEatTicks,
	// Token: 0x04002A3F RID: 10815
	ProjectileGravity,
	// Token: 0x04002A40 RID: 10816
	ProjectileVelocity,
	// Token: 0x04002A41 RID: 10817
	ProjectileStickChance,
	// Token: 0x04002A42 RID: 10818
	RecipeTagUnlocked,
	// Token: 0x04002A43 RID: 10819
	JunkTurretActiveRange,
	// Token: 0x04002A44 RID: 10820
	JunkTurretActiveCount,
	// Token: 0x04002A45 RID: 10821
	EconomicValue,
	// Token: 0x04002A46 RID: 10822
	LockPickTime,
	// Token: 0x04002A47 RID: 10823
	LockPickBreakChance,
	// Token: 0x04002A48 RID: 10824
	LootProb,
	// Token: 0x04002A49 RID: 10825
	LootDropProb,
	// Token: 0x04002A4A RID: 10826
	LootQuantity,
	// Token: 0x04002A4B RID: 10827
	Tracking,
	// Token: 0x04002A4C RID: 10828
	AttributeLevel,
	// Token: 0x04002A4D RID: 10829
	SkillLevel,
	// Token: 0x04002A4E RID: 10830
	PerkLevel,
	// Token: 0x04002A4F RID: 10831
	SkillExpGain,
	// Token: 0x04002A50 RID: 10832
	PlayerExpGain,
	// Token: 0x04002A51 RID: 10833
	NoiseMultiplier,
	// Token: 0x04002A52 RID: 10834
	LightMultiplier,
	// Token: 0x04002A53 RID: 10835
	CraftingTime,
	// Token: 0x04002A54 RID: 10836
	CraftingTier,
	// Token: 0x04002A55 RID: 10837
	CraftingOutputCount,
	// Token: 0x04002A56 RID: 10838
	ActiveCraftingSlots,
	// Token: 0x04002A57 RID: 10839
	CraftingSlots,
	// Token: 0x04002A58 RID: 10840
	CraftingSmeltTime,
	// Token: 0x04002A59 RID: 10841
	ExpDeficitMaxPercentage,
	// Token: 0x04002A5A RID: 10842
	ExpDeficitPerDeathPercentage,
	// Token: 0x04002A5B RID: 10843
	CarryCapacity,
	// Token: 0x04002A5C RID: 10844
	BagSize,
	// Token: 0x04002A5D RID: 10845
	RepairTime,
	// Token: 0x04002A5E RID: 10846
	RepairAmount,
	// Token: 0x04002A5F RID: 10847
	ReloadSpeedMultiplier,
	// Token: 0x04002A60 RID: 10848
	WaterRegenRate,
	// Token: 0x04002A61 RID: 10849
	HealthMax,
	// Token: 0x04002A62 RID: 10850
	HealthChangeOT,
	// Token: 0x04002A63 RID: 10851
	HealthGain,
	// Token: 0x04002A64 RID: 10852
	HealthLoss,
	// Token: 0x04002A65 RID: 10853
	HealthMaxBlockage,
	// Token: 0x04002A66 RID: 10854
	StaminaMax,
	// Token: 0x04002A67 RID: 10855
	StaminaChangeOT,
	// Token: 0x04002A68 RID: 10856
	StaminaGain,
	// Token: 0x04002A69 RID: 10857
	StaminaLoss,
	// Token: 0x04002A6A RID: 10858
	StaminaMaxBlockage,
	// Token: 0x04002A6B RID: 10859
	FoodMax,
	// Token: 0x04002A6C RID: 10860
	FoodChangeOT,
	// Token: 0x04002A6D RID: 10861
	FoodGain,
	// Token: 0x04002A6E RID: 10862
	FoodLoss,
	// Token: 0x04002A6F RID: 10863
	FoodLossPerHealthPointLost,
	// Token: 0x04002A70 RID: 10864
	FoodLossPerStaminaPointGained,
	// Token: 0x04002A71 RID: 10865
	FoodLossPerHealthPointGained,
	// Token: 0x04002A72 RID: 10866
	FoodMaxBlockage,
	// Token: 0x04002A73 RID: 10867
	WaterMax,
	// Token: 0x04002A74 RID: 10868
	WaterChangeOT,
	// Token: 0x04002A75 RID: 10869
	WaterGain,
	// Token: 0x04002A76 RID: 10870
	WaterLoss,
	// Token: 0x04002A77 RID: 10871
	WaterLossPerHealthPointGained,
	// Token: 0x04002A78 RID: 10872
	WaterLossPerStaminaPointGained,
	// Token: 0x04002A79 RID: 10873
	WaterMaxBlockage,
	// Token: 0x04002A7A RID: 10874
	CoreTempChangeOT,
	// Token: 0x04002A7B RID: 10875
	CoreTempGain,
	// Token: 0x04002A7C RID: 10876
	CoreTempLoss,
	// Token: 0x04002A7D RID: 10877
	JumpStrength,
	// Token: 0x04002A7E RID: 10878
	WalkSpeed,
	// Token: 0x04002A7F RID: 10879
	RunSpeed,
	// Token: 0x04002A80 RID: 10880
	CrouchSpeed,
	// Token: 0x04002A81 RID: 10881
	Mobility,
	// Token: 0x04002A82 RID: 10882
	LandMineImmunity,
	// Token: 0x04002A83 RID: 10883
	ScavengingTime,
	// Token: 0x04002A84 RID: 10884
	ScavengingTier,
	// Token: 0x04002A85 RID: 10885
	ScavengingItemCount,
	// Token: 0x04002A86 RID: 10886
	HarvestCount,
	// Token: 0x04002A87 RID: 10887
	ScrappingTime,
	// Token: 0x04002A88 RID: 10888
	DismemberSelfChance,
	// Token: 0x04002A89 RID: 10889
	DismemberChance,
	// Token: 0x04002A8A RID: 10890
	TreasureRadius,
	// Token: 0x04002A8B RID: 10891
	TreasureBlocksPerReduction,
	// Token: 0x04002A8C RID: 10892
	BreathHoldDuration,
	// Token: 0x04002A8D RID: 10893
	BarteringBuying,
	// Token: 0x04002A8E RID: 10894
	BarteringSelling,
	// Token: 0x04002A8F RID: 10895
	SecretStash,
	// Token: 0x04002A90 RID: 10896
	LootTier,
	// Token: 0x04002A91 RID: 10897
	HeatGain,
	// Token: 0x04002A92 RID: 10898
	MovementFactorMultiplier,
	// Token: 0x04002A93 RID: 10899
	QuestBonusItemReward,
	// Token: 0x04002A94 RID: 10900
	QuestRewardOptionCount,
	// Token: 0x04002A95 RID: 10901
	QuestRewardChoiceCount,
	// Token: 0x04002A96 RID: 10902
	GameStage,
	// Token: 0x04002A97 RID: 10903
	TraderStage,
	// Token: 0x04002A98 RID: 10904
	LootStage,
	// Token: 0x04002A99 RID: 10905
	LootStageMax,
	// Token: 0x04002A9A RID: 10906
	DamageBonus,
	// Token: 0x04002A9B RID: 10907
	InternalDamageModifier,
	// Token: 0x04002A9C RID: 10908
	TargetArmor,
	// Token: 0x04002A9D RID: 10909
	FallingBlockDamage,
	// Token: 0x04002A9E RID: 10910
	SilenceBlockSteps,
	// Token: 0x04002A9F RID: 10911
	TrackDistance,
	// Token: 0x04002AA0 RID: 10912
	HealthSteal,
	// Token: 0x04002AA1 RID: 10913
	TurretWakeUp,
	// Token: 0x04002AA2 RID: 10914
	ElectricalTrapXP,
	// Token: 0x04002AA3 RID: 10915
	TrapDoorTriggerDelay,
	// Token: 0x04002AA4 RID: 10916
	LandMineTriggerDelay,
	// Token: 0x04002AA5 RID: 10917
	TrapIncomingDamage,
	// Token: 0x04002AA6 RID: 10918
	BlockPickup,
	// Token: 0x04002AA7 RID: 10919
	HeadShotOnly,
	// Token: 0x04002AA8 RID: 10920
	NegateDamageSelf,
	// Token: 0x04002AA9 RID: 10921
	NegateDamageOther,
	// Token: 0x04002AAA RID: 10922
	DisableItem,
	// Token: 0x04002AAB RID: 10923
	DisableLoot,
	// Token: 0x04002AAC RID: 10924
	NoVehicle,
	// Token: 0x04002AAD RID: 10925
	FlipControls,
	// Token: 0x04002AAE RID: 10926
	CelebrationKill,
	// Token: 0x04002AAF RID: 10927
	ShuffledBackpack,
	// Token: 0x04002AB0 RID: 10928
	EnemySearchDuration,
	// Token: 0x04002AB1 RID: 10929
	TwitchViewerPointRate,
	// Token: 0x04002AB2 RID: 10930
	TwitchSpawnMultiplier,
	// Token: 0x04002AB3 RID: 10931
	TwitchAddCooldown,
	// Token: 0x04002AB4 RID: 10932
	TwitchAddPimpPot,
	// Token: 0x04002AB5 RID: 10933
	InfiniteAmmo,
	// Token: 0x04002AB6 RID: 10934
	NoTimeDisplay,
	// Token: 0x04002AB7 RID: 10935
	DisableGameEventNotify,
	// Token: 0x04002AB8 RID: 10936
	NoTrader,
	// Token: 0x04002AB9 RID: 10937
	DisableMovement,
	// Token: 0x04002ABA RID: 10938
	ExperienceGain,
	// Token: 0x04002ABB RID: 10939
	CriticalChance,
	// Token: 0x04002ABC RID: 10940
	BuffProcChance,
	// Token: 0x04002ABD RID: 10941
	BuffBlink,
	// Token: 0x04002ABE RID: 10942
	BuffResistance,
	// Token: 0x04002ABF RID: 10943
	CraftingIngredientCount,
	// Token: 0x04002AC0 RID: 10944
	EntityPenetrationCount,
	// Token: 0x04002AC1 RID: 10945
	BlockPenetrationFactor,
	// Token: 0x04002AC2 RID: 10946
	JunkDroneModCooldown,
	// Token: 0x04002AC3 RID: 10947
	HeadshotDamageModifier,
	// Token: 0x04002AC4 RID: 10948
	Count
}
