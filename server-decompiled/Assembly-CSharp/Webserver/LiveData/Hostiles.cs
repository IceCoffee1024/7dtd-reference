using System;

namespace Webserver.LiveData
{
	// Token: 0x02001B76 RID: 7030
	public class Hostiles : EntityFilterList<EntityEnemy>
	{
		// Token: 0x0600D2D0 RID: 53968 RVA: 0x004C6A1C File Offset: 0x004C4C1C
		[PublicizedFrom(EAccessModifier.Protected)]
		public override EntityEnemy predicate(Entity _e)
		{
			EntityEnemy entityEnemy = _e as EntityEnemy;
			if (entityEnemy != null && entityEnemy.IsAlive())
			{
				return entityEnemy;
			}
			return null;
		}

		// Token: 0x0400A009 RID: 40969
		public static readonly Hostiles Instance = new Hostiles();
	}
}
