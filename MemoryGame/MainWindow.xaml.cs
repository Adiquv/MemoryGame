using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using MemoryGame.Models;
using MemoryGame.ViewModels;

namespace MemoryGame
{
    public partial class MainWindow : Window
    {
        private readonly StatisticsManager _stats = new StatisticsManager();

        public MainWindow()
        {
            InitializeComponent();
            _stats.Load();
            ShowMenu();
        }

        private void ShowMenu()
        {
            var vm = new MenuViewModel();
            vm.StartGameRequested += (campaign, count) => StartGame(campaign, count);
            vm.ShowStatisticsRequested += ShowStats;

            var panel = new StackPanel { VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center, Width = 400 };

            panel.Children.Add(new TextBlock { Text = "ПОИСК ПАРНЫХ КАРТОЧЕК", FontSize = 30, FontWeight = FontWeights.Bold, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 0, 0, 30), TextWrapping = TextWrapping.Wrap });

            var rbCampaign = new RadioButton { Content = "Кампания", FontSize = 18, IsChecked = true, Margin = new Thickness(0, 5, 0, 5) };
            rbCampaign.SetBinding(RadioButton.IsCheckedProperty, new Binding("IsCampaign") { Source = vm, Mode = BindingMode.TwoWay });
            panel.Children.Add(rbCampaign);

            var rbCustom = new RadioButton { Content = "Произвольный уровень", FontSize = 18, Margin = new Thickness(0, 5, 0, 5) };
            rbCustom.SetBinding(RadioButton.IsCheckedProperty, new Binding("IsCustomLevel") { Source = vm, Mode = BindingMode.TwoWay });
            panel.Children.Add(rbCustom);

