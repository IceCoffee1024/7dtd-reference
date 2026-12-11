using System;
using UnityEngine;

// Token: 0x020014D6 RID: 5334
public abstract class ScriptBase : MonoBehaviour
{
	// Token: 0x170013D6 RID: 5078
	// (get) Token: 0x0600A6D9 RID: 42713 RVA: 0x003E3654 File Offset: 0x003E1854
	public new Transform transform
	{
		get
		{
			if (this.myTransform != null)
			{
				return this.myTransform;
			}
			return this.myTransform = base.transform;
		}
	}

	// Token: 0x170013D7 RID: 5079
	// (get) Token: 0x0600A6DA RID: 42714 RVA: 0x003E3688 File Offset: 0x003E1888
	public new GameObject gameObject
	{
		get
		{
			if (this.myGameObject != null)
			{
				return this.myGameObject;
			}
			return this.myGameObject = base.gameObject;
		}
	}

	// Token: 0x0600A6DB RID: 42715 RVA: 0x003E36B9 File Offset: 0x003E18B9
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void Awake()
	{
		this.className = base.GetType().Name;
		this.sbAwake();
	}

	// Token: 0x0600A6DC RID: 42716 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void sbAwake()
	{
	}

	// Token: 0x0600A6DD RID: 42717 RVA: 0x003E36D2 File Offset: 0x003E18D2
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void Update()
	{
		this.sbUpdate();
	}

	// Token: 0x0600A6DE RID: 42718 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void sbUpdate()
	{
	}

	// Token: 0x0600A6DF RID: 42719 RVA: 0x003E36DA File Offset: 0x003E18DA
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void FixedUpdate()
	{
		this.sbFixedUpdate();
	}

	// Token: 0x0600A6E0 RID: 42720 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void sbFixedUpdate()
	{
	}

	// Token: 0x0600A6E1 RID: 42721 RVA: 0x003E36E2 File Offset: 0x003E18E2
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void LateUpdate()
	{
		this.sbLateUpdate();
	}

	// Token: 0x0600A6E2 RID: 42722 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void sbLateUpdate()
	{
	}

	// Token: 0x0600A6E3 RID: 42723 RVA: 0x00002C47 File Offset: 0x00000E47
	[PublicizedFrom(EAccessModifier.Protected)]
	public ScriptBase()
	{
	}

	// Token: 0x04007C4F RID: 31823
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public Transform myTransform;

	// Token: 0x04007C50 RID: 31824
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public GameObject myGameObject;

	// Token: 0x04007C51 RID: 31825
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public string className;
}
