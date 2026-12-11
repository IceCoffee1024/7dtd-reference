using System;

namespace SandboxOptions
{
	// Token: 0x02001904 RID: 6404
	public class SandboxOptionFloat : BaseSandboxOption
	{
		// Token: 0x170018DD RID: 6365
		// (get) Token: 0x0600C4F5 RID: 50421 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
		public override BaseSandboxOption.OptionTypes OptionType
		{
			get
			{
				return BaseSandboxOption.OptionTypes.Float;
			}
		}

		// Token: 0x0600C4F6 RID: 50422 RVA: 0x00485B6C File Offset: 0x00483D6C
		public SandboxOptionFloat(SandboxOptions option, string optionName, string categoryName, string valueSetName, float defaultValue, bool newUISection = false, SandboxOptionFloat.DisabledOptionsOnValue disabledOptions = null)
			: base(option, optionName, categoryName, valueSetName, newUISection)
		{
			this.DefaultValue = defaultValue;
			this.DisabledOptions = disabledOptions;
		}

		// Token: 0x0600C4F7 RID: 50423 RVA: 0x00485B96 File Offset: 0x00483D96
		public override float GetFloatValue()
		{
			return this.CurrentValue;
		}

		// Token: 0x0600C4F8 RID: 50424 RVA: 0x00485B9E File Offset: 0x00483D9E
		public override int GetIntValue()
		{
			return (int)(this.CurrentValue * 100f);
		}

		// Token: 0x0600C4F9 RID: 50425 RVA: 0x00485BAD File Offset: 0x00483DAD
		public override object GetValue()
		{
			return this.GetFloatValue();
		}

		// Token: 0x170018DE RID: 6366
		// (get) Token: 0x0600C4FA RID: 50426 RVA: 0x00485BBA File Offset: 0x00483DBA
		public override string ValueText
		{
			get
			{
				return this.CurrentValue.ToString();
			}
		}

		// Token: 0x0600C4FB RID: 50427 RVA: 0x00485BC8 File Offset: 0x00483DC8
		public override void SetValue(string value)
		{
			float num;
			if (StringParsers.TryParseFloat(value, out num) && base.ValueOptions.GetFloatIndex(num) != -1)
			{
				this.CurrentValue = num;
			}
		}

		// Token: 0x0600C4FC RID: 50428 RVA: 0x00485BF5 File Offset: 0x00483DF5
		public override void SetFloat(float value)
		{
			this.CurrentValue = value;
		}

		// Token: 0x0600C4FD RID: 50429 RVA: 0x00485BFE File Offset: 0x00483DFE
		public override bool IsChanged()
		{
			return this.CurrentValue != this.DefaultValue;
		}

		// Token: 0x0600C4FE RID: 50430 RVA: 0x00485C11 File Offset: 0x00483E11
		public override object GetDefaultValue()
		{
			return this.DefaultValue;
		}

		// Token: 0x0600C4FF RID: 50431 RVA: 0x00485C1E File Offset: 0x00483E1E
		public override float GetDefaultFloatValue()
		{
			return this.DefaultValue;
		}

		// Token: 0x0600C500 RID: 50432 RVA: 0x00485C26 File Offset: 0x00483E26
		public override int GetDefaultIntValue()
		{
			return (int)(this.DefaultValue * 100f);
		}

		// Token: 0x0600C501 RID: 50433 RVA: 0x00485C35 File Offset: 0x00483E35
		public override int GetDefaultIndex()
		{
			return base.GetValueSet().GetFloatIndex(this.DefaultValue);
		}

		// Token: 0x0600C502 RID: 50434 RVA: 0x00485C48 File Offset: 0x00483E48
		public override void SetToDefault()
		{
			this.CurrentValue = this.DefaultValue;
		}

		// Token: 0x0600C503 RID: 50435 RVA: 0x00485C56 File Offset: 0x00483E56
		public override string GetValueText()
		{
			return string.Format("{0} | default:{1}", this.CurrentValue, this.DefaultValue);
		}

		// Token: 0x0600C504 RID: 50436 RVA: 0x00485C78 File Offset: 0x00483E78
		public override int GetValueIndex()
		{
			return base.GetValueSet().GetFloatIndex(this.CurrentValue);
		}

		// Token: 0x0600C505 RID: 50437 RVA: 0x00485C8C File Offset: 0x00483E8C
		public override int GetValueIndex(string value)
		{
			float num;
			if (StringParsers.TryParseFloat(value, out num))
			{
				return base.GetValueSet().GetFloatIndex(num);
			}
			return base.GetValueSet().GetFloatIndex(this.DefaultValue);
		}

		// Token: 0x0600C506 RID: 50438 RVA: 0x00485CC1 File Offset: 0x00483EC1
		public override void SetValueFromIndex(int index)
		{
			if (!base.GetValueSet().GetFloatValue(index, out this.CurrentValue))
			{
				this.CurrentValue = this.DefaultValue;
			}
		}

		// Token: 0x0600C507 RID: 50439 RVA: 0x00485CE3 File Offset: 0x00483EE3
		public override SandboxOptions[] GetAlwaysShowOptions()
		{
			if (this.DisabledOptions == null || !this.DisabledOptions.AlwaysShowValuesOnEnabled)
			{
				return null;
			}
			return this.DisabledOptions.DisabledOptions;
		}

		// Token: 0x040094E9 RID: 38121
		public float DefaultValue;

		// Token: 0x040094EA RID: 38122
		public float CurrentValue = 1f;

		// Token: 0x040094EB RID: 38123
		public bool IsPercent;

		// Token: 0x040094EC RID: 38124
		public SandboxOptionFloat.DisabledOptionsOnValue DisabledOptions;

		// Token: 0x02001905 RID: 6405
		public class DisabledOptionsOnValue
		{
			// Token: 0x0600C508 RID: 50440 RVA: 0x00485D07 File Offset: 0x00483F07
			public DisabledOptionsOnValue(SandboxOptions[] options, float value, bool inverted = false, bool alwaysShowValuesOnEnabled = false)
			{
				this.DisabledOptions = options;
				this.Value = value;
				this.Inverted = inverted;
				this.AlwaysShowValuesOnEnabled = alwaysShowValuesOnEnabled;
			}

			// Token: 0x040094ED RID: 38125
			public float Value;

			// Token: 0x040094EE RID: 38126
			public bool Inverted;

			// Token: 0x040094EF RID: 38127
			public SandboxOptions[] DisabledOptions;

			// Token: 0x040094F0 RID: 38128
			public bool AlwaysShowValuesOnEnabled;
		}
	}
}
