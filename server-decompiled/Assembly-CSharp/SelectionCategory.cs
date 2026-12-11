using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000A80 RID: 2688
public class SelectionCategory
{
	// Token: 0x060050DF RID: 20703 RVA: 0x001F0BDC File Offset: 0x001EEDDC
	public SelectionCategory(string _name, Transform _transform, Color _colActive, Color _colInactive, Color _colFaceSelected, bool _bCollider, string _tag, ISelectionBoxCallback _boxCallbacks, int _layer = 0)
	{
		this.name = _name;
		this.LocalizedName = Localization.Get("selectionCategory" + this.name, false, null);
		this.transform = _transform;
		this.colActive = _colActive;
		this.colInactive = _colInactive;
		this.colFaceSelected = _colFaceSelected;
		this.bCollider = _bCollider;
		this.tag = _tag;
		this.BoxCallbacks = _boxCallbacks;
		this.layer = _layer;
	}

	// Token: 0x060050E0 RID: 20704 RVA: 0x001F0C5C File Offset: 0x001EEE5C
	public void SetCallback(ISelectionBoxCallback _callback)
	{
		this.BoxCallbacks = _callback;
	}

	// Token: 0x060050E1 RID: 20705 RVA: 0x001F0C65 File Offset: 0x001EEE65
	public bool IsVisible()
	{
		return this.transform.gameObject.activeSelf;
	}

	// Token: 0x060050E2 RID: 20706 RVA: 0x001F0C78 File Offset: 0x001EEE78
	public void SetVisible(bool _bVisible)
	{
		this.transform.gameObject.SetActive(_bVisible);
		ISelectionCategoryCallback categoryCallbacks = this.CategoryCallbacks;
		if (categoryCallbacks != null)
		{
			categoryCallbacks.OnSelectionCategoryVisibilityChanged(this, _bVisible);
		}
		if (!_bVisible)
		{
			SelectionBox selection = SelectionBoxManager.Instance.Selection;
			if (((selection != null) ? selection.Category : null) == this)
			{
				SelectionBoxManager.Instance.Deactivate();
			}
		}
	}

	// Token: 0x060050E3 RID: 20707 RVA: 0x001F0CD0 File Offset: 0x001EEED0
	public void SetCaptionVisibility(bool _visible)
	{
		foreach (KeyValuePair<string, SelectionBox> keyValuePair in this.boxes)
		{
			keyValuePair.Value.SetCaptionVisibility(_visible);
		}
	}

	// Token: 0x060050E4 RID: 20708 RVA: 0x001F0D2C File Offset: 0x001EEF2C
	public void Clear()
	{
		foreach (KeyValuePair<string, SelectionBox> keyValuePair in this.boxes)
		{
			global::UnityEngine.Object.Destroy(keyValuePair.Value.gameObject);
		}
		this.boxes.Clear();
		ISelectionCategoryCallback categoryCallbacks = this.CategoryCallbacks;
		if (categoryCallbacks == null)
		{
			return;
		}
		categoryCallbacks.OnSelectionCategoryCleared(this);
	}

	// Token: 0x060050E5 RID: 20709 RVA: 0x001F0DA8 File Offset: 0x001EEFA8
	public SelectionBox AddBox(string _name, Vector3i _pos, Vector3i _size, bool _bDrawDirection = false, bool _bAlwaysDrawDirection = false)
	{
		SelectionBox selectionBox;
		if (this.boxes.TryGetValue(_name, out selectionBox))
		{
			this.RemoveBox(_name);
		}
		Transform transform = new GameObject().transform;
		transform.parent = this.transform;
		SelectionBox selectionBox2 = transform.gameObject.AddComponent<SelectionBox>();
		selectionBox2.name = _name;
		selectionBox2.SetOwner(this);
		selectionBox2.SetAllFacesColor(this.colInactive, true);
		selectionBox2.bDrawDirection = _bDrawDirection;
		selectionBox2.bAlwaysDrawDirection = _bAlwaysDrawDirection;
		selectionBox2.SetPositionAndSize(_pos, _size);
		if (this.bCollider)
		{
			selectionBox2.EnableCollider(this.tag, this.layer);
		}
		this.boxes[_name] = selectionBox2;
		ISelectionCategoryCallback categoryCallbacks = this.CategoryCallbacks;
		if (categoryCallbacks != null)
		{
			categoryCallbacks.OnSelectionCategoryBoxAdded(selectionBox2);
		}
		return selectionBox2;
	}

