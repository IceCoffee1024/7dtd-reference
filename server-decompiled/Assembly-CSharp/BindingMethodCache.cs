using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x0200111D RID: 4381
public class BindingMethodCache
{
	// Token: 0x1700104D RID: 4173
	// (get) Token: 0x06008ABB RID: 35515 RVA: 0x00350845 File Offset: 0x0034EA45
	public static BindingMethodCache Instance
	{
		get
		{
			BindingMethodCache bindingMethodCache;
			if ((bindingMethodCache = BindingMethodCache.instance) == null)
			{
				bindingMethodCache = (BindingMethodCache.instance = new BindingMethodCache());
			}
			return bindingMethodCache;
		}
	}

	// Token: 0x06008ABC RID: 35516 RVA: 0x0035085C File Offset: 0x0034EA5C
	[PublicizedFrom(EAccessModifier.Private)]
	public BindingMethodCache.BindingMethodTypeCache getCacheForType(Type _type)
	{
		BindingMethodCache.BindingMethodTypeCache bindingMethodTypeCache;
		if (!this.cachePerType.TryGetValue(_type, out bindingMethodTypeCache))
		{
			this.mswInit.Start();
			bindingMethodTypeCache = new BindingMethodCache.BindingMethodTypeCache(_type, this);
			this.mswInit.Stop();
			this.cachePerType[_type] = bindingMethodTypeCache;
		}
		return bindingMethodTypeCache;
	}

	// Token: 0x06008ABD RID: 35517 RVA: 0x003508A8 File Offset: 0x0034EAA8
	public void RegisterCustomBindingMethod(string _bindingName, MethodInfo _method)
	{
		if (string.IsNullOrEmpty(_bindingName))
		{
			Log.Error(string.Concat(new string[]
			{
				"[XUi] Registering custom binding method for '",
				_bindingName,
				"' failed: Binding name has to be non-empty. Method: ",
				_method.DeclaringType.FullName,
				".",
				_method.Name
			}));
		}
		if (!_method.IsStatic)
		{
			Log.Error(string.Concat(new string[]
			{
				"[XUi] Registering custom binding method for '",
				_bindingName,
				"' failed: Method has to be static. Method: ",
				_method.DeclaringType.FullName,
				".",
				_method.Name
			}));
			return;
		}
		ParameterInfo[] parameters = _method.GetParameters();
		if (parameters.Length != 1 || !typeof(XUiController).IsAssignableFrom(parameters[0].ParameterType))
		{
			Log.Error(string.Concat(new string[]
			{
				"[XUi] Registering custom binding method for '",
				_bindingName,
				"' failed: Methods have to take exactly one parameter with the type inheriting from XUiController. Method: ",
				_method.DeclaringType.FullName,
				".",
				_method.Name
			}));
			return;
		}
		Type parameterType = parameters[0].ParameterType;
		XuiBindingDelegate xuiBindingDelegate;
		XuiBindingBoxWriterDelegate xuiBindingBoxWriterDelegate;
		Func<object> func;
		if (!BindingMethodCache.tryGetBindingObjectDelegate(_method, out xuiBindingDelegate, out xuiBindingBoxWriterDelegate, out func))
		{
			return;
		}
		Dictionary<string, XuiBindingDelegate> dictionary;
		if (!this.customBindingDelegates.TryGetValue(parameterType, out dictionary))
		{
			dictionary = new Dictionary<string, XuiBindingDelegate>();
			this.customBindingDelegates[parameterType] = dictionary;
		}
		if (!dictionary.TryAdd(_bindingName, xuiBindingDelegate))
		{
			Log.Warning(string.Concat(new string[]
			{
				"[XUi] Registering custom binding method for '",
				_bindingName,
				"' failed: Custom binding with that name already registered. Method: ",
				_method.DeclaringType.FullName,
				".",
				_method.Name
			}));
		}
	}

	// Token: 0x06008ABE RID: 35518 RVA: 0x00350A3E File Offset: 0x0034EC3E
	public bool TryGetBindingDelegate(XUiController _controller, string _bindingName, out XuiBindingDelegate _bindingDelegate)
	{
		return this.getCacheForType(_controller.GetType()).TryGetBindingDelegate(_bindingName, out _bindingDelegate);
	}

