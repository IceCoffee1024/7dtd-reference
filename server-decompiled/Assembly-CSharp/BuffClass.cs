using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000659 RID: 1625
public class BuffClass
{
	// Token: 0x1700056F RID: 1391
	// (get) Token: 0x060034C4 RID: 13508 RVA: 0x0015DB33 File Offset: 0x0015BD33
	// (set) Token: 0x060034C5 RID: 13509 RVA: 0x0015DB3B File Offset: 0x0015BD3B
	public float DurationMax
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return this.durationMax;
		}
		set
		{
			if (this.initialDurationMax == 0f && value > 0f)
			{
				this.initialDurationMax = value;
			}
			this.durationMax = value;
		}
	}

	// Token: 0x17000570 RID: 1392
	// (get) Token: 0x060034C6 RID: 13510 RVA: 0x0015DB60 File Offset: 0x0015BD60
	public float InitialDurationMax
	{
		get
		{
			return this.initialDurationMax;
		}
	}

	// Token: 0x060034C7 RID: 13511 RVA: 0x0015DB68 File Offset: 0x0015BD68
	public BuffClass(string _name = "")
	{
		this.Name = _name.ToLower();
		this.LocalizedName = string.Empty;
		this.DescriptionKey = string.Empty;
		this.TooltipKey = string.Empty;
		this.Icon = string.Empty;
		this.IconBlink = false;
		this.Requirements = null;
		this.Hidden = false;
		this.DamageType = EnumDamageTypes.None;
		this.StackType = BuffEffectStackTypes.Replace;
		this.durationMax = 0f;
		this.initialDurationMax = 0f;
	}

	// Token: 0x060034C8 RID: 13512 RVA: 0x0015DC15 File Offset: 0x0015BE15
	public void Tick(BuffValue _ev)
	{
		_ev.DurationTick();
		if (this.DurationMax > 0f && _ev.DurationInSeconds >= this.DurationMax)
		{
			_ev.Finished = true;
		}
	}

	// Token: 0x060034C9 RID: 13513 RVA: 0x0015DC40 File Offset: 0x0015BE40
	public void ModifyValue(EntityAlive _self, PassiveEffects _effect, BuffValue _bv, ref float _base_value, ref float _perc_value, FastTags<TagGroup.Global> _tags)
	{
		if (_bv.Remove)
		{
			return;
		}
		_self.MinEventContext.Tags |= _tags;
		if (!this.canRun(_self.MinEventContext))
		{
			return;
		}
		if (this.Effects != null)
		{
			this.Effects.ModifyValue(_self, _effect, ref _base_value, ref _perc_value, _bv.DurationInSeconds, _tags, (this.StackType == BuffEffectStackTypes.Effect) ? _bv.StackEffectMultiplier : 1);
		}
	}

	// Token: 0x060034CA RID: 13514 RVA: 0x0015DCB0 File Offset: 0x0015BEB0
	public void GetModifiedValueData(List<EffectManager.ModifierValuesAndSources> _modValueSources, EffectManager.ModifierValuesAndSources.ValueSourceType _sourceType, EntityAlive _self, PassiveEffects _effect, BuffValue _bv, ref float _base_value, ref float _perc_value, FastTags<TagGroup.Global> _tags)
	{
		if (_bv.Remove)
		{
			return;
		}
		_self.MinEventContext.Tags |= _tags;
		if (!this.canRun(_self.MinEventContext))
		{
			return;
		}
		if (this.Effects != null)
		{
			this.Effects.GetModifiedValueData(_modValueSources, _sourceType, _self, _effect, ref _base_value, ref _perc_value, _bv.DurationInSeconds, _tags, (this.StackType == BuffEffectStackTypes.Effect) ? _bv.StackEffectMultiplier : 1);
		}
	}

	// Token: 0x060034CB RID: 13515 RVA: 0x0015DD26 File Offset: 0x0015BF26
	public void FireEvent(MinEventTypes _eventType, MinEventParams _params)
	{
		if (this.Effects == null)
		{
			return;
		}
		if (!this.canRun(_params))
		{
			return;
		}
		this.Effects.FireEvent(_eventType, _params);
	}

	// Token: 0x060034CC RID: 13516 RVA: 0x0015DD48 File Offset: 0x0015BF48
	[PublicizedFrom(EAccessModifier.Private)]
	public bool canRun(MinEventParams _params)
	{
		return this.Requirements == null || this.Requirements.IsValid(_params);
	}

	// Token: 0x040029C1 RID: 10689
	public string Name;

	// Token: 0x040029C2 RID: 10690
	public string LocalizedName;

	// Token: 0x040029C3 RID: 10691
	public string Description;

	// Token: 0x040029C4 RID: 10692
	public string DescriptionKey;

	// Token: 0x040029C5 RID: 10693
	public string Tooltip;

	// Token: 0x040029C6 RID: 10694
	public string TooltipKey;

	// Token: 0x040029C7 RID: 10695
	public string Icon;

	// Token: 0x040029C8 RID: 10696
	public string DisplayValueCVar;

	// Token: 0x040029C9 RID: 10697
	public string DisplayValueKey;

	// Token: 0x040029CA RID: 10698
	public BuffClass.CVarDisplayFormat DisplayValueFormat;

	// Token: 0x040029CB RID: 10699
	public Color IconColor;

	// Token: 0x040029CC RID: 10700
	public bool IconBlink;

	// Token: 0x040029CD RID: 10701
	public EnumEntityUINotificationDisplayMode DisplayType;

	// Token: 0x040029CE RID: 10702
	public RequirementGroup Requirements;

	// Token: 0x040029CF RID: 10703
	public MinEffectController Effects;

	// Token: 0x040029D0 RID: 10704
	public bool Hidden;

	// Token: 0x040029D1 RID: 10705
	public bool ShowOnHUD = true;

	// Token: 0x040029D2 RID: 10706
	public bool AllowInEditor;

	// Token: 0x040029D3 RID: 10707
	public EnumGameStats RequiredGameStat = EnumGameStats.Last;

	// Token: 0x040029D4 RID: 10708
	[PublicizedFrom(EAccessModifier.Private)]
	public float durationMax;

	// Token: 0x040029D5 RID: 10709
	[PublicizedFrom(EAccessModifier.Private)]
	public float initialDurationMax;

	// Token: 0x040029D6 RID: 10710
	public int UpdateRateTicks = 20;

	// Token: 0x040029D7 RID: 10711
	public EnumDamageTypes DamageType;

	// Token: 0x040029D8 RID: 10712
	public EnumDamageSource DamageSource;

	// Token: 0x040029D9 RID: 10713
	public BuffEffectStackTypes StackType;

	// Token: 0x040029DA RID: 10714
	public bool RemoveOnDeath = true;

	// Token: 0x040029DB RID: 10715
	public FastTags<TagGroup.Global> NameTag;

	// Token: 0x040029DC RID: 10716
	public FastTags<TagGroup.Global> Tags = FastTags<TagGroup.Global>.none;

	// Token: 0x0200065A RID: 1626
	public enum CVarDisplayFormat
	{
		// Token: 0x040029DE RID: 10718
		None,
		// Token: 0x040029DF RID: 10719
		Float,
		// Token: 0x040029E0 RID: 10720
		FlooredToInt,
		// Token: 0x040029E1 RID: 10721
		RoundedToInt,
		// Token: 0x040029E2 RID: 10722
		CeiledToInt,
		// Token: 0x040029E3 RID: 10723
		Time,
		// Token: 0x040029E4 RID: 10724
		Percentage,
		// Token: 0x040029E5 RID: 10725
		Degrees
	}
}
