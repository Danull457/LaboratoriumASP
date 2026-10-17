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

        if (value is not string isbn)
        {
            ErrorMessage = "Isbn musi być jako łańcuch";
            return false;
        }


        isbn = isbn.Replace("-", "").Replace(" ", "");

        if (isbn.Length != 10 && isbn.Length != 13)
        {
            ErrorMessage = "Isbn musi mieć 10 lub 13";
            return false;
        }

        if (!isbn.All(char.IsDigit))
        {
            ErrorMessage = "Isbn może zawierać tylko cyfry";
            return false;
        }

        if (_requireControlSume && isbn.Length == 13)
        {
            int suma = 0;

            for (int i = 0; i < 12; i++)
            {
                int cyfra = isbn[i] - '0';

                if (i % 2 == 0)
                {
                    suma += cyfra;
                }
                else
                {
                    suma += cyfra * 3;
                }
            }
            int cyfraKontrolna = (10 - suma % 10) % 10;

            if (cyfraKontrolna != isbn[12] - '0')
            {
                ErrorMessage = "Nieprawidłowa suma kontrolna ISBN-13";
                return false;
            }
        }

            return true;
        }
    }



