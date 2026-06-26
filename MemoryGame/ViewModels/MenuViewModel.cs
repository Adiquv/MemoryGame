using System;
using System.Windows.Input;

namespace MemoryGame.ViewModels
{
    public class MenuViewModel : BaseViewModel
    {
        private bool _isCampaign = true;
        private bool _isCustomLevel;
        private int _cardCount = 8;

        public bool IsCampaign
        {
            get => _isCampaign;
            set { _isCampaign = value; OnPropertyChanged(); if (value) IsCustomLevel = false; }
        }

        public bool IsCustomLevel
        {
            get => _isCustomLevel;
            set { _isCustomLevel = value; OnPropertyChanged(); if (value) IsCampaign = false; }
        }

        public int CardCount
        {
            get => _cardCount;
            set
            {
                _cardCount = (value / 2) * 2;
                if (_cardCount < 4) _cardCount = 4;
                if (_cardCount > 36) _cardCount = 36;
                OnPropertyChanged();
            }
        }

        public event Action<bool, int> StartGameRequested;
        public event Action ShowStatisticsRequested;

        public ICommand StartGameCommand => new RelayCommand(_ => StartGameRequested?.Invoke(IsCampaign, CardCount));
        public ICommand ShowStatisticsCommand => new RelayCommand(_ => ShowStatisticsRequested?.Invoke());
    }
}