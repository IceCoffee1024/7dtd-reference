using System;

// Token: 0x0200132E RID: 4910
public class UpdateLightOnAllMaterials : UpdateLight
{
	// Token: 0x06009B02 RID: 39682 RVA: 0x003ACD33 File Offset: 0x003AAF33
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void OnEnable()
	{
		base.OnEnable();
		if (!GameManager.IsDedicatedServer && GameLightManager.Instance != null)
		{
			GameLightManager.Instance.AddUpdateLight(this);
		}
	}

	// Token: 0x06009B03 RID: 39683 RVA: 0x003ACD54 File Offset: 0x003AAF54
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void OnDisable()
	{
		base.OnDisable();
		if (!GameManager.IsDedicatedServer && GameLightManager.Instance != null)
		{
			GameLightManager.Instance.RemoveUpdateLight(this);
		}
	}
}
