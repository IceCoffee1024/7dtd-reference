using System;

namespace XMLData.Parsers
{
	// Token: 0x0200168B RID: 5771
	public static class MaterialBlockParser
	{
		// Token: 0x0600B500 RID: 46336 RVA: 0x0043C90F File Offset: 0x0043AB0F
		public static MaterialBlock Parse(string _value)
		{
			return MaterialBlock.materials[_value];
		}

		// Token: 0x0600B501 RID: 46337 RVA: 0x0043C91C File Offset: 0x0043AB1C
		public static string Unparse(MaterialBlock _value)
		{
			return _value.id;
		}
	}
}
