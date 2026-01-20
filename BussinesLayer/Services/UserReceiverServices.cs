using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BussinesLayer.Contrect;
using DataACessing.GenericRepo;
using Domain.Models;
using AutoMapper; // Add this using directive for AutoMapper
using BussinesLayer.Dto;
using DataACessing.GenericReposirtyClasses;

namespace BussinesLayer.Services
{
    // Assuming the Entity Model is TbUserReceiver
    public interface IUserReceiver : IGenericBl<TbUserReceiver, DtoUserReceiver>
    {
    }
    public class UserReceiverServices : BaseService<TbUserReceiver, DtoUserReceiver>, IUserReceiver
    {
        
        public UserReceiverServices(IUnitOfWork unitOfWork, IMapper mapper, IUserService service) : base(unitOfWork, mapper, service) { }
    }
}