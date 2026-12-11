using System;

namespace Twitch.PubSub
{
	// Token: 0x020018FD RID: 6397
	public class TwitchTopic
	{
		// Token: 0x0600C4B3 RID: 50355 RVA: 0x0000640C File Offset: 0x0000460C
		[PublicizedFrom(EAccessModifier.Private)]
		public TwitchTopic()
		{
		}

		// Token: 0x170018D5 RID: 6357
		// (get) Token: 0x0600C4B4 RID: 50356 RVA: 0x00485546 File Offset: 0x00483746
		// (set) Token: 0x0600C4B5 RID: 50357 RVA: 0x0048554E File Offset: 0x0048374E
		public string TopicString { get; set; }

		// Token: 0x0600C4B6 RID: 50358 RVA: 0x00485557 File Offset: 0x00483757
		public static TwitchTopic ChannelPoints(string channelId)
		{
			return new TwitchTopic
			{
				TopicString = string.Format("channel-points-channel-v1.{0}", channelId)
			};
		}

		// Token: 0x0600C4B7 RID: 50359 RVA: 0x0048556F File Offset: 0x0048376F
		public static TwitchTopic Bits(string channelId)
		{
			return new TwitchTopic
			{
				TopicString = string.Format("channel-bits-events-v2.{0}", channelId)
			};
		}

		// Token: 0x0600C4B8 RID: 50360 RVA: 0x00485587 File Offset: 0x00483787
		public static TwitchTopic Subscription(string channelId)
		{
			return new TwitchTopic
			{
				TopicString = string.Format("channel-subscribe-events-v1.{0}", channelId)
			};
		}

		// Token: 0x0600C4B9 RID: 50361 RVA: 0x0048559F File Offset: 0x0048379F
		public static TwitchTopic HypeTrain(string channelId)
		{
			return new TwitchTopic
			{
				TopicString = string.Format("hype-train-events-v1.{0}", channelId)
			};
		}

		// Token: 0x0600C4BA RID: 50362 RVA: 0x004855B7 File Offset: 0x004837B7
		public static TwitchTopic CreatorGoal(string channelId)
		{
			return new TwitchTopic
			{
				TopicString = string.Format("creator-goals-events-v1.{0}", channelId)
			};
		}
	}
}
