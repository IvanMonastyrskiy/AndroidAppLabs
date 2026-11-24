using AndroidApp.ViewModels;
using Avalonia.Controls;
using System;
using System.Collections.Generic;
using System.Text;

namespace AndroidApp.Views
{
    public partial class V : UserControl
    {
        public V()
        {
            InitializeComponent();
            DataContext = new V_ViewModel();
        }
    }
}
