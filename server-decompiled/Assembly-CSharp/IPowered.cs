using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000C8D RID: 3213
public interface IPowered
{
	// Token: 0x0600619B RID: 24987
	Vector3i GetParent();

	// Token: 0x0600619C RID: 24988
	PowerItem GetPowerItem();

	// Token: 0x0600619D RID: 24989
	void DrawWires();

	// Token: 0x0600619E RID: 24990
	void RemoveWires();

	// Token: 0x0600619F RID: 24991
	void MarkWireDirty();

	// Token: 0x060061A0 RID: 24992
	void MarkChanged();

	// Token: 0x060061A1 RID: 24993
	void AddWireData(Vector3i child);

	// Token: 0x060061A2 RID: 24994
	Vector3 GetWireOffset();

	// Token: 0x060061A3 RID: 24995
	int GetRequiredPower();

	// Token: 0x060061A4 RID: 24996
	bool CanHaveParent(IPowered newParent);

	// Token: 0x060061A5 RID: 24997
	void SetParentWithWireTool(IPowered parent, int entityID);

	// Token: 0x060061A6 RID: 24998
	void RemoveParentWithWiringTool(int wiringEntityID);

	// Token: 0x060061A7 RID: 24999
	void SetWireData(List<Vector3i> wireChildren);

	// Token: 0x060061A8 RID: 25000
	void SendWireData();

	// Token: 0x060061A9 RID: 25001
	void CreateWireDataFromPowerItem();
}
