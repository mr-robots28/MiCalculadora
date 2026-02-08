namespace MiCalculadora.ViewModels
{
    public partial class BaseViewModel(string title = "") : ObservableObject
    {
        [ObservableProperty]
        private string _title = title;
    }
}
