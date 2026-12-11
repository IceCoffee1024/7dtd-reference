using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using NCalc;
using Unity.Profiling;

// Token: 0x02001109 RID: 4361
public class BindingInfoNcalc : IBindingInstance, IBindingNcalc
{
	// Token: 0x06008A62 RID: 35426 RVA: 0x0034F18C File Offset: 0x0034D38C
	public static bool IsFullNcalcBinding(string _input)
	{
		if (!BindingInfoNcalc.fullBinding.IsMatch(_input))
		{
			return false;
		}
		int num = 0;
		for (int i = 2; i < _input.Length - 1; i++)
		{
			if (_input[i] == '{')
			{
				num++;
			}
			else if (_input[i] == '}')
			{
				num--;
			}
			if (num < 0)
			{
				return false;
			}
		}
		return num <= 0;
	}

	// Token: 0x06008A63 RID: 35427 RVA: 0x0034F1EC File Offset: 0x0034D3EC
	public BindingInfoNcalc(IXUiElement _targetViewOrTween, string _attribute, string _sourceString)
	{
		this.targetViewOrTween = _targetViewOrTween;
		this.attributeName = _attribute;
		this.sourceString = _sourceString;
		this.pmRefreshValueCompleteSourceText = new ProfilerMarker(_sourceString);
		int num = 1;
		if (_sourceString[1] == '%' || _sourceString[1] == '#')
		{
			num++;
		}
		string text = _sourceString.Substring(num, _sourceString.Length - num - 1);
		Match match = BindingInfoNcalc.singleIdentifierExpression.Match(text);
		if (match.Success)
		{
			string value = match.Groups[1].Value;
			this.singleIdentifierBinding = true;
			if (!this.FindParameter(value, out this.currentValue))
			{
				if (XUiFromXml.DebugXuiLoading != XUiFromXml.DebugLevel.Off)
				{
					Log.Warning("[XUi] Binding name '" + value + "' not found! Hierarchy: " + this.xuiHierarchy());
				}
				return;
			}
		}
		else
		{
			this.expression = new Expression(text, EvaluateOptions.NoCache | EvaluateOptions.UseDoubleForAbsFunction | EvaluateOptions.ReuseInstances)
			{
				Parameters = this.expressionParamDict
			};
			this.expression.EvaluateFunction += this.nCalcEvaluateFunction;
			this.expression.EvaluateParameter += this.nCalcEvaluateParameter;
			this.IsInitializing = true;
			this.currentValue = this.evaluateExpression();
			this.IsInitializing = false;
		}
		if (this.currentValue == null)
		{
			this.expression = null;
			Log.Error(string.Concat(new string[]
			{
				"[XUi] Failed evaluating binding expression, result is null. Binding ",
				this.attributeName,
				"=\"",
				this.sourceString,
				"\", view hierarchy: ",
				this.xuiHierarchy()
			}));
			return;
		}
		this.<.ctor>g__BindToController|16_0();
		Type type = this.currentValue.GetType();
		ParsingMethodCache.ParsingMethodData parsingMethodData;
		if (ParsingMethodCache.Instance.TryGetParsingDelegate(this.targetViewOrTween, this.attributeName, out parsingMethodData))
		{
			if (parsingMethodData.TryGetDelegateForSourceType(type, out this.targetParsingDelegate))
			{
				this.targetParsingElement = this.targetViewOrTween;
				return;
			}
			Log.Error(string.Concat(new string[]
			{
				"[XUi] Failed mapping binding to parser on view, no conversion possible. Binding ",
				this.attributeName,
				"=\"",
				this.sourceString,
				"\", binding result type ",
				type.FullName,
				", parser native type ",
				parsingMethodData.NativeParseType.FullName,
				", view hierarchy: ",
				this.xuiHierarchy()
			}));
			this.expression = null;
			return;
		}
		else
		{
			if (this.targetViewOrTween is XUiTweenAbs)
			{
				Log.Error("[XUi] Failed mapping binding to parser on XUiTween, no parse found for attribute name '" + this.attributeName + "', view hierarchy: " + this.xuiHierarchy());
				this.expression = null;
				return;
			}
			ParsingMethodCache.ParsingMethodData parsingMethodData2;
			if (!ParsingMethodCache.Instance.TryGetParsingDelegate(this.targetViewOrTween.Controller, this.attributeName, out parsingMethodData2))
			{
				this.targetParsingElement = this.targetViewOrTween.Controller;
				return;
			}
			if (parsingMethodData2.TryGetDelegateForSourceType(type, out this.targetParsingDelegate))
			{
				this.targetParsingElement = this.targetViewOrTween.Controller;
				return;
			}
			Log.Error(string.Concat(new string[]
			{
				"[XUi] Failed mapping binding to parser on controller, no conversion possible. Binding ",
				this.attributeName,
				"=\"",
				this.sourceString,
				"\", binding result type ",
				type.FullName,
				", parser native type ",
				parsingMethodData2.NativeParseType.FullName,
				", view hierarchy: ",
				this.xuiHierarchy()
			}));
			this.expression = null;
			return;
		}
	}

