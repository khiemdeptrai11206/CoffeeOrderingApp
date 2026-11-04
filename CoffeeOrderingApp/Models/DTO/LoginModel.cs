namespace CoffeeOrderingApp.Models;

public class LoginModel
{
    public string Phone { get; set; } = "";

    public string Password { get; set; } = "";

    public string SelectedRole { get; set; } = "Khách hàng";

    public bool RememberMe { get; set; } = false;
}