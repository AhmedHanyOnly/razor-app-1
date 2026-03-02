using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using razor_app_1.Models;
namespace razor_app_1.Pages.Products
{
    public class CreateModel : PageModel
    {
        public WirdeContext WirdeContext;
        public IWebHostEnvironment WebHostEnvironment;
        public CreateModel(WirdeContext context, IWebHostEnvironment environment)
        {
            WirdeContext = context;
            WebHostEnvironment = environment;
        }
        [BindProperty]
        public Product Product { get; set; }
        public void OnGet()
        {
        }
        public async Task<IActionResult> OnPost()
        {

            if (!ModelState.IsValid) return Page();
            try
            {
                if (Product.Upload != null)
                {
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(Product.Upload.FileName);
                    Product.ImageFileName = fileName;
                    var folderPath = Path.Combine(WebHostEnvironment.WebRootPath, "images", "products");

                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }

                    var file = Path.Combine(folderPath, fileName);
                    using (var fileStream = new FileStream(file, FileMode.Create))
                    {
                        await Product.Upload.CopyToAsync(fileStream);
                    }
                }

                Product.Created = DateTime.Now;
                WirdeContext.Products.Add(Product);
                await WirdeContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("CRITICAL ERROR: " + ex.ToString());
                throw; // لازم نرميه تاني عشان نشوفه في Console
            }

            return RedirectToPage("Index");
            //if (Product.Upload != null)
            //{
            //    var fileName = Guid.NewGuid().ToString() +
            //   Path.GetExtension(Product.Upload.FileName);

            //    Product.ImageFileName = fileName;
            //    var folderPath = Path.Combine(WebHostEnvironment.WebRootPath, "images/products");

            //    if (!Directory.Exists(folderPath))
            //    {
            //        Directory.CreateDirectory(folderPath);
            //    }
            //    var file = Path.Combine(folderPath, fileName);
            //    using (var fileStream = new FileStream(file, FileMode.Create))
            //    {
            //        await Product.Upload.CopyToAsync(fileStream);
            //    }
            //}
            //Product.Created = DateTime.Now;
            //WirdeContext.Products.Add(Product);
            //await WirdeContext.SaveChangesAsync();
            //return RedirectToPage("index");

        }
    }
}
