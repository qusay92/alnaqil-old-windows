using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Models;

namespace WebAPI.Extensions
{
    public static class DbInitializer
    {
        public static void Initialize(AmdDBContext _dbContext)
        {
            if (!_dbContext.Lookups.Any())
            {
                SeedLookups(_dbContext);
            }
        }

        public static void SeedLookups(AmdDBContext _dbContext)
        {
            if (!_dbContext.Lookups.Any())
            {
                var countries = new List<Lookup>
                {
                    new Lookup { Name = "Brand", Code = "bd" },
                    new Lookup { Name = "LoadPort", Code = "lp" },
                    new Lookup { Name = "Auction", Code = "ac" },
                    new Lookup { Name = "City", Code = "cy" },
                    new Lookup { Name = "Destination", Code = "dt" },
                    new Lookup { Name = "Shipping Company", Code = "sc" },
                    new Lookup { Name = "Buy Account", Code = "ba" },
                };

                _dbContext.AddRange(countries);
                _dbContext.SaveChanges();

            }
        }
    }
}
