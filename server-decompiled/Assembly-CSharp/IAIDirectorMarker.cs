using System;
using UnityEngine;

// Token: 0x0200042E RID: 1070
public interface IAIDirectorMarker
{
	// Token: 0x060020C3 RID: 8387
	void Reference();

	// Token: 0x060020C4 RID: 8388
	bool Release();

	// Token: 0x060020C5 RID: 8389
	void Tick(double dt);

	// Token: 0x170003CD RID: 973
	// (get) Token: 0x060020C6 RID: 8390
	EntityPlayer Player { get; }

	// Token: 0x060020C7 RID: 8391
	double IntensityForPosition(Vector3 position);

	// Token: 0x170003CE RID: 974
	// (get) Token: 0x060020C8 RID: 8392
	Vector3 Position { get; }

	// Token: 0x170003CF RID: 975
	// (get) Token: 0x060020C9 RID: 8393
	Vector3 TargetPosition { get; }

	// Token: 0x170003D0 RID: 976
	// (get) Token: 0x060020CA RID: 8394
	bool Valid { get; }

	// Token: 0x170003D1 RID: 977
	// (get) Token: 0x060020CB RID: 8395
	float MaxRadius { get; }

	// Token: 0x170003D2 RID: 978
	// (get) Token: 0x060020CC RID: 8396
	float Radius { get; }

	// Token: 0x170003D3 RID: 979
	// (get) Token: 0x060020CD RID: 8397
	float TimeToLive { get; }

	// Token: 0x170003D4 RID: 980
	// (get) Token: 0x060020CE RID: 8398
	float ValidTime { get; }

	// Token: 0x170003D5 RID: 981
	// (get) Token: 0x060020CF RID: 8399
	float Speed { get; }

	// Token: 0x170003D6 RID: 982
	// (get) Token: 0x060020D0 RID: 8400
	int Priority { get; }

	// Token: 0x170003D7 RID: 983
	// (get) Token: 0x060020D1 RID: 8401
	bool InterruptsNonPlayerAttack { get; }

	// Token: 0x170003D8 RID: 984
	// (get) Token: 0x060020D2 RID: 8402
	bool IsDistraction { get; }
}
