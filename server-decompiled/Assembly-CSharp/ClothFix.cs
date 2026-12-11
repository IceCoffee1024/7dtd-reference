using System;
using UnityEngine;

// Token: 0x020013F3 RID: 5107
public class ClothFix : MonoBehaviour
{
	// Token: 0x0600A035 RID: 41013 RVA: 0x003C84DF File Offset: 0x003C66DF
	[PublicizedFrom(EAccessModifier.Private)]
	public void Awake()
	{
		this.cloth = base.GetComponent<Cloth>();
	}

	// Token: 0x0600A036 RID: 41014 RVA: 0x003C84F0 File Offset: 0x003C66F0
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnEnable()
	{
		this.cloth.enabled = false;
		this.cloth.enabled = true;
		MeshCollider[] components = base.GetComponents<MeshCollider>();
		for (int i = 0; i < components.Length; i++)
		{
			global::UnityEngine.Object.Destroy(components[i]);
		}
	}

	// Token: 0x0600A037 RID: 41015 RVA: 0x003C8532 File Offset: 0x003C6732
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnDisable()
	{
		this.cloth.enabled = false;
	}

	// Token: 0x04007957 RID: 31063
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public Cloth cloth;
}
