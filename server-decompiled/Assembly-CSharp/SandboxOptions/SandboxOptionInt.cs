using System;

namespace SandboxOptions
{
	// Token: 0x02001906 RID: 6406
	public class SandboxOptionInt : BaseSandboxOption
	{
		// Token: 0x170018DF RID: 6367
		// (get) Token: 0x0600C509 RID: 50441 RVA: 0x0001FF61 File Offset: 0x0001E161
		public override BaseSandboxOption.OptionTypes OptionType
		{
			get
			{
				return BaseSandboxOption.OptionTypes.Int;
			}
		}

		// Token: 0x0600C50A RID: 50442 RVA: 0x00485D2C File Offset: 0x00483F2C
		public SandboxOptionInt(SandboxOptions option, string optionName, string categoryName, string valueSetName, int defaultValue, bool newUISection = false, SandboxOptionInt.DisabledOptionsOnValue disabledOptions = null)
			: base(option, optionName, categoryName, valueSetName, newUISection)
		{
			this.DefaultValue = defaultValue;
			this.DisabledOptions = disabledOptions;
		}

		// Token: 0x0600C50B RID: 50443 RVA: 0x00485D52 File Offset: 0x00483F52
		public override int GetIntValue()
		{
			return this.CurrentValue;
		}

		// Token: 0x170018E0 RID: 6368
		// (get) Token: 0x0600C50C RID: 50444 RVA: 0x00485D5A File Offset: 0x00483F5A
		public override string ValueText
		{
			get
			{
				return this.CurrentValue.ToString();
			}
		}

		// Token: 0x0600C50D RID: 50445 RVA: 0x00485D67 File Offset: 0x00483F67
		public override float GetFloatValue()
		{
			return (float)this.CurrentValue / 100f;
		}

		// Token: 0x0600C50E RID: 50446 RVA: 0x00485D76 File Offset: 0x00483F76
		public override object GetValue()
		{
			return this.GetIntValue();
		}

		// Token: 0x0600C50F RID: 50447 RVA: 0x00485D84 File Offset: 0x00483F84
		public override void SetValue(string value)
		{
			int num;
			if (StringParsers.TryParseSInt32(value, out num) && base.ValueOptions.GetIntIndex(num) != -1)
			{
				this.CurrentValue = num;
			}
		}

		// Token: 0x0600C510 RID: 50448 RVA: 0x00485DB1 File Offset: 0x00483FB1
		public override void SetInt(int value)
		{
			this.CurrentValue = value;
		}

		// Token: 0x0600C511 RID: 50449 RVA: 0x00485DBA File Offset: 0x00483FBA
		public override bool IsChanged()
		{
			return this.CurrentValue != this.DefaultValue;
		}

		// Token: 0x0600C512 RID: 50450 RVA: 0x00485DCD File Offset: 0x00483FCD
		public override object GetDefaultValue()
		{
			return this.DefaultValue;
		}

		// Token: 0x0600C513 RID: 50451 RVA: 0x00485DDA File Offset: 0x00483FDA
		public override int GetDefaultIntValue()
		{
			return this.DefaultValue;
		}

		// Token: 0x0600C514 RID: 50452 RVA: 0x00485DE2 File Offset: 0x00483FE2
		public override int GetDefaultIndex()
		{
			return base.GetValueSet().GetIntIndex(this.DefaultValue);
		}

		// Token: 0x0600C515 RID: 50453 RVA: 0x00485DF5 File Offset: 0x00483FF5
		public override void SetToDefault()
		{
			this.CurrentValue = this.DefaultValue;
		}

		// Token: 0x0600C516 RID: 50454 RVA: 0x00485E03 File Offset: 0x00484003
		public override string GetValueText()
		{
			return string.Format("{0} | default:{1}", this.CurrentValue, this.DefaultValue);
		}

		// Token: 0x0600C517 RID: 50455 RVA: 0x00485E25 File Offset: 0x00484025
		public override int GetValueIndex()
		{
			return base.GetValueSet().GetIntIndex(this.CurrentValue);
		}

		// Token: 0x0600C518 RID: 50456 RVA: 0x00485E38 File Offset: 0x00484038
		public override int GetValueIndex(string value)
		{
			int num;
			if (StringParsers.TryParseSInt32(value, out num))
			{
				return base.GetValueSet().GetIntIndex(num);
			}
			return base.GetValueSet().GetIntIndex(this.DefaultValue);
		}

		// Token: 0x0600C519 RID: 50457 RVA: 0x00485E6D File Offset: 0x0048406D
		public override void SetValueFromIndex(int index)
		{
			if (!base.GetValueSet().GetIntValue(index, out this.CurrentValue))
			{
				this.CurrentValue = this.DefaultValue;
			}
		}

		// Token: 0x0600C51A RID: 50458 RVA: 0x00485E8F File Offset: 0x0048408F
		public override SandboxOptions[] GetAlwaysShowOptions()
		{
			if (this.DisabledOptions == null || !this.DisabledOptions.AlwaysShowValuesOnEnabled)
			{
				return null;
			}
			return this.DisabledOptions.DisabledOptions;
		}

		// Token: 0x040094F1 RID: 38129
		public int DefaultValue;

		// Token: 0x040094F2 RID: 38130
		public int CurrentValue = 1;

		// Token: 0x040094F3 RID: 38131
		public SandboxOptionInt.DisabledOptionsOnValue DisabledOptions;

		// Token: 0x02001907 RID: 6407
		public class DisabledOptionsOnValue
		{
			// Token: 0x0600C51B RID: 50459 RVA: 0x00485EB3 File Offset: 0x004840B3
			public DisabledOptionsOnValue(SandboxOptions[] options, int value, bool inverted = false, bool alwaysShowValuesOnEnabled = false)
			{
				this.DisabledOptions = options;
				this.Value = value;
				this.Inverted = inverted;
				this.AlwaysShowValuesOnEnabled = alwaysShowValuesOnEnabled;
			}

			// Token: 0x040094F4 RID: 38132
			public int Value;

			// Token: 0x040094F5 RID: 38133
			public bool Inverted;

			// Token: 0x040094F6 RID: 38134
			public SandboxOptions[] DisabledOptions;

			// Token: 0x040094F7 RID: 38135
			public bool AlwaysShowValuesOnEnabled;
		}
	}
}
