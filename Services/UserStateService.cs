using EventEase.Models;

namespace EventEase.Services;

public class UserStateService
{
    public UserRegistration? CurrentUser { get; set; }

    public bool IsLoggedIn => CurrentUser != null;
}