using System.Collections.ObjectModel;
using System.Windows.Input;
using MemoryGame.Models;

namespace MemoryGame.ViewModels
{
    public class StatisticsViewModel : BaseViewModel
    {
        private readonly StatisticsManager _statisticsManager;
        public ObservableCollection<GameSession> Sessions { get; }

        public event Action BackToMenuRequested;
        public ICommand BackToMenuCommand => new RelayCommand(_ => BackToMenuRequested?.Invoke());

        public StatisticsViewModel(StatisticsManager statisticsManager)
        {
            _statisticsManager = statisticsManager;
            Sessions = new ObservableCollection<GameSession>(_statisticsManager.Sessions);
        }

        public void Refresh()
        {
            Sessions.Clear();
            foreach (var s in _statisticsManager.Sessions) Sessions.Add(s);
        }
    }
}