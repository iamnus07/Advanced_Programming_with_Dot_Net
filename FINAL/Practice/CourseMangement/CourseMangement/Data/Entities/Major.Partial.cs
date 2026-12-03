namespace DepartmentMangement.Data.Entities
{
    public partial class Major
    {
        public decimal PerCreditFee
        {
            get
            {
                return this.TotalTuitionFee / this.TotalCredit;



            }
        }
    }
}
