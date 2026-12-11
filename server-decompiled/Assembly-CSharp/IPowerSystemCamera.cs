using System;
using UnityEngine;

// Token: 0x020003DA RID: 986
public interface IPowerSystemCamera
{
	// Token: 0x06001DB7 RID: 7607
	void SetPitch(float pitch);

	// Token: 0x06001DB8 RID: 7608
	void SetYaw(float yaw);

	// Token: 0x06001DB9 RID: 7609
	float GetPitch();

	// Token: 0x06001DBA RID: 7610
	float GetYaw();

	// Token: 0x06001DBB RID: 7611
	Transform GetCameraTransform();

	// Token: 0x06001DBC RID: 7612
	void SetUserAccessing(int userAccessingId);

	// Token: 0x06001DBD RID: 7613
	bool HasCone();

	// Token: 0x06001DBE RID: 7614
	void SetConeColor(Color _color);

	// Token: 0x06001DBF RID: 7615
	Color GetOriginalConeColor();

	// Token: 0x06001DC0 RID: 7616
	void SetConeActive(bool _active);

	// Token: 0x06001DC1 RID: 7617
	bool GetConeActive();

	// Token: 0x06001DC2 RID: 7618
	bool HasLaser();

	// Token: 0x06001DC3 RID: 7619
	void SetLaserColor(Color _color);

	// Token: 0x06001DC4 RID: 7620
	Color GetOriginalLaserColor();

	// Token: 0x06001DC5 RID: 7621
	void SetLaserActive(bool _active);

	// Token: 0x06001DC6 RID: 7622
	bool GetLaserActive();
}
