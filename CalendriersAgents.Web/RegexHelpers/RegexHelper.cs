
using System.Text.RegularExpressions;

namespace CalendriersAgents.Web.RegexHelpers
{
    public static class RegexHelper
    {
        // Nom / Prénom : lettres, espaces, tirets, apostrophes, 2 à 45 caractères
        public const string NamePattern = @"^[A-Za-zÀ-ÿ'\-\s]{3,45}$";

        // Nom d'utilisateur : lettres minuscules, pas d'espace, 3 à 45 caractères
        public const string UserNamePattern = @"^[a-z]{3,45}$";

        // Email
        public const string EmailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

        // Mot de passe : min 8 caractères, au moins 1 lettre et 1 chiffre
        public const string PasswordPattern = @"^(?=.*[A-Za-z])(?=.*\d).{8,255}$";
        //public const string PasswordPattern = @".+";

        // Titre tâche : lettres, chiffres, espaces, ponctuation légère, max 30 caractères
        public const string TitlePattern = @"^[A-Za-z0-9À-ÿ'\-\s.,!?()]{2,30}$";

        // Description : 0 à 255 caractères
        public const string DescriptionPattern = @"^.{0,255}$";

        //TeamName lettre Majuscule et minuscule et espace et chiffres
        public const string TeamNamePattern = @"^[A-Za-zÀ-ÿ0-9'\-\s]{3,45}$";

        // Validation directe via méthode
        public static bool IsValidName(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return false;

            return Regex.IsMatch(input, NamePattern);
        }

        public static bool IsValidUserName(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return false;

            return Regex.IsMatch(input, UserNamePattern);
        }

        public static bool IsValidEmail(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return false;

            return Regex.IsMatch(input, EmailPattern);
        }

        public static bool IsValidPassword(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return true;

            return Regex.IsMatch(input, PasswordPattern);
        }

        public static bool IsValidTitle(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return false;

            return Regex.IsMatch(input, TitlePattern);
        }

        public static bool IsValidDescription(string input)
        {
            if (input == null) // description peut être vide
                return false;

            return Regex.IsMatch(input, DescriptionPattern);
        }
        public static bool IsValidTeamName(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return false;

            return Regex.IsMatch(input, TeamNamePattern);
        }

    }
}
