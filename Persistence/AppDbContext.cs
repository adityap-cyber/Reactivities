using Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence
{
    public class AppDbContext(DbContextOptions options) : DbContext(options)
    {
        //to map our domain activities and dodb operation we need to have DbSet of activities
        public DbSet<Activity> Activities { get; set; }
    }
}
