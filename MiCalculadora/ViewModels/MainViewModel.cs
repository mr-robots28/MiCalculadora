namespace MiCalculadora.ViewModels
{
    public partial class MainViewModel(ISemanticScreenReader screenReader) : BaseViewModel("MiCalculadora")
    {
        private int _count;

        [ObservableProperty]
        private string _countText = "Current count: 0";

        [RelayCommand]
        private void Increment()
        {
            _count++;
            CountText = $"Current count: {_count}";
            screenReader.Announce(CountText);
        }
    }
}
