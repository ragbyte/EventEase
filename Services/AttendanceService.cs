using EventEase.Models;

namespace EventEase.Services;

public class AttendanceService
{
    private readonly List<UserRegistration> _registrations = new();

    public List<UserRegistration> GetRegistrations()
    {
        return _registrations;
    }

    public void AddRegistration(UserRegistration user)
    {
        _registrations.Add(user);
    }
}