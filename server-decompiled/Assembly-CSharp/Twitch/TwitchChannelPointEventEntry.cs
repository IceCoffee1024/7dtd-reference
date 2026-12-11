using System;
using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;

namespace Twitch
{
	// Token: 0x0200189A RID: 6298
	public class TwitchChannelPointEventEntry : BaseTwitchEventEntry
	{
		// Token: 0x0600C1EC RID: 49644 RVA: 0x0047404A File Offset: 0x0047224A
		public override bool IsValid(int amount = -1, string name = "", TwitchSubEventEntry.SubTierTypes subTier = TwitchSubEventEntry.SubTierTypes.Any)
		{
			return this.ChannelPointTitle == name;
		}

		// Token: 0x0600C1ED RID: 49645 RVA: 0x00474058 File Offset: 0x00472258
		public TwitchChannelPointEventEntry.CreateCustomReward SetupRewardEntry(string channelID)
		{
			return new TwitchChannelPointEventEntry.CreateCustomReward
			{
				broadcaster_id = channelID,
				title = this.ChannelPointTitle,
				cost = this.Cost,
				is_max_per_user_per_stream_enabled = (this.MaxPerUserPerStream > 0),
				max_per_user_per_stream = this.MaxPerUserPerStream,
				is_max_per_stream_enabled = (this.MaxPerStream > 0),
				max_per_stream = this.MaxPerStream,
				is_global_cooldown_enabled = (this.GlobalCooldown > 0),
				global_cooldown_seconds = this.GlobalCooldown
			};
		}

		// Token: 0x0600C1EE RID: 49646 RVA: 0x004740DA File Offset: 0x004722DA
		public static IEnumerator CreateCustomRewardPost(TwitchChannelPointEventEntry.CreateCustomReward _rd, Action<string> _onSucess, Action<string> _onFail)
		{
			yield return new WaitUntil(() => TwitchManager.Current.Authentication != null && TwitchManager.Current.Authentication.oauth != "" && TwitchManager.Current.Authentication.userID != "");
			Log.Out("creating Custom reward on: " + TwitchManager.Current.Authentication.userID);
			string text = "https://api.twitch.tv/helix/channel_points/custom_rewards?broadcaster_id=" + TwitchManager.Current.Authentication.userID;
			string text2 = JsonUtility.ToJson(_rd);
			using (UnityWebRequest req = UnityWebRequest.Put(text, text2))
			{
				req.method = "POST";
				req.SetRequestHeader("Authorization", "Bearer " + TwitchManager.Current.Authentication.oauth.Substring(6));
				req.SetRequestHeader("Client-Id", TwitchAuthentication.client_id);
				req.SetRequestHeader("Content-Type", "application/json");
				yield return req.SendWebRequest();
				if (req.result == UnityWebRequest.Result.Success)
				{
					Log.Out("sucessfully created Custom Channel Points Reward");
					_onSucess(req.downloadHandler.text);
				}
				else
				{
					TwitchChannelPointEventEntry.ErrorResponse errorResponse = JsonConvert.DeserializeObject<TwitchChannelPointEventEntry.ErrorResponse>(req.downloadHandler.text);
					if (errorResponse != null)
					{
						_onFail("response code: " + errorResponse.status + "\nmessage: " + errorResponse.message);
					}
					else
					{
						_onFail("Something went wrong. Please Try again.");
					}
				}
			}
			UnityWebRequest req = null;
			yield break;
			yield break;
		}

		// Token: 0x0600C1EF RID: 49647 RVA: 0x004740F7 File Offset: 0x004722F7
		public static IEnumerator DeleteCustomRewardsDelete(string id, Action<string> _onSucess, Action<string> _onFail)
		{
			string text = string.Format("https://api.twitch.tv/helix/channel_points/custom_rewards?broadcaster_id={0}&id={1}", TwitchManager.Current.Authentication.userID, id);
			using (UnityWebRequest req = UnityWebRequest.Delete(text))
			{
				req.method = "DELETE";
				req.SetRequestHeader("Authorization", "Bearer " + TwitchManager.Current.Authentication.oauth.Substring(6));
				req.SetRequestHeader("Client-Id", TwitchAuthentication.client_id);
				yield return req.SendWebRequest();
				if (req.result == UnityWebRequest.Result.Success)
				{
					_onSucess("Success");
				}
				else
				{
					Debug.Log(string.Format("response code: {0}", req.responseCode));
					if (req.responseCode == 404L)
					{
						_onSucess("Not Found");
					}
					else
					{
						TwitchChannelPointEventEntry.ErrorResponse errorResponse = JsonConvert.DeserializeObject<TwitchChannelPointEventEntry.ErrorResponse>(req.downloadHandler.text);
						if (errorResponse != null)
						{
							_onFail(errorResponse.message);
						}
						else
						{
							_onFail("Something went wrong. Please Try again.");
						}
					}
				}
			}
			UnityWebRequest req = null;
			yield break;
			yield break;
		}

		// Token: 0x040091A0 RID: 37280
		public string ChannelPointTitle = "";

		// Token: 0x040091A1 RID: 37281
		public int Cost = 1000;

		// Token: 0x040091A2 RID: 37282
		public int MaxPerUserPerStream;

		// Token: 0x040091A3 RID: 37283
		public int MaxPerStream;

		// Token: 0x040091A4 RID: 37284
		public int GlobalCooldown;

		// Token: 0x040091A5 RID: 37285
		public string ChannelPointID = "";

		// Token: 0x040091A6 RID: 37286
		public bool AutoCreate = true;

		// Token: 0x0200189B RID: 6299
		[Serializable]
		public class CreateCustomRewards
		{
			// Token: 0x040091A7 RID: 37287
			public List<TwitchChannelPointEventEntry.CreateCustomReward> data = new List<TwitchChannelPointEventEntry.CreateCustomReward>();
		}

		// Token: 0x0200189C RID: 6300
		[Serializable]
		public class CreateCustomReward
		{
			// Token: 0x040091A8 RID: 37288
			public string broadcaster_id;

			// Token: 0x040091A9 RID: 37289
			public string title;

			// Token: 0x040091AA RID: 37290
			public string background_color = "#F13030";

			// Token: 0x040091AB RID: 37291
			public int cost;

			// Token: 0x040091AC RID: 37292
			public int max_per_user_per_stream;

			// Token: 0x040091AD RID: 37293
			public bool is_max_per_user_per_stream_enabled;

			// Token: 0x040091AE RID: 37294
			public int max_per_stream;

			// Token: 0x040091AF RID: 37295
			public bool is_max_per_stream_enabled;

			// Token: 0x040091B0 RID: 37296
			public int global_cooldown_seconds;

			// Token: 0x040091B1 RID: 37297
			public bool is_global_cooldown_enabled;
		}

		// Token: 0x0200189D RID: 6301
		[Serializable]
		public class CreateCustomRewardResponses
		{
			// Token: 0x040091B2 RID: 37298
			public List<TwitchChannelPointEventEntry.CreateCustomRewardResponse> data;
		}

		// Token: 0x0200189E RID: 6302
		[Serializable]
		public class CreateCustomRewardResponse
		{
			// Token: 0x040091B3 RID: 37299
			public string id;

			// Token: 0x040091B4 RID: 37300
			public string title;
		}

		// Token: 0x0200189F RID: 6303
		[Serializable]
		public class ErrorResponse
		{
			// Token: 0x040091B5 RID: 37301
			public string status;

			// Token: 0x040091B6 RID: 37302
			public string message;
		}
	}
}
