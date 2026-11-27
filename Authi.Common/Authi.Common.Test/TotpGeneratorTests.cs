using Authi.Common.Client;
using Authi.Common.Test.Mocks;
using System;

namespace Authi.Common.Test
{
    [TestClass]
    public class TotpGeneratorTests
    {
        [TestMethod]
        public void TotpGenerationHappyTest()
        {
            const string code = "JBSWY3DPEHPK3PXP";
            const string expected = "965095";

            var clock = new MockClock
            {
                UniversalTime = new DateTimeOffset(1993, 10, 23, 0, 0, 0, TimeSpan.Zero)
            };

            var success = TotpGenerator.TryCalculateTotp(code, clock, out var totp);

            Assert.IsTrue(success);
            Assert.AreEqual(expected, totp);
        }

        [TestMethod]
        public void TotpGenerationInvalidCodeTest()
        {
            const string code = "@";

            var clock = new MockClock
            {
                UniversalTime = new DateTimeOffset(1993, 10, 23, 0, 0, 0, TimeSpan.Zero)
            };

            var success = TotpGenerator.TryCalculateTotp(code, clock, out var totp);

            Assert.IsFalse(success);
            Assert.IsNull(totp);
        }
    }
}
