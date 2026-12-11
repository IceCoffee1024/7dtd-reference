using System;
using System.Collections.Generic;
using PrefabVolumes;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x020010DB RID: 4315
[Preserve]
public class XUiC_WoPropsPOIMarker : XUiController, ISelectionBoxCallback, ISelectionCategoryCallback
{
	// Token: 0x0600893B RID: 35131 RVA: 0x00349528 File Offset: 0x00347728
	public override void Init()
	{
		base.Init();
		XUiC_WoPropsPOIMarker.ID = base.WindowGroup.Id;
		XUiC_WoPropsPOIMarker.Instance = this;
		this.markerList = base.GetChildById("markers") as XUiC_PrefabMarkerList;
		if (this.markerList != null)
		{
			this.markerList.SelectionChanged += this.MarkerList_SelectionChanged;
		}
		this.startX = base.GetChildById("txtStartX") as XUiC_TextInput;
		if (this.startX != null)
		{
			this.startX.OnChangeHandler += delegate(XUiController _, string _text, bool _changeFromCode)
			{
				this.modifyStartPos(_text, _changeFromCode, 0);
			};
		}
		this.startY = base.GetChildById("txtStartY") as XUiC_TextInput;
		if (this.startY != null)
		{
			this.startY.OnChangeHandler += delegate(XUiController _, string _text, bool _changeFromCode)
			{
				this.modifyStartPos(_text, _changeFromCode, 1);
			};
		}
		this.startZ = base.GetChildById("txtStartZ") as XUiC_TextInput;
		if (this.startZ != null)
		{
			this.startZ.OnChangeHandler += delegate(XUiController _, string _text, bool _changeFromCode)
			{
				this.modifyStartPos(_text, _changeFromCode, 2);
			};
		}
		this.sizeX = base.GetChildById("txtSizeX") as XUiC_TextInput;
		if (this.sizeX != null)
		{
			this.sizeX.OnChangeHandler += delegate(XUiController _, string _text, bool _changeFromCode)
			{
				this.modifySize(_text, _changeFromCode, 0);
			};
		}
		this.sizeY = base.GetChildById("txtSizeY") as XUiC_TextInput;
		if (this.sizeY != null)
		{
			this.sizeY.OnChangeHandler += delegate(XUiController _, string _text, bool _changeFromCode)
			{
				this.modifySize(_text, _changeFromCode, 1);
			};
		}
		this.sizeZ = base.GetChildById("txtSizeZ") as XUiC_TextInput;
		if (this.sizeZ != null)
		{
			this.sizeZ.OnChangeHandler += delegate(XUiController _, string _text, bool _changeFromCode)
			{
				this.modifySize(_text, _changeFromCode, 2);
			};
		}
		this.rotations = base.GetChildById("txtMarkerRotations") as XUiC_ComboBoxInt;
		if (this.rotations != null)
		{
			this.rotations.OnValueChanged += this.Rotations_OnValueChanged;
		}
		this.partSpawnChance = base.GetChildById("cbxPartSpawnChance") as XUiC_ComboBoxFloat;
		if (this.partSpawnChance != null)
		{
			this.partSpawnChance.OnValueChanged += this.PartSpawnChance_OnValueChanged;
		}
		this.markerSize = base.GetChildById("cbxPOIMarkerSize") as XUiC_ComboBoxEnum<Marker.MarkerSize>;
		if (this.markerSize != null)
		{
			this.markerSize.OnValueChanged += this.MarkerSize_OnValueChanged;
		}
		this.markerType = base.GetChildById("cbxPOIMarkerType") as XUiC_ComboBoxEnum<Marker.MarkerTypes>;
		if (this.markerType != null)
		{
			this.markerType.OnValueChanged += this.MarkerType_OnValueChanged;
		}
		this.groupName = base.GetChildById("txtGroup") as XUiC_TextInput;
		if (this.groupName != null)
		{
			this.groupName.OnChangeHandler += this.GroupName_OnChangeHandler;
		}
		this.tags = base.GetChildById("txtTags") as XUiC_TextInput;
		if (this.tags != null)
		{
			this.tags.OnChangeHandler += this.Tags_OnChangeHandler;
		}
		XUiC_SimpleButton xuiC_SimpleButton = base.GetChildById("btnCreateMarker") as XUiC_SimpleButton;
		if (xuiC_SimpleButton != null)
		{
			xuiC_SimpleButton.OnPressed += this.BtnCreateMarker_OnPress;
		}
		XUiC_SimpleButton xuiC_SimpleButton2 = base.GetChildById("btnDeleteMarker") as XUiC_SimpleButton;
		if (xuiC_SimpleButton2 != null)
		{
			xuiC_SimpleButton2.OnPressed += this.BtnDeleteMarker_OnPress;
		}
		this.txtPoiMarkerPartName = base.GetChildById("txtPoiMarkerPartName") as XUiC_DropDown;
		if (this.txtPoiMarkerPartName != null)
		{
			foreach (PathAbstractions.AbstractedLocation abstractedLocation in PathAbstractions.PrefabsSearchPaths.GetAvailablePathsList(null, true, null))
			{
				if (abstractedLocation.RelativePath.EqualsCaseInsensitive("parts"))
				{
					this.txtPoiMarkerPartName.AllEntries.Add(abstractedLocation.Name);
				}
			}
			this.txtPoiMarkerPartName.UpdateFilteredList();
			this.txtPoiMarkerPartName.OnChangeHandler += this.txtPoiMarkerPartName_OnValueChanged;
		}
		if (SelectionBoxManager.Instance != null)
		{
			SelectionCategory categoryPOIMarker = SelectionBoxManager.Instance.CategoryPOIMarker;
			categoryPOIMarker.BoxCallbacks = this;
			categoryPOIMarker.CategoryCallbacks = this;
		}
	}

