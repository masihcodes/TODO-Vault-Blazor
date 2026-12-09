using TODOs.Models.DOTs;

namespace TODOs.Portal.Services;


public class Session
{
    public Action? Change;

    public UserResDto? User { get; set; }
    public AuthResDto? UserCred { get; set; }
    public string ApiKey { get; set; } = "";
    public bool IsAuthenticated => UserCred is not null && !string.IsNullOrWhiteSpace(UserCred.AccessToken) && UserCred.ExpiresAt > DateTime.UtcNow;

    public string Theme { get; set; } = "";

    public ToDoResDto? SelectedTodo { get; set; }



    public void SetUserInfo(AuthResDto userCred, UserResDto user, string apiKey)
    {
        UserCred = userCred;
        User = user;
        ApiKey = apiKey;
        Change?.Invoke();
    }

    public void Clear()
    {
        User = null;
        UserCred = null;
        ApiKey = "";
        Change?.Invoke();
    }

    public void SetTheme(string theme)
    {
        Theme = theme;
        Change?.Invoke();
    }

    public void SetSelectedTodo(ToDoResDto? todo)
    {
        SelectedTodo = todo;
        Change?.Invoke();
    }

    public void ClearSelectedTodo()
    {
        SelectedTodo = null;
        Change?.Invoke();
    }
}
