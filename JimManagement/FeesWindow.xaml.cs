using System.Windows;
using JimManagement.Data;
using JimManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace JimManagement;

public partial class FeesWindow : Window
{
    public FeesWindow()
    {
        InitializeComponent();
        LoadFeesData();
    }

    private void LoadFeesData()
    {
        using var context = new AppDbContext();
        var fees = context.Fees.Include(f => f.Jim).OrderByDescending(f => f.DueDate).ToList();
        FeesDataGrid.ItemsSource = fees;
    }

    private void AddButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new FeeDialog();
        dialog.Owner = this;
        if (dialog.ShowDialog() == true && dialog.Fee != null)
        {
            using var context = new AppDbContext();
            context.Fees.Add(dialog.Fee);
            context.SaveChanges();
            LoadFeesData();
        }
    }

    private void EditButton_Click(object sender, RoutedEventArgs e)
    {
        if (FeesDataGrid.SelectedItem is Fee selectedFee)
        {
            var dialog = new FeeDialog(selectedFee);
            dialog.Owner = this;
            if (dialog.ShowDialog() == true && dialog.Fee != null)
            {
                using var context = new AppDbContext();
                var existingFee = context.Fees.Find(selectedFee.Id);
                if (existingFee != null)
                {
                    existingFee.JimId = dialog.Fee.JimId;
                    existingFee.Amount = dialog.Fee.Amount;
                    existingFee.DueDate = dialog.Fee.DueDate;
                    existingFee.PaidDate = dialog.Fee.PaidDate;
                    existingFee.IsPaid = dialog.Fee.IsPaid;
                    existingFee.Notes = dialog.Fee.Notes;
                    context.SaveChanges();
                    LoadFeesData();
                }
            }
        }
        else
        {
            MessageBox.Show("Please select a fee to edit.", "No Selection", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        if (FeesDataGrid.SelectedItem is Fee selectedFee)
        {
            var result = MessageBox.Show($"Are you sure you want to delete this fee?", 
                "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                using var context = new AppDbContext();
                var feeToDelete = context.Fees.Find(selectedFee.Id);
                if (feeToDelete != null)
                {
                    context.Fees.Remove(feeToDelete);
                    context.SaveChanges();
                    LoadFeesData();
                }
            }
        }
        else
        {
            MessageBox.Show("Please select a fee to delete.", "No Selection", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private void RefreshButton_Click(object sender, RoutedEventArgs e)
    {
        LoadFeesData();
    }
}