	// Token: 0x06008A64 RID: 35428 RVA: 0x0034F598 File Offset: 0x0034D798
	public void RefreshValue()
	{
		if ((this.singleIdentifierBinding && this.variables.Count == 0) || (this.expression == null && !this.singleIdentifierBinding))
		{
			return;
		}
		using (this.pmRefreshValueComplete.Auto())
		{
			using (this.pmRefreshValueCompleteSourceText.Auto())
			{
				bool flag = this.usesIndeterministicFunctions;
				using (this.pmRefreshBindings.Auto())
				{
					for (int i = 0; i < this.variables.Count; i++)
					{
						flag |= this.variables[i].RefreshValue();
					}
				}
				if (this.singleIdentifierBinding)
				{
					this.currentValue = this.variables[0].CurrentValue;
				}
				else
				{
					using (this.pmNcalcEval.Auto())
					{
						if (flag)
						{
							this.currentValue = this.evaluateExpression();
						}
					}
				}
				try
				{
					object obj = this.currentValue;
					string text = obj as string;
					if (text != null && text.Contains("{cvar("))
					{
						obj = BindingsManager.ReplaceCVars(text);
					}
					if (obj == null)
					{
						Log.Error(string.Concat(new string[]
						{
							"[XUi] Binding returned null value: ",
							this.attributeName,
							"=\"",
							this.sourceString,
							"\", view hierarchy: ",
							this.xuiHierarchy(),
							":"
						}));
					}
					else
					{
						using (this.pmApplyAttribute.Auto())
						{
							if (this.targetParsingDelegate == null)
							{
								((XUiController)this.targetParsingElement).CustomAttributes[this.attributeName] = obj;
							}
							else
							{
								this.targetParsingDelegate(this.targetParsingElement, obj);
							}
						}
					}
				}
				catch (Exception ex)
				{
					string text2 = "[XUi] Exception parsing result of binding. Binding {0}=\"{1}\", binding result: '{2}' (type: {3}), view hierarchy: {4}:";
					object[] array = new object[5];
					array[0] = this.attributeName;
					array[1] = this.sourceString;
					array[2] = this.currentValue;
					int num = 3;
					object obj2 = this.currentValue;
					array[num] = ((obj2 != null) ? obj2.GetType().FullName : null);
					array[4] = this.xuiHierarchy();
					Log.Exception(ex, string.Format(text2, array), "Engine.XUi", new SdtdErrorCodes?(SdtdErrorCodes.XUiBindingError));
				}
			}
		}
	}

	// Token: 0x06008A65 RID: 35429 RVA: 0x0034F884 File Offset: 0x0034DA84
	[PublicizedFrom(EAccessModifier.Private)]
	public object evaluateExpression()
	{
		object obj;
		try
		{
			obj = this.expression.Evaluate();
		}
		catch (Exception ex)
		{
			Log.Exception(ex, string.Concat(new string[]
			{
				"[XUi] Binding expression can not be evaluated. Binding ",
				this.attributeName,
				"=\"",
				this.sourceString,
				"\" --- hierarchy: ",
				this.xuiHierarchy()
			}), "Engine.XUi", new SdtdErrorCodes?(SdtdErrorCodes.XUiBindingError));
			obj = null;
		}
		return obj;
	}

