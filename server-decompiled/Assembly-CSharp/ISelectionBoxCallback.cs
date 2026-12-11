using System;
using UnityEngine;

// Token: 0x02000A7E RID: 2686
public interface ISelectionBoxCallback
{
	// Token: 0x060050D2 RID: 20690
	bool OnSelectionBoxActivated(SelectionBox _box, bool _bActivated);

	// Token: 0x060050D3 RID: 20691
	void OnSelectionBoxMoved(SelectionBox _box, Vector3 _moveVector);

	// Token: 0x060050D4 RID: 20692
	void OnSelectionBoxSized(SelectionBox _box, int _dTop, int _dBottom, int _dNorth, int _dSouth, int _dEast, int _dWest);

	// Token: 0x060050D5 RID: 20693
	void OnSelectionBoxMirrored(Vector3i _axis);

	// Token: 0x060050D6 RID: 20694
	bool OnSelectionBoxDelete(SelectionBox _box, bool _checkCanDeleteOnly);

	// Token: 0x060050D7 RID: 20695
	bool OnSelectionBoxIsAvailable(EnumSelectionBoxAvailabilities _criteria);

	// Token: 0x060050D8 RID: 20696
	void OnSelectionBoxShowProperties(bool _bVisible, GUIWindowManager _windowManager);

	// Token: 0x060050D9 RID: 20697
	void OnSelectionBoxRotated(SelectionBox _box);

	// Token: 0x060050DA RID: 20698
	void OnSelectionBoxUserDataChanged(SelectionBox _box);
}
