using System;

namespace Platform
{
	// Token: 0x02001C25 RID: 7205
	public interface IPlatformUserBlockedResults
	{
		// Token: 0x17001B27 RID: 6951
		// (get) Token: 0x0600D667 RID: 54887
		IPlatformUser User { get; }

		// Token: 0x0600D668 RID: 54888
		void Block(EBlockType blockType);

		// Token: 0x0600D669 RID: 54889 RVA: 0x004D32E0 File Offset: 0x004D14E0
		void BlockAll()
		{
			foreach (EBlockType eblockType in EnumUtils.Values<EBlockType>())
			{
				this.Block(eblockType);
			}
		}

		// Token: 0x0600D66A RID: 54890
		void Error();
	}
}
