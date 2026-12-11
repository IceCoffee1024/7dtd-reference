using System;

// Token: 0x02001259 RID: 4697
public class GUIBlinker
{
	// Token: 0x0600959B RID: 38299 RVA: 0x0038AE51 File Offset: 0x00389051
	public GUIBlinker(float _ms)
	{
		this.ms = _ms;
	}

	// Token: 0x0600959C RID: 38300 RVA: 0x0038AE67 File Offset: 0x00389067
	public bool Draw(float _curTime)
	{
		if (_curTime - this.lastBlinkTime > this.ms)
		{
			this.lastBlinkTime = _curTime;
			this.bResult = !this.bResult;
		}
		return this.bResult;
	}

	// Token: 0x0400700C RID: 28684
	[PublicizedFrom(EAccessModifier.Private)]
	public float ms;

	// Token: 0x0400700D RID: 28685
	[PublicizedFrom(EAccessModifier.Private)]
	public float lastBlinkTime;

	// Token: 0x0400700E RID: 28686
	[PublicizedFrom(EAccessModifier.Private)]
	public bool bResult = true;
}
