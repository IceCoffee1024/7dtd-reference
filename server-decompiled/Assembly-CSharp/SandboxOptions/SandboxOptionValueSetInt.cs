using System;

namespace SandboxOptions
{
	// Token: 0x02001910 RID: 6416
	public class SandboxOptionValueSetInt : SandboxOptionValueSet
	{
		// Token: 0x0600C582 RID: 50562 RVA: 0x0048B644 File Offset: 0x00489844
		public override bool GetValue(int index, out object val)
		{
			int num;
			bool intValue = this.GetIntValue(index, out num);
			val = num;
			return intValue;
		}

		// Token: 0x0600C583 RID: 50563 RVA: 0x0048B662 File Offset: 0x00489862
		public override bool GetIntValue(int index, out int val)
		{
			if (index >= 0 && index < this.IntValues.Length)
			{
				val = this.IntValues[index];
				return true;
			}
			val = 0;
			return false;
		}

		// Token: 0x0600C584 RID: 50564 RVA: 0x0048B684 File Offset: 0x00489884
		public override int GetIntIndex(int val)
		{
			for (int i = 0; i < this.IntValues.Length; i++)
			{
				if (val == this.IntValues[i])
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x0600C585 RID: 50565 RVA: 0x0048B6B2 File Offset: 0x004898B2
		public override bool IsValidIndex(int index)
		{
			return index >= 0 && index < this.IntValues.Length;
		}

		// Token: 0x0600C586 RID: 50566 RVA: 0x0048B6C5 File Offset: 0x004898C5
		public override int GetValueCount()
		{
			return this.IntValues.Length;
		}

		// Token: 0x0600C587 RID: 50567 RVA: 0x0048B6D0 File Offset: 0x004898D0
		public override string GetDisplayAtIndex(int index, string languageName = null)
		{
			if (index < 0 || index >= this.IntValues.Length)
			{
				return "";
			}
			string text = null;
			if (this.AlternateDisplayValues != null && this.AlternateDisplayValues.Length > index)
			{
				text = this.AlternateDisplayValues[index];
			}
			string text2;
			if (this.DisplayValues != null && this.DisplayValues.Length > index && this.DisplayValues[index] != null)
			{
				text2 = Localization.Get(this.DisplayValues[index], false, languageName);
			}
			else if (this.DisplayFormat != null)
			{
				text2 = Localization.Get(this.DisplayFormat, false, languageName);
			}
			else
			{
				text2 = "{0}";
			}
			return string.Format(text2, (text != null) ? text : this.IntValues[index]);
		}

		// Token: 0x0600C588 RID: 50568 RVA: 0x0048B776 File Offset: 0x00489976
		public override string GetValueListString()
		{
			return string.Join<int>(", ", this.IntValues);
		}

		// Token: 0x040095CA RID: 38346
		public int[] IntValues;
	}
}
