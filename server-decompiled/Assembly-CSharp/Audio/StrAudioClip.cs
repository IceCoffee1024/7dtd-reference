using System;

namespace Audio
{
	// Token: 0x02001B7E RID: 7038
	public class StrAudioClip
	{
		// Token: 0x0400A00D RID: 40973
		public const string ItemCollected = "item_pickup";

		// Token: 0x0400A00E RID: 40974
		public const string ItemPlantCollected = "item_plant_pickup";

		// Token: 0x0400A00F RID: 40975
		public const string EntityHitsGround = "entityhitsground";

		// Token: 0x0400A010 RID: 40976
		public const string ItemDropped = "itemdropped";

		// Token: 0x0400A011 RID: 40977
		public const string OpenDoor = "open_door_wood";

		// Token: 0x0400A012 RID: 40978
		public const string CloseDoor = "close_door_wood";

		// Token: 0x0400A013 RID: 40979
		public const string FallingIntoWater = "waterfallinginto";

		// Token: 0x0400A014 RID: 40980
		public const string BuildingCompleted = "placeblock";

		// Token: 0x0400A015 RID: 40981
		public const string RotateBlock = "rotateblock";

		// Token: 0x0400A016 RID: 40982
		public const string TrunkBreaks = "trunkbreak";

		// Token: 0x0400A017 RID: 40983
		public const string TrunkFallImpact = "treefallimpact";

		// Token: 0x0400A018 RID: 40984
		public const string FlashlightToggle = "flashlight_toggle";

		// Token: 0x0400A019 RID: 40985
		public const string GenericHolster = "generic_holster";

		// Token: 0x0400A01A RID: 40986
		public const string GenericUnholster = "generic_unholster";

		// Token: 0x0400A01B RID: 40987
		public const string MissingItemToRepair = "missingitemtorepair";

		// Token: 0x0400A01C RID: 40988
		public const string CraftingClick = "craft_click_craft";

		// Token: 0x0400A01D RID: 40989
		public const string RecipeUnlocked = "recipe_unlocked";

		// Token: 0x0400A01E RID: 40990
		public const string OpenInventory = "open_inventory";

		// Token: 0x0400A01F RID: 40991
		public const string CloseInventory = "close_inventory";

		// Token: 0x0400A020 RID: 40992
		public const string CampfireOpen = "campfire_open";

		// Token: 0x0400A021 RID: 40993
		public const string CampfireClose = "campfire_close";

		// Token: 0x0400A022 RID: 40994
		public const string CampfireCookClick = "campfire_cook_click";

		// Token: 0x0400A023 RID: 40995
		public const string ForgeOpen = "forge_open";

		// Token: 0x0400A024 RID: 40996
		public const string ForgeClose = "forge_close";

		// Token: 0x0400A025 RID: 40997
		public const string ForgeSmeltClick = "forge_smelt_click";

		// Token: 0x0400A026 RID: 40998
		public const string ForgeBurn = "forge_burn_fuel";

		// Token: 0x0400A027 RID: 40999
		public const string ForgeFireDie = "forge_fire_die";

		// Token: 0x0400A028 RID: 41000
		public const string CementMixerOpen = "cement_mixer_open";

		// Token: 0x0400A029 RID: 41001
		public const string CementMixerClose = "cement_mixer_close";

		// Token: 0x0400A02A RID: 41002
		public const string CementMixerClick = "cement_mixer_start_click";

		// Token: 0x0400A02B RID: 41003
		public const string CraftComplete = "craft_complete_item";

		// Token: 0x0400A02C RID: 41004
		public const string CampfireComplete = "campfire_complete_item";

		// Token: 0x0400A02D RID: 41005
		public const string ForgeComplete = "forge_item_complete";

		// Token: 0x0400A02E RID: 41006
		public const string CementMixerComplete = "cement_mixer_complete";

		// Token: 0x0400A02F RID: 41007
		public const string ChemStationOpen = "chem_station_open";

		// Token: 0x0400A030 RID: 41008
		public const string ChemStationClose = "chem_station_close";

		// Token: 0x0400A031 RID: 41009
		public const string ChemStationClick = "chem_station_mix_click";

		// Token: 0x0400A032 RID: 41010
		public const string ChemStationComplete = "chem_station_complete_item";

		// Token: 0x0400A033 RID: 41011
		public const string QuestNoteOffered = "quest_note_offer";

		// Token: 0x0400A034 RID: 41012
		public const string QuestNoteDeclined = "quest_note_decline";

		// Token: 0x0400A035 RID: 41013
		public const string QuestStarted = "quest_started";

		// Token: 0x0400A036 RID: 41014
		public const string QuestFailed = "quest_failed";

		// Token: 0x0400A037 RID: 41015
		public const string QuestCompleted = "quest_subtask_complete";

		// Token: 0x0400A038 RID: 41016
		public const string QuestObjective = "quest_objective_complete";

		// Token: 0x0400A039 RID: 41017
		public const string QuestChainCompleted = "quest_master_complete";

		// Token: 0x0400A03A RID: 41018
		public const string SkillPurchase = "ui_skill_purchase";

		// Token: 0x0400A03B RID: 41019
		public const string TraderPurchase = "ui_trader_purchase";

		// Token: 0x0400A03C RID: 41020
		public const string VendingPurchase = "ui_vending_purchase";

		// Token: 0x0400A03D RID: 41021
		public const string VendingOpen = "open_vending";

		// Token: 0x0400A03E RID: 41022
		public const string VendingClose = "close_vending";

		// Token: 0x0400A03F RID: 41023
		public const string UITab = "ui_tab";

		// Token: 0x0400A040 RID: 41024
		public const string UIHover = "ui_hover";

		// Token: 0x0400A041 RID: 41025
		public const string UIDenied = "ui_denied";

