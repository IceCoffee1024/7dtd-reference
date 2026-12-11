using System;

namespace SandboxOptions
{
	// Token: 0x02001902 RID: 6402
	public class SandboxOptionBoolean : BaseSandboxOption
	{
		// Token: 0x170018DB RID: 6363
		// (get) Token: 0x0600C4E3 RID: 50403 RVA: 0x00080AC8 File Offset: 0x0007ECC8
		public override BaseSandboxOption.OptionTypes OptionType
		{
			get
			{
				return BaseSandboxOption.OptionTypes.Bool;
			}
		}

		// Token: 0x0600C4E4 RID: 50404 RVA: 0x004859CC File Offset: 0x00483BCC
		public SandboxOptionBoolean(SandboxOptions option, string optionName, string categoryName, string valueSetName, bool defaultValue, bool newUISection = false, SandboxOptionBoolean.DisabledOptionsOnValue disabledOptions = null)
			: base(option, optionName, categoryName, valueSetName, newUISection)
		{
			this.DefaultValue = defaultValue;
			this.CurrentValue = defaultValue;
			this.DisabledOptions = disabledOptions;
		}

		// Token: 0x0600C4E5 RID: 50405 RVA: 0x004859FF File Offset: 0x00483BFF
		public override bool GetBoolValue()
		{
			return this.CurrentValue;
		}

		// Token: 0x0600C4E6 RID: 50406 RVA: 0x00485A07 File Offset: 0x00483C07
		public override object GetValue()
		{
			return this.GetBoolValue();
		}

		// Token: 0x170018DC RID: 6364
		// (get) Token: 0x0600C4E7 RID: 50407 RVA: 0x00485A14 File Offset: 0x00483C14
		public override string ValueText
		{
			get
			{
				return this.CurrentValue.ToString();
			}
		}

		// Token: 0x0600C4E8 RID: 50408 RVA: 0x00485A24 File Offset: 0x00483C24
		public override void SetValue(string value)
		{
			bool flag;
			if (StringParsers.TryParseBool(value, out flag))
			{
				this.CurrentValue = flag;
			}
		}

		// Token: 0x0600C4E9 RID: 50409 RVA: 0x00485A42 File Offset: 0x00483C42
		public override void SetBool(bool value)
		{
			this.CurrentValue = value;
		}

		// Token: 0x0600C4EA RID: 50410 RVA: 0x00485A4B File Offset: 0x00483C4B
		public override bool IsChanged()
		{
			return this.CurrentValue != this.DefaultValue;
		}

		// Token: 0x0600C4EB RID: 50411 RVA: 0x00485A5E File Offset: 0x00483C5E
		public override object GetDefaultValue()
		{
			return this.DefaultValue;
		}

		// Token: 0x0600C4EC RID: 50412 RVA: 0x00485A6B File Offset: 0x00483C6B
		public override bool GetDefaultBoolValue()
		{
			return this.DefaultValue;
		}

		// Token: 0x0600C4ED RID: 50413 RVA: 0x00485A73 File Offset: 0x00483C73
		public override int GetDefaultIndex()
		{
			return base.GetValueSet().GetBoolIndex(this.DefaultValue);
		}

		// Token: 0x0600C4EE RID: 50414 RVA: 0x00485A86 File Offset: 0x00483C86
		public override void SetToDefault()
		{
			this.CurrentValue = this.DefaultValue;
		}

		// Token: 0x0600C4EF RID: 50415 RVA: 0x00485A94 File Offset: 0x00483C94
		public override string GetValueText()
		{
			return string.Format("{0} | default:{1}", this.CurrentValue, this.DefaultValue);
		}

		// Token: 0x0600C4F0 RID: 50416 RVA: 0x00485AB6 File Offset: 0x00483CB6
		public override int GetValueIndex()
		{
			return base.GetValueSet().GetBoolIndex(this.CurrentValue);
		}

		// Token: 0x0600C4F1 RID: 50417 RVA: 0x00485ACC File Offset: 0x00483CCC
		public override int GetValueIndex(string value)
		{
			bool flag;
			if (StringParsers.TryParseBool(value, out flag))
			{
				return base.GetValueSet().GetBoolIndex(flag);
			}
			return base.GetValueSet().GetBoolIndex(this.DefaultValue);
		}

		// Token: 0x0600C4F2 RID: 50418 RVA: 0x00485B01 File Offset: 0x00483D01
		public override void SetValueFromIndex(int index)
		{
			if (!base.GetValueSet().GetBoolValue(index, out this.CurrentValue))
			{
				this.CurrentValue = this.DefaultValue;
			}
		}

		// Token: 0x0600C4F3 RID: 50419 RVA: 0x00485B23 File Offset: 0x00483D23
		public override SandboxOptions[] GetAlwaysShowOptions()
		{
			if (this.DisabledOptions == null || !this.DisabledOptions.AlwaysShowValuesOnEnabled)
			{
				return null;
			}
			return this.DisabledOptions.DisabledOptions;
		}

		// Token: 0x040094E2 RID: 38114
		public bool DefaultValue;

		// Token: 0x040094E3 RID: 38115
		public bool CurrentValue;

		// Token: 0x040094E4 RID: 38116
		public SandboxOptionBoolean.DisabledOptionsOnValue DisabledOptions;

		// Token: 0x02001903 RID: 6403
		public class DisabledOptionsOnValue
		{
			// Token: 0x0600C4F4 RID: 50420 RVA: 0x00485B47 File Offset: 0x00483D47
			public DisabledOptionsOnValue(SandboxOptions[] options, bool value, bool inverted = false, bool alwaysShowValuesOnEnabled = false)
			{
				this.DisabledOptions = options;
				this.Value = value;
				this.Inverted = inverted;
				this.AlwaysShowValuesOnEnabled = alwaysShowValuesOnEnabled;
			}

			// Token: 0x040094E5 RID: 38117
			public bool Value;

			// Token: 0x040094E6 RID: 38118
			public bool Inverted;

			// Token: 0x040094E7 RID: 38119
			public SandboxOptions[] DisabledOptions;

			// Token: 0x040094E8 RID: 38120
			public bool AlwaysShowValuesOnEnabled;
		}
	}
}
