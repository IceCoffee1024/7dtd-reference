using System;
using System.Collections;
using System.Collections.Generic;
using Audio;
using UnityEngine;

// Token: 0x02001303 RID: 4867
public abstract class CursorControllerAbs : MonoBehaviour, IGamePrefsChangedListener
{
	// Token: 0x17001260 RID: 4704
	// (get) Token: 0x060099BA RID: 39354 RVA: 0x003A7A87 File Offset: 0x003A5C87
	public static bool PrefabReady
	{
		get
		{
			return CursorControllerAbs.softCursorPrefab != null;
		}
	}

	// Token: 0x17001261 RID: 4705
	// (get) Token: 0x060099BB RID: 39355 RVA: 0x003A7A94 File Offset: 0x003A5C94
	// (set) Token: 0x060099BC RID: 39356 RVA: 0x003A7A9C File Offset: 0x003A5C9C
	public virtual XUiView HoverTarget
	{
		get
		{
			return this.hoverTarget;
		}
		set
		{
			this.hoverTarget = value;
			this.bHasHoverTarget = value != null;
		}
	}

	// Token: 0x17001262 RID: 4706
	// (get) Token: 0x060099BD RID: 39357 RVA: 0x003A7AAF File Offset: 0x003A5CAF
	// (set) Token: 0x060099BE RID: 39358 RVA: 0x003A7AB7 File Offset: 0x003A5CB7
	public XUiView navigationTarget
	{
		get; [PublicizedFrom(EAccessModifier.Protected)]
		set;
	}

	// Token: 0x17001263 RID: 4707
	// (get) Token: 0x060099BF RID: 39359 RVA: 0x003A7AC0 File Offset: 0x003A5CC0
	// (set) Token: 0x060099C0 RID: 39360 RVA: 0x003A7AC8 File Offset: 0x003A5CC8
	public XUiView navigationTargetLater
	{
		get; [PublicizedFrom(EAccessModifier.Protected)]
		set;
	}

	// Token: 0x17001264 RID: 4708
	// (get) Token: 0x060099C1 RID: 39361 RVA: 0x003A7AD1 File Offset: 0x003A5CD1
	// (set) Token: 0x060099C2 RID: 39362 RVA: 0x003A7AD9 File Offset: 0x003A5CD9
	public XUiView lockNavigationToView
	{
		get; [PublicizedFrom(EAccessModifier.Protected)]
		set;
	}

	// Token: 0x17001265 RID: 4709
	// (get) Token: 0x060099C3 RID: 39363 RVA: 0x003A7AE2 File Offset: 0x003A5CE2
	// (set) Token: 0x060099C4 RID: 39364 RVA: 0x003A7AEA File Offset: 0x003A5CEA
	public bool Locked
	{
		get
		{
			return this._locked;
		}
		set
		{
			this._locked = value;
		}
	}

	// Token: 0x17001266 RID: 4710
	// (get) Token: 0x060099C5 RID: 39365 RVA: 0x003A7AF3 File Offset: 0x003A5CF3
	// (set) Token: 0x060099C6 RID: 39366 RVA: 0x003A7AFB File Offset: 0x003A5CFB
	public bool VirtualCursorHidden
	{
		get
		{
			return this._virtualCursorHidden;
		}
		set
		{
			if (value != this._virtualCursorHidden)
			{
				this._virtualCursorHidden = value;
				this.OnVirtualCursorVisibleChanged();
			}
		}
	}

	// Token: 0x17001267 RID: 4711
	// (get) Token: 0x060099C7 RID: 39367 RVA: 0x003A7B13 File Offset: 0x003A5D13
	public XUiView CurrentTarget
	{
		get
		{
			if (this.CursorModeActive)
			{
				return this.hoverTarget;
			}
			return this.navigationTarget;
		}
	}

	// Token: 0x17001268 RID: 4712
	// (get) Token: 0x060099C8 RID: 39368 RVA: 0x00010C96 File Offset: 0x0000EE96
	public virtual bool CursorModeActive
	{
		get
		{
			return false;
		}
	}