	// Token: 0x0600893C RID: 35132 RVA: 0x00349930 File Offset: 0x00347B30
	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnCreateMarker_OnPress(XUiController _sender, int _mouseButton)
	{
		this.spawnNewMarker();
	}

	// Token: 0x0600893D RID: 35133 RVA: 0x00349938 File Offset: 0x00347B38
	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnDeleteMarker_OnPress(XUiController _sender, int _mouseButton)
	{
		SelectionBox selectionBox;
		Marker marker;
		PrefabInstance prefabInstance;
		int num;
		if (!PrefabVolumeManager.TryGetSelectedVolume<Marker>(SelectionBoxManager.Instance.CategoryPOIMarker, out selectionBox, out marker, out prefabInstance, out num))
		{
			return;
		}
		PrefabVolumeManager.Instance.SelectionBoxDelete(PrefabVolumeAbs.EVolumeType.Marker, selectionBox, false);
	}

	// Token: 0x0600893E RID: 35134 RVA: 0x00349970 File Offset: 0x00347B70
	[PublicizedFrom(EAccessModifier.Private)]
	public void MarkerList_SelectionChanged(XUiC_List<XUiC_PrefabMarkerList.PrefabMarkerEntry> _list, XUiC_PrefabMarkerList.PrefabMarkerEntry _previousEntry, XUiC_PrefabMarkerList.PrefabMarkerEntry _newEntry)
	{
		if (this.ignoreSelectionChange || !this.windowGroup.isShowing)
		{
			return;
		}
		SelectionBox selectionBox = ((_newEntry != null) ? _newEntry.Box : null);
		if (selectionBox == null)
		{
			SelectionBox selection = SelectionBoxManager.Instance.Selection;
			if (((selection != null) ? selection.Category : null) == SelectionBoxManager.Instance.CategoryPOIMarker)
			{
				SelectionBoxManager.Instance.Deactivate();
				return;
			}
		}
		else if (!selectionBox.IsActive)
		{
			SelectionBoxManager.Instance.SetActive(selectionBox, true);
		}
	}

