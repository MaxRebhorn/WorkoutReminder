using WorkoutReminder.Models;
using WorkoutReminder.PageModels;

namespace WorkoutReminder.Pages
{
    public partial class MainPage : ContentPage
    {
        public MainPage(MainPageModel model)
        {
            InitializeComponent();
            BindingContext = model;
        }
    }
}