using System;
using System.Linq;
using System.Windows.Controls;
using VoThaiTuanDAL;

namespace VoThaiTuanWPF
{
    public partial class DashboardView : UserControl
    {
        private readonly DatabaseService _db;

        public DashboardView()
        {
            InitializeComponent();
            _db = DatabaseService.Instance;
            LoadDashboardData();
        }

        private void LoadDashboardData()
        {
            try
            {
                // Set current date
                CurrentDateText.Text = DateTime.Now.ToString("dddd, MMMM dd, yyyy");

                // Load statistics
                var totalCustomers = _db.Customers.Count(c => c.CustomerStatus == 1);
                TotalCustomersText.Text = totalCustomers.ToString();

                var totalRooms = _db.RoomInformations.Count(r => r.RoomStatus == 1);
                TotalRoomsText.Text = totalRooms.ToString();
                
                var availableRooms = _db.RoomInformations.Count(r => r.RoomStatus == 1);
                AvailableRoomsText.Text = $"{availableRooms} Available";

                var totalBookings = _db.BookingReservations.Count();
                TotalBookingsText.Text = totalBookings.ToString();

                var totalRevenue = _db.BookingReservations.Sum(b => b.TotalPrice ?? 0);
                TotalRevenueText.Text = totalRevenue.ToString("C0");
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error loading dashboard data: {ex.Message}", 
                    "Error", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }
    }
}

