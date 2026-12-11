using System.Windows;
using System.Windows.Input;
using System;
using System.IO;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Collections.Generic;

namespace lostnfound
{
    public partial class MainWindow : Window
    {
        private GenericStack<Item> undoStack = new GenericStack<Item>();
        private GenericQueue<Item> reviewQueue = new GenericQueue<Item>();
        string currentFilter = "All";
        string searchText = "";
        private void txtSearch_TextChanged(object sender , TextChangedEventArgs e)
        {
            searchText = txtSearch.Text.Trim().ToLower();
            ShowCards();
        }
        




        public MainWindow()
        {
            InitializeComponent();
            txtSearch.TextChanged += txtSearch_TextChanged;
            // MessageBox.Show("search fired");
            App.Phones.AddLast(new Item(1, "Black iPhone", "iPhone 13", "Library", "Found", "Phones", "Black"));
            App.Bags.AddLast(new Item(2, "Blue backpack", "School Bag", "Campus Building", "Lost", "Bags", "Blue"));
            App.Keys.AddLast(new Item(3, "Keys with tag", "Room Keys", "Main Gate", "Found", "Keys", "Silver"));
            ShowCards();
        }

        void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            AddItemWindow w = new AddItemWindow();
            w.Owner = this;
            w.ShowDialog();
            ShowCards();
        }
        void btnEnqueue_Click(object sender, RoutedEventArgs e)
        {
            Item newItem = new Item(
                1,
                "Lost item description",
                "Sample Item",
                "Campus Building",
                "Lost",
                "General",
                "Black"
            );

            reviewQueue.Enqueue(newItem);
            MessageBox.Show("Added to queue. Current count: " + reviewQueue.Count);
        }
        void btnDequeue_Click(object sender, RoutedEventArgs e)
        {
            if (reviewQueue.IsEmpty())
            {
                MessageBox.Show("The queue is empty.");
                return;
            }

            Item nextItem = reviewQueue.Dequeue()!;
            undoStack.Push(nextItem);
            MessageBox.Show("Removed from queue. Remaining count: " + reviewQueue.Count);
        }

        void btnUndo_Click(object sender, RoutedEventArgs e)
        {
            if (undoStack.IsEmpty())
            {
                MessageBox.Show("Nothing to undo.");
                return;
            }

            Item lastItem = undoStack.Pop()!;
            reviewQueue.Enqueue(lastItem);
            MessageBox.Show("Undone. Current queue count: " + reviewQueue.Count);
        }




        // بتجمع الأغراض من القوايم الخمسة وتعرضهم كروت
        void ShowCards()
        {
            List<Item> all = new List<Item>();

            if (currentFilter.ToLower() == "all" || currentFilter == "Phones")
                all.AddRange(App.Phones.GetAllItems());
            if (currentFilter.ToLower() == "all" || currentFilter == "Bags")
                all.AddRange(App.Bags.GetAllItems());
            if (currentFilter.ToLower() == "all" || currentFilter == "Wallets")
                all.AddRange(App.Wallets.GetAllItems());
            if (currentFilter.ToLower() == "all" || currentFilter == "Keys")
                all.AddRange(App.Keys.GetAllItems());
            if (currentFilter.ToLower() == "all" || currentFilter == "Other")
                all.AddRange(App.Other.GetAllItems());
            if (searchText != "")
            {
                List<Item> failter = new List<Item>();
                foreach (Item item in all)
                {
                    if (item.ItemName != null && item.ItemName.ToLower().Contains(searchText)) failter.Add(item);
                    {
                        failter.Add(item);
                    }
                }
                all = failter;
            }
            cardsList.ItemsSource = null;
            cardsList.ItemsSource = all;
        }

        void btnFilter_Click(object sender, RoutedEventArgs e)
        {
            Button clicked = (Button)sender;
            string filterText = clicked.Content?.ToString()?.Trim().ToLower()  ?? "all";

            if (filterText == "others")
                filterText = "other";

            currentFilter = clicked.Content.ToString()!;
            ShowCards();
        }







        // لما تدوسي Move to update page في أي كارت
        void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            Button b = (Button)sender;
            Item item = (Item)b.DataContext;     // الغرض بتاع الكارت اللي دوستي عليه

            ItemDetailsWindow w = new ItemDetailsWindow(item);
            w.Owner = this;
            w.ShowDialog();

            ShowCards();                          // نحدّث الكروت بعد ما الصفحة تتقفل
        }
    }


}