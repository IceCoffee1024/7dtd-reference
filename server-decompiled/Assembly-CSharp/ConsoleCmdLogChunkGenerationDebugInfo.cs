using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x0200023D RID: 573
[Preserve]
public class ConsoleCmdLogChunkGenerationDebugInfo : ConsoleCmdAbstract
{
	// Token: 0x06001125 RID: 4389 RVA: 0x0006CDAB File Offset: 0x0006AFAB
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string[] getCommands()
	{
		return new string[] { "lcg", "logChunkGenerationState" };
	}

	// Token: 0x06001126 RID: 4390 RVA: 0x0006CDC3 File Offset: 0x0006AFC3
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getDescription()
	{
		return "Log the chunk generation debug information for testing purposes.";
	}

	// Token: 0x06001127 RID: 4391 RVA: 0x0006CDCA File Offset: 0x0006AFCA
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getHelp()
	{
		return "lcg - log the current state of ChunkManager and ChunkProvider\r\nlcg ftw - test 'fell through world' debug logging\r\nlcg rs - test respawning stuck at spawn position debug logging\r\nlcg ws - test respawning stuck at generating world around player debug logging";
	}

	// Token: 0x170001A5 RID: 421
	// (get) Token: 0x06001128 RID: 4392 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool IsExecuteOnClient
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06001129 RID: 4393 RVA: 0x0006CDD4 File Offset: 0x0006AFD4
	public override void Execute(List<string> _params, CommandSenderInfo _senderInfo)
	{
		if (_params.Count == 0)
		{
			World world = GameManager.Instance.World;
			world.m_ChunkManager.LogCurrentGenerationState();
			ChunkCluster chunkCache = world.ChunkCache;
			ChunkProviderGenerateWorld chunkProviderGenerateWorld = ((chunkCache != null) ? chunkCache.ChunkProvider : null) as ChunkProviderGenerateWorld;
			if (chunkProviderGenerateWorld != null)
			{
				chunkProviderGenerateWorld.LogCurrentChunkGeneration();
			}
			return;
		}
		EntityPlayerLocal primaryPlayer = GameManager.Instance.World.GetPrimaryPlayer();
		string text = _params[0].ToLowerInvariant();
		if (text == "fellthroughworld" || text == "ftw")
		{
			primaryPlayer.LogFellThroughWorldDebugInfo();
			return;
		}
		if (text == "respawnstuck" || text == "rs")
		{
			primaryPlayer.MoveController.LogRespawnPositionStuck(primaryPlayer.position);
			return;
		}
		if (!(text == "worldstuck") && !(text == "ws"))
		{
			return;
		}
		primaryPlayer.MoveController.LogRespawnWorldStuck(0, 0);
	}
}
