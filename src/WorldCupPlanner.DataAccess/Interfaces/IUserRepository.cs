using WorldCupPlanner.Domain;

namespace WorldCupPlanner.DataAccess.Interfaces;

public interface IUserRepository
{
    void Add(User user);
    IReadOnlyCollection<User> GetAll();
    // El repositorio EF filtra por rol en la consulta.
    IReadOnlyCollection<User> GetByRole(UserRoles role);
    User? GetById(int id);
    User? GetByEmail(string email);
    bool ExistsByEmail(string email);
    void Remove(User user);
    void Update(User user);
}
