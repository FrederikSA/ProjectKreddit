using System;
using System.Collections.Generic;
using Shared.Model;
using Microsoft.EntityFrameworkCore;

namespace Data
{
    public class PostContext : DbContext
    {
        public DbSet<Post> Posts => Set<Post>();
        public DbSet<Comment> Comments => Set<Comment>();

        public PostContext(DbContextOptions<PostContext> options)
            : base(options)
        {
        }
    }
}