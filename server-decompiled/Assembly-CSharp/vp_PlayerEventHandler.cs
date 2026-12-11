using System;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x0200163F RID: 5695
[Preserve]
public class vp_PlayerEventHandler : vp_StateEventHandler
{
	// Token: 0x0600B249 RID: 45641 RVA: 0x0042AF7C File Offset: 0x0042917C
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void Awake()
	{
		base.Awake();
		base.BindStateToActivity(this.Run);
		base.BindStateToActivity(this.Walk);
		base.BindStateToActivity(this.Jump);
		base.BindStateToActivity(this.Crouch);
		base.BindStateToActivity(this.CrouchWalk);
		base.BindStateToActivity(this.CrouchRun);
		base.BindStateToActivity(this.Zoom);
		base.BindStateToActivity(this.Reload);
		base.BindStateToActivity(this.Dead);
		base.BindStateToActivity(this.Climb);
		base.BindStateToActivity(this.OutOfControl);
		base.BindStateToActivity(this.Driving);
		base.BindStateToActivityOnStart(this.Attack);
		this.SetWeapon.AutoDuration = 1f;
		this.Reload.AutoDuration = 1f;
		this.Zoom.MinDuration = 0.2f;
		this.Crouch.MinDuration = 0.1f;
		this.Jump.MinPause = 0f;
		this.SetWeapon.MinPause = 0.2f;
	}

	// Token: 0x040085AC RID: 34220
	public vp_Value<bool> IsFirstPerson;

	// Token: 0x040085AD RID: 34221
	public vp_Value<bool> IsLocal;

	// Token: 0x040085AE RID: 34222
	public vp_Value<bool> IsAI;

	// Token: 0x040085AF RID: 34223
	public vp_Value<float> Health;

	// Token: 0x040085B0 RID: 34224
	public vp_Value<float> MaxHealth;

	// Token: 0x040085B1 RID: 34225
	public vp_Value<Vector3> Position;

	// Token: 0x040085B2 RID: 34226
	public vp_Value<Vector2> Rotation;

	// Token: 0x040085B3 RID: 34227
	public vp_Value<float> BodyYaw;

	// Token: 0x040085B4 RID: 34228
	public vp_Value<Vector3> LookPoint;

	// Token: 0x040085B5 RID: 34229
	public vp_Value<Vector3> HeadLookDirection;

	// Token: 0x040085B6 RID: 34230
	public vp_Value<Vector3> AimDirection;

	// Token: 0x040085B7 RID: 34231
	public vp_Value<Vector3> MotorThrottle;

	// Token: 0x040085B8 RID: 34232
	public vp_Value<bool> MotorJumpDone;

	// Token: 0x040085B9 RID: 34233
	public vp_Value<Vector2> InputMoveVector;

	// Token: 0x040085BA RID: 34234
	public vp_Value<float> InputClimbVector;

	// Token: 0x040085BB RID: 34235
	public vp_Activity Dead;

	// Token: 0x040085BC RID: 34236
	public vp_Activity Run;

	// Token: 0x040085BD RID: 34237
	public vp_Activity Walk;

	// Token: 0x040085BE RID: 34238
	public vp_Activity Jump;

	// Token: 0x040085BF RID: 34239
	public vp_Activity Crouch;

	// Token: 0x040085C0 RID: 34240
	public vp_Activity CrouchWalk;

	// Token: 0x040085C1 RID: 34241
	public vp_Activity CrouchRun;

	// Token: 0x040085C2 RID: 34242
	public vp_Activity Zoom;

	// Token: 0x040085C3 RID: 34243
	public vp_Activity Attack;

	// Token: 0x040085C4 RID: 34244
	public vp_Activity Reload;

	// Token: 0x040085C5 RID: 34245
	public vp_Activity Climb;

	// Token: 0x040085C6 RID: 34246
	public vp_Activity Interact;

	// Token: 0x040085C7 RID: 34247
	public vp_Activity<int> SetWeapon;

	// Token: 0x040085C8 RID: 34248
	public vp_Activity OutOfControl;

	// Token: 0x040085C9 RID: 34249
	public vp_Activity Driving;