	// Token: 0x060099C9 RID: 39369
	public abstract Vector2 GetScreenPosition();

	// Token: 0x060099CA RID: 39370
	public abstract Vector2 GetLocalScreenPosition();

	// Token: 0x060099CB RID: 39371
	public abstract void SetScreenPosition(Vector2 _newPosition);

	// Token: 0x060099CC RID: 39372
	public abstract void SetScreenPosition(float _x, float _y);

	// Token: 0x060099CD RID: 39373
	public abstract void SetNavigationTarget(XUiView _view);

	// Token: 0x060099CE RID: 39374
	public abstract void SetNavigationTargetLater(XUiView _view);

	// Token: 0x060099CF RID: 39375
	public abstract void ResetNavigationTarget();

	// Token: 0x060099D0 RID: 39376
	public abstract void ResetToCenter();

	// Token: 0x060099D1 RID: 39377
	public abstract void SetNavigationLockView(XUiView _view, XUiView _viewToSelect = null);

	// Token: 0x060099D2 RID: 39378
	public abstract bool IsWithinNavigationLockView(XUiView _view);

	// Token: 0x060099D3 RID: 39379
	public abstract void RefreshSelection();

	// Token: 0x060099D4 RID: 39380
	[PublicizedFrom(EAccessModifier.Protected)]
	public abstract void OnVirtualCursorVisibleChanged();

	// Token: 0x060099D5 RID: 39381 RVA: 0x003A7B2A File Offset: 0x003A5D2A
	public void SetGUIActions(PlayerActionsGUI _guiActions)
	{
		this.guiActions = _guiActions;
	}

	// Token: 0x060099D6 RID: 39382 RVA: 0x003A7B33 File Offset: 0x003A5D33
	public void SetWindowManager(GUIWindowManager _windowManager)
	{
		this.windowManager = _windowManager;
	}

	// Token: 0x060099D7 RID: 39383 RVA: 0x003A7B3C File Offset: 0x003A5D3C
	public static void UpdateGamePrefs()
	{
		CursorControllerAbs.bSnapCursor = GamePrefs.GetBool(EnumGamePrefs.OptionsControllerCursorSnap);
		CursorControllerAbs.regularSpeed = GamePrefs.GetFloat(EnumGamePrefs.OptionsInterfaceSensitivity);
		CursorControllerAbs.hoverSpeed = GamePrefs.GetFloat(EnumGamePrefs.OptionsControllerCursorHoverSensitivity);
	}

	// Token: 0x060099D8 RID: 39384 RVA: 0x003A7B6B File Offset: 0x003A5D6B
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void AwakeBase()
	{
		GamePrefs.AddChangeListener(this);
		GameOptionsManager.ResolutionChanged += this.OnResolutionChanged;
		CursorControllerAbs.UpdateGamePrefs();
		CursorControllerAbs.softCursors.Add(this);
	}

	// Token: 0x060099D9 RID: 39385 RVA: 0x003A7B94 File Offset: 0x003A5D94
	[PublicizedFrom(EAccessModifier.Protected)]
	public void DestroyBase()
	{
		GamePrefs.RemoveChangeListener(this);
		GameOptionsManager.ResolutionChanged -= this.OnResolutionChanged;
		CursorControllerAbs.softCursors.Remove(this);
	}

	// Token: 0x060099DA RID: 39386 RVA: 0x003A7BBC File Offset: 0x003A5DBC
	[PublicizedFrom(EAccessModifier.Protected)]
	public void InitCursorBounds()
	{
		this.cursorWorldBounds = new Bounds(this.cursor.worldCenter, Vector3.zero);
		Vector3[] worldCorners = this.cursor.worldCorners;
		for (int i = 0; i < worldCorners.Length; i++)
		{
			this.cursorWorldBounds.Encapsulate(worldCorners[i]);
		}
		Bounds bounds = new Bounds(this.uiCamera.cachedCamera.WorldToScreenPoint(this.cursorWorldBounds.min), Vector3.zero);
		bounds.Encapsulate(this.uiCamera.cachedCamera.WorldToScreenPoint(this.cursorWorldBounds.max));
		this.cursorBuffer = bounds.extents;
	}

