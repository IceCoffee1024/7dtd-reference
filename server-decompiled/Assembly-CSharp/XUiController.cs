using System;
using System.Collections.Generic;
using Platform;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000ED7 RID: 3799
[Preserve]
public class XUiController : IXUiElement
{
	// Token: 0x17000DF9 RID: 3577
	// (get) Token: 0x060075C2 RID: 30146 RVA: 0x002C8154 File Offset: 0x002C6354
	// (set) Token: 0x060075C3 RID: 30147 RVA: 0x002C815C File Offset: 0x002C635C
	public XUiView ViewComponent
	{
		get
		{
			return this.viewComponent;
		}
		set
		{
			this.viewComponent = value;
		}
	}

	// Token: 0x17000DFA RID: 3578
	// (get) Token: 0x060075C4 RID: 30148 RVA: 0x002C8165 File Offset: 0x002C6365
	// (set) Token: 0x060075C5 RID: 30149 RVA: 0x002C8170 File Offset: 0x002C6370
	public XUiController Parent
	{
		get
		{
			return this.parent;
		}
		set
		{
			if (this.parent == value)
			{
				return;
			}
			XUiController xuiController = this.parent;
			if (xuiController != null)
			{
				xuiController.children.Remove(this);
			}
			this.parent = value;
			XUiController xuiController2 = this.parent;
			if (xuiController2 == null)
			{
				return;
			}
			xuiController2.children.Add(this);
		}
	}

	// Token: 0x17000DFB RID: 3579
	// (get) Token: 0x060075C6 RID: 30150 RVA: 0x002C81BC File Offset: 0x002C63BC
	public List<XUiController> Children
	{
		get
		{
			return this.children;
		}
	}

	// Token: 0x17000DFC RID: 3580
	// (get) Token: 0x060075C7 RID: 30151 RVA: 0x002C81C4 File Offset: 0x002C63C4
	// (set) Token: 0x060075C8 RID: 30152 RVA: 0x002C81CC File Offset: 0x002C63CC
	public XUiWindowGroup WindowGroup
	{
		get
		{
			return this.windowGroup;
		}
		set
		{
			this.windowGroup = value;
		}
	}

	// Token: 0x17000DFD RID: 3581
	// (get) Token: 0x060075C9 RID: 30153 RVA: 0x002C81D5 File Offset: 0x002C63D5
	public bool IsOpen
	{
		get
		{
			return this.windowGroup.isShowing;
		}
	}

	// Token: 0x060075CA RID: 30154 RVA: 0x002C81E2 File Offset: 0x002C63E2
	public void AutoBindComponents()
	{
		AutoBindCache.Instance.BindComponents(this);
	}

	// Token: 0x060075CB RID: 30155 RVA: 0x002C81EF File Offset: 0x002C63EF
	public void AutoBindEvents()
	{
		AutoBindCache.Instance.BindEvents(this);
	}

	// Token: 0x060075CC RID: 30156 RVA: 0x002C81FC File Offset: 0x002C63FC
	public virtual void Init()
	{
		if (this.viewComponent != null)
		{
			this.viewComponent.InitView();
		}
		for (int i = 0; i < this.children.Count; i++)
		{
			this.children[i].AutoBindComponents();
			this.children[i].Init();
			this.children[i].AutoBindEvents();
		}
		this.curInputStyle = PlatformManager.NativePlatform.Input.CurrentInputStyle;
	}

	// Token: 0x060075CD RID: 30157 RVA: 0x002C827C File Offset: 0x002C647C
	public virtual void Update(float _dt)
	{
		XUiView xuiView = this.viewComponent;
		bool isShowing = this.windowGroup.isShowing;
		if (this.forceInputStyleChange || this.curInputStyle != this.lastInputStyle)
		{
			this.forceInputStyleChange = false;
			PlayerInputManager.InputStyle inputStyle = this.lastInputStyle;
			this.lastInputStyle = this.curInputStyle;
			this.RefreshBindings();
			this.inputStyleChanged(inputStyle, this.lastInputStyle);
		}
		if (isShowing && xuiView != null && xuiView.IsVisible)
		{
			using (this.pmVcUpdate.Auto())
			{
				using (this.pmVcNamedUpdate.Auto())
				{
					xuiView.Update(_dt);
				}
			}
		}
		List<XUiController> list = this.children;
		for (int i = 0; i < list.Count; i++)
		{
			XUiController xuiController = list[i];
			if (isShowing || xuiController.AlwaysUpdate)
			{
				xuiController.Update(_dt);
			}
		}
	}

	// Token: 0x060075CE RID: 30158 RVA: 0x002C8384 File Offset: 0x002C6584
	public bool TryGetChildController(Type _controllerType, ReadOnlyMemory<char> _id, out XUiController _child)
	{
		if ((_id.IsEmpty || (this.viewComponent != null && _id.Span.Equals(this.viewComponent.ID, StringComparison.OrdinalIgnoreCase))) && _controllerType.IsInstanceOfType(this))
		{
			_child = this;
			return true;
		}
		for (int i = 0; i < this.children.Count; i++)
		{
			if (this.children[i].TryGetChildController(_controllerType, _id, out _child))
			{
				return true;
			}
		}
		_child = null;
		return false;
	}

	// Token: 0x060075CF RID: 30159 RVA: 0x002C8404 File Offset: 0x002C6604
	public bool TryGetChildController<T>(ReadOnlyMemory<char> _id, out T _child) where T : XUiController
	{
		if (_id.IsEmpty || (this.viewComponent != null && _id.Span.Equals(this.viewComponent.ID, StringComparison.OrdinalIgnoreCase)))
		{
			T t = this as T;
			if (t != null)
			{
				_child = t;
				return true;
			}
		}
		for (int i = 0; i < this.children.Count; i++)
		{
			if (this.children[i].TryGetChildController<T>(_id, out _child))
			{
				return true;
			}
		}
		_child = default(T);
		return false;
	}

