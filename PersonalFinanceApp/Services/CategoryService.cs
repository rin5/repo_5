using PersonalFinanceApp.Core;
using PersonalFinanceApp.DataAccess;
using PersonalFinanceApp.Models;

namespace PersonalFinanceApp.Services;

public class CategoryService
{
    private readonly CategoryRepository _categoryRepo;

    public CategoryService()
    {
        _categoryRepo = new CategoryRepository();
    }

    public async Task<List<Category>> GetAllForUserAsync()
        => await _categoryRepo.GetAllForUserAsync(Session.UserID);

    public async Task<List<Category>> GetByTypeAsync(int categoryType)
        => await _categoryRepo.GetByTypeAsync(Session.UserID, categoryType);

    public async Task<List<Category>> GetSystemCategoriesAsync()
        => await _categoryRepo.GetSystemCategoriesAsync();

    public async Task<List<Category>> GetUserCategoriesAsync()
        => await _categoryRepo.GetUserCategoriesAsync(Session.UserID);

    public async Task<(bool Success, string Message)> AddAsync(
        string name, int categoryType)
    {
        if (string.IsNullOrWhiteSpace(name))
            return (false, "Tên danh mục không được để trống.");

        name = name.Trim();

        if (name.Length > 100)
            return (false, "Tên danh mục không được vượt quá 100 ký tự.");

        if (categoryType != AppConstants.CategoryType.Income &&
            categoryType != AppConstants.CategoryType.Expense)
            return (false, "Loại danh mục không hợp lệ.");

        var category = new Category
        {
            UserID = Session.UserID,
            CategoryName = name,
            CategoryType = categoryType,
            IsDefault = false
        };

        await _categoryRepo.InsertAsync(category);
        return (true, string.Empty);
    }

    public async Task<(bool Success, string Message)> UpdateAsync(Category category)
    {
        if (category.IsSystemCategory)
            return (false, "Không thể sửa danh mục hệ thống.");

        if (string.IsNullOrWhiteSpace(category.CategoryName))
            return (false, "Tên danh mục không được để trống.");

        category.CategoryName = category.CategoryName.Trim();
        category.UserID = Session.UserID;

        await _categoryRepo.UpdateAsync(category);
        return (true, string.Empty);
    }

    public async Task<(bool Success, string Message)> DeleteAsync(Category category)
    {
        if (category.IsSystemCategory)
            return (false, "Không thể xóa danh mục hệ thống.");

        await _categoryRepo.DeleteAsync(category.CategoryID, Session.UserID);
        return (true, string.Empty);
    }
}