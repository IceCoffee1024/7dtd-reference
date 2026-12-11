using System;

namespace XMLData.Formatters
{
	// Token: 0x02001690 RID: 5776
	public abstract class ValueFormatter<TValue>
	{
		// Token: 0x0600B50A RID: 46346
		public abstract string FormatValue(TValue _value);

		// Token: 0x0600B50B RID: 46347 RVA: 0x0000640C File Offset: 0x0000460C
		[PublicizedFrom(EAccessModifier.Protected)]
		public ValueFormatter()
		{
		}
	}
}
