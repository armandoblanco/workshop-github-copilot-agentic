using Contoso.Maintenance.Api.Models;
using Contoso.Maintenance.Api.Services;

namespace Contoso.Maintenance.Api.Tests;

public class WorkOrderServiceTests
{
    [Fact]
    public void Create_WithValidRequest_ReturnsOpenWorkOrder()
    {
        var (service, _) = TestFactory.CreateService();

        var result = service.Create(TestFactory.ValidRequest());

        Assert.True(result.IsSuccess);
        Assert.Equal(WorkOrderStatus.Open, result.Value!.Status);
        Assert.Equal(TestFactory.Now, result.Value.CreatedAt);
    }

    [Fact]
    public void Create_WithEmptyTitle_ReturnsValidationError()
    {
        var (service, _) = TestFactory.CreateService();
        var request = TestFactory.ValidRequest() with { Title = "   " };

        var result = service.Create(request);

        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorKind.Validation, result.Error);
    }

    [Fact]
    public void Create_WithUnknownEquipment_ReturnsNotFound()
    {
        var (service, _) = TestFactory.CreateService();
        var request = TestFactory.ValidRequest() with { EquipmentId = "XXX-999" };

        var result = service.Create(request);

        Assert.Equal(ErrorKind.NotFound, result.Error);
    }

    [Fact]
    public void ChangeStatus_FromOpenToInProgress_Succeeds()
    {
        var (service, _) = TestFactory.CreateService();
        var created = service.Create(TestFactory.ValidRequest()).Value!;

        var result = service.ChangeStatus(created.Id, WorkOrderStatus.InProgress);

        Assert.True(result.IsSuccess);
        Assert.Equal(WorkOrderStatus.InProgress, result.Value!.Status);
    }

    [Fact]
    public void ChangeStatus_ToClosed_SetsClosedAt()
    {
        var (service, _) = TestFactory.CreateService();
        var created = service.Create(TestFactory.ValidRequest()).Value!;

        var result = service.ChangeStatus(created.Id, WorkOrderStatus.Closed);

        Assert.True(result.IsSuccess);
        Assert.Equal(TestFactory.Now, result.Value!.ClosedAt);
    }

    [Fact]
    public void ChangeStatus_UnknownWorkOrder_ReturnsNotFound()
    {
        var (service, _) = TestFactory.CreateService();

        var result = service.ChangeStatus(999, WorkOrderStatus.Closed);

        Assert.Equal(ErrorKind.NotFound, result.Error);
    }
}
