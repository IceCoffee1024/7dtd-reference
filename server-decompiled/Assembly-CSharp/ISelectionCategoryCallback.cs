using System;

// Token: 0x02000A7F RID: 2687
public interface ISelectionCategoryCallback
{
	// Token: 0x060050DB RID: 20699
	void OnSelectionCategoryVisibilityChanged(SelectionCategory _category, bool _visible);

	// Token: 0x060050DC RID: 20700
	void OnSelectionCategoryBoxAdded(SelectionBox _box);

	// Token: 0x060050DD RID: 20701
	void OnSelectionCategoryBoxRemoved(SelectionBox _box);

	// Token: 0x060050DE RID: 20702
	void OnSelectionCategoryCleared(SelectionCategory _category);
}
