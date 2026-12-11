using System;

// Token: 0x0200050E RID: 1294
public class EntityLookHelper
{
	// Token: 0x06002A35 RID: 10805 RVA: 0x00108D0F File Offset: 0x00106F0F
	public EntityLookHelper(EntityAlive _e)
	{
		this.entity = _e;
	}

	// Token: 0x06002A36 RID: 10806 RVA: 0x00108D20 File Offset: 0x00106F20
	public void onUpdateLook()
	{
		if (this.entity.rotation.x > 1f)
		{
			EntityAlive entityAlive = this.entity;
			entityAlive.rotation.x = entityAlive.rotation.x - 1f;
			return;
		}
		if (this.entity.rotation.x < -1f)
		{
			EntityAlive entityAlive2 = this.entity;
			entityAlive2.rotation.x = entityAlive2.rotation.x + 1f;
		}
	}

	// Token: 0x04002012 RID: 8210
	[PublicizedFrom(EAccessModifier.Private)]
	public EntityAlive entity;
}