	// Token: 0x060099DB RID: 39387
	public abstract void UpdateMoveSpeed();

	// Token: 0x060099DC RID: 39388 RVA: 0x003A7C66 File Offset: 0x003A5E66
	public void UpdateBounds(string _boundsName, Bounds _bounds)
	{
		_bounds.Expand(this.cursorBuffer);
		this.activeBounds[_boundsName] = _bounds;
		this.RefreshBounds();
	}

	// Token: 0x060099DD RID: 39389 RVA: 0x003A7C88 File Offset: 0x003A5E88
	public void RemoveBounds(string _boundsName)
	{
		this.activeBounds.Remove(_boundsName);
		this.RefreshBounds();
	}

	// Token: 0x060099DE RID: 39390 RVA: 0x003A7CA0 File Offset: 0x003A5EA0
	public void RefreshBounds()
	{
		this.currentBounds.size = Vector3.zero;
		if (this.activeBounds.Count > 0)
		{
			bool flag = true;
			using (Dictionary<string, Bounds>.Enumerator enumerator = this.activeBounds.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					KeyValuePair<string, Bounds> keyValuePair = enumerator.Current;
					if (flag)
					{
						this.currentBounds.center = keyValuePair.Value.center;
						flag = false;
					}
					this.currentBounds.Encapsulate(keyValuePair.Value);
				}
				return;
			}
		}
		this.currentBounds.center = new Vector3(0f, 0f);
		this.currentBounds.Encapsulate(new Vector3((float)this.uiCamera.cachedCamera.pixelWidth, (float)this.uiCamera.cachedCamera.pixelHeight));
	}

	// Token: 0x060099DF RID: 39391 RVA: 0x003A7D8C File Offset: 0x003A5F8C
	[PublicizedFrom(EAccessModifier.Protected)]
	public void OnResolutionChanged(int _width, int _height)
	{
		base.StartCoroutine(this.RefreshBoundsNextFrame());
	}

	// Token: 0x060099E0 RID: 39392 RVA: 0x003A7D9B File Offset: 0x003A5F9B
	public void OnGamePrefChanged(EnumGamePrefs _enum)
	{
		if (_enum == EnumGamePrefs.OptionsInterfaceSensitivity)
		{
			this.UpdateMoveSpeed();
			return;
		}
		if (_enum == EnumGamePrefs.OptionsControllerCursorSnap)
		{
			CursorControllerAbs.bSnapCursor = GamePrefs.GetBool(_enum);
			return;
		}
		if (_enum != EnumGamePrefs.OptionsControllerCursorHoverSensitivity)
		{
			return;
		}
		CursorControllerAbs.hoverSpeed = GamePrefs.GetFloat(_enum);
	}

	// Token: 0x060099E1 RID: 39393 RVA: 0x003A7DD4 File Offset: 0x003A5FD4
	[PublicizedFrom(EAccessModifier.Protected)]
	public IEnumerator RefreshBoundsNextFrame()
	{
		yield return null;
		this.RefreshBounds();
		yield break;
	}

	// Token: 0x060099E2 RID: 39394
	public abstract void SetCursorHidden(bool _hidden);

	// Token: 0x060099E3 RID: 39395
	public abstract bool GetCursorHidden();

	// Token: 0x060099E4 RID: 39396 RVA: 0x003A7DE4 File Offset: 0x003A5FE4
	public bool GetMouseButtonDown(UICamera.MouseButton _mouseButton)
	{
		if (this.guiActions == null)
		{
			return false;
		}
		if (GUIWindowConsole.IsOpen())
		{
			return false;
		}
		switch (_mouseButton)
		{
		case UICamera.MouseButton.LeftButton:
			return this.guiActions.Submit.WasPressed || this.guiActions.LeftClick.WasPressed;
		case UICamera.MouseButton.RightButton:
			return this.guiActions.Inspect.WasPressed || this.guiActions.RightClick.WasPressed;
		case UICamera.MouseButton.MiddleButton:
			return this.guiActions.MiddleClick.WasPressed;
		default:
			return false;
		}
	}

	// Token: 0x060099E5 RID: 39397 RVA: 0x003A7E74 File Offset: 0x003A6074
	public bool GetMouseButton(UICamera.MouseButton _mouseButton)
	{
		if (this.guiActions == null)
		{
			return false;
		}
		if (GUIWindowConsole.IsOpen())
		{
			return false;
		}
		switch (_mouseButton)
		{
		case UICamera.MouseButton.LeftButton:
			return this.guiActions.Submit.IsPressed || this.guiActions.LeftClick.IsPressed;
		case UICamera.MouseButton.RightButton:
			return this.guiActions.Inspect.IsPressed || this.guiActions.RightClick.IsPressed;
		case UICamera.MouseButton.MiddleButton:
			return this.guiActions.MiddleClick.IsPressed;
		default:
			return false;
		}
	}

	// Token: 0x060099E6 RID: 39398 RVA: 0x003A7F04 File Offset: 0x003A6104
	public bool GetMouseButtonUp(UICamera.MouseButton _mouseButton)
	{
		if (this.guiActions == null)
		{
			return false;
		}
		switch (_mouseButton)
		{
		case UICamera.MouseButton.LeftButton:
			return this.guiActions.Submit.WasReleased || this.guiActions.LeftClick.WasReleased;
		case UICamera.MouseButton.RightButton:
			return this.guiActions.Inspect.WasReleased || this.guiActions.RightClick.WasReleased;
		case UICamera.MouseButton.MiddleButton:
			return this.guiActions.MiddleClick.WasReleased;
		default:
			return false;
		}
	}

	// Token: 0x060099E7 RID: 39399 RVA: 0x003A7F8C File Offset: 0x003A618C
	[PublicizedFrom(EAccessModifier.Protected)]
	public void DebugDrawBound(Bounds _bound)
	{
		Vector3 vector = _bound.max;
		Vector3 vector2 = _bound.min;
		Vector3 vector3 = new Vector3(vector2.x, vector.y, vector.z);
		Vector3 vector4 = new Vector3(vector.x, vector2.y, vector2.z);
		vector = this.uiCamera.cachedCamera.ScreenToWorldPoint(vector);
		vector3 = this.uiCamera.cachedCamera.ScreenToWorldPoint(vector3);
		vector4 = this.uiCamera.cachedCamera.ScreenToWorldPoint(vector4);
		vector2 = this.uiCamera.cachedCamera.ScreenToWorldPoint(vector2);
		Debug.DrawLine(vector, vector3);
		Debug.DrawLine(vector4, vector2);
		Debug.DrawLine(vector, vector4);
		Debug.DrawLine(vector3, vector2);
	}

	// Token: 0x060099E8 RID: 39400 RVA: 0x003A803F File Offset: 0x003A623F
	public static void SetCursor(CursorControllerAbs.ECursorType _cursorType)
	{
		SoftCursor.SetCursor(_cursorType);
	}

	// Token: 0x060099E9 RID: 39401 RVA: 0x003A8047 File Offset: 0x003A6247
	public static void LoadStaticData(LoadManager.LoadGroup _loadGroup)
	{
		LoadManager.LoadAssetFromResources<GameObject>(CursorControllerAbs.softCursorPrefabPath, delegate(GameObject _asset)
		{
			CursorControllerAbs.softCursorPrefab = _asset;
		}, null, false, true);
	}

	// Token: 0x060099EA RID: 39402 RVA: 0x003A8078 File Offset: 0x003A6278
	public static CursorControllerAbs AddSoftCursor(UICamera _camera, PlayerActionsGUI _guiActions, GUIWindowManager _windowManager)
	{
		GameObject gameObject = _camera.gameObject.AddChild(CursorControllerAbs.softCursorPrefab);
		SoftCursor component = gameObject.GetComponent<SoftCursor>();
		component.SetGUIActions(_guiActions);
		component.SetWindowManager(_windowManager);
		_camera.cancelKey0 = KeyCode.None;
		_camera.submitKey1 = KeyCode.None;
		_camera.cancelKey1 = KeyCode.None;
		UICamera.GetMousePosition = new UICamera.GetMousePositionFunc(component.GetScreenPosition);
		UICamera.GetMouseButton = new UICamera.GetMouseButtonFunc(component.GetMouseButton);
		UICamera.GetMouseButtonDown = new UICamera.GetMouseButtonFunc(component.GetMouseButtonDown);
		UICamera.GetMouseButtonUp = new UICamera.GetMouseButtonFunc(component.GetMouseButtonUp);
		gameObject.SetActive(true);
		return component;
	}

	// Token: 0x060099EB RID: 39403 RVA: 0x003A810B File Offset: 0x003A630B
	public void PlayPagingSound()
	{
		Manager.PlayXUiSound(this.pagingSound, 1f);
	}

	// Token: 0x060099EC RID: 39404 RVA: 0x003A811D File Offset: 0x003A631D
	[PublicizedFrom(EAccessModifier.Protected)]
	public CursorControllerAbs()
	{
	}

	// Token: 0x04007390 RID: 29584
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public static readonly string softCursorPrefabPath = "Prefabs/SoftCursor";

	// Token: 0x04007391 RID: 29585
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public static GameObject softCursorPrefab;

	// Token: 0x04007392 RID: 29586
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public static List<CursorControllerAbs> softCursors = new List<CursorControllerAbs>();

	// Token: 0x04007393 RID: 29587
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public UICamera uiCamera;

	// Token: 0x04007394 RID: 29588
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public PlayerActionsGUI guiActions;

	// Token: 0x04007395 RID: 29589
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public GUIWindowManager windowManager;

	// Token: 0x04007396 RID: 29590
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public UISprite cursor;

	// Token: 0x04007397 RID: 29591
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public Bounds cursorWorldBounds;

	// Token: 0x04007398 RID: 29592
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public Vector3 cursorBuffer;

	// Token: 0x04007399 RID: 29593
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public Dictionary<string, Bounds> activeBounds = new Dictionary<string, Bounds>();

	// Token: 0x0400739A RID: 29594
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public Bounds currentBounds;

	// Token: 0x0400739B RID: 29595
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public AudioClip cursorSelectSound;

	// Token: 0x0400739C RID: 29596
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public AudioClip pagingSound;

	// Token: 0x0400739D RID: 29597
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public XUiView hoverTarget;

	// Token: 0x0400739E RID: 29598
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public bool bHasHoverTarget;

	// Token: 0x0400739F RID: 29599
	public static bool bSnapCursor;

	// Token: 0x040073A0 RID: 29600
	public static float regularSpeed = 1f;

	// Token: 0x040073A1 RID: 29601
	public static float hoverSpeed = 1f;

	// Token: 0x040073A5 RID: 29605
	[SerializeField]
	[PublicizedFrom(EAccessModifier.Protected)]
	public AnimationCurve accelerationCurve;

	// Token: 0x040073A6 RID: 29606
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public bool _locked;

	// Token: 0x040073A7 RID: 29607
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public bool _virtualCursorHidden;

	// Token: 0x040073A8 RID: 29608
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public static bool FreeCursorEnabled = true;

	// Token: 0x02001304 RID: 4868
	public enum InputType
	{
		// Token: 0x040073AA RID: 29610
		Controller,
		// Token: 0x040073AB RID: 29611
		Mouse,
		// Token: 0x040073AC RID: 29612
		Both
	}

	// Token: 0x02001305 RID: 4869
	public enum ECursorType
	{
		// Token: 0x040073AE RID: 29614
		None,
		// Token: 0x040073AF RID: 29615
		Default,
		// Token: 0x040073B0 RID: 29616
		Map,
		// Token: 0x040073B1 RID: 29617
		Count
	}
}