	// Token: 0x0600893F RID: 35135 RVA: 0x003499EC File Offset: 0x00347BEC
	[PublicizedFrom(EAccessModifier.Private)]
	public bool modifyCurrentMarker(Action<Marker> _modifyAction)
	{
		SelectionBox selectionBox;
		Marker marker;
		PrefabInstance prefabInstance;
		int num;
		if (!PrefabVolumeManager.TryGetSelectedVolume<Marker>(SelectionBoxManager.Instance.CategoryPOIMarker, out selectionBox, out marker, out prefabInstance, out num))
		{
			return false;
		}
		Marker marker2 = marker.CloneGeneric();
		_modifyAction(marker2);
		PrefabVolumeManager.Instance.UpdatePropertiesServer(prefabInstance.id, num, marker2);
		return true;
	}

	// Token: 0x06008940 RID: 35136 RVA: 0x00349A38 File Offset: 0x00347C38
	[PublicizedFrom(EAccessModifier.Private)]
	public void Tags_OnChangeHandler(XUiController _sender, string _text, bool _changeFromCode)
	{
		this.modifyCurrentMarker(delegate(Marker _volumeCopy)
		{
			_volumeCopy.Tags = FastTags<TagGroup.Poi>.Parse(_text);
		});
	}

	// Token: 0x06008941 RID: 35137 RVA: 0x00349A68 File Offset: 0x00347C68
	[PublicizedFrom(EAccessModifier.Private)]
	public void PartSpawnChance_OnValueChanged(XUiController _sender, double _oldValue, double _newValue)
	{
		this.modifyCurrentMarker(delegate(Marker _volumeCopy)
		{
			_volumeCopy.PartChanceToSpawn = (float)Mathf.RoundToInt((float)_newValue * 100f) / 100f;
		});
	}

	// Token: 0x06008942 RID: 35138 RVA: 0x00349A98 File Offset: 0x00347C98
	[PublicizedFrom(EAccessModifier.Private)]
	public void Rotations_OnValueChanged(XUiController _sender, long _oldValue, long _newValue)
	{
		this.modifyCurrentMarker(delegate(Marker _volumeCopy)
		{
			_volumeCopy.Rotations = (byte)_newValue;
		});
	}

	// Token: 0x06008943 RID: 35139 RVA: 0x00349AC8 File Offset: 0x00347CC8
	[PublicizedFrom(EAccessModifier.Private)]
	public void txtPoiMarkerPartName_OnValueChanged(XUiController _sender, string _text, bool _validInput, bool _changeFromCode)
	{
		if (_changeFromCode || !_validInput)
		{
			return;
		}
		this.modifyCurrentMarker(delegate(Marker _volumeCopy)
		{
			_volumeCopy.PartToSpawn = _text;
		});
	}

	// Token: 0x06008944 RID: 35140 RVA: 0x00349B00 File Offset: 0x00347D00
	[PublicizedFrom(EAccessModifier.Private)]
	public void GroupName_OnChangeHandler(XUiController _sender, string _text, bool _changeFromCode)
	{
		if (_changeFromCode)
		{
			return;
		}
		if (!this.modifyCurrentMarker(delegate(Marker _volumeCopy)
		{
			_volumeCopy.GroupName = _text;
		}))
		{
			return;
		}
		POIMarkerToolManager.UpdateAllColors();
		this.markerList.RefreshBindingsSelfAndChildren();
	}

	// Token: 0x06008945 RID: 35141 RVA: 0x00349B44 File Offset: 0x00347D44
	[PublicizedFrom(EAccessModifier.Private)]
	public void MarkerType_OnValueChanged(XUiController _sender, Marker.MarkerTypes _oldValue, Marker.MarkerTypes _newValue)
	{
		this.modifyCurrentMarker(delegate(Marker _volumeCopy)
		{
			_volumeCopy.MarkerType = _newValue;
			if (_volumeCopy.MarkerType == Marker.MarkerTypes.POISpawn)
			{
				Vector3i size = _volumeCopy.size;
				size.y = 0;
				_volumeCopy.size = size;
			}
		});
	}

