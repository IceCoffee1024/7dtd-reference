using System;
using System.Collections.Generic;
using System.Globalization;

namespace Twitch
{
	// Token: 0x02001895 RID: 6293
	public class CooldownPreset
	{
		// Token: 0x0600C1E1 RID: 49633 RVA: 0x00473AA8 File Offset: 0x00471CA8
		public void AddCooldownMaxEntry(int start, int end, int cooldownMax, int cooldownTime)
		{
			if (this.CooldownMaxEntries == null)
			{
				this.CooldownMaxEntries = new List<TwitchCooldownEntry>();
			}
			this.CooldownMaxEntries.Add(new TwitchCooldownEntry
			{
				StartGameStage = start,
				EndGameStage = end,
				CooldownMax = cooldownMax,
				CooldownTime = cooldownTime
			});
		}

		// Token: 0x0600C1E2 RID: 49634 RVA: 0x00473AF8 File Offset: 0x00471CF8
		public void SetupCooldownInfo(int gameStage, EntityPlayerLocal localPlayer)
		{
			if (localPlayer == null)
			{
				return;
			}
			for (int i = 0; i < this.CooldownMaxEntries.Count; i++)
			{
				if (gameStage >= this.CooldownMaxEntries[i].StartGameStage && (gameStage <= this.CooldownMaxEntries[i].EndGameStage || this.CooldownMaxEntries[i].EndGameStage == -1))
				{
					float num = 1f;
					if (localPlayer.Party != null)
					{
						int num2 = 0;
						for (int j = 0; j < localPlayer.Party.MemberList.Count; j++)
						{
							if (localPlayer.Party.MemberList[j].TwitchActionsEnabled != EntityPlayer.TwitchActionsStates.Disabled)
							{
								num2++;
							}
						}
						num += (float)(num2 - 1) * 0.5f;
					}
					this.CooldownFillMax = (float)this.CooldownMaxEntries[i].CooldownMax * num;
					this.NextCooldownTime = this.CooldownMaxEntries[i].CooldownTime;
					return;
				}
			}
			this.CooldownFillMax = 100f;
			this.NextCooldownTime = 180;
		}

		// Token: 0x0600C1E3 RID: 49635 RVA: 0x00473C0C File Offset: 0x00471E0C
		public virtual void ParseProperties(DynamicProperties properties)
		{
			if (properties.Values.ContainsKey(CooldownPreset.PropName))
			{
				this.Name = properties.Values[CooldownPreset.PropName];
			}
			if (properties.Values.ContainsKey(CooldownPreset.PropTitle))
			{
				this.Title = properties.Values[CooldownPreset.PropTitle];
			}
			if (properties.Values.ContainsKey(CooldownPreset.PropTitleKey))
			{
				this.Title = Localization.Get(properties.Values[CooldownPreset.PropTitleKey], false, null);
			}
			if (properties.Values.ContainsKey(CooldownPreset.PropCooldownType))
			{
				this.CooldownType = (CooldownPreset.CooldownTypes)Enum.Parse(typeof(CooldownPreset.CooldownTypes), properties.Values[CooldownPreset.PropCooldownType], true);
			}
			if (properties.Values.ContainsKey(CooldownPreset.PropIsDefault))
			{
				this.IsDefault = StringParsers.ParseBool(properties.Values[CooldownPreset.PropIsDefault], 0, -1, true);
			}
			if (properties.Values.ContainsKey(CooldownPreset.PropStartCooldown))
			{
				this.StartCooldownTime = StringParsers.ParseSInt32(properties.Values[CooldownPreset.PropStartCooldown], 0, -1, NumberStyles.Integer);
			}
			else
			{
				this.StartCooldownTime = 300;
			}
			if (properties.Values.ContainsKey(CooldownPreset.PropDeathCooldown))
			{
				this.AfterDeathCooldownTime = StringParsers.ParseSInt32(properties.Values[CooldownPreset.PropDeathCooldown], 0, -1, NumberStyles.Integer);
			}
			else
			{
				this.AfterDeathCooldownTime = 180;
			}
			if (properties.Values.ContainsKey(CooldownPreset.PropBMStartOffset))
			{
				this.BMStartOffset = StringParsers.ParseSInt32(properties.Values[CooldownPreset.PropBMStartOffset], 0, -1, NumberStyles.Integer);
			}
			if (properties.Values.ContainsKey(CooldownPreset.PropBMEndOffset))
			{
				this.BMEndOffset = StringParsers.ParseSInt32(properties.Values[CooldownPreset.PropBMEndOffset], 0, -1, NumberStyles.Integer);
			}
		}

		// Token: 0x0400916E RID: 37230
		public static string PropName = "name";

		// Token: 0x0400916F RID: 37231
		public static string PropTitle = "title";

		// Token: 0x04009170 RID: 37232
		public static string PropTitleKey = "title_key";

		// Token: 0x04009171 RID: 37233
		public static string PropCooldownType = "cooldown_type";

		// Token: 0x04009172 RID: 37234
		public static string PropIsDefault = "is_default";

		// Token: 0x04009173 RID: 37235
		public static string PropStartCooldown = "start_cooldown";

		// Token: 0x04009174 RID: 37236
		public static string PropDeathCooldown = "death_cooldown";

		// Token: 0x04009175 RID: 37237
		public static string PropBMStartOffset = "bm_start_offset";

		// Token: 0x04009176 RID: 37238
		public static string PropBMEndOffset = "bm_end_offset";

		// Token: 0x04009177 RID: 37239
		public string Name;

		// Token: 0x04009178 RID: 37240
		public bool IsDefault;

		// Token: 0x04009179 RID: 37241
		public string Title;

		// Token: 0x0400917A RID: 37242
		public CooldownPreset.CooldownTypes CooldownType = CooldownPreset.CooldownTypes.Fill;

		// Token: 0x0400917B RID: 37243
		public float CooldownFillMax;

		// Token: 0x0400917C RID: 37244
		public int NextCooldownTime;

		// Token: 0x0400917D RID: 37245
		public int StartCooldownTime;

		// Token: 0x0400917E RID: 37246
		public int AfterDeathCooldownTime;

		// Token: 0x0400917F RID: 37247
		public int BMStartOffset;

		// Token: 0x04009180 RID: 37248
		public int BMEndOffset;

		// Token: 0x04009181 RID: 37249
		public List<TwitchCooldownEntry> CooldownMaxEntries = new List<TwitchCooldownEntry>();

		// Token: 0x02001896 RID: 6294
		public enum CooldownTypes
		{
			// Token: 0x04009183 RID: 37251
			Always,
			// Token: 0x04009184 RID: 37252
			Fill,
			// Token: 0x04009185 RID: 37253
			None
		}
	}
}