	// Token: 0x06008A66 RID: 35430 RVA: 0x0034F908 File Offset: 0x0034DB08
	[PublicizedFrom(EAccessModifier.Private)]
	public void nCalcEvaluateParameter(string _name, ParameterArgs _args)
	{
		object obj;
		if (this.FindParameter(_name, out obj))
		{
			_args.Result = obj;
		}
	}

	// Token: 0x06008A67 RID: 35431 RVA: 0x0034F927 File Offset: 0x0034DB27
	[PublicizedFrom(EAccessModifier.Private)]
	public void nCalcEvaluateFunction(string _name, FunctionArgs _args, bool _ignoreCase)
	{
		BindingNcalcFunctions.EvaluateFunc(this, _name, _args);
	}

	// Token: 0x06008A68 RID: 35432 RVA: 0x0034F934 File Offset: 0x0034DB34
	public bool FindParameter(string _name, out object _value)
	{
		if (this.expressionParamDict.TryGetValue(_name, out _value))
		{
			return true;
		}
		for (XUiController xuiController = this.targetViewOrTween.Controller; xuiController != null; xuiController = xuiController.Parent)
		{
			if (xuiController.GetType() != typeof(XUiController))
			{
				object obj = null;
				BindingInfoNcalc.VariableStateAbs variableStateAbs = null;
				XuiBindingDelegate xuiBindingDelegate;
				if (BindingMethodCache.Instance.TryGetBindingDelegate(xuiController, _name, out xuiBindingDelegate))
				{
					obj = xuiBindingDelegate(xuiController);
					variableStateAbs = new BindingInfoNcalc.VariableStateParamBinding(_name, xuiController, obj, xuiBindingDelegate, this.expressionParamDict);
				}
				else
				{
					string text = "";
					if (xuiController.GetBindingValue(ref text, _name))
					{
						variableStateAbs = new BindingInfoNcalc.VariableStateLegacyBinding(_name, xuiController, text, this.expressionParamDict);
						obj = text;
					}
				}
				if (variableStateAbs != null)
				{
					xuiController.Bindings.AddBinding(this);
					this.boundToControllers++;
					this.variables.Add(variableStateAbs);
					_value = obj;
					return true;
				}
			}
		}
		if (XUiFromXml.DebugXuiLoading == XUiFromXml.DebugLevel.Verbose)
		{
			Log.Warning("[XUi] Binding name '" + _name + "' not found! Hierarchy: " + this.xuiHierarchy());
		}
		return false;
	}

	// Token: 0x06008A69 RID: 35433 RVA: 0x0034FA2F File Offset: 0x0034DC2F
	[PublicizedFrom(EAccessModifier.Private)]
	public string xuiHierarchy()
	{
		return this.targetViewOrTween.GetXuiHierarchy();
	}

	// Token: 0x17001036 RID: 4150
	// (get) Token: 0x06008A6A RID: 35434 RVA: 0x0034FA3C File Offset: 0x0034DC3C
	public string SourceText
	{
		get
		{
			return this.sourceString;
		}
	}

	// Token: 0x17001037 RID: 4151
	// (get) Token: 0x06008A6B RID: 35435 RVA: 0x0034FA44 File Offset: 0x0034DC44
	public IXUiElement TargetElement
	{
		get
		{
			return this.targetViewOrTween;
		}
	}

	// Token: 0x17001038 RID: 4152
	// (get) Token: 0x06008A6C RID: 35436 RVA: 0x0034FA4C File Offset: 0x0034DC4C
	public bool IsInitializing { get; }

	// Token: 0x06008A6D RID: 35437 RVA: 0x0034FA54 File Offset: 0x0034DC54
	public void SetIndeterministic()
	{
		this.usesIndeterministicFunctions = true;
	}

	// Token: 0x06008A6E RID: 35438 RVA: 0x0034FA5D File Offset: 0x0034DC5D
	public bool RegisterVariable(BindingInfoNcalc.VariableStateAbs _var)
	{
		this.variables.Add(_var);
		return true;
	}

