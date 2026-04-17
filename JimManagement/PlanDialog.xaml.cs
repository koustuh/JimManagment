using System.Windows;
using JimManagement.Models;

namespace JimManagement;

public partial class PlanDialog : Window
{
    public Plan? Plan { get; private set; }

    public PlanDialog()
    {
        InitializeComponent();
        Plan = new Plan();
    }

    public PlanDialog(Plan existingPlan)
    {
        InitializeComponent();
        Plan = existingPlan;
        NameTextBox.Text = existingPlan.Name;
        DescriptionTextBox.Text = existingPlan.Description;
        PriceTextBox.Text = existingPlan.Price.ToString();
        DurationTextBox.Text = existingPlan.DurationDays.ToString();
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameTextBox.Text))
        {
            MessageBox.Show("Name is required.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (!decimal.TryParse(PriceTextBox.Text, out var price))
        {
            MessageBox.Show("Please enter a valid price.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (!int.TryParse(DurationTextBox.Text, out var duration) || duration <= 0)
        {
            MessageBox.Show("Please enter a valid duration in days.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        Plan!.Name = NameTextBox.Text.Trim();
        Plan.Description = string.IsNullOrWhiteSpace(DescriptionTextBox.Text) ? null : DescriptionTextBox.Text.Trim();
        Plan.Price = price;
        Plan.DurationDays = duration;

        DialogResult = true;
        Close();
    }
}