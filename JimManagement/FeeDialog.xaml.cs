using System.Windows;
using JimManagement.Data;
using JimManagement.Models;

namespace JimManagement;

public partial class FeeDialog : Window
{
    public Fee? Fee { get; private set; }

    public FeeDialog()
    {
        InitializeComponent();
        Fee = new Fee();
        LoadJims();
        DueDatePicker.SelectedDate = DateTime.Today;
    }

    public FeeDialog(Fee existingFee)
    {
        InitializeComponent();
        Fee = existingFee;
        LoadJims();
        JimComboBox.SelectedItem = ((List<Jim>)JimComboBox.ItemsSource).FirstOrDefault(j => j.Id == existingFee.JimId);
        AmountTextBox.Text = existingFee.Amount.ToString();
        DueDatePicker.SelectedDate = existingFee.DueDate;
        PaidDatePicker.SelectedDate = existingFee.PaidDate;
        IsPaidCheckBox.IsChecked = existingFee.IsPaid;
        NotesTextBox.Text = existingFee.Notes;
    }

    private void LoadJims()
    {
        using var context = new AppDbContext();
        JimComboBox.ItemsSource = context.Jims.OrderBy(j => j.Name).ToList();
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        if (JimComboBox.SelectedItem is not Jim selectedJim)
        {
            MessageBox.Show("Please select a Jim.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (!decimal.TryParse(AmountTextBox.Text, out var amount))
        {
            MessageBox.Show("Please enter a valid amount.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        Fee!.JimId = selectedJim.Id;
        Fee.Amount = amount;
        Fee.DueDate = DueDatePicker.SelectedDate ?? DateTime.Today;
        Fee.PaidDate = PaidDatePicker.SelectedDate;
        Fee.IsPaid = IsPaidCheckBox.IsChecked ?? false;
        Fee.Notes = string.IsNullOrWhiteSpace(NotesTextBox.Text) ? null : NotesTextBox.Text.Trim();

        DialogResult = true;
        Close();
    }
}