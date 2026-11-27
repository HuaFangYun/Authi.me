using Authi.Common.Services;
using OtpNet;

namespace Authi.Common.Client
{
    public static class TotpGenerator
    {
        public static bool TryCalculateTotp(string secret, IClock clock, out string? totp)
        {
            try
            {
                var bytes = Base32Encoding.ToBytes(secret);
                totp = new Totp(bytes).ComputeTotp(clock.UniversalTime.UtcDateTime);
                return true;
            }
            catch
            {
                totp = null;
                return false;
            }
        }

        public static int GetRemainingMs(IClock clock)
        {
            return Config.UpdateMs - (int)(clock.UniversalTime.ToUnixTimeMilliseconds() % Config.UpdateMs);
        }
    }
}
