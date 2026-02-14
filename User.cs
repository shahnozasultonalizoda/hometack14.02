
public class User
{
    public string FirstName;
    public string LastName;
    public string Username;
    public string Password;
    public bool IsLoggedIn;

    public void Login(string username, string password)
    {
        if (Username == username && Password == password)
        {
            IsLoggedIn = true;
            Console.WriteLine("User logged in successfully");
        }
        else
        {
            Console.WriteLine("Your password or username is incorrect");
        }
    }

    public void Logout()
    {
        IsLoggedIn = false;
    }

    public string GetFullInfo()
    {
        return $"{FirstName} {LastName} - {IsLoggedIn}";
    }
}

