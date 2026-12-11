using System;

// Token: 0x02000413 RID: 1043
public abstract class AIDirectorComponent
{
	// Token: 0x06002031 RID: 8241 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void Connect()
	{
	}

	// Token: 0x06002032 RID: 8242 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void InitNewGame()
	{
	}

	// Token: 0x06002033 RID: 8243 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void Tick(double _dt)
	{
	}

	// Token: 0x06002034 RID: 8244 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void Read(PooledBinaryReader _stream, int _version)
	{
	}

	// Token: 0x06002035 RID: 8245 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void Write(PooledBinaryWriter _stream)
	{
	}

	// Token: 0x170003B4 RID: 948
	// (get) Token: 0x06002036 RID: 8246 RVA: 0x000C339D File Offset: 0x000C159D
	public GameRandom Random
	{
		get
		{
			return this.Director.random;
		}
	}

	// Token: 0x06002037 RID: 8247 RVA: 0x0000640C File Offset: 0x0000460C
	[PublicizedFrom(EAccessModifier.Protected)]
	public AIDirectorComponent()
	{
	}

	// Token: 0x040015F5 RID: 5621
	public AIDirector Director;
}
