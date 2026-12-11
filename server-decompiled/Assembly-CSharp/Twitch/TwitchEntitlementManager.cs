using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Platform;
using UnityEngine.Networking;

namespace Twitch
{
	// Token: 0x0200182E RID: 6190
	public class TwitchEntitlementManager : IEntitlementValidator
	{
		// Token: 0x170017F2 RID: 6130
		// (get) Token: 0x0600BFC3 RID: 49091 RVA: 0x0046A918 File Offset: 0x00468B18
		public string PlatformID
		{
			[PublicizedFrom(EAccessModifier.Private)]
			get
			{
				return this.prefix + this.owner.User.PlatformUserId.ReadablePlatformUserIdentifier;
			}
		}

		// Token: 0x0600BFC4 RID: 49092 RVA: 0x0046A93A File Offset: 0x00468B3A
		public void Init(IPlatform _owner)
		{
			this.owner = _owner;
			if (!TwitchEntitlementManager.platformIdentifierToPrefix.TryGetValue(_owner.PlatformIdentifier, out this.prefix))
			{
				Log.Warning("could not get platform prefix in Twitch Entitlements Manager");
				return;
			}
		}

		// Token: 0x0600BFC5 RID: 49093 RVA: 0x0046A968 File Offset: 0x00468B68
		public void Init()
		{
			TwitchDropAvailabilityManager.Instance.Updated -= this.OnDropsUpdated;
			TwitchDropAvailabilityManager.Instance.Updated += this.OnDropsUpdated;
			TwitchDropAvailabilityManager.Instance.RegisterSource("rfs://drops.xml");
			TwitchDropAvailabilityManager.Instance.UpdateAll(true);
		}

		// Token: 0x0600BFC6 RID: 49094 RVA: 0x0046A9BC File Offset: 0x00468BBC
		[PublicizedFrom(EAccessModifier.Private)]
		public void OnDropsUpdated(TwitchDropAvailabilityManager mgr)
		{
			List<TwitchDropAvailabilityManager.TwitchDropEntry> list = new List<TwitchDropAvailabilityManager.TwitchDropEntry>();
			mgr.GetEntries(new List<string> { "rfs://drops.xml" }, list);
			TwitchEntitlementManager.EntitlementSetToTwitchMap.Clear();
			foreach (TwitchDropAvailabilityManager.TwitchDropEntry twitchDropEntry in list)
			{
				if (twitchDropEntry.IsAvailable(DateTime.Now))
				{
					TwitchEntitlementManager.EntitlementSetToTwitchMap.Add(twitchDropEntry.EntitlementSet, twitchDropEntry.BenefitId);
				}
			}
			this.FetchEntitlements();
		}

		// Token: 0x0600BFC7 RID: 49095 RVA: 0x0046AA54 File Offset: 0x00468C54
		public void FetchEntitlements()
		{
			this.isFetching = true;
			ThreadManager.StartCoroutine(this.FetchEntitlementsCo());
		}

		// Token: 0x0600BFC8 RID: 49096 RVA: 0x0046AA69 File Offset: 0x00468C69
		[PublicizedFrom(EAccessModifier.Private)]
		public IEnumerator FetchEntitlementsCo()
		{
			UnityWebRequest request = UnityWebRequest.Get("https://xjjvn6hovg33dqetux65clszte0vhysi.lambda-url.us-east-2.on.aws/?platform_id=" + this.PlatformID);
			Log.Out("fetching Twitch entitlements for " + this.PlatformID);
			yield return request.SendWebRequest();
			if (request.result != UnityWebRequest.Result.Success)
			{
				Log.Warning(string.Format("Failed to fetch Twitch entitlements. Result: {0}, Error: {1}", request.result, request.error));
				this.isFetching = false;
				yield break;
			}
			this.hasLinkedAccount = true;
			JArray jarray = (JArray)JObject.Parse(request.downloadHandler.text)["data"];
			TwitchEntitlementManager.entitlements.Clear();
			foreach (JToken jtoken in jarray)
			{
				string text = jtoken.Value<string>("id");
				string text2 = jtoken.Value<string>("benefit_id");
				string text3 = jtoken.Value<string>("fulfillment_status");
				TwitchEntitlementManager.entitlements.Add(new Entitlement
				{
					id = text,
					benefit_id = text2,
					fulfillment_status = text3
				});
			}
			yield return this.FulfillEntitlementsCo(null);
			this.isFetching = false;
			Log.Out(string.Format("Successfully fetched Twitch entitlements. Count: {0}", TwitchEntitlementManager.entitlements.Count));
			yield break;
		}

