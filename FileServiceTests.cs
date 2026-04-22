using System;
using System.IO;
using Microsoft.AspNetCore.Http;
using Moq;
using Xunit;
using GLMS.Services;
using System.Threading.Tasks;

namespace GLMS.Tests
{
    public class BusinessLogicTests
    {
        [Fact]
        public void FileService_UploadPdf_ThrowsException_IfFileNotPdf()
        {
            // Arrange
            var fileService = new FileService();
            var mockFile = new Mock<IFormFile>();
            mockFile.Setup(f => f.FileName).Returns("document.docx");

            // Act & Assert
            var exception = Assert.Throws<Exception>(() => fileService.UploadPdf(mockFile.Object, "dummyPath"));
            Assert.Equal("Only PDF files allowed", exception.Message);
        }

        [Fact]
        public void FileService_UploadPdf_ThrowsException_IfFileIsNull()
        {
            // Arrange
            var fileService = new FileService();

            // Act & Assert
            var exception = Assert.Throws<Exception>(() => fileService.UploadPdf(null, "dummyPath"));
            Assert.Equal("Only PDF files allowed", exception.Message);
        }
    }
}
