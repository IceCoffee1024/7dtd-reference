using System;

namespace Webserver.LiveData
{
	// Token: 0x02001B74 RID: 7028
	public class Animals : EntityFilterList<EntityAnimal>
	{
		// Token: 0x0600D2C9 RID: 53961 RVA: 0x004C68B4 File Offset: 0x004C4AB4
		[PublicizedFrom(EAccessModifier.Protected)]
		public override EntityAnimal predicate(Entity _e)
		{
			EntityAnimal entityAnimal = _e as EntityAnimal;
			if (entityAnimal != null && entityAnimal.IsAlive())
			{
				return entityAnimal;
			}
			return null;
		}

		// Token: 0x0400A008 RID: 40968
		public static readonly Animals Instance = new Animals();
	}
}