	// Token: 0x060075D0 RID: 30160 RVA: 0x002C8493 File Offset: 0x002C6693
	public bool TryGetChildController<T>(string _id, out T _child) where T : XUiController
	{
		return this.TryGetChildController<T>(_id.AsMemory(), out _child);
	}

	// Token: 0x060075D1 RID: 30161 RVA: 0x002C84A4 File Offset: 0x002C66A4
	public XUiController[] GetChildControllers(Type _controllerType, ReadOnlyMemory<char> _id, List<XUiController> _list = null)
	{
		List<XUiController> list = _list ?? new List<XUiController>();
		if ((_id.IsEmpty || (this.viewComponent != null && _id.Span.Equals(this.viewComponent.ID, StringComparison.OrdinalIgnoreCase))) && _controllerType.IsInstanceOfType(this))
		{
			list.Add(this);
		}
		else
		{
			for (int i = 0; i < this.children.Count; i++)
			{
				this.children[i].GetChildControllers(_controllerType, _id, list);
			}
		}
		if (_list != null)
		{
			return null;
		}
		return list.ToArray();
	}

	// Token: 0x060075D2 RID: 30162 RVA: 0x002C8534 File Offset: 0x002C6734
	public T[] GetChildControllers<T>(ReadOnlyMemory<char> _id, List<T> _list = null) where T : XUiController
	{
		List<T> list = _list ?? new List<T>();
		if (_id.IsEmpty || (this.viewComponent != null && _id.Span.Equals(this.viewComponent.ID, StringComparison.OrdinalIgnoreCase)))
		{
			T t = this as T;
			if (t != null)
			{
				list.Add(t);
				goto IL_0082;
			}
		}
		for (int i = 0; i < this.children.Count; i++)
		{
			this.children[i].GetChildControllers<T>(_id, list);
		}
		IL_0082:
		if (_list != null)
		{
			return null;
		}
		return list.ToArray();
	}

	// Token: 0x060075D3 RID: 30163 RVA: 0x002C85CE File Offset: 0x002C67CE
	public T[] GetChildControllers<T>(string _id, List<T> _list = null) where T : XUiController
	{
		return this.GetChildControllers<T>(_id.AsMemory(), _list);
	}

	// Token: 0x060075D4 RID: 30164 RVA: 0x002C85E0 File Offset: 0x002C67E0
	public bool TryGetChildView(Type _viewType, ReadOnlyMemory<char> _id, out XUiView _child)
	{
		if (this.viewComponent != null && (_id.IsEmpty || _id.Span.Equals(this.viewComponent.ID, StringComparison.OrdinalIgnoreCase)) && _viewType.IsInstanceOfType(this.viewComponent))
		{
			_child = this.viewComponent;
			return true;
		}
		for (int i = 0; i < this.children.Count; i++)
		{
			if (this.children[i].TryGetChildView(_viewType, _id, out _child))
			{
				return true;
			}
		}
		_child = null;
		return false;
	}

	// Token: 0x060075D5 RID: 30165 RVA: 0x002C8668 File Offset: 0x002C6868
	public bool TryGetChildView<T>(ReadOnlyMemory<char> _id, out T _child) where T : XUiView
	{
		T t = this.viewComponent as T;
		if (t != null && (_id.IsEmpty || _id.Span.Equals(t.ID, StringComparison.OrdinalIgnoreCase)))
		{
			_child = t;
			return true;
		}
		for (int i = 0; i < this.children.Count; i++)
		{
			if (this.children[i].TryGetChildView<T>(_id, out _child))
			{
				return true;
			}
		}
		_child = default(T);
		return false;
	}

	// Token: 0x060075D6 RID: 30166 RVA: 0x002C86F4 File Offset: 0x002C68F4
	public bool TryGetChildView<T>(string _id, out T _child) where T : XUiView
	{
		return this.TryGetChildView<T>(_id.AsMemory(), out _child);
	}

	// Token: 0x060075D7 RID: 30167 RVA: 0x002C8704 File Offset: 0x002C6904
	public XUiView[] GetChildViews(Type _viewType, ReadOnlyMemory<char> _id, List<XUiView> _list = null)
	{
		List<XUiView> list = _list ?? new List<XUiView>();
		if (this.viewComponent != null && (_id.IsEmpty || _id.Span.Equals(this.viewComponent.ID, StringComparison.OrdinalIgnoreCase)) && _viewType.IsInstanceOfType(this.viewComponent))
		{
			list.Add(this.viewComponent);
		}
		else
		{
			for (int i = 0; i < this.children.Count; i++)
			{
				this.children[i].GetChildViews(_viewType, _id, list);
			}
		}
		if (_list != null)
		{
			return null;
		}
		return list.ToArray();
	}

	// Token: 0x060075D8 RID: 30168 RVA: 0x002C87A0 File Offset: 0x002C69A0
	public T[] GetChildViews<T>(ReadOnlyMemory<char> _id, List<T> _list = null) where T : XUiView
	{
		List<T> list = _list ?? new List<T>();
		T t = this.viewComponent as T;
		if (t != null && (_id.IsEmpty || _id.Span.Equals(t.ID, StringComparison.OrdinalIgnoreCase)))
		{
			list.Add(t);
		}
		else
		{
			for (int i = 0; i < this.children.Count; i++)
			{
				this.children[i].GetChildViews<T>(_id, list);
			}
		}
		if (_list != null)
		{
			return null;
		}
		return list.ToArray();
	}

