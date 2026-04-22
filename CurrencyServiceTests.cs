using System;
using Xunit;
using GLMS.Services;
using Moq;
using System.Net.Http;
using Microsoft.Extensions.Configuration;

namespace GLMS.Tests
{
    public class CurrencyServiceTests
    {
        [Theory]
        [InlineData(100.00, 18.50, 1850.00)]
        [InlineData(50.50, 15.00, 757.50)]
        [InlineData(10.00, 18.1234, 181.23)]
        [InlineData(0, 18.50, 0)]
        public void CalculateZarFromUsd_CalculatesCorrectly(decimal usdAmount, decimal rate, decimal expectedZar)
        {
            // Arrange
            var mockHttp = new Mock<HttpMessageHandler>();
            var httpClient = new HttpClient(mockHttp.Object);
            var mockConfig = new Mock<IConfiguration>();

            var currencyService = new CurrencyService(httpClient, mockConfig.Object);

            // Act
            var result = currencyService.CalculateZarFromUsd(usdAmount, rate);

            // Assert
            Assert.Equal(expectedZar, result);
        }
    }
}