		// Token: 0x0600BFC9 RID: 49097 RVA: 0x0046AA78 File Offset: 0x00468C78
		public void FulfillEntitlements(Action onSuccess = null)
		{
			GameManager.Instance.StartCoroutine(this.FulfillEntitlementsCo(onSuccess));
		}

		// Token: 0x0600BFCA RID: 49098 RVA: 0x0046AA8C File Offset: 0x00468C8C
		[PublicizedFrom(EAccessModifier.Private)]
		public IEnumerator FulfillEntitlementsCo(Action onSuccess)
		{
			List<string> list = new List<string>();
			foreach (Entitlement entitlement in TwitchEntitlementManager.entitlements)
			{
				if (entitlement.fulfillment_status == "CLAIMED")
				{
					list.Add(entitlement.id);
				}
			}
			if (list.Count == 0)
			{
				yield break;
			}
			string text = JsonConvert.SerializeObject(new FulfillmentPayload
			{
				platform_id = this.PlatformID,
				entitlement_ids = list
			});
			byte[] bytes = Encoding.UTF8.GetBytes(text);
			UnityWebRequest request = new UnityWebRequest("https://ev2dltb7u2pdtwuaphayq5icdy0nmtsx.lambda-url.us-east-2.on.aws/?platform_id=" + this.PlatformID, "POST")
			{
				uploadHandler = new UploadHandlerRaw(bytes),
				downloadHandler = new DownloadHandlerBuffer()
			};
			request.SetRequestHeader("Content-Type", "application/json");
			Log.Out("fulfilling Twitch entitlements for " + this.PlatformID);
			yield return request.SendWebRequest();
			if (request.result != UnityWebRequest.Result.Success)
			{
				Log.Warning("Failed to fulfill twitch entitlements: " + request.downloadHandler.text);
			}
			else
			{
				foreach (JToken jtoken in ((JArray)JObject.Parse(request.downloadHandler.text)["data"]))
				{
					string id = jtoken.Value<string>("id");
					string text2 = jtoken.Value<string>("benefit_id");
					string text3 = jtoken.Value<string>("fulfillment_status");
					Entitlement entitlement2 = TwitchEntitlementManager.entitlements.Find((Entitlement e) => e.id == id);
					if (entitlement2 != null)
					{
						entitlement2.fulfillment_status = text3;
						entitlement2.benefit_id = text2;
					}
					else
					{
						TwitchEntitlementManager.entitlements.Add(new Entitlement
						{
							id = id,
							benefit_id = text2,
							fulfillment_status = text3
						});
					}
				}
				if (onSuccess != null)
				{
					onSuccess();
				}
			}
			yield break;
		}

		// Token: 0x0600BFCB RID: 49099 RVA: 0x0046AAA2 File Offset: 0x00468CA2
		public void SerializeEntitlements()
		{
			JsonConvert.SerializeObject(new EntitlementListWrapper
			{
				entitlements = TwitchEntitlementManager.entitlements
			}, Formatting.Indented);
		}

		// Token: 0x0600BFCC RID: 49100 RVA: 0x0046AABB File Offset: 0x00468CBB
		public bool IsAvailableOnPlatform(EntitlementSetEnum _set)
		{
			return TwitchEntitlementManager.EntitlementSetToTwitchMap.ContainsKey(_set);
		}

		// Token: 0x0600BFCD RID: 49101 RVA: 0x0046AAC8 File Offset: 0x00468CC8
		public bool HasEntitlement(EntitlementSetEnum _set)
		{
			string id;
			return TwitchEntitlementManager.EntitlementSetToTwitchMap.TryGetValue(_set, out id) && ((this.hasLinkedAccount && TwitchEntitlementManager.linkedAccountEntitlements.Contains(_set)) || TwitchEntitlementManager.entitlements.Exists((Entitlement e) => e.benefit_id == id));
		}

