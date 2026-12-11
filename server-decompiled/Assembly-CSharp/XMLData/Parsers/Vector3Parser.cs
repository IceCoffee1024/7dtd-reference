using System;
using UnityEngine;

namespace XMLData.Parsers
{
	// Token: 0x0200168E RID: 5774
	public static class Vector3Parser
	{
		// Token: 0x0600B506 RID: 46342 RVA: 0x0043C94E File Offset: 0x0043AB4E
		public static Vector3 Parse(string _value)
		{
			return StringParsers.ParseVector3(_value, 0, -1);
		}

		// Token: 0x0600B507 RID: 46343 RVA: 0x0043C958 File Offset: 0x0043AB58
		public static string Unparse(Vector3 _value)
		{
			return string.Format("{0},{1},{2}", _value.x.ToCultureInvariantString(), _value.y.ToCultureInvariantString(), _value.z.ToCultureInvariantString());
		}
	}
}