	// Token: 0x06008A70 RID: 35440 RVA: 0x0034FA98 File Offset: 0x0034DC98
	[CompilerGenerated]
	[PublicizedFrom(EAccessModifier.Private)]
	public void <.ctor>g__BindToController|16_0()
	{
		if (!this.usesIndeterministicFunctions && this.boundToControllers != 0)
		{
			return;
		}
		for (XUiController xuiController = this.targetViewOrTween.Controller; xuiController != null; xuiController = xuiController.Parent)
		{
			if (xuiController.GetType() != typeof(XUiController))
			{
				xuiController.Bindings.AddBinding(this);
				return;
			}
		}
	}

	// Token: 0x04006703 RID: 26371
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly IXUiElement targetViewOrTween;

	// Token: 0x04006704 RID: 26372
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly string attributeName;

	// Token: 0x04006705 RID: 26373
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly string sourceString;

	// Token: 0x04006706 RID: 26374
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly IXUiElement targetParsingElement;

	// Token: 0x04006707 RID: 26375
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XuiParsingDelegate targetParsingDelegate;

	// Token: 0x04006708 RID: 26376
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly List<BindingInfoNcalc.VariableStateAbs> variables = new List<BindingInfoNcalc.VariableStateAbs>();

	// Token: 0x04006709 RID: 26377
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly Dictionary<string, object> expressionParamDict = new Dictionary<string, object>(StringComparer.Ordinal);

	// Token: 0x0400670A RID: 26378
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly Expression expression;

	// Token: 0x0400670B RID: 26379
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly bool singleIdentifierBinding;

	// Token: 0x0400670C RID: 26380
	[PublicizedFrom(EAccessModifier.Private)]
	public bool usesIndeterministicFunctions;

	// Token: 0x0400670D RID: 26381
	[PublicizedFrom(EAccessModifier.Private)]
	public int boundToControllers;

	// Token: 0x0400670E RID: 26382
	[PublicizedFrom(EAccessModifier.Private)]
	public object currentValue;

	// Token: 0x0400670F RID: 26383
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly Regex fullBinding = new Regex("^\\{%.*\\}$", RegexOptions.Compiled | RegexOptions.CultureInvariant);

	// Token: 0x04006710 RID: 26384
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly Regex singleIdentifierExpression = new Regex("^\\s*([a-zA-Z]\\w*)\\s*$", RegexOptions.Compiled | RegexOptions.CultureInvariant);

	// Token: 0x04006711 RID: 26385
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly ProfilerMarker pmCtor = new ProfilerMarker("BindingInfoNcalc.ctor");

	// Token: 0x04006712 RID: 26386
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly ProfilerMarker pmRefreshValueComplete = new ProfilerMarker("BindingInfoNcalc.RefreshValue");

	// Token: 0x04006713 RID: 26387
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly ProfilerMarker pmRefreshValueCompleteSourceText;

	// Token: 0x04006714 RID: 26388
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly ProfilerMarker pmRefreshBindings = new ProfilerMarker("Refresh Bindings");

	// Token: 0x04006715 RID: 26389
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly ProfilerMarker pmNcalcEval = new ProfilerMarker("NCalc.Evaluate");

	// Token: 0x04006716 RID: 26390
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly ProfilerMarker pmApplyAttribute = new ProfilerMarker("Apply Attribute");

	// Token: 0x0200110A RID: 4362
	public abstract class VariableStateAbs
	{
		// Token: 0x17001039 RID: 4153
		// (get) Token: 0x06008A71 RID: 35441
		public abstract object CurrentValue { get; }

		// Token: 0x06008A72 RID: 35442
		public abstract bool RefreshValue();

		// Token: 0x06008A73 RID: 35443 RVA: 0x0000640C File Offset: 0x0000460C
		[PublicizedFrom(EAccessModifier.Protected)]
		public VariableStateAbs()
		{
		}
	}

	// Token: 0x0200110B RID: 4363
	public abstract class VariableStateBinding : BindingInfoNcalc.VariableStateAbs
	{
		// Token: 0x06008A74 RID: 35444 RVA: 0x0034FAF2 File Offset: 0x0034DCF2
		[PublicizedFrom(EAccessModifier.Protected)]
		public VariableStateBinding(string _name, XUiController _controller, Dictionary<string, object> _expressionParamDict)
		{
			this.BindingName = _name;
			this.Controller = _controller;
			this.ExpressionParamDict = _expressionParamDict;
		}

