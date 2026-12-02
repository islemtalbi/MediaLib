namespace MediaLib.Shared.Auth;

public static class Roles
{
    public const string Membre = "Membre";
    public const string Bibliothecaire = "Bibliothecaire";
    public const string Admin = "Admin";
}

public static class Policies
{
    public const string PeutGererCatalogue = "PeutGererCatalogue";
    public const string PeutEmprunter = "PeutEmprunter";
    public const string EstAdmin = "EstAdmin";
}