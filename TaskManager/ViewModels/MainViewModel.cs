using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TaskManager.Models;

namespace TaskManager.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    private string _newTodoTitle = string.Empty;

    public ObservableCollection<TodoItem> TodoItems { get; } = new();

    [RelayCommand]
    private void AddTodo()
    {
        if (!string.IsNullOrWhiteSpace(NewTodoTitle))
        {
            TodoItems.Add(new TodoItem { Title = NewTodoTitle });
            NewTodoTitle = string.Empty;
        }
    }

    [RelayCommand]
    private void RemoveTodo(TodoItem item)
    {
        TodoItems.Remove(item);
    }
}
