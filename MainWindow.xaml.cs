using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using MahApps.Metro.Controls;
using MahApps.Metro.Controls.Dialogs;
using ControlzEx.Theming;

namespace WpfApp4
{
    public class DownloadItem
    {
        public string FileName { get; set; } = string.Empty;
        public string SizeInfo { get; set; } = string.Empty;
        public string Speed { get; set; } = string.Empty;
        public double Progress { get; set; }
        public string Status { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public string SavePath { get; set; } = string.Empty;
        public string DateAdded { get; set; } = string.Empty;
    }

    public partial class MainWindow : MetroWindow
    {
        public ObservableCollection<DownloadItem> Downloads { get; set; }

        public MainWindow()
        {
            InitializeComponent();

            // Устанавливаем фиолетовую тему (Dark.Purple)
            ThemeManager.Current.ChangeTheme(this, "Dark.Purple");

            // Заполняем список фиктивных загрузок
            Downloads = new ObservableCollection<DownloadItem>
            {
                new DownloadItem
                {
                    FileName = "Ubuntu-24.04.iso",
                    SizeInfo = "4.2 GB / 10 GB",
                    Speed = "1.2 MB/s",
                    Progress = 42,
                    Status = "Загружается",
                    Url = "https://example.com/ubuntu.iso",
                    SavePath = @"C:\Downloads",
                    DateAdded = "03.12.2026 12:00"
                },
                new DownloadItem
                {
                    FileName = "VisualStudio.exe",
                    SizeInfo = "1.8 GB / 2.5 GB",
                    Speed = "1.2 MB/s",
                    Progress = 72,
                    Status = "Загружается",
                    Url = "https://example.com/vs.exe",
                    SavePath = @"C:\Downloads",
                    DateAdded = "02.12.2026 15:30"
                },
                new DownloadItem
                {
                    FileName = "Archive.zip",
                    SizeInfo = "3.1 GB / 3.1 GB",
                    Speed = "0 KB/s",
                    Progress = 100,
                    Status = "На паузе",
                    Url = "https://example.com/archive.zip",
                    SavePath = @"C:\Downloads",
                    DateAdded = "01.12.2026 10:15"
                }
            };

            DownloadsListBox.ItemsSource = Downloads;

            // Открываем первую вкладку при запуске
            if (HamburgerMenuControl.ItemsSource is HamburgerMenuItemCollection items && items.Count > 0)
            {
                HamburgerMenuControl.Content = items[0].Tag;
            }
        }

        // Переключение темы Dark <-> Light
        private void ThemeToggleButton_Click(object sender, RoutedEventArgs e)
        {
            var currentTheme = ThemeManager.Current.DetectTheme(this);
            string newBase = currentTheme?.BaseColorScheme == "Dark" ? "Light" : "Dark";
            ThemeManager.Current.ChangeTheme(this, $"{newBase}.Purple");
        }

        // Кнопка уведомлений
        private async void NotificationsButton_Click(object sender, RoutedEventArgs e)
        {
            await this.ShowMessageAsync("Уведомления", "У вас 3 активные/ожидающие загрузки.");
        }

        // Кнопка добавления загрузки
        private async void AddDownloadButton_Click(object sender, RoutedEventArgs e)
        {
            var url = await this.ShowInputAsync("Добавить загрузку", "Введите URL файла для скачивания:");
            if (!string.IsNullOrWhiteSpace(url))
            {
                Downloads.Add(new DownloadItem
                {
                    FileName = System.IO.Path.GetFileName(url) is string name && !string.IsNullOrEmpty(name) ? name : "New_Download.bin",
                    SizeInfo = "0 MB / 500 MB",
                    Speed = "3.1 MB/s",
                    Progress = 0,
                    Status = "Загружается",
                    Url = url,
                    SavePath = @"C:\Downloads",
                    DateAdded = DateTime.Now.ToString("dd.MM.yyyy HH:mm")
                });
            }
        }

        // Переключение страниц в HamburgerMenu
        private void HamburgerMenuControl_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (e.ClickedItem is HamburgerMenuItem menuItem && menuItem.Tag != null)
            {
                HamburgerMenuControl.Content = menuItem.Tag;
            }
        }

        // Действие "Пауза"
        private void Pause_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as FrameworkElement)?.Tag is DownloadItem item)
            {
                item.Status = "На паузе";
                item.Speed = "0 KB/s";
                RefreshList();
            }
        }

        // Действие "Возобновить"
        private void Resume_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as FrameworkElement)?.Tag is DownloadItem item)
            {
                item.Status = "Загружается";
                item.Speed = "1.2 MB/s";
                RefreshList();
            }
        }

        // Действие "Удалить" с асинхронным диалогом подтверждения MahApps
        private async void Delete_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as FrameworkElement)?.Tag is DownloadItem item)
            {
                var result = await this.ShowMessageAsync(
                    "Удаление загрузки",
                    $"Вы действительно хотите удалить '{item.FileName}'?",
                    MessageDialogStyle.AffirmativeAndNegative,
                    new MetroDialogSettings { AffirmativeButtonText = "Удалить", NegativeButtonText = "Отмена" });

                if (result == MessageDialogResult.Affirmative)
                {
                    Downloads.Remove(item);
                }
            }
        }

        // Двойной клик по загрузке — открытие Flyout с деталями
        private void DownloadsListBox_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (DownloadsListBox.SelectedItem is DownloadItem item)
            {
                TxtUrl.Text = item.Url;
                TxtPath.Text = item.SavePath;
                TxtDate.Text = item.DateAdded;
                DetailsFlyout.IsOpen = true;
            }
        }

        // Кнопки внутри Flyout
        private async void OpenFolder_Click(object sender, RoutedEventArgs e)
        {
            await this.ShowMessageAsync("Папка", $"Открытие папки: {TxtPath.Text}");
        }

        private async void CopyLink_Click(object sender, RoutedEventArgs e)
        {
            Clipboard.SetText(TxtUrl.Text);
            await this.ShowMessageAsync("Буфер обмена", "Ссылка успешно скопирована!");
        }

        // Отслеживание изменений настроек и сохранение
        private void SettingChanged(object sender, RoutedEventArgs e)
        {
            if (SaveSettingsBadge != null)
                SaveSettingsBadge.Badge = "Есть изменения";
        }

        private void SettingNumericChanged(object sender, RoutedPropertyChangedEventArgs<double?> e)
        {
            if (SaveSettingsBadge != null)
                SaveSettingsBadge.Badge = "Есть изменения";
        }

        private async void SaveSettings_Click(object sender, RoutedEventArgs e)
        {
            SaveSettingsBadge.Badge = null;
            await this.ShowMessageAsync("Настройки", "Настройки успешно сохранены!");
        }

        // Проверка обновлений с ProgressRing на 2 секунды
        private async void CheckUpdates_Click(object sender, RoutedEventArgs e)
        {
            CheckUpdatesButton.IsEnabled = false;
            UpdateProgressRing.Visibility = Visibility.Visible;
            UpdateProgressRing.IsActive = true;

            await Task.Delay(2000);

            UpdateProgressRing.IsActive = false;
            UpdateProgressRing.Visibility = Visibility.Collapsed;
            CheckUpdatesButton.IsEnabled = true;

            await this.ShowMessageAsync("Обновления", "У вас последняя версия");
        }

        private void RefreshList()
        {
            var temp = DownloadsListBox.ItemsSource;
            DownloadsListBox.ItemsSource = null;
            DownloadsListBox.ItemsSource = temp;
        }
    }
}