	// Token: 0x06008ABF RID: 35519 RVA: 0x00350A53 File Offset: 0x0034EC53
	public bool TryGetBindingData(XUiController _controller, string _bindingName, out BindingMethodCache.BindingMethodData _data)
	{
		return this.getCacheForType(_controller.GetType()).TryGetBindingData(_bindingName, out _data);
	}

	// Token: 0x06008AC0 RID: 35520 RVA: 0x00350A68 File Offset: 0x0034EC68
	public void LogInitTotal()
	{
		Log.Out(string.Format("[XUi] BindingMethodCache total init time: {0:F3} ms", (float)this.mswInit.ElapsedMicroseconds / 1000f));
	}

	// Token: 0x06008AC1 RID: 35521 RVA: 0x00350A90 File Offset: 0x0034EC90
	[PublicizedFrom(EAccessModifier.Private)]
	public static bool tryGetBindingObjectDelegate(MethodInfo _method, out XuiBindingDelegate _func, out XuiBindingBoxWriterDelegate _boxWriter, out Func<object> _createBox)
	{
		_func = null;
		_boxWriter = null;
		_createBox = null;
		if (_method == null)
		{
			Log.Error("[XUi] Failed creating binding method wrapper: MethodInfo null");
			return false;
		}
		Type returnType = _method.ReturnType;
		if (returnType == typeof(void))
		{
			Log.Error(string.Concat(new string[]
			{
				"[XUi] Failed creating binding method wrapper: Method has no return value (",
				_method.DeclaringType.FullName,
				".",
				_method.Name,
				")"
			}));
			return false;
		}
		Type type = (_method.IsStatic ? _method.GetParameters()[0].ParameterType : _method.DeclaringType);
		MethodInfo methodInfo;
		if (returnType == typeof(bool))
		{
			methodInfo = new Func<MethodInfo, XuiBindingDelegate>(BindingMethodCache.<tryGetBindingObjectDelegate>g__GetBindingObjectDelegateCoreBool|18_1<XUiController>).Method.GetGenericMethodDefinition().MakeGenericMethod(new Type[] { type });
		}
		else if (returnType == typeof(int))
		{
			methodInfo = new Func<MethodInfo, XuiBindingDelegate>(BindingMethodCache.<tryGetBindingObjectDelegate>g__GetBindingObjectDelegateCoreInt|18_2<XUiController>).Method.GetGenericMethodDefinition().MakeGenericMethod(new Type[] { type });
		}
		else if (returnType.IsEnum)
		{
			methodInfo = new Func<MethodInfo, XuiBindingDelegate>(BindingMethodCache.<tryGetBindingObjectDelegate>g__GetBindingObjectDelegateCoreEnum|18_3<XUiController, int>).Method.GetGenericMethodDefinition().MakeGenericMethod(new Type[] { type, returnType });
		}
		else
		{
			methodInfo = new Func<MethodInfo, XuiBindingDelegate>(BindingMethodCache.<tryGetBindingObjectDelegate>g__GetBindingObjectDelegateCoreGeneric|18_0<XUiController, object>).Method.GetGenericMethodDefinition().MakeGenericMethod(new Type[] { type, returnType });
		}
		_func = (XuiBindingDelegate)methodInfo.Invoke(null, new object[] { _method });
		if (BindingMethodCache.reusableBoxStructTypes.Contains(returnType))
		{
			ValueTuple<XuiBindingBoxWriterDelegate, Func<object>> valueTuple = (ValueTuple<XuiBindingBoxWriterDelegate, Func<object>>)new Func<MethodInfo, ValueTuple<XuiBindingBoxWriterDelegate, Func<object>>>(BindingMethodCache.<tryGetBindingObjectDelegate>g__GetBindingBoxWriterCore|18_4<XUiController, int>).Method.GetGenericMethodDefinition().MakeGenericMethod(new Type[] { type, returnType }).Invoke(null, new object[] { _method });
			XuiBindingBoxWriterDelegate item = valueTuple.Item1;
			Func<object> item2 = valueTuple.Item2;
			_boxWriter = item;
			_createBox = item2;
		}
		return true;
	}

