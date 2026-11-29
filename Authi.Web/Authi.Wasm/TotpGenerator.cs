#pragma warning disable CS8981 // The type name only contains lower-cased ascii characters. Such names may become reserved for the language.
#pragma warning disable CA1050 // Declare types in namespaces
#pragma warning disable IDE1006 // Naming Styles

using Authi.Common.Client;
using Authi.Common.Services;
using System.Runtime.InteropServices.JavaScript;

public partial class totpGenerator
{
    private static readonly Clock clock = new();

    [JSExport]
    public static string? calculate(string secret, string? algorithm, int? digits, int? period)
    {
        TotpGenerator.TryCalculateTotp(secret, algorithm, digits, period, clock, out var totp);
        return totp;
    }
}

#pragma warning restore CS8981 // The type name only contains lower-cased ascii characters. Such names may become reserved for the language.
#pragma warning restore IDE1006 // Naming Styles
#pragma warning restore CA1050 // Declare types in namespaces
