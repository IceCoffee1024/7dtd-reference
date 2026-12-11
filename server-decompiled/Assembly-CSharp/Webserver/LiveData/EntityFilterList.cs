using System;
using System.Collections.Generic;

namespace Webserver.LiveData
{
	// Token: 0x02001B75 RID: 7029
	public abstract class EntityFilterList<T> where T : Entity
	{
		// Token: 0x0600D2CC RID: 53964 RVA: 0x004C68EC File Offset: 0x004C4AEC
		public void Get(List<T> _list)
		{
			_list.Clear();
			try
			{
				List<Entity> list = GameManager.Instance.World.Entities.list;
				for (int i = 0; i < list.Count; i++)
				{
					Entity entity = list[i];
					T t = this.predicate(entity);
					if (t != null)
					{
						_list.Add(t);
					}
				}
			}
			catch (Exception ex)
			{
				Log.Exception(ex, string.Format("Failed to get entities of type {0}", typeof(T)), "WebServer", new SdtdErrorCodes?(SdtdErrorCodes.GenericError));
			}
		}

		// Token: 0x0600D2CD RID: 53965 RVA: 0x004C6988 File Offset: 0x004C4B88
		public int GetCount()
		{
			int num = 0;
			try
			{
				List<Entity> list = GameManager.Instance.World.Entities.list;
				for (int i = 0; i < list.Count; i++)
				{
					Entity entity = list[i];
					if (this.predicate(entity) != null)
					{
						num++;
					}
				}
			}
			catch (Exception ex)
			{
				Log.Exception(ex, string.Format("Failed to get entity count of type {0}", typeof(T)), "WebServer", new SdtdErrorCodes?(SdtdErrorCodes.GenericError));
			}
			return num;
		}

		// Token: 0x0600D2CE RID: 53966
		[PublicizedFrom(EAccessModifier.Protected)]
		public abstract T predicate(Entity _e);

		// Token: 0x0600D2CF RID: 53967 RVA: 0x0000640C File Offset: 0x0000460C
		[PublicizedFrom(EAccessModifier.Protected)]
		public EntityFilterList()
		{
		}
	}
}
