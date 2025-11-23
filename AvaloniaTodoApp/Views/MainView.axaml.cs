using Avalonia.Controls;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AvaloniaTodoApp.Views;

public partial class MainView : UserControl
{
    private List<string> tasks = new List<string>();
    public MainView()
    {
        InitializeComponent();
    }
    private void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (!string.IsNullOrWhiteSpace(TaskInput.Text))
        {
            tasks.Add(TaskInput.Text);
            UpdateList();
            TaskInput.Text = "";
        }
    }

    private void Button_Click_1(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        tasks.Clear();
        UpdateList();
    }

    private void UpdateList()
    {
        TasksList.Items.Clear();
        foreach (var task in tasks)
        {
            TasksList.Items.Add(task);
        }
    }
}

