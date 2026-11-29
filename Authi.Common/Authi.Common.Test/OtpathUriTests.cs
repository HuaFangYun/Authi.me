using Authi.Common.Client;

namespace Authi.Common.Test
{
    [TestClass]
    public class OtpathUriTests
    {
        [TestMethod]
        public void TryParseValidUriWithBasicParametersReturnsTrue()
        {
            var uri = "otpauth://totp/Issuer:Account?secret=Secret&issuer=Issuer";
            Assert.IsTrue(OtpauthUri.TryParse(uri, out var otpauth));
            Assert.AreEqual("Issuer", otpauth.Issuer);
            Assert.AreEqual("Secret", otpauth.Secret);
            Assert.AreEqual("Account", otpauth.Account);
        }

        [TestMethod]
        public void TryParseValidUriWithAdvancedParametersReturnsTrue()
        {
            Assert.IsTrue(OtpauthUri.TryParse("otpauth://totp/Issuer?secret=Secret&algorithm=sha256&digits=8&period=45", out var otpauth));
            Assert.AreEqual("SHA256", otpauth.Algorithm);
            Assert.AreEqual(8, otpauth.Digits);
            Assert.AreEqual(45, otpauth.Period);
        }

        [TestMethod]
        public void TryParseValidUriWithNoAccountReturnsTrue()
        {
            var uri = "otpauth://totp/Issuer?secret=Secret";
            Assert.IsTrue(OtpauthUri.TryParse(uri, out var otpauth));
            Assert.AreEqual("Issuer", otpauth.Issuer);
            Assert.AreEqual("Secret", otpauth.Secret);
            Assert.IsNull(otpauth.Account);
        }

        [TestMethod]
        public void TryParseValidUriWithLabelIssuerReturnsTrue()
        {
            var uri = "otpauth://totp/Issuer:Account?secret=Secret";
            Assert.IsTrue(OtpauthUri.TryParse(uri, out var otpauth));
            Assert.AreEqual("Issuer", otpauth.Issuer);
            Assert.AreEqual("Account", otpauth.Account);
            Assert.AreEqual("Secret", otpauth.Secret);
        }

        [TestMethod]
        public void TryParseInvalidUriFormatReturnsFalse()
        {
            Assert.IsFalse(OtpauthUri.TryParse("failure", out _));
            Assert.IsFalse(OtpauthUri.TryParse(string.Empty, out _));
        }

        [TestMethod]
        public void TryParseMissingSecretReturnsFalse()
        {
            var uri = "otpauth://totp/Issuer:Account?issuer=Issuer";
            Assert.IsFalse(OtpauthUri.TryParse(uri, out _));
        }

        [TestMethod]
        [DataRow("otpauth://totp/Issuer?secret=Secret&algorithm=MD2")]
        [DataRow("otpauth://totp/Issuer?secret=Secret&digits=9")]
        [DataRow("otpauth://totp/Issuer?secret=Secret&period=0")]
        [DataRow("otpauth://hotp/Issuer?secret=Secret")]
        public void TryParseUnsupportedReturnsFalse(string uri)
        {
            Assert.IsFalse(OtpauthUri.TryParse(uri, out _));
        }

        [TestMethod]
        public void ToStringReturnsCorrectFormat()
        {
            var otpauth = new OtpauthUri("Issuer", "Secret", "Account");
            var expected = "otpauth://totp/Issuer:Account?secret=Secret&issuer=Issuer";
            Assert.AreEqual(expected, otpauth.ToString());
        }

        [TestMethod]
        public void ToStringWithNoAccountReturnsCorrectFormat()
        {
            var otpauth = new OtpauthUri("Issuer", "Secret", null);
            var expected = "otpauth://totp/Issuer:?secret=Secret&issuer=Issuer";
            Assert.AreEqual(expected, otpauth.ToString());
        }

        [TestMethod]
        public void ToStringWithAdvancedParametersReturnsCorrectFormat()
        {
            var otpauth = new OtpauthUri("Issuer", "Secret", "Account", "SHA512", 8, 60);
            var expected = "otpauth://totp/Issuer:Account?secret=Secret&issuer=Issuer&algorithm=SHA512&digits=8&period=60";
            Assert.AreEqual(expected, otpauth.ToString());
        }
    }
}
