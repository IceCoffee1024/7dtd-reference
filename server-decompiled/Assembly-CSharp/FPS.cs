using System;
using UnityEngine;

// Token: 0x02001438 RID: 5176
public class FPS
{
	// Token: 0x0600A210 RID: 41488 RVA: 0x003CF64D File Offset: 0x003CD84D
	public FPS(float _restartTime)
	{
		this.restartTime = _restartTime;
		this.timeleft = _restartTime;
	}

	// Token: 0x0600A211 RID: 41489 RVA: 0x003CF670 File Offset: 0x003CD870
	public bool Update()
	{
		this.timeleft -= Time.unscaledDeltaTime;
		this.accum += Time.unscaledDeltaTime;
		this.frames++;
		if ((double)this.timeleft <= 0.0)
		{
			this.Counter = (float)this.frames / this.accum;
			this.timeleft = this.restartTime;
			this.accum = 0f;
			this.frames = 0;
			return true;
		}
		return false;
	}

	// Token: 0x04007A0F RID: 31247
	[PublicizedFrom(EAccessModifier.Private)]
	public float accum;

	// Token: 0x04007A10 RID: 31248
	[PublicizedFrom(EAccessModifier.Private)]
	public int frames;

	// Token: 0x04007A11 RID: 31249
	[PublicizedFrom(EAccessModifier.Private)]
	public float timeleft;

	// Token: 0x04007A12 RID: 31250
	[PublicizedFrom(EAccessModifier.Private)]
	public float restartTime = 0.5f;

	// Token: 0x04007A13 RID: 31251
	public float Counter;
}
