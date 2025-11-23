using ReactiveUI;

namespace AvaloniaClicker.ViewModels;

public class MainViewModel : ViewModelBase
{
    private int _counter;

    public int Counter
    {
        get => _counter;
        set => this.RaiseAndSetIfChanged(ref _counter, value);
    }
}
