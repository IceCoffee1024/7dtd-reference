using System;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000487 RID: 1159
[Preserve]
public class EntityAnimalRabbit : EntityAnimal
{
	// Token: 0x060023F4 RID: 9204 RVA: 0x000DA048 File Offset: 0x000D8248
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void Awake()
	{
		BoxCollider component = base.gameObject.GetComponent<BoxCollider>();
		if (component)
		{
			component.center = new Vector3(0f, 0.15f, 0f);
			component.size = new Vector3(0.4f, 0.4f, 0.4f);
		}
		base.Awake();
		Transform transform = base.transform.Find("Graphics/BlobShadowProjector");
		if (transform)
		{
			transform.gameObject.SetActive(false);
		}
	}

	// Token: 0x060023F5 RID: 9205 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override bool IsAttackValid()
	{
		return false;
	}
}