	// Token: 0x060075D9 RID: 30169 RVA: 0x002C8837 File Offset: 0x002C6A37
	public T[] GetChildViews<T>(string _id, List<T> _list = null) where T : XUiView
	{
		return this.GetChildViews<T>(_id.AsMemory(), _list);
	}

	// Token: 0x060075DA RID: 30170 RVA: 0x002C8848 File Offset: 0x002C6A48
	public bool TryGetChildByIdAndType<T>(string _id, out T _child) where T : XUiController
	{
		if (this.viewComponent != null && string.Equals(this.viewComponent.ID, _id, StringComparison.OrdinalIgnoreCase))
		{
			T t = this as T;
			if (t != null)
			{
				_child = t;
				return true;
			}
		}
		for (int i = 0; i < this.children.Count; i++)
		{
			if (this.children[i].TryGetChildByIdAndType<T>(_id, out _child))
			{
				return true;
			}
		}
		_child = default(T);
		return false;
	}

	// Token: 0x060075DB RID: 30171 RVA: 0x002C88C4 File Offset: 0x002C6AC4
	public XUiController GetChildById(string _id)
	{
		if (this.viewComponent != null && string.Equals(this.viewComponent.ID, _id, StringComparison.OrdinalIgnoreCase))
		{
			return this;
		}
		for (int i = 0; i < this.children.Count; i++)
		{
			XUiController childById = this.children[i].GetChildById(_id);
			if (childById != null)
			{
				return childById;
			}
		}
		return null;
	}

	// Token: 0x060075DC RID: 30172 RVA: 0x002C8920 File Offset: 0x002C6B20
	public XUiController[] GetChildrenById(string _id, List<XUiController> _list = null)
	{
		List<XUiController> list = _list ?? new List<XUiController>();
		if (this.viewComponent != null && string.Equals(this.viewComponent.ID, _id, StringComparison.OrdinalIgnoreCase))
		{
			list.Add(this);
		}
		else
		{
			for (int i = 0; i < this.children.Count; i++)
			{
				this.children[i].GetChildrenById(_id, list);
			}
		}
		if (_list != null)
		{
			return null;
		}
		return list.ToArray();
	}

	// Token: 0x060075DD RID: 30173 RVA: 0x002C8994 File Offset: 0x002C6B94
	public T GetChildByType<T>() where T : XUiController
	{
		T t = this as T;
		if (t != null)
		{
			return t;
		}
		foreach (XUiController xuiController in this.children)
		{
			t = xuiController.GetChildByType<T>();
			if (t != null)
			{
				return t;
			}
		}
		return default(T);
	}

	// Token: 0x060075DE RID: 30174 RVA: 0x002C8A14 File Offset: 0x002C6C14
	public T[] GetChildrenByType<T>(List<T> _list = null) where T : XUiController
	{
		List<T> list = _list ?? new List<T>();
		T t = this as T;
		if (t != null)
		{
			list.Add(t);
		}
		else
		{
			foreach (XUiController xuiController in this.children)
			{
				xuiController.GetChildrenByType<T>(list);
			}
		}
		if (_list != null)
		{
			return null;
		}
		return list.ToArray();
	}

	// Token: 0x060075DF RID: 30175 RVA: 0x002C8A9C File Offset: 0x002C6C9C
	public T[] GetChildrenByViewType<T>(List<T> _list = null) where T : XUiView
	{
		List<T> list = _list ?? new List<T>();
		T t = this.viewComponent as T;
		if (t != null)
		{
			list.Add(t);
		}
		else
		{
			foreach (XUiController xuiController in this.children)
			{
				xuiController.GetChildrenByViewType<T>(list);
			}
		}
		if (_list != null)
		{
			return null;
		}
		return list.ToArray();
	}

	// Token: 0x060075E0 RID: 30176 RVA: 0x002C8B28 File Offset: 0x002C6D28
	public T GetParentByType<T>() where T : XUiController
	{
		T t = this as T;
		if (t != null)
		{
			return t;
		}
		XUiController xuiController = this.Parent;
		if (xuiController == null)
		{
			return default(T);
		}
		return xuiController.GetParentByType<T>();
	}

	// Token: 0x060075E1 RID: 30177 RVA: 0x002C8B64 File Offset: 0x002C6D64
	public bool TryGetParentController(Type _controllerType, out XUiController _parent)
	{
		if (_controllerType.IsInstanceOfType(this))
		{
			_parent = this;
			return true;
		}
		if (this.Parent != null)
		{
			return this.Parent.TryGetParentController(_controllerType, out _parent);
		}
		_parent = null;
		return false;
	}

	// Token: 0x060075E2 RID: 30178 RVA: 0x002C8B90 File Offset: 0x002C6D90
	public bool TryGetParentController<T>(out T _parent) where T : XUiController
	{
		T t = this as T;
		if (t != null)
		{
			_parent = t;
			return true;
		}
		if (this.Parent != null)
		{
			return this.Parent.TryGetParentController<T>(out _parent);
		}
		_parent = default(T);
		return false;
	}

	// Token: 0x060075E3 RID: 30179 RVA: 0x002C8BD7 File Offset: 0x002C6DD7
	public bool TryGetParentView(Type _viewType, out XUiView _parent)
	{
		if (_viewType.IsInstanceOfType(this.viewComponent))
		{
			_parent = this.viewComponent;
			return true;
		}
		if (this.Parent != null)
		{
			return this.Parent.TryGetParentView(_viewType, out _parent);
		}
		_parent = null;
		return false;
	}

