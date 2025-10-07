using System.Text;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Shithead.Shared.Services;

namespace Shithead.Server.Tests
{
    [TestClass]
    public class ImageInputTests
    {
        private readonly IImageInputService _imageService;

        public ImageInputTests()
        {
            _imageService = new ImageInputService();
        }

        [TestMethod]
        public async Task CompressToBase64_ShouldReturnValidBase64Image()
        {
            // Arrange
            var mockFile = CreateMockFile("test.jpg", "image/jpeg", 1024 * 1024); // 1MB file
            var eventArgs = new InputFileChangeEventArgs([mockFile.Object]);

            // Act
            var result = await _imageService.CompressToBase64(eventArgs);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(string.IsNullOrEmpty(result.Error), "Error message should be null for valid images.");
            Assert.IsTrue(result.Base64.StartsWith("data:image/jpeg;base64,"), "Base64 string should be correctly formatted.");
        }

        [TestMethod]
        public async Task CompressToBase64_ShouldReturnError_WhenFileSizeExceedsLimit()
        {
            // Arrange
            var mockFile = CreateMockFile("large.jpg", "image/jpeg", 12 * 1024 * 1024); // 12MB file
            var eventArgs = new InputFileChangeEventArgs([mockFile.Object]);

            // Act
            var result = await _imageService.CompressToBase64(eventArgs);

            // Assert
            Assert.IsFalse(string.IsNullOrEmpty(result.Error), "Exceeding file size should not be compressed.");
        }

        [TestMethod]
        public async Task CompressToBase64_ShouldReturnError_WhenFileTypeIsInvalid()
        {
            // Arrange
            var mockFile = CreateMockFile("document.pdf", "application/pdf", 1024 * 1024);
            var eventArgs = new InputFileChangeEventArgs([mockFile.Object]);

            // Act
            var result = await _imageService.CompressToBase64(eventArgs);

            // Assert
            Assert.IsFalse(string.IsNullOrEmpty(result.Error), "Invalid file type should not be compressed.");
        }

        [TestMethod]
        public async Task CompressToBase64_ShouldReturnError_WhenStreamFails()
        {
            // Arrange
            var mockFile = new Mock<IBrowserFile>();
            mockFile.Setup(f => f.Name).Returns("corrupt.jpg");
            mockFile.Setup(f => f.ContentType).Returns("image/jpeg");
            mockFile.Setup(f => f.Size).Returns(1024 * 1024);
            mockFile.Setup(f => f.OpenReadStream(It.IsAny<long>(), It.IsAny<CancellationToken>()))
                    .Throws(new Exception("Stream error"));

            var eventArgs = new InputFileChangeEventArgs([mockFile.Object]);

            // Act
            var result = await _imageService.CompressToBase64(eventArgs);

            // Assert
            Assert.IsNotNull(result.Error, "Stream exception should return a error.");
        }

        private Mock<IBrowserFile> CreateMockFile(string name, string contentType, long size)
        {
            var mockFile = new Mock<IBrowserFile>();
            mockFile.Setup(f => f.Name).Returns(name);
            mockFile.Setup(f => f.ContentType).Returns(contentType);
            mockFile.Setup(f => f.Size).Returns(size);

            var fakeContent = Encoding.UTF8.GetBytes("Fake image data");
            var fakeStream = new MemoryStream(fakeContent);

            mockFile.Setup(f => f.OpenReadStream(It.IsAny<long>(), It.IsAny<CancellationToken>()))
                    .Returns(() => fakeStream);

            return mockFile;
        }
    }
}
