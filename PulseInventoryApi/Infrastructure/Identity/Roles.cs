namespace PulseInventoryApi.Infrastructure.Identity;

public static class Roles
{
    public const string User = "User";
    public const string Admin = "Admin";
    public const string Manager = "Manager";
    public const string Accountant = "Accountant";

    public static readonly string[] All = { User, Admin, Manager, Accountant };
    public const string AdminOrManager = Admin + "," + Manager;
    public const string AdminManagerAccountant = Admin + "," + Manager + "," + Accountant;
}