	// Token: 0x06008946 RID: 35142 RVA: 0x00349B74 File Offset: 0x00347D74
	[PublicizedFrom(EAccessModifier.Private)]
	public void MarkerSize_OnValueChanged(XUiController _sender, Marker.MarkerSize _oldValue, Marker.MarkerSize _newValue)
	{
		if (_newValue == Marker.MarkerSize.Custom)
		{
			return;
		}
		this.modifyCurrentMarker(delegate(Marker _volumeCopy)
		{
			_volumeCopy.size = Marker.MarkerSizes[(int)_newValue];
		});
	}

	// Token: 0x06008947 RID: 35143 RVA: 0x00349BAC File Offset: 0x00347DAC
	[PublicizedFrom(EAccessModifier.Private)]
	public bool StartSize_ModifyVector(string _text, bool _changeFromCode, int _dimension, Vector3i _currentValue, out Vector3i _newValue)
	{
		_newValue = _currentValue;
		if (_text.Length == 0 || _changeFromCode)
		{
			return false;
		}
		int num;
		if (!StringParsers.TryParseSInt32(_text, out num))
		{
			return false;
		}
		switch (_dimension)
		{
		case 0:
			_newValue.x = num;
			break;
		case 1:
			_newValue.y = num;
			break;
		case 2:
			_newValue.z = num;
			break;
		default:
			throw new ArgumentOutOfRangeException("_dimension", _dimension, "_dimension must be between 0 and 2");
		}
		return true;
	}

	// Token: 0x06008948 RID: 35144 RVA: 0x00349C28 File Offset: 0x00347E28
	[PublicizedFrom(EAccessModifier.Private)]
	public void modifyStartPos(string _text, bool _changeFromCode, int _dimension)
	{
		SelectionBox selectionBox;
		Marker marker;
		PrefabInstance prefabInstance;
		int num;
		if (!PrefabVolumeManager.TryGetSelectedVolume<Marker>(SelectionBoxManager.Instance.CategoryPOIMarker, out selectionBox, out marker, out prefabInstance, out num))
		{
			return;
		}
		Vector3i vector3i;
		if (!this.StartSize_ModifyVector(_text, _changeFromCode, _dimension, marker.startPos, out vector3i))
		{
			return;
		}
		Marker marker2 = marker.CloneGeneric();
		marker2.startPos = vector3i;
		PrefabVolumeManager.Instance.UpdatePropertiesServer(prefabInstance.id, num, marker2);
	}

	// Token: 0x06008949 RID: 35145 RVA: 0x00349C88 File Offset: 0x00347E88
	[PublicizedFrom(EAccessModifier.Private)]
	public void modifySize(string _text, bool _changeFromCode, int _dimension)
	{
		SelectionBox selectionBox;
		Marker marker;
		PrefabInstance prefabInstance;
		int num;
		if (!PrefabVolumeManager.TryGetSelectedVolume<Marker>(SelectionBoxManager.Instance.CategoryPOIMarker, out selectionBox, out marker, out prefabInstance, out num))
		{
			return;
		}
		Vector3i vector3i;
		if (!this.StartSize_ModifyVector(_text, _changeFromCode, _dimension, marker.size, out vector3i))
		{
			return;
		}
		if (marker.MarkerType == Marker.MarkerTypes.POISpawn)
		{
			vector3i.y = 0;
			return;
		}
		Marker marker2 = marker.CloneGeneric();
		marker2.size = vector3i;
		PrefabVolumeManager.Instance.UpdatePropertiesServer(prefabInstance.id, num, marker2);
	}

	// Token: 0x0600894A RID: 35146 RVA: 0x00349CF8 File Offset: 0x00347EF8
	public override void Update(float _dt)
	{
		base.RefreshBindings();
		base.Update(_dt);
	}

