/* **********************************************************************************
 * For use by students taking 60-422 (Fall, 2014) to work on assignments and project.
 * Permission required material. Contact: xyuan@uwindsor.ca 
 * **********************************************************************************/
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using BookStoreGUI.Views;
using BookStoreLIB;
using System.Data.SqlClient;

namespace BookStoreGUI
{
    /// Interaction logic for MainWindow.xaml
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        DataSet dsBookCat;
        UserData userData;
        BookOrder bookOrder;
        SqlConnection conn;

        private decimal totalAmount;
        public decimal TotalAmount
        {
            get { return totalAmount; }
            set
            {
                if (totalAmount != value)
                {
                    totalAmount = value;
                    OnPropertyChanged(nameof(TotalAmount));
                }
            }
        }

        // Properties for binding
        private DataTable _categories;
        public DataTable Categories
        {
            get { return _categories; }
            set
            {
                _categories = value;
                OnPropertyChanged(nameof(Categories));
            }
        }

        private DataView _books;
        public DataView Books
        {
            get { return _books; }
            set
            {
                _books = value;
                OnPropertyChanged(nameof(Books));
            }
        }

        private DataRowView _selectedCategory;
        public DataRowView SelectedCategory
        {
            get { return _selectedCategory; }
            set
            {
                _selectedCategory = value;
                OnPropertyChanged(nameof(SelectedCategory));
                FilterBooksByCategory(); // Filter when category changes
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void UpdateTotal()
        {
            TotalAmount = bookOrder.OrderItemList.Sum(item => (decimal)item.SubTotal);
        }

        private void loginButton_Click(object sender, RoutedEventArgs e)
        {
            LoginDialog dlg = new LoginDialog();
            dlg.Owner = this;
            dlg.ShowDialog();
            // Process data entered by user if dialog box is accepted
            if (dlg.DialogResult == true)
            {
                if (userData.LogIn(dlg.nameTextBox.Text, dlg.passwordTextBox.Password) == true)
                {
                    this.statusTextBlock.Text = "You are logged in as User #" +
                    userData.UserId;
                    RefreshBooks();

                    //Load shopping cart
                    DALShoppingCart cart = new DALShoppingCart();
                    List<OrderItem> cartItems = cart.GetCartItems(userData.UserId);

                    Console.WriteLine("Cart items count: " + cartItems.Count());
                    foreach (var item in cartItems)
                    {
                        bookOrder.AddItem(item);
                    }
                    UpdateTotal();
                }
                else
                    this.statusTextBlock.Text = "Your login failed. Please try again.";
            }
        }

        public void refreshShoppingCart(WishlistItem wishlistItem)
        {
            bookOrder.AddItem(new OrderItem(wishlistItem.Isbn, wishlistItem.BookName, wishlistItem.Price, 1));
            UpdateTotal();
        }

        private void exitButton_Click(object sender, RoutedEventArgs e) { this.Close(); }
        public MainWindow()
        {
            InitializeComponent();

            try
            {
                conn = new SqlConnection("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=BookStore;Integrated Security=True;Connect Timeout=30;Encrypt=False");
                conn.Open();
                Debug.WriteLine("Database connection opened successfully.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to connect to database: {ex.Message}", "Database Error", MessageBoxButton.OK, MessageBoxImage.Error);
                conn = null; // Set to null to handle gracefully
            }
            TestConnection();
        }

        // Example: Load books from database and bind to DataGrid
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            userData = new UserData();
            bookOrder = new BookOrder();
            RefreshBooks(); // Call RefreshBooks() right from the start
            this.orderListView.ItemsSource = bookOrder.OrderItemList;
            Debug.WriteLine($"User Manager Status: {userData.IsManager}");
        }

        private void addButton_Click(object sender, RoutedEventArgs e)
        {

            if (userData.UserId > 0)
            {
                if (ProductsDataGrid.SelectedItems.Count > 0)
                {
                    OrderItemDialog orderItemDialog = new OrderItemDialog();
                    DataRowView selectedRow;
                    selectedRow = (DataRowView)this.ProductsDataGrid.SelectedItems[0];
                    orderItemDialog.isbnTextBox.Text = selectedRow["ISBN"].ToString();
                    orderItemDialog.titleTextBox.Text = selectedRow["Title"].ToString();
                    orderItemDialog.priceTextBox.Text = selectedRow["Price"].ToString();
                    orderItemDialog.Owner = this;
                    orderItemDialog.ShowDialog();
                    if (orderItemDialog.DialogResult == true)
                    {
                        string isbn = orderItemDialog.isbnTextBox.Text;
                        string title = orderItemDialog.titleTextBox.Text;
                        double unitPrice = double.Parse(orderItemDialog.priceTextBox.Text);
                        int quantity = int.Parse(orderItemDialog.quantityTextBox.Text);
                        OrderItem orderItem = new OrderItem(isbn, title, unitPrice, quantity);
                        bookOrder.AddItem(orderItem);
                        DALShoppingCart cart = new DALShoppingCart();
                        cart.AddCartItem(userData.UserId, orderItem);

                    }
                    UpdateTotal();
                }
            }
            else
            {
                MessageBox.Show("You must be logged in");
            }
        }

        private void removeButton_Click(object sender, RoutedEventArgs e)
        {
            if (this.orderListView.SelectedItem != null)
            {
                var selectedOrderItem = this.orderListView.SelectedItem as OrderItem;
                bookOrder.RemoveItem(selectedOrderItem.BookID);
            }
            UpdateTotal();
        }

        private void chechoutButton_Click(object sender, RoutedEventArgs e)
        {
            if (userData.UserId > 0 && bookOrder.OrderItemList.Count() > 0)
            {
                PaymentWindow pw = new PaymentWindow() { Owner = this };
                pw.ShowDialog();
                if (pw.DialogResult == true)
                {
                    OrderConfirmation conf = new OrderConfirmation(bookOrder.OrderItemList) { Owner = this };
                    conf.ShowDialog();
                    if (conf.DialogResult == true)
                    {
                        var orderId = bookOrder.PlaceOrder(userData.UserId);
                        this.statusTextBlock.Text = $"Order placed successfully. ID: {orderId}";
                    }
                }
            }

            //int orderId;
            //orderId = bookOrder.PlaceOrder(userData.UserId);
            //MessageBox.Show("Your order has been placed. Your order id is " +
            //orderId.ToString());
        }

        private void AccountButton_Click(object sender, RoutedEventArgs e)
        {
            if (userData.UserId > 0)
            {
                AccountManagementWindow accountWindow = new AccountManagementWindow(userData);
                accountWindow.Owner = this;
                accountWindow.ShowDialog();
            }
            else
            {
                MessageBox.Show("You are not logged in. Please log in to access account management.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void EditMenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (orderListView.SelectedItem != null)
            {
                var selectedItem = orderListView.SelectedItem;
                //MessageBox.Show($"Editing item with ISBN: {(selectedItem as OrderItem)?.BookID}");
                EditOrderItemDialog editOrderdialog = new EditOrderItemDialog();

                editOrderdialog.isbnTextBox.Text = (selectedItem as OrderItem)?.BookID;
                editOrderdialog.titleTextBox.Text = (selectedItem as OrderItem)?.BookTitle;
                editOrderdialog.priceTextBox.Text = (selectedItem as OrderItem)?.UnitPrice.ToString();
                editOrderdialog.quantityTextBox.Text = (selectedItem as OrderItem)?.Quantity.ToString();
                editOrderdialog.Owner = this;
                editOrderdialog.ShowDialog();

                if (editOrderdialog.DialogResult == true)
                {
                    if (Int32.TryParse(editOrderdialog.quantityTextBox.Text, out int quantity))
                    {
                        DALShoppingCart cart = new DALShoppingCart();
                        if (quantity > 0)
                        {
                            bookOrder.SetQuantity((selectedItem as OrderItem), quantity);

                            cart.EditCartItem(userData.UserId, selectedItem as OrderItem);
                        }
                        else if (quantity == 0)
                        {
                            bookOrder.RemoveItem((selectedItem as OrderItem)?.BookID);
                            cart.RemoveCartItem(userData.UserId, selectedItem as OrderItem);
                        }
                        else
                        {
                            MessageBox.Show("Please enter a non-negative quantity");
                        }
                    }
                    else
                    {
                        //Remove item
                        MessageBox.Show("Please enter a valid quantity");
                    }
                }

            }
            UpdateTotal();
        }

        private void DeleteMenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (orderListView.SelectedItem != null)
            {
                var selectedItem = orderListView.SelectedItem;

                bookOrder.RemoveItem((selectedItem as OrderItem)?.BookID);
                //MessageBox.Show($"Deleting item with ISBN: {(selectedItem as OrderItem)?.BookID}");

                DALShoppingCart cart = new DALShoppingCart();
                cart.RemoveCartItem(userData.UserId, selectedItem as OrderItem);
            }
            UpdateTotal();

        }

        private void signUpButtonClick(object sender, RoutedEventArgs e)
        {
            SignUp signUp = new SignUp();
            signUp.Owner = this;
            signUp.ShowDialog();
            if (signUp.DialogResult == true)
            {
                if (userData.SignUp(signUp.usernameTextBox.Text, signUp.passwordTextBox.Password, signUp.confirmPasswordTextBox.Password, signUp.fullNameTextBox.Text) == true)
                {
                    this.statusTextBlock.Text = "You have successfully signed up";
                }
                else
                {
                    this.statusTextBlock.Text = "Sign Up failed. Please try again.";
                }
            }
        }

        private void searchButton_Click(object sender, RoutedEventArgs e)
        {
            Search searchWindow = new Search();
            searchWindow.Owner = this;
            searchWindow.ShowDialog();
        }

        private void wishlistButton_Click(Object sender, RoutedEventArgs e)
        {
            if (ProductsDataGrid.SelectedItems.Count > 0)
            {
                DALWishlist wishlist = new DALWishlist();
                wishlist.addItemToWishlist(userData.UserId, ProductsDataGrid.SelectedItem as DataRowView);
            }
        }

        private void reviewButton_Click(object sender, RoutedEventArgs e)
        {
            if (userData.UserId <= 0)
            {
                MessageBox.Show("You must be logged in to add reviews!");
            }
            else
            {
                BookReview reviewWindow = new BookReview(userData);
                reviewWindow.Owner = this;
                reviewWindow.ShowDialog();
            }
        }

        private void RefreshBooks()
        {
            BookCatalog bookCat = new BookCatalog();
            dsBookCat = bookCat.GetBooks(userData.IsManager);
            if (dsBookCat == null || dsBookCat.Tables.Count == 0)
            {
                MessageBox.Show("Không thể load dữ liệu sách. Kiểm tra kết nối database.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Giả sử dsBookCat có Tables: "Books", "Category", "Supplier"
            if (dsBookCat.Tables.Contains("Category"))
            {
                Categories = dsBookCat.Tables["Category"];
            }
            else
            {
                MessageBox.Show("Bảng Category không tồn tại trong dữ liệu.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (dsBookCat.Tables.Contains("Books"))  // Giả sử tên bảng Books
            {
                Books = new DataView(dsBookCat.Tables["Books"]);  // DataView để filter
            }
            else
            {
                // Nếu không có bảng Books riêng, tạo từ query join
                LoadBooksFromQuery();
            }

            // Đặt DataContext cho Window (cho binding properties)
            this.DataContext = this;  // Bind vào Window properties
            Debug.WriteLine($"Loaded {Categories?.Rows.Count} categories and {Books?.Count} books.");
        }

        private void LoadBooksFromQuery()  // Nếu GetBooks không trả bảng Books
        {
            // Giả sử bạn cần query join để lấy sách
            using (SqlConnection connLocal = new SqlConnection("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=BookStore;Integrated Security=True;Connect Timeout=30;Encrypt=False"))
            {
                connLocal.Open();
                string query = @"
                    SELECT b.ISBN, b.Title, b.Author, b.Price, b.Year, b.InStock, b.CategoryID, c.Name AS CategoryName
                    FROM dbo.BookData b
                    INNER JOIN dbo.Category c ON b.CategoryID = c.CategoryID
                    ORDER BY b.Title";
                SqlDataAdapter adapter = new SqlDataAdapter(query, connLocal);
                DataTable booksTable = new DataTable("Books");
                adapter.Fill(booksTable);
                Books = new DataView(booksTable);
            }
        }

        private void CategoriesComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            FilterBooksByCategory();
        }

        private void FilterBooksByCategory()
        {
            if (SelectedCategory != null && Books != null)
            {
                int categoryId = (int)SelectedCategory["CategoryID"];
                Books.RowFilter = $"CategoryID = {categoryId}";  // Filter DataView theo CategoryID
                Debug.WriteLine($"Filtered books for CategoryID: {categoryId}, Count: {Books.Count}");
            }
            else
            {
                Books.RowFilter = "";  // Hiển thị tất cả nếu không chọn
            }
        }

        private void EditBookMenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (!userData.IsManager)
            {
                MessageBox.Show("You do not have permission to edit books.");
                return;
            }

            if (ProductsDataGrid.SelectedItem != null)
            {
                DataRowView selectedRow = (DataRowView)ProductsDataGrid.SelectedItem;
                EditBookDialog editDialog = new EditBookDialog();

                // populate dialog with book details
                editDialog.ISBNTextBox.Text = selectedRow["ISBN"].ToString();
                editDialog.TitleTextBox.Text = selectedRow["Title"].ToString();
                editDialog.AuthorTextBox.Text = selectedRow["Author"].ToString();
                editDialog.PriceTextBox.Text = selectedRow["Price"].ToString();
                editDialog.PublisherTextBox.Text = selectedRow["Publisher"].ToString();
                editDialog.YearTextBox.Text = selectedRow["Year"].ToString();
                editDialog.EditionTextBox.Text = selectedRow["Edition"].ToString();
                editDialog.InStockTextBox.Text = selectedRow["InStock"].ToString();

                // load categories and suppliers
                BookCatalog bookCatalog = new BookCatalog();
                DataSet dsBookData = bookCatalog.GetBooks(userData.IsManager);
                editDialog.CategoryComboBox.ItemsSource = dsBookData.Tables["Category"].DefaultView;
                editDialog.CategoryComboBox.SelectedValue = selectedRow["CategoryID"];

                editDialog.SupplierComboBox.ItemsSource = dsBookData.Tables["Supplier"].DefaultView;
                editDialog.SupplierComboBox.SelectedValue = selectedRow["SupplierId"];

                editDialog.Owner = this;
                if (editDialog.ShowDialog() == true)
                {
                    string errorMessage = bookCatalog.UpdateBook(
                        editDialog.ISBNTextBox.Text,
                        editDialog.TitleTextBox.Text,
                        editDialog.AuthorTextBox.Text,
                        decimal.Parse(editDialog.PriceTextBox.Text),
                        editDialog.YearTextBox.Text,
                        editDialog.PublisherTextBox.Text,
                        int.Parse(editDialog.CategoryComboBox.SelectedValue.ToString()),
                        int.Parse(editDialog.SupplierComboBox.SelectedValue.ToString()),
                        int.Parse(editDialog.InStockTextBox.Text),
                        editDialog.EditionTextBox.Text
                    );

                    if (!string.IsNullOrEmpty(errorMessage))
                    {
                        MessageBox.Show(errorMessage, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                    else
                    {
                        MessageBox.Show("Book updated successfully.");
                        RefreshBooks();
                    }
                }
            }
        }

        private void DeleteBookMenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (!userData.IsManager)
            {
                MessageBox.Show("You do not have permission to delete books.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (ProductsDataGrid.SelectedItem != null)
            {
                DataRowView selectedRow = (DataRowView)ProductsDataGrid.SelectedItem;
                string isbn = selectedRow["ISBN"].ToString();

                BookCatalog bookCatalog = new BookCatalog();
                string errorMessage = bookCatalog.SetBookOutOfStock(isbn);

                if (string.IsNullOrEmpty(errorMessage))
                {
                    MessageBox.Show("Book marked as out of stock.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    RefreshBooks();
                }
                else
                {
                    MessageBox.Show(errorMessage, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void ViewWishlistButton_Click(object sender, RoutedEventArgs e)
        {
            if (userData.UserId > 0)
            {
                DALWishlist wishlistDAL = new DALWishlist();
                List<WishlistItem> items = wishlistDAL.GetWishlistItems(userData.UserId);
                Wishlist wishlistWindow = new Wishlist(items, userData, this);
                wishlistWindow.ShowDialog();
            }
            else
            {
                MessageBox.Show("You are not logged in. Please log in to access wishlist.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public bool IsManager
        {
            get { return userData.IsManager; }
        }
        private void DashboardButtonClick(object sender, RoutedEventArgs e)
        {
            if (userData.IsManager)
            {
                int userId = userData.UserId;
                ManagerDashboard managerDashboard = new ManagerDashboard(userId);
                managerDashboard.ShowDialog();
            }
            else
            {
                MessageBox.Show("You do not have permission to access the Manager Dashboard.", "Access Denied", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void TestConnection()
        {
            try
            {
                string connStr = Properties.Settings.Default.Connection;
                Debug.WriteLine($"Connection String: {connStr}"); // Log để kiểm tra

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    Debug.WriteLine("Connection successful!");
                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM dbo.UserData", conn))
                    {
                        int count = (int)cmd.ExecuteScalar();
                        Debug.WriteLine($"User count: {count}");
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Connection failed: {ex.Message}");
                MessageBox.Show($"Lỗi kết nối: {ex.Message}", "Database Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}

public class Book
{
    public string Title { get; set; }
    public string Author { get; set; }
    public decimal Price { get; set; }
    public string Year { get; set; }
}