            var cardPanel = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 10, 0, 10) };
            cardPanel.Children.Add(new TextBlock { Text = "Карточек: ", FontSize = 14, VerticalAlignment = VerticalAlignment.Center });
            var txtCount = new TextBox { Text = "8", Width = 50, FontSize = 14, TextAlignment = TextAlignment.Center };
            txtCount.SetBinding(TextBox.TextProperty, new Binding("CardCount") { Source = vm, Mode = BindingMode.TwoWay, UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged });
            cardPanel.Children.Add(txtCount);
            cardPanel.SetBinding(StackPanel.VisibilityProperty, new Binding("IsCustomLevel") { Source = vm, Converter = new BooleanToVisibilityConverter() });
            panel.Children.Add(cardPanel);

            var btnStart = new Button { Content = "НАЧАТЬ ИГРУ", FontSize = 18, Width = 250, Height = 50, Margin = new Thickness(0, 15, 0, 10) };
            btnStart.Click += (s, e) => vm.StartGameCommand.Execute(null);
            panel.Children.Add(btnStart);

            var btnStats = new Button { Content = "СТАТИСТИКА", FontSize = 18, Width = 250, Height = 50 };
            btnStats.Click += (s, e) => vm.ShowStatisticsCommand.Execute(null);
            panel.Children.Add(btnStats);

            MainGrid.Children.Clear();
            MainGrid.Children.Add(panel);
        }

        private GameViewModel _currentGameVM;

        private void StartGame(bool isCampaign, int cardCount)
        {
            _currentGameVM = new GameViewModel(isCampaign, cardCount, _stats);
            _currentGameVM.GameFinished += _ => ShowMenu();
            _currentGameVM.ShowStatisticsRequested += ShowStats;

            var gamePanel = new Grid();
            gamePanel.RowDefinitions.Add(new RowDefinition { Height = new GridLength(60) });
            gamePanel.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            var topPanel = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(10) };

            var lblLevel = new TextBlock { FontSize = 18, FontWeight = FontWeights.Bold, Margin = new Thickness(0, 0, 30, 0) };
            lblLevel.SetBinding(TextBlock.TextProperty, new Binding("LevelInfo") { Source = _currentGameVM });
            topPanel.Children.Add(lblLevel);

            var lblOpens = new TextBlock { FontSize = 18, Margin = new Thickness(0, 0, 30, 0) };
            lblOpens.SetBinding(TextBlock.TextProperty, new Binding("CardsOpenedCount") { Source = _currentGameVM, StringFormat = "Открытий: {0}" });
            topPanel.Children.Add(lblOpens);

            var btnEnd = new Button { Content = "Завершить", FontSize = 14, Width = 120, Height = 35 };
            btnEnd.Click += (s, e) => _currentGameVM.FinishGameCommand.Execute(null);
            topPanel.Children.Add(btnEnd);

            Grid.SetRow(topPanel, 0);
            gamePanel.Children.Add(topPanel);

            var itemsControl = new ListBox
            {
                ItemsSource = _currentGameVM.Cards,
                Margin = new Thickness(20),
                BorderThickness = new Thickness(0),
                Background = Brushes.Transparent
            };
            itemsControl.ItemTemplate = CreateCardTemplate();
            itemsControl.ItemsPanel = new ItemsPanelTemplate(new FrameworkElementFactory(typeof(WrapPanel)));
            itemsControl.SelectionChanged += (s, e) => { ((ListBox)s).SelectedIndex = -1; };

            Grid.SetRow(itemsControl, 1);
            gamePanel.Children.Add(itemsControl);

            MainGrid.Children.Clear();
            MainGrid.Children.Add(gamePanel);
        }

        private DataTemplate CreateCardTemplate()
        {
            var template = new DataTemplate();

            var borderFactory = new FrameworkElementFactory(typeof(Border));
            borderFactory.SetValue(Border.WidthProperty, 80.0);
            borderFactory.SetValue(Border.HeightProperty, 100.0);
            borderFactory.SetValue(Border.MarginProperty, new Thickness(5));
            borderFactory.SetValue(Border.CornerRadiusProperty, new CornerRadius(8));
            borderFactory.SetValue(Border.CursorProperty, Cursors.Hand);

            var gridFactory = new FrameworkElementFactory(typeof(Grid));

            var contentText = new FrameworkElementFactory(typeof(TextBlock));
            contentText.SetValue(TextBlock.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            contentText.SetValue(TextBlock.VerticalAlignmentProperty, VerticalAlignment.Center);
            contentText.SetValue(TextBlock.FontSizeProperty, 32.0);
            contentText.SetValue(TextBlock.FontWeightProperty, FontWeights.Bold);
            contentText.SetBinding(TextBlock.TextProperty, new Binding("Content"));
            contentText.SetBinding(TextBlock.VisibilityProperty, new Binding("IsFlipped") { Converter = new BooleanToVisibilityConverter() });

            var questionText = new FrameworkElementFactory(typeof(TextBlock));
            questionText.SetValue(TextBlock.TextProperty, "?");
            questionText.SetValue(TextBlock.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            questionText.SetValue(TextBlock.VerticalAlignmentProperty, VerticalAlignment.Center);
            questionText.SetValue(TextBlock.FontSizeProperty, 32.0);
            questionText.SetValue(TextBlock.FontWeightProperty, FontWeights.Bold);
            questionText.SetValue(TextBlock.ForegroundProperty, Brushes.White);
            questionText.SetBinding(TextBlock.VisibilityProperty, new Binding("IsFlipped") { Converter = new InvertBoolToVisibilityConverter() });

            gridFactory.AppendChild(contentText);
            gridFactory.AppendChild(questionText);
            borderFactory.AppendChild(gridFactory);

            var style = new Style(typeof(Border));

            var matchedTrigger = new DataTrigger { Binding = new Binding("IsMatched"), Value = true };
            matchedTrigger.Setters.Add(new Setter(Border.BackgroundProperty, Brushes.LightGreen));
            style.Triggers.Add(matchedTrigger);

            var flippedTrigger = new DataTrigger { Binding = new Binding("IsFlipped"), Value = true };
            flippedTrigger.Setters.Add(new Setter(Border.BackgroundProperty, Brushes.White));
            style.Triggers.Add(flippedTrigger);

            var defaultTrigger = new DataTrigger { Binding = new Binding("IsFlipped"), Value = false };
            defaultTrigger.Setters.Add(new Setter(Border.BackgroundProperty, new SolidColorBrush(Color.FromRgb(70, 130, 180))));
            style.Triggers.Add(defaultTrigger);

            borderFactory.SetValue(Border.StyleProperty, style);

            borderFactory.AddHandler(Border.MouseLeftButtonDownEvent, new MouseButtonEventHandler((s, e) =>
            {
                var border = s as Border;
                if (border?.DataContext is CardViewModel card)
                {
                    _currentGameVM?.CardClickCommand.Execute(card);
                }
            }));

            template.VisualTree = borderFactory;
            return template;
        }

        private void ShowStats()
        {
            var vm = new StatisticsViewModel(_stats);
            vm.BackToMenuRequested += ShowMenu;
            vm.Refresh();

            var grid = new Grid();
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(60) });
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(60) });

            var title = new TextBlock { Text = "СТАТИСТИКА", FontSize = 28, FontWeight = FontWeights.Bold, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
            Grid.SetRow(title, 0);
            grid.Children.Add(title);

            var scroll = new ScrollViewer { Margin = new Thickness(10) };
            Grid.SetRow(scroll, 1);

            var listPanel = new StackPanel();
            scroll.Content = listPanel;

            var header = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 10) };
            header.Children.Add(CreateHeaderText(" № ", 35));
            header.Children.Add(CreateHeaderText("Режим", 100));
            header.Children.Add(CreateHeaderText("Карт", 45));
            header.Children.Add(CreateHeaderText("Начало", 100));
            header.Children.Add(CreateHeaderText("Конец", 100));
            header.Children.Add(CreateHeaderText("Длит.", 80));
            header.Children.Add(CreateHeaderText("Откр.", 55));
            header.Children.Add(CreateHeaderText("Доср.", 55));
            listPanel.Children.Add(header);

            foreach (var s in vm.Sessions)
            {
                var row = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 2, 0, 2) };
                row.Children.Add(CreateRowText(s.SessionNumber.ToString(), 35));
                row.Children.Add(CreateRowText(s.GameMode, 100));
                row.Children.Add(CreateRowText(s.CardCount.ToString(), 45));
                row.Children.Add(CreateRowText(s.StartTime.ToString("dd.MM HH:mm"), 100));
                row.Children.Add(CreateRowText(s.EndTime?.ToString("dd.MM HH:mm") ?? "-", 100));
                row.Children.Add(CreateRowText(s.Duration.ToString(@"hh\:mm\:ss"), 80));
                row.Children.Add(CreateRowText(s.TotalCardOpens.ToString(), 55));
                row.Children.Add(CreateRowText(s.IsEarlyTerminated ? "Да" : "Нет", 55));
                listPanel.Children.Add(row);
            }

            grid.Children.Add(scroll);

            var btnBack = new Button { Content = "В МЕНЮ", FontSize = 16, Width = 150, Height = 40, HorizontalAlignment = HorizontalAlignment.Center };
            btnBack.Click += (s, e) => vm.BackToMenuCommand.Execute(null);
            Grid.SetRow(btnBack, 2);
            grid.Children.Add(btnBack);

            MainGrid.Children.Clear();
            MainGrid.Children.Add(grid);
        }

        private TextBlock CreateHeaderText(string text, int width)
        {
            return new TextBlock { Text = text, Width = width, FontWeight = FontWeights.Bold, FontSize = 14 };
        }

        private TextBlock CreateRowText(string text, int width)
        {
            return new TextBlock { Text = text, Width = width, FontSize = 13 };
        }
    }

    public class BooleanToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return (value is bool b && b) ? Visibility.Visible : Visibility.Collapsed;
        }
        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return value is Visibility v && v == Visibility.Visible;
        }
    }

    public class InvertBoolToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return (value is bool b && b) ? Visibility.Collapsed : Visibility.Visible;
        }
        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}