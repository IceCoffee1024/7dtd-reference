using System;

namespace Platform.Local
{
	// Token: 0x02001D3D RID: 7485
	public class Api : IPlatformApi
	{
		// Token: 0x17001C59 RID: 7257
		// (get) Token: 0x0600DDC9 RID: 56777 RVA: 0x004EFDB0 File Offset: 0x004EDFB0
		public EApiStatus ClientApiStatus { get; }

		// Token: 0x1400013B RID: 315
		// (add) Token: 0x0600DDCA RID: 56778 RVA: 0x004EFDB8 File Offset: 0x004EDFB8
		// (remove) Token: 0x0600DDCB RID: 56779 RVA: 0x000027FC File Offset: 0x000009FC
		public event Action ClientApiInitialized
		{
			add
			{
				lock (this)
				{
					value();
				}
			}
			remove
			{
			}
		}

		// Token: 0x0600DDCC RID: 56780 RVA: 0x000027FC File Offset: 0x000009FC
		public void Init(IPlatform _owner)
		{
		}

		// Token: 0x0600DDCD RID: 56781 RVA: 0x0001FF61 File Offset: 0x0001E161
		public bool InitClientApis()
		{
			return true;
		}

		// Token: 0x0600DDCE RID: 56782 RVA: 0x0001FF61 File Offset: 0x0001E161
		public bool InitServerApis()
		{
			return true;
		}

		// Token: 0x0600DDCF RID: 56783 RVA: 0x000027FC File Offset: 0x000009FC
		public void ServerApiLoaded()
		{
		}

		// Token: 0x0600DDD0 RID: 56784 RVA: 0x000027FC File Offset: 0x000009FC
		public void Update()
		{
		}

		// Token: 0x0600DDD1 RID: 56785 RVA: 0x000027FC File Offset: 0x000009FC
		public void Destroy()
		{
		}

		// Token: 0x0600DDD2 RID: 56786 RVA: 0x00040FBC File Offset: 0x0003F1BC
		public float GetScreenBoundsValueFromSystem()
		{
			return 1f;
		}
	}
}
