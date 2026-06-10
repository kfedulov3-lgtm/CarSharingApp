using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace CarSharingApp
{
    public partial class MainWindow : Window
    {
        private ObservableCollection<Car> availableCars;
        private Car selectedCar;
        private Car bookedCar;
        private Car activeTripCar;

        private bool isVerified = false;
        private bool isCarOpened = false;
        private bool isBooked = false;
        private bool isTripActive = false;

        private Timer bookingTimer;
        private Timer tripTimer;

        private DateTime bookingStartTime;
        private DateTime tripStartTime;

        private int bookingSecondsLeft = 900;
        private int tripSecondsElapsed = 0;

        public MainWindow()
        {
            InitializeComponent();
            InitializeMockData();
            Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            AutoVerify();
        }

        private void InitializeMockData()
        {
            availableCars = new ObservableCollection<Car>
            {
                new Car
                {
                    Id = 1,
                    Name = "Hyundai Solaris",
                    Details = "Бензин, Автомат",
                    Location = "ул. Тверская, 10",
                    PricePerMinute = "7",
                    FuelLevel = 65,
                    LicensePlate = "A123BC",
                    Year = 2022
                },
                new Car
                {
                    Id = 2,
                    Name = "Kia Rio",
                    Details = "Бензин, Автомат",
                    Location = "пр-т Мира, 25",
                    PricePerMinute = "8",
                    FuelLevel = 82,
                    LicensePlate = "B456CD",
                    Year = 2023
                },
                new Car
                {
                    Id = 3,
                    Name = "Skoda Rapid",
                    Details = "Бензин, Механика",
                    Location = "Кутузовский пр-т, 15",
                    PricePerMinute = "9",
                    FuelLevel = 91,
                    LicensePlate = "C789EF",
                    Year = 2021
                },
                new Car
                {
                    Id = 4,
                    Name = "Toyota Camry",
                    Details = "Бензин, Автомат",
                    Location = "Ленинский пр-т, 50",
                    PricePerMinute = "12",
                    FuelLevel = 100,
                    LicensePlate = "D101GH",
                    Year = 2023
                },
                new Car
                {
                    Id = 5,
                    Name = "Volkswagen Polo",
                    Details = "Бензин, Автомат",
                    Location = "МКАД, 45 км",
                    PricePerMinute = "7",
                    FuelLevel = 73,
                    LicensePlate = "E202IJ",
                    Year = 2022
                },
                new Car
                {
                    Id = 6,
                    Name = "Renault Logan",
                    Details = "Бензин, Механика",
                    Location = "ул. Ленина, 100",
                    PricePerMinute = "6",
                    FuelLevel = 58,
                    LicensePlate = "F303KL",
                    Year = 2021
                }
            };

            CarsListView.ItemsSource = availableCars;
        }

        private async void AutoVerify()
        {
            await Task.Delay(500);
            isVerified = true;
            UserStatusText.Text = "Статус: Верифицирован (тестовый режим)";
            UserNameText.Text = "Тестовый Пользователь";
            VerifyButton.Visibility = Visibility.Collapsed;

            MessageBox.Show("Верификация пройдена успешно! Теперь вы можете арендовать автомобили.",
                          "Тестовый режим", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private async void VerifyButton_Click(object sender, RoutedEventArgs e)
        {
            isVerified = true;
            UserStatusText.Text = "Статус: Верифицирован (тестовый режим)";
            UserNameText.Text = "Тестовый Пользователь";
            VerifyButton.Visibility = Visibility.Collapsed;

            MessageBox.Show("Верификация пройдена успешно! Данные проверены в тестовом режиме.",
                          "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            await Task.CompletedTask;
        }

        private void CarsListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CarsListView.SelectedItem != null && !isBooked && !isTripActive)
            {
                selectedCar = CarsListView.SelectedItem as Car;
                SelectedCarText.Text = $"{selectedCar.Name} - {selectedCar.Details} ({selectedCar.Location})";
                BookButton.IsEnabled = true;
                OpenCarButton.IsEnabled = false;
            }
        }

        private async void BookButton_Click(object sender, RoutedEventArgs e)
        {
            if (!isVerified)
            {
                MessageBox.Show("Необходимо пройти верификацию", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (selectedCar == null) return;

            isBooked = true;
            bookedCar = selectedCar;
            bookingStartTime = DateTime.Now;
            bookingSecondsLeft = 900;

            SelectedCarText.Text = $"Забронирован: {bookedCar.Name}";
            BookButton.IsEnabled = false;
            OpenCarButton.IsEnabled = true;

            RentalPanel.Visibility = Visibility.Visible;
            RentalCarText.Text = $"{bookedCar.Name} - {bookedCar.Location}";
            RentalTimerText.Text = "Осталось: 15:00";

            bookingTimer = new Timer(UpdateBookingTimer, null, 0, 1000);

            MessageBox.Show($"Автомобиль {bookedCar.Name} забронирован на 15 минут!",
                          "Бронирование", MessageBoxButton.OK, MessageBoxImage.Information);
            await Task.CompletedTask;
        }

        private void UpdateBookingTimer(object state)
        {
            bookingSecondsLeft--;

            if (bookingSecondsLeft <= 0)
            {
                bookingTimer?.Dispose();
                bookingTimer = null;

                Dispatcher.Invoke(() =>
                {
                    CancelBooking();
                    MessageBox.Show("Время бронирования истекло", "Бронирование отменено",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                });
                return;
            }

            Dispatcher.Invoke(() =>
            {
                int minutes = bookingSecondsLeft / 60;
                int seconds = bookingSecondsLeft % 60;
                RentalTimerText.Text = $"Осталось: {minutes:00}:{seconds:00}";
            });
        }

        private async void OpenCarButton_Click(object sender, RoutedEventArgs e)
        {
            if (!isBooked || bookedCar == null)
            {
                MessageBox.Show("Сначала забронируйте автомобиль", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Симуляция открытия через Bluetooth/IoT
            await Task.Delay(1000);

            isCarOpened = true;
            OpenCarButton.IsEnabled = false;
            StartTripButton.IsEnabled = true;
            RentalStatusText.Text = "Автомобиль открыт, ключ в салоне";
            OpenCarButton.Content = "Автомобиль открыт";

            MessageBox.Show($"Автомобиль {bookedCar.Name} открыт! Ключ находится в бардачке.",
                          "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private async void StartTripButton_Click(object sender, RoutedEventArgs e)
        {
            if (!isCarOpened)
            {
                MessageBox.Show("Сначала откройте автомобиль", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            isTripActive = true;
            activeTripCar = bookedCar;
            tripStartTime = DateTime.Now;
            tripSecondsElapsed = 0;

            bookingTimer?.Dispose();
            bookingTimer = null;

            RentalPanel.Visibility = Visibility.Collapsed;
            ActiveTripPanel.Visibility = Visibility.Visible;
            ActiveCarText.Text = $"Марка: {activeTripCar.Name} | Номер: {activeTripCar.LicensePlate}";

            tripTimer = new Timer(UpdateTripTimer, null, 0, 1000);

            MessageBox.Show("Поездка начата! Приятного пути!", "Старт",
                          MessageBoxButton.OK, MessageBoxImage.Information);
            await Task.CompletedTask;
        }

        private void UpdateTripTimer(object state)
        {
            tripSecondsElapsed++;

            Dispatcher.Invoke(() =>
            {
                int hours = tripSecondsElapsed / 3600;
                int minutes = (tripSecondsElapsed % 3600) / 60;
                int seconds = tripSecondsElapsed % 60;

                TripTimeText.Text = $"Время в пути: {hours:00}:{minutes:00}:{seconds:00}";

                int pricePerMinute = int.Parse(activeTripCar.PricePerMinute);
                int totalMinutes = tripSecondsElapsed / 60;
                int totalCost = totalMinutes * pricePerMinute;

                TripCostText.Text = $"Стоимость: {totalCost} руб (тестовая)";
            });
        }

        private async void EndTripButton_Click(object sender, RoutedEventArgs e)
        {
            tripTimer?.Dispose();
            tripTimer = null;

            int totalMinutes = tripSecondsElapsed / 60;
            int totalCost = totalMinutes * int.Parse(activeTripCar.PricePerMinute);

            string summary = $"Поездка завершена!\n\n" +
                            $"Автомобиль: {activeTripCar.Name}\n" +
                            $"Номер: {activeTripCar.LicensePlate}\n" +
                            $"Время поездки: {totalMinutes} минут\n" +
                            $"Стоимость: {totalCost} руб (тестовый режим)\n\n" +
                            $"Списание средств: 0 руб (тестовый режим)\n" +
                            $"Чек отправлен на test@email.com";

            MessageBox.Show(summary, "Поездка завершена", MessageBoxButton.OK, MessageBoxImage.Information);

            ResetAllStates();
            await Task.CompletedTask;
        }

        private async void CancelRentalButton_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Отменить бронирование?", "Подтверждение",
                                       MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                CancelBooking();
            }
            await Task.CompletedTask;
        }

        private void CancelBooking()
        {
            bookingTimer?.Dispose();
            bookingTimer = null;
            ResetRentalState();
            MessageBox.Show("Бронирование отменено", "Информация",
                          MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ResetRentalState()
        {
            isBooked = false;
            isCarOpened = false;
            bookedCar = null;
            RentalPanel.Visibility = Visibility.Collapsed;
            BookButton.IsEnabled = true;
            OpenCarButton.IsEnabled = false;
            StartTripButton.IsEnabled = false;
            SelectedCarText.Text = "Не выбран";
            OpenCarButton.Content = "Открыть автомобиль";

            if (selectedCar != null)
            {
                SelectedCarText.Text = $"{selectedCar.Name} - {selectedCar.Details} ({selectedCar.Location})";
            }
        }

        private void ResetAllStates()
        {
            bookingTimer?.Dispose();
            tripTimer?.Dispose();
            bookingTimer = null;
            tripTimer = null;

            isBooked = false;
            isCarOpened = false;
            isTripActive = false;
            bookedCar = null;
            activeTripCar = null;
            selectedCar = null;
            bookingSecondsLeft = 900;
            tripSecondsElapsed = 0;

            RentalPanel.Visibility = Visibility.Collapsed;
            ActiveTripPanel.Visibility = Visibility.Collapsed;
            SelectedCarText.Text = "Не выбран";
            BookButton.IsEnabled = false;
            OpenCarButton.IsEnabled = false;
            StartTripButton.IsEnabled = false;
            OpenCarButton.Content = "Открыть автомобиль";
            CarsListView.SelectedItem = null;
        }

        private void SearchTab_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Поиск автомобилей\n\nВсе доступные автомобили отображены на карте",
                          "Навигация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void RentalTab_Click(object sender, RoutedEventArgs e)
        {
            if (isTripActive)
            {
                MessageBox.Show($"У вас активная поездка\nАвтомобиль: {activeTripCar.Name}",
                              "Аренда", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else if (isBooked)
            {
                MessageBox.Show($"Активное бронирование\nАвтомобиль: {bookedCar.Name}\nВремя: {bookingSecondsLeft / 60} мин {bookingSecondsLeft % 60} сек",
                              "Аренда", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Выберите автомобиль из списка для аренды",
                              "Аренда", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void ProfileTab_Click(object sender, RoutedEventArgs e)
        {
            string profileInfo = $"Профиль пользователя\n\n" +
                                $"Статус: {(isVerified ? "Верифицирован" : "Не верифицирован")}\n" +
                                $"Имя: {(isVerified ? "Тестовый Пользователь" : "Гость")}\n" +
                                $"Телефон: +7 (999) 123-45-67\n" +
                                $"Email: test@email.com\n" +
                                $"Бонусы: 500 баллов (тестовый режим)\n\n" +
                                $"Завершено поездок: 0\n" +
                                $"Всего км: 0";

            MessageBox.Show(profileInfo, "Профиль", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void HelpTab_Click(object sender, RoutedEventArgs e)
        {
            string help = "Как арендовать автомобиль (тестовый режим):\n\n" +
                         "1. Нажмите 'Пройти верификацию'\n" +
                         "2. Выберите автомобиль из списка\n" +
                         "3. Нажмите 'Забронировать (15 мин бесплатно)'\n" +
                         "4. Нажмите 'Открыть автомобиль'\n" +
                         "5. Нажмите 'Начать поездку'\n" +
                         "6. Нажмите 'Завершить поездку'\n\n" +
                         "Дополнительная информация:\n" +
                         "- Бронирование длится 15 минут\n" +
                         "- Можно парковаться в любой зоне (тестовый режим)\n" +
                         "- Оплата не требуется\n" +
                         "- Все данные симулируются";

            MessageBox.Show(help, "Помощь", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ProfileButton_Click(object sender, RoutedEventArgs e)
        {
            ProfileTab_Click(sender, e);
        }

        private void HistoryButton_Click(object sender, RoutedEventArgs e)
        {
            string history = "История поездок (тестовый режим):\n\n" +
                            "Пока нет завершенных поездок.\n" +
                            "Завершите тестовую поездку, чтобы увидеть историю.\n\n" +
                            "После завершения поездки здесь будет отображаться:\n" +
                            "- Дата и время\n" +
                            "- Автомобиль\n" +
                            "- Продолжительность\n" +
                            "- Стоимость";

            MessageBox.Show(history, "История", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    // Модель автомобиля
    public class Car : INotifyPropertyChanged
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Details { get; set; }
        public string Location { get; set; }
        public string PricePerMinute { get; set; }

        private int _fuelLevel;
        public int FuelLevel
        {
            get => _fuelLevel;
            set
            {
                _fuelLevel = value;
                OnPropertyChanged();
            }
        }

        public string LicensePlate { get; set; }
        public int Year { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
    public class StatusManager
    {
        public string GetCarStatus() => "Available";
        public string GetRentalStatus() => "Active";
    }
}