using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using GioNextB2C.Db.Entities.Concrete;
using GioNextB2C.Web.Dtos;

namespace GioNextB2C.Web.Helpers
{
    public class AutoMapperProfiles : Profile
    {
        public AutoMapperProfiles()
        {
            CreateMap<Products, ProductForListDtos>();
        }
    }
}
