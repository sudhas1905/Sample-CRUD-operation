using static WebApplicationCred.AddDbcontext.Addcontext;
using System.Collections.Generic;
using WebApplicationCred.Models;
using Microsoft.EntityFrameworkCore;

namespace WebApplicationCred.AddDbcontext
{
        public class Addcontext : DbContext
        {
            public Addcontext(DbContextOptions<Addcontext> options) : base(options) { }

            public DbSet<Setfield> Details_table { get; set; }
        }
    
}

