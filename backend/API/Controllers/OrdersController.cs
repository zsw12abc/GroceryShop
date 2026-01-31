using Microsoft.AspNetCore.Mvc;
using TianJi.Application.Commands;
using MediatR;

namespace TianJi.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(IMediator mediator, ILogger<OrdersController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// 创建订单并计算最优包装方案
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request)
    {
        try
        {
            var command = new CreateOrderCommand
            {
                Items = request.Items.Select(item => new OrderItemDto
                {
                    ProductCode = item.ProductCode,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice
                }).ToList()
            };

            var result = await _mediator.Send(command);

            if (result.IsSuccess)
            {
                return Ok(new
                {
                    OrderId = result.OrderId,
                    PackageAllocations = result.PackageAllocations,
                    TotalAmount = result.TotalAmount,
                    Message = "订单创建成功"
                });
            }
            else
            {
                return BadRequest(new
                {
                    Error = result.ErrorMessage
                });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "创建订单时发生错误");
            return StatusCode(500, new { Error = "服务器内部错误" });
        }
    }
}

/// <summary>
/// Create order request DTO
/// </summary>
public record CreateOrderRequest
{
    public required List<OrderItemRequest> Items { get; init; }
}

/// <summary>
/// Order item request DTO
/// </summary>
public record OrderItemRequest
{
    public required string ProductCode { get; init; }
    public required int Quantity { get; init; }
    public required decimal UnitPrice { get; init; }
}