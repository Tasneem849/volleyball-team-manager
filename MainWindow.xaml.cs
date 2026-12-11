using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Data;
using System.Windows.Controls;
using VBOS.Models;
using VBOS.Services;

namespace VBOS;
public partial class MainWindow : Window
{
    private readonly ObservableCollection<Player> _players = new();
    private ICollectionView? _playersView;
    private Player? _selectedPlayer;
    private readonly PlayerService _playerService = new();
    public MainWindow()
    {
        InitializeComponent();
        _playersView = CollectionViewSource.GetDefaultView(_players);
        _playersView.Filter = FilterPlayer;
        PlayersGrid.ItemsSource = _playersView;
        JoinDatePicker.SelectedDate = DateTime.Today;       
    }

    private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        try
        {
            List<Player> players = await _playerService.GetAllAsync();
            _players.Clear();
            foreach(Player player in players)
            {
                _players.Add(player);
            }
            UpdateStats();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Failed to load players from the database.\n\n{ex.Message}",
                "Database Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error
            );
        }
    }
    private bool FilterPlayer(object item)
    {
        if (item is not Player player)
            return false;
        
        string searchText = SearchBox.Text.Trim();

        if (string.IsNullOrWhiteSpace(searchText))
            return true;
        
        return player.FullName.Contains(
                    searchText,
                    StringComparison.OrdinalIgnoreCase)
                ||
                (player.NickName?.Contains(
                            searchText,
                            StringComparison.OrdinalIgnoreCase) ?? false);                    
    }

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        _playersView?.Refresh();
    }

    private void PlayersGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (PlayersGrid.SelectedItem is not Player player)
            return;
        
        _selectedPlayer = player;

        PlayerNameTextBox.Text = player.FullName;
        PlayerNickNameTextBox.Text = player.NickName ?? "";
        PlayerPositionComboBox.SelectedValue = player.Position;
        PlayerJerseyNumberTextBox.Text = player.JerseyNumber ?? "";
        BirthDatePicker.SelectedDate = player.BirthDate ?? null;
        JoinDatePicker.SelectedDate = player.JoinDate;

        FormModeText.Text = "Edit Player";
        SavePlayerButton.Content = "Save Changes";
        ToggleStatusButton.IsEnabled = true;

        ToggleStatusButton.Content = player.IsActive ? "Deactivate Player" : "Activate Player";

        FormStatusText.Text = $"Editing Player #{player.Id}";
    }

    private async void SavePlayer_Click(object sender, RoutedEventArgs e)
    {
        string fullName = PlayerNameTextBox.Text.Trim();
        string? nickName = PlayerNickNameTextBox.Text.Trim();
        string? position = PlayerPositionComboBox.SelectedValue as string;
        string? jerseyNumber = PlayerJerseyNumberTextBox.Text.Trim();
        DateTime? birthDate = BirthDatePicker.SelectedDate;
        DateTime joinDate = JoinDatePicker.SelectedDate ?? DateTime.Today;
        bool willBeActive = _selectedPlayer?.IsActive ?? true;

        if (willBeActive && HasDuplicateActiveJerseyNumber(jerseyNumber, _selectedPlayer?.Id))
        {
            MessageBox.Show(
                $"Jersey number {jerseyNumber} is already assigned to another active player.",
                "Duplicate Jersey Number",
                MessageBoxButton.OK,
                MessageBoxImage.Warning
            );
            PlayerJerseyNumberTextBox.Focus();
            return;
        }
         
        if (string.IsNullOrWhiteSpace(fullName))
        {
            MessageBox.Show("Player's Full Name is required.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
            PlayerNameTextBox.Focus();
            return;
        }

        if (birthDate.HasValue && birthDate.Value.Date > DateTime.Today)
        {
            MessageBox.Show("Birth Date cannot be in the future.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
            BirthDatePicker.Focus();
            return;
        }

        if (birthDate.HasValue && birthDate.Value.Date > joinDate.Date)
        {
            MessageBox.Show("Birth date cannot be after the join date.", "Validation",  MessageBoxButton.OK, MessageBoxImage.Warning);
            BirthDatePicker.Focus();
            return;
        }

        string message;

        try
        {
           if (_selectedPlayer == null)
            {
                Player newPlayer = new()
                {
                    FullName = fullName,
                    NickName = string.IsNullOrWhiteSpace(nickName) ? null : nickName,
                    Position = string.IsNullOrWhiteSpace(position) ? null : position,
                    JerseyNumber = string.IsNullOrWhiteSpace(jerseyNumber) ? null : jerseyNumber,
                    BirthDate = birthDate ?? null,
                    JoinDate = joinDate,
                    IsActive = true
                };
                Player savedPlayer = await _playerService.AddAsync(newPlayer);
                _players.Add(savedPlayer);
                message = $"Player '{newPlayer.FullName}' added successfully.";
            }
            else
            {
                Player updatedPlayer = new()
                {
                    Id = _selectedPlayer.Id,
                    FullName = fullName,
                    NickName = string.IsNullOrWhiteSpace(nickName) ? null : nickName,
                    Position = string.IsNullOrWhiteSpace(position) ? null : position,
                    JerseyNumber = string.IsNullOrWhiteSpace(jerseyNumber) ? null : jerseyNumber,
                    BirthDate = birthDate ?? null,
                    JoinDate = joinDate,
                    IsActive = _selectedPlayer.IsActive 
                };
                bool updated = await _playerService.UpdateAsync(updatedPlayer);

                if (!updated)
                {
                    MessageBox.Show(
                        "The selected player could not be found in the database.",
                        "Update Failed",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning
                    );
                    return;
                }

                _selectedPlayer.FullName = updatedPlayer.FullName;
                _selectedPlayer.NickName = updatedPlayer.NickName;
                _selectedPlayer.Position = updatedPlayer.Position;
                _selectedPlayer.JerseyNumber = updatedPlayer.JerseyNumber;
                _selectedPlayer.BirthDate = updatedPlayer.BirthDate;
                _selectedPlayer.JoinDate = updatedPlayer.JoinDate;

                message = $"Player '{updatedPlayer.FullName}' updated successfully.";
            }

            _playersView?.Refresh();
            UpdateStats();
            ResetForm();
            FormStatusText.Text = message;
        }
        catch (Exception ex)
        {
            MessageBox.Show(
            $"Failed to save player.\n\n{ex.Message}",
            "Database Error",
            MessageBoxButton.OK,
            MessageBoxImage.Error);
        }        
    }

    private void ResetForm()
    {
        PlayerNameTextBox.Clear();
        PlayerNickNameTextBox.Clear();
        PlayerPositionComboBox.SelectedIndex = -1;
        PlayerJerseyNumberTextBox.Clear();

        BirthDatePicker.SelectedDate = null;
        JoinDatePicker.SelectedDate = DateTime.Today;

        FormModeText.Text = "Add New Player";
        SavePlayerButton.Content = "Add Player";

        ToggleStatusButton.IsEnabled = false;

        _selectedPlayer = null;
        PlayersGrid.UnselectAll();
    }

    private void ClearForm_Click(object sender, RoutedEventArgs e)
    {
        ResetForm();
        FormStatusText.Text = "Form Cleared.";
    }

    private void UpdateStats()
    {
        int activeCount = _players.Count(p => p.IsActive);
        int totalCount = _players.Count;
        int inactiveCount = totalCount - activeCount;

        ActiveCountText.Text = activeCount.ToString();
        TotalCountText.Text = totalCount.ToString();
        InactiveCountText.Text = inactiveCount.ToString();
    }

    private bool HasDuplicateActiveJerseyNumber(string? jerseyNumber, int? excludedPlayerId = null)
    {
        if (string.IsNullOrWhiteSpace(jerseyNumber))
            return false;
        
        jerseyNumber = jerseyNumber.Trim();

        return _players.Any(player =>
            player.IsActive &&
            player.Id != excludedPlayerId &&
            string.Equals(player.JerseyNumber?.Trim(), jerseyNumber, StringComparison.OrdinalIgnoreCase)
        );
    }

    private async void ToggleStatus_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedPlayer == null)
            return;
        
        Player player = _selectedPlayer;
        bool newStatus = !player.IsActive;

        string action = newStatus ? "activate" : "deactivate";

        if (newStatus && HasDuplicateActiveJerseyNumber(player.JerseyNumber, player.Id))
        {
            MessageBox.Show(
                $"Jersey number {_selectedPlayer.JerseyNumber} is already assigned to another active player.",
                "Duplicate Jersey Number | Activation Failed",
                MessageBoxButton.OK,
                MessageBoxImage.Warning
            );

            PlayerJerseyNumberTextBox.Focus();
            return;
        }

            MessageBoxResult result = MessageBox.Show(
            $"Are you sure you want to {action} player '{player.FullName}'?",
            "Confirm Status Change",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question
        );

        if (result != MessageBoxResult.Yes)
            return;

        try
        {
            Player updatedPlayer = new()
            {
                Id = player.Id,
                FullName = player.FullName,
                NickName = player.NickName,
                Position = player.Position,
                JerseyNumber = player.JerseyNumber,
                BirthDate = player.BirthDate,
                JoinDate = player.JoinDate,
                IsActive = newStatus
            };
            bool updated = await _playerService.UpdateAsync(updatedPlayer);
            if (!updated)
            {
                MessageBox.Show(
                    "The selected player could not be found in the database.",
                    "Update Failed",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );

                return;
            }

            player.IsActive = newStatus;
            UpdateStats();
            if (ReferenceEquals(_selectedPlayer, player))
            {
                ToggleStatusButton.Content = newStatus
                ? "Deactivate Player"
                : "Activate Player";

            FormStatusText.Text = newStatus
                ? "Player activated successfully."
                : "Player deactivated successfully.";
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Failed to update player status.\n\n{ex.Message}",
                "Database Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error
            );
        }
    }
}