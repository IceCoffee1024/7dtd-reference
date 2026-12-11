using System;
using System.Collections.Generic;
using NCalc;
using Unity.Profiling;

// Token: 0x02001119 RID: 4377
public class BindingItemNcalc : BindingItem, IBindingNcalc
{
	// Token: 0x06008AA5 RID: 35493 RVA: 0x003502B4 File Offset: 0x0034E4B4
	public BindingItemNcalc(BindingInfo _parent, string _sourceText)
		: base(_sourceText)
	{
		if (this.fieldName[0] == '#')
		{
			this.fieldName = this.fieldName.Substring(1);
		}
		this.Parent = _parent;
		this.IsInitializing = true;
		this.expression = new Expression(this.fieldName, EvaluateOptions.IgnoreCase | EvaluateOptions.NoCache | EvaluateOptions.UseDoubleForAbsFunction | EvaluateOptions.ReuseInstances)
		{
			Parameters = this.expressionParamDict
		};
		this.expression.EvaluateFunction += this.nCalcEvaluateFunction;
		this.expression.EvaluateParameter += this.nCalcEvaluateParameter;
		this.currentValue = this.evaluateExpression();
		this.IsInitializing = false;
		if (this.usesIndeterministicFunctions || this.bindings.Count == 0)
		{
			for (XUiController xuiController = this.Parent.View.Controller; xuiController != null; xuiController = xuiController.Parent)
			{
				if (xuiController.GetType() != typeof(XUiController))
				{
					xuiController.Bindings.AddBinding(_parent);
					return;
				}
			}
		}
	}

	// Token: 0x06008AA6 RID: 35494 RVA: 0x003503E4 File Offset: 0x0034E5E4
	public override string GetValue()
	{
		bool flag = this.usesIndeterministicFunctions;
		foreach (KeyValuePair<string, BindingItemNcalc.BindingState> keyValuePair in this.bindings)
		{
			if (keyValuePair.Value.RefreshValue())
			{
				this.expressionParamDict[keyValuePair.Key] = keyValuePair.Value.CurrentValue;
				flag = true;
			}
		}
		if (!flag)
		{
			return this.currentValue;
		}
		using (this.pmNcalcEval.Auto())
		{
			this.currentValue = this.evaluateExpression();
		}
		return this.currentValue;
	}

	// Token: 0x06008AA7 RID: 35495 RVA: 0x003504B0 File Offset: 0x0034E6B0
	[PublicizedFrom(EAccessModifier.Private)]
	public string evaluateExpression()
	{
		string text = null;
		try
		{
			object obj = this.expression.Evaluate();
			string text2;
			if (obj != null)
			{
				if (obj is decimal)
				{
					decimal num = (decimal)obj;
					text2 = num.ToCultureInvariantString("0.########");
				}
				else if (obj is float)
				{
					float num2 = (float)obj;
					text2 = num2.ToCultureInvariantString();
				}
				else if (obj is double)
				{
					double num3 = (double)obj;
					text2 = num3.ToCultureInvariantString();
				}
				else
				{
					text2 = obj.ToString();
				}
			}
			else
			{
				text2 = "";
			}
			text = text2;
		}
		catch (ArgumentException ex)
		{
			Log.Exception(ex, "[XUi] Binding expression can not be evaluated: " + this.SourceText + " --- hierarchy: " + this.Parent.View.GetXuiHierarchy(), "Engine.XUi", new SdtdErrorCodes?(SdtdErrorCodes.XUiBindingError));
		}
		catch (Exception ex2)
		{
			Log.Exception(ex2, "[XUi] Binding expression can not be evaluated: " + this.SourceText + " --- hierarchy: " + this.Parent.View.GetXuiHierarchy(), "Engine.XUi", new SdtdErrorCodes?(SdtdErrorCodes.XUiBindingError));
			text = "";
		}
		return text;
	}

	// Token: 0x06008AA8 RID: 35496 RVA: 0x003505D8 File Offset: 0x0034E7D8
	[PublicizedFrom(EAccessModifier.Private)]
	public void nCalcEvaluateParameter(string _name, ParameterArgs _args)
	{
		object obj;
		if (this.FindParameter(_name, out obj))
		{
			_args.Result = obj;
		}
	}

	// Token: 0x06008AA9 RID: 35497 RVA: 0x003505F8 File Offset: 0x0034E7F8
	public bool FindParameter(string _name, out object _value)
	{
		BindingItemNcalc.BindingState bindingState;
		if (this.bindings.TryGetValue(_name, out bindingState))
		{
			_value = bindingState.CurrentValue;
			return true;
		}
		for (XUiController xuiController = this.Parent.View.Controller; xuiController != null; xuiController = xuiController.Parent)
		{
			if (xuiController.GetType() != typeof(XUiController))
			{
				string text = "";
				if (xuiController.GetBindingValue(ref text, _name))
				{
					xuiController.Bindings.AddBinding(this.Parent);
					bindingState = new BindingItemNcalc.BindingState(_name, xuiController, text, null);
					this.bindings[_name] = bindingState;
					this.expressionParamDict[_name] = text;
					_value = text;
					return true;
				}
				XuiBindingDelegate xuiBindingDelegate;
				if (BindingMethodCache.Instance.TryGetBindingDelegate(xuiController, _name, out xuiBindingDelegate))
				{
					xuiController.Bindings.AddBinding(this.Parent);
					text = xuiBindingDelegate(xuiController).ToString();
					bindingState = new BindingItemNcalc.BindingState(_name, xuiController, text, xuiBindingDelegate);
					this.bindings[_name] = bindingState;
					this.expressionParamDict[_name] = text;
					_value = xuiBindingDelegate(xuiController);
					return true;
				}
			}
		}
		_value = null;
		return false;
	}

