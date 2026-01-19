using System;
using CommunityToolkit.Mvvm.ComponentModel;

namespace TaskManager.Models;

public partial class TodoItem : ObservableObject
{
    [ObservableProperty]
    private string _title = string.Empty;

    [ObservableProperty]
    private bool _isCompleted;
    
    public Guid Id { get; } = Guid.NewGuid();
}
