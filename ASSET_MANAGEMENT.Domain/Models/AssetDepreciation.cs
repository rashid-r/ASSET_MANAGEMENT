using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASSET_MANAGEMENT.Domain.Models
{
    public class AssetDepreciation
    {
        public int PurchaseId { get; set; }
        public int AssetId { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public decimal DepreciationPercent { get; set; }
        public decimal DepreciationAmount { get; set; }
        public decimal BookValueAfter { get; set; }
        public DateTime PostedDate { get; set; }
    }
}
