using System;

namespace MusicUtils
{
	// Token: 0x02001A82 RID: 6786
	public class LinearCurve : Curve
	{
		// Token: 0x0600CDE9 RID: 52713 RVA: 0x004B0CD0 File Offset: 0x004AEED0
		public LinearCurve(float _startY, float _endY, float _startX, float _endX)
			: base(_startY, _endY, _startX, _endX)
		{
		}

		// Token: 0x0600CDEA RID: 52714 RVA: 0x004B0CDD File Offset: 0x004AEEDD
		public override float GetMixerValue(float _param)
		{
			return Utils.FastClamp(this.GetLine(_param), this.linearStart, this.linearEnd);
		}

		// Token: 0x0600CDEB RID: 52715 RVA: 0x004B0CF7 File Offset: 0x004AEEF7
		[PublicizedFrom(EAccessModifier.Protected)]
		public float GetLine(float _param)
		{
			return this.rate * (_param - this.startX) + this.linearStart;
		}
	}
}
