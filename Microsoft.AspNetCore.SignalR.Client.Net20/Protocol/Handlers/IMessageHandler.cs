using Microsoft.AspNetCore.SignalR.Client.Net20.Protocol.Messages;

namespace Microsoft.AspNetCore.SignalR.Client.Net20.Protocol.Handlers
{
    internal interface IMessageHandler
    {
        void Handler(HubMessage hubMessage);
    }
}
