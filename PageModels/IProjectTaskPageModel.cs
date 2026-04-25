using CommunityToolkit.Mvvm.Input;
using WorkoutReminder.Models;

namespace WorkoutReminder.PageModels
{
    public interface IProjectTaskPageModel
    {
        IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
        bool IsBusy { get; }
    }
}