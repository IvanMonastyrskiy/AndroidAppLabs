using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace AndroidApp.ViewModels
{
    public partial class CellViewModel : ObservableObject
    {
        [ObservableProperty] private string text = "0";
    }
}
