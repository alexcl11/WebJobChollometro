using Microsoft.EntityFrameworkCore;
using MvcNetCoreChollometro.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MvcNetCoreChollometro.Data
{
    public class ChollometroContext: DbContext
    {
        public ChollometroContext(DbContextOptions<ChollometroContext> options): base(options) { }
        public DbSet<Chollo> Chollos { get; set; }
    }
}
