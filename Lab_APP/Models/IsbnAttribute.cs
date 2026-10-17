using System.ComponentModel.DataAnnotations;

namespace Lab_APP.Models;

public class IsbnAttribute : ValidationAttribute
{

    private bool _requireControlSume;

    public IsbnAttribute(bool requireControlSume)
    {
        _requireControlSume = requireControlSume;
    }

    public override bool IsValid(object? value)
    {
        if (value == null)
        {
            ErrorMessage = "Isbn nie może być null";
            return false;
        }

        if (value is not string)
        {
            ErrorMessage = "Isbn musi być jako łańcuch";
            return false;
        }

        if (isbn.Lenght != 10 || isbn.Lenght != 13)
        {
            ErrorMessage = "Isbn musi mieć 10 lub 13";
            return false;
        }

        return true;
    }
}


