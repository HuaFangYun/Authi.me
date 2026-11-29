using System;
using System.Collections.Specialized;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Net;
using System.Text;
using System.Web;

namespace Authi.Common.Client
{
    public class OtpauthUri(
        string issuer,
        string secret,
        string? account,
        string? algorithm = null,
        int? digits = null,
        int? period = null)
    {
        public string Issuer { get; } = issuer;
        public string Secret { get; } = secret;
        public string? Account { get; } = account;
        public string? Algorithm { get; } = Normalize(algorithm, TotpGenerator.DefaultAlgorithm);
        public int? Digits { get; } = Normalize(digits, TotpGenerator.DefaultDigits);
        public int? Period { get; } = Normalize(period, TotpGenerator.DefaultPeriod);

        public static bool TryParse(string uriString, [NotNullWhen(true)] out OtpauthUri? otpauth)
        {
            otpauth = null;

            Uri uri;
            NameValueCollection queryParams;
            try
            {
                uri = new Uri(uriString);
                if (uri.Scheme != "otpauth")
                {
                    return false;
                }
                if (!string.Equals(uri.Host, "totp", StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }
                queryParams = HttpUtility.ParseQueryString(uri.Query);
            }
            catch
            {
                return false;
            }

            string issuer;
            string secret;
            string? account = null;

            var label = uri.LocalPath.Trim('/', ':').Split(':');
            if (label.Length == 0)
            {
                return false;
            }
            if (label.Length == 2)
            {
                account = label[1];
            }

            issuer = queryParams["issuer"]?.ToString() ?? label[0];
            secret = queryParams["secret"]?.ToString() ?? string.Empty;

            if (string.IsNullOrEmpty(issuer) || string.IsNullOrEmpty(secret))
            {
                return false;
            }

            var algorithm = queryParams["algorithm"];
            if (string.IsNullOrWhiteSpace(algorithm))
            {
                algorithm = null;
            }
            else
            {
                algorithm = algorithm.Trim();
                if (!TotpGenerator.IsValidAlgorithm(algorithm))
                {
                    return false;
                }
            }

            if (!TryParseOptionalInt(queryParams["digits"], out var digits) || !TotpGenerator.IsValidDigits(digits))
            {
                return false;
            }

            if (!TryParseOptionalInt(queryParams["period"], out var period) || !TotpGenerator.IsValidPeriod(period))
            {
                return false;
            }

            otpauth = new OtpauthUri(issuer, secret, account, algorithm, digits, period);
            return true;
        }

        public override string ToString()
        {
            var issuer = WebUtility.UrlEncode(Issuer);
            var secret = WebUtility.UrlEncode(Secret);
            var account = WebUtility.UrlEncode(Account);

            var builder = new StringBuilder($"otpauth://totp/{issuer}:{account}?secret={secret}&issuer={issuer}");
            if (Algorithm != null)
            {
                builder.Append("&algorithm=").Append(Algorithm);
            }
            if (Digits != null)
            {
                builder.Append("&digits=").Append(Digits.Value.ToString(CultureInfo.InvariantCulture));
            }
            if (Period != null)
            {
                builder.Append("&period=").Append(Period.Value.ToString(CultureInfo.InvariantCulture));
            }
            return builder.ToString();
        }

        private static string? Normalize(string? stringArg, string defaultValue)
        {
            if (string.IsNullOrWhiteSpace(stringArg))
            {
                return null;
            }
            var upper = stringArg.Trim().ToUpperInvariant();
            return upper == defaultValue ? null : upper;
        }

        private static int? Normalize(int? intArg, int defaultValue)
        {
            return intArg == defaultValue ? null : intArg;
        }

        private static bool TryParseOptionalInt(string? value, out int? result)
        {
            result = null;

            if (string.IsNullOrWhiteSpace(value))
            {
                return true;
            }
            if (int.TryParse(value.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed))
            {
                result = parsed;
                return true;
            }
            return false;
        }
    }
}
