using System;

namespace SandboxOptions
{
	// Token: 0x0200190F RID: 6415
	public class SandboxOptionValueSetFloat : SandboxOptionValueSet
	{
		// Token: 0x0600C579 RID: 50553 RVA: 0x0048B4C0 File Offset: 0x004896C0
		public override bool GetValue(int index, out object val)
		{
			float num;
			bool floatValue = this.GetFloatValue(index, out num);
			val = num;
			return floatValue;
		}

		// Token: 0x0600C57A RID: 50554 RVA: 0x0048B4DE File Offset: 0x004896DE
		public override bool GetFloatValue(int index, out float val)
		{
			if (index >= 0 && index < this.FloatValues.Length)
			{
				val = this.FloatValues[index];
				return true;
			}
			val = 0f;
			return false;
		}

		// Token: 0x0600C57B RID: 50555 RVA: 0x0048B503 File Offset: 0x00489703
		public override bool GetIntValue(int index, out int val)
		{
			if (index >= 0 && index < this.FloatValues.Length)
			{
				val = (int)(this.FloatValues[index] * 100f);
				return true;
			}
			val = 0;
			return false;
		}

		// Token: 0x0600C57C RID: 50556 RVA: 0x0048B52C File Offset: 0x0048972C
		public override int GetFloatIndex(float val)
		{
			for (int i = 0; i < this.FloatValues.Length; i++)
			{
				if (val == this.FloatValues[i])
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x0600C57D RID: 50557 RVA: 0x0048B55A File Offset: 0x0048975A
		public override bool IsValidIndex(int index)
		{
			return index >= 0 && index < this.FloatValues.Length;
		}

		// Token: 0x0600C57E RID: 50558 RVA: 0x0048B56D File Offset: 0x0048976D
		public override int GetValueCount()
		{
			return this.FloatValues.Length;
		}

		// Token: 0x0600C57F RID: 50559 RVA: 0x0048B578 File Offset: 0x00489778
		public override string GetDisplayAtIndex(int index, string languageName = null)
		{
			if (index < 0 || index >= this.FloatValues.Length)
			{
				return "";
			}
			string text = "";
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
			return string.Format(text2, (text != "") ? text : (this.FloatValues[index] * 100f));
		}

		// Token: 0x0600C580 RID: 50560 RVA: 0x0048B632 File Offset: 0x00489832
		public override string GetValueListString()
		{
			return string.Join<float>(", ", this.FloatValues);
		}

		// Token: 0x040095C9 RID: 38345
		public float[] FloatValues;
	}
}
