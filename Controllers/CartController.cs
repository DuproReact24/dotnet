using Microsoft.AspNetCore.Mvc;
using ClothingStore.Api.Models;

using Microsoft.EntityFrameworkCore;
namespace CartStore.Api.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class CartController : ControllerBase
    {
        private readonly ClothingstoreContext _context;
        public CartController(ClothingstoreContext context)
        {
            _context = context;
        }
   
       

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetCartUs(int userId)
        {
            // Lấy danh sách cart của user theo UserId
            var carts = await _context.Carts
                                      .Where(c => c.UserId == userId)
                                      .ToListAsync();

            if (carts == null || !carts.Any())
                return NotFound("User has no cart items.");

            return Ok(carts);
        }
            [HttpPost]
    public async Task<IActionResult> AddToCart([FromBody] Cart cart)
    {
        // Kiểm tra nếu user đã có item này trong cart thì tăng số lượng
        var existing = await _context.Carts
                                     .FirstOrDefaultAsync(c => c.UserId == cart.UserId && c.Name == cart.Name);
        if (existing != null)
        {
            existing.Amount += cart.Amount;
            await _context.SaveChangesAsync();
            return Ok(existing);
        }

        _context.Carts.Add(cart);
        await _context.SaveChangesAsync();
        return Ok(cart);
    }

    // Cập nhật cart (giảm số lượng)
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCart(int id, [FromBody] int reduceAmount)
    {
        var cart = await _context.Carts.FindAsync(id);
        if (cart == null)
            return NotFound();

        cart.Amount -= reduceAmount;

        if (cart.Amount <= 0)
        {
            _context.Carts.Remove(cart);
        }

        await _context.SaveChangesAsync();
        return Ok(cart);
    }

    // Xóa cart item
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCart(int id)
    {
        var cart = await _context.Carts.FindAsync(id);
        if (cart == null)
            return NotFound();

        _context.Carts.Remove(cart);
        await _context.SaveChangesAsync();
        return Ok();
    }



    }
}