namespace ASSET_MANAGEMENT.Domain.Models
{
    public class DepreciationMethod
    {
        public string MethodName { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public string UpdatedBy { get; set; } = string.Empty;
    }
}
