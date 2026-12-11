using System;

namespace SandboxOptions
{
	// Token: 0x02001908 RID: 6408
	public enum SandboxOptions
	{
		// Token: 0x040094F9 RID: 38137
		RangedDamage,
		// Token: 0x040094FA RID: 38138
		MeleeDamage,
		// Token: 0x040094FB RID: 38139
		BlockDamage,
		// Token: 0x040094FC RID: 38140
		TerrainDamage,
		// Token: 0x040094FD RID: 38141
		HeadshotMultiplier,
		// Token: 0x040094FE RID: 38142
		CrouchSpeed,
		// Token: 0x040094FF RID: 38143
		WalkSpeed,
		// Token: 0x04009500 RID: 38144
		RunSpeed,
		// Token: 0x04009501 RID: 38145
		JumpStrength,
		// Token: 0x04009502 RID: 38146
		StaminaUsage,
		// Token: 0x04009503 RID: 38147
		StaminaRegen,
		// Token: 0x04009504 RID: 38148
		PlayerLevelBonusApplied,
		// Token: 0x04009505 RID: 38149
		JarRefund,
		// Token: 0x04009506 RID: 38150
		ShowHealthBars,
		// Token: 0x04009507 RID: 38151
		ShowEnemyDamage,
		// Token: 0x04009508 RID: 38152
		NewbieCoat,
		// Token: 0x04009509 RID: 38153
		HeadshotMode,
		// Token: 0x0400950A RID: 38154
		IncomingDamage,
		// Token: 0x0400950B RID: 38155
		XPMultiplier,
		// Token: 0x0400950C RID: 38156
		ShowXP,
		// Token: 0x0400950D RID: 38157
		EncumbranceModifier,
		// Token: 0x0400950E RID: 38158
		ItemDegradation,
		// Token: 0x0400950F RID: 38159
		LoseItemsOnDeathType,
		// Token: 0x04009510 RID: 38160
		LoseItemsOnDeathCount,
		// Token: 0x04009511 RID: 38161
		DegradeItemsOnDeath,
		// Token: 0x04009512 RID: 38162
		DegradeAmountOnDeath,
		// Token: 0x04009513 RID: 38163
		DeathPenalty,
		// Token: 0x04009514 RID: 38164
		DropOnDeath,
		// Token: 0x04009515 RID: 38165
		DropOnQuit,
		// Token: 0x04009516 RID: 38166
		InfectionRate,
		// Token: 0x04009517 RID: 38167
		EnemySpawnMode,
		// Token: 0x04009518 RID: 38168
		EntityDamage,
		// Token: 0x04009519 RID: 38169
		BlockDamageAI,
		// Token: 0x0400951A RID: 38170
		BlockDamageAIBM,
		// Token: 0x0400951B RID: 38171
		ZombieMove,
		// Token: 0x0400951C RID: 38172
		ZombieMoveNight,
		// Token: 0x0400951D RID: 38173
		ZombieFeralMove,
		// Token: 0x0400951E RID: 38174
		ZombieBMMove,
		// Token: 0x0400951F RID: 38175
		ZombieFeralSense,
		// Token: 0x04009520 RID: 38176
		AISmellMode,
		// Token: 0x04009521 RID: 38177
		AllowZombieDigging,
		// Token: 0x04009522 RID: 38178
		ZombieRageChance,
		// Token: 0x04009523 RID: 38179
		EntityIncomingDamage,
		// Token: 0x04009524 RID: 38180
		MaxEnemyTier,
		// Token: 0x04009525 RID: 38181
		BiomeDayZombieRespawn,
		// Token: 0x04009526 RID: 38182
		BiomeDayAnimalRespawn,
		// Token: 0x04009527 RID: 38183
		BiomeDayEnemyDensity,
		// Token: 0x04009528 RID: 38184
		ZombiesEatAnimals,
		// Token: 0x04009529 RID: 38185
		BloodMoonFrequency,
		// Token: 0x0400952A RID: 38186
		BloodMoonRange,
		// Token: 0x0400952B RID: 38187
		BloodMoonWarning,
		// Token: 0x0400952C RID: 38188
		BloodMoonEnemyCount,
		// Token: 0x0400952D RID: 38189
		AirDropFrequency,
		// Token: 0x0400952E RID: 38190
		AirDropMarker,
		// Token: 0x0400952F RID: 38191
		AirDropRandomTime,
		// Token: 0x04009530 RID: 38192
		BiomeProgression,
		// Token: 0x04009531 RID: 38193
		TemperatureSurvival,
		// Token: 0x04009532 RID: 38194
		StormFreq,
		// Token: 0x04009533 RID: 38195
		StormWarning,
		// Token: 0x04009534 RID: 38196
		HeatMapSensitivity,
		// Token: 0x04009535 RID: 38197
		GlobalGSModifier,
		// Token: 0x04009536 RID: 38198
		BiomeGSModifier,
		// Token: 0x04009537 RID: 38199
		GlobalLSModifier,
		// Token: 0x04009538 RID: 38200
		BiomeLSModifier,
		// Token: 0x04009539 RID: 38201
		POITierLSModifier,
		// Token: 0x0400953A RID: 38202
		GlobalTSModifier,
		// Token: 0x0400953B RID: 38203
		DayNightLength,
		// Token: 0x0400953C RID: 38204
		DayLightLength,
		// Token: 0x0400953D RID: 38205
		AllowMap,
		// Token: 0x0400953E RID: 38206
		AllowCompass,
		// Token: 0x0400953F RID: 38207
		AllowScreenMarkers,
		// Token: 0x04009540 RID: 38208
		ShowLocationInfo,
		// Token: 0x04009541 RID: 38209
		ShowDayTime,
		// Token: 0x04009542 RID: 38210
		WorkstationsInTheWild,
		// Token: 0x04009543 RID: 38211
		MaxTechType,
		// Token: 0x04009544 RID: 38212
		LootRespawnDays,
		// Token: 0x04009545 RID: 38213
		LootTimer,
		// Token: 0x04009546 RID: 38214
		LootMaxTier,
		// Token: 0x04009547 RID: 38215
		GlobalLootCount,
		// Token: 0x04009548 RID: 38216
		FoodLootCount,
		// Token: 0x04009549 RID: 38217
		DrinkLootCount,
		// Token: 0x0400954A RID: 38218
		MedicalLootCount,
		// Token: 0x0400954B RID: 38219
		AmmoLootCount,
		// Token: 0x0400954C RID: 38220
		ResourceLootCount,
		// Token: 0x0400954D RID: 38221
		ArmorLootCount,
		// Token: 0x0400954E RID: 38222
		MeleeLootCount,
		// Token: 0x0400954F RID: 38223
		RangedLootCount,
		// Token: 0x04009550 RID: 38224
		DukesLootCount,
		// Token: 0x04009551 RID: 38225
		CraftingMagazinesLootCount,
		// Token: 0x04009552 RID: 38226
		TreasureMapChance,
		// Token: 0x04009553 RID: 38227
		LootBagChance,
		// Token: 0x04009554 RID: 38228
		CropOutput,
		// Token: 0x04009555 RID: 38229
		SeedDropOutput,
		// Token: 0x04009556 RID: 38230
		CropGrowthSpeed,
		// Token: 0x04009557 RID: 38231
		BackpackCrafting,
		// Token: 0x04009558 RID: 38232
		WorkstationCrafting,
		// Token: 0x04009559 RID: 38233
		CraftingProgression,
		// Token: 0x0400955A RID: 38234
		CraftingTime,
		// Token: 0x0400955B RID: 38235
		CraftingInput,
		// Token: 0x0400955C RID: 38236
		CraftingOutput,
		// Token: 0x0400955D RID: 38237
		CraftingMaxTier,
		// Token: 0x0400955E RID: 38238
		MiningOutput,
		// Token: 0x0400955F RID: 38239
		HarvestingOutput,
		// Token: 0x04009560 RID: 38240
		ScrappingOutput,
		// Token: 0x04009561 RID: 38241
		SmeltingType,
		// Token: 0x04009562 RID: 38242
		DewCollectorTime,
		// Token: 0x04009563 RID: 38243
		DewCollectorOutput,
		// Token: 0x04009564 RID: 38244
		DewCollectorInput,
		// Token: 0x04009565 RID: 38245
		ApiaryTime,
		// Token: 0x04009566 RID: 38246
		ApiaryOutput,
		// Token: 0x04009567 RID: 38247
		ApiaryInput,
		// Token: 0x04009568 RID: 38248
		BookLootCount,
		// Token: 0x04009569 RID: 38249
		CrouchRunSpeed,
		// Token: 0x0400956A RID: 38250
		RepairTypes,
		// Token: 0x0400956B RID: 38251
		MaxDegradationAmount,
		// Token: 0x0400956C RID: 38252
		PointsPerMagazine,
		// Token: 0x0400956D RID: 38253
		SkillGainRate,
		// Token: 0x0400956E RID: 38254
		SkillPointsPerLevel,
		// Token: 0x0400956F RID: 38255
		QuestsEnabled,
		// Token: 0x04009570 RID: 38256
		IntroQuestEnabled,
		// Token: 0x04009571 RID: 38257
		TraderToTraderQuestsEnabled,
		// Token: 0x04009572 RID: 38258
		StarterSkillPoints,
		// Token: 0x04009573 RID: 38259
		QuestsPerTier,
		// Token: 0x04009574 RID: 38260
		QuestProgressionDailyLimit,
		// Token: 0x04009575 RID: 38261
		BuriedQuestsEnabled,
		// Token: 0x04009576 RID: 38262
		POIQuestsEnabled,
		// Token: 0x04009577 RID: 38263
		TraderDialog,
		// Token: 0x04009578 RID: 38264
		TraderHours,
		// Token: 0x04009579 RID: 38265
		TradersEnabled,
		// Token: 0x0400957A RID: 38266
		VendingEnabled,
		// Token: 0x0400957B RID: 38267
		TraderSellPrices,
		// Token: 0x0400957C RID: 38268
		TraderBuyPrices,
		// Token: 0x0400957D RID: 38269
		TraderProtection,
		// Token: 0x0400957E RID: 38270
		TraderResetInterval,
		// Token: 0x0400957F RID: 38271
		TraderItemAbundance,
		// Token: 0x04009580 RID: 38272
		TraderBuyLimit,
		// Token: 0x04009581 RID: 38273
		TraderMaxTier,
		// Token: 0x04009582 RID: 38274
		VendingResetInterval,
		// Token: 0x04009583 RID: 38275
		VendingItemAbundance,
		// Token: 0x04009584 RID: 38276
		ChallengesEnabled,
		// Token: 0x04009585 RID: 38277
		IntroChallengesEnabled,
		// Token: 0x04009586 RID: 38278
		VehicleFuelUsage,
		// Token: 0x04009587 RID: 38279
		VehicleEntityDamage,
		// Token: 0x04009588 RID: 38280
		VehicleBlockDamage,
		// Token: 0x04009589 RID: 38281
		VehicleSelfDamage,
		// Token: 0x0400958A RID: 38282
		ElectricalOutput,
		// Token: 0x0400958B RID: 38283
		SillyCelebrate,
		// Token: 0x0400958C RID: 38284
		SillyBigHeads,
		// Token: 0x0400958D RID: 38285
		SillyTinyZombies,
		// Token: 0x0400958E RID: 38286
		SillySounds,
		// Token: 0x0400958F RID: 38287
		SillyLowGravity,
		// Token: 0x04009590 RID: 38288
		SillyBlackandWhite,
		// Token: 0x04009591 RID: 38289
		ChickenCoopTime,
		// Token: 0x04009592 RID: 38290
		ChickenCoopOutput,
		// Token: 0x04009593 RID: 38291
		ChickenCoopInput,
		// Token: 0x04009594 RID: 38292
		BiomeDayAnimalDensity,
		// Token: 0x04009595 RID: 38293
		BiomeNightZombieRespawn,
		// Token: 0x04009596 RID: 38294
		BiomeNightAnimalRespawn,
		// Token: 0x04009597 RID: 38295
		BiomeNightEnemyDensity,
		// Token: 0x04009598 RID: 38296
		BiomeNightAnimalDensity,
		// Token: 0x04009599 RID: 38297
		InfectionChance,
		// Token: 0x0400959A RID: 38298
		HungerMultiplier,
		// Token: 0x0400959B RID: 38299
		ThirstMultiplier,
		// Token: 0x0400959C RID: 38300
		StackSizeMultiplier,
		// Token: 0x0400959D RID: 38301
		FullChickenStressEvent,
		// Token: 0x0400959E RID: 38302
		Max
	}
}
