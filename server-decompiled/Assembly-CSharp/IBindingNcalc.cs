using System;

// Token: 0x02001129 RID: 4393
public interface IBindingNcalc
{
	// Token: 0x1700104E RID: 4174
	// (get) Token: 0x06008B11 RID: 35601
	string SourceText { get; }

	// Token: 0x1700104F RID: 4175
	// (get) Token: 0x06008B12 RID: 35602
	IXUiElement TargetElement { get; }

	// Token: 0x17001050 RID: 4176
	// (get) Token: 0x06008B13 RID: 35603
	bool IsInitializing { get; }

	// Token: 0x06008B14 RID: 35604
	void SetIndeterministic();

	// Token: 0x06008B15 RID: 35605
	bool FindParameter(string _name, out object _value);

	// Token: 0x06008B16 RID: 35606
	bool RegisterVariable(BindingInfoNcalc.VariableStateAbs _var);
}
