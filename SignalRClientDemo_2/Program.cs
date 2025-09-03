using Microsoft.AspNetCore.SignalR.Client.Net20.Client;
using System;
using System.Threading;

namespace SignalRClientDemo_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.ReadKey();
            Console.WriteLine("Connecting...");
            HubConnection hubConnection = new HubConnectionBuilder()
              .WithUrl("http://localhost:5139/chathub")
              .Build();

            hubConnection.Closed += new EventHandler((s, m) =>
            {
                Console.WriteLine("The connection is down. Prepare to reconnect");
                Thread.Sleep(1000);
                hubConnection.StartAsync();
            });
            hubConnection.On<object>("MethodA", (message) =>
            {
                var encodedMsg = $"MethodA:  {message}";
                Console.WriteLine(encodedMsg);
            });
            hubConnection.On<object>("MethodB", (message) =>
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
