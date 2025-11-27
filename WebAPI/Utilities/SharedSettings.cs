using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebAPI.Utilities
{
    public class SharedSettings
    {
        public static string Attachmentspath { get; set; }
        public static string JwtExpireDays { get; set; }
        public static string Secret { get; set; }
        public static string EnResourcesPath { get; set; }
        public static string ArResourcesPath { get; set; }
    }
}
