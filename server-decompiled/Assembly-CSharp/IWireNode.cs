using System;
using UnityEngine;

// Token: 0x0200136F RID: 4975
public interface IWireNode
{
	// Token: 0x06009C92 RID: 40082
	Vector3 GetStartPosition();

	// Token: 0x06009C93 RID: 40083
	Vector3 GetStartPositionOffset();

	// Token: 0x06009C94 RID: 40084
	void SetStartPosition(Vector3 pos);

	// Token: 0x06009C95 RID: 40085
	void SetStartPositionOffset(Vector3 pos);

	// Token: 0x06009C96 RID: 40086
	Vector3 GetEndPosition();

	// Token: 0x06009C97 RID: 40087
	Vector3 GetEndPositionOffset();

	// Token: 0x06009C98 RID: 40088
	void SetEndPosition(Vector3 pos);

	// Token: 0x06009C99 RID: 40089
	void SetEndPositionOffset(Vector3 pos);

	// Token: 0x06009C9A RID: 40090
	void SetWireDip(float _dist);

	// Token: 0x06009C9B RID: 40091
	float GetWireDip();

	// Token: 0x06009C9C RID: 40092
	void SetWireRadius(float _radius);

	// Token: 0x06009C9D RID: 40093
	void SetWireCanHide(bool _canHide);

	// Token: 0x06009C9E RID: 40094
	void SetVisible(bool _visible);

	// Token: 0x06009C9F RID: 40095
	void Reset();

	// Token: 0x06009CA0 RID: 40096
	void BuildMesh();

	// Token: 0x06009CA1 RID: 40097
	void SetPulseColor(Color color);

	// Token: 0x06009CA2 RID: 40098
	void TogglePulse(bool isOn);

	// Token: 0x06009CA3 RID: 40099
	GameObject GetGameObject();

	// Token: 0x06009CA4 RID: 40100
	Bounds GetBounds();
}
