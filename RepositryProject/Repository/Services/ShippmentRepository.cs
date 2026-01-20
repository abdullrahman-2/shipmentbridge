using System;
using Domain.Models;
using DataACessing;

namespace RepositryProject.Repository.Services
{
    public class ShippmentRepository : IShippmentRepository
    {
        private readonly ShippingContext ShippingContext;

        public ShippmentRepository(ShippingContext ShippingContext)
        {
            this.ShippingContext = ShippingContext;
        }

        public async Task<IEnumerable<TbShippment>> GetShippments()
        {
            return await ShippingContext.TbShippments.ToListAsync();
        }

        public async Task<TbShippment> GetShippment(int ShippmentId)
        {
            return await ShippingContext.TbShippments
                .FirstOrDefaultAsync(e => e.ShippmentId == ShippmentId);
        }

        public async Task<TbShippment> AddShippment(TbShippment Shippment)
        {
            var result = await ShippingContext.TbShippments.AddAsync(Shippment);
            await ShippingContext.SaveChangesAsync();
            return result.Entity;
        }

        public async Task<TbShippment> UpdateShippment(TbShippment Shippment)
        {
            var result = await ShippingContext.TbShippments
                .FirstOrDefaultAsync(e => e.ShippmentId == Shippment.ShippmentId);

            if (result != null)
            {
                result.FirstName = Shippment.TrackingNumber;
                result.LastName = Shippment.PaymentMethod;
                result.Email = Shippment.PackageValue;
                result.DateOfBrith = Shippment.Height;
                result.Gender = Shippment.UpdatedDate;
              

                await ShippingContext.SaveChangesAsync();

                return result;
            }

            return null;
        }

        public async void DeleteShippment(int ShippmentId)
        {
            var result = await ShippingContext.TbShippments
                .FirstOrDefaultAsync(e => e.ShippmentId == ShippmentId);
            if (result != null)
            {
                ShippingContext.TbShippments.Remove(result);
                await ShippingContext.SaveChangesAsync();
            }
        }
    }
}
