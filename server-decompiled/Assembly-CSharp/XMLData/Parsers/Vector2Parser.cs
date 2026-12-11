using System;
using UnityEngine;

namespace XMLData.Parsers
{
	// Token: 0x0200168D RID: 5773
	public static class Vector2Parser
	{
		// Token: 0x0600B504 RID: 46340 RVA: 0x0043C924 File Offset: 0x0043AB24
		public static Vector2 Parse(string _value)
		{
			return StringParsers.ParseVector2(_value);
		}

		// Token: 0x0600B505 RID: 46341 RVA: 0x0043C92C File Offset: 0x0043AB2C
		public static string Unparse(Vector2 _value)
		{
			return string.Format("{0},{1}", _value.x.ToCultureInvariantString(), _value.y.ToCultureInvariantString());
		}
	}
}
