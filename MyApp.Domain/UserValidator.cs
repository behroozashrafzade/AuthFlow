
namespace MyApp.Domain.Validator;

public static class UserValidator
{
    public static bool IsValid(User user,out List<string>errors)
    {

        errors = new List<string>();

        if (string.IsNullOrWhiteSpace(user.Username))
            errors.Add("Username cannot be empty.");
        if (string.IsNullOrWhiteSpace(user.PasswordHash))
            errors.Add("Password cannot be empty.");
        if(string.IsNullOrWhiteSpace(user.Email))
            errors.Add("Email cannot be empty.");
        if(ContainsPersian(user.Username))
            errors.Add("Username must not contain Persian characters.");
        if(ContainsPersian(user.PasswordHash))
             errors.Add("Password must not contain Persian characters.");
        if(ContainsPersian(user.Email))
            errors.Add("Email must not contain Persian characters.");

        return errors.Count == 0;
    }

    private static bool ContainsPersian(string input)
    {
        if(string.IsNullOrEmpty(input)) return false;

        return input.Any(c =>
                (c >= '\u0600' && c <= '\u06FF') || // Arabic block
                (c >= '\u0750' && c <= '\u077F') || // Arabic Supplement
                (c >= '\uFB50' && c <= '\uFDFF') || // Arabic Presentation Forms-A
                (c >= '\uFE70' && c <= '\uFEFF')    // Arabic Presentation Forms-B
        );

    }


}