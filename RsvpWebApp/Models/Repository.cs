using Microsoft.AspNetCore.StaticAssets;

namespace RsvpWebApp.Models;

public class Repository
{
    private static List<GuestResponse> _guestResponses = new List<GuestResponse>();
    public static IEnumerable<GuestResponse> Responses => _guestResponses;

    public static void AddResponse(GuestResponse response)
    {
        _guestResponses.Add(response);
    }
}