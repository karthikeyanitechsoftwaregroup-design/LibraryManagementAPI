namespace LibraryManagementAPI.Repositories
{
    public interface IValidateUser
    {
        string ValidateUser(string username, string password);
    }
}