	// Token: 0x06008AAA RID: 35498 RVA: 0x0034F927 File Offset: 0x0034DB27
	[PublicizedFrom(EAccessModifier.Private)]
	public void nCalcEvaluateFunction(string _name, FunctionArgs _args, bool _ignoreCase)
	{
		BindingNcalcFunctions.EvaluateFunc(this, _name, _args);
	}

	// Token: 0x1700104A RID: 4170
	// (get) Token: 0x06008AAB RID: 35499 RVA: 0x00350708 File Offset: 0x0034E908
	public new string SourceText
	{
		get
		{
			return this.SourceText;
		}
	}

	// Token: 0x1700104B RID: 4171
	// (get) Token: 0x06008AAC RID: 35500 RVA: 0x00350710 File Offset: 0x0034E910
	public IXUiElement TargetElement
	{
		get
		{
			return this.Parent.View;
		}
	}

	// Token: 0x1700104C RID: 4172
	// (get) Token: 0x06008AAD RID: 35501 RVA: 0x0035071D File Offset: 0x0034E91D
	public bool IsInitializing { get; }

	// Token: 0x06008AAE RID: 35502 RVA: 0x00350725 File Offset: 0x0034E925
	public void SetIndeterministic()
	{
		this.usesIndeterministicFunctions = true;
	}

	// Token: 0x06008AAF RID: 35503 RVA: 0x00010C96 File Offset: 0x0000EE96
	public bool RegisterVariable(BindingInfoNcalc.VariableStateAbs _var)
	{
		return false;
	}

	// Token: 0x0400672E RID: 26414
	public readonly BindingInfo Parent;

	// Token: 0x0400672F RID: 26415
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly Dictionary<string, BindingItemNcalc.BindingState> bindings = new Dictionary<string, BindingItemNcalc.BindingState>(StringComparer.Ordinal);

	// Token: 0x04006730 RID: 26416
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly Dictionary<string, object> expressionParamDict = new Dictionary<string, object>(StringComparer.Ordinal);

	// Token: 0x04006731 RID: 26417
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly Expression expression;

	// Token: 0x04006732 RID: 26418
	[PublicizedFrom(EAccessModifier.Private)]
	public bool usesIndeterministicFunctions;

	// Token: 0x04006733 RID: 26419
	[PublicizedFrom(EAccessModifier.Private)]
	public string currentValue;

	// Token: 0x04006734 RID: 26420
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly ProfilerMarker pmNcalcEval = new ProfilerMarker("NCalc.Evaluate");

	// Token: 0x0200111A RID: 4378
	[PublicizedFrom(EAccessModifier.Private)]
	public class BindingState
	{
		// Token: 0x06008AB0 RID: 35504 RVA: 0x0035072E File Offset: 0x0034E92E
		public BindingState(string _bindingName, XUiController _controller, string _initialValue, XuiBindingDelegate _bindingDelegate)
		{
			this.bindingName = _bindingName;
			this.controller = _controller;
			this.CurrentValue = _initialValue;
			this.bindingDelegate = _bindingDelegate;
		}

		// Token: 0x06008AB1 RID: 35505 RVA: 0x00350754 File Offset: 0x0034E954
		public bool RefreshValue()
		{
			string text = "";
			if (this.bindingDelegate == null)
			{
				if (!this.controller.GetBindingValue(ref text, this.bindingName))
				{
					Log.Error(string.Concat(new string[]
					{
						"[XUi] Refreshing binding failed: Controller's GetBindingValue no longer returns true! (Binding: ",
						this.bindingName,
						", hierarchy: ",
						this.controller.GetXuiHierarchy(),
						")"
					}));
					return false;
				}
			}
			else
			{
				object obj = this.bindingDelegate(this.controller);
				if (obj == null)
				{
					Log.Warning("[XUi] Binding '" + this.bindingName + "' returned null, should always return appropriate non-null value of same data type. Hierarchy: " + this.controller.GetXuiHierarchy());
					obj = "";
				}
				text = obj.ToString();
			}
			if (string.Equals(this.CurrentValue, text, StringComparison.Ordinal))
			{
				return false;
			}
			this.CurrentValue = text;
			return true;
		}

		// Token: 0x06008AB2 RID: 35506 RVA: 0x00350828 File Offset: 0x0034EA28
		public override string ToString()
		{
			return "Binding:" + this.bindingName + "=" + this.CurrentValue;
		}

		// Token: 0x04006736 RID: 26422
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly string bindingName;

		// Token: 0x04006737 RID: 26423
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly XUiController controller;

		// Token: 0x04006738 RID: 26424
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly XuiBindingDelegate bindingDelegate;

		// Token: 0x04006739 RID: 26425
		public string CurrentValue;
	}
}
