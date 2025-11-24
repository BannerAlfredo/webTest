using System.ComponentModel.DataAnnotations;

namespace webTest.Models
{
    public class Category
    {

        [Display (Name = "ID Category")]       public int codCategoria { get; set; }
        [Display (Name = "Name Category")]     public string? nombreCategoria { get; set; }
    }
}