	// Token: 0x0600894B RID: 35147 RVA: 0x00349D08 File Offset: 0x00347F08
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool GetBindingValueInternal(ref string _value, string _bindingName)
	{
		if (_bindingName == "iscustomsize")
		{
			_value = (this.markerSize != null && this.markerSize.Value == Marker.MarkerSize.Custom).ToString();
			return true;
		}
		if (_bindingName == "markertype")
		{
			_value = ((this.markerType != null) ? this.markerType.Value.ToStringCached<Marker.MarkerTypes>() : "None");
			return true;
		}
		if (!(_bindingName == "markersize"))
		{
			return base.GetBindingValueInternal(ref _value, _bindingName);
		}
		_value = ((this.markerSize != null) ? this.markerSize.Value.ToStringCached<Marker.MarkerSize>() : "One");
		return true;
	}

	// Token: 0x0600894C RID: 35148 RVA: 0x00349DB1 File Offset: 0x00347FB1
	public override void OnOpen()
	{
		this.ignoreSelectionChange = true;
		base.OnOpen();
		this.ignoreSelectionChange = false;
		this.updateValues();
		base.RefreshBindings();
	}

	// Token: 0x0600894D RID: 35149 RVA: 0x00349DD4 File Offset: 0x00347FD4
	[PublicizedFrom(EAccessModifier.Private)]
	public void updateValues()
	{
		SelectionBox selectionBox;
		Marker marker;
		PrefabInstance prefabInstance;
		int num;
		PrefabVolumeManager.TryGetSelectedVolume<Marker>(SelectionBoxManager.Instance.CategoryPOIMarker, out selectionBox, out marker, out prefabInstance, out num);
		XUiC_TextInput xuiC_TextInput = this.startX;
		string text;
		if (marker == null)
		{
			text = null;
		}
		else
		{
			Vector3i vector3i = marker.startPos;
			text = vector3i.x.ToString();
		}
		xuiC_TextInput.Text = text ?? "";
		XUiC_TextInput xuiC_TextInput2 = this.startY;
		string text2;
		if (marker == null)
		{
			text2 = null;
		}
		else
		{
			Vector3i vector3i = marker.startPos;
			text2 = vector3i.y.ToString();
		}
		xuiC_TextInput2.Text = text2 ?? "";
		XUiC_TextInput xuiC_TextInput3 = this.startZ;
		string text3;
		if (marker == null)
		{
			text3 = null;
		}
		else
		{
			Vector3i vector3i = marker.startPos;
			text3 = vector3i.z.ToString();
		}
		xuiC_TextInput3.Text = text3 ?? "";
		if (this.markerSize != null)
		{
			if (marker != null && Marker.MarkerSizes.Contains(marker.size))
			{
				this.markerSize.Value = (Marker.MarkerSize)Marker.MarkerSizes.IndexOf(marker.size);
			}
			else
			{
				this.markerSize.Value = Marker.MarkerSize.Custom;
			}
		}
		if (this.sizeX != null)
		{
			XUiC_TextInput xuiC_TextInput4 = this.sizeX;
			string text4;
			if (marker == null)
			{
				text4 = null;
			}
			else
			{
				Vector3i vector3i = marker.size;
				text4 = vector3i.x.ToString();
			}
			xuiC_TextInput4.Text = text4 ?? "";
		}
		if (this.sizeY != null)
		{
			XUiC_TextInput xuiC_TextInput5 = this.sizeY;
			string text5;
			if (marker == null)
			{
				text5 = null;
			}
			else
			{
				Vector3i vector3i = marker.size;
				text5 = vector3i.y.ToString();
			}
			xuiC_TextInput5.Text = text5 ?? "";
		}
		if (this.sizeZ != null)
		{
			XUiC_TextInput xuiC_TextInput6 = this.sizeZ;
			string text6;
			if (marker == null)
			{
				text6 = null;
			}
			else
			{
				Vector3i vector3i = marker.size;
				text6 = vector3i.z.ToString();
			}
			xuiC_TextInput6.Text = text6 ?? "";
		}
		if (this.markerType != null)
		{
			this.markerType.Value = ((marker != null) ? marker.MarkerType : Marker.MarkerTypes.None);
		}
		if (this.groupName != null)
		{
			this.groupName.Text = ((marker != null) ? marker.GroupName : null) ?? "";
		}
		if (this.tags != null)
		{
			this.tags.Text = ((marker != null) ? marker.Tags.ToString() : null) ?? "";
		}
		if (this.txtPoiMarkerPartName != null)
		{
			this.txtPoiMarkerPartName.Text = ((marker != null) ? marker.PartToSpawn : null) ?? "";
		}
		if (this.rotations != null)
		{
			this.rotations.Value = (long)((ulong)((marker != null) ? marker.Rotations : 0));
		}
		if (this.partSpawnChance != null)
		{
			this.partSpawnChance.Value = (double)((float)Mathf.RoundToInt(((marker != null) ? marker.PartChanceToSpawn : 0f) * 100f) / 100f);
		}
		if (this.markerList != null && marker != null)
		{
			this.markerList.SelectByMarker(marker);
		}
	}

