using System;

namespace SandboxOptions
{
	// Token: 0x02001900 RID: 6400
	public class BaseSandboxOption
	{
		// Token: 0x170018D6 RID: 6358
		// (get) Token: 0x0600C4C5 RID: 50373 RVA: 0x00010C96 File Offset: 0x0000EE96
		public virtual BaseSandboxOption.OptionTypes OptionType
		{
			get
			{
				return BaseSandboxOption.OptionTypes.Invalid;
			}
		}

		// Token: 0x170018D7 RID: 6359
		// (get) Token: 0x0600C4C6 RID: 50374 RVA: 0x004857A4 File Offset: 0x004839A4
		public string OptionNameText
		{
			get
			{
				if (this.optionNameText == null)
				{
					if (this.OverrideOptionName == null)
					{
						string text = "go" + this.Option.ToString();
						this.optionNameText = (Localization.Exists(text, false) ? Localization.Get(text, false, null) : ("*" + this.OptionName));
					}
					else
					{
						this.optionNameText = (Localization.Exists(this.OverrideOptionName, false) ? Localization.Get(this.OverrideOptionName, false, null) : "");
					}
				}
				return this.optionNameText;
			}
		}

		// Token: 0x170018D8 RID: 6360
		// (get) Token: 0x0600C4C7 RID: 50375 RVA: 0x00485838 File Offset: 0x00483A38
		public string DescriptionText
		{
			get
			{
				if (this.descriptionText == null)
				{
					if (this.OverrideDescriptionName == null)
					{
						string text = "go" + this.Option.ToString() + "Desc";
						this.descriptionText = (Localization.Exists(text, false) ? Localization.Get(text, false, null) : "");
					}
					else
					{
						this.descriptionText = (Localization.Exists(this.OverrideDescriptionName, false) ? Localization.Get(this.OverrideDescriptionName, false, null) : "");
					}
				}
				return this.descriptionText;
			}
		}

		// Token: 0x170018D9 RID: 6361
		// (get) Token: 0x0600C4C8 RID: 50376 RVA: 0x004858C4 File Offset: 0x00483AC4
		// (set) Token: 0x0600C4C9 RID: 50377 RVA: 0x004858CC File Offset: 0x00483ACC
		public SandboxOptionValueSet ValueOptions
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		}

		// Token: 0x170018DA RID: 6362
		// (get) Token: 0x0600C4CA RID: 50378 RVA: 0x00032197 File Offset: 0x00030397
		public virtual string ValueText
		{
			get
			{
				return "";
			}
		}

		// Token: 0x0600C4CB RID: 50379 RVA: 0x004858D8 File Offset: 0x00483AD8
		public BaseSandboxOption(SandboxOptions option, string name, string categoryName, string valueSetName, bool newUISection)
		{
			this.Option = option;
			this.OptionName = name;
			this.CategoryName = categoryName;
			this.ValueSetName = valueSetName;
			this.NewUISection = newUISection;
		}

		// Token: 0x0600C4CC RID: 50380 RVA: 0x00010C96 File Offset: 0x0000EE96
		public virtual bool GetBoolValue()
		{
			return false;
		}

		// Token: 0x0600C4CD RID: 50381 RVA: 0x0003D30A File Offset: 0x0003B50A
		public virtual float GetFloatValue()
		{
			return 0f;
		}

		// Token: 0x0600C4CE RID: 50382 RVA: 0x00010C96 File Offset: 0x0000EE96
		public virtual int GetIntValue()
		{
			return 0;
		}

		// Token: 0x0600C4CF RID: 50383 RVA: 0x0001FF22 File Offset: 0x0001E122
		public virtual object GetValue()
		{
			return null;
		}

		// Token: 0x0600C4D0 RID: 50384 RVA: 0x00485938 File Offset: 0x00483B38
		public SandboxOptionValueSet GetValueSet()
		{
			if (this.ValueOptions == null)
			{
				if (!SandboxOptionManager.Current.ValueSets.ContainsKey(this.ValueSetName))
				{
					throw new Exception("BaseSandboxOption: ValueOption " + this.ValueSetName + " does not exist.");
				}
				this.ValueOptions = SandboxOptionManager.Current.ValueSets[this.ValueSetName];
			}
			return this.ValueOptions;
		}

		// Token: 0x0600C4D1 RID: 50385 RVA: 0x000027FC File Offset: 0x000009FC
		public virtual void SetValueFromIndex(int index)
		{
		}

		// Token: 0x0600C4D2 RID: 50386 RVA: 0x000027FC File Offset: 0x000009FC
		public virtual void SetValue(string value)
		{
		}

