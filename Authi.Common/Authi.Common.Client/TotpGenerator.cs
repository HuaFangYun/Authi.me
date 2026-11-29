using Authi.Common.Services;
using OtpNet;

namespace Authi.Common.Client
{
    public static class TotpGenerator
    {
        public const string DefaultAlgorithm = Algorithms.Sha1;
        public const int DefaultDigits = 6;
        public const int DefaultPeriod = 30;
        public const int MinDigits = 6;
        public const int MaxDigits = 8;

        public static bool TryCalculateTotp(string secret, string? algorithm, int? digits, int? period, IClock clock, out string? totp)
        {
            totp = null;

            try
            {
                if (!TryGetHashMode(algorithm, out var mode) || !IsValidDigits(digits) || !IsValidPeriod(period))
                {
                    return false;
                }

                var bytes = Base32Encoding.ToBytes(secret);
                totp = new Totp(
                    secretKey: bytes,
                    step: period ?? DefaultPeriod,
                    mode: mode,
                    totpSize: digits ?? DefaultDigits)
                .ComputeTotp(clock.UniversalTime.UtcDateTime);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static int GetRemainingMs(IClock clock)
        {
            return Config.UpdateMs - (int)(clock.UniversalTime.ToUnixTimeMilliseconds() % Config.UpdateMs);
        }

        internal static bool IsValidAlgorithm(string? algorithm) => TryGetHashMode(algorithm, out _);

        internal static bool IsValidDigits(int? digits) => digits is null or (>= MinDigits and <= MaxDigits);

        internal static bool IsValidPeriod(int? period) => period is null or > 0;

        private static bool TryGetHashMode(string? algorithm, out OtpHashMode mode)
        {
            switch (algorithm?.ToUpperInvariant())
            {
                case null:
                case Algorithms.Sha1:
                    mode = OtpHashMode.Sha1;
                    return true;
                case Algorithms.Sha256:
                    mode = OtpHashMode.Sha256;
                    return true;
                case Algorithms.Sha512:
                    mode = OtpHashMode.Sha512;
                    return true;
                default:
                    mode = default;
                    return false;
            }
        }
    }
}
