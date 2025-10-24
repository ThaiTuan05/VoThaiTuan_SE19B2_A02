using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using VoThaiTuanBLL;
using VoThaiTuanModels;

namespace VoThaiTuanWPF
{
    public partial class BookingsView : UserControl
    {
        private readonly BookingService bookingService;
        private List<BookingReservation> bookings;

        public BookingsView()
        {
            InitializeComponent();
            bookingService = new BookingService();
            bookings = new List<BookingReservation>();
            LoadBookings();
        }

        private void LoadBookings()
        {
            try
            {
                bookings = bookingService.GetAll().OrderByDescending(b => b.BookingDate).ToList();
                BookingsDataGrid.ItemsSource = bookings;
                StatusText.Text = $"All Bookings";
                RecordCountText.Text = bookings.Count.ToString();
                FooterText.Text = $"Showing {bookings.Count} booking(s)";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading bookings: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var bookingEditWindow = new BookingEditWindow();
                if (bookingEditWindow.ShowDialog() == true)
                {
                    LoadBookings();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding booking: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ViewButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var button = sender as Button;
                var selectedBooking = button?.Tag as BookingReservation;
                if (selectedBooking == null)
                {
                    MessageBox.Show("Please select a booking to view details.", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                // Reload booking with related entities to ensure details are available
                var fullBooking = bookingService.GetByIdWithDetails(selectedBooking.BookingReservationID) ?? selectedBooking;
                var detailsWindow = new BookingDetailsWindow(fullBooking);
                detailsWindow.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error viewing booking details: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var button = sender as Button;
                var selectedBooking = button?.Tag as BookingReservation;
                if (selectedBooking == null)
                {
                    MessageBox.Show("Please select a booking to delete.", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                var result = MessageBox.Show($"Are you sure you want to delete booking #{selectedBooking.BookingReservationID}?\n\nThis action cannot be undone.", 
                                           "Confirm Delete", 
                                           MessageBoxButton.YesNo, 
                                           MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    bool success = await bookingService.DeleteAsync(selectedBooking.BookingReservationID);
                    if (success)
                    {
                        LoadBookings();
                        MessageBox.Show("Booking deleted successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete booking.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting booking: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadBookings();
            MessageBox.Show("Booking list refreshed successfully.", "Refreshed", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}

