using System;
using System.Collections;
using UnityEngine;

// Token: 0x020014C8 RID: 5320
public class RemoveSelfLater : MonoBehaviour
{
	// Token: 0x0600A67E RID: 42622 RVA: 0x003E15FF File Offset: 0x003DF7FF
	[PublicizedFrom(EAccessModifier.Private)]
	public void Start()
	{
		base.StartCoroutine(this.remove());
	}

	// Token: 0x0600A67F RID: 42623 RVA: 0x003E160E File Offset: 0x003DF80E
	[PublicizedFrom(EAccessModifier.Private)]
	public IEnumerator remove()
	{
		yield return new WaitForSeconds(this.WaitSeconds);
		global::UnityEngine.Object.Destroy(base.gameObject);
		yield break;
	}

	// Token: 0x04007BFC RID: 31740
	public float WaitSeconds = 1f;
}
