using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using VoThaiTuanDAL;

namespace VoThaiTuanWPF
{
    public partial class ReportsView : UserControl
    {
        private readonly DatabaseService _db;

        public ReportsView()
        {
            InitializeComponent();
            _db = DatabaseService.Instance;
            LoadReports();
        }

        private void LoadReports()
        {
            try
            {
                LoadRevenueStats();
                LoadRecentBookings();
                LoadRoomStats();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading reports: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadRevenueStats()
        {
            try
            {
                // Total Revenue
                var totalRevenue = _db.BookingReservations.Sum(b => b.TotalPrice ?? 0);
                TotalRevenueText.Text = totalRevenue.ToString("C0");

                // Monthly Revenue (current month)
                var currentMonth = DateTime.Now.Month;
                var currentYear = DateTime.Now.Year;
                var monthlyRevenue = _db.BookingReservations
                    .Where(b => b.BookingDate.HasValue && 
                               b.BookingDate.Value.Month == currentMonth && 
                               b.BookingDate.Value.Year == currentYear)
                    .Sum(b => b.TotalPrice ?? 0);
                MonthlyRevenueText.Text = monthlyRevenue.ToString("C0");

                // Calculate growth (mock calculation)
                var lastMonthRevenue = _db.BookingReservations
                    .Where(b => b.BookingDate.HasValue && 
                               b.BookingDate.Value.Month == (currentMonth - 1 == 0 ? 12 : currentMonth - 1) && 
                               b.BookingDate.Value.Year == (currentMonth - 1 == 0 ? currentYear - 1 : currentYear))
                    .Sum(b => b.TotalPrice ?? 0);

                if (lastMonthRevenue > 0)
                {
                    var growth = ((monthlyRevenue - lastMonthRevenue) / lastMonthRevenue) * 100;
                    MonthlyGrowthText.Text = $"{(growth >= 0 ? "+" : "")}{growth:F1}%";
                }
                else
                {
                    MonthlyGrowthText.Text = "+0%";
                }

                // Average Booking Value
                var totalBookings = _db.BookingReservations.Count();
                var averageBooking = totalBookings > 0 ? totalRevenue / totalBookings : 0;
                AverageBookingText.Text = averageBooking.ToString("C0");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading revenue stats: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadRecentBookings()
        {
            try
            {
                var recentBookings = _db.BookingReservations
                    .OrderByDescending(b => b.BookingDate)
                    .Take(10)
                    .ToList();

                RecentBookingsDataGrid.ItemsSource = recentBookings;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading recent bookings: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadRoomStats()
        {
            try
            {
                RoomStatsPanel.Children.Clear();

                var roomTypes = _db.RoomTypes.ToList();
                var totalRooms = _db.RoomInformations.Count(r => r.RoomStatus == 1);
                TotalRoomsStatText.Text = totalRooms.ToString();

                foreach (var roomType in roomTypes)
                {
                    var roomCount = _db.RoomInformations.Count(r => r.RoomTypeID == roomType.RoomTypeID && r.RoomStatus == 1);
                    
                    var statBorder = new Border
                    {
                        Background = System.Windows.Media.Brushes.Transparent,
                        Padding = new Thickness(0, 0, 0, 12)
                    };

                    var grid = new Grid();
                    grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                    grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                    var nameText = new TextBlock
                    {
                        Text = roomType.RoomTypeName,
                        FontSize = 14,
                        Foreground = (System.Windows.Media.Brush)FindResource(System.Windows.SystemColors.ControlTextBrushKey),
                        VerticalAlignment = VerticalAlignment.Center
                    };
                    nameText.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(100, 116, 139)); // #64748B

                    var countBorder = new Border
                    {
                        Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(239, 246, 255)), // #EFF6FF
                        CornerRadius = new CornerRadius(6),
                        Padding = new Thickness(10, 4, 10, 4),
                        MinWidth = 40
                    };

                    var countText = new TextBlock
                    {
                        Text = roomCount.ToString(),
                        FontSize = 13,
                        FontWeight = FontWeights.Bold,
                        Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(99, 102, 241)), // #6366F1
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Center
                    };

                    countBorder.Child = countText;

                    Grid.SetColumn(nameText, 0);
                    Grid.SetColumn(countBorder, 1);

                    grid.Children.Add(nameText);
                    grid.Children.Add(countBorder);

                    statBorder.Child = grid;
                    RoomStatsPanel.Children.Add(statBorder);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading room statistics: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}