		// Token: 0x04006718 RID: 26392
		[PublicizedFrom(EAccessModifier.Protected)]
		public readonly XUiController Controller;

		// Token: 0x04006719 RID: 26393
		[PublicizedFrom(EAccessModifier.Protected)]
		public readonly string BindingName;

		// Token: 0x0400671A RID: 26394
		[PublicizedFrom(EAccessModifier.Protected)]
		public readonly Dictionary<string, object> ExpressionParamDict;
	}

	// Token: 0x0200110C RID: 4364
	public class VariableStateParamBinding : BindingInfoNcalc.VariableStateBinding
	{
		// Token: 0x06008A75 RID: 35445 RVA: 0x0034FB0F File Offset: 0x0034DD0F
		public VariableStateParamBinding(string _name, XUiController _controller, object _initialValue, XuiBindingDelegate _bindingDelegate, Dictionary<string, object> _expressionParamDict)
			: base(_name, _controller, _expressionParamDict)
		{
			this.currentValue = _initialValue;
			this.bindingDelegate = _bindingDelegate;
			this.ExpressionParamDict[this.BindingName] = _initialValue;
		}

		// Token: 0x06008A76 RID: 35446 RVA: 0x0034FB3C File Offset: 0x0034DD3C
		public override bool RefreshValue()
		{
			object obj = this.bindingDelegate(this.Controller);
			if (obj == null)
			{
				Log.Warning(string.Concat(new string[]
				{
					"[XUi] Binding '",
					this.BindingName,
					"' on controller '",
					this.Controller.GetType().FullName,
					"' returned null, should always return appropriate non-null value of same data type. Hierarchy: ",
					this.Controller.GetXuiHierarchy()
				}));
				return false;
			}
			if (obj.Equals(this.CurrentValue))
			{
				return false;
			}
			this.currentValue = obj;
			this.ExpressionParamDict[this.BindingName] = obj;
			return true;
		}

		// Token: 0x06008A77 RID: 35447 RVA: 0x0034FBDC File Offset: 0x0034DDDC
		public override string ToString()
		{
			return string.Format("ParamBinding: {0}='{1}'", this.BindingName, this.currentValue);
		}

		// Token: 0x1700103A RID: 4154
		// (get) Token: 0x06008A78 RID: 35448 RVA: 0x0034FBF4 File Offset: 0x0034DDF4
		public override object CurrentValue
		{
			get
			{
				return this.currentValue;
			}
		}

		// Token: 0x0400671B RID: 26395
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly XuiBindingDelegate bindingDelegate;

		// Token: 0x0400671C RID: 26396
		[PublicizedFrom(EAccessModifier.Private)]
		public object currentValue;
	}

	// Token: 0x0200110D RID: 4365
	public class VariableStateLegacyBinding : BindingInfoNcalc.VariableStateBinding
	{
		// Token: 0x06008A79 RID: 35449 RVA: 0x0034FBFC File Offset: 0x0034DDFC
		public VariableStateLegacyBinding(string _name, XUiController _controller, string _initialValue, Dictionary<string, object> _expressionParamDict)
			: base(_name, _controller, _expressionParamDict)
		{
			this.currentValue = _initialValue;
			this.ExpressionParamDict[this.BindingName] = _initialValue;
		}

		// Token: 0x06008A7A RID: 35450 RVA: 0x0034FC24 File Offset: 0x0034DE24
		public override bool RefreshValue()
		{
			string text = "";
			if (!this.Controller.GetBindingValue(ref text, this.BindingName))
			{
				Log.Error(string.Concat(new string[]
				{
					"[XUi] Refreshing binding failed: Controller's GetBindingValue no longer returns true! (Binding: ",
					this.BindingName,
					", hierarchy: ",
					this.Controller.GetXuiHierarchy(),
					")"
				}));
				return false;
			}
			if (string.Equals(this.currentValue, text, StringComparison.Ordinal))
			{
				return false;
			}
			this.currentValue = text;
			this.ExpressionParamDict[this.BindingName] = text;
			return true;
		}

