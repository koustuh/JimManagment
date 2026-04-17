using System.Windows;
using JimManagement.Data;
using JimManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace JimManagement;

public partial class AttendanceWindow : Window
{
    public AttendanceWindow()
    {
        InitializeComponent();
        LoadAttendanceData();
    }

    private void LoadAttendanceData()
    {
        using var context = new AppDbContext();
        var attendances = context.Attendances.Include(a => a.Jim).OrderByDescending(a => a.CheckInTime).ToList();
        AttendanceDataGrid.ItemsSource = attendances;
    }

    private void CheckInButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new AttendanceDialog();
        dialog.Owner = this;
        if (dialog.ShowDialog() == true && dialog.Attendance != null)
        {
            using var context = new AppDbContext();
            context.Attendances.Add(dialog.Attendance);
            context.SaveChanges();
            LoadAttendanceData();
        }
    }

    private void CheckOutButton_Click(object sender, RoutedEventArgs e)
    {
        if (AttendanceDataGrid.SelectedItem is Attendance selectedAttendance)
        {
            if (selectedAttendance.CheckOutTime != null)
            {
                MessageBox.Show("This attendance already has a check-out time.", "Already Checked Out", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            using var context = new AppDbContext();
            var attendance = context.Attendances.Find(selectedAttendance.Id);
            if (attendance != null)
            {
                attendance.CheckOutTime = DateTime.Now;
                context.SaveChanges();
                LoadAttendanceData();
            }
        }
        else
        {
            MessageBox.Show("Please select an attendance record to check out.", "No Selection", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        if (AttendanceDataGrid.SelectedItem is Attendance selectedAttendance)
        {
            var result = MessageBox.Show("Are you sure you want to delete this attendance record?", 
                "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                using var context = new AppDbContext();
                var attendanceToDelete = context.Attendances.Find(selectedAttendance.Id);
                if (attendanceToDelete != null)
                {
                    context.Attendances.Remove(attendanceToDelete);
                    context.SaveChanges();
                    LoadAttendanceData();
                }
            }
        }
        else
        {
            MessageBox.Show("Please select an attendance record to delete.", "No Selection", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private void RefreshButton_Click(object sender, RoutedEventArgs e)
    {
        LoadAttendanceData();
    }
}