using System;

namespace SandboxOptions
{
	// Token: 0x0200190C RID: 6412
	public abstract class SandboxOptionValueSet
	{
		// Token: 0x0600C561 RID: 50529 RVA: 0x000027FC File Offset: 0x000009FC
		public virtual void Init()
		{
		}

		// Token: 0x0600C562 RID: 50530
		public abstract bool GetValue(int index, out object val);

		// Token: 0x0600C563 RID: 50531 RVA: 0x0048B3CF File Offset: 0x004895CF
		public virtual bool GetBoolValue(int index, out bool val)
		{
			val = false;
			return false;
		}

		// Token: 0x0600C564 RID: 50532 RVA: 0x0048B3D5 File Offset: 0x004895D5
		public virtual bool GetIntValue(int index, out int val)
		{
			val = 0;
			return false;
		}

		// Token: 0x0600C565 RID: 50533 RVA: 0x0048B3DB File Offset: 0x004895DB
		public virtual bool GetFloatValue(int index, out float val)
		{
			val = 0f;
			return false;
		}

		// Token: 0x0600C566 RID: 50534 RVA: 0x00010C96 File Offset: 0x0000EE96
		public virtual bool GetBoolValue(int index)
		{
			return false;
		}

		// Token: 0x0600C567 RID: 50535 RVA: 0x00010C96 File Offset: 0x0000EE96
		public virtual int GetBoolIndex(bool val)
		{
			return 0;
		}

		// Token: 0x0600C568 RID: 50536 RVA: 0x00010C96 File Offset: 0x0000EE96
		public virtual int GetFloatIndex(float val)
		{
			return 0;
		}

		// Token: 0x0600C569 RID: 50537 RVA: 0x00010C96 File Offset: 0x0000EE96
		public virtual int GetIntIndex(int val)
		{
			return 0;
		}

		// Token: 0x0600C56A RID: 50538 RVA: 0x00010C96 File Offset: 0x0000EE96
		public virtual bool IsValidIndex(int index)
		{
			return false;
		}

		// Token: 0x0600C56B RID: 50539
		public abstract int GetValueCount();

		// Token: 0x0600C56C RID: 50540
		public abstract string GetDisplayAtIndex(int index, string languageName = null);

		// Token: 0x0600C56D RID: 50541 RVA: 0x00032197 File Offset: 0x00030397
		public virtual string GetValueListString()
		{
			return "";
		}

		// Token: 0x0600C56E RID: 50542 RVA: 0x0000640C File Offset: 0x0000460C
		[PublicizedFrom(EAccessModifier.Protected)]
		public SandboxOptionValueSet()
		{
		}

		// Token: 0x040095C3 RID: 38339
		public string[] DisplayValues;

		// Token: 0x040095C4 RID: 38340
		public string[] AlternateDisplayValues;

		// Token: 0x040095C5 RID: 38341
		public string DisplayFormat;

		// Token: 0x0200190D RID: 6413
		public class DisplayOverride
		{
			// Token: 0x040095C6 RID: 38342
			public int Index;

			// Token: 0x040095C7 RID: 38343
			public string DisplayText;
		}
	}
}
