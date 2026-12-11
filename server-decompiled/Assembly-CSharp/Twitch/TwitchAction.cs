using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Twitch
{
	// Token: 0x02001861 RID: 6241
	public class TwitchAction
	{
		// Token: 0x0600C0CC RID: 49356 RVA: 0x0046F171 File Offset: 0x0046D371
		public bool HasModifiedPrice()
		{
			return this.DefaultCost != this.ModifiedCost;
		}

		// Token: 0x0600C0CD RID: 49357 RVA: 0x0046F184 File Offset: 0x0046D384
		public bool HasExtraConditions()
		{
			return ((!this.SingleDayUse && !this.RandomDaily) || this.AllowedDay != -1) && !this.OnCooldown && this.OnlyUsableByType == TwitchAction.OnlyUsableTypes.Everyone;
		}

		// Token: 0x0600C0CE RID: 49358 RVA: 0x0046F1B4 File Offset: 0x0046D3B4
		public static int GetAdjustedBitPriceCeil(int price)
		{
			int num = TwitchAction.bitPrices.Find((int p) => p >= price);
			if (num == 0)
			{
				return TwitchAction.bitPrices[TwitchAction.bitPrices.Count - 1];
			}
			return num;
		}

		// Token: 0x0600C0CF RID: 49359 RVA: 0x0046F200 File Offset: 0x0046D400
		public static int GetAdjustedBitPriceFloor(int price)
		{
			return TwitchAction.bitPrices.FindLast((int p) => p <= price);
		}

		// Token: 0x0600C0D0 RID: 49360 RVA: 0x0046F230 File Offset: 0x0046D430
		public static int GetAdjustedBitPriceFloorNoZero(int price)
		{
			return Mathf.Max(TwitchAction.GetAdjustedBitPriceFloor(price), TwitchAction.bitPrices[0]);
		}

		// Token: 0x0600C0D1 RID: 49361 RVA: 0x0046F248 File Offset: 0x0046D448
		public int GetModifiedDiscountCost()
		{
			return TwitchAction.GetAdjustedBitPriceFloorNoZero((int)((float)this.ModifiedCost * TwitchManager.Current.BitPriceMultiplier));
		}

		// Token: 0x0600C0D2 RID: 49362 RVA: 0x0046F264 File Offset: 0x0046D464
		public void DecreaseCost()
		{
			if (this.PointType == TwitchAction.PointTypes.Bits)
			{
				this.ModifiedCost = TwitchAction.bitPrices[(int)MathUtils.Clamp((float)(TwitchAction.bitPrices.IndexOf(this.ModifiedCost) - 1), 0f, (float)(TwitchAction.bitPrices.Count - 1))];
				return;
			}
			if (this.ModifiedCost > 25)
			{
				this.ModifiedCost -= 25;
			}
		}

		// Token: 0x0600C0D3 RID: 49363 RVA: 0x0046F2D0 File Offset: 0x0046D4D0
		public void IncreaseCost()
		{
			if (this.PointType == TwitchAction.PointTypes.Bits)
			{
				this.ModifiedCost = TwitchAction.bitPrices[(int)MathUtils.Clamp((float)(TwitchAction.bitPrices.IndexOf(this.ModifiedCost) + 1), 0f, (float)(TwitchAction.bitPrices.Count - 1))];
				return;
			}
			if (this.ModifiedCost < 2000)
			{
				this.ModifiedCost += 25;
			}
		}

		// Token: 0x0600C0D4 RID: 49364 RVA: 0x0046F33E File Offset: 0x0046D53E
		public void ResetToDefaultCost()
		{
			if (this.PointType == TwitchAction.PointTypes.Bits)
			{
				this.ModifiedCost = TwitchAction.GetAdjustedBitPriceFloorNoZero(this.DefaultCost);
				return;
			}
			this.ModifiedCost = this.DefaultCost;
		}

		// Token: 0x17001814 RID: 6164
		// (get) Token: 0x0600C0D5 RID: 49365 RVA: 0x0046F367 File Offset: 0x0046D567
		public bool CanUse
		{
			get
			{
				return this.Enabled && this.CheckAllowed();
			}
		}

		// Token: 0x17001815 RID: 6165
		// (get) Token: 0x0600C0D6 RID: 49366 RVA: 0x0046F379 File Offset: 0x0046D579
		public bool RandomDaily
		{
			get
			{
				return this.RandomGroup != "";
			}
		}

		// Token: 0x17001816 RID: 6166
		// (get) Token: 0x0600C0D7 RID: 49367 RVA: 0x0046F38B File Offset: 0x0046D58B
		public bool SpecialOnly
		{
			get
			{
				return this.PointType == TwitchAction.PointTypes.SP;
			}
		}

		// Token: 0x0600C0D8 RID: 49368 RVA: 0x0046F398 File Offset: 0x0046D598
		public bool CheckUsable(TwitchIRCClient.TwitchChatMessage message)
		{
			switch (this.OnlyUsableByType)
			{
			case TwitchAction.OnlyUsableTypes.Broadcaster:
				return message.isBroadcaster;
			case TwitchAction.OnlyUsableTypes.Mods:
				return message.isMod;
			case TwitchAction.OnlyUsableTypes.VIPs:
				return message.isVIP;
			case TwitchAction.OnlyUsableTypes.Subs:
				return message.isSub;
			case TwitchAction.OnlyUsableTypes.Name:
				return this.OnlyUsableBy.ContainsCaseInsensitive(message.UserName);
			default:
				return true;
			}
		}

		// Token: 0x0600C0D9 RID: 49369 RVA: 0x0046F3FC File Offset: 0x0046D5FC
		public void Init()
		{
			if (this.CategoryNames.Count > 0)
			{
				this.MainCategory = TwitchActionManager.Current.GetCategory(this.CategoryNames[this.CategoryNames.Count - 1]);
				if (this.DisplayCategory == null)
				{
					this.DisplayCategory = this.MainCategory;
				}
			}
			this.OnInit();
		}

		// Token: 0x0600C0DA RID: 49370 RVA: 0x000027FC File Offset: 0x000009FC
		[PublicizedFrom(EAccessModifier.Protected)]
		public virtual void OnInit()
		{
		}

		// Token: 0x0600C0DB RID: 49371 RVA: 0x0046F459 File Offset: 0x0046D659
		public virtual TwitchActionEntry SetupActionEntry()
		{
			return new TwitchActionEntry();
		}

		// Token: 0x0600C0DC RID: 49372 RVA: 0x0046F460 File Offset: 0x0046D660
		public bool IsInPreset(TwitchActionPreset preset)
		{
			return ((!preset.IsEmpty && this.PresetNames != null && this.PresetNames.Contains(preset.Name)) || preset.AddedActions.Contains(this.Name)) && !preset.RemovedActions.Contains(this.Name);
		}

		// Token: 0x0600C0DD RID: 49373 RVA: 0x0046F4B9 File Offset: 0x0046D6B9
		public bool IsInPresetForList(TwitchActionPreset preset)
		{
			return (!preset.IsEmpty && this.PresetNames != null && this.PresetNames.Contains(preset.Name)) || preset.AddedActions.Contains(this.Name);
		}

		// Token: 0x0600C0DE RID: 49374 RVA: 0x0046F4F1 File Offset: 0x0046D6F1
		public bool IsInPresetDefault(TwitchActionPreset preset)
		{
			return !preset.IsEmpty && this.PresetNames != null && this.PresetNames.Contains(preset.Name);
		}

		// Token: 0x0600C0DF RID: 49375 RVA: 0x0046F518 File Offset: 0x0046D718
		public bool CanPerformAction(EntityPlayer target, TwitchActionEntry entry)
		{
			if (entry.Target == null)
			{
				entry.Target = target;
			}
			return this.OnPerformAction(target, entry);
		}

		// Token: 0x0600C0E0 RID: 49376 RVA: 0x0046F53C File Offset: 0x0046D73C
		public void SetQueued()
		{
			this.lastUse = Time.time;
			if (this.CooldownAdditions != null)
			{
				float actionCooldownModifier = TwitchManager.Current.ActionCooldownModifier;
				for (int i = 0; i < this.CooldownAdditions.Count; i++)
				{
					TwitchActionCooldownAddition twitchActionCooldownAddition = this.CooldownAdditions[i];
					if (twitchActionCooldownAddition.IsAction && TwitchActionManager.TwitchActions.ContainsKey(twitchActionCooldownAddition.ActionName))
					{
						TwitchAction twitchAction = TwitchActionManager.TwitchActions[twitchActionCooldownAddition.ActionName];
						twitchAction.tempCooldown = twitchActionCooldownAddition.CooldownTime * actionCooldownModifier;
						twitchAction.tempCooldownSet = Time.time;
					}
					else if (!twitchActionCooldownAddition.IsAction && TwitchActionManager.TwitchVotes.ContainsKey(twitchActionCooldownAddition.ActionName))
					{
						TwitchVote twitchVote = TwitchActionManager.TwitchVotes[twitchActionCooldownAddition.ActionName];
						twitchVote.tempCooldown = twitchActionCooldownAddition.CooldownTime * actionCooldownModifier;
						twitchVote.tempCooldownSet = Time.time;
					}
				}
			}
			if (this.VoteCooldownAddition != 0f)
			{
				TwitchVotingManager votingManager = TwitchManager.Current.VotingManager;
				votingManager.VoteStartDelayTimeRemaining = Math.Max(this.VoteCooldownAddition, votingManager.VoteStartDelayTimeRemaining);
			}
			if (this.SingleDayUse)
			{
				this.AllowedDay = -1;
			}
		}

		// Token: 0x0600C0E1 RID: 49377 RVA: 0x0046F658 File Offset: 0x0046D858
		public virtual bool ParseProperties(DynamicProperties properties)
		{
			this.Properties = properties;
			properties.ParseString(TwitchAction.PropTitle, ref this.Title);
			if (properties.Values.ContainsKey(TwitchAction.PropTitleKey))
			{
				this.Title = Localization.Get(properties.Values[TwitchAction.PropTitleKey], false, null);
			}
			if (properties.Values.ContainsKey(TwitchAction.PropCommand))
			{
				this.BaseCommand = (this.Command = properties.Values[TwitchAction.PropCommand].ToLower());
				if (!Regex.IsMatch(this.Command, "^#[a-zA-Z0-9]+(_[a-zA-Z0-9]+)*$"))
				{
					return false;
				}
			}
			if (properties.Values.ContainsKey(TwitchAction.PropCommandKey))
			{
				this.Command = Localization.Get(properties.Values[TwitchAction.PropCommandKey], false, null).ToLower();
				if (Localization.LocalizationChecks)
				{
					if (this.Command.StartsWith("l_"))
					{
						this.Command = this.Command.Substring(3).Insert(0, "#l_");
					}
					else if (this.Command.StartsWith("ul_"))
					{
						this.Command = this.Command.Substring(3).Insert(0, "#ul_");
					}
					else if (this.Command.StartsWith("le_"))
					{
						this.Command = this.Command.Substring(3).Insert(0, "#le_");
					}
				}
				if (!Regex.IsMatch(this.Command, "^#[\\p{L}\\p{N}]+([-_][\\p{L}\\p{N}]+)*$"))
				{
					return false;
				}
			}
			if (properties.Values.ContainsKey(TwitchAction.PropCategory))
			{
				this.CategoryNames.AddRange(properties.Values[TwitchAction.PropCategory].Split(',', StringSplitOptions.None));
			}
			if (properties.Values.ContainsKey(TwitchAction.PropDisplayCategory))
			{
				this.DisplayCategory = TwitchActionManager.Current.GetCategory(properties.Values[TwitchAction.PropDisplayCategory]);
			}
			properties.ParseString(TwitchAction.PropEventName, ref this.EventName);
			properties.ParseString(TwitchAction.PropDescription, ref this.Description);
			if (properties.Values.ContainsKey(TwitchAction.PropDescriptionKey))
			{
				this.Description = Localization.Get(properties.Values[TwitchAction.PropDescriptionKey], false, null);
			}
			properties.ParseInt(TwitchAction.PropDefaultCost, ref this.DefaultCost);
			properties.ParseInt(TwitchAction.PropStartGameStage, ref this.StartGameStage);
			properties.ParseBool(TwitchAction.PropIsPositive, ref this.IsPositive);
			bool flag = false;
			properties.ParseBool(TwitchAction.PropSpecialOnly, ref flag);
			if (flag)
			{
				this.PointType = TwitchAction.PointTypes.SP;
			}
			properties.ParseBool(TwitchAction.PropAddCooldown, ref this.AddsToCooldown);
			properties.ParseInt(TwitchAction.PropCooldownAddAmount, ref this.CooldownAddAmount);
			properties.ParseBool(TwitchAction.PropCooldownBlocked, ref this.CooldownBlocked);
			properties.ParseBool(TwitchAction.PropWaitingBlocked, ref this.WaitingBlocked);
			if (properties.Values.ContainsKey(TwitchAction.PropCooldown))
			{
				this.OriginalCooldown = (this.Cooldown = StringParsers.ParseFloat(properties.Values[TwitchAction.PropCooldown], 0, -1, NumberStyles.Any));
				this.lastUse = Time.time - this.Cooldown;
				this.ModifiedCooldown = this.Cooldown;
			}
			properties.ParseBool(TwitchAction.PropEnabled, ref this.Enabled);
			this.OriginalEnabled = this.Enabled;
			properties.ParseBool(TwitchAction.PropSingleDayUse, ref this.SingleDayUse);
			properties.ParseString(TwitchAction.PropRandomGroup, ref this.RandomGroup);
			properties.ParseBool(TwitchAction.PropShowInActionList, ref this.ShowInActionList);
			if (properties.Values.ContainsKey(TwitchAction.PropSpecialRequirement))
			{
				string[] array = this.Properties.Values[TwitchAction.PropSpecialRequirement].Split(',', StringSplitOptions.None);
				this.SpecialRequirementList = new List<TwitchAction.SpecialRequirements>();
				foreach (string text in array)
				{
					TwitchAction.SpecialRequirements specialRequirements = TwitchAction.SpecialRequirements.None;
					if (Enum.TryParse<TwitchAction.SpecialRequirements>(text, true, out specialRequirements))
					{
						this.SpecialRequirementList.Add(specialRequirements);
					}
					else
					{
						Log.Error("TwitchAction " + this.Title + " has unknown SpecialRequirement " + text);
					}
				}
			}
			properties.ParseString(TwitchAction.PropReplaces, ref this.Replaces);
			properties.ParseBool(TwitchAction.PropTwitchNotify, ref this.TwitchNotify);
			properties.ParseBool(TwitchAction.PropDelayNotify, ref this.DelayNotify);
			properties.ParseBool(TwitchAction.PropPlayBitSound, ref this.PlayBitSound);
			properties.ParseBool(TwitchAction.PropHideOnDisable, ref this.HideOnDisable);
			properties.ParseBool(TwitchAction.PropIgnoreCooldown, ref this.IgnoreCooldown);
			properties.ParseBool(TwitchAction.PropIgnoreDiscount, ref this.IgnoreDiscount);
			properties.ParseBool(TwitchAction.PropStreamerOnly, ref this.StreamerOnly);
			properties.ParseEnum<TwitchAction.OnlyUsableTypes>(TwitchAction.PropOnlyUsableByType, ref this.OnlyUsableByType);
			string text2 = "";
			properties.ParseString(TwitchAction.PropOnlyUsableBy, ref text2);
			if (text2 != "")
			{
				this.OnlyUsableBy = text2.Split(',', StringSplitOptions.None);
			}
			properties.ParseEnum<TwitchAction.PointTypes>(TwitchAction.PropPointTypes, ref this.PointType);
			this.ResetToDefaultCost();
			this.UpdateCost(1f);
			if (this.CooldownAddAmount == -1)
			{
				this.CooldownAddAmount = this.DefaultCost;
			}
			properties.ParseFloat(TwitchAction.PropVoteCooldownAddition, ref this.VoteCooldownAddition);
			if (properties.Values.ContainsKey(TwitchAction.PropPresets))
			{
				this.PresetNames = new List<string>();
				this.PresetNames.AddRange(properties.Values[TwitchAction.PropPresets].Split(',', StringSplitOptions.None));
			}
			properties.ParseBool(TwitchAction.PropOnlyShowInPreset, ref this.OnlyShowInPreset);
			if (properties.Contains(TwitchAction.PropMinRespawnCount) || properties.Contains(TwitchAction.PropMaxRespawnCount))
			{
				properties.ParseInt(TwitchAction.PropMinRespawnCount, ref this.MinRespawnCount);
				properties.ParseInt(TwitchAction.PropMaxRespawnCount, ref this.MaxRespawnCount);
				this.RespawnCountType = TwitchAction.RespawnCountTypes.Both;
			}
			else
			{
				this.RespawnCountType = TwitchAction.RespawnCountTypes.None;
			}
			properties.ParseEnum<TwitchAction.RespawnCountTypes>(TwitchAction.PropRespawnCountType, ref this.RespawnCountType);
			properties.ParseInt(TwitchAction.PropRespawnThreshold, ref this.RespawnThreshold);
			return true;
		}

		// Token: 0x0600C0E2 RID: 49378 RVA: 0x0046FC30 File Offset: 0x0046DE30
		public bool UpdateCost(float bitPriceModifier = 1f)
		{
			int currentCost = this.CurrentCost;
			if (this.PointType == TwitchAction.PointTypes.Bits)
			{
				if (!this.IgnoreDiscount && bitPriceModifier != 1f)
				{
					this.CurrentCost = TwitchAction.GetAdjustedBitPriceFloorNoZero((int)((float)this.ModifiedCost * bitPriceModifier));
				}
				else
				{
					this.CurrentCost = TwitchAction.GetAdjustedBitPriceFloorNoZero(this.ModifiedCost);
				}
			}
			else
			{
				this.CurrentCost = this.ModifiedCost;
			}
			return currentCost != this.CurrentCost;
		}

		// Token: 0x0600C0E3 RID: 49379 RVA: 0x0046FC9D File Offset: 0x0046DE9D
		public void AddRequirement(BaseTwitchRequirement requirement)
		{
			if (this.TwitchRequirements == null)
			{
				this.TwitchRequirements = new List<BaseTwitchRequirement>();
			}
			requirement.OwnerAction = this;
			requirement.OwnerType = BaseTwitchRequirement.OwnerTypes.Action;
			this.TwitchRequirements.Add(requirement);
		}

		// Token: 0x0600C0E4 RID: 49380 RVA: 0x0046FCCC File Offset: 0x0046DECC
		public bool CheckAllowed()
		{
			if (this.TwitchRequirements != null)
			{
				EntityPlayerLocal localPlayer = TwitchManager.Current.LocalPlayer;
				for (int i = 0; i < this.TwitchRequirements.Count; i++)
				{
					BaseTwitchRequirement baseTwitchRequirement = this.TwitchRequirements[i];
					if (baseTwitchRequirement.HideAction && !baseTwitchRequirement.CanPerform(localPlayer))
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x0600C0E5 RID: 49381 RVA: 0x0046FD24 File Offset: 0x0046DF24
		public virtual bool IsReady(TwitchManager twitchManager)
		{
			if (this.TwitchRequirements != null)
			{
				EntityPlayerLocal localPlayer = twitchManager.LocalPlayer;
				for (int i = 0; i < this.TwitchRequirements.Count; i++)
				{
					BaseTwitchRequirement baseTwitchRequirement = this.TwitchRequirements[i];
					if (!baseTwitchRequirement.HideAction && !baseTwitchRequirement.CanPerform(localPlayer))
					{
						return false;
					}
				}
			}
			if (this.SpecialRequirementList != null)
			{
				for (int j = 0; j < this.SpecialRequirementList.Count; j++)
				{
					switch (this.SpecialRequirementList[j])
					{
					case TwitchAction.SpecialRequirements.HasSpawnedEntities:
						if (twitchManager.actionSpawnLiveList.Count == 0)
						{
							return false;
						}
						break;
					case TwitchAction.SpecialRequirements.NoSpawnedEntities:
						if (twitchManager.actionSpawnLiveList.Count > 0)
						{
							return false;
						}
						break;
					case TwitchAction.SpecialRequirements.Bloodmoon:
						if (!twitchManager.isBMActive)
						{
							return false;
						}
						break;
					case TwitchAction.SpecialRequirements.NotBloodmoon:
						if (twitchManager.isBMActive)
						{
							return false;
						}
						break;
					case TwitchAction.SpecialRequirements.NotBloodmoonDay:
						if (SkyManager.IsBloodMoonVisible())
						{
							return false;
						}
						if (GameUtils.WorldTimeToDays(GameManager.Instance.World.worldTime) == GameStats.GetInt(EnumGameStats.BloodMoonDay))
						{
							return false;
						}
						break;
					case TwitchAction.SpecialRequirements.EarlyDay:
					{
						int num = GameUtils.WorldTimeToHours(GameManager.Instance.World.worldTime);
						if ((float)num > SkyManager.GetDuskTime() - 5f || (float)num < SkyManager.GetDawnTime())
						{
							return false;
						}
						break;
					}
					case TwitchAction.SpecialRequirements.Daytime:
					{
						int num2 = GameUtils.WorldTimeToHours(GameManager.Instance.World.worldTime);
						if ((float)num2 > SkyManager.GetDuskTime() || (float)num2 < SkyManager.GetDawnTime())
						{
							return false;
						}
						break;
					}
					case TwitchAction.SpecialRequirements.Night:
						GameUtils.WorldTimeToHours(GameManager.Instance.World.worldTime);
						if (!SkyManager.IsDark())
						{
							return false;
						}
						break;
					case TwitchAction.SpecialRequirements.NotAllDaySetting:
						if (SkyManager.isAllTimeDay || SkyManager.isAllTimeDay)
						{
							return false;
						}
						break;
					case TwitchAction.SpecialRequirements.IsCooldown:
						if (!TwitchManager.HasInstance || !twitchManager.IsReady)
						{
							return false;
						}
						if (twitchManager.CurrentCooldownPreset.CooldownType != CooldownPreset.CooldownTypes.Fill)
						{
							return false;
						}
						if (twitchManager.CooldownType != TwitchManager.CooldownTypes.MaxReached)
						{
							return false;
						}
						break;
					case TwitchAction.SpecialRequirements.InLandClaim:
						if (!twitchManager.LocalPlayerInLandClaim)
						{
							return false;
						}
						break;
					case TwitchAction.SpecialRequirements.NotInLandClaim:
						if (twitchManager.LocalPlayerInLandClaim)
						{
							return false;
						}
						break;
					case TwitchAction.SpecialRequirements.Safe:
						if (!twitchManager.LocalPlayer.TwitchSafe)
						{
							return false;
						}
						break;
					case TwitchAction.SpecialRequirements.NotSafe:
						if (twitchManager.LocalPlayer.TwitchSafe)
						{
							return false;
						}
						break;
					case TwitchAction.SpecialRequirements.NoFullProgression:
						if (!twitchManager.IsReady)
						{
							return false;
						}
						if (!twitchManager.UseProgression || twitchManager.OverrideProgession)
						{
							return false;
						}
						break;
					case TwitchAction.SpecialRequirements.NotOnVehicle:
						if (!twitchManager.IsReady)
						{
							return false;
						}
						if (twitchManager.LocalPlayer.AttachedToEntity != null)
						{
							return false;
						}
						break;
					case TwitchAction.SpecialRequirements.NotInTrader:
						if (twitchManager.LocalPlayer.IsInTrader)
						{
							return false;
						}
						break;
					case TwitchAction.SpecialRequirements.Encumbrance:
						if ((int)EffectManager.GetValue(PassiveEffects.CarryCapacity, null, 0f, twitchManager.LocalPlayer, null, default(FastTags<TagGroup.Global>), true, true, true, true, true, 1, true, false) <= 30)
						{
							return false;
						}
						break;
					case TwitchAction.SpecialRequirements.WeatherGracePeriod:
						if (GameManager.Instance.World.GetWorldTime() <= 30000UL)
						{
							return false;
						}
						break;
					case TwitchAction.SpecialRequirements.NotOnQuest:
						if (QuestEventManager.Current.QuestBounds.width != 0f)
						{
							return false;
						}
						break;
					case TwitchAction.SpecialRequirements.OnQuest:
						if (QuestEventManager.Current.QuestBounds.width == 0f)
						{
							return false;
						}
						break;
					}
				}
			}
			bool flag = (!this.SingleDayUse && !this.RandomDaily) || this.AllowedDay == GameUtils.WorldTimeToDays(GameManager.Instance.World.worldTime);
			if (this.tempCooldown > 0f && twitchManager.CurrentUnityTime - this.tempCooldownSet < this.tempCooldown)
			{
				return false;
			}
			this.tempCooldown = 0f;
			this.tempCooldownSet = 0f;
			return twitchManager.CurrentUnityTime - this.lastUse >= this.ModifiedCooldown && flag;
		}

		// Token: 0x0600C0E6 RID: 49382 RVA: 0x004700CB File Offset: 0x0046E2CB
		public void UpdateModifiedCooldown(float modifier)
		{
			this.ModifiedCooldown = modifier * this.Cooldown;
		}

		// Token: 0x0600C0E7 RID: 49383 RVA: 0x00010C96 File Offset: 0x0000EE96
		[PublicizedFrom(EAccessModifier.Protected)]
		public virtual bool OnPerformAction(EntityPlayer Target, TwitchActionEntry entry)
		{
			return false;
		}

		// Token: 0x0600C0E8 RID: 49384 RVA: 0x004700DB File Offset: 0x0046E2DB
		public void AddCooldownAddition(TwitchActionCooldownAddition newCooldown)
		{
			if (this.CooldownAdditions == null)
			{
				this.CooldownAdditions = new List<TwitchActionCooldownAddition>();
			}
			this.CooldownAdditions.Add(newCooldown);
		}

		// Token: 0x0600C0E9 RID: 49385 RVA: 0x004700FC File Offset: 0x0046E2FC
		public void ResetCooldown(float currentUnityTime)
		{
			this.lastUse = currentUnityTime - this.ModifiedCooldown;
			this.tempCooldown = 0f;
			this.tempCooldownSet = 0f;
		}

		// Token: 0x0600C0EA RID: 49386 RVA: 0x00470122 File Offset: 0x0046E322
		public void SetCooldown(float currentUnityTime, float newCooldownTime)
		{
			this.lastUse = currentUnityTime - this.ModifiedCooldown;
			this.tempCooldown = newCooldownTime;
			this.tempCooldownSet = currentUnityTime;
		}

		// Token: 0x04009081 RID: 36993
		public string Name = "";

		// Token: 0x04009082 RID: 36994
		public string Title = "";

		// Token: 0x04009083 RID: 36995
		public string BaseCommand = "";

		// Token: 0x04009084 RID: 36996
		public string Command = "";

		// Token: 0x04009085 RID: 36997
		public string EventName = "";

		// Token: 0x04009086 RID: 36998
		public List<string> CategoryNames = new List<string>();

		// Token: 0x04009087 RID: 36999
		public int DefaultCost = 5;

		// Token: 0x04009088 RID: 37000
		public int ModifiedCost = 5;

		// Token: 0x04009089 RID: 37001
		public int CurrentCost = 5;

		// Token: 0x0400908A RID: 37002
		public int StartGameStage;

		// Token: 0x0400908B RID: 37003
		public string Description;

		// Token: 0x0400908C RID: 37004
		public float OriginalCooldown;

		// Token: 0x0400908D RID: 37005
		public float Cooldown;

		// Token: 0x0400908E RID: 37006
		public bool IsPositive;

		// Token: 0x0400908F RID: 37007
		public bool AddsToCooldown;

		// Token: 0x04009090 RID: 37008
		public int CooldownAddAmount = -1;

		// Token: 0x04009091 RID: 37009
		public bool CooldownBlocked;

		// Token: 0x04009092 RID: 37010
		public bool WaitingBlocked;

		// Token: 0x04009093 RID: 37011
		public bool OnCooldown;

		// Token: 0x04009094 RID: 37012
		public bool Enabled = true;

		// Token: 0x04009095 RID: 37013
		public bool SingleDayUse;

		// Token: 0x04009096 RID: 37014
		public bool DelayNotify;

		// Token: 0x04009097 RID: 37015
		public bool TwitchNotify = true;

		// Token: 0x04009098 RID: 37016
		public bool PlayBitSound = true;

		// Token: 0x04009099 RID: 37017
		public string RandomGroup = "";

		// Token: 0x0400909A RID: 37018
		public string Replaces = "";

		// Token: 0x0400909B RID: 37019
		[PublicizedFrom(EAccessModifier.Private)]
		public float lastUse;

		// Token: 0x0400909C RID: 37020
		public int AllowedDay = -1;

		// Token: 0x0400909D RID: 37021
		public int groupIndex;

		// Token: 0x0400909E RID: 37022
		public float tempCooldownSet;

		// Token: 0x0400909F RID: 37023
		public float tempCooldown;

		// Token: 0x040090A0 RID: 37024
		public bool IgnoreCooldown;

		// Token: 0x040090A1 RID: 37025
		public bool IgnoreDiscount;

		// Token: 0x040090A2 RID: 37026
		public float ModifiedCooldown;

		// Token: 0x040090A3 RID: 37027
		public List<TwitchActionCooldownAddition> CooldownAdditions;

		// Token: 0x040090A4 RID: 37028
		public bool ShowInActionList = true;

		// Token: 0x040090A5 RID: 37029
		public List<TwitchAction.SpecialRequirements> SpecialRequirementList;

		// Token: 0x040090A6 RID: 37030
		public List<BaseTwitchRequirement> TwitchRequirements;

		// Token: 0x040090A7 RID: 37031
		public bool HideOnDisable;

		// Token: 0x040090A8 RID: 37032
		public TwitchAction.OnlyUsableTypes OnlyUsableByType;

		// Token: 0x040090A9 RID: 37033
		public string[] OnlyUsableBy;

		// Token: 0x040090AA RID: 37034
		public bool OriginalEnabled = true;

		// Token: 0x040090AB RID: 37035
		public TwitchAction.PointTypes PointType;

		// Token: 0x040090AC RID: 37036
		public TwitchActionManager.ActionCategory MainCategory;

		// Token: 0x040090AD RID: 37037
		public TwitchActionManager.ActionCategory DisplayCategory;

		// Token: 0x040090AE RID: 37038
		public List<string> PresetNames;

		// Token: 0x040090AF RID: 37039
		public bool OnlyShowInPreset;

		// Token: 0x040090B0 RID: 37040
		public float VoteCooldownAddition;

		// Token: 0x040090B1 RID: 37041
		public bool StreamerOnly;

		// Token: 0x040090B2 RID: 37042
		public TwitchAction.RespawnCountTypes RespawnCountType;

		// Token: 0x040090B3 RID: 37043
		public int MinRespawnCount = -1;

		// Token: 0x040090B4 RID: 37044
		public int MaxRespawnCount = -1;

		// Token: 0x040090B5 RID: 37045
		public int RespawnThreshold;

		// Token: 0x040090B6 RID: 37046
		public DynamicProperties Properties;

		// Token: 0x040090B7 RID: 37047
		public static string PropCommand = "command";

		// Token: 0x040090B8 RID: 37048
		public static string PropCommandKey = "command_key";

		// Token: 0x040090B9 RID: 37049
		public static string PropTitle = "title";

		// Token: 0x040090BA RID: 37050
		public static string PropTitleKey = "title_key";

		// Token: 0x040090BB RID: 37051
		public static string PropCategory = "category";

		// Token: 0x040090BC RID: 37052
		public static string PropDisplayCategory = "display_category";

		// Token: 0x040090BD RID: 37053
		public static string PropEventName = "event_name";

		// Token: 0x040090BE RID: 37054
		public static string PropDefaultCost = "default_cost";

		// Token: 0x040090BF RID: 37055
		public static string PropDescription = "description";

		// Token: 0x040090C0 RID: 37056
		public static string PropDescriptionKey = "description_key";

		// Token: 0x040090C1 RID: 37057
		public static string PropStartGameStage = "start_gamestage";

		// Token: 0x040090C2 RID: 37058
		public static string PropCooldown = "cooldown";

		// Token: 0x040090C3 RID: 37059
		public static string PropIsPositive = "is_positive";

		// Token: 0x040090C4 RID: 37060
		public static string PropSpecialOnly = "special_only";

		// Token: 0x040090C5 RID: 37061
		public static string PropAddCooldown = "add_cooldown";

		// Token: 0x040090C6 RID: 37062
		public static string PropCooldownAddAmount = "cooldown_add_amount";

		// Token: 0x040090C7 RID: 37063
		public static string PropCooldownBlocked = "cooldown_blocked";

		// Token: 0x040090C8 RID: 37064
		public static string PropWaitingBlocked = "waiting_blocked";

		// Token: 0x040090C9 RID: 37065
		public static string PropEnabled = "enabled";

		// Token: 0x040090CA RID: 37066
		public static string PropSingleDayUse = "single_day";

		// Token: 0x040090CB RID: 37067
		public static string PropRandomGroup = "random_group";

		// Token: 0x040090CC RID: 37068
		public static string PropReplaces = "replaces";

		// Token: 0x040090CD RID: 37069
		public static string PropShowInActionList = "show_in_action_list";

		// Token: 0x040090CE RID: 37070
		public static string PropPlayBitSound = "play_bit_sound";

		// Token: 0x040090CF RID: 37071
		public static string PropSpecialRequirement = "special_requirement";

		// Token: 0x040090D0 RID: 37072
		public static string PropTwitchNotify = "twitch_notify";

		// Token: 0x040090D1 RID: 37073
		public static string PropDelayNotify = "delay_notify";

		// Token: 0x040090D2 RID: 37074
		public static string PropHideOnDisable = "hide_on_disable";

		// Token: 0x040090D3 RID: 37075
		public static string PropOnlyUsableByType = "only_usable_type";

		// Token: 0x040090D4 RID: 37076
		public static string PropOnlyUsableBy = "only_usable_by";

		// Token: 0x040090D5 RID: 37077
		public static string PropIgnoreCooldown = "ignore_cooldown";

		// Token: 0x040090D6 RID: 37078
		public static string PropIgnoreDiscount = "ignore_discount";

		// Token: 0x040090D7 RID: 37079
		public static string PropPointTypes = "point_type";

		// Token: 0x040090D8 RID: 37080
		public static string PropPresets = "presets";

		// Token: 0x040090D9 RID: 37081
		public static string PropOnlyShowInPreset = "only_show_in_preset";

		// Token: 0x040090DA RID: 37082
		public static string PropVoteCooldownAddition = "vote_cooldown_add";

		// Token: 0x040090DB RID: 37083
		public static string PropStreamerOnly = "streamer_only";

		// Token: 0x040090DC RID: 37084
		public static string PropMinRespawnCount = "min_respawn_count";

		// Token: 0x040090DD RID: 37085
		public static string PropMaxRespawnCount = "max_respawn_count";

		// Token: 0x040090DE RID: 37086
		public static string PropRespawnCountType = "respawn_count_type";

		// Token: 0x040090DF RID: 37087
		public static string PropRespawnThreshold = "respawn_threshold";

		// Token: 0x040090E0 RID: 37088
		public static HashSet<string> ExtendsExcludes = new HashSet<string>
		{
			TwitchAction.PropShowInActionList,
			TwitchAction.PropCommandKey,
			TwitchAction.PropCommand,
			TwitchAction.PropTitleKey,
			TwitchAction.PropDescriptionKey
		};

		// Token: 0x040090E1 RID: 37089
		[PublicizedFrom(EAccessModifier.Private)]
		public static List<int> bitPrices = new List<int>
		{
			10, 15, 20, 25, 30, 35, 40, 45, 50, 55,
			60, 65, 70, 75, 80, 85, 90, 95, 100, 105,
			110, 115, 120, 125, 130, 135, 140, 145, 150, 155,
			160, 165, 170, 175, 180, 185, 190, 195, 200, 250,
			300, 350, 400, 450, 500, 550, 600, 650, 700, 750,
			800, 850, 900, 950, 1000, 1100, 1200, 1250, 1300, 1400,
			1500, 1600, 1700, 1750, 1800, 1900, 2000, 2250, 2500, 2750,
			3000, 3500, 4000, 4500, 5000, 5500, 6000, 6500, 7000, 7500,
			8000, 8500, 9000, 9500, 10000
		};

		// Token: 0x02001862 RID: 6242
		public enum SpecialRequirements
		{
			// Token: 0x040090E3 RID: 37091
			None,
			// Token: 0x040090E4 RID: 37092
			HasSpawnedEntities,
			// Token: 0x040090E5 RID: 37093
			NoSpawnedEntities,
			// Token: 0x040090E6 RID: 37094
			Bloodmoon,
			// Token: 0x040090E7 RID: 37095
			NotBloodmoon,
			// Token: 0x040090E8 RID: 37096
			NotBloodmoonDay,
			// Token: 0x040090E9 RID: 37097
			EarlyDay,
			// Token: 0x040090EA RID: 37098
			Daytime,
			// Token: 0x040090EB RID: 37099
			Night,
			// Token: 0x040090EC RID: 37100
			NotAllDaySetting,
			// Token: 0x040090ED RID: 37101
			IsCooldown,
			// Token: 0x040090EE RID: 37102
			InLandClaim,
			// Token: 0x040090EF RID: 37103
			NotInLandClaim,
			// Token: 0x040090F0 RID: 37104
			Safe,
			// Token: 0x040090F1 RID: 37105
			NotSafe,
			// Token: 0x040090F2 RID: 37106
			NoFullProgression,
			// Token: 0x040090F3 RID: 37107
			NotOnVehicle,
			// Token: 0x040090F4 RID: 37108
			NotInTrader,
			// Token: 0x040090F5 RID: 37109
			Encumbrance,
			// Token: 0x040090F6 RID: 37110
			WeatherGracePeriod,
			// Token: 0x040090F7 RID: 37111
			NotOnQuest,
			// Token: 0x040090F8 RID: 37112
			OnQuest
		}

		// Token: 0x02001863 RID: 6243
		public enum OnlyUsableTypes
		{
			// Token: 0x040090FA RID: 37114
			Everyone,
			// Token: 0x040090FB RID: 37115
			Broadcaster,
			// Token: 0x040090FC RID: 37116
			Mods,
			// Token: 0x040090FD RID: 37117
			VIPs,
			// Token: 0x040090FE RID: 37118
			Subs,
			// Token: 0x040090FF RID: 37119
			Name
		}

		// Token: 0x02001864 RID: 6244
		public enum PointTypes
		{
			// Token: 0x04009101 RID: 37121
			PP,
			// Token: 0x04009102 RID: 37122
			SP,
			// Token: 0x04009103 RID: 37123
			Bits
		}

		// Token: 0x02001865 RID: 6245
		public enum RespawnCountTypes
		{
			// Token: 0x04009105 RID: 37125
			None,
			// Token: 0x04009106 RID: 37126
			Both,
			// Token: 0x04009107 RID: 37127
			BlocksOnly,
			// Token: 0x04009108 RID: 37128
			SpawnsOnly
		}
	}
}
