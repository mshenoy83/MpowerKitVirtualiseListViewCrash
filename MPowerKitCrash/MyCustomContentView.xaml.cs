using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace MPowerKitCrash;

public partial class MyCustomContentView : ContentView
{
	public MyCustomContentView()
	{
		InitializeComponent();
	}
}

public class CustomContentViewVM : ObservableObject
{
	public ObservableCollection<ItemVm> Items { get; } = new ObservableCollection<ItemVm>();
}

public class ItemVm
{
	public string Title { get; set; } = string.Empty;
	public string Subtitle { get; set; } = string.Empty;
}