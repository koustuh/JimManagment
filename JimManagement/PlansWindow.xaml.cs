using System.Windows;
using JimManagement.Data;
using JimManagement.Models;

namespace JimManagement;

public partial class PlansWindow : Window
{
    public PlansWindow()
    {
        InitializeComponent();
        LoadPlansData();
    }

    private void LoadPlansData()
    {
        using var context = new AppDbContext();
        var plans = context.Plans.OrderBy(p => p.Name).ToList();
        PlansDataGrid.ItemsSource = plans;
    }

    private void AddButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new PlanDialog();
        dialog.Owner = this;
        if (dialog.ShowDialog() == true && dialog.Plan != null)
        {
            using var context = new AppDbContext();
            context.Plans.Add(dialog.Plan);
            context.SaveChanges();
            LoadPlansData();
        }
    }

    private void EditButton_Click(object sender, RoutedEventArgs e)
    {
        if (PlansDataGrid.SelectedItem is Plan selectedPlan)
        {
            var dialog = new PlanDialog(selectedPlan);
            dialog.Owner = this;
            if (dialog.ShowDialog() == true && dialog.Plan != null)
            {
                using var context = new AppDbContext();
                var existingPlan = context.Plans.Find(selectedPlan.Id);
                if (existingPlan != null)
                {
                    existingPlan.Name = dialog.Plan.Name;
                    existingPlan.Description = dialog.Plan.Description;
                    existingPlan.Price = dialog.Plan.Price;
                    existingPlan.DurationDays = dialog.Plan.DurationDays;
                    context.SaveChanges();
                    LoadPlansData();
                }
            }
        }
        else
        {
            MessageBox.Show("Please select a plan to edit.", "No Selection", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        if (PlansDataGrid.SelectedItem is Plan selectedPlan)
        {
            var result = MessageBox.Show($"Are you sure you want to delete '{selectedPlan.Name}'?", 
                "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                using var context = new AppDbContext();
                var planToDelete = context.Plans.Find(selectedPlan.Id);
                if (planToDelete != null)
                {
                    context.Plans.Remove(planToDelete);
                    context.SaveChanges();
                    LoadPlansData();
                }
            }
        }
        else
        {
            MessageBox.Show("Please select a plan to delete.", "No Selection", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private void RefreshButton_Click(object sender, RoutedEventArgs e)
    {
        LoadPlansData();
    }
}