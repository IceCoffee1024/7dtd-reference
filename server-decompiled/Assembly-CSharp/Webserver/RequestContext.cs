using System;
using System.Collections.Specialized;
using SpaceWizards.HttpListener;

namespace Webserver
{
	// Token: 0x02001B2E RID: 6958
	public class RequestContext
	{
		// Token: 0x17001A72 RID: 6770
		// (get) Token: 0x0600D141 RID: 53569 RVA: 0x004BD88C File Offset: 0x004BBA8C
		public NameValueCollection QueryParameters
		{
			get
			{
				NameValueCollection nameValueCollection;
				if ((nameValueCollection = this.queryParameters) == null)
				{
					nameValueCollection = (this.queryParameters = this.Request.QueryString);
				}
				return nameValueCollection;
			}
		}

		// Token: 0x0600D142 RID: 53570 RVA: 0x004BD8B8 File Offset: 0x004BBAB8
		public RequestContext(string _requestPath, HttpListenerRequest _request, HttpListenerResponse _response, WebConnection _connection, int _permissionLevel)
		{
			this.RequestPath = _requestPath;
			this.Request = _request;
			this.Response = _response;
			this.Connection = _connection;
			this.PermissionLevel = _permissionLevel;
			string httpMethod = _request.HttpMethod;
			ERequestMethod erequestMethod;
			if (!(httpMethod == "GET"))
			{
				if (!(httpMethod == "PUT"))
				{
					if (!(httpMethod == "POST"))
					{
						if (!(httpMethod == "DELETE"))
						{
							if (!(httpMethod == "HEAD"))
							{
								if (!(httpMethod == "OPTIONS"))
								{
									erequestMethod = ERequestMethod.Other;
								}
								else
								{
									erequestMethod = ERequestMethod.OPTIONS;
								}
							}
							else
							{
								erequestMethod = ERequestMethod.HEAD;
							}
						}
						else
						{
							erequestMethod = ERequestMethod.DELETE;
						}
					}
					else
					{
						erequestMethod = ERequestMethod.POST;
					}
				}
				else
				{
					erequestMethod = ERequestMethod.PUT;
				}
			}
			else
			{
				erequestMethod = ERequestMethod.GET;
			}
			this.Method = erequestMethod;
		}

		// Token: 0x04009E70 RID: 40560
		public string RequestPath;

		// Token: 0x04009E71 RID: 40561
		public readonly ERequestMethod Method;

		// Token: 0x04009E72 RID: 40562
		public readonly HttpListenerRequest Request;

		// Token: 0x04009E73 RID: 40563
		[PublicizedFrom(EAccessModifier.Private)]
		public NameValueCollection queryParameters;

		// Token: 0x04009E74 RID: 40564
		public readonly HttpListenerResponse Response;

		// Token: 0x04009E75 RID: 40565
		public readonly WebConnection Connection;

		// Token: 0x04009E76 RID: 40566
		public readonly int PermissionLevel;
	}
}
