using System.Collections.ObjectModel;
using System.Threading.Tasks;
using MauiCRUDdemoNoMVVM.Models;
using Microsoft.EntityFrameworkCore;

namespace MauiCRUDdemoNoMVVM
{
    public partial class MainPage : ContentPage
    {
        private readonly Data.UserDataContext _context;
        public ObservableCollection<User> Users { get; set; }   
        public MainPage(Data.UserDataContext dataContext)
        {
           
            InitializeComponent();
            _context = dataContext;
            Users = new ObservableCollection<User>();
            BindingContext = this; //means looking for an observable collection in this file
            LoadUsers();
        }

        private async void LoadUsers()
        {
            try
            {
                await _context.Database.EnsureCreatedAsync();
                var users = await _context.Users.ToListAsync();
                foreach (var user in users)
                {
                    Users.Add(user);
                }

            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", ex.Message, "OK");
            }
        }
        private async void OnAddUserClicked(object? sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(txtName.Text))
                {
                    var newUser = new User { Name = txtName.Text };
                    _context.Users.Add(newUser);
                    await _context.SaveChangesAsync();
                    Users.Add(newUser); //refresh
                    txtName.Text = string.Empty;
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", ex.Message, "OK");
            }
        }
        private async void OnEditUserClicked(object? sender, EventArgs e)
        {
            //in this case the button is the sender
            //CommandParameter is the binding element
            if (sender is Button button && button.CommandParameter is User user)
            {
                string newName = await DisplayPromptAsync("Edit User", "Enter new name:", initialValue: user.Name);
                if (!string.IsNullOrWhiteSpace(newName) && newName != user.Name) 
                {
                    try
                    {
                        user.Name = newName;
                        _context.Users.Update(user);
                        await _context.SaveChangesAsync();
                        // Refresh the ObservableCollection
                        var index = Users.IndexOf(user);
                        if (index >= 0)
                        {
                            Users[index] = user;
                        }

                    }
                    catch (Exception ex)
                    {
                        await DisplayAlert("Error", ex.Message, "OK");
                    }
                }
            }

        }
        private async void OnDeleteUserClicked(object? sender, EventArgs e)
        {
            //in this case the button is the sender
            if (sender is Button button && button.CommandParameter is User user)
            {
                bool confirm = await DisplayAlert("Confirm", $"Delete user {user.Name}?", "Yes", "No");
                if (!confirm) return;
                
                    try
                    {
                        
                        _context.Users.Remove(user);
                        await _context.SaveChangesAsync();
                        // Refresh the ObservableCollection
                        Users.Remove(user); //refresh

                    }
                    catch (Exception ex)
                    {
                        await DisplayAlert("Error", ex.Message, "OK");
                    }                
            }

        }
    }
}
