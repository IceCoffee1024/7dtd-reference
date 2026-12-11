using System;

namespace Platform
{
	// Token: 0x02001C02 RID: 7170
	public static class ESaveGameProviderStatusExtensions
	{
		// Token: 0x0600D5ED RID: 54765 RVA: 0x004D2D8E File Offset: 0x004D0F8E
		public static bool IsTerminal(this ESaveGameProviderStatus status)
		{
			switch (status)
			{
			case ESaveGameProviderStatus.Uninitialized:
			case ESaveGameProviderStatus.TemporaryError:
				return false;
			case ESaveGameProviderStatus.Ok:
			case ESaveGameProviderStatus.PermanentError:
				return true;
			default:
				throw new ArgumentOutOfRangeException("status", status, null);
			}
		}
	}
}
