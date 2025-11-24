using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using System.Security.Cryptography.Xml;
using webTest.Models;

namespace webTest.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IConfiguration _configuration;

        public ProductsController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpGet]
        public IActionResult Submit(string id = "", string nombre = "")
        {
            ViewBag.id = id;
            ViewBag.nombre = nombre;
            return View();
        }

        IEnumerable<Products> GetProducts() { 
            List<Products> temporal = new List<Products>();
            using (SqlConnection cn = new SqlConnection(_configuration["ConnectionStrings:sql"]))
            { 
                cn.Open();
                SqlCommand cmd = new SqlCommand("EXEC SP_View_all_Products", cn);
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read()) {
                    temporal.Add(new Products()
                    {
                        codigo           = dr.GetInt32(0),
                        nombre           = dr.GetString(1),
                        medida           = dr.GetString(2),
                        precio           = dr.GetDecimal(3),
                        cantidad         = dr.GetInt16(4),
                        codCategoria     = dr.GetInt32(5)
                    });
                }
                dr.Close();
            }
            return temporal;
        }

        IEnumerable<Products> GetProductsFilter(string filter)
        {
            List<Products> temporal = new List<Products>();
            using (SqlConnection cn = new SqlConnection(_configuration["ConnectionStrings:sql"]))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("SP_View_all_Products_for_Name", cn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@nombre", filter);
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    temporal.Add(new Products()
                    {
                        codigo = dr.GetInt32(0),
                        nombre = dr.GetString(1),
                        medida = dr.GetString(2),
                        precio = dr.GetDecimal(3),
                        cantidad = dr.GetInt16(4),
                        codCategoria = dr.GetInt32(5)
                    });
                }
                dr.Close();
            }
            return temporal;
        }

        IEnumerable<Category> GetCategories()
        {
            List<Category> temporal = new List<Category>();
            using (SqlConnection cn = new SqlConnection(_configuration["ConnectionStrings:sql"]))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("EXEC SP_View_all_Categories", cn);
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    temporal.Add(new Category()
                    {
                        codCategoria = dr.GetInt32(0),
                        nombreCategoria = dr.GetString(1)
                    });
                }
                dr.Close();
            }
            return temporal;
        }

        string mergeProduct(Products product)
        {
            string mensaje = "";
            using (SqlConnection cn = new SqlConnection(_configuration["ConnectionStrings:sql"]))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("SP_Merge_Product", cn);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@codigo", product.codigo);
                    cmd.Parameters.AddWithValue("@nombre", product.nombre);
                    cmd.Parameters.AddWithValue("@medida", product.medida);
                    cmd.Parameters.AddWithValue("@precio", product.precio);
                    cmd.Parameters.AddWithValue("@cantidad", product.cantidad);
                    cmd.Parameters.AddWithValue("@codCategoria", product.codCategoria);
                    cn.Open();
                    int i = cmd.ExecuteNonQuery();
                    mensaje = $"Se ha insertado {i} Product";

                }
                catch (SqlException ex)
                {
                    mensaje += ex.Message;
                }
                finally
                {
                    cn.Close();
                }
            }
            return mensaje;
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.categorias = new SelectList(GetCategories(), "codCategoria", "nombreCategoria");
            return View(await Task.Run(() => new Products() ));
        }

        [HttpPost]
        public async Task<IActionResult> Create(Products products)
        {
            if (!ModelState.IsValid) 
            {
            
                ViewBag.categorias = new SelectList(GetCategories(), "codCategoria", "nombreCategoria", products.codCategoria);
                return View(await Task.Run(() => products));
            }

            ViewBag.mensaje = mergeProduct(products);
            ViewBag.categorias = new SelectList(GetCategories(), "codCategoria", "nombreCategoria", products.codCategoria);
            return View(await Task.Run(() => products));
        }

        Products buscarProduct(int id)
        {
            return GetProducts().Where(p => p.codigo == id).FirstOrDefault();
        }

        public async Task<IActionResult> Edit(int? id = null)
        {
            if(id == null)
            {
                return RedirectToAction("Index");
            }

            Products product = buscarProduct(id.Value);
            ViewBag.categorias = new SelectList(GetCategories(), "codCategoria", "nombreCategoria", product.codCategoria);
            return View(await Task.Run(() => product));
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Products product)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.categorias = new SelectList(GetCategories(), "codCategoria", "nombreCategoria", product.codCategoria);
            }

            ViewBag.mensaje = mergeProduct(product);
            ViewBag.categorias = new SelectList(GetCategories(), "codCategoria", "nombreCategoria", product.codCategoria);

            return View(await Task.Run(() => product));
        }
        public async Task<IActionResult> Index(int p = 0, string? nombre = null){
            IEnumerable<Products> temporal = string.IsNullOrEmpty(nombre) ? GetProducts(): GetProductsFilter(nombre);

            int fila = 10;
            int c = temporal.Count();
            int pags = c % fila == 0 ? c/fila : c/fila + 1;

            ViewBag.p = p;
            ViewBag.pags = pags;


            


            return View(await Task.Run(() =>
                temporal.Skip(fila * p).Take(fila))
            );
            //return View(await Task.Run(() => GetProducts()));
        }

       
    }
}
