using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using BussinesLayer.Contrect;
using DataACessing.GenericRepo;
using Domain.Models;
using BussinesLayer.Dto;

namespace BussinesLayer.Services
{
    public interface IPaymentMethod : IGenericBl<TbPaymentMethod,DtoPaymentMethod>
    {
    }
    public class PaymentMethodServices : BaseService<TbPaymentMethod, DtoPaymentMethod>
    {
        public PaymentMethodServices(ITableGeneric<TbPaymentMethod> repo, IMapper mapper, IUserService service) : base(repo, mapper, service) { }
    }
}
