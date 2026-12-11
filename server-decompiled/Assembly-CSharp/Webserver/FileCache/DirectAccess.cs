using System;
using System.IO;

namespace Webserver.FileCache
{
	// Token: 0x02001B78 RID: 7032
	public class DirectAccess : AbstractCache
	{
		// Token: 0x0600D2D8 RID: 53976 RVA: 0x004C6AE8 File Offset: 0x004C4CE8
		public override byte[] GetFileContent(string _filename)
		{
			try
			{
				return File.Exists(_filename) ? File.ReadAllBytes(_filename) : null;
			}
			catch (Exception ex)
			{
				Log.Out(string.Format("Error in DirectAccess.GetFileContent: {0}", ex));
			}
			return null;
		}

		// Token: 0x0600D2D9 RID: 53977 RVA: 0x004BA66C File Offset: 0x004B886C
		public override ValueTuple<int, int> Invalidate()
		{
			return new ValueTuple<int, int>(0, 0);
		}
	}
}