	// Token: 0x0600894E RID: 35150 RVA: 0x0034A080 File Offset: 0x00348280
	public void CheckSpecialKeys(Event _ev, PlayerActionsLocal _playerActions)
	{
		if ((_ev.modifiers & EventModifiers.Control) != EventModifiers.None && (_ev.modifiers & EventModifiers.Shift) != EventModifiers.None && _ev.keyCode == KeyCode.Return)
		{
			this.spawnNewMarker();
			_ev.Use();
		}
		if ((_ev.modifiers & EventModifiers.Control) != EventModifiers.None && (_ev.modifiers & EventModifiers.Shift) != EventModifiers.None && _ev.keyCode == KeyCode.A)
		{
			_ev.Use();
			if (PrefabEditModeManager.Instance.VoxelPrefab != null)
			{
				foreach (KeyValuePair<string, SelectionBox> keyValuePair in SelectionBoxManager.Instance.CategoryPOIMarker.boxes)
				{
					string text;
					SelectionBox selectionBox;
					keyValuePair.Deconstruct(out text, out selectionBox);
					SelectionBox selectionBox2 = selectionBox;
					Marker marker = selectionBox2.UserData as Marker;
					if (marker != null && marker.MarkerType == Marker.MarkerTypes.POISpawn)
					{
						POIMarkerToolManager.DisplayPrefabPreviewForMarker(selectionBox2);
					}
				}
			}
		}
	}

	// Token: 0x0600894F RID: 35151 RVA: 0x0034A164 File Offset: 0x00348364
	[PublicizedFrom(EAccessModifier.Private)]
	public void spawnNewMarker()
	{
		Vector3 raycastHitPoint = XUiC_LevelTools3Window.getRaycastHitPoint(1000f, 0f);
		if (raycastHitPoint.Equals(Vector3.zero))
		{
			return;
		}
		Vector3i vector3i = new Vector3i(1, 1, 1);
		Vector3i vector3i2 = World.worldToBlockPos(raycastHitPoint) - new Vector3i(vector3i.x / 2, 0, vector3i.z / 2);
		PrefabVolumeManager.Instance.AddVolumeServer(PrefabVolumeAbs.EVolumeType.Marker, vector3i2, vector3i);
	}

	// Token: 0x06008950 RID: 35152 RVA: 0x0034A1C9 File Offset: 0x003483C9
	public override void Cleanup()
	{
		base.Cleanup();
		if (SelectionBoxManager.Instance != null)
		{
			SelectionCategory categoryPOIMarker = SelectionBoxManager.Instance.CategoryPOIMarker;
			categoryPOIMarker.BoxCallbacks = null;
			categoryPOIMarker.CategoryCallbacks = null;
		}
		POIMarkerToolManager.CleanUp();
		XUiC_WoPropsPOIMarker.Instance = null;
	}

	// Token: 0x06008951 RID: 35153 RVA: 0x0034A200 File Offset: 0x00348400
	public bool OnSelectionBoxActivated(SelectionBox _box, bool _bActivated)
	{
		this.updateValues();
		POIMarkerToolManager.SelectionChanged(_bActivated ? _box : null);
		return true;
	}

