using EventEase.Models;

namespace EventEase.Services;

public sealed class UserSessionState
{
    public UserSession? CurrentSession { get; private set; }

    public event Action? Changed;

    public void StartSession(RegistrationDetails user)
    {
        ArgumentNullException.ThrowIfNull(user);

        CurrentSession = new UserSession(Guid.NewGuid(), user, DateTimeOffset.UtcNow);
        Changed?.Invoke();
    }

    public void EndSession()
    {
        if (CurrentSession is null)
        {
            return;
        }

        CurrentSession = null;
        Changed?.Invoke();
    }
}
