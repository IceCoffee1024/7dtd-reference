using System;

namespace MusicUtils
{
	// Token: 0x02001A83 RID: 6787
	public class ExponentialCurve : LinearCurve
	{
		// Token: 0x0600CDEC RID: 52716 RVA: 0x004B0D10 File Offset: 0x004AEF10
		public ExponentialCurve(double _base, float _start, float _end, float _startX, float _endX)
			: base((float)Math.Log((double)_start, _base), (float)Math.Log((double)_end, _base), _startX, _endX)
		{
			this.b = _base;
			if (_start < _end)
			{
				this.min = _start;
				this.max = _end;
				return;
			}
			this.min = _end;
			this.max = _start;
		}

		// Token: 0x0600CDED RID: 52717 RVA: 0x004B0D61 File Offset: 0x004AEF61
		public override float GetMixerValue(float _param)
		{
			return Utils.FastClamp((float)Math.Pow(this.b, (double)base.GetLine(_param)), this.min, this.max);
		}

		// Token: 0x04009C66 RID: 40038
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly double b;

		// Token: 0x04009C67 RID: 40039
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly float min;

		// Token: 0x04009C68 RID: 40040
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly float max;
	}
}