		// Token: 0x06008A7B RID: 35451 RVA: 0x0034FCB8 File Offset: 0x0034DEB8
		public override string ToString()
		{
			return string.Concat(new string[] { "LegacyBinding: ", this.BindingName, "='", this.currentValue, "'" });
		}

		// Token: 0x1700103B RID: 4155
		// (get) Token: 0x06008A7C RID: 35452 RVA: 0x0034FCEF File Offset: 0x0034DEEF
		public override object CurrentValue
		{
			get
			{
				return this.currentValue;
			}
		}

		// Token: 0x0400671D RID: 26397
		[PublicizedFrom(EAccessModifier.Private)]
		public string currentValue;
	}

	// Token: 0x0200110E RID: 4366
	public class VariableStateCVar : BindingInfoNcalc.VariableStateAbs
	{
		// Token: 0x06008A7D RID: 35453 RVA: 0x0034FCF7 File Offset: 0x0034DEF7
		public VariableStateCVar(string _name)
		{
			this.cVarName = _name;
			this.currentValue = 0f;
		}

		// Token: 0x06008A7E RID: 35454 RVA: 0x0034FD14 File Offset: 0x0034DF14
		public override bool RefreshValue()
		{
			GameManager instance = GameManager.Instance;
			if (instance == null)
			{
				return false;
			}
			World world = instance.World;
			EntityPlayer entityPlayer = ((world != null) ? world.GetPrimaryPlayer() : null);
			if (entityPlayer == null)
			{
				return false;
			}
			float cvar = entityPlayer.GetCVar(this.cVarName);
			if (cvar.Equals(this.currentValue))
			{
				return false;
			}
			this.currentValue = cvar;
			return true;
		}

		// Token: 0x06008A7F RID: 35455 RVA: 0x0034FD76 File Offset: 0x0034DF76
		public override string ToString()
		{
			return string.Format("cVar: {0}={1}", this.cVarName, this.currentValue);
		}

		// Token: 0x1700103C RID: 4156
		// (get) Token: 0x06008A80 RID: 35456 RVA: 0x0034FD93 File Offset: 0x0034DF93
		public override object CurrentValue
		{
			get
			{
				return this.currentValue;
			}
		}

		// Token: 0x0400671E RID: 26398
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly string cVarName;

		// Token: 0x0400671F RID: 26399
		[PublicizedFrom(EAccessModifier.Private)]
		public float currentValue;
	}

	// Token: 0x0200110F RID: 4367
	public abstract class VariableStateSimpleLookupAbs : BindingInfoNcalc.VariableStateAbs
	{
		// Token: 0x06008A81 RID: 35457
		[PublicizedFrom(EAccessModifier.Protected)]
		public abstract object getCurrentValue();

		// Token: 0x1700103D RID: 4157
		// (get) Token: 0x06008A82 RID: 35458
		public abstract string VarType
		{
			[PublicizedFrom(EAccessModifier.Protected)]
			get;
		}

		// Token: 0x1700103E RID: 4158
		// (get) Token: 0x06008A83 RID: 35459
		public abstract string VarName
		{
			[PublicizedFrom(EAccessModifier.Protected)]
			get;
		}

		// Token: 0x06008A84 RID: 35460 RVA: 0x0034FDA0 File Offset: 0x0034DFA0
		public override bool RefreshValue()
		{
			object obj = this.getCurrentValue();
			if (obj == null)
			{
				Log.Warning(string.Concat(new string[] { "[XUi] ", this.VarType, " '", this.VarName, "' returned null." }));
				return false;
			}
			if (obj.Equals(this.CurrentValue))
			{
				return false;
			}
			this.currentValue = obj;
			return true;
		}

		// Token: 0x06008A85 RID: 35461 RVA: 0x0034FE0B File Offset: 0x0034E00B
		public override string ToString()
		{
			return string.Format("{0}: {1}={2}", this.VarType, this.VarName, this.currentValue);
		}

		// Token: 0x1700103F RID: 4159
		// (get) Token: 0x06008A86 RID: 35462 RVA: 0x0034FE29 File Offset: 0x0034E029
		public override object CurrentValue
		{
			get
			{
				return this.currentValue;
			}
		}

