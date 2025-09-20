namespace Demo.Presentation.ViewModels
{
    public class DepartmentEditViewModel
    {
      
        public string Code { get; set; } = String.Empty; 
        public string Name { get; set; } = String.Empty;
        public string? Description { get; set; }

        public DateOnly CreatedOn { get; set; }
    }
}
