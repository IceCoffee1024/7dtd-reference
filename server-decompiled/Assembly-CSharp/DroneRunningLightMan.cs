using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x020003E9 RID: 1001
[Preserve]
public class DroneRunningLightMan
{
	// Token: 0x06001E48 RID: 7752 RVA: 0x000B8465 File Offset: 0x000B6665
	public DroneRunningLightMan()
	{
		DroneRunningLightMan.instance = this;
		this.runningLights = new List<DroneRunningLight>();
	}

	// Token: 0x06001E49 RID: 7753 RVA: 0x000B847E File Offset: 0x000B667E
	public void AddLight(DroneRunningLight _light)
	{
		this.runningLights.Add(_light);
	}

	// Token: 0x06001E4A RID: 7754 RVA: 0x000027FC File Offset: 0x000009FC
	public void QueueLight(DroneRunningLight _light)
	{
	}

	// Token: 0x0400143F RID: 5183
	[PublicizedFrom(EAccessModifier.Private)]
	public List<DroneRunningLight> runningLights;

	// Token: 0x04001440 RID: 5184
	public static DroneRunningLightMan instance;
}
