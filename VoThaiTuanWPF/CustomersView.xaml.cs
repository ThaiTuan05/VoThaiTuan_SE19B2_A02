using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using VoThaiTuanBLL;
using VoThaiTuanModels;

namespace VoThaiTuanWPF
{
    public partial class CustomersView : UserControl
    {
        private readonly CustomerService customerService;
        private List<Customer> customers;

        public CustomersView()
        {
            InitializeComponent();
            customerService = new CustomerService();
            customers = new List<Customer>();
            LoadCustomers();
        }

        private void LoadCustomers()
        {
            try
            {
                customers = customerService.GetAll().ToList();
                CustomerDataGrid.ItemsSource = customers;
                StatusText.Text = $"Showing all active customers";
                RecordCountText.Text = customers.Count.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading customers: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                string searchTerm = SearchTextBox.Text.Trim();
                if (string.IsNullOrEmpty(searchTerm))
                {
                    CustomerDataGrid.ItemsSource = customers;
                    RecordCountText.Text = customers.Count.ToString();
                    StatusText.Text = $"Showing all active customers";
                }
                else
                {
                    var filteredCustomers = customers.Where(c => 
                        (c.CustomerFullName != null && c.CustomerFullName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)) ||
                        (c.EmailAddress != null && c.EmailAddress.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)) ||
                        (c.Telephone != null && c.Telephone.Contains(searchTerm))).ToList();
                    CustomerDataGrid.ItemsSource = filteredCustomers;
                    RecordCountText.Text = filteredCustomers.Count.ToString();
                    StatusText.Text = $"Search results for '{searchTerm}'";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error searching customers: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new CustomerEditWindow();
            if (addWindow.ShowDialog() == true)
            {
                LoadCustomers();
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            var customer = (Customer)((Button)sender).DataContext;
            var editWindow = new CustomerEditWindow(customer);
            if (editWindow.ShowDialog() == true)
            {
                LoadCustomers();
            }
        }

        private async void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var customer = (Customer)((Button)sender).DataContext;
            
            var result = MessageBox.Show($"Are you sure you want to delete customer '{customer.CustomerFullName}'?\n\nThis action cannot be undone.", 
                                       "Confirm Delete", 
                                       MessageBoxButton.YesNo, 
                                       MessageBoxImage.Warning);
            
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    bool success = await customerService.DeleteAsync(customer.CustomerID);
                    if (success)
                    {
                        LoadCustomers();
                        MessageBox.Show("Customer deleted successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete customer.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting customer: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            SearchTextBox.Clear();
            LoadCustomers();
            MessageBox.Show("Customer list refreshed successfully.", "Refreshed", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}

