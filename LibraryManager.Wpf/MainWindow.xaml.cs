using LibraryManager.Application.Abstractions;
using LibraryManager.Application.Services;
using LibraryManager.Domain.Common;
using LibraryManager.Domain.Contracts;
using LibraryManager.Domain.Entities;
using LibraryManager.Infrastructure.Clients;
using LibraryManager.Infrastructure.Repositories;
using System.Net.Http;
using System.Net.NetworkInformation;
using System.Security.Policy;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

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

            //TODO: Initialize services with their dependencies
            ILibraryItemRepository itemRepository = new ItemRepository();
            IMemberRepository memberRepository = new MemberRepository();
            IBookApiClient bookApiClient = new BookApiClient(new HttpClient());

            _libraryService = new LibraryService(itemRepository, bookApiClient);
            _memberService = new MemberService(memberRepository);
        }

        private void LoadLibraryItems(LibraryItem itemToSelect = null)
        {
            //TODO: Use LibraryService to get all items and set as ItemsSource for libraryItemsListBox
            libraryItemsListBox.ItemsSource = _libraryService.GetAllItems();

            if(itemToSelect is not null)
            {
                libraryItemsListBox.SelectedItem = itemToSelect;
                libraryItemsListBox.ScrollIntoView(itemToSelect);
            }
        }

        private void LoadMembers()
        {
            //TODO: Use MemberService to get all members and set as ItemsSource for memberComboBox
            memberComboBox.ItemsSource = _memberService.GetAllMembers();
        }

        private void OnLibraryItemsListBoxSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //TODO: Call DisplayItemDetails & DisplayLoanableInfo OR ClearItemDetails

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
            //TODO: Display loan status and enable/disable loan/return buttons accordingly.

            if (selectedItem is ILoanable loanable)
            {
                UpdateLoanStatus(loanable);
                loanButton.IsEnabled = loanable.IsAvailable;
                returnButton.IsEnabled = !loanable.IsAvailable;
            }
            else
            {
                loanStatusTextBox.Background = new SolidColorBrush(Color.FromRgb(240, 240, 240));
                loanStatusTextBox.Text = "This item cannot be loaned";
                memberComboBox.SelectedItem = null;
                memberComboBox.IsEnabled = false;
                loanButton.IsEnabled = false;
                returnButton.IsEnabled = false;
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

            //TODO: Show and populate type-specific properties based on the actual type of the item (Book, Game, Magazine)
            if (item is Book book)
            {
                bookPropertiesGrid.Visibility = Visibility.Visible;
                authorTextBox.Text = book.Author;
                isbnTextBox.Text = book.Isbn;
            }
            else if (item is Game game)
            {
                gamePropertiesGrid.Visibility = Visibility.Visible;
                platformTextBox.Text = game.Platform;
                pegiTextBox.Text = game.Pegi.ToString();
            }
            else if (item is Magazine magazine)
            {
                magazinePropertiesGrid.Visibility = Visibility.Visible;
                issueNumberTextBox.Text = magazine.IssueNumber.ToString();
            }
        }

        private void UpdateLoanStatus(ILoanable loanable)
        {
            if (loanable.IsAvailable)
            {
                loanStatusTextBox.Text = "Available";
                loanStatusTextBox.Background = Brushes.LightGreen;
                memberComboBox.IsEnabled = true;
            }
            else
            {
                loanStatusTextBox.Text = $"Loaned to: {loanable.LoanedBy} (Return: {loanable.ReturnDate?.ToShortDateString()})";
                loanStatusTextBox.Background = Brushes.LightPink;
                memberComboBox.SelectedItem = null;
                memberComboBox.IsEnabled = false;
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
            if (libraryItemsListBox.SelectedItem is LibraryItem selectedItem && 
                memberComboBox.SelectedItem is Member selectedMember)
            {
                try
                {
                    _libraryService.LoanItem(selectedItem.Id, selectedMember, DateTime.Today);

                    // Refresh the item to get updated loan status
                    var updatedItem = _libraryService.GetItemById(selectedItem.Id);
                    if (updatedItem is ILoanable loanable)
                    {
                        UpdateLoanStatus(loanable);
                        loanButton.IsEnabled = false;
                        returnButton.IsEnabled = true;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loaning item: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("Please select a member.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void OnReturnButtonClicked(object sender, RoutedEventArgs e)
        {
            if (libraryItemsListBox.SelectedItem is LibraryItem selectedItem && selectedItem is ILoanable loanable)
            {
                var result = MessageBox.Show($"Return item loaned by {loanable.LoanedBy}?", "Confirm Return", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        _libraryService.ReturnItem(selectedItem.Id);
                        MessageBox.Show("Item successfully returned.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);

                        // Refresh the item to get updated loan status
                        var updatedItem = _libraryService.GetItemById(selectedItem.Id);
                        if (updatedItem is ILoanable updatedLoanable)
                        {
                            UpdateLoanStatus(updatedLoanable);
                            loanButton.IsEnabled = true;
                            returnButton.IsEnabled = false;
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error returning item: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private async void OnAddBookButtonClicked(object sender, RoutedEventArgs e)
        {
            //TODO: Use LibraryService to get book details from OpenLibrary API using the ISBN from addBookTextBox, then add it to the library and refresh the list.
            //
            //Use one of the following ISBN codes to test:
            //1. 9780439023481
            //2. 9780547928227
            //3. 9780307474278
            //4. 9780061122415

            Book newbook = await _libraryService.CreateBookFromOpenLibraryAsync(newBookIsbnTextBox.Text, newBookLocationTextBox.Text);
            _libraryService.AddItem(newbook);
            LoadLibraryItems(newbook);

            newBookIsbnTextBox.Clear();
            newBookLocationTextBox.Clear();
        }

        private void OnWindowLoaded(object sender, RoutedEventArgs e)
        {
            LoadLibraryItems();
            LoadMembers();
        }
    }
}