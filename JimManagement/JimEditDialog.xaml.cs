using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using JimManagement.Models;

namespace JimManagement;

public partial class JimEditDialog : Window
{
    public Jim? Jim { get; private set; }

    public JimEditDialog()
    {
        InitializeComponent();
        Jim = new Jim();
    }

    public JimEditDialog(Jim existingJim)
    {
        InitializeComponent();
        Jim = existingJim;
        NameTextBox.Text = existingJim.Name;
        EmailTextBox.Text = existingJim.Email;
        PhoneTextBox.Text = existingJim.Phone;
        AddressTextBox.Text = existingJim.Address;
        ImagePathTextBox.Text = existingJim.ImagePath;
        NotesTextBox.Text = existingJim.Notes;
        UpdateImagePreview(existingJim.ImagePath);
    }

    private void BrowseImage_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Filter = "Image files (*.jpg;*.jpeg;*.png;*.bmp;*.gif)|*.jpg;*.jpeg;*.png;*.bmp;*.gif|All files (*.*)|*.*",
            Title = "Select Image"
        };

        if (dialog.ShowDialog() == true)
        {
            ImagePathTextBox.Text = dialog.FileName;
            UpdateImagePreview(dialog.FileName);
        }
    }

    private void ImagePathTextBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        UpdateImagePreview(ImagePathTextBox.Text);
    }

    private void UpdateImagePreview(string imagePath)
    {
        if (!string.IsNullOrWhiteSpace(imagePath) && System.IO.File.Exists(imagePath))
        {
            try
            {
                var bitmap = new System.Windows.Media.Imaging.BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(imagePath);
                bitmap.CacheOption = System.Windows.Media.Imaging.BitmapCacheOption.OnLoad;
                bitmap.EndInit();
                ImagePreview.Source = bitmap;
            }
            catch
            {
                ImagePreview.Source = null;
            }
        }
        else
        {
            ImagePreview.Source = null;
        }
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameTextBox.Text))
        {
            MessageBox.Show("Name is required.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        Jim!.Name = NameTextBox.Text.Trim();
        Jim.Email = string.IsNullOrWhiteSpace(EmailTextBox.Text) ? null : EmailTextBox.Text.Trim();
        Jim.Phone = string.IsNullOrWhiteSpace(PhoneTextBox.Text) ? null : PhoneTextBox.Text.Trim();
        Jim.Address = string.IsNullOrWhiteSpace(AddressTextBox.Text) ? null : AddressTextBox.Text.Trim();
        Jim.ImagePath = string.IsNullOrWhiteSpace(ImagePathTextBox.Text) ? null : ImagePathTextBox.Text.Trim();
        Jim.Notes = string.IsNullOrWhiteSpace(NotesTextBox.Text) ? null : NotesTextBox.Text.Trim();

        DialogResult = true;
        Close();
    }
}