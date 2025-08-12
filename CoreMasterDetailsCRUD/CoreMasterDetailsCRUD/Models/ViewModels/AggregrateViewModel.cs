namespace CoreMasterDetailsCRUD.Models.ViewModels
{
    public class AggregrateViewModel
    {
        public decimal MinValue { get; set; }
        public decimal MaxValue { get; set; }
        public decimal SumValue { get; set; }
        public decimal AvgValue { get; set; }
        public ICollection<GroupByViewModel> GroupByResult { get; set; }
    }
    public class GroupByViewModel
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public int Count { get; set; }
        public decimal MinValue { get; set; }
        public decimal MaxValue { get; set; }
        public decimal SumValue { get; set; }
        public decimal AvgValue { get; set; }
    }
}
