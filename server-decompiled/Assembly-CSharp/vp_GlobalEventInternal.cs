using System;
using System.Collections;

// Token: 0x0200158B RID: 5515
[PublicizedFrom(EAccessModifier.Internal)]
public static class vp_GlobalEventInternal
{
	// Token: 0x0600AC92 RID: 44178 RVA: 0x00407A45 File Offset: 0x00405C45
	public static vp_GlobalEventInternal.UnregisterException ShowUnregisterException(string name)
	{
		return new vp_GlobalEventInternal.UnregisterException(string.Format("Attempting to Unregister the event {0} but vp_GlobalEvent has not registered this event.", name));
	}

	// Token: 0x0600AC93 RID: 44179 RVA: 0x00407A57 File Offset: 0x00405C57
	public static vp_GlobalEventInternal.SendException ShowSendException(string name)
	{
		return new vp_GlobalEventInternal.SendException(string.Format("Attempting to Send the event {0} but vp_GlobalEvent has not registered this event.", name));
	}

	// Token: 0x04007FF7 RID: 32759
	public static Hashtable Callbacks = new Hashtable();

	// Token: 0x0200158C RID: 5516
	public class UnregisterException : Exception
	{
		// Token: 0x0600AC95 RID: 44181 RVA: 0x003CA7BF File Offset: 0x003C89BF
		public UnregisterException(string msg)
			: base(msg)
		{
		}
	}

	// Token: 0x0200158D RID: 5517
	public class SendException : Exception
	{
		// Token: 0x0600AC96 RID: 44182 RVA: 0x003CA7BF File Offset: 0x003C89BF
		public SendException(string msg)
			: base(msg)
		{
		}
	}
}
