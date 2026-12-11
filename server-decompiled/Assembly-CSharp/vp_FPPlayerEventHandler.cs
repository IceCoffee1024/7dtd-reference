using System;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02001635 RID: 5685
[Preserve]
public class vp_FPPlayerEventHandler : vp_PlayerEventHandler
{
	// Token: 0x04008493 RID: 33939
	public vp_Message<vp_DamageInfo> HUDDamageFlash;

	// Token: 0x04008494 RID: 33940
	public vp_Message<string> HUDText;

	// Token: 0x04008495 RID: 33941
	public vp_Value<Texture> Crosshair;

	// Token: 0x04008496 RID: 33942
	public vp_Value<Texture2D> CurrentAmmoIcon;

	// Token: 0x04008497 RID: 33943
	public vp_Value<Vector2> InputSmoothLook;

	// Token: 0x04008498 RID: 33944
	public vp_Value<Vector2> InputRawLook;

	// Token: 0x04008499 RID: 33945
	public vp_Message<string, bool> InputGetButton;

	// Token: 0x0400849A RID: 33946
	public vp_Message<string, bool> InputGetButtonUp;

	// Token: 0x0400849B RID: 33947
	public vp_Message<string, bool> InputGetButtonDown;

	// Token: 0x0400849C RID: 33948
	public vp_Value<bool> InputAllowGameplay;

	// Token: 0x0400849D RID: 33949
	public vp_Value<bool> Pause;

	// Token: 0x0400849E RID: 33950
	public vp_Value<Vector3> CameraLookDirection;

	// Token: 0x0400849F RID: 33951
	public vp_Message CameraToggle3rdPerson;

	// Token: 0x040084A0 RID: 33952
	public vp_Message<float> CameraGroundStomp;

	// Token: 0x040084A1 RID: 33953
	public vp_Message<float> CameraBombShake;

	// Token: 0x040084A2 RID: 33954
	public vp_Value<Vector3> CameraEarthQuakeForce;

	// Token: 0x040084A3 RID: 33955
	public vp_Activity<Vector3> CameraEarthQuake;

	// Token: 0x040084A4 RID: 33956
	public vp_Value<vp_Interactable> Interactable;

	// Token: 0x040084A5 RID: 33957
	public vp_Value<bool> CanInteract;

	// Token: 0x040084A6 RID: 33958
	public vp_Value<string> CurrentWeaponClipType;

	// Token: 0x040084A7 RID: 33959
	public vp_Attempt<object> AddAmmo;

	// Token: 0x040084A8 RID: 33960
	public vp_Attempt RemoveClip;
}
