using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel;
using System.Windows;

namespace Questlog.Models
{
    public class Game(string title, string genre, double hours) : INotifyPropertyChanged
    {
        private string _title = title;
        public string Title
        {
            get 
            { 
                return _title; 
            }
            set
            {
                if (_title != value)
                {
                    _title = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Title)));
                    
                }
            }
        }
        private string _genre = genre;
        public string Genre
        {
            get
            {
                return _genre;
            }
            set
            {
                if (_genre != value)
                {
                    _genre = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Genre)));

                }
            }
        }
        private double _hours = hours;
        public double Hours
        {
            get
            {
                return _hours;
            }
            private set
            {
                if (_hours != value)
                {
                    _hours = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Hours)));

                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public void AddHours(double value)
        {
            if (value > 0 && double.IsFinite(value) && double.IsFinite(value + Hours))
            {
                Hours += value;
            }
        }
        public bool SetHours(double value)
        {
            if (value >= 0 && double.IsFinite(value))
            {
                Hours = value;
                return true;
            }
            return false;
        }

        private GameStatus status = GameStatus.Planned;

        public GameStatus Status
        {
            get
            {
                return status;
            }
            set
            {
                
                if (value != status)
                {
                    status = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Status)));
                    
                }
            }
        }

        public void PrintInfo()
        {
            //Console.WriteLine($"Game: {Title}\nGenre: {Genre}\nHours played: {Hours}\nPlaying Status: {Status}\n\n");
        }

    }
}
