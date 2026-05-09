using System.Windows;
using System.Windows.Controls;
using SkladSpecodezhdy.Data;
using SkladSpecodezhdy.Models;

namespace SkladSpecodezhdy.Pages
{
    public partial class ClothingPage : Page
    {
        public ClothingPage()
        {
            InitializeComponent();
            dgClothing.ItemsSource = DataStore.ClothingItems;
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInputs()) return;

            var item = new ClothingItem
            {
                Name = txtName.Text,
                Size = txtSize.Text,
                Quantity = int.Parse(txtQuantity.Text),
                Norm = int.Parse(txtNorm.Text)
            };
            DataStore.AddClothing(item);
            ClearInputs();
        }

        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            var selected = dgClothing.SelectedItem as ClothingItem;
            if (selected == null)
            {
                MessageBox.Show("Выберите позицию для изменения");
                return;
            }
            if (!ValidateInputs()) return;

            selected.Name = txtName.Text;
            selected.Size = txtSize.Text;
            selected.Quantity = int.Parse(txtQuantity.Text);
            selected.Norm = int.Parse(txtNorm.Text);
            DataStore.UpdateClothing(selected);
            dgClothing.Items.Refresh(); // обновить отображение
            ClearInputs();
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            var selected = dgClothing.SelectedItem as ClothingItem;
            if (selected == null) return;
            if (MessageBox.Show("Удалить выбранную позицию?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                DataStore.DeleteClothing(selected.Id);
            }
        }

        private void dgClothing_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selected = dgClothing.SelectedItem as ClothingItem;
            if (selected != null)
            {
                txtName.Text = selected.Name;
                txtSize.Text = selected.Size;
                txtQuantity.Text = selected.Quantity.ToString();
                txtNorm.Text = selected.Norm.ToString();
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            ClearInputs();
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtSize.Text) ||
                !int.TryParse(txtQuantity.Text, out int qty) || qty < 0 ||
                !int.TryParse(txtNorm.Text, out int norm) || norm <= 0)
            {
                MessageBox.Show("Проверьте правильность заполнения полей.");
                return false;
            }
            return true;
        }

        private void ClearInputs()
        {
            txtName.Clear();
            txtSize.Clear();
            txtQuantity.Clear();
            txtNorm.Clear();
            dgClothing.SelectedItem = null;
        }
    }
}