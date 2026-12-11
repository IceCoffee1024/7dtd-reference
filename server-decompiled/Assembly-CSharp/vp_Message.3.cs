using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine.Scripting;

// Token: 0x0200159A RID: 5530
public class vp_Message<V, VResult> : vp_Message
{
	// Token: 0x0600ACD1 RID: 44241 RVA: 0x004087CC File Offset: 0x004069CC
	[Preserve]
	[PublicizedFrom(EAccessModifier.Protected)]
	public static TResult Empty<T, TResult>(T value)
	{
		return default(TResult);
	}

	// Token: 0x0600ACD2 RID: 44242 RVA: 0x004086BC File Offset: 0x004068BC
	[Preserve]
	public vp_Message(string name)
		: base(name)
	{
	}

	// Token: 0x0600ACD3 RID: 44243 RVA: 0x004087E4 File Offset: 0x004069E4
	[Preserve]
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void InitFields()
	{
		this.m_Fields = new FieldInfo[] { base.GetType().GetField("Send") };
		base.StoreInvokerFieldNames();
		this.m_DefaultMethods = new MethodInfo[] { base.GetStaticGenericMethod(base.GetType(), "Empty", this.m_ArgumentType, this.m_ReturnType) };
		this.m_DelegateTypes = new Type[] { typeof(vp_Message<, >.Sender<, >) };
		this.Prefixes = new Dictionary<string, int> { { "OnMessage_", 0 } };
		if (this.m_DefaultMethods[0] != null)
		{
			base.SetFieldToLocalMethod(this.m_Fields[0], this.m_DefaultMethods[0], base.MakeGenericType(this.m_DelegateTypes[0]));
		}
	}

	// Token: 0x0600ACD4 RID: 44244 RVA: 0x004088A6 File Offset: 0x00406AA6
	[Preserve]
	public override void Register(object t, string m, int v)
	{
		if (m == null)
		{
			return;
		}
		base.AddExternalMethodToField(t, this.m_Fields[0], m, base.MakeGenericType(this.m_DelegateTypes[0]));
		base.Refresh();
	}

	// Token: 0x0600ACD5 RID: 44245 RVA: 0x004086A5 File Offset: 0x004068A5
	[Preserve]
	public override void Unregister(object t)
	{
		base.RemoveExternalMethodFromField(t, this.m_Fields[0]);
		base.Refresh();
	}

	// Token: 0x04008002 RID: 32770
	[Preserve]
	public new vp_Message<V, VResult>.Sender<V, VResult> Send;

	// Token: 0x0200159B RID: 5531
	// (Invoke) Token: 0x0600ACD7 RID: 44247
	[Preserve]
	public delegate TResult Sender<T, TResult>(T value);
}
