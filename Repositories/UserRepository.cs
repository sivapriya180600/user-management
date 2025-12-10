using Microsoft.EntityFrameworkCore;
using UserDirectoryAPI.Data;
using UserDirectoryAPI.Models;

namespace UserDirectoryAPI.Repositories;

public class UserRepository
{
	readonly AppDbContext _db;

	public UserRepository(AppDbContext db)
	{
		_db = db;
	}

	public Task<List<User>> GetAllAsync()
	{
		return _db.Users.ToListAsync();
	}

	public Task<User?> GetByIdAsync(int id)
	{
		return _db.Users.FindAsync(id).AsTask();
	}

	public async Task<User> CreateAsync(User user)
	{
		_db.Users.Add(user);
		await _db.SaveChangesAsync();
		return user;
	}

	public async Task UpdateAsync(User user)
	{
		_db.Users.Update(user);
		await _db.SaveChangesAsync();
	}

	public async Task<bool> DeleteAsync(int id)
	{
		var user = await GetByIdAsync(id);
		if (user == null) return false;
		_db.Users.Remove(user);
		await _db.SaveChangesAsync();
		return true;
	}
}
