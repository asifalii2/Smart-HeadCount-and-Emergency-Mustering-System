using FypProject.Database;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;


namespace FypProject.Hubs
{
    public class FaceTerminalHub : Hub
    {
        private readonly ProjectContext _context;
        private readonly IDistributedCache _cache;
        public FaceTerminalHub(ProjectContext context, IDistributedCache cache)
        {
            _context = context;
            _cache = cache;
        }

        public override Task OnConnectedAsync()
        {
            Clients.Caller.SendAsync("OnConnected");
            return base.OnConnectedAsync();
        }

        public Task<string> GetConnectionId()
        {
            return Task.FromResult(Context.ConnectionId);
        }

        public async Task SaveUserConnection(string userID)
        {
            var row = await _context.tblusers.Where(m => m.userID == Convert.ToInt64(userID)).FirstOrDefaultAsync();
            if (row != null)
            {
                row.ConnectionId = Context.ConnectionId;
            }
            await _context.SaveChangesAsync();
        }

        public override Task OnDisconnectedAsync(Exception? exception)
        {
            var row = _context.tblusers.FirstOrDefault(con => con.ConnectionId == Context.ConnectionId);
            if (row != null)
            {
                row.ConnectionId = "xyz";
            }
            return base.OnDisconnectedAsync(exception);
        }
    }
}
