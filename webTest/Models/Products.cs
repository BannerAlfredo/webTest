using System.ComponentModel.DataAnnotations;

namespace webTest.Models
{
    public class Products
    {
        [Display(Name = "ID Product")]  public int       codigo { get; set; }
        [Display(Name = "Name")]        public string?   nombre { get; set; }
        [Display(Name = "Quantity")]    public string?   medida { get; set; }
        [Display(Name = "Price")]       public Decimal   precio { get; set; }
        [Display(Name = "Stock")]       public int       cantidad { get; set; }
        [Display (Name = "ID Category")] public int      codCategoria {  get; set; }



    }
}
