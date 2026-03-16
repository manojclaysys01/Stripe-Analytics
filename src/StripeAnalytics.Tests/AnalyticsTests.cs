using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Moq;
using StripeAnalytics.Application.Services;
using StripeAnalytics.Domain.Entities;
using StripeAnalytics.Domain.Interfaces;
using Xunit;

namespace StripeAnalytics.Tests
{
    public class AnalyticsTests
    {
        [Fact]
        public async Task CalculateDailyMetricsAsync_CalculatesCorrectMRR()
        {
            // Arrange
            var subRepoMock = new Mock<IRepository<Subscription>>();
            var invoiceRepoMock = new Mock<IRepository<Invoice>>();
            var analyticsRepoMock = new Mock<IRepository<AnalyticsDaily>>();
            var unitOfWorkMock = new Mock<IUnitOfWork>();

            var orgId = Guid.NewGuid();
            var date = DateTime.UtcNow.Date;

            var subscriptions = new List<Subscription>
            {
                new Subscription 
                { 
                    Customer = new StripeCustomer { OrganizationId = orgId },
                    Status = "active",
                    Price = new StripePrice { UnitAmount = 1000, RecurringInterval = "month" } // $10/mo
                },
                new Subscription 
                { 
                    Customer = new StripeCustomer { OrganizationId = orgId },
                    Status = "active",
                    Price = new StripePrice { UnitAmount = 12000, RecurringInterval = "year" } // $120/yr -> $10/mo
                }
            };

            subRepoMock.Setup(r => r.FindAsync(It.IsAny<Expression<Func<Subscription, bool>>>()))
                .ReturnsAsync(subscriptions);
            
            invoiceRepoMock.Setup(r => r.FindAsync(It.IsAny<Expression<Func<Invoice, bool>>>()))
                .ReturnsAsync(new List<Invoice>());

            analyticsRepoMock.Setup(r => r.FindAsync(It.IsAny<Expression<Func<AnalyticsDaily, bool>>>()))
                .ReturnsAsync(new List<AnalyticsDaily>());

            var service = new AnalyticsMetricsService(
                subRepoMock.Object,
                invoiceRepoMock.Object,
                analyticsRepoMock.Object,
                unitOfWorkMock.Object);

            // Act
            await service.CalculateDailyMetricsAsync(orgId, date);

            // Assert
            analyticsRepoMock.Verify(r => r.AddAsync(It.Is<AnalyticsDaily>(a => 
                a.MRR == 2000 && // 1000 + (12000 / 12)
                a.ARR == 24000
            )), Times.Once);
        }
    }
}
