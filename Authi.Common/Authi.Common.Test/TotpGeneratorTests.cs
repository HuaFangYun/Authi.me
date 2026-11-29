using Authi.Common.Client;
using Authi.Common.Services;
using Authi.Common.Test.Mocks;
using System;

namespace Authi.Common.Test
{
    [TestClass]
    public class TotpGeneratorTests
    {
        private static readonly IClock clock = new MockClock
        {
            UniversalTime = new DateTimeOffset(1993, 10, 23, 0, 0, 0, TimeSpan.Zero)
        };

        private const string Secret = "JBSWY3DPEHPK3PXP";

        [TestMethod]
        [DataRow(null, null, null, "965095")]
        [DataRow("SHA1", 6, 30, "965095")]
        [DataRow("SHA256", null, null, "449367")]
        [DataRow("sha512", null, null, "830010")]
        [DataRow(null, 8, null, "53965095")]
        [DataRow(null, null, 60, "346646")]
        [DataRow(null, null, 45, "147363")]
        public void TotpGenerationHappyTest(string? algorithm, int? digits, int? period, string expected)
        {
            var success = TotpGenerator.TryCalculateTotp(Secret, algorithm, digits, period, clock, out var totp);

            Assert.IsTrue(success);
            Assert.AreEqual(expected, totp);
        }

        [TestMethod]
        public void TotpGenerationInvalidCodeTest()
        {
            const string code = "@";

            var success = TotpGenerator.TryCalculateTotp(code, null, null, null, clock, out var totp);

            Assert.IsFalse(success);
            Assert.IsNull(totp);
        }

        [TestMethod]
        [DataRow("MD2", null, null)]
        [DataRow(null, 5, null)]
        [DataRow(null, 9, null)]
        [DataRow(null, null, 0)]
        [DataRow(null, null, -30)]
        public void TotpGenerationInvalidParametersTest(string? algorithm, int? digits, int? period)
        {
            var success = TotpGenerator.TryCalculateTotp(Secret, algorithm, digits, period, clock, out var totp);

            Assert.IsFalse(success);
            Assert.IsNull(totp);
        }
    }
}