	// Token: 0x060050E6 RID: 20710 RVA: 0x001F0E5C File Offset: 0x001EF05C
	public SelectionBox GetBox(string _name)
	{
		SelectionBox selectionBox;
		this.boxes.TryGetValue(_name, out selectionBox);
		return selectionBox;
	}

	// Token: 0x060050E7 RID: 20711 RVA: 0x001F0E79 File Offset: 0x001EF079
	public bool TryGetBox(string _name, out SelectionBox _box)
	{
		return this.boxes.TryGetValue(_name, out _box);
	}

	// Token: 0x060050E8 RID: 20712 RVA: 0x001F0E88 File Offset: 0x001EF088
	public void RenameBox(SelectionBox _box, string _newName)
	{
		if (_box.name.Equals(_newName))
		{
			return;
		}
		string text = _box.name;
		_box.name = _newName;
		this.boxes[_newName] = _box;
		this.boxes.Remove(text);
	}

	// Token: 0x060050E9 RID: 20713 RVA: 0x001F0ECC File Offset: 0x001EF0CC
	public void RemoveBox(SelectionBox _box)
	{
		if (SelectionBoxManager.Instance.Selection == _box)
		{
			SelectionBoxManager.Instance.Deactivate();
		}
		ISelectionCategoryCallback categoryCallbacks = this.CategoryCallbacks;
		if (categoryCallbacks != null)
		{
			categoryCallbacks.OnSelectionCategoryBoxRemoved(_box);
		}
		global::UnityEngine.Object.Destroy(_box.gameObject);
		this.boxes.Remove(_box.name);
	}

	// Token: 0x060050EA RID: 20714 RVA: 0x001F0F24 File Offset: 0x001EF124
	public void RemoveBox(string _name)
	{
		SelectionBox selectionBox;
		if (!this.boxes.TryGetValue(_name, out selectionBox))
		{
			return;
		}
		this.RemoveBox(selectionBox);
	}

	// Token: 0x060050EB RID: 20715 RVA: 0x001F0F49 File Offset: 0x001EF149
	public override string ToString()
	{
		return "Cat " + this.name;
	}

	// Token: 0x04003E57 RID: 15959
	public readonly string name;

	// Token: 0x04003E58 RID: 15960
	public readonly string LocalizedName;

	// Token: 0x04003E59 RID: 15961
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly Transform transform;

	// Token: 0x04003E5A RID: 15962
	public readonly Color colActive;

	// Token: 0x04003E5B RID: 15963
	public readonly Color colInactive;

	// Token: 0x04003E5C RID: 15964
	public readonly Color colFaceSelected;

	// Token: 0x04003E5D RID: 15965
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly bool bCollider;

	// Token: 0x04003E5E RID: 15966
	public readonly string tag;

	// Token: 0x04003E5F RID: 15967
	public ISelectionBoxCallback BoxCallbacks;

	// Token: 0x04003E60 RID: 15968
	public ISelectionCategoryCallback CategoryCallbacks;

	// Token: 0x04003E61 RID: 15969
	public Action CheckKeysCallback;

	// Token: 0x04003E62 RID: 15970
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly int layer;

	// Token: 0x04003E63 RID: 15971
	public readonly Dictionary<string, SelectionBox> boxes = new Dictionary<string, SelectionBox>();
}
