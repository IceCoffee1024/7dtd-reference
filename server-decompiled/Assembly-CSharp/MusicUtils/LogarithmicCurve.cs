using System;

namespace MusicUtils
{
	// Token: 0x02001A84 RID: 6788
	public class LogarithmicCurve : LinearCurve
	{
		// Token: 0x0600CDEE RID: 52718 RVA: 0x004B0D88 File Offset: 0x004AEF88
		public LogarithmicCurve(double _base, double _scale, float _start, float _end, float _startX, float _endX)
			: base((float)Math.Pow(_base, (double)_start / _scale), (float)Math.Pow(_base, (double)_end / _scale), _startX, _endX)
		{
			this.b = Math.Pow(_base, 1.0 / _scale);
			if (_start < _end)
			{
				this.min = _start;
				this.max = _end;
				return;
			}
			this.min = _end;
			this.max = _start;
		}

		// Token: 0x0600CDEF RID: 52719 RVA: 0x004B0DF1 File Offset: 0x004AEFF1
		public override float GetMixerValue(float _param)
		{
			return Utils.FastClamp((float)Math.Log((double)Math.Max(base.GetLine(_param), 0f), this.b), this.min, this.max);
		}

		// Token: 0x04009C69 RID: 40041
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly double b;

		// Token: 0x04009C6A RID: 40042
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly float min;

		// Token: 0x04009C6B RID: 40043
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly float max;
	}
}