	// Token: 0x060075E4 RID: 30180 RVA: 0x002C8C0C File Offset: 0x002C6E0C
	public bool TryGetParentView<T>(out T _parent) where T : XUiView
	{
		T t = this.viewComponent as T;
		if (t != null)
		{
			_parent = t;
			return true;
		}
		if (this.Parent != null)
		{
			return this.Parent.TryGetParentView<T>(out _parent);
		}
		_parent = default(T);
		return false;
	}

	// Token: 0x060075E5 RID: 30181 RVA: 0x002C8C58 File Offset: 0x002C6E58
	public bool IsChildOf(XUiController _controller)
	{
		return this.Parent != null && (this.Parent == _controller || this.Parent.IsChildOf(_controller));
	}

	// Token: 0x060075E6 RID: 30182 RVA: 0x002C8C7B File Offset: 0x002C6E7B
	public bool IsSelfOrChildOf(XUiController _controller)
	{
		return this == _controller || this.IsChildOf(_controller);
	}

	// Token: 0x060075E7 RID: 30183 RVA: 0x002C8C8C File Offset: 0x002C6E8C
	public XUiV_Window GetParentWindow()
	{
		XUiV_Window xuiV_Window = this.ViewComponent as XUiV_Window;
		if (xuiV_Window != null)
		{
			return xuiV_Window;
		}
		XUiController xuiController = this.Parent;
		if (xuiController == null)
		{
			return null;
		}
		return xuiController.GetParentWindow();
	}

	// Token: 0x140000BF RID: 191
	// (add) Token: 0x060075E8 RID: 30184 RVA: 0x002C8CBC File Offset: 0x002C6EBC
	// (remove) Token: 0x060075E9 RID: 30185 RVA: 0x002C8CF4 File Offset: 0x002C6EF4
	public event XUiEvent_OnMouseUpDownEventHandler OnMouseUpDown;

	// Token: 0x140000C0 RID: 192
	// (add) Token: 0x060075EA RID: 30186 RVA: 0x002C8D2C File Offset: 0x002C6F2C
	// (remove) Token: 0x060075EB RID: 30187 RVA: 0x002C8D64 File Offset: 0x002C6F64
	public event XUiEvent_OnPressEventHandler OnPress;

	// Token: 0x140000C1 RID: 193
	// (add) Token: 0x060075EC RID: 30188 RVA: 0x002C8D9C File Offset: 0x002C6F9C
	// (remove) Token: 0x060075ED RID: 30189 RVA: 0x002C8DD4 File Offset: 0x002C6FD4
	public event XUiEvent_OnPressEventHandler OnDoubleClick;

	// Token: 0x140000C2 RID: 194
	// (add) Token: 0x060075EE RID: 30190 RVA: 0x002C8E0C File Offset: 0x002C700C
	// (remove) Token: 0x060075EF RID: 30191 RVA: 0x002C8E44 File Offset: 0x002C7044
	public event XUiEvent_OnPressEventHandler OnRightPress;

	// Token: 0x140000C3 RID: 195
	// (add) Token: 0x060075F0 RID: 30192 RVA: 0x002C8E7C File Offset: 0x002C707C
	// (remove) Token: 0x060075F1 RID: 30193 RVA: 0x002C8EB4 File Offset: 0x002C70B4
	public event XUiEvent_OnHoverEventHandler OnHover;

	// Token: 0x140000C4 RID: 196
	// (add) Token: 0x060075F2 RID: 30194 RVA: 0x002C8EEC File Offset: 0x002C70EC
	// (remove) Token: 0x060075F3 RID: 30195 RVA: 0x002C8F24 File Offset: 0x002C7124
	public event XUiEvent_OnDragEventHandler OnDrag;

	// Token: 0x140000C5 RID: 197
	// (add) Token: 0x060075F4 RID: 30196 RVA: 0x002C8F5C File Offset: 0x002C715C
	// (remove) Token: 0x060075F5 RID: 30197 RVA: 0x002C8F94 File Offset: 0x002C7194
	public event XUiEvent_OnHeldHandler OnHold;

	// Token: 0x140000C6 RID: 198
	// (add) Token: 0x060075F6 RID: 30198 RVA: 0x002C8FCC File Offset: 0x002C71CC
	// (remove) Token: 0x060075F7 RID: 30199 RVA: 0x002C9004 File Offset: 0x002C7204
	public event XUiEvent_OnScrollEventHandler OnScroll;

	// Token: 0x140000C7 RID: 199
	// (add) Token: 0x060075F8 RID: 30200 RVA: 0x002C903C File Offset: 0x002C723C
	// (remove) Token: 0x060075F9 RID: 30201 RVA: 0x002C9074 File Offset: 0x002C7274
	public event XUiEvent_OnSelectEventHandler OnSelect;

	// Token: 0x140000C8 RID: 200
	// (add) Token: 0x060075FA RID: 30202 RVA: 0x002C90AC File Offset: 0x002C72AC
	// (remove) Token: 0x060075FB RID: 30203 RVA: 0x002C90E4 File Offset: 0x002C72E4
	public event XUiEvent_OnVisibilityChanged OnVisiblity;

	// Token: 0x140000C9 RID: 201
	// (add) Token: 0x060075FC RID: 30204 RVA: 0x002C911C File Offset: 0x002C731C
	// (remove) Token: 0x060075FD RID: 30205 RVA: 0x002C9154 File Offset: 0x002C7354
	public event XUiEvent_OnEnabledChanged OnEnabled;

	// Token: 0x140000CA RID: 202
	// (add) Token: 0x060075FE RID: 30206 RVA: 0x002C918C File Offset: 0x002C738C
	// (remove) Token: 0x060075FF RID: 30207 RVA: 0x002C91C4 File Offset: 0x002C73C4
	public event XUiEvent_OnInteraction OnInteraction;

