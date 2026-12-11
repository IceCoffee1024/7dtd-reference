using System;
using UnityEngine;

// Token: 0x0200055A RID: 1370
public class TimeRotateObject : MonoBehaviour
{
	// Token: 0x06002C90 RID: 11408 RVA: 0x0011AF54 File Offset: 0x00119154
	[PublicizedFrom(EAccessModifier.Private)]
	public void Update()
	{
		if (GameManager.Instance)
		{
			World world = GameManager.Instance.World;
			if (world != null)
			{
				uint num = GameUtils.WorldTimeToTotalMinutes(world.worldTime) % 60U;
				if (this.hourTransform)
				{
					int num2 = GameUtils.WorldTimeToTotalHours(world.worldTime);
					this.hourTransform.localEulerAngles = new Vector3(0f, 0f, (float)(num2 % 12) * 30f + num * 0.5f);
				}
				if (this.minuteTransform)
				{
					this.minuteTransform.localEulerAngles = new Vector3(0f, 0f, num * 6U);
				}
			}
		}
	}

	// Token: 0x04002262 RID: 8802
	public Transform hourTransform;

	// Token: 0x04002263 RID: 8803
	public Transform minuteTransform;
}
