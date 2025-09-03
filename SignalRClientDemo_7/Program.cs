using Microsoft.AspNetCore.SignalR.Client;

namespace SignalRClientDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.ReadKey();
            Console.WriteLine("Connecting...");
            var hubConnection = new HubConnectionBuilder()
                .WithUrl("http://localhost:5139/chathub")
                .Build();

            //注册监听方法On<string> 定义参数类型,数量  MethodA:方法名  message 方法参数
            hubConnection.On<string>("MethodA", (message) =>
            {
                var encodedMsg = $"MethodA:  {message}";
                Console.WriteLine(encodedMsg);

            });
            hubConnection.On<string>("MethodB", (message) =>
            {
                var encodedMsg = $"MethodB:  {message}";
                Console.WriteLine(encodedMsg);

            });

            hubConnection.StartAsync();

            while (true)
            {

                var key = Console.ReadKey();
                switch (key.Key)
                {
                    //加入组
                    case ConsoleKey.J:
                        hubConnection.SendAsync("JoinGroup", "GroupA");
                        Console.WriteLine("Send JoinGroupA");
                        break;
                    //离开组
                    case ConsoleKey.L:
                        hubConnection.SendAsync("LeaveGroup", "GroupA");
                        Console.WriteLine("Send LeaveGroupA");
                        break;
                    //发送组消息
                    case ConsoleKey.S:
                        hubConnection.SendAsync("SendGroupMessage", "GroupA", "MethodA", DateTime.Now);
                        Console.WriteLine("SendGroupMessage GroupA MethodA DateTime.Now");
                        break;
                    //发送全体消息
                    case ConsoleKey.A:
                        hubConnection.SendAsync("SendAllClientMessage", "MethodB", DateTime.Now);
                        Console.WriteLine("SendAllClientMessage MethodB DateTime.Now");
                        break;
                    default: break;
                }

            }
        }
    }
}