using ScoutWeb.Models;
using Microsoft.JSInterop;
using System.Text.Json;

namespace ScoutWeb.Services;

public class ScoutService
{
    private readonly IJSRuntime _js;
    private const string StorageKey = "scout_data";

    public ScoutService(IJSRuntime js)
    {
        _js = js;
    }

    private List<Student> _students = new()
    {
        new Student 
        { 
            Name = "Kadem Özeroglu", 
            Class = "9A", 
            Specialties = "Informatik, Kreativ", 
            Hobbies = "Coden", 
            Age = 15,
            PhotoUrl = "https://images.unsplash.com/photo-1539571696357-5a69c17a67c6?w=400&h=400&fit=crop"
        },
        new Student 
        { 
            Name = "Sarah Schmidt", 
            Class = "10B", 
            Specialties = "Mathematik, Physik", 
            Hobbies = "Schach", 
            Age = 16,
            PhotoUrl = "https://images.unsplash.com/photo-1494790108377-be9c29b29330?w=400&h=400&fit=crop"
        }
    };

    public string AdminUsername { get; private set; } = "robert oral";
    private string _adminPassword = "robertistcool12345";
    public bool IsLoggedIn { get; private set; }
    public string CurrentUser => IsLoggedIn ? AdminUsername : string.Empty;
    public int VisitorCount { get; private set; } = 0;

    public event Action? OnChange;

    private bool _isInitialized = false;

    public async Task EnsureInitializedAsync()
    {
        if (_isInitialized) return;
        
        try 
        {
            var json = await _js.InvokeAsync<string>("localStorage.getItem", StorageKey);
            if (!string.IsNullOrEmpty(json))
            {
                var data = JsonSerializer.Deserialize<ScoutData>(json);
                if (data != null)
                {
                    _students = data.Students;
                    AdminUsername = data.AdminUsername;
                    _adminPassword = data.AdminPassword;
                    VisitorCount = data.VisitorCount;
                }
            }
        }
        catch { /* LocalStorage might be empty or unavailable */ }
        
        _isInitialized = true;
        NotifyStateChanged();
    }

    private async Task SaveStateAsync()
    {
        var data = new ScoutData
        {
            Students = _students,
            AdminUsername = AdminUsername,
            AdminPassword = _adminPassword,
            VisitorCount = VisitorCount
        };
        var json = JsonSerializer.Serialize(data);
        await _js.InvokeVoidAsync("localStorage.setItem", StorageKey, json);
    }

    public List<Student> GetStudents() => _students;

    public async Task IncrementVisitorCount()
    {
        VisitorCount++;
        await SaveStateAsync();
        NotifyStateChanged();
    }

    public async Task AddStudent(Student student)
    {
        _students.Add(student);
        await SaveStateAsync();
        NotifyStateChanged();
    }

    public async Task UpdateStudent(Student student)
    {
        var index = _students.FindIndex(s => s.Id == student.Id);
        if (index != -1)
        {
            _students[index] = student;
            await SaveStateAsync();
            NotifyStateChanged();
        }
    }

    public async Task DeleteStudent(string id)
    {
        _students.RemoveAll(s => s.Id == id);
        await SaveStateAsync();
        NotifyStateChanged();
    }

    public bool Login(string username, string password)
    {
        if (username == AdminUsername && password == _adminPassword)
        {
            IsLoggedIn = true;
            NotifyStateChanged();
            return true;
        }
        return false;
    }

    public async Task UpdateAdmin(string newUsername, string newPassword)
    {
        AdminUsername = newUsername;
        _adminPassword = newPassword;
        await SaveStateAsync();
        NotifyStateChanged();
    }

    public void Logout()
    {
        IsLoggedIn = false;
        NotifyStateChanged();
    }

    private void NotifyStateChanged() => OnChange?.Invoke();

    private class ScoutData
    {
        public List<Student> Students { get; set; } = new();
        public string AdminUsername { get; set; } = "";
        public string AdminPassword { get; set; } = "";
        public int VisitorCount { get; set; }
    }
}