	// Token: 0x06007600 RID: 30208 RVA: 0x002C91F9 File Offset: 0x002C73F9
	public void MouseUpDown(bool _pressed)
	{
		XUiEvent_OnMouseUpDownEventHandler onMouseUpDown = this.OnMouseUpDown;
		if (onMouseUpDown != null)
		{
			onMouseUpDown(this, _pressed);
		}
		XUiEvent_OnInteraction onInteraction = this.OnInteraction;
		if (onInteraction == null)
		{
			return;
		}
		onInteraction(this, EXUiControllerInteractionType.MouseUpDown);
	}

	// Token: 0x06007601 RID: 30209 RVA: 0x002C9224 File Offset: 0x002C7424
	public virtual void Pressed(int _mouseButton)
	{
		if (_mouseButton != -1)
		{
			if (_mouseButton == -2)
			{
				XUiEvent_OnPressEventHandler onRightPress = this.OnRightPress;
				if (onRightPress != null)
				{
					onRightPress(this, _mouseButton);
				}
				XUiEvent_OnInteraction onInteraction = this.OnInteraction;
				if (onInteraction == null)
				{
					return;
				}
				onInteraction(this, EXUiControllerInteractionType.RightClick);
			}
			return;
		}
		XUiEvent_OnPressEventHandler onPress = this.OnPress;
		if (onPress != null)
		{
			onPress(this, _mouseButton);
		}
		XUiEvent_OnInteraction onInteraction2 = this.OnInteraction;
		if (onInteraction2 == null)
		{
			return;
		}
		onInteraction2(this, EXUiControllerInteractionType.LeftClick);
	}

	// Token: 0x06007602 RID: 30210 RVA: 0x002C9285 File Offset: 0x002C7485
	public void DoubleClicked(int _mouseButton)
	{
		XUiEvent_OnPressEventHandler onDoubleClick = this.OnDoubleClick;
		if (onDoubleClick != null)
		{
			onDoubleClick(this, _mouseButton);
		}
		XUiEvent_OnInteraction onInteraction = this.OnInteraction;
		if (onInteraction == null)
		{
			return;
		}
		onInteraction(this, EXUiControllerInteractionType.DoubleClick);
	}

	// Token: 0x06007603 RID: 30211 RVA: 0x002C92AC File Offset: 0x002C74AC
	public void Hovered(bool _isOver)
	{
		XUiEvent_OnHoverEventHandler onHover = this.OnHover;
		if (onHover != null)
		{
			onHover(this, _isOver);
		}
		XUiEvent_OnInteraction onInteraction = this.OnInteraction;
		if (onInteraction != null)
		{
			onInteraction(this, EXUiControllerInteractionType.Hover);
		}
		this.OnHovered(_isOver);
	}

	// Token: 0x06007604 RID: 30212 RVA: 0x002C92DB File Offset: 0x002C74DB
	public void Scrolled(float _delta)
	{
		XUiEvent_OnScrollEventHandler onScroll = this.OnScroll;
		if (onScroll != null)
		{
			onScroll(this, _delta);
		}
		XUiEvent_OnInteraction onInteraction = this.OnInteraction;
		if (onInteraction == null)
		{
			return;
		}
		onInteraction(this, EXUiControllerInteractionType.Scroll);
	}

	// Token: 0x06007605 RID: 30213 RVA: 0x002C9302 File Offset: 0x002C7502
	public void Selected(bool _selected)
	{
		XUiEvent_OnSelectEventHandler onSelect = this.OnSelect;
		if (onSelect != null)
		{
			onSelect(this, _selected);
		}
		XUiEvent_OnInteraction onInteraction = this.OnInteraction;
		if (onInteraction == null)
		{
			return;
		}
		onInteraction(this, EXUiControllerInteractionType.Select);
	}

	// Token: 0x06007606 RID: 30214 RVA: 0x002C932C File Offset: 0x002C752C
	public void Dragged(Vector2 _mouseDelta, EDragType _dragType)
	{
		if (this.viewComponent.ID == "btn2")
		{
			Log.Warning(string.Format("[XUi] F={0} ButtonC received Dragged={1} event", Time.frameCount, _dragType));
		}
		XUiEvent_OnDragEventHandler onDrag = this.OnDrag;
		if (onDrag != null)
		{
			onDrag(this, _dragType, _mouseDelta);
		}
		XUiEvent_OnInteraction onInteraction = this.OnInteraction;
		if (onInteraction == null)
		{
			return;
		}
		onInteraction(this, EXUiControllerInteractionType.Drag);
	}

	// Token: 0x06007607 RID: 30215 RVA: 0x002C9395 File Offset: 0x002C7595
	public void Held(EHoldType _event, float _holdDuration, float _deltaSinceLastTimedEvent = -1f)
	{
		XUiEvent_OnHeldHandler onHold = this.OnHold;
		if (onHold != null)
		{
			onHold(this, _event, _holdDuration, _deltaSinceLastTimedEvent);
		}
		XUiEvent_OnInteraction onInteraction = this.OnInteraction;
		if (onInteraction == null)
		{
			return;
		}
		onInteraction(this, EXUiControllerInteractionType.Held);
	}

	// Token: 0x06007608 RID: 30216 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void OnHovered(bool _isOver)
	{
	}

	// Token: 0x06007609 RID: 30217 RVA: 0x002C93C0 File Offset: 0x002C75C0
	public virtual void OnOpen()
	{
		for (int i = 0; i < this.children.Count; i++)
		{
			this.children[i].OnOpen();
		}
		XUiView xuiView = this.ViewComponent;
		if (xuiView != null)
		{
			xuiView.OnOpen();
		}
		XUiEvent_OnInteraction onInteraction = this.OnInteraction;
		if (onInteraction != null)
		{
			onInteraction(this, EXUiControllerInteractionType.Open);
		}
		this.RefreshBindings();
	}

