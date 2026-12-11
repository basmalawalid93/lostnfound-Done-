using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace lostnfound
{
    public partial class ItemDetailsWindow : Window
    {
        Item item;

        public ItemDetailsWindow(Item i)
        {
            InitializeComponent();
            item = i;
            LoadData();
        }

        // بتعرض بيانات الغرض في الصفحة
        void LoadData()
        {
            txtTitle.Text = item.ItemName;
            txtCategory.Text = item.Category;
            txtColor.Text = item.Colour;
            txtLocation.Text = item.Location;
            txtId.Text = item.Id.ToString();

            rbLost.IsChecked = item.Type == "Lost";
            rbFound.IsChecked = item.Type != "Lost";

            BrushConverter bc = new BrushConverter();
            bool isLost = item.Type == "Lost";
            txtType.Text = item.Type;
            txtType.Foreground = (Brush)bc.ConvertFromString(isLost ? "#A32D2D" : "#1B6B34")!;
            badge.Background = (Brush)bc.ConvertFromString(isLost ? "#FDE2E2" : "#DCF5E2")!;

            if (!string.IsNullOrEmpty(item.PhotoPath) && File.Exists(item.PhotoPath))
            {
                imgPhoto.Source = new BitmapImage(new Uri(item.PhotoPath));
                txtNoPhoto.Visibility = Visibility.Collapsed;
            }
        }

        // زرار Update 
        void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            string type;

            if (rbLost.IsChecked == true)
            {
                type = "Lost";
            }
            else
            {
                type = "Found";
            }

            item.ChangeType(type);
            MessageBox.Show("Updated successfully");
            Close();
        }

        // زرار Remove 
        void btnRemove_Click(object sender, RoutedEventArgs e)
        {
            int id = int.Parse(txtId.Text);

            if (txtCategory.Text == "Phones")
            {
                App.Phones.Remove(id);
            }
            else if (txtCategory.Text == "Bags")
            {
                App.Bags.Remove(id);
            }
            else if (txtCategory.Text == "Wallets")
            {
                App.Wallets.Remove(id);
            }
            else if (txtCategory.Text == "Keys")
            {
                App.Keys.Remove(id);
            }
            else if (txtCategory.Text == "Others")
            {
                App.Other.Remove(id);
            }

            MessageBox.Show("Removed successfully");
            Close();
        }

        void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}