		// Token: 0x0400A042 RID: 41026
		public const string MapZoomIn = "map_zoom_in";

		// Token: 0x0400A043 RID: 41027
		public const string MapZoomOut = "map_zoom_out";

		// Token: 0x0400A044 RID: 41028
		public const string WaypointAdd = "ui_waypoint_add";

		// Token: 0x0400A045 RID: 41029
		public const string WaypointDelete = "ui_waypoint_delete";

		// Token: 0x0400A046 RID: 41030
		public const string PickupItem = "craft_take_item";

		// Token: 0x0400A047 RID: 41031
		public const string PlaceItem = "craft_place_item";

		// Token: 0x0400A048 RID: 41032
		public const string SignOpen = "open_sign";

		// Token: 0x0400A049 RID: 41033
		public const string SignClose = "close_sign";

		// Token: 0x0400A04A RID: 41034
		public const string BatteryBankStart = "batterybank_start";

		// Token: 0x0400A04B RID: 41035
		public const string BatteryBankStop = "batterybank_stop";

		// Token: 0x0400A04C RID: 41036
		public const string GeneratorStart = "generator_start";

		// Token: 0x0400A04D RID: 41037
		public const string GeneratorStop = "generator_stop";

		// Token: 0x0400A04E RID: 41038
		public const string SolarPanelStart = "solarpanel_on";

		// Token: 0x0400A04F RID: 41039
		public const string SolarPanelStop = "solarpanel_off";

		// Token: 0x0400A050 RID: 41040
		public const string SwitchOn = "switch_up";

		// Token: 0x0400A051 RID: 41041
		public const string SwitchOff = "switch_down";

		// Token: 0x0400A052 RID: 41042
		public const string WireConnectLive = "wire_live_connect";

		// Token: 0x0400A053 RID: 41043
		public const string WireConnectDead = "wire_dead_connect";

		// Token: 0x0400A054 RID: 41044
		public const string WireBreakLive = "wire_live_break";

		// Token: 0x0400A055 RID: 41045
		public const string WireBreakDead = "wire_dead_break";

		// Token: 0x0400A056 RID: 41046
		public const string PressurePlateDown = "pressureplate_down";

		// Token: 0x0400A057 RID: 41047
		public const string PressurePlateUp = "pressureplate_up";

		// Token: 0x0400A058 RID: 41048
		public const string MotionSensorTrigger = "motion_sensor_trigger";

		// Token: 0x0400A059 RID: 41049
		public const string TripWireTrigger = "trip_wire_trigger";

		// Token: 0x0400A05A RID: 41050
		public const string LightOn = "light_on";

		// Token: 0x0400A05B RID: 41051
		public const string LightOff = "light_off";

		// Token: 0x0400A05C RID: 41052
		public const string TimerRelayStart = "timer_start";

		// Token: 0x0400A05D RID: 41053
		public const string TimerRelayStop = "timer_stop";

		// Token: 0x0400A05E RID: 41054
		public const string ItemBreak = "itembreak";

		// Token: 0x0400A05F RID: 41055
		public const string TwitchNoAttack = "twitch_no_attack";

		// Token: 0x0400A060 RID: 41056
		public const string TwitchVoteAdded = "twitch_vote_received";

		// Token: 0x0400A061 RID: 41057
		public const string TwitchVoteStarted = "twitch_vote_started";

		// Token: 0x0400A062 RID: 41058
		public const string TwitchVoteEnded = "twitch_vote_ended";

		// Token: 0x0400A063 RID: 41059
		public const string TwitchInflate = "twitch_bighead_inflate";

		// Token: 0x0400A064 RID: 41060
		public const string TwitchDeflate = "twitch_bighead_deflate";

		// Token: 0x0400A065 RID: 41061
		public const string TwitchCelebrate = "twitch_celebrate";

		// Token: 0x0400A066 RID: 41062
		public const string TwitchBalloonPop = "twitch_baseball_balloon_pop";

		// Token: 0x0400A067 RID: 41063
		public const string TwitchBalloonSpawn = "twitch_balloon_spawn";

		// Token: 0x0400A068 RID: 41064
		public const string TwitchBalloonDespawn = "twitch_balloon_despawn";

		// Token: 0x0400A069 RID: 41065
		public const string TwitchRefund = "twitch_refund";

		// Token: 0x0400A06A RID: 41066
		public const string TwitchPausedActions = "twitch_pause";

		// Token: 0x0400A06B RID: 41067
		public const string TwitchUnPausedActions = "twitch_unpause";

		// Token: 0x0400A06C RID: 41068
		public const string PartyInviteRecieve = "party_invite_receive";

		// Token: 0x0400A06D RID: 41069
		public const string PartyJoin = "party_join";

		// Token: 0x0400A06E RID: 41070
		public const string PartyLeave = "party_leave";

		// Token: 0x0400A06F RID: 41071
		public const string PartyMemberJoin = "party_member_join";

		// Token: 0x0400A070 RID: 41072
		public const string PartyMemberLeave = "party_member_leave";

		// Token: 0x0400A071 RID: 41073
		public const string ChallengeTrack = "ui_challenge_track";

		// Token: 0x0400A072 RID: 41074
		public const string ChallengeRedeem = "ui_challenge_redeem";

		// Token: 0x0400A073 RID: 41075
		public const string ChallengeComplete = "ui_challenge_complete";

		// Token: 0x0400A074 RID: 41076
		public const string ChallengeCompleteRow = "ui_challenge_complete_row";

		// Token: 0x0400A075 RID: 41077
		public const string ChallengeUnhideRow = "ui_challenge_unhide_row";

		// Token: 0x0400A076 RID: 41078
		public const string ChallengeObjectiveComplete = "ui_challenge_objective_complete";
	}
}