	// Token: 0x0600760A RID: 30218 RVA: 0x002C9420 File Offset: 0x002C7620
	public virtual void OnClose()
	{
		for (int i = 0; i < this.children.Count; i++)
		{
			this.children[i].OnClose();
		}
		XUiView xuiView = this.ViewComponent;
		if (xuiView != null)
		{
			xuiView.OnClose();
		}
		XUiEvent_OnInteraction onInteraction = this.OnInteraction;
		if (onInteraction == null)
		{
			return;
		}
		onInteraction(this, EXUiControllerInteractionType.Close);
	}

	// Token: 0x0600760B RID: 30219 RVA: 0x002C9478 File Offset: 0x002C7678
	public void OnVisibilityChanged(bool _parentVisibleInScene)
	{
		bool isVisible = this.viewComponent.IsVisible;
		bool flag = isVisible && _parentVisibleInScene;
		XUiEvent_OnVisibilityChanged onVisiblity = this.OnVisiblity;
		if (onVisiblity != null)
		{
			onVisiblity(this, isVisible, flag);
		}
		XUiEvent_OnInteraction onInteraction = this.OnInteraction;
		if (onInteraction != null)
		{
			onInteraction(this, EXUiControllerInteractionType.VisibilityChanged);
		}
		for (int i = 0; i < this.children.Count; i++)
		{
			this.children[i].OnVisibilityChanged(flag);
			this.children[i].viewComponent.OnVisibilityChanged(flag);
		}
	}

	// Token: 0x0600760C RID: 30220 RVA: 0x002C94FB File Offset: 0x002C76FB
	public void OnEnabledChanged(bool _enabled)
	{
		XUiEvent_OnEnabledChanged onEnabled = this.OnEnabled;
		if (onEnabled != null)
		{
			onEnabled(this, _enabled);
		}
		XUiEvent_OnInteraction onInteraction = this.OnInteraction;
		if (onInteraction == null)
		{
			return;
		}
		onInteraction(this, EXUiControllerInteractionType.EnabledChanged);
	}

	// Token: 0x0600760D RID: 30221 RVA: 0x002C9524 File Offset: 0x002C7724
	public virtual void OnCursorSelected(bool _isActualElement)
	{
		XUiV_ScrollView xuiV_ScrollView;
		if (_isActualElement && this.TryGetParentView<XUiV_ScrollView>(out xuiV_ScrollView))
		{
			xuiV_ScrollView.MakeVisible(this.ViewComponent);
		}
		XUiController xuiController = this.parent;
		if (xuiController == null)
		{
			return;
		}
		xuiController.OnCursorSelected(false);
	}

	// Token: 0x0600760E RID: 30222 RVA: 0x002C955B File Offset: 0x002C775B
	public virtual void OnCursorUnSelected()
	{
		XUiController xuiController = this.parent;
		if (xuiController == null)
		{
			return;
		}
		xuiController.OnCursorUnSelected();
	}

	// Token: 0x0600760F RID: 30223 RVA: 0x002C956D File Offset: 0x002C776D
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool handleDirtyUpdateDefault()
	{
		if (!this.IsDirty)
		{
			return false;
		}
		this.IsDirty = false;
		this.RefreshBindings();
		return true;
	}

	// Token: 0x06007610 RID: 30224 RVA: 0x002C9587 File Offset: 0x002C7787
	public virtual bool ParseAttribute(string _name, string _value)
	{
		if (_name == "always_update")
		{
			StringParsers.TryParseBool(_value, out this.AlwaysUpdate);
			return true;
		}
		return false;
	}

	// Token: 0x06007611 RID: 30225 RVA: 0x002C95A8 File Offset: 0x002C77A8
	public bool GetBindingValue(ref string _value, string _bindingName)
	{
		bool bindingValueInternal;
		try
		{
			bindingValueInternal = this.GetBindingValueInternal(ref _value, _bindingName);
		}
		catch
		{
			Log.Error("Unhandled exception in GetBindingValue. Binding name: " + _bindingName + ", hierarchy: " + this.GetXuiHierarchy());
			throw;
		}
		return bindingValueInternal;
	}

	// Token: 0x17000DFE RID: 3582
	// (get) Token: 0x06007612 RID: 30226 RVA: 0x002C95F0 File Offset: 0x002C77F0
	[XuiXmlBinding("is_online")]
	public bool IsOnline
	{
		get
		{
			return PlatformManager.MultiPlatform.User.UserStatus == EUserStatus.LoggedIn;
		}
	}

	// Token: 0x17000DFF RID: 3583
	// (get) Token: 0x06007613 RID: 30227 RVA: 0x002C9604 File Offset: 0x002C7804
	[XuiXmlBinding("system_time")]
	public DateTime SystemTime
	{
		get
		{
			return DateTime.Now;
		}
	}

	// Token: 0x17000E00 RID: 3584
	// (get) Token: 0x06007614 RID: 30228 RVA: 0x002C960B File Offset: 0x002C780B
	[XuiXmlBinding("gamelanguage")]
	public string Language
	{
		get
		{
			return Localization.ActiveLanguage;
		}
	}

