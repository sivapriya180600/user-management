using UserDirectoryAPI.Models;
using UserDirectoryAPI.Repositories;

namespace UserDirectoryAPI.Services;

public class UserService
{
    readonly UserRepository _repo;

    public UserService(UserRepository repo)
    {
        _repo = repo;
    }

    public Task<List<User>> GetAllAsync() => _repo.GetAllAsync();

    public Task<User?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);

    public async Task<User> CreateAsync(User user)
    {
        // --- BASIC VALIDATIONS ---
        if (string.IsNullOrWhiteSpace(user.Name))
            throw new ArgumentException("Name cannot be empty.");

        // validate pincode is numeric and 6 digits
        if (string.IsNullOrWhiteSpace(user.Pincode) || user.Pincode.Length != 6 || !user.Pincode.All(char.IsDigit))
            throw new ArgumentException("Pincode must be a 6-digit numeric value.");

        return await _repo.CreateAsync(user);
    }

    public async Task<bool> UpdateAsync(int id, User user)
    {
        var existing = await _repo.GetByIdAsync(id);
        if (existing == null)
            return false;

        // --- BASIC VALIDATIONS ---
        if (string.IsNullOrWhiteSpace(user.Name))
            throw new ArgumentException("Name cannot be empty.");

        // validate pincode is numeric and 6 digits
        if (string.IsNullOrWhiteSpace(user.Pincode) || user.Pincode.Length != 6 || !user.Pincode.All(char.IsDigit))
            throw new ArgumentException("Pincode must be a 6-digit numeric value.");

        // Always enforce ID consistency
        user.Id = id;

        await _repo.UpdateAsync(user);
        return true;
    }

    public Task<bool> DeleteAsync(int id) => _repo.DeleteAsync(id);
}
