using System;
using UnityEngine;

// Token: 0x020012A7 RID: 4775
public class MovementInput
{
	// Token: 0x06009781 RID: 38785 RVA: 0x003929B5 File Offset: 0x00390BB5
	public bool IsMoving()
	{
		return Mathf.Abs(this.moveStrafe) > 0.05f || Mathf.Abs(this.moveForward) > 0.05f;
	}

	// Token: 0x06009782 RID: 38786 RVA: 0x003929E0 File Offset: 0x00390BE0
	public void Clear()
	{
		this.moveStrafe = 0f;
		this.moveForward = 0f;
		this.rotation = Vector3.zero;
		this.cameraRotation = Vector3.zero;
		this.jump = false;
		this.sneak = false;
		this.useItemOnBackAction = false;
		this.down = false;
		this.downToggle = false;
	}

	// Token: 0x06009783 RID: 38787 RVA: 0x00392A3C File Offset: 0x00390C3C
	public void Copy(MovementInput _other)
	{
		_other.moveStrafe = this.moveStrafe;
		_other.moveForward = this.moveForward;
		_other.rotation = this.rotation;
		_other.cameraRotation = this.cameraRotation;
		_other.cameraDistance = this.cameraDistance;
		_other.running = this.running;
		_other.jump = this.jump;
		_other.sneak = this.sneak;
		_other.useItemOnBackAction = this.useItemOnBackAction;
		_other.down = this.down;
		_other.downToggle = this.downToggle;
		_other.bDetachedCameraMove = this.bDetachedCameraMove;
		_other.bCameraPositionLocked = this.bCameraPositionLocked;
	}

	// Token: 0x06009784 RID: 38788 RVA: 0x00392AE8 File Offset: 0x00390CE8
	public bool Equals(MovementInput _other)
	{
		return this.moveStrafe == _other.moveStrafe && this.moveForward == _other.moveForward && this.rotation.Equals(_other.rotation) && this.cameraRotation.Equals(_other.cameraRotation) && this.jump == _other.jump && this.sneak == _other.sneak && this.down == _other.down && this.downToggle == _other.downToggle && this.useItemOnBackAction == _other.useItemOnBackAction && this.running == _other.running;
	}

	// Token: 0x0400716D RID: 29037
	public float moveStrafe;

	// Token: 0x0400716E RID: 29038
	public float moveForward;

	// Token: 0x0400716F RID: 29039
	public Vector3 rotation;

	// Token: 0x04007170 RID: 29040
	public Vector3 cameraRotation;

	// Token: 0x04007171 RID: 29041
	public float cameraDistance;

	// Token: 0x04007172 RID: 29042
	public bool running;

	// Token: 0x04007173 RID: 29043
	public bool jump;

	// Token: 0x04007174 RID: 29044
	public bool sneak;

	// Token: 0x04007175 RID: 29045
	public bool useItemOnBackAction;

	// Token: 0x04007176 RID: 29046
	public bool down;

	// Token: 0x04007177 RID: 29047
	public bool downToggle;

	// Token: 0x04007178 RID: 29048
	public bool bDetachedCameraMove;

	// Token: 0x04007179 RID: 29049
	public bool bCameraChange;

	// Token: 0x0400717A RID: 29050
	public bool bCameraPositionLocked;

	// Token: 0x0400717B RID: 29051
	public bool lastInputController;
}
