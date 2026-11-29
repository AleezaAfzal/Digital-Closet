using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using Vestaire.Models;
using Vestaire.Services;

namespace Vestaire.Controllers;

[Authorize]
public class CommunityController : Controller
{
    private readonly ILookRepository _lookRepository;
    private readonly UserRepository _userRepository;
    private readonly IMongoCollection<UserLike> _likes;
    
    public CommunityController(ILookRepository lookRepository, UserRepository userRepository, IMongoDatabase database)
    {
        _lookRepository = lookRepository;
        _userRepository = userRepository;
        _likes = database.GetCollection<UserLike>("UserLikes");
    }
    
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Index()
    {
        var allPublicLooks = await _lookRepository.GetAllPublicAsync();
        
        // Get user's liked looks
        var userLikes = await _likes.Find(l => l.UserId == UserId).ToListAsync();
        var likedLookIds = userLikes.Select(l => l.LookId).ToHashSet();
        
        // Fetch user data for each look
        var lookWithUsers = new List<(Look look, AppUser? user, bool isLiked)>();
        foreach (var look in allPublicLooks)
        {
            var user = await _userRepository.GetByIdAsync(look.UserId);
            var isLiked = likedLookIds.Contains(look.Id);
            lookWithUsers.Add((look, user, isLiked));
        }
        
        ViewBag.LooksWithUsers = lookWithUsers;
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> ToggleLike(string id)
    {
        var look = await _lookRepository.GetByIdAsync(id);
        if (look == null) return NotFound();

        // Check if user already liked this look
        var existingLike = await _likes.Find(l => l.UserId == UserId && l.LookId == id).FirstOrDefaultAsync();
        
        if (existingLike != null)
        {
            // Unlike - remove like and decrement count
            await _likes.DeleteOneAsync(l => l.Id == existingLike.Id);
            look.LikesCount = Math.Max(0, look.LikesCount - 1);
        }
        else
        {
            // Like - add like and increment count
            await _likes.InsertOneAsync(new UserLike { UserId = UserId, LookId = id });
            look.LikesCount += 1;
        }
        
        await _lookRepository.UpdateAsync(look);

        return RedirectToAction(nameof(Index));
    }
}
