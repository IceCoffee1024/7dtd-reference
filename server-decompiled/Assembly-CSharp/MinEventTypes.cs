using System;

// Token: 0x0200072C RID: 1836
public enum MinEventTypes
{
	// Token: 0x04002CDA RID: 11482
	onSelfBuffStart,
	// Token: 0x04002CDB RID: 11483
	onSelfBuffUpdate,
	// Token: 0x04002CDC RID: 11484
	onSelfBuffFinish,
	// Token: 0x04002CDD RID: 11485
	onSelfBuffRemove,
	// Token: 0x04002CDE RID: 11486
	onSelfBuffStack,
	// Token: 0x04002CDF RID: 11487
	onSelfProgressionUpdate,
	// Token: 0x04002CE0 RID: 11488
	onSelfChallengeCompleteUpdate,
	// Token: 0x04002CE1 RID: 11489
	onOtherDamagedSelf,
	// Token: 0x04002CE2 RID: 11490
	onOtherAttackedSelf,
	// Token: 0x04002CE3 RID: 11491
	onOtherHealedSelf,
	// Token: 0x04002CE4 RID: 11492
	onSelfDamagedOther,
	// Token: 0x04002CE5 RID: 11493
	onSelfAttackedOther,
	// Token: 0x04002CE6 RID: 11494
	onSelfVehicleAttackedOther,
	// Token: 0x04002CE7 RID: 11495
	onSelfHealedOther,
	// Token: 0x04002CE8 RID: 11496
	onSelfExplosionAttackedOther,
	// Token: 0x04002CE9 RID: 11497
	onSelfExplosionDamagedOther,
	// Token: 0x04002CEA RID: 11498
	onSelfExplosionMissEntity,
	// Token: 0x04002CEB RID: 11499
	onSelfDamagedSelf,
	// Token: 0x04002CEC RID: 11500
	onSelfHealedSelf,
	// Token: 0x04002CED RID: 11501
	onSelfKilledOther,
	// Token: 0x04002CEE RID: 11502
	onOtherKilledSelf,
	// Token: 0x04002CEF RID: 11503
	onBlockKilledSelf,
	// Token: 0x04002CF0 RID: 11504
	onSelfKilledSelf,
	// Token: 0x04002CF1 RID: 11505
	onSelfDied,
	// Token: 0x04002CF2 RID: 11506
	onSelfPrimaryActionStart,
	// Token: 0x04002CF3 RID: 11507
	onSelfPrimaryActionRayHit,
	// Token: 0x04002CF4 RID: 11508
	onSelfPrimaryActionRayMiss,
	// Token: 0x04002CF5 RID: 11509
	onSelfPrimaryActionGrazeHit,
	// Token: 0x04002CF6 RID: 11510
	onSelfPrimaryActionGrazeMiss,
	// Token: 0x04002CF7 RID: 11511
	onSelfPrimaryActionEnd,
	// Token: 0x04002CF8 RID: 11512
	onSelfPrimaryActionUpdate,
	// Token: 0x04002CF9 RID: 11513
	onSelfPrimaryActionMissEntity,
	// Token: 0x04002CFA RID: 11514
	onSelfSecondaryActionStart,
	// Token: 0x04002CFB RID: 11515
	onSelfSecondaryActionRayHit,
	// Token: 0x04002CFC RID: 11516
	onSelfSecondaryActionRayMiss,
	// Token: 0x04002CFD RID: 11517
	onSelfSecondaryActionGrazeHit,
	// Token: 0x04002CFE RID: 11518
	onSelfSecondaryActionGrazeMiss,
	// Token: 0x04002CFF RID: 11519
	onSelfSecondaryActionEnd,
	// Token: 0x04002D00 RID: 11520
	onSelfSecondaryActionUpdate,
	// Token: 0x04002D01 RID: 11521
	onSelfSecondaryActionMissEntity,
	// Token: 0x04002D02 RID: 11522
	onSelfAction2Start,
	// Token: 0x04002D03 RID: 11523
	onSelfAction2Update,
	// Token: 0x04002D04 RID: 11524
	onSelfAction2End,
	// Token: 0x04002D05 RID: 11525
	onSelfRepairBlock,
	// Token: 0x04002D06 RID: 11526
	onSelfPlaceBlock,
	// Token: 0x04002D07 RID: 11527
	onSelfUpgradedBlock,
	// Token: 0x04002D08 RID: 11528
	onSelfDamagedBlock,
	// Token: 0x04002D09 RID: 11529
	onSelfDestroyedBlock,
	// Token: 0x04002D0A RID: 11530
	onSelfHarvestBlock,
	// Token: 0x04002D0B RID: 11531
	onSelfHarvestOther,
	// Token: 0x04002D0C RID: 11532
	onOtherEnteredRange,
	// Token: 0x04002D0D RID: 11533
	onOtherLeftRange,
	// Token: 0x04002D0E RID: 11534
	onSelfRangedBurstShotStart,
	// Token: 0x04002D0F RID: 11535
	onSelfRangedBurstShotEnd,
	// Token: 0x04002D10 RID: 11536
	onSelfEquipStart,
	// Token: 0x04002D11 RID: 11537
	onSelfEquipChanged,
	// Token: 0x04002D12 RID: 11538
	onSelfEquipUpdate,
	// Token: 0x04002D13 RID: 11539
	onSelfEquipStop,
	// Token: 0x04002D14 RID: 11540
	onReloadStart,
	// Token: 0x04002D15 RID: 11541
	onReloadUpdate,
	// Token: 0x04002D16 RID: 11542
	onReloadStop,
	// Token: 0x04002D17 RID: 11543
	onSelfFirstSpawn,
	// Token: 0x04002D18 RID: 11544
	onSelfRespawn,
	// Token: 0x04002D19 RID: 11545
	onSelfLeaveGame,
	// Token: 0x04002D1A RID: 11546
	onSelfEnteredGame,
	// Token: 0x04002D1B RID: 11547
	onSelfTeleported,
	// Token: 0x04002D1C RID: 11548
	onSelfJump,
	// Token: 0x04002D1D RID: 11549
	onSelfLandJump,
	// Token: 0x04002D1E RID: 11550
	onSelfRun,
	// Token: 0x04002D1F RID: 11551
	onSelfWalk,
	// Token: 0x04002D20 RID: 11552
	onSelfCrouch,
	// Token: 0x04002D21 RID: 11553
	onSelfStand,
	// Token: 0x04002D22 RID: 11554
	onSelfAimingGunStart,
	// Token: 0x04002D23 RID: 11555
	onSelfAimingGunStop,
	// Token: 0x04002D24 RID: 11556
	onSelfCrouchRun,
	// Token: 0x04002D25 RID: 11557
	onSelfCrouchWalk,
	// Token: 0x04002D26 RID: 11558
	onSelfSwimStart,
	// Token: 0x04002D27 RID: 11559
	onSelfSwimStop,
	// Token: 0x04002D28 RID: 11560
	onSelfSwimRun,
	// Token: 0x04002D29 RID: 11561
	onSelfSwimIdle,
	// Token: 0x04002D2A RID: 11562
	onSelfWaterSurface,
	// Token: 0x04002D2B RID: 11563
	onSelfWaterSubmerge,
	// Token: 0x04002D2C RID: 11564
	onSelfHoldingItemThrown,
	// Token: 0x04002D2D RID: 11565
	onSelfHoldingItemCreated,
	// Token: 0x04002D2E RID: 11566
	onSelfItemCrafted,
	// Token: 0x04002D2F RID: 11567
	onSelfItemRepaired,
	// Token: 0x04002D30 RID: 11568
	onSelfItemLooted,
	// Token: 0x04002D31 RID: 11569
	onSelfItemLost,
	// Token: 0x04002D32 RID: 11570
	onSelfItemGained,
	// Token: 0x04002D33 RID: 11571
	onSelfItemSold,
	// Token: 0x04002D34 RID: 11572
	onSelfItemBought,
	// Token: 0x04002D35 RID: 11573
	onSelfItemActivate,
	// Token: 0x04002D36 RID: 11574
	onSelfItemDeactivate,
	// Token: 0x04002D37 RID: 11575
	onSelfItemJammedUse,
	// Token: 0x04002D38 RID: 11576
	onSelfChangedView,
	// Token: 0x04002D39 RID: 11577
	onSelfFallImpact,
	// Token: 0x04002D3A RID: 11578
	onProjectilePreImpact,
	// Token: 0x04002D3B RID: 11579
	onProjectileImpact,
	// Token: 0x04002D3C RID: 11580
	onPerkLevelChanged,
	// Token: 0x04002D3D RID: 11581
	onSelfEnteredBiome,
	// Token: 0x04002D3E RID: 11582
	onSelfLootContainer,
	// Token: 0x04002D3F RID: 11583
	onSelfOpenLootContainer,
	// Token: 0x04002D40 RID: 11584
	onSelfCloseLootContainer,
	// Token: 0x04002D41 RID: 11585
	onSelfBiomeLootStageMaxEntered,
	// Token: 0x04002D42 RID: 11586
	onSelfBiomeLootStageMaxExited,
	// Token: 0x04002D43 RID: 11587
	onDismember,
	// Token: 0x04002D44 RID: 11588
	onCombatEntered,
	// Token: 0x04002D45 RID: 11589
	onTrackedEntityLost,
	// Token: 0x04002D46 RID: 11590
	onTreasureRadiusEntered,
	// Token: 0x04002D47 RID: 11591
	onTreasureRadiusExited,
	// Token: 0x04002D48 RID: 11592
	onTreasureRadiusCompleted,
	// Token: 0x04002D49 RID: 11593
	onSelfPickupOther,
	// Token: 0x04002D4A RID: 11594
	onSelfDroppedOther,
	// Token: 0x04002D4B RID: 11595
	onSelfPickedUpByOther,
	// Token: 0x04002D4C RID: 11596
	COUNT
}