	// Token: 0x06008952 RID: 35154 RVA: 0x0034A215 File Offset: 0x00348415
	public void OnSelectionBoxMoved(SelectionBox _box, Vector3 _moveVector)
	{
		PrefabVolumeManager.Instance.SelectionBoxMoved(PrefabVolumeAbs.EVolumeType.Marker, _box, _moveVector);
		POIMarkerToolManager.UpdateAllColors();
	}

	// Token: 0x06008953 RID: 35155 RVA: 0x0034A22C File Offset: 0x0034842C
	public void OnSelectionBoxSized(SelectionBox _box, int _dTop, int _dBottom, int _dNorth, int _dSouth, int _dEast, int _dWest)
	{
		SelectionBox selectionBox;
		Marker marker;
		PrefabInstance prefabInstance;
		int num;
		if (!PrefabVolumeManager.TryGetSelectedVolume<Marker>(SelectionBoxManager.Instance.CategoryPOIMarker, out selectionBox, out marker, out prefabInstance, out num))
		{
			return;
		}
		if (marker.MarkerType == Marker.MarkerTypes.PartSpawn)
		{
			return;
		}
		if (marker.MarkerType == Marker.MarkerTypes.POISpawn)
		{
			_dTop = 0;
			_dBottom = 0;
		}
		PrefabVolumeManager.Instance.SelectionBoxSized(PrefabVolumeAbs.EVolumeType.Marker, _box, _dTop, _dBottom, _dNorth, _dSouth, _dEast, _dWest);
		POIMarkerToolManager.UpdateAllColors();
	}

	// Token: 0x06008954 RID: 35156 RVA: 0x0034A287 File Offset: 0x00348487
	public void OnSelectionBoxMirrored(Vector3i _axis)
	{
		POIMarkerToolManager.UpdateAllColors();
	}

	// Token: 0x06008955 RID: 35157 RVA: 0x0034A28E File Offset: 0x0034848E
	public bool OnSelectionBoxDelete(SelectionBox _box, bool _checkCanDeleteOnly)
	{
		return PrefabVolumeManager.Instance.SelectionBoxDelete(PrefabVolumeAbs.EVolumeType.Marker, _box, _checkCanDeleteOnly);
	}

	// Token: 0x06008956 RID: 35158 RVA: 0x0033EECD File Offset: 0x0033D0CD
	public bool OnSelectionBoxIsAvailable(EnumSelectionBoxAvailabilities _criteria)
	{
		return _criteria == EnumSelectionBoxAvailabilities.CanShowProperties || _criteria == EnumSelectionBoxAvailabilities.CanResize;
	}

	// Token: 0x06008957 RID: 35159 RVA: 0x0034A29D File Offset: 0x0034849D
	public void OnSelectionBoxShowProperties(bool _bVisible, GUIWindowManager _windowManager)
	{
		_windowManager.SwitchVisible(this.windowGroup, true);
	}

	// Token: 0x06008958 RID: 35160 RVA: 0x0034A2AC File Offset: 0x003484AC
	public void OnSelectionBoxRotated(SelectionBox _box)
	{
		this.modifyCurrentMarker(delegate(Marker _volumeCopy)
		{
			_volumeCopy.Rotations = (_volumeCopy.Rotations + 1) % 4;
		});
	}

	// Token: 0x06008959 RID: 35161 RVA: 0x0034A2D4 File Offset: 0x003484D4
	public void OnSelectionBoxUserDataChanged(SelectionBox _box)
	{
		POIMarkerToolManager.RegisterPoiMarker(_box);
		POIMarkerToolManager.UpdateAllColors();
		this.ignoreSelectionChange = true;
		this.markerList.RebuildList(false);
		this.ignoreSelectionChange = false;
		this.updatePartSpawnerSize(_box);
		this.updateValues();
	}

