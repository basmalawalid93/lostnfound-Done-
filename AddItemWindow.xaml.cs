using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

namespace lostnfound
{
    public partial class AddItemWindow : Window
    {
        string photoPath = "";

        public AddItemWindow()
        {
            InitializeComponent();
        }

        void btnChoose_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Images|*.jpg;*.jpeg;*.png";

            if (dlg.ShowDialog() == true)
            {
                photoPath = dlg.FileName;
                imgPhoto.Source = new BitmapImage(new Uri(photoPath));
                txtNoPhoto.Visibility = Visibility.Collapsed;
            }
        }

        void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
        void btnSave_Click(object sender, RoutedEventArgs e)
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


            if (txtName.Text == "" || cmbCategory.SelectedIndex == -1 || txtColor.Text == "" ||
                txtLocation.Text == "" || txtDescription.Text == "" || txtId.Text == "" || !int.TryParse(txtId.Text.Trim(), out int id))
            {
                MessageBox.Show("please enter the info.");
                MessageBox.Show("incorrect id");
                return;

            }


            Item newItem = new Item(
                int.Parse(txtId.Text),
                txtDescription.Text,
                txtName.Text,
                txtLocation.Text,
                type,
                cmbCategory.Text,
                txtColor.Text
            );
            newItem.PhotoPath = photoPath;

            switch (cmbCategory.Text)
            {
                case "Phones": App.Phones.AddLast(newItem); break;
                case "Bags": App.Bags.AddLast(newItem); break;
                case "Wallets": App.Wallets.AddLast(newItem); break;
                case "Keys": App.Keys.AddLast(newItem); break;
                case "Others": App.Other.AddLast(newItem); break;
            }

            MessageBox.Show("insert successfully");
        }



    }
}