using Microsoft.AspNetCore.Mvc;
using WingtipToys.Core.DTOs;
using WingtipToys.Core.Entities;
using WingtipToys.Core.Interfaces;

namespace WingtipToys.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CartController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CartController(IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor)
    {
        _unitOfWork = unitOfWork;
        _httpContextAccessor = httpContextAccessor;
    }

    // GET: api/cart
    [HttpGet]
    public async Task<ActionResult<CartDto>> GetCart()
    {
        var cartId = GetCartId();
        var cartItems = await _unitOfWork.Cart.GetCartItemsByCartIdAsync(cartId);

        var cartDto = new CartDto
        {
            CartId = cartId,
            Items = cartItems.Select(item => new CartItemDto
            {
                ItemId = item.ItemId,
                CartId = item.CartId,
                ProductId = item.ProductId,
                ProductName = item.Product?.ProductName ?? string.Empty,
                ImagePath = item.Product?.ImagePath,
                UnitPrice = item.Product?.UnitPrice,
                Quantity = item.Quantity
            }).ToList()
        };

        return Ok(cartDto);
    }

    // POST: api/cart
    [HttpPost]
    public async Task<ActionResult<CartDto>> AddToCart(AddToCartDto dto)
    {
        var cartId = GetCartId();
        var product = await _unitOfWork.Products.GetByIdAsync(dto.ProductId);

        if (product == null)
            return NotFound(new { message = "Product not found" });

        var existingItem = await _unitOfWork.Cart.GetCartItemAsync(cartId, dto.ProductId);

        if (existingItem != null)
        {
            existingItem.Quantity += dto.Quantity;
            _unitOfWork.Cart.Update(existingItem);
        }
        else
        {
            var cartItem = new CartItem
            {
                ItemId = Guid.NewGuid().ToString(),
                CartId = cartId,
                ProductId = dto.ProductId,
                Quantity = dto.Quantity,
                DateCreated = DateTime.UtcNow
            };

            await _unitOfWork.Cart.AddAsync(cartItem);
        }

        await _unitOfWork.SaveChangesAsync();

        // Return updated cart
        return await GetCart();
    }

    // PUT: api/cart/{itemId}
    [HttpPut("{itemId}")]
    public async Task<ActionResult<CartDto>> UpdateCartItem(string itemId, UpdateCartItemDto dto)
    {
        var cartId = GetCartId();
        var cartItems = await _unitOfWork.Cart.GetCartItemsByCartIdAsync(cartId);
        var cartItem = cartItems.FirstOrDefault(i => i.ItemId == itemId);

        if (cartItem == null)
            return NotFound(new { message = "Cart item not found" });

        if (dto.Quantity <= 0)
        {
            _unitOfWork.Cart.Remove(cartItem);
        }
        else
        {
            cartItem.Quantity = dto.Quantity;
            _unitOfWork.Cart.Update(cartItem);
        }

        await _unitOfWork.SaveChangesAsync();

        // Return updated cart
        return await GetCart();
    }

    // DELETE: api/cart/{itemId}
    [HttpDelete("{itemId}")]
    public async Task<ActionResult<CartDto>> RemoveFromCart(string itemId)
    {
        var cartId = GetCartId();
        var cartItems = await _unitOfWork.Cart.GetCartItemsByCartIdAsync(cartId);
        var cartItem = cartItems.FirstOrDefault(i => i.ItemId == itemId);

        if (cartItem == null)
            return NotFound(new { message = "Cart item not found" });

        _unitOfWork.Cart.Remove(cartItem);
        await _unitOfWork.SaveChangesAsync();

        // Return updated cart
        return await GetCart();
    }

    // DELETE: api/cart
    [HttpDelete]
    public async Task<IActionResult> ClearCart()
    {
        var cartId = GetCartId();
        await _unitOfWork.Cart.ClearCartAsync(cartId);
        await _unitOfWork.SaveChangesAsync();

        return NoContent();
    }

    private string GetCartId()
    {
        var httpContext = _httpContextAccessor.HttpContext
            ?? throw new InvalidOperationException("HttpContext is not available");

        // Try to get cart ID from session
        var cartId = httpContext.Session.GetString("CartId");

        if (string.IsNullOrEmpty(cartId))
        {
            // Check if user is authenticated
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