		// Token: 0x06008A87 RID: 35463 RVA: 0x0034FE31 File Offset: 0x0034E031
		[PublicizedFrom(EAccessModifier.Protected)]
		public VariableStateSimpleLookupAbs()
		{
		}

		// Token: 0x04006720 RID: 26400
		[PublicizedFrom(EAccessModifier.Protected)]
		public object currentValue;
	}

	// Token: 0x02001110 RID: 4368
	public class VariableStateGamePref : BindingInfoNcalc.VariableStateSimpleLookupAbs
	{
		// Token: 0x06008A88 RID: 35464 RVA: 0x0034FE39 File Offset: 0x0034E039
		public VariableStateGamePref(EnumGamePrefs _pref)
		{
			this.pref = _pref;
			this.currentValue = this.getCurrentValue();
		}

		// Token: 0x06008A89 RID: 35465 RVA: 0x0034FE54 File Offset: 0x0034E054
		[PublicizedFrom(EAccessModifier.Protected)]
		public override object getCurrentValue()
		{
			return GamePrefs.GetObject(this.pref);
		}

		// Token: 0x17001040 RID: 4160
		// (get) Token: 0x06008A8A RID: 35466 RVA: 0x0034FE61 File Offset: 0x0034E061
		public override string VarType
		{
			[PublicizedFrom(EAccessModifier.Protected)]
			get
			{
				return "GamePref";
			}
		}

		// Token: 0x17001041 RID: 4161
		// (get) Token: 0x06008A8B RID: 35467 RVA: 0x0034FE68 File Offset: 0x0034E068
		public override string VarName
		{
			[PublicizedFrom(EAccessModifier.Protected)]
			get
			{
				return this.pref.ToStringCached<EnumGamePrefs>();
			}
		}

		// Token: 0x04006721 RID: 26401
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly EnumGamePrefs pref;
	}

	// Token: 0x02001111 RID: 4369
	public class VariableStateGameStat : BindingInfoNcalc.VariableStateSimpleLookupAbs
	{
		// Token: 0x06008A8C RID: 35468 RVA: 0x0034FE75 File Offset: 0x0034E075
		public VariableStateGameStat(EnumGameStats _stat)
		{
			this.stat = _stat;
			this.currentValue = this.getCurrentValue();
		}

		// Token: 0x06008A8D RID: 35469 RVA: 0x0034FE90 File Offset: 0x0034E090
		[PublicizedFrom(EAccessModifier.Protected)]
		public override object getCurrentValue()
		{
			return GameStats.GetObject(this.stat);
		}

		// Token: 0x17001042 RID: 4162
		// (get) Token: 0x06008A8E RID: 35470 RVA: 0x0034FE9D File Offset: 0x0034E09D
		public override string VarType
		{
			[PublicizedFrom(EAccessModifier.Protected)]
			get
			{
				return "GameStat";
			}
		}

		// Token: 0x17001043 RID: 4163
		// (get) Token: 0x06008A8F RID: 35471 RVA: 0x0034FEA4 File Offset: 0x0034E0A4
		public override string VarName
		{
			[PublicizedFrom(EAccessModifier.Protected)]
			get
			{
				return this.stat.ToStringCached<EnumGameStats>();
			}
		}

		// Token: 0x04006722 RID: 26402
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly EnumGameStats stat;
	}

	// Token: 0x02001112 RID: 4370
	public class VariableStateGameInfoInt : BindingInfoNcalc.VariableStateSimpleLookupAbs
	{
		// Token: 0x06008A90 RID: 35472 RVA: 0x0034FEB1 File Offset: 0x0034E0B1
		public VariableStateGameInfoInt(GameInfoInt _name)
		{
			this.name = _name;
			this.currentValue = this.getCurrentValue();
		}

		// Token: 0x06008A91 RID: 35473 RVA: 0x0034FECC File Offset: 0x0034E0CC
		[PublicizedFrom(EAccessModifier.Protected)]
		public override object getCurrentValue()
		{
			return (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer ? SingletonMonoBehaviour<ConnectionManager>.Instance.LocalServerInfo : SingletonMonoBehaviour<ConnectionManager>.Instance.LastGameServerInfo).GetValue(this.name);
		}

