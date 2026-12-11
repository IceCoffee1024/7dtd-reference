using System;
using System.Collections.Generic;

namespace Services.Analytics
{
	// Token: 0x020016B4 RID: 5812
	public static class EventTypes
	{
		// Token: 0x04008814 RID: 34836
		public static readonly Dictionary<string, int> VersionDictionary = new Dictionary<string, int>
		{
			{ "login", 3 },
			{ "heartbeat", 6 },
			{ "hardware_info", 2 },
			{ "server_start", 4 },
			{ "player_join_server", 4 },
			{ "challenge_claimed", 2 },
			{ "challenge_completed", 2 },
			{ "dlc_ownership", 0 },
			{ "cosmetic_usage", 1 },
			{ "quest_added", 4 },
			{ "player_death", 5 },
			{ "quest_removed", 3 },
			{ "equipment_usage", 0 },
			{ "quest_progression", 5 },
			{ "player_skill_points", 1 },
			{ "player_crafting_skill_progression", 1 },
			{ "camera_toggle", 0 },
			{ "player_perk_progression", 3 },
			{ "quest_reward", 0 },
			{ "toolbelt_usage", 2 },
			{ "player_state", 0 }
		};
	}
}
