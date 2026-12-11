using System;
using UnityEngine;

// Token: 0x0200145E RID: 5214
[CreateAssetMenu(menuName = "Gradients/Lightbar Gradient Data")]
[Serializable]
public class LightbarGradients : ScriptableObject
{
	// Token: 0x04007AB5 RID: 31413
	public Gradient timeOfDayGradient;

	// Token: 0x04007AB6 RID: 31414
	public Gradient dayGradient;

	// Token: 0x04007AB7 RID: 31415
	public Gradient nightGradient;

	// Token: 0x04007AB8 RID: 31416
	public Gradient cloudDayGradient;

	// Token: 0x04007AB9 RID: 31417
	public Gradient cloudNightGradient;

	// Token: 0x04007ABA RID: 31418
	public Gradient bloodmoonGradient;

	// Token: 0x04007ABB RID: 31419
	public Color mainMenuColor;
}
