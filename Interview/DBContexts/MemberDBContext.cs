using Interview.Entities;
using Microsoft.EntityFrameworkCore;

namespace Interview.DBContext;

public class MemberDBContext : DbContext
{
    public MemberDBContext(DbContextOptions<MemberDBContext> options)
          : base(options)
    {
    }

    public DbSet<Member> Members { get; set; }
    }
