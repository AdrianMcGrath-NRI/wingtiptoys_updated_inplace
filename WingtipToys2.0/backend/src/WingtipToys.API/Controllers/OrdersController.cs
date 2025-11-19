using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WingtipToys.Core.DTOs;
using WingtipToys.Core.Entities;
using WingtipToys.Core.Interfaces;

namespace WingtipToys.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OrdersController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public OrdersController(IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor)
    {
        _unitOfWork = unitOfWork;
        _httpContextAccessor = httpContextAccessor;
    }

    // GET: api/orders
    [Authorize]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<OrderDto>>> GetOrders()
    {
        var username = User.Identity?.Name;
        if (string.IsNullOrEmpty(username))
            return Unauthorized();

        var orders = await _unitOfWork.Orders.GetOrdersByUsernameAsync(username);
        var orderDtos = orders.Select(MapToDto);

        return Ok(orderDtos);
    }

    // GET: api/orders/5
    [Authorize]
    [HttpGet("{id}")]
    public async Task<ActionResult<OrderDto>> GetOrder(int id)
    {
        var order = await _unitOfWork.Orders.GetOrderWithDetailsAsync(id);

        if (order == null)
            return NotFound();

        // Verify the order belongs to the current user (unless admin)
        var username = User.Identity?.Name;
        if (order.Username != username && !User.IsInRole("Admin"))
            return Forbid();

        return Ok(MapToDto(order));
    }

    // POST: api/orders
    [Authorize]
    [HttpPost]
    public async Task<ActionResult<OrderDto>> CreateOrder(CreateOrderDto orderDto)
    {
        var username = User.Identity?.Name;
        if (string.IsNullOrEmpty(username))
            return Unauthorized();

        var cartId = GetCartId();
        var cartItems = await _unitOfWork.Cart.GetCartItemsByCartIdAsync(cartId);

        if (!cartItems.Any())
            return BadRequest(new { message = "Cart is empty" });

        // Create order
        var order = new Order
        {
            OrderDate = DateTime.UtcNow,
            Username = username,
            FirstName = orderDto.FirstName,
            LastName = orderDto.LastName,
            Address = orderDto.Address,
            City = orderDto.City,
            State = orderDto.State,
            PostalCode = orderDto.PostalCode,
            Country = orderDto.Country,
            Phone = orderDto.Phone,
            Email = orderDto.Email,
            Total = (decimal)cartItems.Sum(i => (i.Product?.UnitPrice ?? 0) * i.Quantity)
        };

        await _unitOfWork.Orders.AddAsync(order);
        await _unitOfWork.SaveChangesAsync();

        // Create order details
        var orderDetails = cartItems.Select(item => new OrderDetail
        {
            OrderId = order.OrderId,
            ProductId = item.ProductId,
            Quantity = item.Quantity,
            UnitPrice = item.Product?.UnitPrice
        }).ToList();

        foreach (var detail in orderDetails)
        {
            await _unitOfWork.OrderDetails.AddAsync(detail);
        }

        // Clear cart
        await _unitOfWork.Cart.ClearCartAsync(cartId);
        await _unitOfWork.SaveChangesAsync();

        // Return order with details
        var createdOrder = await _unitOfWork.Orders.GetOrderWithDetailsAsync(order.OrderId);
        return CreatedAtAction(nameof(GetOrder), new { id = order.OrderId }, MapToDto(createdOrder!));
    }

    // PUT: api/orders/5/ship
    [Authorize(Roles = "Admin")]
    [HttpPut("{id}/ship")]
    public async Task<IActionResult> MarkAsShipped(int id)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(id);

        if (order == null)
            return NotFound();

        order.HasBeenShipped = true;
        _unitOfWork.Orders.Update(order);
        await _unitOfWork.SaveChangesAsync();

        return NoContent();
    }

    private static OrderDto MapToDto(Order order)
    {
        return new OrderDto
        {
            OrderId = order.OrderId,
            OrderDate = order.OrderDate,
            Username = order.Username,
            FirstName = order.FirstName,
            LastName = order.LastName,
            Address = order.Address,
            City = order.City,
            State = order.State,
            PostalCode = order.PostalCode,
            Country = order.Country,
            Phone = order.Phone,
            Email = order.Email,
            Total = order.Total,
            PaymentTransactionId = order.PaymentTransactionId,
            HasBeenShipped = order.HasBeenShipped,
            OrderDetails = order.OrderDetails.Select(od => new OrderDetailDto
            {
                OrderDetailId = od.OrderDetailId,
                ProductId = od.ProductId,
                ProductName = od.Product?.ProductName ?? string.Empty,
                Quantity = od.Quantity,
                UnitPrice = od.UnitPrice
            }).ToList()
        };
    }

    private string GetCartId()
    {
        var httpContext = _httpContextAccessor.HttpContext
            ?? throw new InvalidOperationException("HttpContext is not available");

        var cartId = httpContext.Session.GetString("CartId");

        if (string.IsNullOrEmpty(cartId))
        {
            if (httpContext.User.Identity?.IsAuthenticated == true)
            {
                cartId = httpContext.User.Identity.Name ?? Guid.NewGuid().ToString();
            }
            else
            {
                cartId = Guid.NewGuid().ToString();
            }

            httpContext.Session.SetString("CartId", cartId);
        }

        return cartId;
    }
}
