using System;

namespace SandboxOptions
{
	// Token: 0x0200190E RID: 6414
	public class SandboxOptionValueSetBool : SandboxOptionValueSet
	{
		// Token: 0x0600C570 RID: 50544 RVA: 0x0048B3E8 File Offset: 0x004895E8
		public override bool GetValue(int index, out object val)
		{
			bool flag;
			bool boolValue = this.GetBoolValue(index, out flag);
			val = flag;
			return boolValue;
		}

		// Token: 0x0600C571 RID: 50545 RVA: 0x0048B406 File Offset: 0x00489606
		public override bool GetBoolValue(int index, out bool val)
		{
			if (index >= 0 && index < this.BoolValues.Length)
			{
				val = this.BoolValues[index];
				return true;
			}
			val = false;
			return false;
		}

		// Token: 0x0600C572 RID: 50546 RVA: 0x0048B427 File Offset: 0x00489627
		public override bool GetBoolValue(int index)
		{
			return this.BoolValues[index];
		}

		// Token: 0x0600C573 RID: 50547 RVA: 0x0048B434 File Offset: 0x00489634
		public override int GetBoolIndex(bool val)
		{
			for (int i = 0; i < this.BoolValues.Length; i++)
			{
				if (val == this.BoolValues[i])
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x0600C574 RID: 50548 RVA: 0x0048B462 File Offset: 0x00489662
		public override bool IsValidIndex(int index)
		{
			return index >= 0 && index < this.BoolValues.Length;
		}

		// Token: 0x0600C575 RID: 50549 RVA: 0x0048B475 File Offset: 0x00489675
		public override int GetValueCount()
		{
			return this.BoolValues.Length;
		}

		// Token: 0x0600C576 RID: 50550 RVA: 0x0048B47F File Offset: 0x0048967F
		public override string GetDisplayAtIndex(int index, string languageName = null)
		{
			if (index < 0 || index >= this.DisplayValues.Length)
			{
				return "";
			}
			return Localization.Get(this.DisplayValues[index], false, languageName);
		}

		// Token: 0x0600C577 RID: 50551 RVA: 0x0048B4A5 File Offset: 0x004896A5
		public override string GetValueListString()
		{
			return string.Join<bool>(", ", this.BoolValues);
		}

		// Token: 0x040095C8 RID: 38344
		public bool[] BoolValues;
	}
}
