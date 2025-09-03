using Microsoft.AspNetCore.SignalR;
namespace SignalRServer
{
    public class ChatHub : Hub
    {
        /// <summary>
        /// 连接事件
        /// </summary>
        /// <returns></returns>
        public override Task OnConnectedAsync()
        {
            Console.WriteLine($"用户{Context.ConnectionId}连接到服务器");
            return base.OnConnectedAsync();
        }

        /// <summary>
        /// 断开连接时的事件
        /// </summary>
        /// <param name="stopCalled"></param>
        /// <returns></returns>
        public override Task OnDisconnectedAsync(Exception? exception)
        {
            Console.WriteLine($"用户{Context.ConnectionId}断开服务器");
            return base.OnDisconnectedAsync(exception);
        }
        /// <summary>
        /// 加入组
        /// </summary>
        /// <param name="GroupName">组名</param>
        public void JoinGroup(string groupName)
        {
            Console.WriteLine($"用户{Context.ConnectionId}加入到组{groupName}");
            Groups.AddToGroupAsync(Context.ConnectionId, groupName);
        }
        /// <summary>
        /// 离开组
        /// </summary>
        /// <param name="groupName">组名</param> 
        public void LeaveGroup(string groupName)
        {
            Console.WriteLine($"用户{Context.ConnectionId}离开组{groupName}");
            Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
        }
        /// <summary>
        /// 发送组消息
        /// </summary>
        /// <param name="groupName">组名</param>
        /// <param name="methodName">需执行的方法名</param>
        /// <param name="Message">消息</param>
        public void SendGroupMessage(string groupName, string methodName, string Message)
        {
            Console.WriteLine($"用户{Context.ConnectionId}向组{groupName}发送[{methodName}]消息[{Message}]");
            Clients.Group(groupName).SendAsync(methodName, Message);

        }
        /// <summary>
        /// 给指定ConnectionId发送消息
        /// </summary>
        /// <param name="UserId">连接ID</param>
        /// <param name="methodName">需执行的方法名</param>
        /// <param name="Message">消息</param>
        public void SendClientMessage(string UserId, string methodName, string Message)
        {
            Console.WriteLine($"用户{Context.ConnectionId}向用户{UserId}发送[{methodName}]消息[{Message}]");
            Clients.Client(UserId).SendAsync(methodName, Message);
        }
        /// <summary>
        /// 给所有客户端发送消息
        /// </summary>
        /// <param name="methodName">需执行的方法名</param>
        /// <param name="Message">消息</param>
        public void SendAllClientMessage(string methodName, string Message)
        {
            Console.WriteLine($"用户{Context.ConnectionId}向全体用户发送[{methodName}]消息[{Message}]");
            Clients.All.SendAsync(methodName, Message);
        }
    }
}