	// Token: 0x06007615 RID: 30229 RVA: 0x002C9614 File Offset: 0x002C7814
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual bool GetBindingValueInternal(ref string _value, string _bindingName)
	{
		uint num = <PrivateImplementationDetails>.ComputeStringHash(_bindingName);
		if (num <= 2577987401U)
		{
			if (num <= 820250566U)
			{
				if (num <= 364418046U)
				{
					if (num != 23126121U)
					{
						if (num == 364418046U)
						{
							if (_bindingName == "is_map_enabled")
							{
								_value = World.MapEnabled.ToString();
								return true;
							}
						}
					}
					else if (_bindingName == "is_challenge_enabled")
					{
						_value = (ChallengeJournal.AllowChallenges || World.BiomeProgressionEnabled).ToString();
						return true;
					}
				}
				else if (num != 470361894U)
				{
					if (num == 820250566U)
					{
						if (_bindingName == "is_unityeditor")
						{
							_value = "false";
							return true;
						}
					}
				}
				else if (_bindingName == "version_long")
				{
					_value = Constants.cVersionInformation.LongString;
					return true;
				}
			}
			else if (num <= 1573359332U)
			{
				if (num != 1383400110U)
				{
					if (num == 1573359332U)
					{
						if (_bindingName == "is_playtesting")
						{
							_value = GameUtils.IsPlaytesting().ToString();
							return true;
						}
					}
				}
				else if (_bindingName == "is_world_loaded")
				{
					_value = (GameManager.Instance.World != null).ToString();
					return true;
				}
			}
			else if (num != 1899437583U)
			{
				if (num == 2577987401U)
				{
					if (_bindingName == "is_editmode")
					{
						_value = GameManager.Instance.IsEditMode().ToString();
						return true;
					}
				}
			}
			else if (_bindingName == "is_modal")
			{
				_value = this.WindowGroup.isModal.ToString();
				return true;
			}
		}
		else if (num <= 2934648263U)
		{
			if (num <= 2759425756U)
			{
				if (num != 2745931225U)
				{
					if (num == 2759425756U)
					{
						if (_bindingName == "is_prefab_editor")
						{
							_value = PrefabEditModeManager.Instance.IsActive().ToString();
							return true;
						}
					}
				}
				else if (_bindingName == "is_server")
				{
					_value = SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer.ToString();
					return true;
				}
			}
			else if (num != 2799769034U)
			{
				if (num == 2934648263U)
				{
					if (_bindingName == "is_console")
					{
						_value = (DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5).IsCurrent().ToString();
						return true;
					}
				}
			}
			else if (_bindingName == "is_ps5")
			{
				_value = DeviceFlag.PS5.IsCurrent().ToString();
				return true;
			}
		}
		else if (num <= 3445481009U)
		{
			if (num != 2963904327U)
			{
				if (num == 3445481009U)
				{
					if (_bindingName == "is_controller_input")
					{
						this.registerForInputStyleChanges();
						_value = (this.lastInputStyle != PlayerInputManager.InputStyle.Keyboard).ToString();
						return true;
					}
				}
			}
			else if (_bindingName == "is_release")
			{
				_value = "true";
				return true;
			}
		}
		else if (num != 3556752319U)
		{
			if (num == 4180283068U)
			{
				if (_bindingName == "inputstyle")
				{
					this.registerForInputStyleChanges();
					_value = this.lastInputStyle.ToStringCached<PlayerInputManager.InputStyle>();
					return true;
				}
			}
		}
		else if (_bindingName == "is_creative")
		{
			_value = (GameStats.GetBool(EnumGameStats.IsCreativeMenuEnabled) || GamePrefs.GetBool(EnumGamePrefs.CreativeMenuEnabled)).ToString();
			return true;
		}
		return false;
	}

	// Token: 0x06007616 RID: 30230 RVA: 0x002C99C8 File Offset: 0x002C7BC8
	public void RefreshBindingsSelfAndChildren()
	{
		for (int i = 0; i < this.children.Count; i++)
		{
			this.children[i].RefreshBindingsSelfAndChildren();
		}
		this.Bindings.RefreshBindings();
	}

	// Token: 0x06007617 RID: 30231 RVA: 0x002C9A07 File Offset: 0x002C7C07
	public void RefreshBindings()
	{
		this.Bindings.RefreshBindings();
	}

	// Token: 0x06007618 RID: 30232 RVA: 0x002C9A14 File Offset: 0x002C7C14
	public virtual void Cleanup()
	{
		foreach (XUiController xuiController in this.children)
		{
			xuiController.Cleanup();
		}
		if (this.registeredForInputStyleChanges)
		{
			IPlatform nativePlatform = PlatformManager.NativePlatform;
			if (((nativePlatform != null) ? nativePlatform.Input : null) != null)
			{
				PlatformManager.NativePlatform.Input.OnLastInputStyleChanged -= this.OnLastInputStyleChanged;
			}
		}
		XUiView xuiView = this.ViewComponent;
		if (xuiView == null)
		{
			return;
		}
		xuiView.Cleanup();
	}

	// Token: 0x06007619 RID: 30233 RVA: 0x002C9AAC File Offset: 0x002C7CAC
	public void FindNavigatableChildren(List<XUiView> _views)
	{
		foreach (XUiController xuiController in this.children)
		{
			if (xuiController.viewComponent.IsNavigatable)
			{
				_views.Add(xuiController.viewComponent);
			}
			xuiController.FindNavigatableChildren(_views);
		}
	}

