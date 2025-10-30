using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using api.Models;
using api.Dtos;
using ProductApi.Models;

namespace api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly DataContext _context;
        public CategoriesController(DataContext context)
        {
            _context = context;
        }

        // 🔹 Tüm kategorileri getir
        [HttpGet]
        public async Task<ActionResult<List<CategoryDto>>> GetCategories()
        {
            var categories = await _context.Categories.ToListAsync();
            var result = categories.Select(c => new CategoryDto
            {
                Id = c.Id,
                Name = c.Name
            }).ToList();

            return Ok(result);
        }

        // 🔹 Yeni kategori ekle
        [HttpPost]
        public async Task<ActionResult<CategoryDto>> CreateCategory(CategoryCreateDto dto)
        {
            var category = new Category { Name = dto.Name };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            var result = new CategoryDto
            {
                Id = category.Id,
                Name = category.Name
            };

            return CreatedAtAction(nameof(GetCategories), new { id = category.Id }, result);
        }

        [HttpDelete("{id}")]
          public async Task<IActionResult> DeleteCategory(int id)
            {
          var category = await _context.Categories.FindAsync(id);
            if (category == null)
          return NotFound(new { message = "Kategori bulunamadı." });

            _context.Categories.Remove(category);
           await _context.SaveChangesAsync();

           return Ok(new { message = "Kategori başarıyla silindi." });
          }

           }
}
