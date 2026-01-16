using DAL.Repository.Abstract;
using Microsoft.EntityFrameworkCore;
using Model.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Repository.Concrate
{
    public class YazarRepository : JenerikRepo<Yazar>, IYazarRepository
    {
        public YazarRepository(DbContext context) : base(context) { }
    }
}
