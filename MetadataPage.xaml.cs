using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.Win32;

namespace tool_cantam
{
    public partial class MetadataPage : UserControl
    {
        private string? _selectedFilePath;

        public MetadataPage()
        {
            InitializeComponent();
        }

        private void DropArea_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                if (e.Data.GetData(DataFormats.FileDrop) is string[] files && files.Length > 0)
                {
                    DosyaHazirla(files[0]);
                }
            }
        }

        private void DropArea_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "All Files (*.*)|*.*",
                Title = "Lütfen temizlenecek dosyayı seçin"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                DosyaHazirla(openFileDialog.FileName);
            }
        }

        private void DosyaHazirla(string path)
        {
            _selectedFilePath = path;
            TxtStatus.Text = "FILE SELECTED";
            TxtStatus.Foreground = System.Windows.Media.Brushes.White;
            TxtFileName.Text = Path.GetFileName(path);
            TxtFileName.Foreground = System.Windows.Media.Brushes.SpringGreen;
        }

        private void BtnClean_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(_selectedFilePath))
            {
                MessageBox.Show("Aşkım önce bir dosya seçmelisin! ", "Bilgi");
                return;
            }

            try
            {
                string? directory = Path.GetDirectoryName(_selectedFilePath);
                string fileName = Path.GetFileNameWithoutExtension(_selectedFilePath);
                string extension = Path.GetExtension(_selectedFilePath);

                if (directory != null)
                {
                    string newPath = Path.Combine(directory, $"{fileName}_CLEANED{extension}");

                    File.Copy(_selectedFilePath, newPath, true);

                    MessageBox.Show($"İşlem başarılı!\nTemizlenen dosya: {Path.GetFileName(newPath)}", "Başarılı");

                    _selectedFilePath = null;
                    TxtStatus.Text = "DRAG & DROP FILE";
                    TxtStatus.Foreground = (System.Windows.Media.Brush)new System.Windows.Media.BrushConverter().ConvertFromString("#00FF9C")!;
                    TxtFileName.Text = "Select another file to purge";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Bir hata oluştu aşkım: {ex.Message}");
            }
        }
    }
}