	// Token: 0x0600761A RID: 30234 RVA: 0x002C9B18 File Offset: 0x002C7D18
	public bool TryFindFirstNavigableView(out XUiView _foundView)
	{
		_foundView = null;
		bool isActiveInHierarchy = this.ViewComponent.IsActiveInHierarchy;
		if (this.ViewComponent.IsNavigatable && this.ViewComponent.IsVisible && isActiveInHierarchy)
		{
			_foundView = this.ViewComponent;
			return true;
		}
		if (!isActiveInHierarchy)
		{
			return false;
		}
		using (List<XUiController>.Enumerator enumerator = this.children.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.TryFindFirstNavigableView(out _foundView))
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x0600761B RID: 30235 RVA: 0x002C9BB0 File Offset: 0x002C7DB0
	public bool SelectCursorElement(bool _withDelay = false, bool _overrideCursorMode = false)
	{
		if (this.ViewComponent == null)
		{
			return false;
		}
		CursorControllerAbs cursorController = this.xui.playerUI.CursorController;
		if (cursorController.CursorModeActive && !_overrideCursorMode)
		{
			return false;
		}
		XUiView xuiView;
		this.TryFindFirstNavigableView(out xuiView);
		if (xuiView == null)
		{
			return false;
		}
		if (_withDelay)
		{
			cursorController.SetNavigationTargetLater(xuiView);
		}
		else
		{
			cursorController.SetNavigationTarget(xuiView);
		}
		return true;
	}

	// Token: 0x0600761C RID: 30236 RVA: 0x002C9C08 File Offset: 0x002C7E08
	public void SetAllChildrenDirty()
	{
		for (int i = 0; i < this.children.Count; i++)
		{
			this.children[i].SetAllChildrenDirty();
		}
		XUiView xuiView = this.viewComponent;
		if (xuiView != null)
		{
			xuiView.SetDirty();
		}
		this.IsDirty = true;
	}

	// Token: 0x17000E01 RID: 3585
	// (get) Token: 0x0600761D RID: 30237 RVA: 0x002C9C54 File Offset: 0x002C7E54
	public PlayerInputManager.InputStyle CurrentInputStyle
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return this.lastInputStyle;
		}
	}

	// Token: 0x0600761E RID: 30238 RVA: 0x002C9C5C File Offset: 0x002C7E5C
	[PublicizedFrom(EAccessModifier.Protected)]
	public void registerForInputStyleChanges()
	{
		if (this.registeredForInputStyleChanges)
		{
			return;
		}
		this.registeredForInputStyleChanges = true;
		PlatformManager.NativePlatform.Input.OnLastInputStyleChanged += this.OnLastInputStyleChanged;
	}

	// Token: 0x0600761F RID: 30239 RVA: 0x002C9C89 File Offset: 0x002C7E89
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnLastInputStyleChanged(PlayerInputManager.InputStyle _style)
	{
		this.curInputStyle = _style;
		this.forceInputStyleChange = true;
	}

	// Token: 0x06007620 RID: 30240 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void inputStyleChanged(PlayerInputManager.InputStyle _oldStyle, PlayerInputManager.InputStyle _newStyle)
	{
	}

	// Token: 0x06007621 RID: 30241 RVA: 0x002C9C9C File Offset: 0x002C7E9C
	public void ForceInputStyleChange(PlayerInputManager.InputStyle _oldStyle, PlayerInputManager.InputStyle _newStyle)
	{
		if (this.registeredForInputStyleChanges)
		{
			this.inputStyleChanged(_oldStyle, _newStyle);
		}
		foreach (XUiController xuiController in this.children)
		{
			xuiController.ForceInputStyleChange(_oldStyle, _newStyle);
		}
	}

	// Token: 0x17000E02 RID: 3586
	// (get) Token: 0x06007622 RID: 30242 RVA: 0x0012BD11 File Offset: 0x00129F11
	public XUiController Controller
	{
		get
		{
			return this;
		}
	}

	// Token: 0x06007623 RID: 30243 RVA: 0x002C9D00 File Offset: 0x002C7F00
	public string GetXuiHierarchy()
	{
		return XUiUtils.GetXuiHierarchy(this);
	}

	// Token: 0x0400577C RID: 22396
	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiView viewComponent;

	// Token: 0x0400577D RID: 22397
	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiController parent;

	// Token: 0x0400577E RID: 22398
	[PublicizedFrom(EAccessModifier.Protected)]
	public readonly List<XUiController> children = new List<XUiController>();

	// Token: 0x0400577F RID: 22399
	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiWindowGroup windowGroup;

	// Token: 0x04005780 RID: 22400
	public bool AlwaysUpdate;

	// Token: 0x04005781 RID: 22401
	public bool IsDirty;

	// Token: 0x04005782 RID: 22402
	public object CustomData;

	// Token: 0x04005783 RID: 22403
	public readonly ObservableDictionary<string, object> CustomAttributes = new ObservableDictionary<string, object>();

	// Token: 0x04005784 RID: 22404
	public XUi xui;

	// Token: 0x04005785 RID: 22405
	[PublicizedFrom(EAccessModifier.Private)]
	public ProfilerMarker pmControllerUpdate = new ProfilerMarker("XC.Update");

	// Token: 0x04005786 RID: 22406
	[PublicizedFrom(EAccessModifier.Private)]
	public ProfilerMarker pmVcUpdate = new ProfilerMarker("VC");

	// Token: 0x04005787 RID: 22407
	[PublicizedFrom(EAccessModifier.Private)]
	public ProfilerMarker pmVcNamedUpdate;

	// Token: 0x04005794 RID: 22420
	public readonly BindingsManager Bindings = new BindingsManager();

	// Token: 0x04005795 RID: 22421
	[PublicizedFrom(EAccessModifier.Private)]
	public bool forceInputStyleChange;

	// Token: 0x04005796 RID: 22422
	[PublicizedFrom(EAccessModifier.Private)]
	public PlayerInputManager.InputStyle lastInputStyle = PlayerInputManager.InputStyle.Count;

	// Token: 0x04005797 RID: 22423
	[PublicizedFrom(EAccessModifier.Private)]
	public PlayerInputManager.InputStyle curInputStyle;

	// Token: 0x04005798 RID: 22424
	[PublicizedFrom(EAccessModifier.Private)]
	public bool registeredForInputStyleChanges;
}
