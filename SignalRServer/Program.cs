namespace SignalRServer
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            //添加SignalR服务
            builder.Services.AddSignalR();
            builder.Services.AddCors(option => option.AddPolicy("SignalR_Policy", policy =>
                                    {
                                        policy
                                        .AllowAnyHeader()
                                        .AllowAnyMethod()
                                        .AllowCredentials()
                                        //因为跨域策略, 需要将所有需要访问SignalRServer的 WebClient列入WithOrigins的数组中
                                        .WithOrigins(new[] { "http://localhost:9527" });
                                    }));
            var app = builder.Build();

            //允许跨域 
            app.UseCors("SignalR_Policy");

            //注册Hub
            app.MapHub<ChatHub>("/chathub");
            app.Run();
        }
    }
}