		// Token: 0x0600BFCE RID: 49102 RVA: 0x00010C96 File Offset: 0x0000EE96
		public bool IsEntitlementPurchasable(EntitlementSetEnum _set)
		{
			return false;
		}

		// Token: 0x0600BFCF RID: 49103 RVA: 0x0046AB1D File Offset: 0x00468D1D
		public string GetEntitlementSetId(EntitlementSetEnum _entitlementSet)
		{
			return TwitchEntitlementManager.EntitlementSetToTwitchMap.GetValueOrDefault(_entitlementSet);
		}

		// Token: 0x0600BFD0 RID: 49104 RVA: 0x0046AB2C File Offset: 0x00468D2C
		public DateTime? GetAcquiredDate(EntitlementSetEnum _entitlementSet)
		{
			return null;
		}

		// Token: 0x0600BFD1 RID: 49105 RVA: 0x0046AB42 File Offset: 0x00468D42
		public bool IsFetchingEntitlements()
		{
			return this.isFetching;
		}

		// Token: 0x0600BFD2 RID: 49106 RVA: 0x00010C96 File Offset: 0x0000EE96
		public bool OpenStore(EntitlementSetEnum _set, Action<EntitlementSetEnum> _onDlcPurchased)
		{
			return false;
		}

		// Token: 0x04008F70 RID: 36720
		[PublicizedFrom(EAccessModifier.Private)]
		public const string FETCH_URL = "https://xjjvn6hovg33dqetux65clszte0vhysi.lambda-url.us-east-2.on.aws/?platform_id=";

		// Token: 0x04008F71 RID: 36721
		[PublicizedFrom(EAccessModifier.Private)]
		public const string FULFILLMENT_URL = "https://ev2dltb7u2pdtwuaphayq5icdy0nmtsx.lambda-url.us-east-2.on.aws/?platform_id=";

		// Token: 0x04008F72 RID: 36722
		[PublicizedFrom(EAccessModifier.Private)]
		public static EnumDictionary<EntitlementSetEnum, string> EntitlementSetToTwitchMap = new EnumDictionary<EntitlementSetEnum, string>();

		// Token: 0x04008F73 RID: 36723
		[PublicizedFrom(EAccessModifier.Private)]
		public static EnumDictionary<EPlatformIdentifier, string> platformIdentifierToPrefix = new EnumDictionary<EPlatformIdentifier, string>
		{
			{
				EPlatformIdentifier.PSN,
				"p"
			},
			{
				EPlatformIdentifier.XBL,
				"x"
			},
			{
				EPlatformIdentifier.Steam,
				"s"
			}
		};

		// Token: 0x04008F74 RID: 36724
		[PublicizedFrom(EAccessModifier.Private)]
		public static readonly List<Entitlement> entitlements = new List<Entitlement>();

		// Token: 0x04008F75 RID: 36725
		[PublicizedFrom(EAccessModifier.Private)]
		public static readonly HashSet<EntitlementSetEnum> linkedAccountEntitlements = new HashSet<EntitlementSetEnum>
		{
			EntitlementSetEnum.TwitchPimpHatPurpleCosmetic,
			EntitlementSetEnum.TwitchPimpHatBlueCosmetic,
			EntitlementSetEnum.TwitchMoPowerStoreGearOutfitCosmetic,
			EntitlementSetEnum.TwitchMoPowerStoreGearHatCosmetic,
			EntitlementSetEnum.TwitchWatcherCosmetic
		};

		// Token: 0x04008F76 RID: 36726
		[PublicizedFrom(EAccessModifier.Private)]
		public bool hasLinkedAccount;

		// Token: 0x04008F77 RID: 36727
		[PublicizedFrom(EAccessModifier.Private)]
		public IPlatform owner;

		// Token: 0x04008F78 RID: 36728
		[PublicizedFrom(EAccessModifier.Private)]
		public bool isFetching;

		// Token: 0x04008F79 RID: 36729
		[PublicizedFrom(EAccessModifier.Private)]
		public string prefix;
	}
}