	// Token: 0x06008AC4 RID: 35524 RVA: 0x00350D9D File Offset: 0x0034EF9D
	[CompilerGenerated]
	[PublicizedFrom(EAccessModifier.Internal)]
	public static XuiBindingDelegate <tryGetBindingObjectDelegate>g__GetBindingObjectDelegateCoreGeneric|18_0<TController, TValue>(MethodInfo _methodInner) where TController : XUiController
	{
		Func<TController, TValue> typedFunc = (Func<TController, TValue>)Delegate.CreateDelegate(typeof(Func<TController, TValue>), _methodInner);
		return (XUiController _instance) => typedFunc((TController)((object)_instance));
	}

	// Token: 0x06008AC5 RID: 35525 RVA: 0x00350DCA File Offset: 0x0034EFCA
	[CompilerGenerated]
	[PublicizedFrom(EAccessModifier.Internal)]
	public static XuiBindingDelegate <tryGetBindingObjectDelegate>g__GetBindingObjectDelegateCoreBool|18_1<TController>(MethodInfo _methodInner) where TController : XUiController
	{
		Func<TController, bool> typedFunc = (Func<TController, bool>)Delegate.CreateDelegate(typeof(Func<TController, bool>), _methodInner);
		return delegate(XUiController _instance)
		{
			if (!typedFunc((TController)((object)_instance)))
			{
				return BindingMethodCache.boxedFalse;
			}
			return BindingMethodCache.boxedTrue;
		};
	}

	// Token: 0x06008AC6 RID: 35526 RVA: 0x00350DF7 File Offset: 0x0034EFF7
	[CompilerGenerated]
	[PublicizedFrom(EAccessModifier.Internal)]
	public static XuiBindingDelegate <tryGetBindingObjectDelegate>g__GetBindingObjectDelegateCoreInt|18_2<TController>(MethodInfo _methodInner) where TController : XUiController
	{
		Func<TController, int> typedFunc = (Func<TController, int>)Delegate.CreateDelegate(typeof(Func<TController, int>), _methodInner);
		return delegate(XUiController _instance)
		{
			int num = typedFunc((TController)((object)_instance));
			object obj;
			if (num != 0)
			{
				if (num != 1)
				{
					obj = num;
				}
				else
				{
					obj = BindingMethodCache.boxed1;
				}
			}
			else
			{
				obj = BindingMethodCache.boxed0;
			}
			return obj;
		};
	}

	// Token: 0x06008AC7 RID: 35527 RVA: 0x00350E24 File Offset: 0x0034F024
	[CompilerGenerated]
	[PublicizedFrom(EAccessModifier.Internal)]
	public static XuiBindingDelegate <tryGetBindingObjectDelegate>g__GetBindingObjectDelegateCoreEnum|18_3<TController, TEnum>(MethodInfo _methodInner) where TController : XUiController
	{
		Func<TController, TEnum> typedFunc = (Func<TController, TEnum>)Delegate.CreateDelegate(typeof(Func<TController, TEnum>), _methodInner);
		return (XUiController _instance) => EnumBoxCache<TEnum>.Instance.GetBoxed(typedFunc((TController)((object)_instance)));
	}

	// Token: 0x06008AC8 RID: 35528 RVA: 0x00350E54 File Offset: 0x0034F054
	[CompilerGenerated]
	[PublicizedFrom(EAccessModifier.Internal)]
	public unsafe static ValueTuple<XuiBindingBoxWriterDelegate, Func<object>> <tryGetBindingObjectDelegate>g__GetBindingBoxWriterCore|18_4<TController, TValue>(MethodInfo _methodInner) where TController : XUiController where TValue : struct
	{
		Func<TController, TValue> typedFunc = (Func<TController, TValue>)Delegate.CreateDelegate(typeof(Func<TController, TValue>), _methodInner);
		XuiBindingBoxWriterDelegate xuiBindingBoxWriterDelegate = delegate(XUiController _instance, object _box)
		{
			*Unsafe.Unbox<TValue>(_box) = typedFunc((TController)((object)_instance));
		};
		Func<object> func = () => default(TValue);
		return new ValueTuple<XuiBindingBoxWriterDelegate, Func<object>>(xuiBindingBoxWriterDelegate, func);
	}

	// Token: 0x0400673A RID: 26426
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly MicroStopwatch mswInit = new MicroStopwatch(false);

