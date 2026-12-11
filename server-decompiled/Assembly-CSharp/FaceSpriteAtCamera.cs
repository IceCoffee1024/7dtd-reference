using System;
using UnityEngine;

// Token: 0x0200136D RID: 4973
public class FaceSpriteAtCamera : MonoBehaviour
{
	// Token: 0x06009C72 RID: 40050 RVA: 0x003B2DF7 File Offset: 0x003B0FF7
	[PublicizedFrom(EAccessModifier.Protected)]
	public void Start()
	{
		if (GameManager.IsDedicatedServer)
		{
			global::UnityEngine.Object.Destroy(this);
		}
	}

	// Token: 0x06009C73 RID: 40051 RVA: 0x003B2DF7 File Offset: 0x003B0FF7
	[PublicizedFrom(EAccessModifier.Protected)]
	public void Awake()
	{
		if (GameManager.IsDedicatedServer)
		{
			global::UnityEngine.Object.Destroy(this);
		}
	}

	// Token: 0x06009C74 RID: 40052 RVA: 0x003B2E06 File Offset: 0x003B1006
	[PublicizedFrom(EAccessModifier.Protected)]
	public void OnEnable()
	{
		this.mainCamera = null;
	}

	// Token: 0x06009C75 RID: 40053 RVA: 0x003B2E10 File Offset: 0x003B1010
	[PublicizedFrom(EAccessModifier.Protected)]
	public void Update()
	{
		if (this.mainCamera == null)
		{
			this.mainCamera = Camera.main;
		}
		if (this.mainCamera != null)
		{
			base.transform.LookAt(this.mainCamera.transform.position, -Vector3.up);
		}
	}

	// Token: 0x040075F3 RID: 30195
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public Camera mainCamera;
}
