using System;

namespace XMLData.Formatters
{
	// Token: 0x0200168F RID: 5775
	public class MassFormatter : ValueFormatter<float>
	{
		// Token: 0x0600B508 RID: 46344 RVA: 0x001131B9 File Offset: 0x001113B9
		public override string FormatValue(float _value)
		{
			return _value.ToCultureInvariantString();
		}
	}
}
