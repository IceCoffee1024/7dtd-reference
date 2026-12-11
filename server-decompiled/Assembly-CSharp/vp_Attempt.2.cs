using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x0200157C RID: 5500
[Preserve]
public class vp_Attempt<V> : vp_Attempt
{
	// Token: 0x0600AC44 RID: 44100 RVA: 0x0001FF61 File Offset: 0x0001E161
	[PublicizedFrom(EAccessModifier.Protected)]
	public static bool AlwaysOK<T>(T value)
	{
		return true;
	}

	// Token: 0x0600AC45 RID: 44101 RVA: 0x004062CF File Offset: 0x004044CF
	public vp_Attempt(string name)
		: base(name)
	{
	}

	// Token: 0x0600AC46 RID: 44102 RVA: 0x004062D8 File Offset: 0x004044D8
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void InitFields()
	{
		this.m_Fields = new FieldInfo[] { base.GetType().GetField("Try") };
		base.StoreInvokerFieldNames();
		this.m_DefaultMethods = new MethodInfo[] { base.GetStaticGenericMethod(base.GetType(), "AlwaysOK", this.m_ArgumentType, typeof(bool)) };
		this.m_DelegateTypes = new Type[] { typeof(vp_Attempt<>.Tryer<>) };
		this.Prefixes = new Dictionary<string, int> { { "OnAttempt_", 0 } };
		if (this.m_DefaultMethods[0] != null)
		{
			base.SetFieldToLocalMethod(this.m_Fields[0], this.m_DefaultMethods[0], base.MakeGenericType(this.m_DelegateTypes[0]));
		}
	}

	// Token: 0x0600AC47 RID: 44103 RVA: 0x004063A0 File Offset: 0x004045A0
	public override void Register(object t, string m, int v)
	{
		if (((Delegate)this.m_Fields[v].GetValue(this)).Method.Name != this.m_DefaultMethods[v].Name)
		{
			Debug.LogWarning("Warning: Event '" + base.EventName + "' of type (vp_Attempt) targets multiple methods. Events of this type must reference a single method (only the last reference will be functional).");
		}
		if (m != null)
		{
			base.SetFieldToExternalMethod(t, this.m_Fields[0], m, base.MakeGenericType(this.m_DelegateTypes[v]));
		}
	}

	// Token: 0x0600AC48 RID: 44104 RVA: 0x00406419 File Offset: 0x00404619
	public override void Unregister(object t)
	{
		if (this.m_DefaultMethods[0] != null)
		{
			base.SetFieldToLocalMethod(this.m_Fields[0], this.m_DefaultMethods[0], base.MakeGenericType(this.m_DelegateTypes[0]));
		}
	}

	// Token: 0x04007FE5 RID: 32741
	public new vp_Attempt<V>.Tryer<V> Try;

	// Token: 0x0200157D RID: 5501
	// (Invoke) Token: 0x0600AC4A RID: 44106
	public delegate bool Tryer<T>(T value);
}
