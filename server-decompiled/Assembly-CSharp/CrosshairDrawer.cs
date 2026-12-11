using System;
using UnityEngine;

// Token: 0x020013B5 RID: 5045
public class CrosshairDrawer : MonoBehaviour
{
	// Token: 0x06009EC3 RID: 40643 RVA: 0x003C2001 File Offset: 0x003C0201
	[PublicizedFrom(EAccessModifier.Protected)]
	public void OnGUI()
	{
		if (!this.draw)
		{
			return;
		}
		EntityPlayerLocal.DrawDynamicCrosshair(this.centerX, this.centerY, this.openAreaX, this.openAreaY, this.length, this.thickness, this.opacity, this.color);
	}

	// Token: 0x04007873 RID: 30835
	public bool draw;

	// Token: 0x04007874 RID: 30836
	public float centerX;

	// Token: 0x04007875 RID: 30837
	public float centerY;

	// Token: 0x04007876 RID: 30838
	public float openAreaX;

	// Token: 0x04007877 RID: 30839
	public float openAreaY;

	// Token: 0x04007878 RID: 30840
	public float length;

	// Token: 0x04007879 RID: 30841
	public float thickness;

	// Token: 0x0400787A RID: 30842
	public float opacity;

	// Token: 0x0400787B RID: 30843
	public Color color = Color.white;
}
