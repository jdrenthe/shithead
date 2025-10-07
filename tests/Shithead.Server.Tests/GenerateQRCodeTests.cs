using Microsoft.VisualStudio.TestTools.UnitTesting;
using Shithead.Shared.Services;

namespace Shithead.Server.Tests
{
    [TestClass]
    public class GenerateQRCodeTests
    {
        private readonly IGenerateQRCodeService _qrCodeService;

        public GenerateQRCodeTests()
        {
            _qrCodeService = new GenerateQRCodeService();
        }

        [TestMethod]
        public void GenerateQRCode_ShouldReturnValidBase64String()
        {
            // Arrange
            string testUrl = "https://shithead.com";

            // Act
            string base64QrCode = _qrCodeService.GenerateQRCode(testUrl);

            // Assert
            Assert.IsNotNull(base64QrCode, "QR Code string should not be null.");
            Assert.IsTrue(base64QrCode.StartsWith("data:image/png;base64,"),
                "QR Code should start with 'data:image/png;base64,' indicating a valid Base64 encoded image.");

            // Ensure it contains actual base64 data after the prefix
            string base64Part = base64QrCode.Replace("data:image/png;base64,", "");
            Assert.IsTrue(base64Part.Length > 100, "Generated Base64 QR code should be long enough to contain image data.");
        }
    }
}
