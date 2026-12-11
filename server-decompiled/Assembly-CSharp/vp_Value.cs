using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine.Scripting;

// Token: 0x020015A9 RID: 5545
[Preserve]
public class vp_Value<V> : vp_Event
{
	// Token: 0x0600AD1B RID: 44315 RVA: 0x00409AFC File Offset: 0x00407CFC
	[Preserve]
	[PublicizedFrom(EAccessModifier.Protected)]
	public static T Empty<T>()
	{
		return default(T);
	}

	// Token: 0x0600AD1C RID: 44316 RVA: 0x000027FC File Offset: 0x000009FC
	[Preserve]
	[PublicizedFrom(EAccessModifier.Protected)]
	public static void Empty<T>(T value)
	{
	}

	// Token: 0x1700143E RID: 5182
	// (get) Token: 0x0600AD1D RID: 44317 RVA: 0x00409B12 File Offset: 0x00407D12
	[Preserve]
	public FieldInfo[] Fields
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.m_Fields;
		}
	}

	// Token: 0x0600AD1E RID: 44318 RVA: 0x004061F1 File Offset: 0x004043F1
	[Preserve]
	public vp_Value(string name)
		: base(name)
	{
		this.InitFields();
	}

	// Token: 0x0600AD1F RID: 44319 RVA: 0x00409B1C File Offset: 0x00407D1C
	public void DoNotCallAOTCompileFix()
	{
		vp_Value<V>.Empty<V>();
		vp_Value<V>.Empty<V>(default(V));
		throw new InvalidOperationException("This method is used for AOT code generation only. Do not call it at runtime.");
	}

	// Token: 0x0600AD20 RID: 44320 RVA: 0x00409B48 File Offset: 0x00407D48
	[Preserve]
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void InitFields()
	{
		this.m_Fields = new FieldInfo[]
		{
			base.GetType().GetField("Get"),
			base.GetType().GetField("Set")
		};
		base.StoreInvokerFieldNames();
		this.m_DelegateTypes = new Type[]
		{
			typeof(vp_Value<>.Getter<>),
			typeof(vp_Value<>.Setter<>)
		};
		this.m_DefaultMethods = new MethodInfo[]
		{
			base.GetStaticGenericMethod(base.GetType(), "Empty", typeof(void), this.m_ArgumentType),
			base.GetStaticGenericMethod(base.GetType(), "Empty", this.m_ArgumentType, typeof(void))
		};
		this.Prefixes = new Dictionary<string, int>
		{
			{ "get_OnValue_", 0 },
			{ "set_OnValue_", 1 }
		};
		if (this.m_DefaultMethods[0] != null)
		{
			base.SetFieldToLocalMethod(this.m_Fields[0], this.m_DefaultMethods[0], base.MakeGenericType(this.m_DelegateTypes[0]));
		}
		if (this.m_DefaultMethods[1] != null)
		{
			base.SetFieldToLocalMethod(this.m_Fields[1], this.m_DefaultMethods[1], base.MakeGenericType(this.m_DelegateTypes[1]));
		}
	}

	// Token: 0x0600AD21 RID: 44321 RVA: 0x00409C92 File Offset: 0x00407E92
	[Preserve]
	public override void Register(object t, string m, int v)
	{
		if (m == null)
		{
			return;
		}
		base.SetFieldToExternalMethod(t, this.m_Fields[v], m, base.MakeGenericType(this.m_DelegateTypes[v]));
		base.Refresh();
	}

	// Token: 0x0600AD22 RID: 44322 RVA: 0x00409CBC File Offset: 0x00407EBC
	[Preserve]
	public override void Unregister(object t)
	{
		if (this.m_DefaultMethods[0] != null)
		{
			base.SetFieldToLocalMethod(this.m_Fields[0], this.m_DefaultMethods[0], base.MakeGenericType(this.m_DelegateTypes[0]));
		}
		if (this.m_DefaultMethods[1] != null)
		{
			base.SetFieldToLocalMethod(this.m_Fields[1], this.m_DefaultMethods[1], base.MakeGenericType(this.m_DelegateTypes[1]));
		}
		base.Refresh();
	}

	// Token: 0x0400800D RID: 32781
	[Preserve]
	public vp_Value<V>.Getter<V> Get;

	// Token: 0x0400800E RID: 32782
	[Preserve]
	public vp_Value<V>.Setter<V> Set;

	// Token: 0x020015AA RID: 5546
	// (Invoke) Token: 0x0600AD24 RID: 44324
	[Preserve]
	public delegate T Getter<T>();

	// Token: 0x020015AB RID: 5547
	// (Invoke) Token: 0x0600AD28 RID: 44328
	[Preserve]
	public delegate void Setter<T>(T o);
}