	// Token: 0x0400673B RID: 26427
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly Dictionary<Type, BindingMethodCache.BindingMethodTypeCache> cachePerType = new Dictionary<Type, BindingMethodCache.BindingMethodTypeCache>(128);

	// Token: 0x0400673C RID: 26428
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly Dictionary<Type, Dictionary<string, XuiBindingDelegate>> customBindingDelegates = new Dictionary<Type, Dictionary<string, XuiBindingDelegate>>();

	// Token: 0x0400673D RID: 26429
	[PublicizedFrom(EAccessModifier.Private)]
	public static BindingMethodCache instance;

	// Token: 0x0400673E RID: 26430
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly object boxed0 = 0;

	// Token: 0x0400673F RID: 26431
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly object boxed1 = 1;

	// Token: 0x04006740 RID: 26432
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly object boxedFalse = false;

	// Token: 0x04006741 RID: 26433
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly object boxedTrue = true;

	// Token: 0x04006742 RID: 26434
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly HashSet<Type> reusableBoxStructTypes = new HashSet<Type>
	{
		typeof(Color),
		typeof(Color32),
		typeof(Vector2),
		typeof(Vector3),
		typeof(Vector4),
		typeof(Quaternion),
		typeof(Vector2i),
		typeof(Vector3i),
		typeof(Vector2Int),
		typeof(Vector3Int)
	};

	// Token: 0x0200111E RID: 4382
	public class BindingMethodData
	{
		// Token: 0x06008AC9 RID: 35529 RVA: 0x00350EA3 File Offset: 0x0034F0A3
		public BindingMethodData(string _definingController, XuiBindingDelegate _delegate, XuiBindingBoxWriterDelegate _boxWriter = null, Func<object> _createBox = null)
		{
			this.DefiningController = _definingController;
			this.Delegate = _delegate;
			this.BoxWriter = _boxWriter;
			this.CreateBox = _createBox;
		}

		// Token: 0x04006743 RID: 26435
		public readonly string DefiningController;

		// Token: 0x04006744 RID: 26436
		public readonly XuiBindingDelegate Delegate;

		// Token: 0x04006745 RID: 26437
		public readonly XuiBindingBoxWriterDelegate BoxWriter;

		// Token: 0x04006746 RID: 26438
		public readonly Func<object> CreateBox;
	}

	// Token: 0x0200111F RID: 4383
	public class BindingMethodTypeCache
	{
		// Token: 0x06008ACA RID: 35530 RVA: 0x00350EC8 File Offset: 0x0034F0C8
		public BindingMethodTypeCache(Type _controllerType, BindingMethodCache _owner)
		{
			this.controllerType = _controllerType;
			this.initCacheForController(_owner);
		}

		// Token: 0x06008ACB RID: 35531 RVA: 0x00350EF0 File Offset: 0x0034F0F0
		[PublicizedFrom(EAccessModifier.Private)]
		public void initCacheForController(BindingMethodCache _owner)
		{
			if (this.controllerType.BaseType != null)
			{
				_owner.getCacheForType(this.controllerType.BaseType).methods.CopyTo<string, BindingMethodCache.BindingMethodData>(this.methods, false);
			}
			ReflectionHelpers.GetMethodsWithAttribute<XuiXmlBindingAttribute>(this.controllerType, new Action<MethodInfo, bool, XuiXmlBindingAttribute>(this.<initCacheForController>g__MethodFoundCallback|3_1), true, true, true);
			ReflectionHelpers.GetPropertiesWithAttribute<XuiXmlBindingAttribute>(this.controllerType, new Action<PropertyInfo, bool, XuiXmlBindingAttribute>(this.<initCacheForController>g__PropertyFoundCallback|3_0), true, true, true);
			Dictionary<string, XuiBindingDelegate> dictionary;
			if (_owner.customBindingDelegates.TryGetValue(this.controllerType, out dictionary))
			{
				foreach (KeyValuePair<string, XuiBindingDelegate> keyValuePair in dictionary)
				{
					string text;
					XuiBindingDelegate xuiBindingDelegate;
					keyValuePair.Deconstruct(out text, out xuiBindingDelegate);
					string text2 = text;
					XuiBindingDelegate xuiBindingDelegate2 = xuiBindingDelegate;
					BindingMethodCache.BindingMethodData bindingMethodData;
					if (this.methods.TryGetValue(text2, out bindingMethodData))
					{
						Log.Warning(string.Concat(new string[] { "[XUi] Custom binding overriding overriding existing (", bindingMethodData.DefiningController, ") binding definition of '", text2, "'" }));
					}
					this.methods[text2] = new BindingMethodCache.BindingMethodData("<Custom>", xuiBindingDelegate2, null, null);
				}
			}
		}

