using System;
using UnityEngine;

// Token: 0x020012DF RID: 4831
public class PlayerAutoPilotControllor
{
	// Token: 0x060098D2 RID: 39122 RVA: 0x0039B6F3 File Offset: 0x003998F3
	public PlayerAutoPilotControllor(GameManager _gm)
	{
	}

	// Token: 0x060098D3 RID: 39123 RVA: 0x00010C96 File Offset: 0x0000EE96
	public bool IsEnabled()
	{
		return false;
	}

	// Token: 0x060098D4 RID: 39124 RVA: 0x000027FC File Offset: 0x000009FC
	public void Update()
	{
	}

	// Token: 0x060098D5 RID: 39125 RVA: 0x0003D30A File Offset: 0x0003B50A
	public float GetForwardMovement()
	{
		return 0f;
	}

	// Token: 0x0400728C RID: 29324
	[PublicizedFrom(EAccessModifier.Private)]
	public int frameCnt;

	// Token: 0x0400728D RID: 29325
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector3 lastPosition = Vector3.zero;
}
