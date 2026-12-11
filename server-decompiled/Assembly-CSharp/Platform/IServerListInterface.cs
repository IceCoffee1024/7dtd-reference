using System;
using System.Collections.Generic;

namespace Platform
{
	// Token: 0x02001C17 RID: 7191
	public interface IServerListInterface
	{
		// Token: 0x17001B1C RID: 6940
		// (get) Token: 0x0600D62F RID: 54831
		bool IsPrefiltered { get; }

		// Token: 0x0600D630 RID: 54832
		void Init(IPlatform _owner);

		// Token: 0x0600D631 RID: 54833
		void RegisterGameServerFoundCallback(GameServerFoundCallback _serverFound, MaxResultsReachedCallback _maxResultsCallback, ServerSearchErrorCallback _sessionSearchErrorCallback);

		// Token: 0x17001B1D RID: 6941
		// (get) Token: 0x0600D632 RID: 54834
		bool IsRefreshing { get; }

		// Token: 0x0600D633 RID: 54835
		void StartSearch(IList<IServerListInterface.ServerFilter> _activeFilters);

		// Token: 0x0600D634 RID: 54836
		void StopSearch();

		// Token: 0x0600D635 RID: 54837
		void Disconnect();

		// Token: 0x0600D636 RID: 54838
		void GetSingleServerDetails(GameServerInfo _serverInfo, EServerRelationType _relation, GameServerFoundCallback _callback);

		// Token: 0x02001C18 RID: 7192
		public class ServerFilter
		{
			// Token: 0x0600D637 RID: 54839 RVA: 0x004D31F0 File Offset: 0x004D13F0
			public ServerFilter(string _name, IServerListInterface.ServerFilter.EServerFilterType _type = IServerListInterface.ServerFilter.EServerFilterType.Any, int _intMinValue = 0, int _intMaxValue = 0, bool _boolValue = false, string _stringNeedle = null)
			{
				this.Name = _name;
				this.Type = _type;
				this.IntMinValue = _intMinValue;
				this.IntMaxValue = _intMaxValue;
				this.BoolValue = _boolValue;
				this.StringNeedle = _stringNeedle;
			}

			// Token: 0x0400A30C RID: 41740
			public readonly string Name;

			// Token: 0x0400A30D RID: 41741
			public readonly IServerListInterface.ServerFilter.EServerFilterType Type;

			// Token: 0x0400A30E RID: 41742
			public readonly int IntMinValue;

			// Token: 0x0400A30F RID: 41743
			public readonly int IntMaxValue;

			// Token: 0x0400A310 RID: 41744
			public readonly bool BoolValue;

			// Token: 0x0400A311 RID: 41745
			public readonly string StringNeedle;

			// Token: 0x02001C19 RID: 7193
			public enum EServerFilterType
			{
				// Token: 0x0400A313 RID: 41747
				Any,
				// Token: 0x0400A314 RID: 41748
				BoolValue,
				// Token: 0x0400A315 RID: 41749
				IntValue,
				// Token: 0x0400A316 RID: 41750
				IntNotValue,
				// Token: 0x0400A317 RID: 41751
				IntMin,
				// Token: 0x0400A318 RID: 41752
				IntMax,
				// Token: 0x0400A319 RID: 41753
				IntRange,
				// Token: 0x0400A31A RID: 41754
				StringValue,
				// Token: 0x0400A31B RID: 41755
				StringContains
			}
		}
	}
}
