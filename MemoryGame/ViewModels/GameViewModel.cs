using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using MemoryGame.Models;
using MemoryGame.Services;

namespace MemoryGame.ViewModels
{
    public class CardViewModel : BaseViewModel
    {
        private bool _isFlipped;
        private bool _isMatched;

        public int Id { get; set; }
        public int PairId { get; set; }
        public string Content { get; set; }

        public bool IsFlipped
        {
            get => _isFlipped;
            set { _isFlipped = value; OnPropertyChanged(); }
        }

        public bool IsMatched
        {
            get => _isMatched;
            set { _isMatched = value; OnPropertyChanged(); }
        }
    }

    public class GameViewModel : BaseViewModel
    {
        private readonly bool _isCampaign;
        private readonly int _customCardCount;
        private readonly StatisticsManager _statisticsManager;
        private readonly AudioService _audioService;
        private int _currentLevel = 1;
        private int _totalCardOpens;
        private DateTime _sessionStart;
        private GameSession _currentSession;
        private CardViewModel _firstFlipped;
        private bool _isProcessing;
        private const int MaxLevel = 5;

        public ObservableCollection<CardViewModel> Cards { get; } = new ObservableCollection<CardViewModel>();

        private int _cardsOpenedCount;
        public int CardsOpenedCount
        {
            get => _cardsOpenedCount;
            set { _cardsOpenedCount = value; OnPropertyChanged(); }
        }

        private string _levelInfo;
        public string LevelInfo
        {
            get => _levelInfo;
            set { _levelInfo = value; OnPropertyChanged(); }
        }

        public event Action<bool> GameFinished;
        public event Action ShowStatisticsRequested;

        public ICommand CardClickCommand { get; }
        public ICommand FinishGameCommand { get; }

        public GameViewModel(bool isCampaign, int cardCount, StatisticsManager statisticsManager)
        {
            _isCampaign = isCampaign;
            _customCardCount = cardCount;
            _statisticsManager = statisticsManager;
            _audioService = new AudioService();

            CardClickCommand = new RelayCommand(OnCardClick);
            FinishGameCommand = new RelayCommand(_ => FinishGame(true));

            _sessionStart = DateTime.Now;
            _currentSession = new GameSession
            {
                StartTime = _sessionStart,
                GameMode = isCampaign ? "Кампания" : "Произвольный уровень",
                CardCount = isCampaign ? GetCardsForLevel(1) : cardCount
            };

            StartLevel();
        }

        private int GetCardsForLevel(int level) => 4 + level * 2;

        private void StartLevel()
        {
            Cards.Clear();
            _firstFlipped = null;
            _isProcessing = false;

            int cardCount = _isCampaign ? GetCardsForLevel(_currentLevel) : _customCardCount;
            int pairCount = cardCount / 2;

            var symbols = new[] { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R" };
            var pairs = new List<string>();
            for (int i = 0; i < pairCount; i++) { pairs.Add(symbols[i]); pairs.Add(symbols[i]); }

            var random = new Random();
            pairs = pairs.OrderBy(x => random.Next()).ToList();

            for (int i = 0; i < pairs.Count; i++)
                Cards.Add(new CardViewModel { Id = i, PairId = pairs[i][0], Content = pairs[i] });

            CardsOpenedCount = _totalCardOpens;
            LevelInfo = _isCampaign ? $"Уровень {_currentLevel} из {MaxLevel}" : "Произвольный уровень";
        }

        private async void OnCardClick(object parameter)
        {
            if (_isProcessing || !(parameter is CardViewModel card) || card.IsFlipped || card.IsMatched) return;
            if (_firstFlipped != null && _firstFlipped == card) return;

            card.IsFlipped = true;
            _totalCardOpens++;
            CardsOpenedCount = _totalCardOpens;
            _audioService.PlayCardOpen();

            if (_firstFlipped == null)
            {
                _firstFlipped = card;
            }
            else
            {
                _isProcessing = true;
                await Task.Delay(500);

                if (_firstFlipped.Content == card.Content)
                {
                    _firstFlipped.IsMatched = true;
                    card.IsMatched = true;
                    _audioService.PlayMatch();

                    if (Cards.All(c => c.IsMatched))
                    {
                        if (_isCampaign && _currentLevel < MaxLevel)
                        {
                            _currentLevel++;
                            await Task.Delay(800);
                            StartLevel();
                        }
                        else
                        {
                            _currentSession.EndTime = DateTime.Now;
                            _currentSession.TotalCardOpens = _totalCardOpens;
                            _currentSession.IsEarlyTerminated = false;
                            _statisticsManager.AddSession(_currentSession);
                            ShowStatisticsRequested?.Invoke();
                        }
                    }
                }
                else
                {
                    _audioService.PlayMismatch();
                    await Task.Delay(700);
                    _firstFlipped.IsFlipped = false;
                    card.IsFlipped = false;
                }

                _firstFlipped = null;
                _isProcessing = false;
            }
        }

        private void FinishGame(bool isEarly)
        {
            _currentSession.EndTime = DateTime.Now;
            _currentSession.TotalCardOpens = _totalCardOpens;
            _currentSession.IsEarlyTerminated = isEarly;
            _statisticsManager.AddSession(_currentSession);
            GameFinished?.Invoke(true);
        }
    }
}