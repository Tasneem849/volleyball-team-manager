using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace VBOS.Models;

public class Player : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;
    private int _id;
    private string _fullName = "";
    private string? _nickName;
    private string? _position;
    private string? _jerseyNumber;
    private DateTime? _birthDate;
    private DateTime _joinDate = DateTime.Today;
    private bool _isActive = true;
    public int Id
    {
        get => _id;
        set => SetProperty(ref _id, value);
    }
    public string FullName
    {
        get => _fullName;
        set => SetProperty(ref _fullName, value);
    }

    public string? NickName
    {
        get => _nickName;
        set => SetProperty(ref _nickName, value);
    }

    public string? Position
    {
        get => _position;
        set => SetProperty(ref _position, value);
    }

    public string? JerseyNumber
    {
        get => _jerseyNumber;
        set => SetProperty(ref _jerseyNumber, value);
    }

    public DateTime? BirthDate
    {
        get => _birthDate;
        set => SetProperty(ref _birthDate, value);
    }

    public DateTime JoinDate
    {
        get => _joinDate;
        set => SetProperty(ref _joinDate, value);
    }

    public bool IsActive
    {
        get => _isActive;
        set => SetProperty(ref _isActive, value);
    }
    public ICollection<PlayerScheduleAssignment> ScheduleAssignments { get; set; } = new List<PlayerScheduleAssignment>();
    public ICollection<AttendanceRecord> AttendanceRecords { get; set; } = new List<AttendanceRecord>();
    public ICollection<SkillAssessment> SkillAssessments { get; set; } = new List<SkillAssessment>();

    public ICollection<PlayerScheduleException> ScheduleExceptions { get; set; } = new List<PlayerScheduleException>();

    protected virtual void OnPropertyChanged(
        [CallerMemberName] string? propertyName = null
    )
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    protected bool SetProperty<T>(
        ref T field,
        T value,
        [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return false;

        field = value;

        OnPropertyChanged(propertyName);

        return true;
    }
}
