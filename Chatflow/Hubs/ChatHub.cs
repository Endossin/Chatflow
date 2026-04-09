using Chatflow.Data;
using Chatflow.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Chatflow.Hubs;

[Authorize]
public class ChatHub : Hub
{
    private readonly AppDbContext _db;

    public ChatHub(AppDbContext db)
    {
        _db = db;
    }

    public async Task JoinRoom(string roomName)
    {
        if (string.IsNullOrWhiteSpace(roomName))
            throw new HubException("Nome da sala inválido.");

        var room = await _db.Rooms.FirstOrDefaultAsync(r => r.Name == roomName);

        if (room == null)
        {
            room = new Room { Name = roomName };
            _db.Rooms.Add(room);
            await _db.SaveChangesAsync();
        }

        await Groups.AddToGroupAsync(Context.ConnectionId, roomName);

        var history = await _db.Messages
            .Where(m => m.Room.Name == roomName)
            .Include(m => m.User)
            .OrderByDescending(m => m.SentAt)
            .Take(50)
            .OrderBy(m => m.SentAt)
            .Select(m => new
            {
                m.User.Username,
                m.Content,
                m.SentAt
            })
            .ToListAsync();

        await Clients.Caller.SendAsync("LoadHistory", history);

        var username = Context.User!.Identity!.Name;
        await Clients.OthersInGroup(roomName).SendAsync("UserJoined", username);
    }

    public async Task SendMessage(string roomName, string content)
    {
        if (string.IsNullOrWhiteSpace(content))
            throw new HubException("Mensagem não pode ser vazia.");

        var userId = int.Parse(Context.User!.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var username = Context.User.Identity!.Name!;

        var room = await _db.Rooms.FirstOrDefaultAsync(r => r.Name == roomName)
            ?? throw new HubException("Sala não encontrada.");

        var message = new Message
        {
            Content = content,
            UserId = userId,
            RoomId = room.Id
        };

        _db.Messages.Add(message);
        await _db.SaveChangesAsync();

        await Clients.Group(roomName).SendAsync("ReceiveMessage", username, content, message.SentAt);
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var username = Context.User?.Identity?.Name;
        if (username != null)
            await Clients.All.SendAsync("UserLeft", username);

        await base.OnDisconnectedAsync(exception);
    }
}