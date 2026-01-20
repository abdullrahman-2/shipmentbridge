namespace RepositryProject.Repository;
using Domain.Models;


    public interface IShippmentRepository
    {
        Task<IEnumerable<TbShippment>> GetShippments();
        Task<TbShippment> GetShippment(int TbShippmentId);
        Task<TbShippment> AddShippment(TbShippment TbShippment);
        Task<TbShippment> UpdateShippment(TbShippment TbShippment);
        void DeleteShippment(int TbShippmentId);
    }

