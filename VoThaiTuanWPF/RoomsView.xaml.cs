using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using VoThaiTuanBLL;
using VoThaiTuanModels;

namespace VoThaiTuanWPF
{
    public partial class RoomsView : UserControl
    {
        private readonly RoomService roomService;
        private List<RoomInformation> rooms;

        public RoomsView()
        {
            InitializeComponent();
            roomService = new RoomService();
            rooms = new List<RoomInformation>();
            LoadRooms();
        }

        private void LoadRooms()
        {
            try
            {
                rooms = roomService.GetAll().OrderBy(r => r.RoomNumber).ToList();
                RoomsDataGrid.ItemsSource = rooms;
                StatusText.Text = $"Showing all available rooms";
                RecordCountText.Text = rooms.Count.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading rooms: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                string searchTerm = SearchTextBox.Text.Trim();
                if (string.IsNullOrEmpty(searchTerm))
                {
                    RoomsDataGrid.ItemsSource = rooms;
                    RecordCountText.Text = rooms.Count.ToString();
                    StatusText.Text = $"Showing all available rooms";
                }
                else
                {
                    var filteredRooms = rooms.Where(r => 
                        (r.RoomNumber != null && r.RoomNumber.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)) ||
                        (r.RoomType?.RoomTypeName != null && r.RoomType.RoomTypeName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)) ||
                        (r.RoomDetailDescription != null && r.RoomDetailDescription.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))).ToList();
                    RoomsDataGrid.ItemsSource = filteredRooms;
                    RecordCountText.Text = filteredRooms.Count.ToString();
                    StatusText.Text = $"Search results for '{searchTerm}'";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error searching rooms: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var roomEditWindow = new RoomEditWindow();
                if (roomEditWindow.ShowDialog() == true)
                {
                    LoadRooms();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding room: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var button = sender as Button;
                var selectedRoom = button?.Tag as RoomInformation;
                if (selectedRoom == null)
                {
                    MessageBox.Show("Please select a room to edit.", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                var roomEditWindow = new RoomEditWindow(selectedRoom);
                if (roomEditWindow.ShowDialog() == true)
                {
                    LoadRooms();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error editing room: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var button = sender as Button;
                var selectedRoom = button?.Tag as RoomInformation;
                if (selectedRoom == null)
                {
                    MessageBox.Show("Please select a room to delete.", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                var result = MessageBox.Show($"Are you sure you want to delete room '{selectedRoom.RoomNumber}'?\n\nThis action cannot be undone.", 
                                           "Confirm Delete", 
                                           MessageBoxButton.YesNo, 
                                           MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    bool success = await roomService.DeleteAsync(selectedRoom.RoomID);
                    if (success)
                    {
                        LoadRooms();
                        MessageBox.Show("Room deleted successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete room.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting room: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            SearchTextBox.Clear();
            LoadRooms();
            MessageBox.Show("Room list refreshed successfully.", "Refreshed", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}

