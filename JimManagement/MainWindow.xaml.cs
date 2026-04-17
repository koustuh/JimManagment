using System.Windows;
using JimManagement.Data;
using JimManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace JimManagement;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        LoadJimData();
    }

    private void LoadJimData()
    {
        using var context = new AppDbContext();
        var jims = context.Jims.OrderByDescending(j => j.CreatedAt).ToList();
        JimDataGrid.ItemsSource = jims;
    }

    private void AddButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new JimEditDialog();
        dialog.Owner = this;
        if (dialog.ShowDialog() == true && dialog.Jim != null)
        {
            using var context = new AppDbContext();
            context.Jims.Add(dialog.Jim);
            context.SaveChanges();
            LoadJimData();
        }
    }

    private void EditButton_Click(object sender, RoutedEventArgs e)
    {
        if (JimDataGrid.SelectedItem is Jim selectedJim)
        {
            var dialog = new JimEditDialog(selectedJim);
            dialog.Owner = this;
            if (dialog.ShowDialog() == true && dialog.Jim != null)
            {
                using var context = new AppDbContext();
                var existingJim = context.Jims.Find(selectedJim.Id);
                if (existingJim != null)
                {
                    existingJim.Name = dialog.Jim.Name;
                    existingJim.Email = dialog.Jim.Email;
                    existingJim.Phone = dialog.Jim.Phone;
                    existingJim.Address = dialog.Jim.Address;
                    existingJim.Notes = dialog.Jim.Notes;
                    existingJim.UpdatedAt = DateTime.Now;
                    context.SaveChanges();
                    LoadJimData();
                }
            }
        }
        else
        {
            MessageBox.Show("Please select a Jim to edit.", "No Selection", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        if (JimDataGrid.SelectedItem is Jim selectedJim)
        {
            var result = MessageBox.Show($"Are you sure you want to delete '{selectedJim.Name}'?", 
                "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                using var context = new AppDbContext();
                var jimToDelete = context.Jims.Find(selectedJim.Id);
                if (jimToDelete != null)
                {
                    context.Jims.Remove(jimToDelete);
                    context.SaveChanges();
                    LoadJimData();
                }
            }
        }
        else
        {
            MessageBox.Show("Please select a Jim to delete.", "No Selection", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private void RefreshButton_Click(object sender, RoutedEventArgs e)
    {
        LoadJimData();
    }

    private void FeesButton_Click(object sender, RoutedEventArgs e)
    {
        var window = new FeesWindow();
        window.Show();
    }

    private void PlansButton_Click(object sender, RoutedEventArgs e)
    {
        var window = new PlansWindow();
        window.Show();
    }

    private void AttendanceButton_Click(object sender, RoutedEventArgs e)
    {
        var window = new AttendanceWindow();
        window.Show();
    }
}