	// Token: 0x0600895A RID: 35162 RVA: 0x0034A308 File Offset: 0x00348508
	[PublicizedFrom(EAccessModifier.Private)]
	public void updatePartSpawnerSize(SelectionBox _selBox)
	{
		Marker marker = _selBox.UserData as Marker;
		if (marker == null)
		{
			return;
		}
		if (marker.MarkerType != Marker.MarkerTypes.PartSpawn)
		{
			return;
		}
		if (string.IsNullOrEmpty(marker.PartToSpawn))
		{
			return;
		}
		PrefabData prefabData;
		if (!POIMarkerToolManager.AllPrefabData.TryGetValue(marker.PartToSpawn, out prefabData))
		{
			Log.Error("Part '" + marker.PartToSpawn + "' not found!");
			return;
		}
		Vector3i size;
		if ((prefabData.rotationToFaceNorth + marker.Rotations) % 2 == 1)
		{
			size = new Vector3i(prefabData.size.z, prefabData.size.y, prefabData.size.x);
		}
		else
		{
			size = prefabData.size;
		}
		int num;
		PrefabInstance prefabInstance;
		if (marker.size == size || !PrefabVolumeManager.GetPrefabIdAndVolumeId(_selBox.name, out num, out prefabInstance))
		{
			return;
		}
		Marker marker2 = marker.CloneGeneric();
		marker2.size = size;
		PrefabVolumeManager.Instance.UpdatePropertiesServer(prefabInstance.id, num, marker2);
	}

	// Token: 0x0600895B RID: 35163 RVA: 0x0034A287 File Offset: 0x00348487
	public void OnSelectionCategoryVisibilityChanged(SelectionCategory _category, bool _visible)
	{
		POIMarkerToolManager.UpdateAllColors();
	}

	// Token: 0x0600895C RID: 35164 RVA: 0x0034A3F3 File Offset: 0x003485F3
	public void OnSelectionCategoryBoxAdded(SelectionBox _box)
	{
		POIMarkerToolManager.RegisterPoiMarker(_box);
		this.ignoreSelectionChange = true;
		this.markerList.RebuildList(false);
		this.ignoreSelectionChange = false;
	}

	// Token: 0x0600895D RID: 35165 RVA: 0x0034A415 File Offset: 0x00348615
	public void OnSelectionCategoryBoxRemoved(SelectionBox _box)
	{
		POIMarkerToolManager.UnRegisterPoiMarker(_box);
		this.ignoreSelectionChange = true;
		this.markerList.RebuildList(false);
		this.ignoreSelectionChange = false;
	}

	// Token: 0x0600895E RID: 35166 RVA: 0x000027FC File Offset: 0x000009FC
	public void OnSelectionCategoryCleared(SelectionCategory _category)
	{
	}

	// Token: 0x04006643 RID: 26179
	public static string ID = "";

	// Token: 0x04006644 RID: 26180
	public static XUiC_WoPropsPOIMarker Instance;

	// Token: 0x04006645 RID: 26181
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_TextInput startX;

	// Token: 0x04006646 RID: 26182
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_TextInput startY;

	// Token: 0x04006647 RID: 26183
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_TextInput startZ;

	// Token: 0x04006648 RID: 26184
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_TextInput sizeX;

	// Token: 0x04006649 RID: 26185
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_TextInput sizeY;

	// Token: 0x0400664A RID: 26186
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_TextInput sizeZ;

	// Token: 0x0400664B RID: 26187
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_TextInput groupName;

	// Token: 0x0400664C RID: 26188
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_TextInput tags;

	// Token: 0x0400664D RID: 26189
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_ComboBoxEnum<Marker.MarkerSize> markerSize;

	// Token: 0x0400664E RID: 26190
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_ComboBoxEnum<Marker.MarkerTypes> markerType;

	// Token: 0x0400664F RID: 26191
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_DropDown txtPoiMarkerPartName;

	// Token: 0x04006650 RID: 26192
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_PrefabMarkerList markerList;

	// Token: 0x04006651 RID: 26193
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_ComboBoxInt rotations;

	// Token: 0x04006652 RID: 26194
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_ComboBoxFloat partSpawnChance;

	// Token: 0x04006653 RID: 26195
	[PublicizedFrom(EAccessModifier.Private)]
	public bool ignoreSelectionChange;
}
