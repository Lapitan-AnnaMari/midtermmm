using System;
using System.Collections.Generic;
using System.Windows;

namespace MidtermExam
{
    public partial class MainWindow : Window
    {
        public List<Shopping> shoppings { get; }
        public List<Cartzz> cartz { get; set; }

        public class Cartzz
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Description { get; set; }
            public decimal Price { get; set; }
        }

        public class Shopping
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Description { get; set; }
            public decimal Price { get; set; }
        }

        public MainWindow()
        {
            InitializeComponent();

            cartz = new List<Cartzz>();

            shoppings = new List<Shopping>
            {
                new Shopping { Id = 1, Name = "Diamond", Description = "Ultra-mega hard stone", Price = 750},
                new Shopping { Id = 2, Name = "Sword", Description = "Antigravity strong", Price = 1980}
            };
            this.DataContext = this;
        }

        private void AddClick(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(NameInput.Text) &&
                    !string.IsNullOrWhiteSpace(DescriptionInput.Text) &&
                    !string.IsNullOrWhiteSpace(PriceInput.Text))
                {
                    shoppings.Add(new Shopping
                    {
                        Id = int.Parse(IdInput.Text),
                        Name = NameInput.Text,
                        Description = DescriptionInput.Text,
                        Price = decimal.Parse(PriceInput.Text)
                    });
                    Itemz.Items.Refresh();

                    IdInput.Text = "";
                    NameInput.Text = "";
                    DescriptionInput.Text = "";
                    PriceInput.Text = "";
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Please fill in all fields correctly");
            }
        }

        private void RemoveClick(object sender, RoutedEventArgs e)
        {
            Shopping selectedMenu = Itemz.SelectedItem as Shopping;
            if (selectedMenu != null)
            {
                shoppings.Remove(selectedMenu);
                Itemz.Items.Refresh();
            }
            else
            {
                MessageBox.Show("Please select an item to remove");
            }
        }

        private void AddToCartClick(object sender, RoutedEventArgs e)
        {
            Shopping selectedItem = Itemz.SelectedItem as Shopping;

            if (selectedItem != null)
            {
                Cartzz newItemForCart = new Cartzz
                {
                    Id = selectedItem.Id,
                    Name = selectedItem.Name,
                    Description = selectedItem.Description,
                    Price = selectedItem.Price
                };

                cartz.Add(newItemForCart);

                Cart.Items.Refresh();
            }
            else
            {
                MessageBox.Show("Please select an item from the shop to add to your cart!");
            }
        }

        private void ClearClick(object sender, RoutedEventArgs e)
        {
            IdInput.Text = "";
            NameInput.Text = "";
            DescriptionInput.Text = "";
            PriceInput.Text = "";
        }
    }
}