		// Token: 0x06008ACC RID: 35532 RVA: 0x0035102C File Offset: 0x0034F22C
		public bool TryGetBindingDelegate(string _bindingName, out XuiBindingDelegate _bindingDelegate)
		{
			BindingMethodCache.BindingMethodData bindingMethodData;
			if (this.methods.TryGetValue(_bindingName, out bindingMethodData))
			{
				_bindingDelegate = bindingMethodData.Delegate;
				return true;
			}
			_bindingDelegate = null;
			return false;
		}

		// Token: 0x06008ACD RID: 35533 RVA: 0x00351057 File Offset: 0x0034F257
		public bool TryGetBindingData(string _bindingName, out BindingMethodCache.BindingMethodData _data)
		{
			return this.methods.TryGetValue(_bindingName, out _data);
		}

		// Token: 0x06008ACE RID: 35534 RVA: 0x00351068 File Offset: 0x0034F268
		[CompilerGenerated]
		[PublicizedFrom(EAccessModifier.Private)]
		public void <initCacheForController>g__PropertyFoundCallback|3_0(PropertyInfo _property, bool _hasMultiple, XuiXmlBindingAttribute _bindingAttribute)
		{
			MethodInfo getMethod = _property.GetGetMethod(true);
			if (getMethod == null)
			{
				Log.Error(string.Concat(new string[]
				{
					"[XUi] Failed creating binding property wrapper: Property has no getter (",
					_property.DeclaringType.FullName,
					".",
					_property.Name,
					")"
				}));
			}
			this.<initCacheForController>g__MethodFoundCallback|3_1(getMethod, _hasMultiple, _bindingAttribute);
		}

		// Token: 0x06008ACF RID: 35535 RVA: 0x003510D0 File Offset: 0x0034F2D0
		[CompilerGenerated]
		[PublicizedFrom(EAccessModifier.Private)]
		public void <initCacheForController>g__MethodFoundCallback|3_1(MethodInfo _method, bool _hasMultiple, XuiXmlBindingAttribute _bindingAttribute)
		{
			if (_method.IsStatic)
			{
				Log.Error("[XUi] XML binding has to be non-static! " + _method.DeclaringType.FullName + "." + _method.Name);
				return;
			}
			if (_method.GetParameters().Length != 0)
			{
				Log.Error(string.Concat(new string[]
				{
					"[XUi] Failed creating binding method wrapper: Method has parameters (",
					_method.DeclaringType.FullName,
					".",
					_method.Name,
					")"
				}));
				return;
			}
			XuiBindingDelegate xuiBindingDelegate;
			XuiBindingBoxWriterDelegate xuiBindingBoxWriterDelegate;
			Func<object> func;
			if (!BindingMethodCache.tryGetBindingObjectDelegate(_method, out xuiBindingDelegate, out xuiBindingBoxWriterDelegate, out func))
			{
				return;
			}
			BindingMethodCache.BindingMethodData bindingMethodData = new BindingMethodCache.BindingMethodData(_method.DeclaringType.FullName, xuiBindingDelegate, xuiBindingBoxWriterDelegate, func);
			BindingMethodCache.BindingMethodData bindingMethodData2;
			if (this.methods.TryGetValue(_bindingAttribute.BindingName, out bindingMethodData2))
			{
				Log.Warning(string.Concat(new string[] { "[XUi] Child class (", bindingMethodData.DefiningController, ") overriding parent (", bindingMethodData2.DefiningController, ") binding definition of '", _bindingAttribute.BindingName, "'" }));
			}
			this.methods[_bindingAttribute.BindingName] = bindingMethodData;
		}

		// Token: 0x04006747 RID: 26439
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly Type controllerType;

		// Token: 0x04006748 RID: 26440
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly Dictionary<string, BindingMethodCache.BindingMethodData> methods = new Dictionary<string, BindingMethodCache.BindingMethodData>(64, StringComparer.Ordinal);
	}
}
