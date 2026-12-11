using System;
using MusicUtils.Enums;

namespace DynamicMusic.Legacy.ObjectModel
{
	// Token: 0x02001B0B RID: 6923
	public class ThreatLevel : EnumDictionary<LayerType, Layer>
	{
		// Token: 0x0600D085 RID: 53381 RVA: 0x004B79B0 File Offset: 0x004B5BB0
		public ThreatLevel(double _tempo, double _sigHi, double _sigLo)
		{
			this.Tempo = _tempo;
			this.SignatureHi = _sigHi;
			this.SignatureLo = _sigLo;
		}

		// Token: 0x04009DEC RID: 40428
		public readonly double Tempo;

		// Token: 0x04009DED RID: 40429
		public readonly double SignatureHi;

		// Token: 0x04009DEE RID: 40430
		public readonly double SignatureLo;
	}
}
