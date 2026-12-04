using Questlog.Models;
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
using System.Windows.Shapes;

namespace Questlog
{
    /// <summary>
    /// Логика взаимодействия для EditGameWindow.xaml
    /// </summary>
    public partial class EditGameWindow : Window
    {
        private readonly Game editGame;
        public EditGameWindow(Game game)
        {
            InitializeComponent();
            editGame = game;
            ChangeGameTitle.Text = game.Title;
            ChangeGameHours.Text = Convert.ToString(game.Hours);
            ChangeGameGenre.Text= game.Genre;

           
        }

        private void SaveChangesButton_Click(object sender, RoutedEventArgs e)
        {
            string changedTitle = ChangeGameTitle.Text;
            string changedGenre = ChangeGameGenre.Text;
            if (!string.IsNullOrWhiteSpace(changedTitle) && !string.IsNullOrWhiteSpace(changedGenre) && double.TryParse(ChangeGameHours.Text, out double changedHours ) && editGame.SetHours(changedHours))
            {
                editGame.Title = changedTitle;
                editGame.Genre = changedGenre;
                var editWindow = new EditGameWindow(editGame);
                DialogResult = true;
            }
            else
            {
                MessageBox.Show("Invalid input!",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                    );
                
            }
        }

        private void CancelChangesButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