		// Token: 0x17001044 RID: 4164
		// (get) Token: 0x06008A92 RID: 35474 RVA: 0x0034FF00 File Offset: 0x0034E100
		public override string VarType
		{
			[PublicizedFrom(EAccessModifier.Protected)]
			get
			{
				return "GameInfoInt";
			}
		}

		// Token: 0x17001045 RID: 4165
		// (get) Token: 0x06008A93 RID: 35475 RVA: 0x0034FF07 File Offset: 0x0034E107
		public override string VarName
		{
			[PublicizedFrom(EAccessModifier.Protected)]
			get
			{
				return this.name.ToStringCached<GameInfoInt>();
			}
		}

		// Token: 0x04006723 RID: 26403
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly GameInfoInt name;
	}

	// Token: 0x02001113 RID: 4371
	public class VariableStateGameInfoBool : BindingInfoNcalc.VariableStateSimpleLookupAbs
	{
		// Token: 0x06008A94 RID: 35476 RVA: 0x0034FF14 File Offset: 0x0034E114
		public VariableStateGameInfoBool(GameInfoBool _name)
		{
			this.name = _name;
			this.currentValue = this.getCurrentValue();
		}

		// Token: 0x06008A95 RID: 35477 RVA: 0x0034FF2F File Offset: 0x0034E12F
		[PublicizedFrom(EAccessModifier.Protected)]
		public override object getCurrentValue()
		{
			return (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer ? SingletonMonoBehaviour<ConnectionManager>.Instance.LocalServerInfo : SingletonMonoBehaviour<ConnectionManager>.Instance.LastGameServerInfo).GetValue(this.name);
		}

		// Token: 0x17001046 RID: 4166
		// (get) Token: 0x06008A96 RID: 35478 RVA: 0x0034FF63 File Offset: 0x0034E163
		public override string VarType
		{
			[PublicizedFrom(EAccessModifier.Protected)]
			get
			{
				return "GameInfoBool";
			}
		}

		// Token: 0x17001047 RID: 4167
		// (get) Token: 0x06008A97 RID: 35479 RVA: 0x0034FF6A File Offset: 0x0034E16A
		public override string VarName
		{
			[PublicizedFrom(EAccessModifier.Protected)]
			get
			{
				return this.name.ToStringCached<GameInfoBool>();
			}
		}

		// Token: 0x04006724 RID: 26404
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly GameInfoBool name;
	}

	// Token: 0x02001114 RID: 4372
	public class VariableStateGameInfoString : BindingInfoNcalc.VariableStateSimpleLookupAbs
	{
		// Token: 0x06008A98 RID: 35480 RVA: 0x0034FF77 File Offset: 0x0034E177
		public VariableStateGameInfoString(GameInfoString _name)
		{
			this.name = _name;
			this.currentValue = this.getCurrentValue();
		}

		// Token: 0x06008A99 RID: 35481 RVA: 0x0034FF92 File Offset: 0x0034E192
		[PublicizedFrom(EAccessModifier.Protected)]
		public override object getCurrentValue()
		{
			return (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer ? SingletonMonoBehaviour<ConnectionManager>.Instance.LocalServerInfo : SingletonMonoBehaviour<ConnectionManager>.Instance.LastGameServerInfo).GetValue(this.name);
		}

		// Token: 0x17001048 RID: 4168
		// (get) Token: 0x06008A9A RID: 35482 RVA: 0x0034FFC1 File Offset: 0x0034E1C1
		public override string VarType
		{
			[PublicizedFrom(EAccessModifier.Protected)]
			get
			{
				return "GameInfoString";
			}
		}

		// Token: 0x17001049 RID: 4169
		// (get) Token: 0x06008A9B RID: 35483 RVA: 0x0034FFC8 File Offset: 0x0034E1C8
		public override string VarName
		{
			[PublicizedFrom(EAccessModifier.Protected)]
			get
			{
				return this.name.ToStringCached<GameInfoString>();
			}
		}

		// Token: 0x04006725 RID: 26405
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly GameInfoString name;
	}
}
