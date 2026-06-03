using APIGroove.DataBaseContext;
using APIGroove.Interfaces;
using APIGroove.Model;
using APIGroove.Requests;
using Microsoft.EntityFrameworkCore;
using System;

namespace APIGroove.Service
{
    public class CartService : ICartService
    {
        private readonly ApplicationDbContext _context;

        public CartService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> AddToCartAsync(AddToCartDto dto)
        {
            var user = await _context.Users.FindAsync(dto.UserId);
            var abonement = await _context.Abonements.FindAsync(dto.AbonementId);
            if (user == null || abonement == null) return false;

            var existingItem = await _context.CartItems
                .FirstOrDefaultAsync(c => c.UserId == dto.UserId && c.AbonementId == dto.AbonementId);

            if (existingItem != null)
            {
                existingItem.Quantity += 1; // просто увеличиваем количество
            }
            else
            {
                _context.CartItems.Add(new CartItem
                {
                    UserId = dto.UserId,
                    AbonementId = dto.AbonementId,
                    Quantity = 1
                });
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RemoveFromCartAsync(AddToCartDto dto)
        {
            var item = await _context.CartItems.FirstOrDefaultAsync(c => c.UserId == dto.UserId && c.AbonementId == dto.AbonementId);
            if (item == null) return false;

            if (item.Quantity > 1)
            {
                item.Quantity -= 1;
            }
            else
            {
                _context.CartItems.Remove(item);
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<CartDto?> GetCartAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return null;

            var items = await _context.CartItems
                .Where(c => c.UserId == userId)
                .Include(c => c.Abonement)
                .ToListAsync();

            var cartItems = items.Select(i => new CartItemDto
            {
                AbonementId = i.AbonementId,
                AbonementName = i.Abonement.Name_abonement,
                Price = i.Abonement.Price,
                Quantity = i.Quantity,
                LineTotal = i.Abonement.Price * i.Quantity
            }).ToList();

            return new CartDto
            {
                Name = user.Name_user,
                Surname = user.Familia_user,
                Email = user.Email,
                Phone = user.Phone,
                Items = cartItems,
                Total = cartItems.Sum(i => i.LineTotal)
            };
        }
    }
}
