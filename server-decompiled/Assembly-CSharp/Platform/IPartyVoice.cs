using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Platform
{
	// Token: 0x02001BE1 RID: 7137
	public interface IPartyVoice
	{
		// Token: 0x1400011D RID: 285
		// (add) Token: 0x0600D514 RID: 54548
		// (remove) Token: 0x0600D515 RID: 54549
		event Action Initialized;

		// Token: 0x17001AE3 RID: 6883
		// (get) Token: 0x0600D516 RID: 54550
		EPartyVoiceStatus Status { get; }

		// Token: 0x17001AE4 RID: 6884
		// (get) Token: 0x0600D517 RID: 54551
		bool InLobby { get; }

		// Token: 0x17001AE5 RID: 6885
		// (get) Token: 0x0600D518 RID: 54552
		bool InLobbyOrProgress { get; }

		// Token: 0x0600D519 RID: 54553
		void Init(IPlatform _owner);

		// Token: 0x0600D51A RID: 54554
		void Destroy();

		// Token: 0x0600D51B RID: 54555
		void CreateLobby(Action<string> _lobbyCreatedCallback);

		// Token: 0x0600D51C RID: 54556
		void JoinLobby(string _lobbyId);

		// Token: 0x0600D51D RID: 54557
		void LeaveLobby();

		// Token: 0x0600D51E RID: 54558
		void PromoteLeader(PlatformUserIdentifierAbs _newLeaderIdentifier);

		// Token: 0x0600D51F RID: 54559
		bool IsLobbyOwner();

		// Token: 0x1400011E RID: 286
		// (add) Token: 0x0600D520 RID: 54560
		// (remove) Token: 0x0600D521 RID: 54561
		event Action<IPartyVoice.EVoiceChannelAction> OnLocalPlayerStateChanged;

		// Token: 0x1400011F RID: 287
		// (add) Token: 0x0600D522 RID: 54562
		// (remove) Token: 0x0600D523 RID: 54563
		event Action<PlatformUserIdentifierAbs, IPartyVoice.EVoiceChannelAction> OnRemotePlayerStateChanged;

		// Token: 0x14000120 RID: 288
		// (add) Token: 0x0600D524 RID: 54564
		// (remove) Token: 0x0600D525 RID: 54565
		event Action<PlatformUserIdentifierAbs, IPartyVoice.EVoiceMemberState> OnRemotePlayerVoiceStateChanged;

		// Token: 0x0600D526 RID: 54566
		[return: TupleElementNames(new string[] { "inputDevices", "outputDevices" })]
		ValueTuple<IList<IPartyVoice.VoiceAudioDevice>, IList<IPartyVoice.VoiceAudioDevice>> GetDevicesList();

		// Token: 0x0600D527 RID: 54567
		void SetInputDevice(string _device);

		// Token: 0x0600D528 RID: 54568
		void SetOutputDevice(string _device);

		// Token: 0x17001AE6 RID: 6886
		// (get) Token: 0x0600D529 RID: 54569
		// (set) Token: 0x0600D52A RID: 54570
		bool MuteSelf { get; set; }

		// Token: 0x17001AE7 RID: 6887
		// (get) Token: 0x0600D52B RID: 54571
		// (set) Token: 0x0600D52C RID: 54572
		bool MuteOthers { get; set; }

		// Token: 0x17001AE8 RID: 6888
		// (get) Token: 0x0600D52D RID: 54573
		// (set) Token: 0x0600D52E RID: 54574
		float OutputVolume { get; set; }

		// Token: 0x0600D52F RID: 54575
		void BlockUser(PlatformUserIdentifierAbs _userIdentifier, bool _block);

		// Token: 0x02001BE2 RID: 7138
		public enum EVoiceMemberState
		{
			// Token: 0x0400A2BE RID: 41662
			Disabled,
			// Token: 0x0400A2BF RID: 41663
			Normal,
			// Token: 0x0400A2C0 RID: 41664
			Muted,
			// Token: 0x0400A2C1 RID: 41665
			VoiceActive
		}

		// Token: 0x02001BE3 RID: 7139
		public enum EVoiceChannelAction
		{
			// Token: 0x0400A2C3 RID: 41667
			Joined,
			// Token: 0x0400A2C4 RID: 41668
			Left
		}

		// Token: 0x02001BE4 RID: 7140
		public abstract class VoiceAudioDevice
		{
			// Token: 0x0600D530 RID: 54576 RVA: 0x004D2215 File Offset: 0x004D0415
			public VoiceAudioDevice(bool _isOutput, bool _isDefault)
			{
				this.IsOutput = _isOutput;
				this.IsDefault = _isDefault;
			}

			// Token: 0x17001AE9 RID: 6889
			// (get) Token: 0x0600D531 RID: 54577
			public abstract string Identifier { get; }

			// Token: 0x0400A2C5 RID: 41669
			public readonly bool IsOutput;

			// Token: 0x0400A2C6 RID: 41670
			public readonly bool IsDefault;
		}

		// Token: 0x02001BE5 RID: 7141
		public class VoiceAudioDeviceNotFound : IPartyVoice.VoiceAudioDevice
		{
			// Token: 0x0600D532 RID: 54578 RVA: 0x004D222B File Offset: 0x004D042B
			public VoiceAudioDeviceNotFound()
				: base(false, false)
			{
			}

			// Token: 0x0600D533 RID: 54579 RVA: 0x004D2235 File Offset: 0x004D0435
			public override string ToString()
			{
				return Localization.Get("noAudioDeviceFound", false, null);
			}

			// Token: 0x17001AEA RID: 6890
			// (get) Token: 0x0600D534 RID: 54580 RVA: 0x00032197 File Offset: 0x00030397
			public override string Identifier
			{
				get
				{
					return "";
				}
			}
		}

		// Token: 0x02001BE6 RID: 7142
		public class VoiceAudioDeviceDefault : IPartyVoice.VoiceAudioDevice
		{
			// Token: 0x0600D535 RID: 54581 RVA: 0x004D222B File Offset: 0x004D042B
			public VoiceAudioDeviceDefault()
				: base(false, false)
			{
			}

			// Token: 0x0600D536 RID: 54582 RVA: 0x004D2243 File Offset: 0x004D0443
			public override string ToString()
			{
				return Localization.Get("defaultAudioDevice", false, null);
			}

			// Token: 0x17001AEB RID: 6891
			// (get) Token: 0x0600D537 RID: 54583 RVA: 0x00032197 File Offset: 0x00030397
			public override string Identifier
			{
				get
				{
					return "";
				}
			}
		}
	}
}
