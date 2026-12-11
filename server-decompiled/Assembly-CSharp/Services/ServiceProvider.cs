using System;
using System.Collections.Generic;

namespace Services
{
	// Token: 0x020016B3 RID: 5811
	public class ServiceProvider
	{
		// Token: 0x17001600 RID: 5632
		// (get) Token: 0x0600B590 RID: 46480 RVA: 0x0043F6DC File Offset: 0x0043D8DC
		// (set) Token: 0x0600B591 RID: 46481 RVA: 0x0043F6E3 File Offset: 0x0043D8E3
		public static ServiceProvider Instance
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		}

		// Token: 0x0600B592 RID: 46482 RVA: 0x0043F6EB File Offset: 0x0043D8EB
		public static void Init()
		{
			if (ServiceProvider.Instance != null)
			{
				Log.Out("ServiceProvider has already exists");
				return;
			}
			ServiceProvider.Instance = new ServiceProvider();
			ServiceProvider.Instance.InternalInit();
		}

		// Token: 0x0600B593 RID: 46483 RVA: 0x0043F713 File Offset: 0x0043D913
		[PublicizedFrom(EAccessModifier.Private)]
		public void InternalInit()
		{
			this._services = new Dictionary<Type, object>();
		}

		// Token: 0x0600B594 RID: 46484 RVA: 0x0043F720 File Offset: 0x0043D920
		public void Register(Type type, object obj)
		{
			this._services.Add(type, obj);
		}

		// Token: 0x0600B595 RID: 46485 RVA: 0x0043F72F File Offset: 0x0043D92F
		public T Get<T>()
		{
			return (T)((object)this._services[typeof(T)]);
		}

		// Token: 0x04008813 RID: 34835
		[PublicizedFrom(EAccessModifier.Private)]
		public Dictionary<Type, object> _services;
	}
}
