namespace Project_UP
{
    public class AuthorizationService
    {
        public static bool Login(string login, string password)
        {
            return login == "seller" &&
                   password == "fashion2026";
        }
    }
}
