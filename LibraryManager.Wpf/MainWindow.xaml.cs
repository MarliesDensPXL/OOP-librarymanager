using LibraryManager.Domain.Common;
using LibraryManager.Domain.Common;
using LibraryManager.Domain.Entities;
using LibraryManager.Infrastructure.Clients;
using LibraryManager.Infrastructure.Repositories;
using System.Net.Http;
using System.Net.NetworkInformation;
using System.Security.Policy;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using LibraryManager.Application.Services;
using LibraryManager.Application.Abstractions;
using System.Diagnostics.Eventing.Reader;
using System.Linq.Expressions;


namespace LibraryManager.Wpf
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly LibraryService _libraryService;
        private readonly MemberService _memberService;

        public MainWindow()
        {
            InitializeComponent();

            //Initialize services with their dependencies
            ILibraryItemRepository libraryItemRepository = new ItemRepository();
            IBookApiClient bookApiClient = new BookApiClient();
            _libraryService = new LibraryService(libraryItemRepository, bookApiClient);
            IMemberRepository memberRepository = new MemberRepository();
            _memberService = new MemberService(memberRepository);
        }

        private void OnWindowLoaded(object sender, RoutedEventArgs e)
        {
            LoadLibraryItems();
            LoadMembers();
        }

        private void LoadLibraryItems(LibraryItem itemToSelect = null)
        {
            //Use LibraryService to get all items and set as ItemsSource for libraryItemsListBox
            IEnumerable<LibraryItem> items = _libraryService.GetAllItems();
            libraryItemsListBox.ItemsSource = items;

            //If not null, set the itemToSelect as the selected item in the listbox and scroll it into view.
            //TIP: myListBox.ScrollIntoView(...)
            if (itemToSelect is not null)
            {
                libraryItemsListBox.SelectedItem = itemToSelect;
                libraryItemsListBox.ScrollIntoView(itemToSelect);
            }
        }

        private void LoadMembers()
        {
            //Use MemberService to get all members and set as ItemsSource for memberComboBox
            memberComboBox.Items.Clear();
            IEnumerable<Member> members = _memberService.GetAllMembers();
            memberComboBox.ItemsSource = members;
        }

        private void OnLibraryItemsListBoxSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //Call DisplayItemDetails + DisplayLoanableInfo OR ClearItemDetails when no item is selected
            if (libraryItemsListBox.SelectedItem is LibraryItem selectedItem)
            {
                DisplayItemDetails(selectedItem);
                DisplayLoanableInfo(selectedItem);
            }
            else
            {
                ClearItemDetails();
            }
        }

        private void DisplayLoanableInfo(LibraryItem selectedItem)
        {
            //Call UpdateLoanStatus() and enable/disable loan/return buttons accordingly.
            // Or if the item is not loanable, show "This item cannot be loaned" in the loanStatusTextBox and disable memberComboBox and buttons.
            if (selectedItem is ILoanable loanableItem)
            {
                memberComboBox.IsEnabled = true; // opnieuw inschakelen, want als je eerst magazine selecteert, wordt de combobox gedisabled. Hier dus expliciet enablen. 
                UpdateLoanStatus(loanableItem);
                if (loanableItem.IsAvailable)
                {
                    returnButton.IsEnabled = false;
                    loanButton.IsEnabled = true;
                }
                else
                {
                    returnButton.IsEnabled = true;
                    loanButton.IsEnabled = false;
                }
            }
            else
            {
                loanStatusTextBox.Text = "This item cannot be loaned";
                memberComboBox.IsEnabled = false;
                returnButton.IsEnabled = false;
                loanButton.IsEnabled = false;
            }
        }

        private void UpdateLoanStatus(ILoanable loanable)
        {
            //Update the loanStatusTextBox to show if the item is available or who it's loaned to, and enable/disable the memberComboBox accordingly.
            if (loanable.IsAvailable)
            {
                loanStatusTextBox.Text = "Available";
                memberComboBox.IsEnabled = true;
            }
            else
            {
                loanStatusTextBox.Text = $"Loaned to {loanable.LoanedBy} (Return: {loanable.ReturnDate?.ToString("d/MM/yyyy")})";
                memberComboBox.IsEnabled = false;
            }
        }

        private void DisplayItemDetails(LibraryItem item)
        {
            // Hide all property grids first
            commonPropertiesGrid.Visibility = Visibility.Collapsed;
            bookPropertiesGrid.Visibility = Visibility.Collapsed;
            gamePropertiesGrid.Visibility = Visibility.Collapsed;
            magazinePropertiesGrid.Visibility = Visibility.Collapsed;

            // Show and populate common properties
            commonPropertiesGrid.Visibility = Visibility.Visible;
            titleTextBox.Text = item.Title;
            yearTextBox.Text = item.Year.ToString();
            genreTextBox.Text = item.Genre;
            locationTextBox.Text = item.Location;

            //Show and populate type-specific properties based on the actual type of the item (Book, Game, Magazine)
            if (item is Book book)
            {
                bookPropertiesGrid.Visibility = Visibility.Visible;
                authorTextBox.Text = book.Author;
                isbnTextBox.Text = book.Isbn;
            }

            else if (item is Game game)
            {
                gamePropertiesGrid.Visibility = Visibility.Visible;
                pegiTextBox.Text = game.Pegi.ToString();
                platformTextBox.Text = game.Platform;
            }
            else if (item is Magazine magazine)
            {
                magazinePropertiesGrid.Visibility = Visibility.Visible;
                issueNumberTextBox.Text = magazine.IssueNumber.ToString();
            }
        }

        private void ClearItemDetails()
        {
            // Hide all property grids
            commonPropertiesGrid.Visibility = Visibility.Collapsed;
            bookPropertiesGrid.Visibility = Visibility.Collapsed;
            gamePropertiesGrid.Visibility = Visibility.Collapsed;
            magazinePropertiesGrid.Visibility = Visibility.Collapsed;

            // Clear all textboxes
            titleTextBox.Text = string.Empty;
            yearTextBox.Text = string.Empty;
            genreTextBox.Text = string.Empty;
            locationTextBox.Text = string.Empty;
            authorTextBox.Text = string.Empty;
            isbnTextBox.Text = string.Empty;
            platformTextBox.Text = string.Empty;
            pegiTextBox.Text = string.Empty;
            issueNumberTextBox.Text = string.Empty;

            loanStatusTextBox.Text = string.Empty;
            loanStatusTextBox.Background = new SolidColorBrush(Color.FromRgb(240, 240, 240));
            loanButton.IsEnabled = false;
            returnButton.IsEnabled = false;
        }

        private void OnLoanButtonClicked(object sender, RoutedEventArgs e)
        {
            //Use LibraryService to loan the selected item to the selected member, then refresh the item details to show updated loan status and enable/disable buttons accordingly.
            try
            {
                if (libraryItemsListBox.SelectedItem is LibraryItem item && memberComboBox.SelectedItem is Member member)
                {
                    _libraryService.LoanItem(item.Id, member, DateTime.Today);
                    DisplayItemDetails(item);
                    DisplayLoanableInfo(item);
                }
            }
            catch (KeyNotFoundException knfe)
            {
                MessageBox.Show(knfe.Message);
            }
            catch (InvalidOperationException ioe)
            {
                MessageBox.Show(ioe.Message);
            }
        }

        private void OnReturnButtonClicked(object sender, RoutedEventArgs e)
        {
            //Use LibraryService to return the selected item, then refresh the item details to show updated loan status and enable/disable buttons accordingly.
            //      Make sure to confirm the return action with the user before proceeding.
            try
            {
                if (libraryItemsListBox.SelectedItem is LibraryItem item)
                {
                    if (item is ILoanable loanable)
                    {
                        MessageBoxResult result = MessageBox.Show($"Return item loaned by {loanable.LoanedBy}?", "Confirm return", MessageBoxButton.YesNo, MessageBoxImage.Question);
                    if (result == MessageBoxResult.Yes)
                        {
                            _libraryService.ReturnItem(item.Id);
                            DisplayItemDetails(item);
                            DisplayLoanableInfo(item);
                        }
                    }
                }
            }
            catch (InvalidOperationException ioe)
            {
                MessageBox.Show(ioe.Message);
            }
        }

        private async void OnAddBookButtonClicked(object sender, RoutedEventArgs e)
        {
            Book newBook;

            //Use LibraryService to get book details from OpenLibrary API using the ISBN from newBookIsbnTextBox, then add it to the library and refresh the list.
            try
            {
                if (string.IsNullOrWhiteSpace(newBookIsbnTextBox.Text) || string.IsNullOrWhiteSpace(newBookLocationTextBox.Text))
                {
                    MessageBox.Show("Please enter isbn and location.");
                }
                else
                {
                    newBook = await _libraryService.CreateBookFromOpenLibraryAsync(newBookIsbnTextBox.Text, newBookLocationTextBox.Text);
                    LoadLibraryItems(newBook);

                    newBookIsbnTextBox.Clear();
                    newBookLocationTextBox.Clear();
                }
            }
            catch (KeyNotFoundException knfe)
            {
                MessageBox.Show(knfe.Message);
            }
            catch (InvalidOperationException ioe)
            {
                MessageBox.Show(ioe.Message);
            }
            //
            //Use one of the following ISBN codes to test:
            //1. 9780439023481 => gelukt! 
            //2. 9780547928227
            //3. 9780307474278
            //4. 9780061122415
        }
    }
}