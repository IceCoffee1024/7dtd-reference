using System;
using System.Collections.Generic;

namespace Twitch
{
	// Token: 0x0200186B RID: 6251
	public class TwitchActionPreset
	{
		// Token: 0x0600C0F6 RID: 49398 RVA: 0x00470822 File Offset: 0x0046EA22
		public void AddCooldownModifier(TwitchActionCooldownModifier modifier)
		{
			if (this.ActionCooldownModifiers == null)
			{
				this.ActionCooldownModifiers = new List<TwitchActionCooldownModifier>();
			}
			this.ActionCooldownModifiers.Add(modifier);
		}

		// Token: 0x0600C0F7 RID: 49399 RVA: 0x00470844 File Offset: 0x0046EA44
		public void HandleCooldowns()
		{
			foreach (TwitchAction twitchAction in TwitchActionManager.TwitchActions.Values)
			{
				twitchAction.Cooldown = twitchAction.OriginalCooldown;
				if (twitchAction.IsInPreset(this) && this.ActionCooldownModifiers != null)
				{
					for (int i = 0; i < this.ActionCooldownModifiers.Count; i++)
					{
						TwitchActionCooldownModifier twitchActionCooldownModifier = this.ActionCooldownModifiers[i];
						if (twitchActionCooldownModifier.ActionName == twitchAction.Name || twitchActionCooldownModifier.CategoryName == twitchAction.MainCategory.Name)
						{
							switch (twitchActionCooldownModifier.Modifier)
							{
							case PassiveEffect.ValueModifierTypes.base_set:
								twitchAction.Cooldown = twitchActionCooldownModifier.Value;
								break;
							case PassiveEffect.ValueModifierTypes.base_add:
								twitchAction.Cooldown += twitchActionCooldownModifier.Value;
								break;
							case PassiveEffect.ValueModifierTypes.base_subtract:
								twitchAction.Cooldown -= twitchActionCooldownModifier.Value;
								break;
							case PassiveEffect.ValueModifierTypes.perc_set:
								twitchAction.Cooldown *= twitchActionCooldownModifier.Value;
								break;
							case PassiveEffect.ValueModifierTypes.perc_add:
								twitchAction.Cooldown += twitchAction.Cooldown * twitchActionCooldownModifier.Value;
								break;
							case PassiveEffect.ValueModifierTypes.perc_subtract:
								twitchAction.Cooldown -= twitchAction.Cooldown * twitchActionCooldownModifier.Value;
								break;
							}
						}
					}
				}
			}
		}

		// Token: 0x04009121 RID: 37153
		public string Name;

		// Token: 0x04009122 RID: 37154
		public bool IsEnabled = true;

		// Token: 0x04009123 RID: 37155
		public bool IsDefault;

		// Token: 0x04009124 RID: 37156
		public bool IsEmpty;

		// Token: 0x04009125 RID: 37157
		public string Title;

		// Token: 0x04009126 RID: 37158
		public string Description;

		// Token: 0x04009127 RID: 37159
		public bool AllowPointGeneration = true;

		// Token: 0x04009128 RID: 37160
		public bool UseHelperReward = true;

		// Token: 0x04009129 RID: 37161
		public bool ShowNewCommands = true;

		// Token: 0x0400912A RID: 37162
		public List<TwitchActionCooldownModifier> ActionCooldownModifiers;

		// Token: 0x0400912B RID: 37163
		public List<string> AddedActions = new List<string>();

		// Token: 0x0400912C RID: 37164
		public List<string> RemovedActions = new List<string>();
	}
}
