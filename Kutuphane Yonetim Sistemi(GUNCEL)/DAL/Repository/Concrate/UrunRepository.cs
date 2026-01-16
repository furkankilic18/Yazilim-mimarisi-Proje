using DAL.Repository.Abstract;
using Microsoft.EntityFrameworkCore;
using Model.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Repository.Concrate
{
    public class UyeRepository : JenerikRepo<Uye>, IUyeRepository
    {
        public UyeRepository(DbContext context) : base(context) { }
    }
}
