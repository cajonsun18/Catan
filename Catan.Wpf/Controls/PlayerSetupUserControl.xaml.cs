using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Catan.Wpf.Controls
{
    /// <summary>
    /// Interaktionslogik für PlayerSetupUserControl.xaml
    /// </summary>
    public partial class PlayerSetupUserControl : UserControl
    {
        public PlayerSetupUserControl()
        {
            InitializeComponent();
        }

        private void PlayerNameTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                tBPlayerName.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
                e.Handled = true;
            }
        }
    }
}
