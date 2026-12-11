using System;

namespace MusicUtils
{
	// Token: 0x02001A81 RID: 6785
	public abstract class Curve
	{
		// Token: 0x0600CDE7 RID: 52711 RVA: 0x004B0CA5 File Offset: 0x004AEEA5
		public Curve(float _start, float _end, float _startX, float _endX)
		{
			this.rate = (_end - _start) / (_endX - _startX);
			this.linearStart = _start;
			this.linearEnd = _end;
			this.startX = _startX;
		}

		// Token: 0x0600CDE8 RID: 52712
		public abstract float GetMixerValue(float _param);

		// Token: 0x04009C62 RID: 40034
		[PublicizedFrom(EAccessModifier.Protected)]
		public readonly float rate;

		// Token: 0x04009C63 RID: 40035
		[PublicizedFrom(EAccessModifier.Protected)]
		public readonly float linearStart;

		// Token: 0x04009C64 RID: 40036
		[PublicizedFrom(EAccessModifier.Protected)]
		public readonly float linearEnd;

		// Token: 0x04009C65 RID: 40037
		[PublicizedFrom(EAccessModifier.Protected)]
		public readonly float startX;
	}
}