		// Token: 0x0600C4D3 RID: 50387 RVA: 0x000027FC File Offset: 0x000009FC
		public virtual void SetFloat(float value)
		{
		}

		// Token: 0x0600C4D4 RID: 50388 RVA: 0x000027FC File Offset: 0x000009FC
		public virtual void SetInt(int value)
		{
		}

		// Token: 0x0600C4D5 RID: 50389 RVA: 0x000027FC File Offset: 0x000009FC
		public virtual void SetBool(bool value)
		{
		}

		// Token: 0x0600C4D6 RID: 50390 RVA: 0x00010C96 File Offset: 0x0000EE96
		public virtual bool IsChanged()
		{
			return false;
		}

		// Token: 0x0600C4D7 RID: 50391 RVA: 0x0001FF22 File Offset: 0x0001E122
		public virtual object GetDefaultValue()
		{
			return null;
		}

		// Token: 0x0600C4D8 RID: 50392 RVA: 0x004859A2 File Offset: 0x00483BA2
		public virtual float GetDefaultFloatValue()
		{
			return -1f;
		}

		// Token: 0x0600C4D9 RID: 50393 RVA: 0x00100D71 File Offset: 0x000FEF71
		public virtual int GetDefaultIntValue()
		{
			return -1;
		}

		// Token: 0x0600C4DA RID: 50394 RVA: 0x00010C96 File Offset: 0x0000EE96
		public virtual bool GetDefaultBoolValue()
		{
			return false;
		}

		// Token: 0x0600C4DB RID: 50395 RVA: 0x00100D71 File Offset: 0x000FEF71
		public virtual int GetDefaultIndex()
		{
			return -1;
		}

		// Token: 0x0600C4DC RID: 50396 RVA: 0x000027FC File Offset: 0x000009FC
		public virtual void SetToDefault()
		{
		}

		// Token: 0x0600C4DD RID: 50397 RVA: 0x004859A9 File Offset: 0x00483BA9
		public virtual string GetDefaultValueText(string languageName = null)
		{
			return this.GetValueSet().GetDisplayAtIndex(this.GetDefaultIndex(), languageName);
		}

		// Token: 0x0600C4DE RID: 50398 RVA: 0x004859BD File Offset: 0x00483BBD
		public virtual string GetValueTextFromIndex(int index, string languageName = null)
		{
			return this.GetValueSet().GetDisplayAtIndex(index, languageName);
		}

		// Token: 0x0600C4DF RID: 50399 RVA: 0x00032197 File Offset: 0x00030397
		public virtual string GetValueText()
		{
			return "";
		}

		// Token: 0x0600C4E0 RID: 50400 RVA: 0x00010C96 File Offset: 0x0000EE96
		public virtual int GetValueIndex()
		{
			return 0;
		}

		// Token: 0x0600C4E1 RID: 50401 RVA: 0x00010C96 File Offset: 0x0000EE96
		public virtual int GetValueIndex(string value)
		{
			return 0;
		}

		// Token: 0x0600C4E2 RID: 50402 RVA: 0x0001FF22 File Offset: 0x0001E122
		public virtual SandboxOptions[] GetAlwaysShowOptions()
		{
			return null;
		}

		// Token: 0x040094D0 RID: 38096
		public string OptionName;

		// Token: 0x040094D1 RID: 38097
		[PublicizedFrom(EAccessModifier.Private)]
		public string optionNameText;

		// Token: 0x040094D2 RID: 38098
		public string OverrideOptionName;

		// Token: 0x040094D3 RID: 38099
		public string DisabledByText = "";

		// Token: 0x040094D4 RID: 38100
		public bool IsEnabled = true;

		// Token: 0x040094D5 RID: 38101
		[PublicizedFrom(EAccessModifier.Private)]
		public string descriptionText;

		// Token: 0x040094D6 RID: 38102
		public string OverrideDescriptionName;

		// Token: 0x040094D7 RID: 38103
		[PublicizedFrom(EAccessModifier.Private)]
		public string ValueSetName = "";

		// Token: 0x040094D9 RID: 38105
		public SandboxOptions Option;

		// Token: 0x040094DA RID: 38106
		public string CategoryName = "";

		// Token: 0x040094DB RID: 38107
		public bool NewUISection;

		// Token: 0x02001901 RID: 6401
		public enum OptionTypes
		{
			// Token: 0x040094DD RID: 38109
			Invalid,
			// Token: 0x040094DE RID: 38110
			Int,
			// Token: 0x040094DF RID: 38111
			Float,
			// Token: 0x040094E0 RID: 38112
			String,
			// Token: 0x040094E1 RID: 38113
			Bool
		}
	}
}
