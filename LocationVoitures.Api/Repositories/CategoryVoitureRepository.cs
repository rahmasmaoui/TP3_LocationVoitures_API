using LocationVoitures.Api.Data;
using LocationVoitures.Api.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace LocationVoitures.Api.Repositories;

public class CategoryVoitureRepository
    : ICategoryVoitureRepository
{
    private readonly ApplicationDbContext _context;

    public CategoryVoitureRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public IEnumerable<CategoryVoiture> GetAll()
        => _context.CategoriesVoitures.AsNoTracking().ToList();

    public CategoryVoiture? GetById(int id)
        => _context.CategoriesVoitures.Find(id);

    public void Add(CategoryVoiture category)
    {
        _context.CategoriesVoitures.Add(category);
        _context.SaveChanges();
    }

    public void Update(CategoryVoiture category)
    {
        _context.CategoriesVoitures.Update(category);
        _context.SaveChanges();
    }

    public void Delete(int id)
    {
        var category = _context.CategoriesVoitures.Find(id);

        if (category == null)
            return;

        _context.CategoriesVoitures.Remove(category);
        _context.SaveChanges();
    }

    public bool Exists(int id)
        => _context.CategoriesVoitures.Any(c => c.Id == id);
}