using Microsoft.AspNetCore.SignalR;
using System.Collections.Concurrent;
using System.Text.Json;

namespace WebApplicationSingalR
{
    public class ActClass // 將 internal 改為 public 以符合公開方法參數存取範圍
    {
        /// <summary>
        /// FUN功能代號
        /// </summary>
        public string act { get; set; }

        /// <summary>
        /// 對象
        /// PS:'':也表示對象全部ALL
        /// </summary>
        public string to { get; set; }

        /// <summary>
        /// 對象之connectionId
        /// PS:'':也表示對象全部ALL
        /// </summary>
        public string targetConnectionId { get; set; }

        /// <summary>
        /// 內容
        /// </summary>
        public string content { get; set; }
    }
    public class ChatHub : Hub
    {
        private static readonly ConcurrentDictionary<string, string> _userConnections = new();

        public override Task OnConnectedAsync()
        {
            var http = Context.GetHttpContext();
            var user = http?.Request.Query["user"].ToString();
            if (!string.IsNullOrEmpty(user))
            {
                _userConnections.AddOrUpdate(user, Context.ConnectionId, (_, __) => Context.ConnectionId);
            }
            return base.OnConnectedAsync();
        }

        public override Task OnDisconnectedAsync(Exception? exception)
        {
            var pair = _userConnections.FirstOrDefault(kvp => kvp.Value == Context.ConnectionId);
            if (!string.IsNullOrEmpty(pair.Key))
            {
                _userConnections.TryRemove(pair.Key, out _);
            }
            return base.OnDisconnectedAsync(exception);
        }

        public async Task SendMessage(string user, string message)
        {
            // 解析傳入的 message JSON，擷取 act 與 content
            string? from = user;
            string? act = null;
            string? connectionId = null;
            string? content = null;
            ActClass ActC = new ActClass(); 
            try
            {                
                using var doc = JsonDocument.Parse(message);
                var root = doc.RootElement;
                if (!string.IsNullOrEmpty(user))
                {
                    _userConnections.AddOrUpdate(user, Context.ConnectionId, (_, __) => Context.ConnectionId);
                }

                if (root.TryGetProperty("act", out var actProp) && actProp.ValueKind == JsonValueKind.String)
                {
                    act = actProp.GetString();
                    ActC.act = act;
                }

                if (root.TryGetProperty("to", out var toProp) && toProp.ValueKind == JsonValueKind.String)
                {
                    connectionId = toProp.GetString();
                    ActC.to = connectionId;
                }

                if (root.TryGetProperty("content", out var contentProp) && contentProp.ValueKind == JsonValueKind.String)
                {
                    content = contentProp.GetString();
                    ActC.content = content;
                }

                await Adapter(ActC, user);
            }
            catch (JsonException jsonEx)
            {
                // JSON 解析錯誤回傳給發送者
                await Clients.Caller.SendAsync("ReceiveError", $"JSON 解析錯誤: {jsonEx.Message}");
            }
            catch (Exception ex)
            {
                // 其他例外也回傳給發送者
                await Clients.Caller.SendAsync("ReceiveError", $"伺服器錯誤: {ex.Message}");
            }

            //await Clients.All.SendAsync("ReceiveMessage", user, message);
        }
        
        public async Task Adapter(ActClass AC, string user)
        {
            switch (AC.act)
            {
                case "Msg":
                    if (AC.to.ToString().ToUpper() == "ALL" || AC.to.ToString() == "")
                    {
                        await Clients.All.SendAsync("ReceiveMessage", user, AC.content);
                    }
                    else
                    {
                        //特定對象
                        // 特定對象：假設 connectionId 為 user id（或其他 key），先嘗試從映射取得 connectionId
                        if (_userConnections.TryGetValue(AC.to, out var targetConnectionId) && !string.IsNullOrEmpty(targetConnectionId))
                        {
                            await Clients.Client(targetConnectionId).SendAsync("ReceiveMessage", user, AC.content);
                        }
                        else
                        {
                            await Clients.Caller.SendAsync("ReceiveError", "找不到指定的目標連線");
                        }
                    }
                    break;
                default:
                    // JSON 解析錯誤回傳給發送者
                    await Clients.Caller.SendAsync("ReceiveError", "功能代碼不明");
                    break;
            }
        }
    }
}
