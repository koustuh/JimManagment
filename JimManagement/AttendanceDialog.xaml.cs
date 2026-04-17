using System.Windows;
using JimManagement.Data;
using JimManagement.Models;

namespace JimManagement;

public partial class AttendanceDialog : Window
{
    public Attendance? Attendance { get; private set; }

    public AttendanceDialog()
    {
        InitializeComponent();
        Attendance = new Attendance();
        LoadJims();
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

        Attendance!.JimId = selectedJim.Id;
        Attendance.CheckInTime = DateTime.Now;
        Attendance.Notes = string.IsNullOrWhiteSpace(NotesTextBox.Text) ? null : NotesTextBox.Text.Trim();

        DialogResult = true;
        Close();
    }
}