	// Token: 0x040085CA RID: 34250
	public vp_Value<bool> CameraRelativeMovement3P;

	// Token: 0x040085CB RID: 34251
	public vp_Value<Transform> CameraTransform;

	// Token: 0x040085CC RID: 34252
	public vp_Message<int> Wield;

	// Token: 0x040085CD RID: 34253
	public vp_Message Unwield;

	// Token: 0x040085CE RID: 34254
	public vp_Attempt Fire;

	// Token: 0x040085CF RID: 34255
	public vp_Message DryFire;

	// Token: 0x040085D0 RID: 34256
	public vp_Attempt SetPrevWeapon;

	// Token: 0x040085D1 RID: 34257
	public vp_Attempt SetNextWeapon;

	// Token: 0x040085D2 RID: 34258
	public vp_Attempt<string> SetWeaponByName;

	// Token: 0x040085D3 RID: 34259
	[Obsolete("Please use the 'CurrentWeaponIndex' vp_Value instead.")]
	public vp_Value<int> CurrentWeaponID;

	// Token: 0x040085D4 RID: 34260
	public vp_Value<int> CurrentWeaponIndex;

	// Token: 0x040085D5 RID: 34261
	public vp_Value<string> CurrentWeaponName;

	// Token: 0x040085D6 RID: 34262
	public vp_Value<bool> CurrentWeaponWielded;

	// Token: 0x040085D7 RID: 34263
	public vp_Attempt AutoReload;

	// Token: 0x040085D8 RID: 34264
	public vp_Value<float> CurrentWeaponReloadDuration;

	// Token: 0x040085D9 RID: 34265
	public vp_Message<string, int> GetItemCount;

	// Token: 0x040085DA RID: 34266
	public vp_Attempt RefillCurrentWeapon;

	// Token: 0x040085DB RID: 34267
	public vp_Value<int> CurrentWeaponAmmoCount;

	// Token: 0x040085DC RID: 34268
	public vp_Value<int> CurrentWeaponMaxAmmoCount;

	// Token: 0x040085DD RID: 34269
	public vp_Value<int> CurrentWeaponClipCount;

	// Token: 0x040085DE RID: 34270
	public vp_Value<int> CurrentWeaponType;

	// Token: 0x040085DF RID: 34271
	public vp_Value<int> CurrentWeaponGrip;

	// Token: 0x040085E0 RID: 34272
	public vp_Attempt<object> AddItem;

	// Token: 0x040085E1 RID: 34273
	public vp_Attempt<object> RemoveItem;

	// Token: 0x040085E2 RID: 34274
	public vp_Attempt DepleteAmmo;

	// Token: 0x040085E3 RID: 34275
	public vp_Message<Vector3> Move;

	// Token: 0x040085E4 RID: 34276
	public vp_Value<Vector3> Velocity;

	// Token: 0x040085E5 RID: 34277
	public vp_Value<float> SlopeLimit;

	// Token: 0x040085E6 RID: 34278
	public vp_Value<float> StepOffset;

	// Token: 0x040085E7 RID: 34279
	public vp_Value<float> Radius;

	// Token: 0x040085E8 RID: 34280
	public vp_Value<float> Height;

	// Token: 0x040085E9 RID: 34281
	public vp_Value<float> FallSpeed;

	// Token: 0x040085EA RID: 34282
	public vp_Message<float> FallImpact;

	// Token: 0x040085EB RID: 34283
	public vp_Message<float> FallImpact2;

	// Token: 0x040085EC RID: 34284
	public vp_Message<float> HeadImpact;

	// Token: 0x040085ED RID: 34285
	public vp_Message<Vector3> ForceImpact;

	// Token: 0x040085EE RID: 34286
	public vp_Message Stop;

	// Token: 0x040085EF RID: 34287
	public vp_Value<Transform> Platform;

	// Token: 0x040085F0 RID: 34288
	public vp_Value<Texture> GroundTexture;

	// Token: 0x040085F1 RID: 34289
	public vp_Value<vp_SurfaceIdentifier> SurfaceType;
}
